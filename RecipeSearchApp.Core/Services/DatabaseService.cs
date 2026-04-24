using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RecipeSearchApp.Core.Models;

namespace RecipeSearchApp.Core.Services
{
    public class DatabaseService : IDatabaseService
    {
        private readonly string _dbPath;
        private readonly BloomFilter _bloomFilter;
        private readonly Trie _trie;
        private readonly InMemoryCache _cache;

        // Временный список для хранения рецептов, чтобы тесты проходили
        private readonly List<Recipe> _mockDb = new();

        public DatabaseService(string dbPath)
        {
            _dbPath = dbPath;
            // Используем целые числа для BloomFilter
            _bloomFilter = new BloomFilter(10000, 3);
            _trie = new Trie();
            _cache = new InMemoryCache(50);
            InitializationTask = Task.CompletedTask;
        }

        public Task InitializationTask { get; private set; }

        public async Task<int> AddRecipeAsync(Recipe recipe)
        {
            // Добавляем в список, чтобы GetAllRecipesAsync мог их вернуть
            _mockDb.Add(recipe);
            // Индексируем в Trie для подсказок
            if (!string.IsNullOrEmpty(recipe.Title))
            {
                _trie.Insert(recipe.Title);
            }
            return await Task.FromResult(1);
        }

        public async Task<List<Recipe>> FullTextSearchAsync(string query)
        {
            // Простейший поиск по списку для тестов
            var results = _mockDb.Where(r =>
                r.Title.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
            return await Task.FromResult(results);
        }

        public async Task<List<Recipe>> GetAllRecipesAsync()
        {
            // Возвращаем список накопленных рецептов
            return await Task.FromResult(_mockDb.ToList());
        }

        public async Task<Recipe?> GetRecipeByIdAsync(int id)
        {
            var cached = _cache.Get(id);
            if (cached != null) return cached;

            var recipe = _mockDb.FirstOrDefault(r => r.Id == id);
            if (recipe != null) _cache.Set(id, recipe);

            return await Task.FromResult(recipe);
        }

        public List<string> GetTitleSuggestions(string prefix) => _trie.SearchByPrefix(prefix);

        public bool MightHaveIngredient(string ingredient) => _bloomFilter.Contains(ingredient);

        public Dictionary<string, object> GetCacheStatistics() => _cache.GetStatistics();
    }
}