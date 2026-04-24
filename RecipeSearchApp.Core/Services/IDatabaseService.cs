using System.Collections.Generic;
using System.Threading.Tasks;
using RecipeSearchApp.Core.Models;

namespace RecipeSearchApp.Core.Services
{
    public interface IDatabaseService
    {
        Task<int> AddRecipeAsync(Recipe recipe);
        Task<List<Recipe>> FullTextSearchAsync(string query);
        Task<List<Recipe>> GetAllRecipesAsync();
        Task<Recipe?> GetRecipeByIdAsync(int id);
        List<string> GetTitleSuggestions(string prefix);
        bool MightHaveIngredient(string ingredient);
        Dictionary<string, object> GetCacheStatistics();
        Task InitializationTask { get; }
    }
}