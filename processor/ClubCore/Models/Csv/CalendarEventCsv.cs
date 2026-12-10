using CsvHelper.Configuration.Attributes;

namespace ClubCore.Models.Csv
{
    public class CalendarEventCsv
    {
        [Name("Event Number")]
        public int? EventNumber { get; set; }

        [Name("Date")]
        public string DateRaw { get; set; } = string.Empty;

        [Name("Start time")]
        public string StartTimeRaw { get; set; } = string.Empty;

        [Name("Event Name")]
        public string EventName { get; set; } = string.Empty;

        [Name("Round Robin Club")]
        public string RoundRobinClub { get; set; } = string.Empty;

        [Name("Miles")]
        public string MilesRaw { get; set; } = string.Empty;

        [Name("Location / Course")]
        public string Location { get; set; } = string.Empty;

        [Name("NevBrooksBenchmarkSeconds")]
        public string NevBrooksBenchmarkSecondsRaw { get; set; } = string.Empty;


        [Name("Hill Climb")]
        public string HillClimbRaw { get; set; } = string.Empty;

        [Name("Club Championship")]
        public string ClubChampRaw { get; set; } = string.Empty;

        [Name("Non-Standard 10")]
        public string NonStd10Raw { get; set; } = string.Empty;

        [Name("Evening 10")]
        public string Evening10Raw { get; set; } = string.Empty;

        [Name("Shortened Ten")]
        public string ShortenedTenRaw { get; set; } = string.Empty;

        [Name("Hard Ride Series")]
        public string HardRideRaw { get; set; } = string.Empty;

        [Name("Round Robin Event")]
        public string RoundRobinEventRaw { get; set; } = string.Empty;

        [Name("Two Leg Event")]
        public string TwoLegEventRaw { get; set; } = string.Empty;

        [Name("Leg 1 Name")]
        public string Leg1Name { get; set; } = string.Empty;

        [Name("Leg 2 Name")]
        public string Leg2Name { get; set; } = string.Empty;

        [Name("Leg 1 Miles")]
        public string? Leg1MilesRaw { get; set; }

        [Name("Leg 2 Miles")]
        public string? Leg2MilesRaw { get; set; }

        [Name("Sheet Name")]
        public string SheetName { get; set; } = string.Empty;

        [Name("isCancelled")]
        public string CancelledRaw { get; set; } = string.Empty;

        [Name("isPostponed")]
        public string PostponedRaw { get; set; } = string.Empty;
    }
}
