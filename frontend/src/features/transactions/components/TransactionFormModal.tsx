import React, { useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { Modal, Input, Select, DatePicker, Button } from '../../../shared/components';
import { formatDate } from '../../../shared/utils';
import type {
  Transaction,
  CreateTransactionRequest,
  Account,
  Category,
} from '../../../shared/types';

interface TransactionFormModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (data: CreateTransactionRequest) => Promise<void>;
  transaction?: Transaction;
  accounts: Account[];
  categories: Category[];
  mode: 'create' | 'edit';
}

export const TransactionFormModal: React.FC<TransactionFormModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  transaction,
  accounts,
  categories,
  mode,
}) => {
  const {
    register,
    handleSubmit,
    watch,
    formState: { errors, isSubmitting },
    reset,
  } = useForm<any>({
    defaultValues: transaction
      ? {
          accountId: transaction.accountId,
          amount: transaction.amount,
          type: transaction.type as 'Debit' | 'Credit',
          categoryId: transaction.categoryId,
          transactionDate: formatDate(transaction.transactionDate, 'iso'),
          description: transaction.description,
          notes: transaction.notes,
          payeePayor: transaction.payeePayor,
        }
      : {
          type: 'Debit' as const,
          transactionDate: formatDate(new Date(), 'iso'),
        },
  });

  const transactionType = watch('type');

  // Filter categories by type
  const filteredCategories = categories.filter((cat) => {
    if (transactionType === 'Debit') return cat.type === 'Expense';
    if (transactionType === 'Credit') return cat.type === 'Income';
    return true;
  });

  useEffect(() => {
    if (isOpen) {
      reset(
        transaction
          ? {
              accountId: transaction.accountId,
              amount: transaction.amount,
              type: transaction.type as 'Debit' | 'Credit',
              categoryId: transaction.categoryId,
              transactionDate: formatDate(transaction.transactionDate, 'iso'),
              description: transaction.description,
              notes: transaction.notes,
              payeePayor: transaction.payeePayor,
            }
          : {
              type: 'Debit' as const,
              transactionDate: formatDate(new Date(), 'iso'),
            }
      );
    }
  }, [isOpen, transaction, reset]);

  const handleFormSubmit = async (data: any) => {
    await onSubmit(data as CreateTransactionRequest);
    reset();
    onClose();
  };

  return (
    <Modal
      isOpen={isOpen}
      onClose={onClose}
      title={mode === 'create' ? 'Create Transaction' : 'Edit Transaction'}
      size="lg"
      footer={
        <>
          <Button variant="secondary" onClick={onClose} disabled={isSubmitting}>
            Cancel
          </Button>
          <Button
            variant="primary"
            onClick={handleSubmit(handleFormSubmit)}
            isLoading={isSubmitting}
          >
            {mode === 'create' ? 'Create' : 'Save'}
          </Button>
        </>
      }
    >
      <form className="space-y-4">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <Select
            label="Account"
            {...register('accountId')}
            options={accounts.map((acc) => ({
              value: acc.id,
              label: acc.name,
            }))}
            placeholder="Select account"
            error={errors.accountId?.message as string}
          />

          <Select
            label="Type"
            {...register('type')}
            options={[
              { value: 'Debit', label: 'Expense (Debit)' },
              { value: 'Credit', label: 'Income (Credit)' },
            ]}
            error={errors.type?.message as string}
          />

          <Input
            label="Amount"
            type="number"
            step="0.01"
            {...register('amount', { valueAsNumber: true })}
            error={errors.amount?.message as string}
            placeholder="0.00"
          />

          <DatePicker
            label="Transaction Date"
            {...register('transactionDate')}
            error={errors.transactionDate?.message as string}
          />

          <Select
            label="Category"
            {...register('categoryId')}
            options={filteredCategories.map((cat) => ({
              value: cat.id,
              label: cat.name,
            }))}
            placeholder="Select category"
            error={errors.categoryId?.message as string}
          />

          <Input
            label="Payee/Payor (optional)"
            {...register('payeePayor')}
            error={errors.payeePayor?.message as string}
            placeholder="e.g., Walmart, Amazon"
          />
        </div>

        <Input
          label="Description"
          {...register('description')}
          error={errors.description?.message as string}
          placeholder="e.g., Weekly groceries"
        />

        <div className="space-y-2">
          <label className="block text-sm font-medium text-gray-700">
            Notes (optional)
          </label>
          <textarea
            {...register('notes')}
            className="w-full px-3 py-2 border border-gray-300 rounded-lg shadow-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
            rows={3}
            placeholder="Additional notes..."
          />
          {errors.notes && (
            <p className="text-sm text-red-600">{String(errors.notes.message || '')}</p>
          )}
        </div>
      </form>
    </Modal>
  );
};
