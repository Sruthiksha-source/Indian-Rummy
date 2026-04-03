
'----------- RULES FORM --------------
Public Class Form2
    'enables the user to go to the written rules form
    Private Sub W_Rules_Click(sender As Object, e As EventArgs) Handles W_Rules.Click
        Dim WrittenRForm As New WrittenRules()
        WrittenRForm.Show()
        Me.Hide()
    End Sub
    'endables the user to go to the video rules form
    Private Sub V_Rules_Click(sender As Object, e As EventArgs) Handles V_Rules.Click
        Dim VideoRForm As New VideoRules()
        VideoRForm.Show()
        Me.Hide()
    End Sub
    'this allows the required specific keys to access the specfic forms
    Private Sub Form2_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        ' Need to be able to access the previous form by pressing 'b'
        If e.KeyCode = Keys.B Then
            ' need to call method to go to previous form. 
            SwitchtoPreviousF()
        End If
        ' Need to open settings with key 's'
        If e.KeyCode = Keys.S Then
            Dim SettingsF As New Settings
            SettingsF.Show()
            Me.Hide()
        End If

    End Sub
    ' this method is to check that the previous form isnt already open - prevents dulicates
    Private Sub SwitchtoPreviousF()
        For Each openf As Form In Application.OpenForms()
            If TypeOf openf Is StartingInterface Then
                openf.BringToFront() 'present the hidden form again
                Me.Hide()
            End If
        Next
        Dim PreviousF As New StartingInterface() 'form isnt accessible so a new instance will be opened
        PreviousF.Show() 'this is the previous form that will be opened
        Me.Hide()  ' Close Form4 (currentForm)
    End Sub
End Class