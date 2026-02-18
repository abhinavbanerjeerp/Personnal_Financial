import React, { useState } from 'react';
import { User, Lock, Users, AlertCircle } from 'lucide-react';
import { useAuthStore } from '../../../stores/authStore';
import { useHouseholdStore } from '../../../stores/householdStore';
import { Card, Button, Input, Alert } from '../../../shared/components';
import { useForm } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import { profileSchema, changePasswordSchema } from '../../../shared/utils/validators';
import toast from 'react-hot-toast';

type TabType = 'profile' | 'password' | 'households';

export const Settings: React.FC = () => {
  const [activeTab, setActiveTab] = useState<TabType>('profile');
  const { user } = useAuthStore();
  const { households, activeHousehold } = useHouseholdStore();

  return (
    <div className="p-6 space-y-6">
      {/* Header */}
      <div>
        <h1 className="text-2xl font-bold text-gray-900">Settings</h1>
        <p className="text-gray-600 mt-1">Manage your account and preferences</p>
      </div>

      {/* Tabs */}
      <div className="flex gap-2 border-b border-gray-200">
        <button
          onClick={() => setActiveTab('profile')}
          className={`px-4 py-2 font-medium transition-colors ${
            activeTab === 'profile'
              ? 'text-blue-600 border-b-2 border-blue-600'
              : 'text-gray-600 hover:text-gray-900'
          }`}
        >
          <User className="w-4 h-4 inline mr-2" />
          Profile
        </button>
        <button
          onClick={() => setActiveTab('password')}
          className={`px-4 py-2 font-medium transition-colors ${
            activeTab === 'password'
              ? 'text-blue-600 border-b-2 border-blue-600'
              : 'text-gray-600 hover:text-gray-900'
          }`}
        >
          <Lock className="w-4 h-4 inline mr-2" />
          Password
        </button>
        <button
          onClick={() => setActiveTab('households')}
          className={`px-4 py-2 font-medium transition-colors ${
            activeTab === 'households'
              ? 'text-blue-600 border-b-2 border-blue-600'
              : 'text-gray-600 hover:text-gray-900'
          }`}
        >
          <Users className="w-4 h-4 inline mr-2" />
          Households
        </button>
      </div>

      {/* Tab Content */}
      {activeTab === 'profile' && <ProfileTab user={user} />}
      {activeTab === 'password' && <PasswordTab />}
      {activeTab === 'households' && (
        <HouseholdsTab households={households} activeHousehold={activeHousehold} />
      )}
    </div>
  );
};

// Profile Tab Component
const ProfileTab: React.FC<{ user: any }> = ({ user }) => {
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm({
    resolver: yupResolver(profileSchema),
    defaultValues: {
      firstName: user?.firstName || '',
      lastName: user?.lastName || '',
      email: user?.email || '',
    },
  });

  const onSubmit = async () => {
    try {
      // TODO: Implement API call
      toast.success('Profile updated successfully (Implementation pending)');
    } catch (error: any) {
      toast.error(error.message || 'Failed to update profile');
    }
  };

  return (
    <Card>
      <h2 className="text-lg font-semibold text-gray-900 mb-4">Profile Information</h2>
      <form onSubmit={handleSubmit(onSubmit)} className="space-y-4 max-w-md">
        <Input
          label="First Name"
          {...register('firstName')}
          error={errors.firstName?.message as string}
        />
        <Input
          label="Last Name"
          {...register('lastName')}
          error={errors.lastName?.message as string}
        />
        <Input
          label="Email"
          type="email"
          {...register('email')}
          error={errors.email?.message as string}
        />
        <Button variant="primary" type="submit" isLoading={isSubmitting}>
          Save Changes
        </Button>
      </form>

      <Alert variant="warning" className="mt-6">
        <AlertCircle className="w-5 h-5" />
        <div>
          <p className="font-medium">Note</p>
          <p className="text-sm mt-1">
            Profile update API integration is pending. This is a UI placeholder.
          </p>
        </div>
      </Alert>
    </Card>
  );
};

// Password Tab Component
const PasswordTab: React.FC = () => {
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
    reset,
  } = useForm({
    resolver: yupResolver(changePasswordSchema),
  });

  const onSubmit = async () => {
    try {
      // TODO: Implement API call
      toast.success('Password changed successfully (Implementation pending)');
      reset();
    } catch (error: any) {
      toast.error(error.message || 'Failed to change password');
    }
  };

  return (
    <Card>
      <h2 className="text-lg font-semibold text-gray-900 mb-4">Change Password</h2>
      <form onSubmit={handleSubmit(onSubmit)} className="space-y-4 max-w-md">
        <Input
          label="Current Password"
          type="password"
          {...register('currentPassword')}
          error={errors.currentPassword?.message as string}
        />
        <Input
          label="New Password"
          type="password"
          {...register('newPassword')}
          error={errors.newPassword?.message as string}
        />
        <Input
          label="Confirm New Password"
          type="password"
          {...register('confirmPassword')}
          error={errors.confirmPassword?.message as string}
        />
        <Button variant="primary" type="submit" isLoading={isSubmitting}>
          Change Password
        </Button>
      </form>

      <Alert variant="warning" className="mt-6">
        <AlertCircle className="w-5 h-5" />
        <div>
          <p className="font-medium">Note</p>
          <p className="text-sm mt-1">
            Password change API integration is pending. This is a UI placeholder.
          </p>
        </div>
      </Alert>
    </Card>
  );
};

// Households Tab Component
const HouseholdsTab: React.FC<{ households: any[]; activeHousehold: any }> = ({
  households,
  activeHousehold,
}) => {
  return (
    <div className="space-y-6">
      <Card>
        <h2 className="text-lg font-semibold text-gray-900 mb-4">Your Households</h2>
        {households.length === 0 ? (
          <p className="text-gray-500">No households found</p>
        ) : (
          <div className="space-y-3">
            {households.map((household) => (
              <div
                key={household.id}
                className={`p-4 rounded-lg border-2 transition-colors ${
                  activeHousehold?.id === household.id
                    ? 'border-blue-600 bg-blue-50'
                    : 'border-gray-200 hover:border-gray-300'
                }`}
              >
                <div className="flex items-center justify-between">
                  <div>
                    <h3 className="font-semibold text-gray-900">{household.name}</h3>
                    <p className="text-sm text-gray-500 mt-1">
                      Created {new Date(household.createdAt).toLocaleDateString()}
                    </p>
                  </div>
                  {activeHousehold?.id === household.id && (
                    <span className="px-3 py-1 text-sm font-medium text-blue-600 bg-blue-100 rounded-full">
                      Active
                    </span>
                  )}
                </div>
              </div>
            ))}
          </div>
        )}
      </Card>

      <Alert variant="info">
        <AlertCircle className="w-5 h-5" />
        <div>
          <p className="font-medium">Household Management</p>
          <p className="text-sm mt-1">
            Create, edit, and manage household members through the household selector in the header.
          </p>
        </div>
      </Alert>
    </div>
  );
};
