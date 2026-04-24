using Xunit;
using FluentAssertions;
using RecipeSearchApp.Core.Services;
using RecipeSearchApp.Core.Models;

namespace RecipeSearchApp.Tests.Services
{
    public class TrieTests
    {
        [Fact]
        public void Insert_SingleWord_ShouldBeSearchable()
        {
            var trie = new Trie();
            trie.Insert("Борщ");
            var results = trie.SearchByPrefix("Бор");
            results.Should().Contain("Борщ");
        }

        [Fact]
        public void SearchByPrefix_CaseInsensitive_ShouldFindWord()
        {
            var trie = new Trie();
            trie.Insert("Борщ");
            var results = trie.SearchByPrefix("бор");
            results.Should().Contain("Борщ");
        }

        [Fact]
        public void Clear_ShouldRemoveAll()
        {
            var trie = new Trie();
            trie.Insert("Борщ");
            trie.Clear();
            trie.SearchByPrefix("Б").Should().BeEmpty();
        }
    }
}