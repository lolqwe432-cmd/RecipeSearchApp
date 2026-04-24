using Xunit;
using FluentAssertions;
using RecipeSearchApp.Core.Services;
using RecipeSearchApp.Core.Models;
using System.Threading;

namespace RecipeSearchApp.Tests.Services
{
    public class InMemoryCacheTests
    {
        [Fact]
        public void Set_And_Get_ShouldReturnSameRecipe()
        {
            var cache = new InMemoryCache(10);
            var recipe = new Recipe { Title = "Тест" };
            cache.Set(1, recipe);
            cache.Get(1).Should().BeEquivalentTo(recipe);
        }

        [Fact]
        public void Get_NonExistentKey_ShouldReturnNull()
        {
            var cache = new InMemoryCache(10);
            cache.Get(99).Should().BeNull();
        }

        [Fact]
        public void Clear_ShouldRemoveAllEntries()
        {
            var cache = new InMemoryCache(10);
            cache.Set(1, new Recipe { Title = "1" });
            cache.Clear();
            cache.Get(1).Should().BeNull();
        }

        [Fact]
        public void Set_ExceedingMaxSize_ShouldEvictOldest()
        {
            // Создаем кэш на 2 элемента
            var cache = new InMemoryCache(2);
            cache.Set(1, new Recipe { Title = "Первый" });
            Thread.Sleep(10); // Небольшая пауза для разницы во времени доступа
            cache.Set(2, new Recipe { Title = "Второй" });

            // Добавляем третий — первый должен удалиться
            cache.Set(3, new Recipe { Title = "Третий" });

            cache.Get(1).Should().BeNull();
            cache.Get(2).Should().NotBeNull();
            cache.Get(3).Should().NotBeNull();
        }

        [Fact]
        public void Get_UpdatesLastAccessTime()
        {
            var cache = new InMemoryCache(2);
            cache.Set(1, new Recipe { Title = "1" });
            cache.Set(2, new Recipe { Title = "2" });

            // Обращаемся к первому, чтобы он стал "свежим"
            cache.Get(1);
            Thread.Sleep(10);

            // Добавляем третий — должен удалиться второй, так как к первому обращались позже
            cache.Set(3, new Recipe { Title = "3" });

            cache.Get(2).Should().BeNull();
            cache.Get(1).Should().NotBeNull();
        }
    }
}