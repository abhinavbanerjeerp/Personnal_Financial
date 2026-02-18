import React from 'react';
import { Edit2, Trash2, Lock } from 'lucide-react';
import { Card, Badge } from '../../../shared/components';
import type { Category } from '../../../shared/types';

interface CategoryCardProps {
  category: Category;
  onEdit: (category: Category) => void;
  onDelete: (category: Category) => void;
}

export const CategoryCard: React.FC<CategoryCardProps> = ({
  category,
  onEdit,
  onDelete,
}) => {
  const isSystem = category.isSystem;

  return (
    <Card className="hover:shadow-md transition-shadow">
      <div className="flex items-start justify-between">
        <div className="flex items-center gap-3 flex-1">
          {category.icon && (
            <div className="text-2xl">{category.icon}</div>
          )}
          {category.color && !category.icon && (
            <div
              className="w-10 h-10 rounded-full"
              style={{ backgroundColor: category.color }}
            />
          )}
          <div className="flex-1">
            <div className="flex items-center gap-2">
              <h3 className="font-semibold text-gray-900">{category.name}</h3>
              {isSystem && (
                <span title="System category">
                  <Lock className="w-4 h-4 text-gray-400" />
                </span>
              )}
            </div>
            <div className="flex items-center gap-2 mt-1">
              <Badge
                variant={category.type === 'Income' ? 'success' : 'danger'}
                size="sm"
              >
                {category.type}
              </Badge>
              {!category.isActive && (
                <Badge variant="default" size="sm">
                  Inactive
                </Badge>
              )}
            </div>
          </div>
        </div>

        {!isSystem && (
          <div className="flex gap-2">
            <button
              onClick={() => onEdit(category)}
              className="p-2 text-gray-500 hover:text-blue-600 hover:bg-blue-50 rounded-lg transition-colors"
              title="Edit category"
            >
              <Edit2 className="w-4 h-4" />
            </button>
            <button
              onClick={() => onDelete(category)}
              className="p-2 text-gray-500 hover:text-red-600 hover:bg-red-50 rounded-lg transition-colors"
              title="Delete category"
            >
              <Trash2 className="w-4 h-4" />
            </button>
          </div>
        )}
      </div>
    </Card>
  );
};
