using Xunit;
using FluentAssertions;
using RecipeSearchApp.Core.Models;
using RecipeSearchApp.Core.Services;
using System.IO;
using System.Threading.Tasks;
using System;

namespace RecipeSearchApp.Tests.Integration
{
    public class DatabaseServiceIntegrationTests : IDisposable
    {
        private readonly string _testDbPath;

        public DatabaseServiceIntegrationTests()
        {
            _testDbPath = Path.Combine(Path.GetTempPath(), $"test_{Guid.NewGuid()}.db");
        }

        [Fact]
        public async Task AddRecipeAsync_ShouldPersistData()
        {
            var service = new DatabaseService(_testDbPath);
            await service.InitializationTask;

            var recipe = new Recipe { Title = "Борщ", Category = "Супы" };
            await service.AddRecipeAsync(recipe);

            var all = await service.GetAllRecipesAsync();
            all.Should().Contain(r => r.Title == "Борщ");
        }

        public void Dispose()
        {
            if (File.Exists(_testDbPath))
            {
                try { File.Delete(_testDbPath); } catch { }
            }
        }
    }
}