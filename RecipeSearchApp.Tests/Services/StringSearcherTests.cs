using Xunit;
using FluentAssertions;
using RecipeSearchApp.Core.Services;
using RecipeSearchApp.Core.Models;

namespace RecipeSearchApp.Tests.Services
{
    public class StringSearcherTests
    {
        [Theory]
        [InlineData("Hello World", "World", 1)]
        [InlineData("test test test", "test", 3)]
        public void KMPSearch_ShouldFindCorrectMatches(string text, string pattern, int expectedCount)
        {
            var positions = StringSearcher.KMPSearch(text, pattern);
            positions.Should().HaveCount(expectedCount);
        }

        [Fact]
        public void KMPSearch_ShouldBeCaseInsensitive()
        {
            var text = "БОРЩ И Борщ";
            var pattern = "борщ";
            var result = StringSearcher.KMPSearch(text, pattern);
            result.Should().HaveCount(2);
        }

        [Fact]
        public void BoyerMooreSearch_ShouldFindCorrectPosition()
        {
            var text = "Нарезать картофель кубиками";
            var pattern = "картофель";
            var result = StringSearcher.BoyerMooreSearch(text, pattern);
            result.Should().Contain(9);
        }

        [Fact]
        public void HighlightMatches_ShouldInsertBrackets()
        {
            var text = "Соль и перец";
            var pattern = "Соль";
            var highlighted = StringSearcher.HighlightMatches(text, pattern, "KMP");
            highlighted.Should().Be("【Соль】 и перец");
        }
    }
}