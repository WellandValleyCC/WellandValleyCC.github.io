Attribute VB_Name = "EventSheetCreationModule"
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

