using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;

namespace bookmyplay.API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _categoryRepository.GetAllAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(long id)
        {
            return await _categoryRepository.GetByIdAsync(id);
        }

        public async Task<Category> AddCategoryAsync(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.CategoryName))
            {
                throw new Exception("Category Name is required.");
            }

            var nameTrimmed = category.CategoryName.Trim();
            var existing = await _categoryRepository.FindByCategoryNameIgnoreCaseAsync(nameTrimmed);
            if (existing != null)
            {
                throw new Exception("This sport category already exists.");
            }

            category.CategoryName = nameTrimmed;
            await _categoryRepository.AddAsync(category);
            return category;
        }

        public async Task<Category?> UpdateCategoryAsync(long id, Category category)
        {
            if (string.IsNullOrWhiteSpace(category.CategoryName))
            {
                throw new Exception("Category Name is required.");
            }

            var existing = await _categoryRepository.GetByIdAsync(id);
            if (existing != null)
            {
                var nameTrimmed = category.CategoryName.Trim();
                if (existing.CategoryName == null || !existing.CategoryName.Equals(nameTrimmed, StringComparison.OrdinalIgnoreCase))
                {
                    var dup = await _categoryRepository.FindByCategoryNameIgnoreCaseAsync(nameTrimmed);
                    if (dup != null)
                    {
                        throw new Exception("Category name already exists.");
                    }
                }

                existing.CategoryName = nameTrimmed;
                existing.Description = category.Description;
                existing.Icon = category.Icon;

                await _categoryRepository.UpdateAsync(existing);
                return existing;
            }

            return null;
        }

        public async Task DeleteCategoryAsync(long id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category != null)
            {
                await _categoryRepository.DeleteAsync(category);
            }
        }
    }
}
