using System.Collections.Generic;
using System.Linq;
using RecipeSearchApp.Core.Models; // Добавлено .Core

namespace RecipeSearchApp.Core.Services // Добавлено .Core
{
    public static class AnalyticsService
    {
        public static Dictionary<string, double> CalculateCategoryDistribution(IEnumerable<Recipe> recipes)
        {
            var list = recipes.ToList();
            if (list.Count == 0) return [];
            return list.GroupBy(r => r.Category)
                       .ToDictionary(g => g.Key ?? "Без категории", g => (double)g.Count() / list.Count * 100);
        }

        public static double GetAveragePrepTime(IEnumerable<Recipe> recipes) =>
            recipes.Any() ? recipes.Average(r => r.PrepTimeMinutes) : 0;
    }
}