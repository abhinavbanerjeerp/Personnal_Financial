import React from 'react';
import { useForm } from 'react-hook-form';
import { Modal, Input, Select, DatePicker, Button } from '../../../shared/components';
import { formatDate } from '../../../shared/utils';
import type { CreateTransferRequest, Account } from '../../../shared/types';

interface TransferFormModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (data: CreateTransferRequest) => Promise<void>;
  accounts: Account[];
}

export const TransferFormModal: React.FC<TransferFormModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  accounts,
}) => {
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
    reset,
  } = useForm<any>({
    defaultValues: {
      transferDate: formatDate(new Date(), 'iso'),
    },
  });

  const handleFormSubmit = async (data: any) => {
    await onSubmit(data as CreateTransferRequest);
    reset();
    onClose();
  };

  const handleClose = () => {
    reset();
    onClose();
  };

  return (
    <Modal
      isOpen={isOpen}
      onClose={handleClose}
      title="Create Transfer"
      size="lg"
      footer={
        <>
          <Button variant="secondary" onClick={handleClose} disabled={isSubmitting}>
            Cancel
          </Button>
          <Button
            variant="primary"
            onClick={handleSubmit(handleFormSubmit)}
            isLoading={isSubmitting}
          >
            Create Transfer
          </Button>
        </>
      }
    >
      <form className="space-y-4">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <Select
            label="From Account"
            {...register('fromAccountId')}
            options={accounts.map((acc) => ({
              value: acc.id,
              label: acc.name,
            }))}
            placeholder="Select account"
            error={errors.fromAccountId?.message as string}
          />

          <Select
            label="To Account"
            {...register('toAccountId')}
            options={accounts.map((acc) => ({
              value: acc.id,
              label: acc.name,
            }))}
            placeholder="Select account"
            error={errors.toAccountId?.message as string}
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
            label="Transfer Date"
            {...register('transferDate')}
            error={errors.transferDate?.message as string}
          />
        </div>

        <div className="space-y-2">
          <label className="block text-sm font-medium text-gray-700">
            Notes (optional)
          </label>
          <textarea
            {...register('notes')}
            className="w-full px-3 py-2 border border-gray-300 rounded-lg shadow-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
            rows={3}
            placeholder="e.g., Transfer to savings"
          />
          {errors.notes && (
            <p className="text-sm text-red-600">{String(errors.notes.message || '')}</p>
          )}
        </div>
      </form>
    </Modal>
  );
};
