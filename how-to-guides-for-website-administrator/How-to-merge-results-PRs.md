# How to Merge Results Pull Requests

When event results are processed, an automated pull request (PR) is created to update the WVCC website.

Before merging the PR, check that only the expected files have changed.

## 1. Review the Pull Request

Open the PR in GitHub.

![Pull request overview](../images/how-to-merge-results-prs-image-01.png)

### Check the Number of Files Changed

Look at the **Files changed** tab.

Normally, the changes should include:

- One file for the event being processed.
- Files for each of the competitions affected by that event.

Depending on the event, up to approximately 15 changed files may be reasonable.

### Check Which Files Have Changed

Click **Files changed** to see the list of affected files.

Check that the files correspond to the event being processed and the competitions it contributes to.

**This is not a check that Club Processor has calculated the results correctly.** The purpose is simply to confirm that the expected files have changed.

Unexpected changes may indicate that other sheets in the source Excel workbook were accidentally modified.

If unexpected files appear, investigate before merging the PR.

## 2. Merge the Pull Request

Once satisfied that the changed files are as expected:

1. Return to the **Conversation** tab.
2. Click **Merge pull request**.
3. Review the commit message and extended description.

![Confirm merge](../images/how-to-merge-results-prs-image-02.png)

The default commit message and extended description should normally be suitable without modification.

Click **Confirm merge**.

## 3. Delete the Branch

Once the PR has been merged, GitHub confirms that it has been successfully merged and closed.

![Delete branch](../images/how-to-merge-results-prs-image-03.png)

Click **Delete branch** to remove the temporary branch created for the website update.

## 4. Round Robin Events

If the event is part of the Round Robin competition:

1. Open the [Round Robin Pull Requests](https://github.com/RoundRobinTT/RoundRobinTT.github.io/pulls) page.
2. Locate the corresponding PR.
3. Repeat the review, merge and branch deletion process described above.

## 5. Wait for the Website to Update

Once the PR has been merged, the updated website pages will be published automatically.

Allow time for the changes to go live.

Once the website has updated, check that the event results page is available and displays the expected event.