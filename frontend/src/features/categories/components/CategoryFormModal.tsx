import React, { useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { Modal, Input, Select, Button } from '../../../shared/components';
import type { Category, CreateCategoryRequest, CategoryType } from '../../../shared/types';

interface CategoryFormModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (data: CreateCategoryRequest) => Promise<void>;
  category?: Category;
  mode: 'create' | 'edit';
}

export const CategoryFormModal: React.FC<CategoryFormModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  category,
  mode,
}) => {
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
    reset,
  } = useForm<any>({
    defaultValues: category
      ? {
          name: category.name,
          type: category.type as CategoryType,
          icon: category.icon,
          color: category.color,
        }
      : {
          type: 'Expense' as CategoryType,
        },
  });

  useEffect(() => {
    if (isOpen) {
      reset(
        category
          ? {
              name: category.name,
              type: category.type as CategoryType,
              icon: category.icon,
              color: category.color,
            }
          : {
              type: 'Expense' as CategoryType,
            }
      );
    }
  }, [isOpen, category, reset]);

  const handleFormSubmit = async (data: any) => {
    await onSubmit(data as CreateCategoryRequest);
    reset();
    onClose();
  };

  return (
    <Modal
      isOpen={isOpen}
      onClose={onClose}
      title={mode === 'create' ? 'Create Category' : 'Edit Category'}
      size="md"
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
        <Input
          label="Category Name"
          {...register('name')}
          error={errors.name?.message as string}
          placeholder="e.g., Groceries, Salary"
        />

        <Select
          label="Type"
          {...register('type')}
          options={[
            { value: 'Income', label: 'Income' },
            { value: 'Expense', label: 'Expense' },
          ]}
          error={errors.type?.message as string}
        />

        <Input
          label="Icon (optional)"
          {...register('icon')}
          error={errors.icon?.message as string}
          placeholder="e.g., 🍕, 💰"
          helperText="Enter an emoji to represent this category"
        />

        <Input
          label="Color (optional)"
          type="color"
          {...register('color')}
          error={errors.color?.message as string}
          helperText="Pick a color for this category"
        />
      </form>
    </Modal>
  );
};
