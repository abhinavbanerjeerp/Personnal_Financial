import * as yup from 'yup';

// Account validation schema
export const accountSchema = yup.object({
  name: yup
    .string()
    .required('Account name is required')
    .min(2, 'Account name must be at least 2 characters')
    .max(100, 'Account name must be at most 100 characters'),
  accountType: yup
    .string()
    .required('Account type is required')
    .oneOf(['Checking', 'Savings', 'CreditCard', 'Investment', 'Loan']),
  currentBalance: yup
    .number()
    .required('Balance is required')
    .typeError('Balance must be a number'),
  currency: yup
    .string()
    .required('Currency is required')
    .length(3, 'Currency must be a 3-letter code (e.g., USD)'),
});

// Transaction validation schema
export const transactionSchema = yup.object({
  accountId: yup
    .string()
    .required('Account is required'),
  amount: yup
    .number()
    .required('Amount is required')
    .positive('Amount must be positive')
    .typeError('Amount must be a number'),
  transactionType: yup
    .string()
    .required('Transaction type is required')
    .oneOf(['Debit', 'Credit']),
  categoryId: yup
    .string()
    .required('Category is required'),
  transactionDate: yup
    .date()
    .required('Transaction date is required')
    .max(new Date(), 'Transaction date cannot be in the future')
    .typeError('Invalid date'),
  description: yup
    .string()
    .required('Description is required')
    .min(2, 'Description must be at least 2 characters')
    .max(200, 'Description must be at most 200 characters'),
  notes: yup
    .string()
    .max(500, 'Notes must be at most 500 characters')
    .optional(),
});

// Transfer validation schema
export const transferSchema = yup.object({
  fromAccountId: yup
    .string()
    .required('From account is required'),
  toAccountId: yup
    .string()
    .required('To account is required')
    .test('different-accounts', 'To account must be different from from account', function(value) {
      return value !== this.parent.fromAccountId;
    }),
  amount: yup
    .number()
    .required('Amount is required')
    .positive('Amount must be positive')
    .typeError('Amount must be a number'),
  transferDate: yup
    .date()
    .required('Transfer date is required')
    .max(new Date(), 'Transfer date cannot be in the future')
    .typeError('Invalid date'),
  description: yup
    .string()
    .required('Description is required')
    .min(2, 'Description must be at least 2 characters')
    .max(200, 'Description must be at most 200 characters'),
  notes: yup
    .string()
    .max(500, 'Notes must be at most 500 characters')
    .optional(),
});

// Category validation schema
export const categorySchema = yup.object({
  name: yup
    .string()
    .required('Category name is required')
    .min(2, 'Category name must be at least 2 characters')
    .max(100, 'Category name must be at most 100 characters'),
  type: yup
    .string()
    .required('Category type is required')
    .oneOf(['Income', 'Expense']),
});

// User profile validation schema
export const profileSchema = yup.object({
  firstName: yup
    .string()
    .required('First name is required')
    .min(2, 'First name must be at least 2 characters')
    .max(50, 'First name must be at most 50 characters'),
  lastName: yup
    .string()
    .required('Last name is required')
    .min(2, 'Last name must be at least 2 characters')
    .max(50, 'Last name must be at most 50 characters'),
  email: yup
    .string()
    .required('Email is required')
    .email('Invalid email address'),
});

// Change password validation schema
export const changePasswordSchema = yup.object({
  currentPassword: yup
    .string()
    .required('Current password is required'),
  newPassword: yup
    .string()
    .required('New password is required')
    .min(8, 'Password must be at least 8 characters')
    .matches(
      /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)/,
      'Password must contain at least one uppercase letter, one lowercase letter, and one number'
    ),
  confirmPassword: yup
    .string()
    .required('Please confirm your password')
    .oneOf([yup.ref('newPassword')], 'Passwords must match'),
});

// Household validation schema
export const householdSchema = yup.object({
  name: yup
    .string()
    .required('Household name is required')
    .min(2, 'Household name must be at least 2 characters')
    .max(100, 'Household name must be at most 100 characters'),
});

// Invite member validation schema
export const inviteMemberSchema = yup.object({
  email: yup
    .string()
    .required('Email is required')
    .email('Invalid email address'),
  role: yup
    .string()
    .required('Role is required')
    .oneOf(['Owner', 'Admin', 'Member']),
});
