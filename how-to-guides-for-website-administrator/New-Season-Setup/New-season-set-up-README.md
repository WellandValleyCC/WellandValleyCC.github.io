# How to set up a new season
This guide walks you through the steps necessary to set up a new season. 
## Prerequisites
- Draft calendar for the new season.
	- This will usually be available from the TT committee, perhaps via email.
- The private repository for the club membership data
	- Clone this from https://github.com/WellandValleyCC/WellandValleyCC.club-membership-private - branch `main`
	- Let's assume it's been cloned to: "C:\repos\wvcc\WellandValleyCC.club-membership-private
- The public repository for the club website
	- Note that this repository maintains two active branches
		- `master` - this is the code behind processing events and generating the live website 
		- `gh-pages` - this is the live website itself, hosted by github pages
	- Clone this from https://github.com/WellandValleyCC/WellandValleyCC.github.io - branch `master`
		- `master` branch - clone to: "C:\repos\wvcc\WellandValleyCC.github.io"
		- `gh-pages` branch - clone to: "C:\repos\wvcc\pages"
## Required Data Files
- Previous season's membership Excel workbook
	- This is usually stored in the private membership repository.
	- e.g. "C:\repos\wvcc\WellandValleyCC.club-membership-private\data\25.01.14 2025 membership list.xlsx"
- Previous season's events data Excel workbook
	- This will be available in this repository, the public github io repository.
	- e.g. "C:\repos\wvcc\WellandValleyCC.github.io\data\ClubEvents_2025.xlsx"
## Steps to Set Up a New Season
### 1: Create New Membership Workbook
1. Create a new feature branch in the private membership repository for the new season.  e.g. "feature/2026-season-setup"
2. Copy/rename the previous season's membership workbook to reflect the new season.
  - e.g. Copy "25.01.14 2025 membership list.xlsx" to "dummy 2026 membership list.xlsx"
  - The club membership secretary will supply the correct file in January of the coming year, well before the season starts.
  - Place the new workbook in the same directory as the previous one.
  - It will be adequate to leave the data as it is for now - we just need to be able to simulate some events to be sure everything is set up correctly.
3. Edit "C:\repos\wvcc\WellandValleyCC.club-membership-private\data\competitors.meta.json" to reference 
the new dummy membership file, with "use_simulated_import_date" set to false.
  - There is no need to force a specific import date, as the new season will not start until 2026.
  - Sample contents of the updated "competitors.meta.json" file:

``` json
{
  "source": "dummy 2026 membership list.xlsx",
  "use_simulated_import_date": false,
  "simulated_import_date": "2025-12-09"
}
```
4. Commit and push the changes to the feature branch.
  - pipeline will run to push the public membership csv to the public repository.
  - e.g. https://github.com/WellandValleyCC/WellandValleyCC.club-membership-private/actions/runs/20066947127
5. Confirm that the pipeline ran.
  - The run viewed on GitHub Actions for the private repository: (https://github.com/WellandValleyCC/WellandValleyCC.club-membership-private/actions/runs/20066947127)
![private repo publishes membership csv to public repo](/images/private-repo-pipeline-run.png)
	- Git commits in the public repository:

```
$ git log master -n 2 --oneline
c095a7a8 (origin/master, origin/HEAD, master) Persisted competitor DB for 2026 import [ci skip]
7af55094 Publish competitors_2026.csv with 248 rows
```

  - Note the pipeline run in the private repository automatically pushed the updated competitors_2026.csv to the public repository.
  - Which in turn, triggered a [new run of action Process Club Data](https://github.com/WellandValleyCC/WellandValleyCC.github.io/actions/runs/20067006338/job/57558181456#step:10:73), resulting in the updated competitor database being persisted for 2026 
    - Note how the Action detects the new competitors_2026.csv file and processes it accordingly to generate the competitor database for 2026.

### 2: Create New Events Workbook
1. Create a new feature branch in the github io repository for the new season.  e.g. "feature/2027-season-setup"

2. Copy/rename the previous season's events workbook to reflect the new season.
  - e.g. Open "ClubEvents_2026.xlsx" and Save-as "ClubEvents_2027.xlsx"
  - Place the new workbook in the "data" directory of the public repository.
	
3. Open the new events workbook in Excel

4. Set up the Calendar sheet using the calendar preview supplied by the time trial committee.

   - E.g. 

     ![Sample calendar](..\images\NewSeasonSetUp-ExampleCalendar-2027.png)

5. Delete the event sheets from the workbook - i.e. Event_01, Event_02, etc. 
   - Do not delete the `Ev_example*` sheets

6. Use this VBA macro to create the required event sheets based on the actual calendar 
    - don't do this too soon - wait for the calendar to settle (December)

``` vb
Option Explicit

Public Sub CreateEventSheetsFromCalendar()

    Const CAL_SHEET As String = "Calendar"
    Const COL_HILLCLIMB As Long = 10 ' J
    Const COL_TWOLEG As Long = 13 ' M
    Const COL_SHEETNAME As Long = 24 ' X

    Const TPL_NORMAL As String = "Ev_example_normal"
    Const TPL_HILLCLIMB As String = "Ev_example_hillclimb"
    Const TPL_TWOLEG As String = "Ev_example_two_leg"

    Dim wsCal As Worksheet, wsNew As Worksheet
    Dim lastRow As Long, r As Long
    Dim shName As String, tplName As String
    Dim created As String, skipped As String
    Dim nCreated As Long, nSkipped As Long

    Set wsCal = ThisWorkbook.Worksheets(CAL_SHEET)
    lastRow = wsCal.Cells(wsCal.Rows.Count, COL_SHEETNAME).End(xlUp).Row

    Application.ScreenUpdating = False
    Application.DisplayAlerts = False

    For r = 2 To lastRow
        shName = Trim$(CStr(wsCal.Cells(r, COL_SHEETNAME).Value))

        If Len(shName) > 0 Then
            If SheetExists(shName) Then
                nSkipped = nSkipped + 1
                skipped = skipped & vbLf & shName
            Else
                ' Two-leg takes priority, so a two-leg hill climb uses the two-leg template
                If UCase$(Trim$(CStr(wsCal.Cells(r, COL_TWOLEG).Value))) = "Y" Then
                    tplName = TPL_TWOLEG
                ElseIf UCase$(Trim$(CStr(wsCal.Cells(r, COL_HILLCLIMB).Value))) = "Y" Then
                    tplName = TPL_HILLCLIMB
                Else
                    tplName = TPL_NORMAL
                End If

                If Not SheetExists(tplName) Then
                    MsgBox "Template sheet '" & tplName & "' not found.", vbCritical
                    GoTo CleanUp
                End If

                ThisWorkbook.Worksheets(tplName).Copy _
                    After:=ThisWorkbook.Worksheets(ThisWorkbook.Worksheets.Count)
                Set wsNew = ThisWorkbook.Worksheets(ThisWorkbook.Worksheets.Count)
                wsNew.Name = shName

                nCreated = nCreated + 1
                created = created & vbLf & shName & " (from " & tplName & ")"
            End If
        End If
    Next r

CleanUp:
    Application.DisplayAlerts = True
    Application.ScreenUpdating = True
    wsCal.Activate

    MsgBox "Created " & nCreated & " sheet(s):" & created & vbLf & vbLf & _
           "Skipped " & nSkipped & " that already exist.", vbInformation

End Sub

Private Function SheetExists(ByVal sName As String) As Boolean
    Dim ws As Worksheet
    On Error Resume Next
    Set ws = ThisWorkbook.Worksheets(sName)
    On Error GoTo 0
    SheetExists = Not ws Is Nothing
End Function
```

  - How the macro behaves

    - Template choice: M = "Y" uses Ev_example_two_leg. Otherwise J = "Y" uses Ev_example_hillclimb. Otherwise it uses Ev_example_normal. Because the two-leg check comes first, a two-leg hill climb uses the two-leg template.

    - Existing sheets: Sheets that already exist are skipped, so no duplicates are made and nothing is overwritten. 
  
    - New sheets: They go at the end of the workbook, and the formulas in the copied sheets keep working. 
  
    - A final message lists what was created and what was skipped.

7. Clear out the previous year's competitors sheet - until subs are being paid, there are no club members!
   - the sample event sheets contain a mix of WVCC members and guests, so at this stage everyone will show as a guest in all the sheets added by the macro above.

     ![Example event sheet showing all riders as guest](/images/NewSeasonSetUp-ExampleEventSheet.png)

   - with this sample data in place, you could do a test run before the season goes live. 

   - e.g. Powershell commands:

  ```
  > cd C:\repos\wvcc\WellandValleyCC.github.io\   
  > python3 scripts/extract_club_events.py data/ClubEvents_2027.xlsx data/extracted/
  > & "C:\repos\wvcc\WellandValleyCC.github.io\processor\ClubProcessor\bin\Debug\net10.0\ClubProcessor.exe" --mode events --file C:\repos\wvcc\WellandValleyCC.github.io\data\extracted\2027
  > & "C:\repos\wvcc\WellandValleyCC.github.io\processor\ClubSiteGenerator\bin\Debug\net10.0\ClubSiteGenerator.exe" --year 2027
  ```

8. Select all the event sheets (`Event_01`, `Event_02`, ...) and clear out column A and all the yellow data cells.
  - Make sure to select all the way down the rows to the bottom of the sheet, so that no old data remains.
  ![Clearing out old event data](/images/clearing-out-old-event-data.png)

9. Open .\data\competitors_2027.csv in Excel and copy the data from the sheet (competitors_2027) into the Competitors sheet in the new events workbook.
  - It's important to copy all the data, including the header row, overwriting any existing data in the Competitors sheet.  This keeps references in the `Event_nn` sheets working 
  - Do not _copy/move_ the sheet from the csv into the workbook in its entirety and then use sheet renaming - this will break references in the `Event_nn` sheets.

## Test the New Season Setup
1. Edit the "ClubEvents_2027.xlsx" workbook to add some test data to the first event.
  - i.e. Add some test rides to `Event_01`
  ![Adding test rides to Event_01](/images/Add-sample-riders-to-event-01.png)
  - Save the workbook.
2. Commit and push the changes to the feature branch.
3. Trigger the `Process Club Data` action manually for the feature branch
  ![Triggering the Process Club Data action manually](/images/trigger-Process-Club-Data-on-feature-branch.png)
	- branch : `feature/2027-season-setup`
	- run mode : `events`
	- year : `2026`
	- verborsity level : `minimal`
4. Confirm the action runs successfully and processes the new events workbook.
5. Trigger the `Generate Static Site` action manually for the feature branch
  ![Triggering the Generate Static Site action manually](/images/trigger-Generate-Static-Site-on-feature-branch.png)
	- branch : `feature/2027-season-setup`
	- year : `2026`
6. Confirm the action runs successfully and generates a pull request for the new site:
  ![Pull request generated by Generate Static Site action](/images/trigger-Process-Club-Data-on-feature-branch.png)
7. Review the pull request to confirm everything looks correct.
  - Using the clone of the repo at `c:\repos\wvcc\pages`, check the commit log: 
  - `$ git log site-update-2027-20261210114434 -n 1 --stat`
```
Mike@DESKTOP-4NOPRLA MINGW64 /c/repos/wvcc/pages (site-update-2027-20261210114434)
$ git log site-update-2027-20261210114434 -n 1 --stat
commit 09931a201c8bd1574187eb9334c4be2c43885385 (HEAD -> site-update-2027-20261210114434, origin/site-update-2027-20261210114434)
Author: WellandValleyCC <25908894+WellandValleyCC@users.noreply.github.com>
Date:   Wed Dec 10 11:44:34 2026 +0000

    Automated site generation for 2027

 docs/competitions/2027-juniors.html         | 134 ++++++++++++++++++++++
 docs/competitions/2027-juveniles.html       | 134 ++++++++++++++++++++++
 docs/competitions/2027-league-1.html        | 134 ++++++++++++++++++++++
 docs/competitions/2027-league-2.html        | 134 ++++++++++++++++++++++
 docs/competitions/2027-league-3.html        | 134 ++++++++++++++++++++++
 docs/competitions/2027-league-4.html        | 134 ++++++++++++++++++++++
 docs/competitions/2027-league-Prem.html     | 134 ++++++++++++++++++++++
 docs/competitions/2027-nev-brooks.html      | 110 ++++++++++++++++++
 docs/competitions/2027-road-bike-men.html   | 134 ++++++++++++++++++++++
 docs/competitions/2027-road-bike-women.html | 134 ++++++++++++++++++++++
 docs/competitions/2027-seniors.html         | 169 ++++++++++++++++++++++++++++
 docs/competitions/2027-veterans.html        | 169 ++++++++++++++++++++++++++++
 docs/competitions/2027-women.html           | 134 ++++++++++++++++++++++
 docs/events/2027-event-01.html              |  51 +++++++++
 docs/events/2027-event-02.html              |  43 +++++++
 docs/events/2027-event-03.html              |  43 +++++++
 docs/events/2027-event-04.html              |  43 +++++++
 docs/events/2027-event-05.html              |  43 +++++++
 docs/events/2027-event-06.html              |  43 +++++++
 docs/events/2027-event-08.html              |  43 +++++++
 docs/events/2027-event-09.html              |  43 +++++++
 docs/events/2027-event-10.html              |  43 +++++++
 docs/events/2027-event-11.html              |  43 +++++++
 docs/events/2027-event-12.html              |  43 +++++++
 docs/events/2027-event-14.html              |  43 +++++++
 docs/events/2027-event-15.html              |  43 +++++++
 docs/events/2027-event-16.html              |  43 +++++++
 docs/events/2027-event-17.html              |  43 +++++++
 docs/events/2027-event-18.html              |  43 +++++++
 docs/events/2027-event-19.html              |  43 +++++++
 docs/events/2027-event-20.html              |  43 +++++++
 docs/events/2027-event-21.html              |  43 +++++++
 docs/events/2027-event-22.html              |  43 +++++++
 docs/events/2027-event-23.html              |  43 +++++++
 docs/events/2027-event-24.html              |  43 +++++++
 docs/events/2027-event-25.html              |  43 +++++++
 docs/events/2027-event-26.html              |  43 +++++++
 docs/events/2027-event-28.html              |  43 +++++++
 docs/preview.html                           |  77 +++++++------
 39 files changed, 2909 insertions(+), 39 deletions(-)
```
  - Serve the site locally using `dotnet serve -d C:\repos\wvcc\pages\docs -o`
  - Check the Events page to confirm the new events are listed correctly.
  - Check the first event to confirm the test rides are shown correctly.
  - Check other pages as necessary to confirm everything looks good.

