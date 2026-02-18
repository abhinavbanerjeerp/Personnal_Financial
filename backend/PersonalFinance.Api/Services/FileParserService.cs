using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using ClosedXML.Excel;
using PersonalFinance.Api.Models.DTOs.Import;
using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Services;

public class FileParserService : IFileParserService
{
    private readonly ILogger<FileParserService> _logger;
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB
    private static readonly string[] ValidExtensions = { ".csv", ".xls", ".xlsx" };

    public FileParserService(ILogger<FileParserService> logger)
    {
        _logger = logger;
        // ClosedXML requires no license configuration (MIT license)
    }

    public async Task<ImportPreviewDto> ParseFileAsync(
        Stream fileStream,
        string fileName,
        FileFormat fileFormat,
        ImportConfigurationDto? configuration = null)
    {
        configuration ??= new ImportConfigurationDto();

        return fileFormat switch
        {
            FileFormat.CSV => await ParseCsvAsync(fileStream, configuration),
            FileFormat.Excel => await ParseExcelAsync(fileStream, configuration),
            FileFormat.OFX => throw new NotImplementedException("OFX parsing not yet implemented"),
            _ => throw new ArgumentException($"Unsupported file format: {fileFormat}")
        };
    }

    public FileFormat? DetectFileFormat(string fileName, Stream? fileStream = null)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        return extension switch
        {
            ".csv" => FileFormat.CSV,
            ".xls" or ".xlsx" => FileFormat.Excel,
            ".ofx" or ".qfx" => FileFormat.OFX,
            _ => null
        };
    }

    public List<ColumnMappingDto> DetectColumnMappings(List<string> headers)
    {
        var mappings = new List<ColumnMappingDto>();

        foreach (var header in headers)
        {
            var headerLower = header.ToLowerInvariant().Trim();
            var targetField = headerLower switch
            {
                var h when h.Contains("date") => "TransactionDate",
                var h when h.Contains("amount") || h.Contains("value") || h.Contains("total") => "Amount",
                var h when h.Contains("description") || h.Contains("memo") || h.Contains("detail") => "Description",
                var h when h.Contains("payee") || h.Contains("merchant") || h.Contains("vendor") => "PayeePayor",
                var h when h.Contains("category") || h.Contains("type") => "Category",
                var h when h.Contains("debit") => "Debit",
                var h when h.Contains("credit") => "Credit",
                _ => null
            };

            if (targetField != null)
            {
                mappings.Add(new ColumnMappingDto
                {
                    SourceColumn = header,
                    TargetField = targetField
                });
            }
        }

        return mappings;
    }

    public (bool IsValid, List<string> Errors) ValidateFile(
        Stream fileStream,
        string fileName,
        long fileSizeBytes)
    {
        var errors = new List<string>();

        // Check file size
        if (fileSizeBytes > MaxFileSizeBytes)
        {
            errors.Add($"File size ({fileSizeBytes / 1024 / 1024} MB) exceeds maximum allowed size (10 MB)");
        }

        // Check file extension
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!ValidExtensions.Contains(extension))
        {
            errors.Add($"Invalid file extension '{extension}'. Supported: {string.Join(", ", ValidExtensions)}");
        }

        // Check if file is empty
        if (fileSizeBytes == 0)
        {
            errors.Add("File is empty");
        }

        return (errors.Count == 0, errors);
    }

    private async Task<ImportPreviewDto> ParseCsvAsync(Stream fileStream, ImportConfigurationDto configuration)
    {
        var preview = new ImportPreviewDto();
        var transactions = new List<ImportTransactionPreviewDto>();

        try
        {
            using var reader = new StreamReader(fileStream);
            var csvConfig = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = configuration.HasHeaderRow,
                MissingFieldFound = null,
                BadDataFound = null
            };

            using var csv = new CsvReader(reader, csvConfig);

            // Read header
            await csv.ReadAsync();
            csv.ReadHeader();
            var headers = csv.HeaderRecord?.ToList() ?? new List<string>();
            preview.DetectedColumns = headers;

            // Auto-detect column mappings if not provided
            if (!configuration.ColumnMappings.Any())
            {
                configuration.ColumnMappings = DetectColumnMappings(headers);
            }

            var rowNumber = 1;
            while (await csv.ReadAsync())
            {
                rowNumber++;
                preview.TotalRows++;

                try
                {
                    var transaction = ParseTransactionRow(csv, configuration.ColumnMappings, rowNumber);
                    transactions.Add(transaction);

                    if (transaction.IsValid)
                    {
                        preview.ValidRows++;
                    }
                    else
                    {
                        preview.InvalidRows++;
                    }
                }
                catch (Exception ex)
                {
                    preview.InvalidRows++;
                    preview.Errors.Add($"Row {rowNumber}: {ex.Message}");
                }
            }

            preview.Transactions = transactions;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error parsing CSV file");
            preview.Errors.Add($"CSV parsing error: {ex.Message}");
        }

        return preview;
    }

    private async Task<ImportPreviewDto> ParseExcelAsync(Stream fileStream, ImportConfigurationDto configuration)
    {
        var preview = new ImportPreviewDto();
        var transactions = new List<ImportTransactionPreviewDto>();

        try
        {
            using var workbook = new XLWorkbook(fileStream);
            var worksheet = workbook.Worksheets.FirstOrDefault();

            if (worksheet == null)
            {
                preview.Errors.Add("Excel file contains no worksheets");
                return preview;
            }

            var rowCount = worksheet.LastRowUsed()?.RowNumber() ?? 0;
            var colCount = worksheet.LastColumnUsed()?.ColumnNumber() ?? 0;

            if (rowCount == 0)
            {
                preview.Errors.Add("Worksheet is empty");
                return preview;
            }

            // Read headers
            var headers = new List<string>();
            var headerRow = configuration.HasHeaderRow ? 1 : 0;

            if (configuration.HasHeaderRow)
            {
                for (int col = 1; col <= colCount; col++)
                {
                    var headerValue = worksheet.Cell(1, col).GetString();
                    if (string.IsNullOrWhiteSpace(headerValue))
                    {
                        headerValue = $"Column{col}";
                    }
                    headers.Add(headerValue);
                }
                preview.DetectedColumns = headers;

                // Auto-detect column mappings
                if (!configuration.ColumnMappings.Any())
                {
                    configuration.ColumnMappings = DetectColumnMappings(headers);
                }
            }

            // Parse data rows
            var startRow = configuration.HasHeaderRow ? 2 : 1;
            for (int row = startRow; row <= rowCount; row++)
            {
                preview.TotalRows++;

                try
                {
                    var transaction = ParseExcelRow(worksheet, row, configuration.ColumnMappings, headers);
                    transactions.Add(transaction);

                    if (transaction.IsValid)
                    {
                        preview.ValidRows++;
                    }
                    else
                    {
                        preview.InvalidRows++;
                    }
                }
                catch (Exception ex)
                {
                    preview.InvalidRows++;
                    preview.Errors.Add($"Row {row}: {ex.Message}");
                }
            }

            preview.Transactions = transactions;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error parsing Excel file");
            preview.Errors.Add($"Excel parsing error: {ex.Message}");
        }

        return preview;
    }

    private ImportTransactionPreviewDto ParseTransactionRow(CsvReader csv, List<ColumnMappingDto> mappings, int rowNumber)
    {
        var transaction = new ImportTransactionPreviewDto { RowNumber = rowNumber };
        var errors = new List<string>();

        try
        {
            // Extract values based on mappings
            foreach (var mapping in mappings)
            {
                var value = csv.GetField(mapping.SourceColumn);

                switch (mapping.TargetField)
                {
                    case "TransactionDate":
                        if (DateTime.TryParse(value, out var date))
                        {
                            transaction.TransactionDate = date;
                        }
                        else
                        {
                            errors.Add("Invalid date format");
                        }
                        break;

                    case "Amount":
                        if (decimal.TryParse(value, NumberStyles.Currency, CultureInfo.InvariantCulture, out var amount))
                        {
                            transaction.Amount = amount;
                        }
                        else if (decimal.TryParse(value, out amount))
                        {
                            transaction.Amount = amount;
                        }
                        else
                        {
                            errors.Add("Invalid amount format");
                        }
                        break;

                    case "Description":
                        transaction.Description = value;
                        break;

                    case "PayeePayor":
                        transaction.PayeePayor = value;
                        break;

                    case "Category":
                        transaction.Category = value;
                        break;

                    case "Debit":
                        if (decimal.TryParse(value, out var debit) && debit != 0)
                        {
                            transaction.Amount = -Math.Abs(debit);
                            transaction.Type = TransactionType.Debit;
                        }
                        break;

                    case "Credit":
                        if (decimal.TryParse(value, out var credit) && credit != 0)
                        {
                            transaction.Amount = Math.Abs(credit);
                            transaction.Type = TransactionType.Credit;
                        }
                        break;
                }
            }

            // Determine transaction type if not set
            if (transaction.Type == null && transaction.Amount.HasValue)
            {
                transaction.Type = transaction.Amount.Value < 0 ? TransactionType.Debit : TransactionType.Credit;
            }

            // Validate required fields
            if (!transaction.TransactionDate.HasValue)
            {
                errors.Add("Date is required");
            }

            if (!transaction.Amount.HasValue || transaction.Amount == 0)
            {
                errors.Add("Amount is required and cannot be zero");
            }

            if (string.IsNullOrWhiteSpace(transaction.Description))
            {
                errors.Add("Description is required");
            }

            transaction.ValidationErrors = errors;
            transaction.IsValid = errors.Count == 0;
        }
        catch (Exception ex)
        {
            transaction.ValidationErrors.Add($"Parsing error: {ex.Message}");
            transaction.IsValid = false;
        }

        return transaction;
    }

    private ImportTransactionPreviewDto ParseExcelRow(IXLWorksheet worksheet, int row, List<ColumnMappingDto> mappings, List<string> headers)
    {
        var transaction = new ImportTransactionPreviewDto { RowNumber = row };
        var errors = new List<string>();

        try
        {
            // Create a dictionary of column name to column index
            var columnIndexes = new Dictionary<string, int>();
            for (int i = 0; i < headers.Count; i++)
            {
                columnIndexes[headers[i]] = i + 1;
            }

            // Extract values based on mappings
            foreach (var mapping in mappings)
            {
                if (!columnIndexes.TryGetValue(mapping.SourceColumn, out var colIndex))
                {
                    continue;
                }

                var cell = worksheet.Cell(row, colIndex);
                var value = cell.GetString();

                switch (mapping.TargetField)
                {
                    case "TransactionDate":
                        if (cell.TryGetValue<DateTime>(out var dateTime))
                        {
                            transaction.TransactionDate = dateTime;
                        }
                        else if (DateTime.TryParse(value, out var date))
                        {
                            transaction.TransactionDate = date;
                        }
                        else
                        {
                            errors.Add("Invalid date format");
                        }
                        break;

                    case "Amount":
                        if (cell.TryGetValue<double>(out var doubleVal))
                        {
                            transaction.Amount = (decimal)doubleVal;
                        }
                        else if (decimal.TryParse(value, out var amount))
                        {
                            transaction.Amount = amount;
                        }
                        else
                        {
                            errors.Add("Invalid amount format");
                        }
                        break;

                    case "Description":
                        transaction.Description = value;
                        break;

                    case "PayeePayor":
                        transaction.PayeePayor = value;
                        break;

                    case "Category":
                        transaction.Category = value;
                        break;

                    case "Debit":
                        if (cell.TryGetValue<double>(out var debitDbl) && debitDbl != 0)
                        {
                            transaction.Amount = -Math.Abs((decimal)debitDbl);
                            transaction.Type = TransactionType.Debit;
                        }
                        else if (decimal.TryParse(value, out var debit) && debit != 0)
                        {
                            transaction.Amount = -Math.Abs(debit);
                            transaction.Type = TransactionType.Debit;
                        }
                        break;

                    case "Credit":
                        if (cell.TryGetValue<double>(out var creditDbl) && creditDbl != 0)
                        {
                            transaction.Amount = Math.Abs((decimal)creditDbl);
                            transaction.Type = TransactionType.Credit;
                        }
                        else if (decimal.TryParse(value, out var credit) && credit != 0)
                        {
                            transaction.Amount = Math.Abs(credit);
                            transaction.Type = TransactionType.Credit;
                        }
                        break;
                }
            }

            // Determine transaction type if not set
            if (transaction.Type == null && transaction.Amount.HasValue)
            {
                transaction.Type = transaction.Amount.Value < 0 ? TransactionType.Debit : TransactionType.Credit;
            }

            // Validate required fields
            if (!transaction.TransactionDate.HasValue)
            {
                errors.Add("Date is required");
            }

            if (!transaction.Amount.HasValue || transaction.Amount == 0)
            {
                errors.Add("Amount is required and cannot be zero");
            }

            if (string.IsNullOrWhiteSpace(transaction.Description))
            {
                errors.Add("Description is required");
            }

            transaction.ValidationErrors = errors;
            transaction.IsValid = errors.Count == 0;
        }
        catch (Exception ex)
        {
            transaction.ValidationErrors.Add($"Parsing error: {ex.Message}");
            transaction.IsValid = false;
        }

        return transaction;
    }
}
