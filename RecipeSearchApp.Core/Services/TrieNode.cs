using System;
using System.Collections.Generic;

namespace RecipeSearchApp.Core.Services
{
    public class TrieNode
    {
        public Dictionary<char, TrieNode> Children { get; } = new();
        public bool IsEndOfWord { get; set; }
        public string? Word { get; set; }
    }

    public class Trie
    {
        private TrieNode _root = new();

        public void Insert(string word)
        {
            if (string.IsNullOrWhiteSpace(word)) return;
            var current = _root;
            foreach (var ch in word.ToLowerInvariant())
            {
                if (!current.Children.TryGetValue(ch, out var child))
                {
                    child = new TrieNode();
                    current.Children[ch] = child;
                }
                current = child;
            }
            current.IsEndOfWord = true;
            current.Word = word;
        }

        public List<string> SearchByPrefix(string prefix, int maxResults = 10)
        {
            var results = new List<string>();
            if (string.IsNullOrWhiteSpace(prefix)) return results;
            var current = _root;
            foreach (var ch in prefix.ToLowerInvariant())
            {
                if (!current.Children.TryGetValue(ch, out current)) return results;
            }
            Collect(current, results, maxResults);
            return results;
        }

        private void Collect(TrieNode node, List<string> results, int maxResults)
        {
            if (results.Count >= maxResults) return;
            if (node.IsEndOfWord && node.Word != null) results.Add(node.Word);
            foreach (var child in node.Children.Values) Collect(child, results, maxResults);
        }

        public void Clear() => _root = new TrieNode();
    }
}