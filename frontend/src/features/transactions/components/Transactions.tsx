import React, { useEffect, useState } from 'react';
import { Plus, ArrowLeftRight, Filter, ChevronLeft, ChevronRight } from 'lucide-react';
import toast from 'react-hot-toast';
import { useTransactionStore } from '../../../stores/transactionStore';
import { useAccountStore } from '../../../stores/accountStore';
import { useCategoryStore } from '../../../stores/categoryStore';
import { useHouseholdStore } from '../../../stores/householdStore';
import { Button, EmptyState, Spinner, ConfirmDialog, Card } from '../../../shared/components';
import { TransactionTable } from './TransactionTable';
import { TransactionFormModal } from './TransactionFormModal';
import { TransferFormModal } from './TransferFormModal';
import { TransactionFilters } from './TransactionFilters';
import { getErrorMessage, formatCurrency } from '../../../shared/utils';
import type {
  Transaction,
  CreateTransactionRequest,
  CreateTransferRequest,
  TransactionFilter,
} from '../../../shared/types';

export const Transactions: React.FC = () => {
  const { activeHousehold } = useHouseholdStore();
  const { accounts, fetchAccounts } = useAccountStore();
  const { categories, fetchCategories } = useCategoryStore();
  const {
    transactions,
    totalCount,
    currentPage,
    totalPages,
    filters,
    isLoading,
    fetchTransactions,
    createTransaction,
    createTransfer,
    updateTransaction,
    deleteTransaction,
    setFilters,
    setPage,
  } = useTransactionStore();

  const [isTransactionModalOpen, setIsTransactionModalOpen] = useState(false);
  const [isTransferModalOpen, setIsTransferModalOpen] = useState(false);
  const [showFilters, setShowFilters] = useState(false);
  const [editingTransaction, setEditingTransaction] = useState<Transaction | null>(null);
  const [deletingTransaction, setDeletingTransaction] = useState<Transaction | null>(null);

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
        fetchCategories(activeHousehold.id),
        fetchTransactions(),
      ]);
    } catch (error) {
      toast.error(getErrorMessage(error));
    }
  };

  const handleCreateTransaction = () => {
    setEditingTransaction(null);
    setIsTransactionModalOpen(true);
  };

  const handleCreateTransfer = () => {
    setIsTransferModalOpen(true);
  };

  const handleEdit = (transaction: Transaction) => {
    if (transaction.type === 'Transfer') {
      toast.error('Transfer transactions cannot be edited directly');
      return;
    }
    setEditingTransaction(transaction);
    setIsTransactionModalOpen(true);
  };

  const handleDelete = (transaction: Transaction) => {
    setDeletingTransaction(transaction);
  };

  const confirmDelete = async () => {
    if (!deletingTransaction) return;

    try {
      await deleteTransaction(deletingTransaction.id);
      toast.success('Transaction deleted successfully');
      setDeletingTransaction(null);
    } catch (error) {
      toast.error(getErrorMessage(error));
    }
  };

  const handleSubmitTransaction = async (data: CreateTransactionRequest) => {
    try {
      if (editingTransaction) {
        await updateTransaction(editingTransaction.id, data);
        toast.success('Transaction updated successfully');
      } else {
        await createTransaction(data);
        toast.success('Transaction created successfully');
      }
    } catch (error) {
      toast.error(getErrorMessage(error));
      throw error;
    }
  };

  const handleSubmitTransfer = async (data: CreateTransferRequest) => {
    try {
      await createTransfer(data);
      toast.success('Transfer created successfully');
    } catch (error) {
      toast.error(getErrorMessage(error));
      throw error;
    }
  };

  const handleFilterChange = (newFilters: Partial<TransactionFilter>) => {
    setFilters(newFilters);
  };

  const handleClearFilters = () => {
    setFilters({
      page: 1,
      pageSize: 20,
      sortBy: 'transactionDate',
      sortDescending: true,
    });
  };

  // Calculate stats
  const totalIncome = transactions
    .filter((t) => t.type === 'Credit')
    .reduce((sum, t) => sum + t.amount, 0);
  const totalExpenses = transactions
    .filter((t) => t.type === 'Debit')
    .reduce((sum, t) => sum + t.amount, 0);
  const netCashFlow = totalIncome - totalExpenses;

  if (!activeHousehold) {
    return (
      <div className="p-6">
        <EmptyState
          icon={ArrowLeftRight}
          title="No Household Selected"
          description="Please select a household to view transactions"
          action={undefined}
        />
      </div>
    );
  }

  if (isLoading && transactions.length === 0 && !showFilters) {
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
          <h1 className="text-2xl font-bold text-gray-900">Transactions</h1>
          <p className="text-gray-600 mt-1">Track all your financial activity</p>
        </div>
        <div className="flex gap-2">
          <Button variant="secondary" onClick={() => setShowFilters(!showFilters)}>
            <Filter className="w-5 h-5 mr-2" />
            {showFilters ? 'Hide' : 'Show'} Filters
          </Button>
          <Button variant="secondary" onClick={handleCreateTransfer}>
            <ArrowLeftRight className="w-5 h-5 mr-2" />
            Transfer
          </Button>
          <Button variant="primary" onClick={handleCreateTransaction}>
            <Plus className="w-5 h-5 mr-2" />
            Add Transaction
          </Button>
        </div>
      </div>

      {/* Stats Cards */}
      {transactions.length > 0 && (
        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <Card className="bg-gradient-to-br from-green-500 to-green-600 text-white">
            <h3 className="text-sm font-medium opacity-90">Total Income</h3>
            <p className="text-3xl font-bold mt-2">{formatCurrency(totalIncome)}</p>
          </Card>
          <Card className="bg-gradient-to-br from-red-500 to-red-600 text-white">
            <h3 className="text-sm font-medium opacity-90">Total Expenses</h3>
            <p className="text-3xl font-bold mt-2">{formatCurrency(totalExpenses)}</p>
          </Card>
          <Card
            className={`bg-gradient-to-br ${
              netCashFlow >= 0
                ? 'from-blue-500 to-blue-600'
                : 'from-orange-500 to-orange-600'
            } text-white`}
          >
            <h3 className="text-sm font-medium opacity-90">Net Cash Flow</h3>
            <p className="text-3xl font-bold mt-2">{formatCurrency(netCashFlow)}</p>
          </Card>
        </div>
      )}

      {/* Filters */}
      {showFilters && (
        <TransactionFilters
          filters={filters}
          accounts={accounts}
          categories={categories}
          onFilterChange={handleFilterChange}
          onClearFilters={handleClearFilters}
        />
      )}

      {/* Transactions Table */}
      <Card>
        <TransactionTable
          transactions={transactions}
          loading={isLoading}
          onEdit={handleEdit}
          onDelete={handleDelete}
          onEmptyAction={handleCreateTransaction}
        />

        {/* Pagination */}
        {totalPages > 1 && (
          <div className="flex items-center justify-between px-6 py-4 border-t border-gray-200">
            <p className="text-sm text-gray-700">
              Showing <span className="font-medium">{(currentPage - 1) * filters.pageSize! + 1}</span> to{' '}
              <span className="font-medium">
                {Math.min(currentPage * filters.pageSize!, totalCount)}
              </span>{' '}
              of <span className="font-medium">{totalCount}</span> results
            </p>
            <div className="flex gap-2">
              <Button
                variant="secondary"
                size="sm"
                onClick={() => setPage(currentPage - 1)}
                disabled={currentPage === 1}
              >
                <ChevronLeft className="w-4 h-4 mr-1" />
                Previous
              </Button>
              <div className="flex items-center gap-1">
                {Array.from({ length: Math.min(totalPages, 5) }, (_, i) => {
                  const page = i + 1;
                  return (
                    <button
                      key={page}
                      onClick={() => setPage(page)}
                      className={`px-3 py-1 rounded text-sm font-medium transition-colors ${
                        currentPage === page
                          ? 'bg-blue-600 text-white'
                          : 'text-gray-700 hover:bg-gray-100'
                      }`}
                    >
                      {page}
                    </button>
                  );
                })}
              </div>
              <Button
                variant="secondary"
                size="sm"
                onClick={() => setPage(currentPage + 1)}
                disabled={currentPage === totalPages}
              >
                Next
                <ChevronRight className="w-4 h-4 ml-1" />
              </Button>
            </div>
          </div>
        )}
      </Card>

      {/* Create/Edit Transaction Modal */}
      <TransactionFormModal
        isOpen={isTransactionModalOpen}
        onClose={() => {
          setIsTransactionModalOpen(false);
          setEditingTransaction(null);
        }}
        onSubmit={handleSubmitTransaction}
        transaction={editingTransaction || undefined}
        accounts={accounts}
        categories={categories}
        mode={editingTransaction ? 'edit' : 'create'}
      />

      {/* Transfer Modal */}
      <TransferFormModal
        isOpen={isTransferModalOpen}
        onClose={() => setIsTransferModalOpen(false)}
        onSubmit={handleSubmitTransfer}
        accounts={accounts}
      />

      {/* Delete Confirmation */}
      <ConfirmDialog
        isOpen={!!deletingTransaction}
        onConfirm={confirmDelete}
        onCancel={() => setDeletingTransaction(null)}
        title="Delete Transaction"
        message={`Are you sure you want to delete this transaction? This action cannot be undone.`}
        variant="danger"
        confirmLabel="Delete"
      />
    </div>
  );
};
