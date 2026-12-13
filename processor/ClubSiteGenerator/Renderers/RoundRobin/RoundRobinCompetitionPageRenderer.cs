using ClubSiteGenerator.ResultsGenerator.RoundRobin;

namespace ClubSiteGenerator.Renderers.RoundRobin
{
    public abstract class RoundRobinCompetitionPageRenderer<T>
        : RoundRobinPageRenderer
    {
        protected new RoundRobinCompetitionResultsSet<T> ResultsSet { get; }
        protected Dictionary<int, string> EventUrls { get; }

        protected RoundRobinCompetitionPageRenderer(
            string indexFileName,
            RoundRobinCompetitionResultsSet<T> resultsSet,
            Dictionary<int, string> eventUrls)
            : base(indexFileName, resultsSet)
        {
            ResultsSet = resultsSet;
            EventUrls = eventUrls;
        }
    }
}
