/**
 * Format a number as currency
 */
export const formatCurrency = (amount: number, currency: string = 'USD'): string => {
  return new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency,
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  }).format(amount);
};

/**
 * Format a date string or Date object
 */
export const formatDate = (
  date: string | Date,
  format: 'short' | 'medium' | 'long' | 'iso' = 'medium'
): string => {
  const dateObj = typeof date === 'string' ? new Date(date) : date;

  if (format === 'iso') {
    return dateObj.toISOString().split('T')[0];
  }

  const optionsMap: Record<string, Intl.DateTimeFormatOptions> = {
    short: { month: 'numeric', day: 'numeric', year: '2-digit' },
    medium: { month: 'short', day: 'numeric', year: 'numeric' },
    long: { month: 'long', day: 'numeric', year: 'numeric' },
  };
  const options = optionsMap[format];

  return new Intl.DateTimeFormat('en-US', options).format(dateObj);
};

/**
 * Format a date relative to now (e.g., "2 days ago", "just now")
 */
export const formatDateRelative = (date: string | Date): string => {
  const dateObj = typeof date === 'string' ? new Date(date) : date;
  const now = new Date();
  const diffMs = now.getTime() - dateObj.getTime();
  const diffSec = Math.floor(diffMs / 1000);
  const diffMin = Math.floor(diffSec / 60);
  const diffHour = Math.floor(diffMin / 60);
  const diffDay = Math.floor(diffHour / 24);

  if (diffSec < 60) return 'just now';
  if (diffMin < 60) return `${diffMin} minute${diffMin !== 1 ? 's' : ''} ago`;
  if (diffHour < 24) return `${diffHour} hour${diffHour !== 1 ? 's' : ''} ago`;
  if (diffDay < 7) return `${diffDay} day${diffDay !== 1 ? 's' : ''} ago`;
  if (diffDay < 30) {
    const weeks = Math.floor(diffDay / 7);
    return `${weeks} week${weeks !== 1 ? 's' : ''} ago`;
  }
  if (diffDay < 365) {
    const months = Math.floor(diffDay / 30);
    return `${months} month${months !== 1 ? 's' : ''} ago`;
  }
  const years = Math.floor(diffDay / 365);
  return `${years} year${years !== 1 ? 's' : ''} ago`;
};

/**
 * Format account type for display
 */
export const formatAccountType = (type: string): string => {
  const typeMap: Record<string, string> = {
    Checking: 'Checking Account',
    Savings: 'Savings Account',
    CreditCard: 'Credit Card',
    Investment: 'Investment Account',
    Loan: 'Loan',
    Other: 'Other',
  };
  return typeMap[type] || type;
};

/**
 * Format transaction type for display
 */
export const formatTransactionType = (type: string): string => {
  const typeMap: Record<string, string> = {
    Debit: 'Expense',
    Credit: 'Income',
    Transfer: 'Transfer',
  };
  return typeMap[type] || type;
};

/**
 * Get color class for transaction type
 */
export const getTransactionTypeColor = (type: string): string => {
  const colorMap: Record<string, string> = {
    Debit: 'text-red-600',
    Credit: 'text-green-600',
    Transfer: 'text-blue-600',
  };
  return colorMap[type] || 'text-gray-600';
};

/**
 * Get account type category (Asset or Liability)
 */
export const getAccountCategory = (type: string): 'Asset' | 'Liability' => {
  const assetTypes = ['Checking', 'Savings', 'Investment'];
  return assetTypes.includes(type) ? 'Asset' : 'Liability';
};

/**
 * Format file size in bytes to human readable format
 */
export const formatFileSize = (bytes: number): string => {
  if (bytes === 0) return '0 Bytes';

  const k = 1024;
  const sizes = ['Bytes', 'KB', 'MB', 'GB'];
  const i = Math.floor(Math.log(bytes) / Math.log(k));

  return Math.round((bytes / Math.pow(k, i)) * 100) / 100 + ' ' + sizes[i];
};
