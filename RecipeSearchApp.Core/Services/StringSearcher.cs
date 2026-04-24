using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeSearchApp.Core.Services // Добавлено .Core
{
    public static class StringSearcher
    {
        public static string HighlightMatches(string text, string pattern, string algorithm)
        {
            if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(pattern)) return text;

            var indices = (algorithm == "BM")
                ? BoyerMooreSearch(text, pattern)
                : KMPSearch(text, pattern);

            if (indices.Count == 0) return text;

            var sb = new StringBuilder();
            int lastIndex = 0;
            foreach (var index in indices)
            {
                if (index < lastIndex) continue;
                sb.Append(text.AsSpan(lastIndex, index - lastIndex));
                sb.Append($"【{text.Substring(index, pattern.Length)}】");
                lastIndex = index + pattern.Length;
            }
            sb.Append(text.AsSpan(lastIndex));
            return sb.ToString();
        }

        public static List<int> KMPSearch(string text, string pattern)
        {
            var result = new List<int>();
            if (string.IsNullOrEmpty(pattern)) return result;
            int[] lps = ComputeLPSArray(pattern.ToLowerInvariant());
            string t = text.ToLowerInvariant(), p = pattern.ToLowerInvariant();
            int i = 0, j = 0;
            while (i < t.Length)
            {
                if (p[j] == t[i]) { i++; j++; }
                if (j == p.Length) { result.Add(i - j); j = lps[j - 1]; }
                else if (i < t.Length && p[j] != t[i]) { if (j != 0) j = lps[j - 1]; else i++; }
            }
            return result;
        }

        private static int[] ComputeLPSArray(string pattern)
        {
            int[] lps = new int[pattern.Length];
            int len = 0, i = 1;
            while (i < pattern.Length)
            {
                if (pattern[i] == pattern[len]) { len++; lps[i] = len; i++; }
                else if (len != 0) len = lps[len - 1];
                else { lps[i] = 0; i++; }
            }
            return lps;
        }

        public static List<int> BoyerMooreSearch(string text, string pattern)
        {
            var result = new List<int>();
            int m = pattern.Length, n = text.Length;
            if (m == 0 || m > n) return result;
            string t = text.ToLowerInvariant(), p = pattern.ToLowerInvariant();
            int[] badChar = new int[256];
            Array.Fill(badChar, -1);
            for (int i = 0; i < m; i++) badChar[p[i] % 256] = i;
            int s = 0;
            while (s <= (n - m))
            {
                int j = m - 1;
                while (j >= 0 && p[j] == t[s + j]) j--;
                if (j < 0) { result.Add(s); s += (s + m < n) ? m - badChar[t[s + m] % 256] : 1; }
                else s += Math.Max(1, j - badChar[t[s + j] % 256]);
            }
            return result;
        }
    }
}