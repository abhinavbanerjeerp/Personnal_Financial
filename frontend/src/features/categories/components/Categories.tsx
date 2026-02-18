import React, { useEffect, useState } from 'react';
import { Plus, Filter } from 'lucide-react';
import toast from 'react-hot-toast';
import { useCategoryStore } from '../../../stores/categoryStore';
import { useHouseholdStore } from '../../../stores/householdStore';
import { Button, EmptyState, Spinner, ConfirmDialog } from '../../../shared/components';
import { CategoryCard } from './CategoryCard';
import { CategoryFormModal } from './CategoryFormModal';
import { getErrorMessage } from '../../../shared/utils';
import type { Category, CreateCategoryRequest, CategoryType } from '../../../shared/types';

export const Categories: React.FC = () => {
  const { activeHousehold } = useHouseholdStore();
  const { categories, isLoading, fetchCategories, createCategory, updateCategory, deleteCategory } =
    useCategoryStore();

  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingCategory, setEditingCategory] = useState<Category | null>(null);
  const [deletingCategory, setDeletingCategory] = useState<Category | null>(null);
  const [filterType, setFilterType] = useState<CategoryType | 'all'>('all');

  useEffect(() => {
    if (activeHousehold) {
      loadCategories();
    }
  }, [activeHousehold]);

  const loadCategories = async () => {
    if (!activeHousehold) return;
    try {
      await fetchCategories(activeHousehold.id);
    } catch (error) {
      toast.error(getErrorMessage(error));
    }
  };

  const handleCreate = () => {
    setEditingCategory(null);
    setIsModalOpen(true);
  };

  const handleEdit = (category: Category) => {
    setEditingCategory(category);
    setIsModalOpen(true);
  };

  const handleDelete = (category: Category) => {
    setDeletingCategory(category);
  };

  const confirmDelete = async () => {
    if (!deletingCategory) return;

    try {
      await deleteCategory(deletingCategory.id);
      toast.success('Category deleted successfully');
      setDeletingCategory(null);
    } catch (error) {
      toast.error(getErrorMessage(error));
    }
  };

  const handleSubmit = async (data: CreateCategoryRequest) => {
    if (!activeHousehold) return;

    try {
      if (editingCategory) {
        await updateCategory(editingCategory.id, data);
        toast.success('Category updated successfully');
      } else {
        await createCategory(activeHousehold.id, data);
        toast.success('Category created successfully');
      }
    } catch (error) {
      toast.error(getErrorMessage(error));
      throw error;
    }
  };

  const filteredCategories = categories.filter((cat) => {
    if (filterType === 'all') return true;
    return cat.type === filterType;
  });

  const incomeCategories = filteredCategories.filter((cat) => cat.type === 'Income');
  const expenseCategories = filteredCategories.filter((cat) => cat.type === 'Expense');

  if (!activeHousehold) {
    return (
      <div className="p-6">
        <EmptyState
          icon={Filter}
          title="No Household Selected"
          description="Please select a household to view categories"
          action={undefined}
        />
      </div>
    );
  }

  if (isLoading && categories.length === 0) {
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
          <h1 className="text-2xl font-bold text-gray-900">Categories</h1>
          <p className="text-gray-600 mt-1">
            Organize your transactions with categories
          </p>
        </div>
        <Button variant="primary" onClick={handleCreate}>
          <Plus className="w-5 h-5 mr-2" />
          Add Category
        </Button>
      </div>

      {/* Filter Tabs */}
      <div className="flex gap-2 border-b border-gray-200">
        <button
          onClick={() => setFilterType('all')}
          className={`px-4 py-2 font-medium transition-colors ${
            filterType === 'all'
              ? 'text-blue-600 border-b-2 border-blue-600'
              : 'text-gray-600 hover:text-gray-900'
          }`}
        >
          All ({categories.length})
        </button>
        <button
          onClick={() => setFilterType('Income')}
          className={`px-4 py-2 font-medium transition-colors ${
            filterType === 'Income'
              ? 'text-blue-600 border-b-2 border-blue-600'
              : 'text-gray-600 hover:text-gray-900'
          }`}
        >
          Income ({incomeCategories.length})
        </button>
        <button
          onClick={() => setFilterType('Expense')}
          className={`px-4 py-2 font-medium transition-colors ${
            filterType === 'Expense'
              ? 'text-blue-600 border-b-2 border-blue-600'
              : 'text-gray-600 hover:text-gray-900'
          }`}
        >
          Expenses ({expenseCategories.length})
        </button>
      </div>

      {/* Categories List */}
      {filteredCategories.length === 0 ? (
        <EmptyState
          icon={Filter}
          title="No categories yet"
          description="Create your first category to start organizing transactions"
          action={{
            label: 'Add Category',
            onClick: handleCreate,
          }}
        />
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {filteredCategories.map((category) => (
            <CategoryCard
              key={category.id}
              category={category}
              onEdit={handleEdit}
              onDelete={handleDelete}
            />
          ))}
        </div>
      )}

      {/* Create/Edit Modal */}
      <CategoryFormModal
        isOpen={isModalOpen}
        onClose={() => {
          setIsModalOpen(false);
          setEditingCategory(null);
        }}
        onSubmit={handleSubmit}
        category={editingCategory || undefined}
        mode={editingCategory ? 'edit' : 'create'}
      />

      {/* Delete Confirmation */}
      <ConfirmDialog
        isOpen={!!deletingCategory}
        onConfirm={confirmDelete}
        onCancel={() => setDeletingCategory(null)}
        title="Delete Category"
        message={`Are you sure you want to delete "${deletingCategory?.name}"? This action cannot be undone.`}
        variant="danger"
        confirmLabel="Delete"
      />
    </div>
  );
};
