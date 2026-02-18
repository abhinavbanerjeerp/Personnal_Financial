/**
 * Extract error message from various error types
 */
export const getErrorMessage = (error: unknown): string => {
  if (typeof error === 'string') {
    return error;
  }

  if (error instanceof Error) {
    return error.message;
  }

  if (error && typeof error === 'object') {
    // API error response
    if ('message' in error && typeof error.message === 'string') {
      return error.message;
    }

    // Axios error
    if ('response' in error && error.response && typeof error.response === 'object') {
      const response = error.response as any;
      if (response.data?.message) {
        return response.data.message;
      }
      if (response.data?.error) {
        return response.data.error;
      }
      if (response.statusText) {
        return response.statusText;
      }
    }
  }

  return 'An unexpected error occurred';
};

/**
 * Check if error is a 401 Unauthorized error
 */
export const isUnauthorizedError = (error: unknown): boolean => {
  if (error && typeof error === 'object' && 'response' in error) {
    const response = (error as any).response;
    return response?.status === 401;
  }
  return false;
};

/**
 * Check if error is a network error
 */
export const isNetworkError = (error: unknown): boolean => {
  if (error instanceof Error) {
    return error.message.toLowerCase().includes('network');
  }
  if (error && typeof error === 'object' && 'message' in error) {
    return String(error.message).toLowerCase().includes('network');
  }
  return false;
};
