import React, { useState } from 'react';
import { Upload, FileText, AlertCircle } from 'lucide-react';
import toast from 'react-hot-toast';
import { useHouseholdStore } from '../../../stores/householdStore';
import { Card, Button, EmptyState, FileUpload, Alert } from '../../../shared/components';

export const Import: React.FC = () => {
  const { activeHousehold } = useHouseholdStore();
  const [selectedFile, setSelectedFile] = useState<File | null>(null);
  const [isUploading, setIsUploading] = useState(false);

  const handleFileSelect = (file: File) => {
    setSelectedFile(file);
  };

  const handleUpload = async () => {
    if (!selectedFile || !activeHousehold) return;

    setIsUploading(true);
    try {
      // TODO: Implement API call to upload and preview file
      // const formData = new FormData();
      // formData.append('file', selectedFile);
      // await importApi.uploadAndPreview(selectedFile, activeHousehold.id, true);

      toast.success('File uploaded successfully (Implementation pending)');
      setSelectedFile(null);
    } catch (error: any) {
      toast.error(error.message || 'Failed to upload file');
    } finally {
      setIsUploading(false);
    }
  };

  if (!activeHousehold) {
    return (
      <div className="p-6">
        <EmptyState
          icon={Upload}
          title="No Household Selected"
          description="Please select a household to import transactions"
          action={undefined}
        />
      </div>
    );
  }

  return (
    <div className="p-6 space-y-6">
      {/* Header */}
      <div>
        <h1 className="text-2xl font-bold text-gray-900">Import Transactions</h1>
        <p className="text-gray-600 mt-1">
          Upload CSV or Excel files to import transactions in bulk
        </p>
      </div>

      {/* Info Alert */}
      <Alert variant="info">
        <AlertCircle className="w-5 h-5" />
        <div>
          <p className="font-medium">Supported File Formats</p>
          <p className="text-sm mt-1">
            CSV (.csv) and Excel (.xlsx, .xls) files are supported. Your file should include columns for date, description, amount, and optionally account and category.
          </p>
        </div>
      </Alert>

      {/* Upload Section */}
      <Card>
        <h2 className="text-lg font-semibold text-gray-900 mb-4">Upload File</h2>
        <FileUpload
          onFileSelect={handleFileSelect}
          accept=".csv,.xlsx,.xls"
          maxSize={10 * 1024 * 1024}
          label="Select a file to import"
          helperText="Maximum file size: 10MB"
        />

        {selectedFile && (
          <div className="mt-4 flex justify-end">
            <Button
              variant="primary"
              onClick={handleUpload}
              isLoading={isUploading}
            >
              <Upload className="w-5 h-5 mr-2" />
              Upload and Preview
            </Button>
          </div>
        )}
      </Card>

      {/* Import History Placeholder */}
      <Card>
        <h2 className="text-lg font-semibold text-gray-900 mb-4">Import History</h2>
        <EmptyState
          icon={FileText}
          title="No import history"
          description="Your import history will appear here after you upload files"
          action={undefined}
        />
      </Card>

      {/* Implementation Note */}
      <Alert variant="warning">
        <AlertCircle className="w-5 h-5" />
        <div>
          <p className="font-medium">Note</p>
          <p className="text-sm mt-1">
            The import feature requires backend API integration for CSV/Excel parsing and preview. This is a UI placeholder demonstrating the upload interface.
          </p>
        </div>
      </Alert>
    </div>
  );
};
