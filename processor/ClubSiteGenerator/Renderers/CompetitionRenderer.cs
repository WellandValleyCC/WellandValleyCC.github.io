using ClubCore.Models;
using ClubCore.Models.Enums;
using ClubCore.Utilities;
using ClubSiteGenerator.Models;
using ClubSiteGenerator.ResultsGenerator;
using ClubSiteGenerator.Rules;
using ClubSiteGenerator.Utilities;
using System.Net;
using System.Text;

namespace ClubSiteGenerator.Renderers
{
    public class CompetitionRenderer : HtmlRendererBase
    {
        private readonly CompetitionResultsSet resultsSet;
        private readonly ICompetitionRules rules;
        private readonly IDictionary<int, string> eventUrls;
        private readonly IReadOnlyList<CalendarEvent> calendar;
        private readonly string competitionTitle;

        protected readonly List<string> columnTitles;

        protected override string PageTypeClass => "competition-page";

        public CompetitionRenderer(
            string indexFileName, 
            CompetitionResultsSet resultsSet, 
            ICompetitionRules rules, 
            IDictionary<int, string> eventUrls)
            : base(indexFileName)
        {
            this.resultsSet = resultsSet;
            this.rules = rules;
            this.eventUrls = eventUrls;
            this.calendar = resultsSet.ClubChampionshipCalendar.OrderBy(ev => ev.EventNumber).ToList();
            this.competitionTitle = resultsSet.DisplayName;

            // columnTitles = fixed + event names
            columnTitles = GroupedFixedColumns
                .SelectMany(group =>
                    group.SubTitles.Count == 0
                        ? new[] { group.GroupTitle }
                        : group.SubTitles.Select(sub => $"{group.GroupTitle}: {sub}")
                )
                .Concat(this.calendar.Select(ev => ev.EventName))
                .ToList();
        }

        protected virtual IReadOnlyList<(string GroupTitle, IReadOnlyList<string> SubTitles)> GroupedFixedColumns =>
            new (string, IReadOnlyList<string>)[]
            {
                ("Name", Array.Empty<string>()),

                ("Full Competition", new[] { "Rank", "Ridden", Rules.FullCompetitionTitle }),
                ("Tens Competition", new[] { "Rank", "Ridden", Rules.TenMileTitle }),
            };

        protected int FirstEventIndex =>
            GroupedFixedColumns.Sum(group => group.SubTitles.Count == 0 ? 1 : group.SubTitles.Count);

        protected ICompetitionRules Rules => rules;

        protected override string TitleElement()
            => $"<title>{WebUtility.HtmlEncode(competitionTitle)}</title>";

        protected override string HeaderHtml()
        {
            var sb = new StringBuilder();

            // Banner area: title + nav
            sb.AppendLine("<div class=\"wvcc-banner-header\">");

            sb.AppendLine($"  <h1>{WebUtility.HtmlEncode(competitionTitle)}</h1>");

            sb.AppendLine("  <nav class=\"competition-nav\" aria-label=\"Competition navigation\">");
            sb.AppendLine($"    <a class=\"prev\" href=\"{resultsSet.PrevLink}\" aria-label=\"Previous\">{resultsSet.PrevLabel}</a>");
            sb.AppendLine($"    <a class=\"index\" href=\"../{IndexFileName}\" aria-current=\"page\" aria-label=\"Back to index\">Index</a>");
            sb.AppendLine($"    <a class=\"next\" href=\"{resultsSet.NextLink}\" aria-label=\"Next\">{resultsSet.NextLabel}</a>");
            sb.AppendLine("  </nav>");

            sb.AppendLine("</div>"); // end banner

            // Rules + legend (outside banner)
            sb.AppendLine("<div class=\"rules-and-legend\">");

            sb.AppendLine("  <section class=\"competition-rules\">");
            sb.AppendLine("    <p>");
            sb.AppendLine($"      {WebUtility.HtmlEncode(resultsSet.EligibilityStatement)}");
            sb.AppendLine("      To qualify, you must ride at least two non-ten TTs – e.g. 9.5 mile hard-ride, 25 mile TT, etc.");
            sb.AppendLine("      <br/>");
            sb.AppendLine($"      {Rules.RuleTextMixedCompetition}");
            sb.AppendLine("    </p>");
            sb.AppendLine("  </section>");

            sb.AppendLine("  <div class=\"legend\">");
            sb.AppendLine("    <span class=\"ten-mile-event\">10‑mile events</span>");
            sb.AppendLine("    <span class=\"non-ten-mile-event\">Other events</span>");
            sb.AppendLine("  </div>");

            sb.AppendLine("</div>");

            return sb.ToString();
        }

        protected override string ResultsTableHtml()
        {
            var sb = new StringBuilder();
            sb.AppendLine("<table class=\"results\">");
            sb.AppendLine(RenderHeader());
            sb.AppendLine(RenderBody());
            sb.AppendLine("</table>");
            return sb.ToString();
        }

        private string RenderHeader()
        {
            var sb = new StringBuilder();

            sb.AppendLine("<thead>");

            sb.AppendLine(RenderEventNumberRow()); // Row 1
            sb.AppendLine(RenderEventTitleRow());  // Row 2

            foreach (var row in RenderIntermediateHeaderRows())
            {
                sb.AppendLine(row);
            }

            sb.AppendLine(RenderEventDateRow());   // Final row

            sb.AppendLine("</thead>");

            return sb.ToString();
        }

        protected virtual int HeaderRowCount => 3;

        protected virtual IEnumerable<string> RenderIntermediateHeaderRows()
        {
            yield break;
        }

        private string RenderEventNumberRow()
        {
            var sb = new StringBuilder();
            sb.AppendLine("<tr class=\"event-number-row\">");

            foreach (var (group, subs) in GroupedFixedColumns)
            {
                if (subs.Count == 0)
                {
                    sb.AppendLine(
                        $"<th rowspan=\"{HeaderRowCount}\" class=\"fixed-column-title\">" +
                        $"{WebUtility.HtmlEncode(group)}" +
                        "</th>");
                }
                else
                {
                    sb.AppendLine(
                        $"<th rowspan=\"2\" colspan=\"{subs.Count}\" class=\"fixed-column-title\">" +
                        $"{WebUtility.HtmlEncode(group)}" +
                        "</th>");
                }
            }

            foreach (var ev in calendar)
            {
                var cssClass = ev.IsEvening10
                    ? "ten-mile-event"
                    : "non-ten-mile-event";

                sb.AppendLine(
                    $"<th class=\"event-number {cssClass}\">{ev.EventNumber}</th>");
            }

            sb.AppendLine("</tr>");

            return sb.ToString();
        }

        protected virtual string RenderEventTitleRow()
        {
            var sb = new StringBuilder();
            sb.AppendLine("<tr class=\"event-title-row\">");

            var colIndex = FirstEventIndex;
            foreach (var ev in calendar)
            {
                var cssClass = ev.IsEvening10 ? "ten-mile-event" : "non-ten-mile-event";

                // Add cancelled-event class if IsCancelled
                if (ev.IsCancelled)
                {
                    cssClass += " cancelled-event";
                }

                // Add postponed-event class if IsPostponed
                if (ev.IsPostponed)
                {
                    cssClass += " postponed-event";
                }

                // Add shortened-event class if IsShortenedTen
                if (ev.IsShortenedTen)
                {
                    cssClass += " shortened-event";
                }

                // If shortened from nominal distance, append actual miles
                var title = ev.IsShortenedTen
                    ? $"{ev.EventName} ({ev.Miles:0.##}mi)"
                    : ev.EventName;

                var eventUrl = GetEventResultsUrl(ev);

                var encodedTitle = WebUtility.HtmlEncode(title);

                var titleHtml = string.IsNullOrEmpty(eventUrl)
                    ? encodedTitle
                    : $"<a href=\"{WebUtility.HtmlEncode(eventUrl)}\">{encodedTitle}</a>";

                sb.AppendLine(
                    $"<th class=\"event-title {cssClass}\" data-col-index=\"{colIndex}\">{titleHtml}</th>"
                );

                colIndex++;
            }

            sb.AppendLine("</tr>");
            return sb.ToString();
        }

        private string? GetEventResultsUrl(CalendarEvent ev)
        {
            return eventUrls.TryGetValue(ev.EventNumber, out var url) ? url : null;
        }

        protected virtual string RenderEventDateRow()
        {
            var sb = new StringBuilder();
            sb.AppendLine("<tr class=\"event-date-row\">");

            int colIndex = 1;

            // Walk the grouped fixed columns
            foreach ((string groupTitle, IReadOnlyList<string> subTitles) in GroupedFixedColumns)
            {
                if (subTitles.Count > 0)
                {
                    foreach (var sub in subTitles)
                    {
                        sb.AppendLine($"<th data-col-index=\"{colIndex}\">{WebUtility.HtmlEncode(sub)}</th>");
                        colIndex++;
                    }
                }
                else
                {
                    // no sub‑headers --> skip, because the group spans all rows already
                }
            }

            // Now emit event date cells
            foreach (var ev in calendar)
            {
                var cssClass = ev.IsEvening10 ? "ten-mile-event" : "non-ten-mile-event";
                sb.AppendLine($"<th class=\"event-date {cssClass}\">{ev.EventDate:ddd dd/MM/yy}</th>");
            }

            sb.AppendLine("</tr>");
            return sb.ToString();
        }

        protected virtual string RenderAdditionalHeaderRows()
        {
            return string.Empty;
        }

        private string RenderBody()
        {
            var sb = new StringBuilder();
            sb.AppendLine("<tbody>");

            foreach (var result in resultsSet.ScoredRides)
                sb.AppendLine(RenderRow(result));

            sb.AppendLine("</tbody>");
            return sb.ToString();
        }

        private string RenderRow(CompetitorResult result)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<tr>");

            foreach (var cell in BuildCells(result).Select((value, index) => RenderCell(value, index, result.Competitor)))
                sb.AppendLine(cell);

            sb.AppendLine("</tr>");
            return sb.ToString();
        }

        protected virtual IEnumerable<object> BuildCells(CompetitorResult result)
        {
            // Name
            yield return result.Competitor.FullName;

            // FULL COMPETITION
            yield return result.FullCompetition.RankDisplay;        // Rank
            yield return BuildFullCompetitionEventsCell(result);    // Events (combined)
            yield return result.FullCompetition.PointsDisplay;      // Best 11

            // TENS COMPETITION
            yield return result.TenMileCompetition.RankDisplay;     // Rank
            yield return result.EventsCompletedTens.ToString();     // Events (tens only)
            yield return result.TenMileCompetition.PointsDisplay;   // Best 10

            // Per-event columns
            foreach (var ev in calendar.OrderBy(e => e.EventNumber))
            {
                var hasStatus = result.EventStatuses.TryGetValue(ev.EventNumber, out var status);
                var hasPoints = result.EventPoints.TryGetValue(ev.EventNumber, out var points);

                string display;
                if (!hasStatus)
                {
                    display = "-";
                }
                else
                {
                    display = status switch
                    {
                        RideStatus.Valid => points.HasValue
                            ? Math.Round(points.Value, MidpointRounding.AwayFromZero).ToString()
                            : string.Empty,
                        _ => status.GetDisplayName() ?? string.Empty
                    };
                }

                yield return display;
            }
        }

        private string BuildFullCompetitionEventsCell(CompetitorResult result)
        {
            int tens = result.EventsCompletedTens;
            int nonTens = result.EventsCompletedOther;
            int total = tens + nonTens;

            bool qualified = nonTens >= 2;

            string totalClass = qualified ? "events-total-qualified" : "events-total-unqualified";

            return
                $"<span class=\"{totalClass}\">{total}</span> " +
                $"<span class=\"events-breakdown\">(" +
                    $"<span class=\"events-nonten\">{nonTens}</span>+" +
                    $"<span class=\"events-ten\">{tens}</span>" +
                $")</span>";
        }

        protected virtual string RenderRawHtmlCell(string html)
    => $"<td>{html}</td>";

        protected virtual string RenderCell(object cellValue, int index, Competitor competitor)
        {
            // Convert anything to a string for the base renderer
            var encoded = WebUtility.HtmlEncode(cellValue?.ToString() ?? "");

            // Fixed columns
            if (index < FirstEventIndex)
            {
                return index switch
                {
                    0 => RenderNameCell(competitor, encoded),

                    1 => RenderRankFullCell(encoded),
                    2 => RenderRawHtmlCell(cellValue.ToString()),
                    3 => RenderFullCompetitionPointsCell(encoded, competitor),

                    4 => RenderRankTensCell(encoded),
                    5 => RenderEventsTensCell(encoded),
                    6 => RenderTensCompetitionPointsCell(encoded, competitor),

                    _ => RenderEventCell(encoded, calendar[index - FirstEventIndex])
                };
            }

            // Event columns (default behaviour)
            var ev = calendar[index - FirstEventIndex];
            return RenderEventCell(encoded, ev);
        }


        protected virtual string RenderNameCell(Competitor competitor, string encodedValue)
            => $"<td class=\"competitor-name\">{encodedValue}</td>";

        protected virtual string RenderRankFullCell(string encodedValue)
            => $"<td class=\"rank-full\">{encodedValue}</td>";

        protected virtual string RenderRankTensCell(string encodedValue)
            => $"<td class=\"rank-tens\">{encodedValue}</td>";

        protected virtual string RenderEventsTensCell(string encodedValue)
            => $"<td class=\"events-tens\">{encodedValue}</td>";

        protected virtual string RenderEventsOtherCell(string encodedValue)
            => $"<td class=\"events-other\">{encodedValue}</td>";

        protected virtual string RenderFullCompetitionPointsCell(string encodedValue, Competitor competitor)
        {
            var podiumClass = GetPodiumClassForFullCompetition(competitor);
            var mixedScoreCssClass = string.IsNullOrEmpty(podiumClass)
                ? "mixed-score"
                : $"mixed-score {podiumClass}";
            return $"<td class=\"{mixedScoreCssClass}\">{encodedValue}</td>";
        }

        protected virtual string RenderTensCompetitionPointsCell(string encodedValue, Competitor competitor)
        {
            var podiumClass = GetPodiumClassForTenMileCompetition(competitor);
            var tensScoreCssClass = string.IsNullOrEmpty(podiumClass)
                ? "tens-score"
                : $"tens-score {podiumClass}";
            return $"<td class=\"{tensScoreCssClass}\">{encodedValue}</td>";
        }

        protected virtual string RenderEventCell(string encodedValue, CalendarEvent ev)
        {
            var cssClass = ev.IsEvening10 ? "ten-mile-event" : "non-ten-mile-event";
            return $"<td class=\"{cssClass}\">{encodedValue}</td>";
        }

        protected string? GetPodiumClassForFullCompetition(Competitor competitor)
        {
            var result = resultsSet.ScoredRides.FirstOrDefault(r => r.Competitor == competitor);
            return result?.FullCompetition.Rank switch
            {
                1 => "gold",
                2 => "silver",
                3 => "bronze",
                _ => string.Empty
            };
        }

        protected string? GetPodiumClassForTenMileCompetition(Competitor competitor)
        {
            var result = resultsSet.ScoredRides.FirstOrDefault(r => r.Competitor == competitor);
            return result?.TenMileCompetition.Rank switch
            {
                1 => "gold",
                2 => "silver",
                3 => "bronze",
                _ => string.Empty
            };
        }
    }
}
