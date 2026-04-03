'------------- SETTINGS FORM ---------------------
Public Class Settings
    'when card designs are picked then form6 is opened and present form is hidden so is accessible.
    Private Sub Design_C_Click(sender As Object, e As EventArgs) Handles Design_C.Click
        Dim Cform As New CardDesigns
        Cform.Show()
        Me.Hide()
    End Sub
    'when wallpaper designs are picked then form7 is opened and present form is hidden so is accessible
    Private Sub Design_W_Click(sender As Object, e As EventArgs) Handles Design_W.Click
        Dim Wallform As New WallpaperDesigns
        Wallform.Show()
        Me.Hide()
    End Sub
    ''this keydown function allows the use of special keys to access game forms
    Private Sub Form5_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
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
    ' this method is to check that the previous form isnt already open - prevents duplicates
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