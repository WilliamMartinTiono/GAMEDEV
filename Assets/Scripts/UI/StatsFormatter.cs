using System.Text;
using Lexoria.Battle;
using Lexoria.Managers;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    internal static class StatsFormatter
    {
        public static string Format(BattleStats stats)
        {
            var builder = new StringBuilder();
            builder.AppendLine(Loc.Format("stats.turns", stats.Turns));
            builder.AppendLine(Loc.Format("stats.words", stats.WordsCast));
            builder.AppendLine(string.IsNullOrEmpty(stats.BestWord) ? Loc.Format("stats.best", Loc.Get("stats.none"), 0) : Loc.Format("stats.best", stats.BestWord, stats.BestDamage));
            builder.Append(Loc.Format("stats.total", stats.TotalDamage));
            return builder.ToString();
        }
    }
}
