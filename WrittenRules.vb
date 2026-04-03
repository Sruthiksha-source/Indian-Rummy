'------------------ WRITTEN RULES FORM ------------------
Public Class WrittenRules
    Private Sub Form3_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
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
        'need to open rules with key 'r'
        If e.KeyCode = Keys.R Then
            Dim Rulesf As New Form2
            Rulesf.Show()
            Me.Hide()
        End If
    End Sub
    ' this method is to check that the previous form isnt already open - prevents dulicates
    Private Sub SwitchtoPreviousF()
        For Each openf As Form In Application.OpenForms()
            If TypeOf openf Is Form2 Then
                openf.BringToFront() 'present the hidden form again
                Me.Hide()
            End If
        Next
        Dim PreviousF As New Form2() 'form isnt accessible so a new instance will be opened
        PreviousF.Show() 'this is the previous form that will be opened
        Me.Hide()  ' Close Form4 (currentForm)

    End Sub
End Class