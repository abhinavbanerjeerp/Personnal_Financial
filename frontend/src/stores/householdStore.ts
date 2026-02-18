import { create } from 'zustand';
import api from '../services/api';
import type {
  Household,
  HouseholdMember,
  CreateHouseholdRequest,
  UpdateHouseholdRequest,
  AddHouseholdMemberRequest,
  UpdateHouseholdMemberRoleRequest,
} from '../shared/types';

interface HouseholdState {
  households: Household[];
  activeHousehold: Household | null;
  members: HouseholdMember[];
  isLoading: boolean;
  error: string | null;

  // Actions
  fetchHouseholds: () => Promise<void>;
  setActiveHousehold: (householdId: string) => void;
  createHousehold: (data: CreateHouseholdRequest) => Promise<Household>;
  updateHousehold: (householdId: string, data: UpdateHouseholdRequest) => Promise<void>;
  deleteHousehold: (householdId: string) => Promise<void>;
  fetchMembers: (householdId: string) => Promise<void>;
  addMember: (householdId: string, data: AddHouseholdMemberRequest) => Promise<void>;
  updateMemberRole: (
    householdId: string,
    userId: string,
    data: UpdateHouseholdMemberRoleRequest
  ) => Promise<void>;
  removeMember: (householdId: string, userId: string) => Promise<void>;
  clearError: () => void;
}

export const useHouseholdStore = create<HouseholdState>((set, get) => ({
  households: [],
  activeHousehold: null,
  members: [],
  isLoading: false,
  error: null,

  fetchHouseholds: async () => {
    set({ isLoading: true, error: null });
    try {
      const response = await api.get<Household[]>('/household');
      const households = response.data;

      // Set the first household as active if none is set
      const activeHouseholdId = localStorage.getItem('activeHouseholdId');
      let activeHousehold = households.find((h) => h.id === activeHouseholdId) || null;

      if (!activeHousehold && households.length > 0) {
        activeHousehold = households[0];
        localStorage.setItem('activeHouseholdId', activeHousehold.id);
      }

      set({
        households,
        activeHousehold,
        isLoading: false,
      });
    } catch (error: any) {
      set({
        error: error.message || 'Failed to fetch households',
        isLoading: false,
      });
      throw error;
    }
  },

  setActiveHousehold: (householdId: string) => {
    const { households } = get();
    const household = households.find((h) => h.id === householdId);
    if (household) {
      localStorage.setItem('activeHouseholdId', householdId);
      set({ activeHousehold: household });
    }
  },

  createHousehold: async (data: CreateHouseholdRequest) => {
    set({ isLoading: true, error: null });
    try {
      const response = await api.post<Household>('/household', data);
      const newHousehold = response.data;

      set((state) => ({
        households: [...state.households, newHousehold],
        activeHousehold: newHousehold,
        isLoading: false,
      }));

      localStorage.setItem('activeHouseholdId', newHousehold.id);
      return newHousehold;
    } catch (error: any) {
      set({
        error: error.message || 'Failed to create household',
        isLoading: false,
      });
      throw error;
    }
  },

  updateHousehold: async (householdId: string, data: UpdateHouseholdRequest) => {
    set({ isLoading: true, error: null });
    try {
      const response = await api.put<Household>(`/household/${householdId}`, data);
      const updatedHousehold = response.data;

      set((state) => ({
        households: state.households.map((h) =>
          h.id === householdId ? updatedHousehold : h
        ),
        activeHousehold:
          state.activeHousehold?.id === householdId
            ? updatedHousehold
            : state.activeHousehold,
        isLoading: false,
      }));
    } catch (error: any) {
      set({
        error: error.message || 'Failed to update household',
        isLoading: false,
      });
      throw error;
    }
  },

  deleteHousehold: async (householdId: string) => {
    set({ isLoading: true, error: null });
    try {
      await api.delete(`/household/${householdId}`);

      set((state) => {
        const households = state.households.filter((h) => h.id !== householdId);
        const activeHousehold =
          state.activeHousehold?.id === householdId
            ? households[0] || null
            : state.activeHousehold;

        if (activeHousehold) {
          localStorage.setItem('activeHouseholdId', activeHousehold.id);
        } else {
          localStorage.removeItem('activeHouseholdId');
        }

        return {
          households,
          activeHousehold,
          isLoading: false,
        };
      });
    } catch (error: any) {
      set({
        error: error.message || 'Failed to delete household',
        isLoading: false,
      });
      throw error;
    }
  },

  fetchMembers: async (householdId: string) => {
    set({ isLoading: true, error: null });
    try {
      const response = await api.get<HouseholdMember[]>(`/household/${householdId}/members`);
      set({
        members: response.data,
        isLoading: false,
      });
    } catch (error: any) {
      set({
        error: error.message || 'Failed to fetch members',
        isLoading: false,
      });
      throw error;
    }
  },

  addMember: async (householdId: string, data: AddHouseholdMemberRequest) => {
    set({ isLoading: true, error: null });
    try {
      await api.post(`/household/${householdId}/members`, data);
      // Refresh members list
      await get().fetchMembers(householdId);
    } catch (error: any) {
      set({
        error: error.message || 'Failed to add member',
        isLoading: false,
      });
      throw error;
    }
  },

  updateMemberRole: async (
    householdId: string,
    userId: string,
    data: UpdateHouseholdMemberRoleRequest
  ) => {
    set({ isLoading: true, error: null });
    try {
      await api.put(`/household/${householdId}/members/${userId}`, data);
      // Refresh members list
      await get().fetchMembers(householdId);
    } catch (error: any) {
      set({
        error: error.message || 'Failed to update member role',
        isLoading: false,
      });
      throw error;
    }
  },

  removeMember: async (householdId: string, userId: string) => {
    set({ isLoading: true, error: null });
    try {
      await api.delete(`/household/${householdId}/members/${userId}`);
      set((state) => ({
        members: state.members.filter((m) => m.userId !== userId),
        isLoading: false,
      }));
    } catch (error: any) {
      set({
        error: error.message || 'Failed to remove member',
        isLoading: false,
      });
      throw error;
    }
  },

  clearError: () => set({ error: null }),
}));
