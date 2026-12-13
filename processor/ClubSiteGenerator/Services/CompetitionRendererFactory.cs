using ClubCore.Models;
using ClubSiteGenerator.Models.Enums;
using ClubSiteGenerator.Renderers;
using ClubSiteGenerator.ResultsGenerator;
using ClubSiteGenerator.Rules;

namespace ClubSiteGenerator.Services
{
    internal static class CompetitionRendererFactory
    {
        public static CompetitionRenderer Create(
            string indexFileName,
            CompetitionResultsSet resultsSet,
            IEnumerable<CalendarEvent> calendar,
            ICompetitionRules rules,
            IDictionary<int, string> eventUrls)
        {
            return resultsSet.CompetitionType switch
            {
                CompetitionType.Seniors => new SeniorsCompetitionRenderer(indexFileName, resultsSet, rules, eventUrls),
                CompetitionType.NevBrooks => new NevBrooksCompetitionRenderer(indexFileName, resultsSet, rules, eventUrls),
                _ => new CompetitionRenderer(indexFileName, resultsSet, rules, eventUrls)
            };
        }
    }
}
