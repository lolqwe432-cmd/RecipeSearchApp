using Xunit;
using FluentAssertions;
using RecipeSearchApp.Core.Services;
using RecipeSearchApp.Core.Models;

namespace RecipeSearchApp.Tests.Services
{
    public class BloomFilterTests
    {
        [Fact]
        public void Add_SingleItem_ShouldBeDetectable()
        {
            var filter = new BloomFilter(1000, 3);
            var item = "картофель";
            filter.Add(item);
            filter.Contains(item).Should().BeTrue();
        }

        [Fact]
        public void Contains_NonExistentItem_ShouldReturnFalse()
        {
            var filter = new BloomFilter();
            filter.Add("морковь");
            filter.Contains("капуста").Should().BeFalse();
        }

        [Fact]
        public void Clear_AfterAdding_ShouldRemoveAll()
        {
            var filter = new BloomFilter();
            filter.Add("сахар");
            filter.Clear();
            filter.Contains("сахар").Should().BeFalse();
        }
    }
}