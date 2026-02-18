import React from 'react';
import { Card } from '../../../shared/components/Card';
import { Button } from '../../../shared/components/Button';
import { Plus } from 'lucide-react';

const Transactions: React.FC = () => {
  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-3xl font-bold text-gray-900">Transactions</h1>
        <Button variant="primary">
          <Plus className="h-5 w-5 mr-2" />
          Add Transaction
        </Button>
      </div>

      <Card padding="md">
        <p className="text-gray-600 text-center py-8">
          No transactions yet. Click "Add Transaction" to create your first transaction.
        </p>
      </Card>
    </div>
  );
};

export default Transactions;
