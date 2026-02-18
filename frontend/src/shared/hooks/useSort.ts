import { useState, useMemo, useCallback } from 'react';

interface SortConfig<T> {
  key: keyof T | null;
  direction: 'asc' | 'desc';
}

interface UseSortResult<T> {
  sortedData: T[];
  sortConfig: SortConfig<T>;
  sortBy: (key: keyof T) => void;
  resetSort: () => void;
}

/**
 * Hook for managing sortable data
 */
export function useSort<T>(
  data: T[],
  initialSort?: { key: keyof T; direction: 'asc' | 'desc' }
): UseSortResult<T> {
  const [sortConfig, setSortConfig] = useState<SortConfig<T>>({
    key: initialSort?.key || null,
    direction: initialSort?.direction || 'asc',
  });

  const sortedData = useMemo(() => {
    if (!sortConfig.key) {
      return data;
    }

    return [...data].sort((a, b) => {
      const aValue = a[sortConfig.key!];
      const bValue = b[sortConfig.key!];

      if (aValue === bValue) return 0;
      if (aValue == null) return 1;
      if (bValue == null) return -1;

      let comparison = 0;
      if (aValue < bValue) {
        comparison = -1;
      } else if (aValue > bValue) {
        comparison = 1;
      }

      return sortConfig.direction === 'asc' ? comparison : -comparison;
    });
  }, [data, sortConfig]);

  const sortBy = useCallback((key: keyof T) => {
    setSortConfig((prevConfig) => ({
      key,
      direction:
        prevConfig.key === key && prevConfig.direction === 'asc'
          ? 'desc'
          : 'asc',
    }));
  }, []);

  const resetSort = useCallback(() => {
    setSortConfig({
      key: initialSort?.key || null,
      direction: initialSort?.direction || 'asc',
    });
  }, [initialSort]);

  return {
    sortedData,
    sortConfig,
    sortBy,
    resetSort,
  };
}
