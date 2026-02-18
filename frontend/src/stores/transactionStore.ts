import { create } from 'zustand';
import { transactionApi } from '../services/api';
import type {
  Transaction,
  CreateTransactionRequest,
  UpdateTransactionRequest,
  CreateTransferRequest,
  TransactionFilter,
  PagedResult,
} from '../shared/types';

interface TransactionState {
  transactions: Transaction[];
  totalCount: number;
  currentPage: number;
  pageSize: number;
  totalPages: number;
  filters: TransactionFilter;
  isLoading: boolean;
  error: string | null;

  // Actions
  fetchTransactions: (filters?: TransactionFilter) => Promise<void>;
  createTransaction: (data: CreateTransactionRequest) => Promise<Transaction>;
  createTransfer: (data: CreateTransferRequest) => Promise<{
    fromTransaction: Transaction;
    toTransaction: Transaction;
  }>;
  updateTransaction: (id: string, data: UpdateTransactionRequest) => Promise<Transaction>;
  deleteTransaction: (id: string) => Promise<void>;
  setFilters: (filters: Partial<TransactionFilter>) => void;
  setPage: (page: number) => void;
  clearError: () => void;
}

export const useTransactionStore = create<TransactionState>((set, get) => ({
  transactions: [],
  totalCount: 0,
  currentPage: 1,
  pageSize: 20,
  totalPages: 0,
  filters: {
    page: 1,
    pageSize: 20,
    sortBy: 'transactionDate',
    sortDescending: true,
  },
  isLoading: false,
  error: null,

  fetchTransactions: async (filters?: TransactionFilter) => {
    set({ isLoading: true, error: null });
    try {
      const currentFilters = filters || get().filters;
      const result: PagedResult<Transaction> = await transactionApi.getTransactions(
        currentFilters
      );
      set({
        transactions: result.items,
        totalCount: result.totalCount,
        currentPage: result.page,
        totalPages: result.totalPages,
        filters: currentFilters,
        isLoading: false,
      });
    } catch (error: any) {
      set({
        error: error.message || 'Failed to fetch transactions',
        isLoading: false,
      });
      throw error;
    }
  },

  createTransaction: async (data: CreateTransactionRequest) => {
    set({ isLoading: true, error: null });
    try {
      const newTransaction = await transactionApi.createTransaction(data);
      // Refresh transactions after creation
      await get().fetchTransactions(get().filters);
      set({ isLoading: false });
      return newTransaction;
    } catch (error: any) {
      set({
        error: error.message || 'Failed to create transaction',
        isLoading: false,
      });
      throw error;
    }
  },

  createTransfer: async (data: CreateTransferRequest) => {
    set({ isLoading: true, error: null });
    try {
      const result = await transactionApi.createTransfer(data);
      // Refresh transactions after creation
      await get().fetchTransactions(get().filters);
      set({ isLoading: false });
      return result;
    } catch (error: any) {
      set({
        error: error.message || 'Failed to create transfer',
        isLoading: false,
      });
      throw error;
    }
  },

  updateTransaction: async (id: string, data: UpdateTransactionRequest) => {
    set({ isLoading: true, error: null });
    try {
      const updatedTransaction = await transactionApi.updateTransaction(id, data);
      set((state) => ({
        transactions: state.transactions.map((txn) =>
          txn.id === id ? updatedTransaction : txn
        ),
        isLoading: false,
      }));
      return updatedTransaction;
    } catch (error: any) {
      set({
        error: error.message || 'Failed to update transaction',
        isLoading: false,
      });
      throw error;
    }
  },

  deleteTransaction: async (id: string) => {
    set({ isLoading: true, error: null });
    try {
      await transactionApi.deleteTransaction(id);
      set((state) => ({
        transactions: state.transactions.filter((txn) => txn.id !== id),
        totalCount: state.totalCount - 1,
        isLoading: false,
      }));
    } catch (error: any) {
      set({
        error: error.message || 'Failed to delete transaction',
        isLoading: false,
      });
      throw error;
    }
  },

  setFilters: (newFilters: Partial<TransactionFilter>) => {
    const currentFilters = get().filters;
    const updatedFilters = { ...currentFilters, ...newFilters, page: 1 };
    set({ filters: updatedFilters });
    get().fetchTransactions(updatedFilters);
  },

  setPage: (page: number) => {
    const updatedFilters = { ...get().filters, page };
    set({ filters: updatedFilters, currentPage: page });
    get().fetchTransactions(updatedFilters);
  },

  clearError: () => set({ error: null }),
}));
