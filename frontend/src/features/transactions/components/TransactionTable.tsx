import React from 'react';
import { Edit2, Trash2, ArrowRight } from 'lucide-react';
import { Table, Badge, type Column } from '../../../shared/components';
import {
  formatCurrency,
  formatDate,
  getTransactionTypeColor,
  formatTransactionType,
} from '../../../shared/utils';
import type { Transaction } from '../../../shared/types';

interface TransactionTableProps {
  transactions: Transaction[];
  loading: boolean;
  onEdit: (transaction: Transaction) => void;
  onDelete: (transaction: Transaction) => void;
  onEmptyAction: () => void;
}

export const TransactionTable: React.FC<TransactionTableProps> = ({
  transactions,
  loading,
  onEdit,
  onDelete,
  onEmptyAction,
}) => {
  const columns: Column<Transaction>[] = [
    {
      header: 'Date',
      accessor: 'transactionDate',
      sortable: true,
      render: (txn) => formatDate(txn.transactionDate, 'medium'),
    },
    {
      header: 'Description',
      accessor: 'description',
      sortable: true,
      render: (txn) => (
        <div>
          <p className="font-medium text-gray-900">{txn.description}</p>
          {txn.payeePayor && (
            <p className="text-sm text-gray-500">{txn.payeePayor}</p>
          )}
        </div>
      ),
    },
    {
      header: 'Account',
      accessor: 'account',
      render: (txn) => (
        <span className="text-sm text-gray-700">{txn.account?.name || 'N/A'}</span>
      ),
    },
    {
      header: 'Category',
      accessor: 'category',
      render: (txn) => (
        <Badge variant="default" size="sm">
          {txn.category?.name || 'Uncategorized'}
        </Badge>
      ),
    },
    {
      header: 'Type',
      accessor: 'type',
      sortable: true,
      render: (txn) => {
        if (txn.type === 'Transfer') {
          return (
            <div className="flex items-center gap-1 text-blue-600">
              <ArrowRight className="w-4 h-4" />
              <span className="text-sm">Transfer</span>
            </div>
          );
        }
        return (
          <span className={`text-sm font-medium ${getTransactionTypeColor(txn.type)}`}>
            {formatTransactionType(txn.type)}
          </span>
        );
      },
    },
    {
      header: 'Amount',
      accessor: 'amount',
      sortable: true,
      className: 'text-right',
      render: (txn) => (
        <span className={`font-semibold ${getTransactionTypeColor(txn.type)}`}>
          {txn.type === 'Debit' ? '-' : '+'}
          {formatCurrency(txn.amount)}
        </span>
      ),
    },
    {
      header: 'Actions',
      accessor: 'id',
      className: 'text-right',
      render: (txn) => (
        <div className="flex gap-2 justify-end">
          <button
            onClick={(e) => {
              e.stopPropagation();
              onEdit(txn);
            }}
            className="p-1 text-gray-500 hover:text-blue-600 hover:bg-blue-50 rounded transition-colors"
            title="Edit"
          >
            <Edit2 className="w-4 h-4" />
          </button>
          <button
            onClick={(e) => {
              e.stopPropagation();
              onDelete(txn);
            }}
            className="p-1 text-gray-500 hover:text-red-600 hover:bg-red-50 rounded transition-colors"
            title="Delete"
          >
            <Trash2 className="w-4 h-4" />
          </button>
        </div>
      ),
    },
  ];

  return (
    <Table
      columns={columns}
      data={transactions}
      loading={loading}
      keyExtractor={(txn) => txn.id}
      emptyState={{
        icon: ArrowRight,
        title: 'No transactions yet',
        description: 'Start tracking your finances by adding your first transaction',
        action: {
          label: 'Add Transaction',
          onClick: onEmptyAction,
        },
      }}
    />
  );
};
