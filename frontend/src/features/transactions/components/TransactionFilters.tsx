import React from 'react';
import { X } from 'lucide-react';
import { Input, Select, DatePicker, Button } from '../../../shared/components';
import type { Account, Category, TransactionFilter } from '../../../shared/types';

interface TransactionFiltersProps {
  filters: TransactionFilter;
  accounts: Account[];
  categories: Category[];
  onFilterChange: (filters: Partial<TransactionFilter>) => void;
  onClearFilters: () => void;
}

export const TransactionFilters: React.FC<TransactionFiltersProps> = ({
  filters,
  accounts,
  categories,
  onFilterChange,
  onClearFilters,
}) => {
  const hasActiveFilters =
    filters.accountId ||
    filters.categoryId ||
    filters.type ||
    filters.startDate ||
    filters.endDate ||
    filters.searchTerm;

  return (
    <div className="bg-white p-4 rounded-lg border border-gray-200 space-y-4">
      <div className="flex items-center justify-between">
        <h3 className="text-sm font-semibold text-gray-900">Filters</h3>
        {hasActiveFilters && (
          <Button variant="ghost" size="sm" onClick={onClearFilters}>
            <X className="w-4 h-4 mr-1" />
            Clear All
          </Button>
        )}
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        <Input
          label="Search"
          placeholder="Search description..."
          value={filters.searchTerm || ''}
          onChange={(e) => onFilterChange({ searchTerm: e.target.value })}
        />

        <Select
          label="Account"
          value={filters.accountId || ''}
          onChange={(e) => onFilterChange({ accountId: e.target.value || undefined })}
          options={[
            { value: '', label: 'All Accounts' },
            ...accounts.map((acc) => ({ value: acc.id, label: acc.name })),
          ]}
        />

        <Select
          label="Category"
          value={filters.categoryId || ''}
          onChange={(e) => onFilterChange({ categoryId: e.target.value || undefined })}
          options={[
            { value: '', label: 'All Categories' },
            ...categories.map((cat) => ({ value: cat.id, label: cat.name })),
          ]}
        />

        <Select
          label="Type"
          value={filters.type || ''}
          onChange={(e) => onFilterChange({ type: e.target.value as any })}
          options={[
            { value: '', label: 'All Types' },
            { value: 'Debit', label: 'Expense' },
            { value: 'Credit', label: 'Income' },
            { value: 'Transfer', label: 'Transfer' },
          ]}
        />

        <DatePicker
          label="Start Date"
          value={filters.startDate || ''}
          onChange={(e) => onFilterChange({ startDate: e.target.value || undefined })}
        />

        <DatePicker
          label="End Date"
          value={filters.endDate || ''}
          onChange={(e) => onFilterChange({ endDate: e.target.value || undefined })}
        />
      </div>
    </div>
  );
};
