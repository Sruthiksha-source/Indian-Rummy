
'-------- STARTING  INTERFACE --------
Public Class StartingInterface
    'when PLAY button clicked
    Private Sub Play_Click(sender As Object, e As EventArgs) Handles Play.Click
        Dim Playform As New PlayOptions()
        Playform.Show()
        Me.Hide()
    End Sub
    'when RULES button clicked
    Private Sub Rules_Click(sender As Object, e As EventArgs) Handles Rules.Click
        Dim RuleForm As New Form2()
        RuleForm.Show()
        Me.Hide()
    End Sub
    'when SETTINGS button clicked
    Private Sub Settings_Click(sender As Object, e As EventArgs) Handles Settings.Click
        Dim SettingForm As New Settings()
        SettingForm.Show()
        Me.Hide()
    End Sub
    'this allows the specific keys to be used within this form to open ot
    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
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
    'button to check the connection to the database
    'calls the function in the databse module to check its connection
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'check the connection to database is succesful - calls database function from module1
        DatabaseModule.TestDatabaseConnection()
    End Sub
    ' this calls the functions within the database module
    Private Sub StartingInterface_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DatabaseModule.PlayerChoiceTable()
        DatabaseModule.Scoreboardtbl()
    End Sub
End Class
