// User & Authentication Types
export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  createdAt: string;
  lastLoginAt?: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
}

export interface AuthResponse {
  user: User;
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
}

export interface TokenRefreshRequest {
  refreshToken: string;
}

// Household Types
export const HouseholdRole = {
  Owner: 'Owner',
  Admin: 'Admin',
  Member: 'Member',
  Viewer: 'Viewer',
} as const;

export type HouseholdRole = (typeof HouseholdRole)[keyof typeof HouseholdRole];

export interface Household {
  id: string;
  name: string;
  createdAt: string;
  updatedAt: string;
  createdByUserId: string;
}

export interface HouseholdMember {
  id: string;
  householdId: string;
  userId: string;
  user?: User;
  role: HouseholdRole;
  joinedAt: string;
  invitedByUserId?: string;
}

export interface CreateHouseholdRequest {
  name: string;
}

export interface UpdateHouseholdRequest {
  name: string;
}

export interface AddHouseholdMemberRequest {
  email: string;
  role: HouseholdRole;
}

export interface UpdateHouseholdMemberRoleRequest {
  role: HouseholdRole;
}

// Account Types
export const AccountType = {
  Checking: 'Checking',
  Savings: 'Savings',
  CreditCard: 'CreditCard',
  Loan: 'Loan',
  Investment: 'Investment',
} as const;

export type AccountType = (typeof AccountType)[keyof typeof AccountType];

export interface Account {
  id: string;
  householdId: string;
  name: string;
  accountNumber?: string;
  institution?: string;
  accountType: AccountType;
  currency: string;
  currentBalance: number;
  availableBalance: number;
  creditLimit?: number;
  interestRate?: number;
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
  closedAt?: string;
}

export interface CreateAccountRequest {
  name: string;
  accountNumber?: string;
  institution?: string;
  accountType: AccountType;
  currency?: string;
  currentBalance?: number;
  creditLimit?: number;
  interestRate?: number;
}

export interface UpdateAccountRequest {
  name?: string;
  accountNumber?: string;
  institution?: string;
  currentBalance?: number;
  availableBalance?: number;
  creditLimit?: number;
  interestRate?: number;
  isActive?: boolean;
}

// Transaction Types
export const TransactionType = {
  Debit: 'Debit',
  Credit: 'Credit',
  Transfer: 'Transfer',
} as const;

export type TransactionType = (typeof TransactionType)[keyof typeof TransactionType];

export const TransactionStatus = {
  Pending: 'Pending',
  Posted: 'Posted',
  Reconciled: 'Reconciled',
} as const;

export type TransactionStatus = (typeof TransactionStatus)[keyof typeof TransactionStatus];

export interface Transaction {
  id: string;
  accountId: string;
  account?: Account;
  transactionDate: string;
  postedDate?: string;
  amount: number;
  description: string;
  payeePayor?: string;
  notes?: string;
  categoryId?: string;
  category?: Category;
  type: TransactionType;
  status: TransactionStatus;
  transferId?: string;
  createdAt: string;
  createdByUserId?: string;
  updatedAt?: string;
  updatedByUserId?: string;
}

export interface CreateTransactionRequest {
  accountId: string;
  transactionDate: string;
  amount: number;
  description: string;
  payeePayor?: string;
  notes?: string;
  categoryId?: string;
  type: TransactionType;
  status?: TransactionStatus;
}

export interface UpdateTransactionRequest {
  transactionDate?: string;
  amount?: number;
  description?: string;
  payeePayor?: string;
  notes?: string;
  categoryId?: string;
  status?: TransactionStatus;
}

export interface TransactionFilter {
  accountId?: string;
  categoryId?: string;
  type?: TransactionType;
  startDate?: string;
  endDate?: string;
  minAmount?: number;
  maxAmount?: number;
  searchTerm?: string;
  page?: number;
  pageSize?: number;
  sortBy?: string;
  sortDescending?: boolean;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasPrevious: boolean;
  hasNext: boolean;
}

export interface CreateTransferRequest {
  fromAccountId: string;
  toAccountId: string;
  amount: number;
  transferDate: string;
  notes?: string;
}

export interface TransactionStats {
  totalIncome: number;
  totalExpenses: number;
  netCashFlow: number;
  transactionCount: number;
  averageTransaction: number;
  largestIncome: number;
  largestExpense: number;
}

// Category Types
export const CategoryType = {
  Income: 'Income',
  Expense: 'Expense',
  Transfer: 'Transfer',
} as const;

export type CategoryType = (typeof CategoryType)[keyof typeof CategoryType];

export interface Category {
  id: string;
  householdId?: string;
  name: string;
  parentCategoryId?: string;
  parentCategory?: Category;
  type: CategoryType;
  icon?: string;
  color?: string;
  isSystem: boolean;
  isActive: boolean;
  createdAt: string;
}

export interface CreateCategoryRequest {
  name: string;
  parentCategoryId?: string;
  type: CategoryType;
  icon?: string;
  color?: string;
}

export interface UpdateCategoryRequest {
  name?: string;
  parentCategoryId?: string;
  icon?: string;
  color?: string;
  isActive?: boolean;
}

// Balance Types
export interface BalanceSnapshot {
  id: string;
  accountId: string;
  snapshotDate: string;
  balance: number;
  createdAt: string;
}

export interface BalanceVerification {
  accountId: string;
  currentBalance: number;
  calculatedBalance: number;
  difference: number;
  isBalanced: boolean;
  transactionCount: number;
  lastTransactionDate?: string;
}

export const TrendInterval = {
  Daily: 'Daily',
  Weekly: 'Weekly',
  Monthly: 'Monthly',
} as const;

export type TrendInterval = (typeof TrendInterval)[keyof typeof TrendInterval];

export interface BalanceTrend {
  date: string;
  balance: number;
  change: number;
}

// API Error Types
export interface ApiError {
  message: string;
  errors?: Record<string, string[]>;
  statusCode?: number;
}
