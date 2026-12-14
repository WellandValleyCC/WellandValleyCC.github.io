# Calendar Setup

## Purpose

This guide describes how to create and validate the event calendar for a new season.

The objective is to:

- Create the new season's event workbook.
- Populate the Calendar sheet from the draft calendar.
- Generate the required event sheets.
- Verify that event processing completes successfully.
- Validate the generated website pages.
- Prepare the workbook for use in the new season.

This process does not depend on membership data and can be completed before the first membership workbook becomes available.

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

Enter or update:

- Event dates.
- Event start times.
- Event names.
- Course names.
- Event distances.
- Any other event details supplied by the Time Trial Committee.

Many of the columns on this sheet are calculated automatically using workbook formulae.

Formula-driven cells are shown with a pale grey background. These values should not normally require manual editing.

Once the Calendar sheet has been updated and reviewed, the event sheets can be created from the template sheets.

## Generate Event Sheets

### Remove Existing Event Sheets

Before creating the new season's event sheets, remove the event sheets copied from the previous season.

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

### Event Sheet Creation

Event sheets can be created manually by copying the appropriate template sheet and renaming it to match the sheet name shown in the Calendar sheet.

The workbook includes the following template sheets:

```text
Ev_example_normal
Ev_example_hillclimb
Ev_example_two_leg
```

For convenience, a VBA module is provided:

[EventSheetCreationModule.bas](EventSheetCreationModule.bas)

The module simply automates the creation of event sheets from the template sheets and is not required for normal workbook operation.

To use it:

Import EventSheetCreationModule.bas into the workbook's VBA project.
Run CreateEventSheetsFromCalendar.
Confirm that the required event sheets have been created.
Remove the imported module before saving the workbook.

The workbook should ultimately be saved as a standard .xlsx workbook without any VBA modules.

### Expected Result

The workbook should contain one event sheet for each event listed in the Calendar sheet.

Template selection should be as follows:

| Condition | Template |
|------------|------------|
| Two-leg event | Ev_example_two_leg |
| Hill climb | Ev_example_hillclimb |
| All other events | Ev_example_normal |

When using the VBA helper module:

- Existing event sheets are skipped and are not overwritten.
- A summary of created and skipped sheets is displayed when processing completes.

## Validate the New Season

At this stage membership data for the new season may not yet be available.

This is not a problem.

The generated event sheets contain sample rider data copied from the template sheets. This data is useful during validation because it allows generated event and competition pages to be reviewed before the workbook is prepared for use.

The purpose of validation is to confirm that:

- The calendar is valid.
- Event sheets generate correctly.
- Processing completes successfully.
- Website pages are produced as expected.

### Run Event Processing

The following commands extract data from the workbook, process the event data and generate the website pages for the new season.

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

- The Events page loads successfully.
- All events are present.
- Events appear in the correct order.
- Event dates and titles are correct.
- Sample rider data is displayed correctly.
- Competition pages are generated.
- No obvious formatting or navigation problems are present.

## Prepare the Workbook for Use
At this point the calendar and generated website pages have been validated successfully.

The generated event sheets still contain sample rider data copied from the template sheets. Before the season begins this data must be removed.

Clear the sample data from each event sheet as appropriate for that sheet type.

This will typically include:

- Rider entries.
- Event results.
- Yellow input cells.
- Any other event-specific data copied from the template.

Take particular care with two-leg events and other specialised event types, as these sheets contain additional data rows and columns that are not present in a standard event sheet.

Example:

![Clearing old data](../../images/clearing-out-old-event-data.png)

Save the workbook.

## Expected Outcome

By this stage:

- A new ClubEvents_YYYY.xlsx workbook exists for the upcoming season.
- The Calendar sheet reflects the latest draft calendar.
- Event sheets have been generated.
- Previous season event data has been removed.
- The workbook can be processed successfully.
- Website pages have been generated successfully.
- The generated site has been reviewed locally.

The season calendar is now ready.

## Next Step

Once membership data for the new season becomes available, continue with:

- [Membership Setup](Membership-Setup.md)