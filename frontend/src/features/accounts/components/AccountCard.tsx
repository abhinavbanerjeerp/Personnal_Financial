import React from 'react';
import { Edit2, Trash2, CreditCard, Wallet } from 'lucide-react';
import { Card, Badge } from '../../../shared/components';
import { formatCurrency, formatAccountType, getAccountCategory } from '../../../shared/utils';
import type { Account } from '../../../shared/types';

interface AccountCardProps {
  account: Account;
  onEdit: (account: Account) => void;
  onDelete: (account: Account) => void;
  onClick?: (account: Account) => void;
}

export const AccountCard: React.FC<AccountCardProps> = ({
  account,
  onEdit,
  onDelete,
  onClick,
}) => {
  const category = getAccountCategory(account.accountType);
  const isLiability = category === 'Liability';

  const getAccountIcon = () => {
    if (account.accountType === 'CreditCard') {
      return <CreditCard className="w-6 h-6" />;
    }
    return <Wallet className="w-6 h-6" />;
  };

  return (
    <div
      className={`${onClick ? 'cursor-pointer' : ''}`}
      onClick={() => onClick?.(account)}
    >
    <Card className="hover:shadow-md transition-shadow">
      <div className="flex items-start justify-between mb-4">
        <div className="flex items-center gap-3">
          <div className={`p-3 rounded-lg ${isLiability ? 'bg-red-100 text-red-600' : 'bg-blue-100 text-blue-600'}`}>
            {getAccountIcon()}
          </div>
          <div>
            <h3 className="font-semibold text-gray-900">{account.name}</h3>
            <p className="text-sm text-gray-500">
              {formatAccountType(account.accountType)}
            </p>
          </div>
        </div>

        <div className="flex gap-2" onClick={(e) => e.stopPropagation()}>
          <button
            onClick={() => onEdit(account)}
            className="p-2 text-gray-500 hover:text-blue-600 hover:bg-blue-50 rounded-lg transition-colors"
            title="Edit account"
          >
            <Edit2 className="w-4 h-4" />
          </button>
          <button
            onClick={() => onDelete(account)}
            className="p-2 text-gray-500 hover:text-red-600 hover:bg-red-50 rounded-lg transition-colors"
            title="Delete account"
          >
            <Trash2 className="w-4 h-4" />
          </button>
        </div>
      </div>

      <div className="space-y-2">
        <div className="flex justify-between items-center">
          <span className="text-sm text-gray-600">Current Balance</span>
          <span className={`text-2xl font-bold ${isLiability ? 'text-red-600' : 'text-green-600'}`}>
            {formatCurrency(account.currentBalance, account.currency)}
          </span>
        </div>

        {account.institution && (
          <div className="flex justify-between items-center text-sm">
            <span className="text-gray-600">Institution</span>
            <span className="text-gray-900">{account.institution}</span>
          </div>
        )}

        {account.accountNumber && (
          <div className="flex justify-between items-center text-sm">
            <span className="text-gray-600">Account Number</span>
            <span className="text-gray-900">****{account.accountNumber.slice(-4)}</span>
          </div>
        )}

        {account.creditLimit && (
          <div className="flex justify-between items-center text-sm">
            <span className="text-gray-600">Credit Limit</span>
            <span className="text-gray-900">
              {formatCurrency(account.creditLimit, account.currency)}
            </span>
          </div>
        )}

        <div className="pt-2 border-t border-gray-200">
          <Badge
            variant={account.isActive ? 'success' : 'default'}
            size="sm"
          >
            {account.isActive ? 'Active' : 'Inactive'}
          </Badge>
        </div>
      </div>
    </Card>
    </div>
  );
};
