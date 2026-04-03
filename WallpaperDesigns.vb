'------------------ WALLPAPER DESIGN ---------------------
Public Class WallpaperDesigns
    Private Sub Form7_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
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
            If TypeOf openf Is Settings Then
                openf.BringToFront() 'present the hidden form again
                Me.Hide()
            End If
        Next
        Dim PreviousF As New Settings() 'form isnt accessible so a new instance will be opened
        PreviousF.Show() 'this is the previous form that will be opened
        Me.Hide()  ' Close Form4 (currentForm)

    End Sub

    ' selecting the wallpaper design
    Public SelectedW_design As Bitmap

    Private Sub WallpaperDesigns_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'use case for the selected wallpaper design
        Select Case ChoiceSettings.SelectedW_Choice
            Case 1
                RadioButton1.Checked = True
            Case 2
                RadioButton2.Checked = True
            Case 3
                RadioButton3.Checked = True
            Case Else
                'need to have default walllpaper incase an option hasnt been chosen
                RadioButton1.Checked = True
        End Select
    End Sub
    'for each raidobutton clicked the corresponding value is saved
    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked Then
            SelectedW_design = My.Resources.Wallpaper1
            ChoiceSettings.SelectedW_Choice = 1 'saves the value 1 so when form loads - retrieves the saved choice
            MessageBox.Show("Option 1 has been selected")
        End If
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        SelectedW_design = My.Resources.Wallpaper2
        ChoiceSettings.SelectedW_Choice = 2
        MessageBox.Show("Option 2 has been selected")
    End Sub

    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton3.CheckedChanged
        SelectedW_design = My.Resources.Wallpaper3
        ChoiceSettings.SelectedW_Choice = 3
        MessageBox.Show("Option 3 has been selected")
    End Sub
End Class