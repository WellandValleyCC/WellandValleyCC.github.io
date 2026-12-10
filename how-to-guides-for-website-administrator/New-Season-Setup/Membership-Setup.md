# Membership Setup

## Scope

This guide describes the first membership import for a new season.

Once the season is underway, subsequent membership updates should be performed using:

- [Membership Update Guide](../Membership-Update-README.md)

The first membership import differs from a routine update because competitor data may not yet have been published for the season and the events workbook may still contain placeholder competitor information.

## Purpose

This guide describes how to publish membership data for a new season and update the events workbook so that club members are correctly recognised.

The objective is to:

- Publish competitor data for the new season.
- Generate the competitor database.
- Update the Competitors sheet in the events workbook.
- Verify that club members are recognised correctly.
- Prepare the season for live event scoring.

This guide should normally be completed once the Membership Secretary has supplied the first membership workbook for the new season.

## Prerequisites

### Calendar Setup Completed

The season calendar should already have been prepared and validated.

See:

- [Calendar Setup](Calendar-Setup.md)

### Membership Workbook

The latest membership workbook supplied by the Membership Secretary.

Example:

```text
25.03.07 2026 membership list.xlsx
```

### Private Membership Repository

A working clone of:

```text
https://github.com/WellandValleyCC/WellandValleyCC.club-membership-private
```

Suggested location:

```text
C:\repos\wvcc\WellandValleyCC.club-membership-private
```

### Public Website Repository

A working clone of:

```text
https://github.com/WellandValleyCC/WellandValleyCC.github.io
```

Suggested location:

```text
C:\repos\wvcc\WellandValleyCC.github.io
```

## Update the Membership Repository

Ensure that the local repository is up to date and that you are working on the `main` branch.

```powershell
git checkout main
git pull
```

## Add the Initial Membership Workbook

Copy the membership workbook supplied by the Membership Secretary into the repository's data directory.

Example:

```text
C:\repos\wvcc\WellandValleyCC.club-membership-private\data
```

The file name should reflect the date and season where possible.

Example:

```text
26.03.07 2027 membership list.xlsx
```

## Update competitors.meta.json

Edit:

```text
data\competitors.meta.json
```

Update the `source` property so that it references the new membership workbook.

Example:

```json
{
  "source": "26.03.07 2027 membership list.xlsx",
  "use_simulated_import_date": false,
  "simulated_import_date": "2026-12-10"
}
```

For normal operation:

```json
"use_simulated_import_date": false
```

should be used.

## Publish Competitor Data

Commit and push the changes.

```powershell
git add .
git commit -m "Publish 2027 membership data"
git push
```

Pushing to `main` will automatically trigger the repository workflow.

The workflow will:

- Process the membership workbook.
- Generate a competitors CSV file for the season.
- Publish the generated data to the public repository.

## Verify Membership Publication

Confirm that the workflow completes successfully.

Example:

![Successful membership publication workflow](../../images/competitor-mode-pipeline.png)

Verify that:

- The workflow completes successfully.
- A new `competitors_YYYY.csv` file has been published.
- The public repository receives the generated commit.

## Verify Competitor Database Generation

The update to the public repository should automatically trigger the Process Club Data workflow.

Verify that:

- The Process Club Data workflow completes successfully.
- A competitor database has been generated for the new season.
- No processing errors are reported.

Example:

![Competitor database generation](../../images/build-test-run-updates-competitor-DB.png)

## Update the Events Workbook

Open:

```text
competitors_YYYY.csv
```

in Excel.

Open the season events workbook:

```text
ClubEvents_YYYY.xlsx
```

Copy all rows from the competitors CSV sheet, including the header row.

Paste the data into the existing Competitors sheet in the season workbook, replacing any existing contents.

### Important

Copy and paste the data into the existing Competitors sheet.

Do not:

- Move the worksheet.
- Rename worksheets.
- Replace the worksheet with a copied sheet from the CSV workbook.

The event sheets contain references to the existing Competitors sheet and these references must remain intact.

## Validate Competitor Import

Open one or more event sheets and confirm that competitors are recognised correctly.

Verify that:

- Club members are identified as members.
- Guests are identified as guests.
- Rider lookups work correctly.
- No formula errors are visible.

## Expected Outcome

By this stage:

- Membership data for the new season has been published.
- A competitors CSV file exists for the new season.
- The competitor database has been generated.
- The Competitors sheet has been updated.
- Club members are recognised correctly.
- The season is ready for live event scoring.

## Related Guides

- [Calendar Setup](Calendar-Setup.md)
- [How to Score an Event](../How-to-score-an-event.md)