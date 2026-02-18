import React from 'react';
import { Card } from '../../../shared/components/Card';
import { useHouseholdStore } from '../../../stores/householdStore';

const Dashboard: React.FC = () => {
  const { activeHousehold } = useHouseholdStore();

  return (
    <div>
      <h1 className="text-3xl font-bold text-gray-900 mb-6">Dashboard</h1>

      {activeHousehold && (
        <div className="mb-6">
          <p className="text-gray-600">
            Viewing: <span className="font-semibold">{activeHousehold.name}</span>
          </p>
        </div>
      )}

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        <Card title="Total Balance" padding="md">
          <p className="text-3xl font-bold text-gray-900">$0.00</p>
          <p className="text-sm text-gray-600 mt-2">Across all accounts</p>
        </Card>

        <Card title="Monthly Income" padding="md">
          <p className="text-3xl font-bold text-green-600">$0.00</p>
          <p className="text-sm text-gray-600 mt-2">This month</p>
        </Card>

        <Card title="Monthly Expenses" padding="md">
          <p className="text-3xl font-bold text-red-600">$0.00</p>
          <p className="text-sm text-gray-600 mt-2">This month</p>
        </Card>
      </div>

      <div className="mt-8">
        <Card title="Recent Transactions" padding="md">
          <p className="text-gray-600 text-center py-8">
            No transactions yet. Start by adding an account and creating transactions.
          </p>
        </Card>
      </div>
    </div>
  );
};

export default Dashboard;
