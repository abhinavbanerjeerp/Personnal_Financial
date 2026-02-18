import React, { useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { Modal, Input, Select, Button } from '../../../shared/components';
import type { Account, CreateAccountRequest } from '../../../shared/types';

interface AccountFormModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (data: CreateAccountRequest) => Promise<void>;
  account?: Account;
  mode: 'create' | 'edit';
}

const accountTypeOptions = [
  { value: 'Checking', label: 'Checking Account' },
  { value: 'Savings', label: 'Savings Account' },
  { value: 'CreditCard', label: 'Credit Card' },
  { value: 'Investment', label: 'Investment Account' },
  { value: 'Loan', label: 'Loan' },
];

export const AccountFormModal: React.FC<AccountFormModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  account,
  mode,
}) => {
  const {
    register,
    handleSubmit,
    watch,
    formState: { errors, isSubmitting },
    reset,
  } = useForm<any>({
    defaultValues: account
      ? {
          name: account.name,
          accountType: account.accountType,
          currentBalance: account.currentBalance,
          currency: account.currency,
        }
      : {
          currency: 'USD',
          currentBalance: 0,
        },
  });

  const accountType = watch('accountType');

  useEffect(() => {
    if (isOpen) {
      reset(
        account
          ? {
              name: account.name,
              accountType: account.accountType,
              currentBalance: account.currentBalance,
              currency: account.currency,
              institution: account.institution,
              accountNumber: account.accountNumber,
              creditLimit: account.creditLimit,
              interestRate: account.interestRate,
            }
          : {
              currency: 'USD',
              currentBalance: 0,
            }
      );
    }
  }, [isOpen, account, reset]);

  const handleFormSubmit = async (data: any) => {
    await onSubmit(data as CreateAccountRequest);
    reset();
    onClose();
  };

  return (
    <Modal
      isOpen={isOpen}
      onClose={onClose}
      title={mode === 'create' ? 'Create Account' : 'Edit Account'}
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
          <Input
            label="Account Name"
            {...register('name')}
            error={errors.name?.message as string}
            placeholder="e.g., Chase Checking"
          />

          <Select
            label="Account Type"
            {...register('accountType')}
            options={accountTypeOptions}
            placeholder="Select type"
            error={errors.accountType?.message as string}
          />

          <Input
            label="Institution (optional)"
            {...register('institution')}
            error={errors.institution?.message as string}
            placeholder="e.g., Chase Bank"
          />

          <Input
            label="Account Number (optional)"
            {...register('accountNumber')}
            error={errors.accountNumber?.message as string}
            placeholder="Last 4 digits"
          />

          <Input
            label="Current Balance"
            type="number"
            step="0.01"
            {...register('currentBalance', { valueAsNumber: true })}
            error={errors.currentBalance?.message as string}
            placeholder="0.00"
          />

          <Input
            label="Currency"
            {...register('currency')}
            error={errors.currency?.message as string}
            placeholder="USD"
            helperText="3-letter currency code"
          />

          {accountType === 'CreditCard' && (
            <Input
              label="Credit Limit (optional)"
              type="number"
              step="0.01"
              {...register('creditLimit', { valueAsNumber: true })}
              error={errors.creditLimit?.message as string}
              placeholder="0.00"
            />
          )}

          {(accountType === 'Loan' || accountType === 'Savings') && (
            <Input
              label="Interest Rate % (optional)"
              type="number"
              step="0.01"
              {...register('interestRate', { valueAsNumber: true })}
              error={errors.interestRate?.message as string}
              placeholder="0.00"
            />
          )}
        </div>
      </form>
    </Modal>
  );
};
