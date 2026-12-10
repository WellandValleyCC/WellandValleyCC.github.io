# Calendar Setup

## Purpose

This guide describes how to create and validate the event calendar for a new season.

The objective is to:

- Create the new season's event workbook.
- Populate the Calendar sheet from the draft calendar supplied by the Time Trial Committee.
- Generate the required event sheets.
- Remove event data from the previous season.
- Verify that event data can be processed successfully.
- Verify that the website can be generated successfully for the new season.

This process can be completed **before any membership data is available**.

During validation it is expected that all riders may appear as guests because the membership data for the new season has not yet been published.

## Prerequisites

### Draft Calendar

A draft calendar for the new season.

This will typically be supplied by the Time Trial Committee during the autumn or winter preceding the season.

### Public Website Repository

A working clone of the public website repository:

```text
https://github.com/WellandValleyCC/WellandValleyCC.github.io
```

The repository maintains two active branches:

| Branch | Purpose |
|---------|---------|
| `master` | Source code, event data and website generation |
| `gh-pages` | Generated website hosted by GitHub Pages |

Suggested local clone locations:

```text
master   -> C:\repos\wvcc\WellandValleyCC.github.io
gh-pages -> C:\repos\wvcc\pages
```

## Files Required

### Previous Season Events Workbook

The previous season's events workbook.

Example:

```text
C:\repos\wvcc\WellandValleyCC.github.io\data\ClubEvents_2026.xlsx
```

## Create a New Events Workbook

### 1. Create a Feature Branch

Create a feature branch in the website repository.

Example:

```text
feature/2027-season-setup
```

### 2. Create the New Workbook

Open the previous season workbook and save a copy for the new season.

Example:

```text
ClubEvents_2026.xlsx
```

becomes:

```text
ClubEvents_2027.xlsx
```

Save the workbook to:

```text
data\
```

within the repository.

## Populate the Calendar Sheet

Open the new workbook and update the Calendar sheet using the draft calendar supplied by the Time Trial Committee.

Example:

![Example calendar](../../images/NewSeasonSetUp-ExampleCalendar-2027.png)

Take particular care when updating:

- Event dates.
- Course names.
- Event types.
- Hill climb indicators.
- Two-leg event indicators.
- Event sheet names.

The Calendar sheet is the authoritative source used to generate event sheets.

## Generate Event Sheets

### Remove Existing Event Sheets

Delete the season-specific event sheets copied from the previous season.

For example:

```text
Event_01
Event_02
Event_03
...
```

Do not delete:

```text
Ev_example_normal
Ev_example_hillclimb
Ev_example_two_leg
```

as these are the template sheets used to generate new event sheets.

### Run the Sheet Generation Macro

Use the VBA macro below to generate event sheets from the Calendar sheet.

```vb
...
```

### Expected Behaviour

The macro creates one event sheet for each entry in the Calendar sheet.

Template selection is automatic:

| Condition | Template |
|------------|------------|
| Two-leg event | Ev_example_two_leg |
| Hill climb | Ev_example_hillclimb |
| All other events | Ev_example_normal |

If an event sheet already exists it is skipped.

At the end of the run the macro displays a summary of created and skipped sheets.

## Clear Existing Event Data

The generated sheets contain sample rider data copied from the templates.

Clear:

- Column A rider entries.
- All yellow input cells.
- Any remaining event-specific data.

Select all event sheets simultaneously before clearing data to ensure a consistent starting point across the workbook.

Example:

![Clearing old data](../../images/clearing-out-old-event-data.png)

## Validate Event Processing

At this stage membership data for the new season may not yet be available.

This is not a problem.

The purpose of validation is to confirm that:

- The calendar is valid.
- Event sheets generate correctly.
- Processing completes successfully.
- Website pages are produced as expected.

Any riders shown in event sheets will typically be treated as guests.

### Add Sample Event Data

Enter a few test rides into the first event sheet.

Example:

![Sample event data](../../images/Add-sample-riders-to-event-01.png)

Save the workbook.

### Run Event Processing

Open PowerShell.

```powershell
cd C:\repos\wvcc\WellandValleyCC.github.io

python3 scripts/extract_club_events.py data/ClubEvents_2027.xlsx data/extracted/

& "C:\repos\wvcc\WellandValleyCC.github.io\processor\ClubProcessor\bin\Debug\net10.0\ClubProcessor.exe" `
    --mode events `
    --file C:\repos\wvcc\WellandValleyCC.github.io\data\extracted\2027

& "C:\repos\wvcc\WellandValleyCC.github.io\processor\ClubSiteGenerator\bin\Debug\net10.0\ClubSiteGenerator.exe" `
    --year 2027
```

Confirm that processing completes successfully.

## Validate Generated Pages

Serve the generated site locally.

```powershell
dotnet serve -d C:\repos\wvcc\pages\docs -o
```

Verify:

- Events page loads correctly.
- All events appear in the correct order.
- Event dates are correct.
- Test rides appear in Event 01.
- Competition pages generate successfully.
- No obvious formatting issues are present.

## Next Step

Once membership data for the new season becomes available, continue with:

- [Membership Setup](Membership-Setup.md)