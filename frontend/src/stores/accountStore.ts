import { create } from 'zustand';
import { accountApi } from '../services/api';
import type {
  Account,
  CreateAccountRequest,
  UpdateAccountRequest,
  BalanceSnapshot,
} from '../shared/types';

interface AccountState {
  accounts: Account[];
  selectedAccount: Account | null;
  balanceHistory: BalanceSnapshot[];
  isLoading: boolean;
  error: string | null;

  // Actions
  fetchAccounts: (householdId: string) => Promise<void>;
  fetchAccount: (id: string) => Promise<void>;
  createAccount: (householdId: string, data: CreateAccountRequest) => Promise<Account>;
  updateAccount: (id: string, data: UpdateAccountRequest) => Promise<Account>;
  deleteAccount: (id: string) => Promise<void>;
  fetchBalanceHistory: (id: string, startDate?: string, endDate?: string) => Promise<void>;
  clearError: () => void;
  clearSelectedAccount: () => void;
}

export const useAccountStore = create<AccountState>((set) => ({
  accounts: [],
  selectedAccount: null,
  balanceHistory: [],
  isLoading: false,
  error: null,

  fetchAccounts: async (householdId: string) => {
    set({ isLoading: true, error: null });
    try {
      const accounts = await accountApi.getAccounts(householdId);
      set({ accounts, isLoading: false });
    } catch (error: any) {
      set({
        error: error.message || 'Failed to fetch accounts',
        isLoading: false,
      });
      throw error;
    }
  },

  fetchAccount: async (id: string) => {
    set({ isLoading: true, error: null });
    try {
      const account = await accountApi.getAccount(id);
      set({ selectedAccount: account, isLoading: false });
    } catch (error: any) {
      set({
        error: error.message || 'Failed to fetch account',
        isLoading: false,
      });
      throw error;
    }
  },

  createAccount: async (householdId: string, data: CreateAccountRequest) => {
    set({ isLoading: true, error: null });
    try {
      const newAccount = await accountApi.createAccount(householdId, data);
      set((state) => ({
        accounts: [...state.accounts, newAccount],
        isLoading: false,
      }));
      return newAccount;
    } catch (error: any) {
      set({
        error: error.message || 'Failed to create account',
        isLoading: false,
      });
      throw error;
    }
  },

  updateAccount: async (id: string, data: UpdateAccountRequest) => {
    set({ isLoading: true, error: null });
    try {
      const updatedAccount = await accountApi.updateAccount(id, data);
      set((state) => ({
        accounts: state.accounts.map((acc) =>
          acc.id === id ? updatedAccount : acc
        ),
        selectedAccount:
          state.selectedAccount?.id === id ? updatedAccount : state.selectedAccount,
        isLoading: false,
      }));
      return updatedAccount;
    } catch (error: any) {
      set({
        error: error.message || 'Failed to update account',
        isLoading: false,
      });
      throw error;
    }
  },

  deleteAccount: async (id: string) => {
    set({ isLoading: true, error: null });
    try {
      await accountApi.deleteAccount(id);
      set((state) => ({
        accounts: state.accounts.filter((acc) => acc.id !== id),
        selectedAccount:
          state.selectedAccount?.id === id ? null : state.selectedAccount,
        isLoading: false,
      }));
    } catch (error: any) {
      set({
        error: error.message || 'Failed to delete account',
        isLoading: false,
      });
      throw error;
    }
  },

  fetchBalanceHistory: async (id: string, startDate?: string, endDate?: string) => {
    set({ isLoading: true, error: null });
    try {
      const history = await accountApi.getBalanceHistory(id, startDate, endDate);
      set({ balanceHistory: history, isLoading: false });
    } catch (error: any) {
      set({
        error: error.message || 'Failed to fetch balance history',
        isLoading: false,
      });
      throw error;
    }
  },

  clearError: () => set({ error: null }),
  clearSelectedAccount: () => set({ selectedAccount: null, balanceHistory: [] }),
}));
