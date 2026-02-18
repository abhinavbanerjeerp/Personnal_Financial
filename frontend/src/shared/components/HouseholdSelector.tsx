import React, { useEffect } from 'react';
import { useHouseholdStore } from '../../stores/householdStore';
import { ChevronDown } from 'lucide-react';

export const HouseholdSelector: React.FC = () => {
  const { households, activeHousehold, fetchHouseholds, setActiveHousehold, isLoading } =
    useHouseholdStore();

  useEffect(() => {
    fetchHouseholds();
  }, [fetchHouseholds]);

  if (isLoading) {
    return (
      <div className="px-3 py-2 text-sm text-gray-600">Loading households...</div>
    );
  }

  if (households.length === 0) {
    return (
      <div className="px-3 py-2 text-sm text-gray-600">No households</div>
    );
  }

  return (
    <div className="relative">
      <select
        value={activeHousehold?.id || ''}
        onChange={(e) => setActiveHousehold(e.target.value)}
        className="appearance-none bg-white border border-gray-300 rounded-lg px-4 py-2 pr-8 text-sm font-medium text-gray-700 hover:border-gray-400 focus:outline-none focus:ring-2 focus:ring-blue-500 cursor-pointer"
      >
        {households.map((household) => (
          <option key={household.id} value={household.id}>
            {household.name}
          </option>
        ))}
      </select>
      <ChevronDown className="absolute right-2 top-1/2 transform -translate-y-1/2 h-4 w-4 text-gray-500 pointer-events-none" />
    </div>
  );
};
