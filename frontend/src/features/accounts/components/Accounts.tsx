import React from 'react';
import { Card } from '../../../shared/components/Card';
import { Button } from '../../../shared/components/Button';
import { Plus } from 'lucide-react';

const Accounts: React.FC = () => {
  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-3xl font-bold text-gray-900">Accounts</h1>
        <Button variant="primary">
          <Plus className="h-5 w-5 mr-2" />
          Add Account
        </Button>
      </div>

      <Card padding="md">
        <p className="text-gray-600 text-center py-8">
          No accounts yet. Click "Add Account" to create your first account.
        </p>
      </Card>
    </div>
  );
};

export default Accounts;
