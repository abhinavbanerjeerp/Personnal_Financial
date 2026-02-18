import { create } from 'zustand';
import { categoryApi } from '../services/api';
import type {
  Category,
  CreateCategoryRequest,
  UpdateCategoryRequest,
} from '../shared/types';

interface CategoryState {
  categories: Category[];
  isLoading: boolean;
  error: string | null;

  // Actions
  fetchCategories: (householdId: string) => Promise<void>;
  createCategory: (householdId: string, data: CreateCategoryRequest) => Promise<Category>;
  updateCategory: (id: string, data: UpdateCategoryRequest) => Promise<Category>;
  deleteCategory: (id: string) => Promise<void>;
  clearError: () => void;
}

export const useCategoryStore = create<CategoryState>((set) => ({
  categories: [],
  isLoading: false,
  error: null,

  fetchCategories: async (householdId: string) => {
    set({ isLoading: true, error: null });
    try {
      const categories = await categoryApi.getCategories(householdId);
      set({ categories, isLoading: false });
    } catch (error: any) {
      set({
        error: error.message || 'Failed to fetch categories',
        isLoading: false,
      });
      throw error;
    }
  },

  createCategory: async (householdId: string, data: CreateCategoryRequest) => {
    set({ isLoading: true, error: null });
    try {
      const newCategory = await categoryApi.createCategory(householdId, data);
      set((state) => ({
        categories: [...state.categories, newCategory],
        isLoading: false,
      }));
      return newCategory;
    } catch (error: any) {
      set({
        error: error.message || 'Failed to create category',
        isLoading: false,
      });
      throw error;
    }
  },

  updateCategory: async (id: string, data: UpdateCategoryRequest) => {
    set({ isLoading: true, error: null });
    try {
      const updatedCategory = await categoryApi.updateCategory(id, data);
      set((state) => ({
        categories: state.categories.map((cat) =>
          cat.id === id ? updatedCategory : cat
        ),
        isLoading: false,
      }));
      return updatedCategory;
    } catch (error: any) {
      set({
        error: error.message || 'Failed to update category',
        isLoading: false,
      });
      throw error;
    }
  },

  deleteCategory: async (id: string) => {
    set({ isLoading: true, error: null });
    try {
      await categoryApi.deleteCategory(id);
      set((state) => ({
        categories: state.categories.filter((cat) => cat.id !== id),
        isLoading: false,
      }));
    } catch (error: any) {
      set({
        error: error.message || 'Failed to delete category',
        isLoading: false,
      });
      throw error;
    }
  },

  clearError: () => set({ error: null }),
}));
