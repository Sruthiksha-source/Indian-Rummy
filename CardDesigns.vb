'------------------ CARD DESIGNS ----------------
Public Class CardDesigns
    Private Sub Form6_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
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

    Public selectedC_Design As Bitmap
    'card design needs to be saved properly where default mode isnt used despite the user choosing.

    Private Sub CardDesigns_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Select Case ChoiceSettings.SelectedC_choice
            Case 1
                RadioButton1.Checked = True
            Case 2
                RadioButton2.Checked = True
            Case 3
                RadioButton3.Checked = True
            Case Else 'default option
                RadioButton1.Checked = True
        End Select
    End Sub
    'for each radiobutton corresponding option must be saved
    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked Then
            selectedC_Design = My.Resources.CardBack_1
            ChoiceSettings.SelectedC_choice = 1 'saves value 1 so when form reloads - retreives the saved choice
            MessageBox.Show("Option 1 selected")
        End If
    End Sub
    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked Then
            selectedC_Design = My.Resources.CardBack_2
            ChoiceSettings.SelectedC_choice = 2 'saves value 2 so when form reloads - retreives the saved choice
            MessageBox.Show("Option 2 selected")
        End If
    End Sub
    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked Then
            selectedC_Design = My.Resources.CardBack_3
            ChoiceSettings.SelectedC_choice = 3 'saves value 3 so when form reloads - retreives the saved choice
            MessageBox.Show("Option 3 selected")
        End If
    End Sub
End Class