import React, { useEffect, useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import { RefreshCw, Wallet, TrendingUp, TrendingDown, ArrowRight } from 'lucide-react';
import toast from 'react-hot-toast';
import { useHouseholdStore } from '../../../stores/householdStore';
import { useAccountStore } from '../../../stores/accountStore';
import { useTransactionStore } from '../../../stores/transactionStore';
import { Card, Button, Spinner, EmptyState, Badge } from '../../../shared/components';
import {
  formatCurrency,
  formatDate,
  getAccountCategory,
  getTransactionTypeColor,
  getErrorMessage,
} from '../../../shared/utils';

export const Dashboard: React.FC = () => {
  const navigate = useNavigate();
  const { activeHousehold } = useHouseholdStore();
  const { accounts, fetchAccounts, isLoading: accountsLoading } = useAccountStore();
  const { transactions, fetchTransactions, isLoading: transactionsLoading } = useTransactionStore();

  useEffect(() => {
    if (activeHousehold) {
      loadData();
    }
  }, [activeHousehold]);

  const loadData = async () => {
    if (!activeHousehold) return;
    try {
      await Promise.all([
        fetchAccounts(activeHousehold.id),
        fetchTransactions({ pageSize: 10, page: 1 }),
      ]);
    } catch (error) {
      toast.error(getErrorMessage(error));
    }
  };

  const handleRefresh = () => {
    loadData();
    toast.success('Data refreshed');
  };

  // Calculate metrics
  const { totalAssets, totalLiabilities, netWorth } = useMemo(() => {
    const assets = accounts
      .filter((acc) => getAccountCategory(acc.accountType) === 'Asset')
      .reduce((sum, acc) => sum + acc.currentBalance, 0);
    const liabilities = accounts
      .filter((acc) => getAccountCategory(acc.accountType) === 'Liability')
      .reduce((sum, acc) => sum + Math.abs(acc.currentBalance), 0);
    return {
      totalAssets: assets,
      totalLiabilities: liabilities,
      netWorth: assets - liabilities,
    };
  }, [accounts]);

  // Calculate monthly income and expenses
  const { monthlyIncome, monthlyExpenses } = useMemo(() => {
    const now = new Date();
    const firstDayOfMonth = new Date(now.getFullYear(), now.getMonth(), 1);

    const income = transactions
      .filter((t) => {
        const txnDate = new Date(t.transactionDate);
        return t.type === 'Credit' && txnDate >= firstDayOfMonth;
      })
      .reduce((sum, t) => sum + t.amount, 0);

    const expenses = transactions
      .filter((t) => {
        const txnDate = new Date(t.transactionDate);
        return t.type === 'Debit' && txnDate >= firstDayOfMonth;
      })
      .reduce((sum, t) => sum + t.amount, 0);

    return { monthlyIncome: income, monthlyExpenses: expenses };
  }, [transactions]);

  // Group accounts by category
  const assetAccounts = accounts.filter(
    (acc) => getAccountCategory(acc.accountType) === 'Asset'
  );
  const liabilityAccounts = accounts.filter(
    (acc) => getAccountCategory(acc.accountType) === 'Liability'
  );

  // Recent transactions (limit to 10)
  const recentTransactions = transactions.slice(0, 10);

  const isLoading = accountsLoading || transactionsLoading;

  if (!activeHousehold) {
    return (
      <div className="p-6">
        <EmptyState
          icon={Wallet}
          title="No Household Selected"
          description="Please select a household to view your dashboard"
          action={undefined}
        />
      </div>
    );
  }

  if (isLoading && accounts.length === 0) {
    return (
      <div className="flex justify-center items-center h-64">
        <Spinner size="lg" />
      </div>
    );
  }

  return (
    <div className="p-6 space-y-6">
      {/* Header */}
      <div className="flex justify-between items-center">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Dashboard</h1>
          <p className="text-gray-600 mt-1">{activeHousehold.name}</p>
        </div>
        <Button variant="secondary" onClick={handleRefresh} disabled={isLoading}>
          <RefreshCw className={`w-5 h-5 mr-2 ${isLoading ? 'animate-spin' : ''}`} />
          Refresh
        </Button>
      </div>

      {/* Metric Cards */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
        <Card className="bg-gradient-to-br from-blue-500 to-blue-600 text-white">
          <div className="flex items-start justify-between">
            <div>
              <h3 className="text-sm font-medium opacity-90">Net Worth</h3>
              <p className="text-3xl font-bold mt-2">{formatCurrency(netWorth)}</p>
            </div>
            <Wallet className="w-8 h-8 opacity-75" />
          </div>
        </Card>

        <Card className="bg-gradient-to-br from-green-500 to-green-600 text-white">
          <div className="flex items-start justify-between">
            <div>
              <h3 className="text-sm font-medium opacity-90">Total Assets</h3>
              <p className="text-3xl font-bold mt-2">{formatCurrency(totalAssets)}</p>
            </div>
            <TrendingUp className="w-8 h-8 opacity-75" />
          </div>
        </Card>

        <Card className="bg-gradient-to-br from-red-500 to-red-600 text-white">
          <div className="flex items-start justify-between">
            <div>
              <h3 className="text-sm font-medium opacity-90">Total Liabilities</h3>
              <p className="text-3xl font-bold mt-2">{formatCurrency(totalLiabilities)}</p>
            </div>
            <TrendingDown className="w-8 h-8 opacity-75" />
          </div>
        </Card>

        <Card className="bg-gradient-to-br from-purple-500 to-purple-600 text-white">
          <div className="flex items-start justify-between">
            <div>
              <h3 className="text-sm font-medium opacity-90">Monthly Net</h3>
              <p className="text-3xl font-bold mt-2">
                {formatCurrency(monthlyIncome - monthlyExpenses)}
              </p>
            </div>
            <ArrowRight className="w-8 h-8 opacity-75" />
          </div>
        </Card>
      </div>

      {/* Monthly Income/Expenses */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        <Card>
          <h2 className="text-lg font-semibold text-gray-900 mb-4">Monthly Income</h2>
          <p className="text-3xl font-bold text-green-600">{formatCurrency(monthlyIncome)}</p>
          <p className="text-sm text-gray-500 mt-2">
            {new Date().toLocaleDateString('en-US', { month: 'long', year: 'numeric' })}
          </p>
        </Card>

        <Card>
          <h2 className="text-lg font-semibold text-gray-900 mb-4">Monthly Expenses</h2>
          <p className="text-3xl font-bold text-red-600">{formatCurrency(monthlyExpenses)}</p>
          <p className="text-sm text-gray-500 mt-2">
            {new Date().toLocaleDateString('en-US', { month: 'long', year: 'numeric' })}
          </p>
        </Card>
      </div>

      {/* Accounts Summary */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Assets */}
        <Card>
          <div className="flex items-center justify-between mb-4">
            <h2 className="text-lg font-semibold text-gray-900">Assets</h2>
            <Button
              variant="ghost"
              size="sm"
              onClick={() => navigate('/accounts')}
            >
              View All
            </Button>
          </div>
          {assetAccounts.length === 0 ? (
            <p className="text-gray-500 text-center py-4">No asset accounts</p>
          ) : (
            <div className="space-y-2">
              {assetAccounts.slice(0, 5).map((account) => (
                <div
                  key={account.id}
                  className="flex items-center justify-between p-3 rounded-lg bg-gray-50 hover:bg-gray-100 cursor-pointer transition-colors"
                  onClick={() => navigate('/accounts')}
                >
                  <div>
                    <p className="font-medium text-gray-900">{account.name}</p>
                    <p className="text-sm text-gray-500">{account.accountType}</p>
                  </div>
                  <p className="font-semibold text-green-600">
                    {formatCurrency(account.currentBalance)}
                  </p>
                </div>
              ))}
            </div>
          )}
        </Card>

        {/* Liabilities */}
        <Card>
          <div className="flex items-center justify-between mb-4">
            <h2 className="text-lg font-semibold text-gray-900">Liabilities</h2>
            <Button
              variant="ghost"
              size="sm"
              onClick={() => navigate('/accounts')}
            >
              View All
            </Button>
          </div>
          {liabilityAccounts.length === 0 ? (
            <p className="text-gray-500 text-center py-4">No liability accounts</p>
          ) : (
            <div className="space-y-2">
              {liabilityAccounts.slice(0, 5).map((account) => (
                <div
                  key={account.id}
                  className="flex items-center justify-between p-3 rounded-lg bg-gray-50 hover:bg-gray-100 cursor-pointer transition-colors"
                  onClick={() => navigate('/accounts')}
                >
                  <div>
                    <p className="font-medium text-gray-900">{account.name}</p>
                    <p className="text-sm text-gray-500">{account.accountType}</p>
                  </div>
                  <p className="font-semibold text-red-600">
                    {formatCurrency(Math.abs(account.currentBalance))}
                  </p>
                </div>
              ))}
            </div>
          )}
        </Card>
      </div>

      {/* Recent Transactions */}
      <Card>
        <div className="flex items-center justify-between mb-4">
          <h2 className="text-lg font-semibold text-gray-900">Recent Transactions</h2>
          <Button
            variant="ghost"
            size="sm"
            onClick={() => navigate('/transactions')}
          >
            View All
          </Button>
        </div>
        {recentTransactions.length === 0 ? (
          <EmptyState
            icon={ArrowRight}
            title="No transactions yet"
            description="Start tracking your finances by adding your first transaction"
            action={{
              label: 'Add Transaction',
              onClick: () => navigate('/transactions'),
            }}
          />
        ) : (
          <div className="space-y-2">
            {recentTransactions.map((txn) => (
              <div
                key={txn.id}
                className="flex items-center justify-between p-3 rounded-lg bg-gray-50 hover:bg-gray-100 cursor-pointer transition-colors"
                onClick={() => navigate('/transactions')}
              >
                <div className="flex-1">
                  <p className="font-medium text-gray-900">{txn.description}</p>
                  <div className="flex items-center gap-2 mt-1">
                    <span className="text-sm text-gray-500">{formatDate(txn.transactionDate, 'medium')}</span>
                    <Badge variant="default" size="sm">
                      {txn.category?.name || 'Uncategorized'}
                    </Badge>
                  </div>
                </div>
                <div className="text-right">
                  <p className={`font-semibold ${getTransactionTypeColor(txn.type)}`}>
                    {txn.type === 'Debit' ? '-' : '+'}
                    {formatCurrency(txn.amount)}
                  </p>
                  <p className="text-sm text-gray-500">{txn.account?.name}</p>
                </div>
              </div>
            ))}
          </div>
        )}
      </Card>
    </div>
  );
};
