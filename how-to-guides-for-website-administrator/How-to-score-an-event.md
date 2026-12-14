# How to record/publish the results of an event

## Browse to the GitHub page

![https://github.com/WellandValleyCC](..\images\how-to-score-image-0.png)

## Sign in

![sign in to GitHub](..\images\how-to-score-image-1.png)

(If you don't yet have an account, speak to Mike Ives or Jon Durnin)

![Landing page](..\images\how-to-score-image-2.png)

## Select the WVCC website repository

![Select WellandValleyCC.github.io from Repositories tab](..\images\how-to-score-image-3.png)

## Browse to the `data` folder

![`data` folder](..\images\how-to-score-image-4.png)

## Locate the season's club events Excel workbook

![ClubEvents_2026.xlsx](..\images\how-to-score-image-5.png)

This needs to be in the `master` branch.

Click on the file and then select to download it to your PC / laptop

![Download button](..\images\how-to-score-image-6.png)

![Downloaded Excel workbook](..\images\how-to-score-image-7.png)

## Edit the results sheet

You may need to enable editing.  The workbook is `.xlsx` meaning there are no macros, so there's no security concerns in doing this.

Look at RoundRobinRiders sheet and EventNN sheet.

For the event on 13th August 2026, you can see that it is event 22 by clicking through to it from the index page https://wellandvalleycc.github.io - look at the URL in the browser.

![wellandvalleycc.github.io Event 22](..\images\how-to-score-image-8.png)

### Enter the rider names or numbers in Column A

![Excel Event Sheet and RoundRobinRiders sheet](..\images\how-to-score-image-9.png)

Column B is used by the scoring system to identify each rider. It is therefore important to ensure that the correct rider has been recognised.

- **WVCC club members (including second-claim members)**
    - Enter either the rider's membership number or their registered name.
    - If entering a name, it **MUST** match the name in the membership records.
    - In either case, Column B will display the rider's membership number, and Column H will display their name.
    - Examples:
        - `699` or `Jonathan Durnin` (not `Jon Durnin`).
        - `1144` or `Jamie Kershaw`.

- **Other riders (including Round Robin riders)**
    - Enter the name from Column A of the `RoundRobinRiders` sheet.
    - A successful match is confirmed when Column B displays the rider's decorated name, as defined in Column D of `RoundRobinRiders`.
    - This includes their first-claim club (where applicable) and the Round Robin club they represent.
    - Example:
        - Enter: `Mike Deely`
        - Column B displays: `Mike Deely (George Fox CS) (RFW)`

**Adding new Round Robin riders**

If a rider is not already listed, add a new row to the `RoundRobinRiders` sheet.

**WVCC members only need to be added if they are second-claim members.** This allows us to record their first-claim club. First-claim WVCC members do not need an entry, as they are already identified through the club membership records.

Complete the following three columns:

- **Column A - Name**
    - Enter the rider's name as it should be entered on the event sheet.
    - Do not include the club name in brackets.

- **Column B - First Claim Club**
    - Enter the rider's first-claim club, if applicable.
    - Leave blank if the rider has no separate first-claim club.

- **Column C - Club**
    - Enter the Round Robin club that the rider represents.
    - For example, `RFW` or `WVCC`.

The remaining columns are populated automatically. In particular, Column D (`Decorated Name`) combines the rider's name with their first-claim club (if supplied) and Round Robin club.

For example:

- Name: `Mike Deely`
- First Claim Club: `George Fox CS`
- Club: `RFW`
- Decorated Name (automatic): `Mike Deely (George Fox CS) (RFW)`

For a second-claim WVCC member, Column C should contain `WVCC`, with their first-claim club recorded in Column B.

Once the rider has been added, enter their name in Column A of the event sheet and check that Column B correctly identifies the rider.

Adding new riders should become increasingly rare as the list grows.

### Set the Road Bike - TT Bike status

Enter `r` in Column F for any riders on a road bike

### Enter the riders' times 

When known, the times go in columns C, D and E.  You can publish start sheets by moving on to commit the updated workbook before the event has been ridden.

DNS, DNF and DQ go in column G when relevant.

### Save the changes to the Excel workbook

Don't forget to save your changes. 

## Commit the updated workbook to the Git repo

Back in the web browser, from where you downloaded the workbook, go back to the `data` folder on the `master` branch.  Select Upload files under the `Add file` button

![Upload files to `master` branch, `data` folder](..\images\how-to-score-image-10.png)

![Upload files page](..\images\how-to-score-image-11.png)

From this page choose the Excel workbook that you've just edited.  And enter a comment in the Commit changes controls.

![Commit the changed workbook](..\images\how-to-score-image-12.png)

- Note that the name of the file you're about to upload is now shown above the comments section
- Enter a suitable comment 
    - E.g. WVCC Event 22 - Round Robin Event 10 results
- Press the Commit changes button

## Wait a few minutes for the magic to happen

The pipelines will automatically run and create the updated websites for both the WVCC site and for the Round Robin site.

The end result here will be Pull Requests which need to be merged in order for the changes to go live. See [How to Merge Results Pull Requests](how-to-merge-results-PRs.md).
