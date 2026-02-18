import React, { useEffect, useState } from 'react';
import { Plus, Wallet } from 'lucide-react';
import toast from 'react-hot-toast';
import { useAccountStore } from '../../../stores/accountStore';
import { useHouseholdStore } from '../../../stores/householdStore';
import { Button, EmptyState, Spinner, ConfirmDialog } from '../../../shared/components';
import { AccountCard } from './AccountCard';
import { AccountFormModal } from './AccountFormModal';
import { getErrorMessage, formatCurrency, getAccountCategory } from '../../../shared/utils';
import type { Account, CreateAccountRequest } from '../../../shared/types';

export const Accounts: React.FC = () => {
  const { activeHousehold } = useHouseholdStore();
  const { accounts, isLoading, fetchAccounts, createAccount, updateAccount, deleteAccount } =
    useAccountStore();

  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingAccount, setEditingAccount] = useState<Account | null>(null);
  const [deletingAccount, setDeletingAccount] = useState<Account | null>(null);

  useEffect(() => {
    if (activeHousehold) {
      loadAccounts();
    }
  }, [activeHousehold]);

  const loadAccounts = async () => {
    if (!activeHousehold) return;
    try {
      await fetchAccounts(activeHousehold.id);
    } catch (error) {
      toast.error(getErrorMessage(error));
    }
  };

  const handleCreate = () => {
    setEditingAccount(null);
    setIsModalOpen(true);
  };

  const handleEdit = (account: Account) => {
    setEditingAccount(account);
    setIsModalOpen(true);
  };

  const handleDelete = (account: Account) => {
    setDeletingAccount(account);
  };

  const confirmDelete = async () => {
    if (!deletingAccount) return;

    try {
      await deleteAccount(deletingAccount.id);
      toast.success('Account deleted successfully');
      setDeletingAccount(null);
    } catch (error) {
      toast.error(getErrorMessage(error));
    }
  };

  const handleSubmit = async (data: CreateAccountRequest) => {
    if (!activeHousehold) return;

    try {
      if (editingAccount) {
        await updateAccount(editingAccount.id, data);
        toast.success('Account updated successfully');
      } else {
        await createAccount(activeHousehold.id, data);
        toast.success('Account created successfully');
      }
    } catch (error) {
      toast.error(getErrorMessage(error));
      throw error;
    }
  };

  // Group accounts by category
  const assetAccounts = accounts.filter(
    (acc) => getAccountCategory(acc.accountType) === 'Asset'
  );
  const liabilityAccounts = accounts.filter(
    (acc) => getAccountCategory(acc.accountType) === 'Liability'
  );

  // Calculate totals
  const totalAssets = assetAccounts.reduce((sum, acc) => sum + acc.currentBalance, 0);
  const totalLiabilities = liabilityAccounts.reduce(
    (sum, acc) => sum + Math.abs(acc.currentBalance),
    0
  );
  const netWorth = totalAssets - totalLiabilities;

  if (!activeHousehold) {
    return (
      <div className="p-6">
        <EmptyState
          icon={Wallet}
          title="No Household Selected"
          description="Please select a household to view accounts"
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
          <h1 className="text-2xl font-bold text-gray-900">Accounts</h1>
          <p className="text-gray-600 mt-1">Manage your financial accounts</p>
        </div>
        <Button variant="primary" onClick={handleCreate}>
          <Plus className="w-5 h-5 mr-2" />
          Add Account
        </Button>
      </div>

      {/* Summary Cards */}
      {accounts.length > 0 && (
        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div className="bg-gradient-to-br from-blue-500 to-blue-600 rounded-lg p-6 text-white">
            <h3 className="text-sm font-medium opacity-90">Total Assets</h3>
            <p className="text-3xl font-bold mt-2">{formatCurrency(totalAssets)}</p>
          </div>
          <div className="bg-gradient-to-br from-red-500 to-red-600 rounded-lg p-6 text-white">
            <h3 className="text-sm font-medium opacity-90">Total Liabilities</h3>
            <p className="text-3xl font-bold mt-2">{formatCurrency(totalLiabilities)}</p>
          </div>
          <div className="bg-gradient-to-br from-green-500 to-green-600 rounded-lg p-6 text-white">
            <h3 className="text-sm font-medium opacity-90">Net Worth</h3>
            <p className="text-3xl font-bold mt-2">{formatCurrency(netWorth)}</p>
          </div>
        </div>
      )}

      {/* Accounts List */}
      {accounts.length === 0 ? (
        <EmptyState
          icon={Wallet}
          title="No accounts yet"
          description="Create your first account to start tracking your finances"
          action={{
            label: 'Add Account',
            onClick: handleCreate,
          }}
        />
      ) : (
        <div className="space-y-6">
          {/* Assets */}
          {assetAccounts.length > 0 && (
            <div>
              <h2 className="text-lg font-semibold text-gray-900 mb-4">
                Assets ({assetAccounts.length})
              </h2>
              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
                {assetAccounts.map((account) => (
                  <AccountCard
                    key={account.id}
                    account={account}
                    onEdit={handleEdit}
                    onDelete={handleDelete}
                  />
                ))}
              </div>
            </div>
          )}

          {/* Liabilities */}
          {liabilityAccounts.length > 0 && (
            <div>
              <h2 className="text-lg font-semibold text-gray-900 mb-4">
                Liabilities ({liabilityAccounts.length})
              </h2>
              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
                {liabilityAccounts.map((account) => (
                  <AccountCard
                    key={account.id}
                    account={account}
                    onEdit={handleEdit}
                    onDelete={handleDelete}
                  />
                ))}
              </div>
            </div>
          )}
        </div>
      )}

      {/* Create/Edit Modal */}
      <AccountFormModal
        isOpen={isModalOpen}
        onClose={() => {
          setIsModalOpen(false);
          setEditingAccount(null);
        }}
        onSubmit={handleSubmit}
        account={editingAccount || undefined}
        mode={editingAccount ? 'edit' : 'create'}
      />

      {/* Delete Confirmation */}
      <ConfirmDialog
        isOpen={!!deletingAccount}
        onConfirm={confirmDelete}
        onCancel={() => setDeletingAccount(null)}
        title="Delete Account"
        message={`Are you sure you want to delete "${deletingAccount?.name}"? This will also delete all associated transactions. This action cannot be undone.`}
        variant="danger"
        confirmLabel="Delete"
      />
    </div>
  );
};
