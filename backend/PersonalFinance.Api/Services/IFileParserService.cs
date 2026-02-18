using PersonalFinance.Api.Models.DTOs.Import;
using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Services;

public interface IFileParserService
{
    /// <summary>
    /// Parse a file and return preview of transactions
    /// </summary>
    Task<ImportPreviewDto> ParseFileAsync(
        Stream fileStream,
        string fileName,
        FileFormat fileFormat,
        ImportConfigurationDto? configuration = null);

    /// <summary>
    /// Detect file format from file extension or content
    /// </summary>
    FileFormat? DetectFileFormat(string fileName, Stream? fileStream = null);

    /// <summary>
    /// Auto-detect column mappings from CSV/Excel headers
    /// </summary>
    List<ColumnMappingDto> DetectColumnMappings(List<string> headers);

    /// <summary>
    /// Validate a file before parsing
    /// </summary>
    (bool IsValid, List<string> Errors) ValidateFile(
        Stream fileStream,
        string fileName,
        long fileSizeBytes);
}
