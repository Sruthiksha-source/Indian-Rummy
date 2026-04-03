Imports System.Data.SQLite
'--------- PLAY OPTIONS -------------
Public Class PlayOptions
    'allows the specific keys to be used in the form
    Private Sub Form8_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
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
            If TypeOf openf Is StartingInterface Then
                openf.BringToFront() 'present the hidden form again
                Me.Hide()
            End If
        Next
        Dim PreviousF As New StartingInterface() 'form isnt accessible so a new instance will be opened
        PreviousF.Show() 'this is the previous form that will be opened
        Me.Hide()  ' Close Form4 (currentForm)

    End Sub

    'check which level of difficulty has been chosen
    'if difficulty choice isnt selected output of message of error
    Public DifficultyChoice As Boolean = False
    Public NoOfPlayerChoice As Boolean = False
    Public ScoreChoice As Boolean = False
    Public Difficulty As String
    Public PlayerNo As String
    Public Score As Integer
    'for each radiobutton the correlating option should be  saved
    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked Then
            Difficulty = "Easy"
            DifficultyChoice = True
        Else
            DifficultyChoice = False
        End If
    End Sub
    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        If RadioButton2.Checked Then
            Difficulty = "Moderate"
            DifficultyChoice = True
        Else
            DifficultyChoice = False
        End If
    End Sub

    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton3.CheckedChanged
        If RadioButton3.Checked Then
            Difficulty = "Difficult"
            DifficultyChoice = True
        Else
            DifficultyChoice = False
        End If
    End Sub

    Private Sub RadioButton4_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton4.CheckedChanged
        If RadioButton4.Checked Then
            PlayerNo = "2-player"
            NoOfPlayerChoice = True
        Else
            NoOfPlayerChoice = False
        End If
    End Sub

    Private Sub RadioButton5_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton5.CheckedChanged
        If RadioButton5.Checked Then
            PlayerNo = "3-player"
            NoOfPlayerChoice = True
        Else
            NoOfPlayerChoice = False
        End If
    End Sub

    Private Sub RadioButton6_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton6.CheckedChanged
        If RadioButton6.Checked Then
            Score = 100
            ScoreChoice = True
        Else
            ScoreChoice = False
        End If
    End Sub

    Private Sub RadioButton7_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton7.CheckedChanged
        If RadioButton7.Checked Then
            Score = 150
            ScoreChoice = True
        Else
            ScoreChoice = False
        End If
    End Sub

    Private Sub RadioButton8_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton8.CheckedChanged
        If RadioButton8.Checked Then
            Score = 200
            ScoreChoice = True
        Else
            ScoreChoice = False
        End If
    End Sub


    'check which no. of players has been chosen
    'if no of players isnt selected output of message of error
    Private Sub NoOfPlayers_Enter(sender As Object, e As EventArgs) Handles NoOfPlayers.Enter
        If RadioButton4.Checked Then
            PlayerNo = "2-player"
            NoOfPlayerChoice = True
        ElseIf RadioButton5.Checked Then
            PlayerNo = "3-player"
            NoOfPlayerChoice = True
        Else
            NoOfPlayerChoice = False
        End If
    End Sub

    'check which max score has been chosen
    'if max score isnt selected output of message of error
    Private Sub MaxScoreOptions_Enter(sender As Object, e As EventArgs) Handles MaxScoreOptions.Enter
        If RadioButton6.Checked Then
            Score = 100
            ScoreChoice = True
        ElseIf RadioButton7.Checked Then
            Score = 150
            ScoreChoice = True
        ElseIf RadioButton8.Checked Then
            Score = 200
            ScoreChoice = True
        Else
            ScoreChoice = False
        End If

    End Sub

    Public PlayerID As String
    Private Sub Start_Click(sender As Object, e As EventArgs) Handles Start.Click
        If Not DifficultyChoice Then
            MessageBox.Show("You have not selected level of difficulty. Please choose.")
        ElseIf Not NoOfPlayerChoice Then
            MessageBox.Show("You have not selected number of players. Please choose")
        ElseIf Not ScoreChoice Then
            MessageBox.Show("You have not selected maximum score. Please choose.")
        Else
            'once all the choices have been made the user, all the choices are saved onto the database.
            Dim DataConnection As String = "Data Source= C:\NEA - Computer science\IndianRummyDatabase.db;Version=3;"
            Dim PlayerID As String = IDPlayer.Text
            Dim C_Design As Bitmap
            Dim W_design As Bitmap
            Dim W_designBytes As Byte()
            Dim C_DesignBytes As Byte()
            'fetch the wallpaper from wallpaperdesigns
            Select Case ChoiceSettings.SelectedW_Choice
                Case 1
                    W_design = My.Resources.Wallpaper1
                Case 2
                    W_design = My.Resources.Wallpaper2
                Case 3
                    W_design = My.Resources.Wallpaper3
                Case Else
                    W_design = My.Resources.Wallpaper1
            End Select

            'Need to cnvert the bitmap images stored in C_Design and W_design into bytes to be stored in the databse
            Using W1 As New IO.MemoryStream()
                W_design.Save(W1, System.Drawing.Imaging.ImageFormat.Png) 'serialises the bitmap image
                W_designBytes = W1.ToArray() 'Converts the serialised image to a byte array
            End Using

            'fetch the card designs
            Select Case ChoiceSettings.SelectedC_choice
                Case 1
                    C_Design = My.Resources.CardBack_1
                Case 2
                    C_Design = My.Resources.CardBack_2
                Case 3
                    C_Design = My.Resources.CardBack_3
                Case Else
                    C_Design = My.Resources.CardBack_1
            End Select

            Using C1 As New IO.MemoryStream()
                C_Design.Save(C1, System.Drawing.Imaging.ImageFormat.Png) 'serialises the bitmap image
                C_DesignBytes = C1.ToArray() 'Converts the serialised image to a byte array
            End Using

            Try 'Uses Try..Catch ex function to check for connection to database.
                    Using DataB As New SQLiteConnection(DataConnection)
                        DataB.Open() ' 'Open the connection to database - establishes the connection
                    Dim PlayerIDQuery As String = "INSERT INTO PlayerChoice (PlayerID,WallpaperDesign,CardDesign,NoOfPlayers,MaxScore,Difficulty)" &
                                                      "VALUES (@PlayerID,@WallpaperDesign,@CardDesign,@NoOfPlayers,@MaxScore,@Difficulty)"
                    Using cmd As New SQLiteCommand(PlayerIDQuery, DataB)
                            'add the playerID as a parameter to prevent SQL injection attacks
                            cmd.Parameters.AddWithValue("@PlayerID", PlayerID)
                            cmd.Parameters.AddWithValue("@WallpaperDesign", W_designBytes)
                            cmd.Parameters.AddWithValue("@CardDesign", C_DesignBytes)
                            cmd.Parameters.AddWithValue("@NoOfPlayers", PlayerNo)
                            cmd.Parameters.AddWithValue("@Difficulty", Difficulty)
                            cmd.Parameters.AddWithValue("@MaxScore", Score)
                            cmd.ExecuteNonQuery() 'Executes the command
                            MessageBox.Show("PlayerID has been saved")
                            Dim Newform As New Play()
                            Newform.Show()
                            Me.Hide()
                        End Using
                    End Using
                Catch ex As SQLiteException
                    MessageBox.Show("An SQLite error occurred: " & ex.Message)
                Catch ex As Exception
                    ' If the connection isnt open error has happened which is catched and message is outputted.
                    MessageBox.Show("An error occured while trying to save choices. Error: " & ex.Message)
                End Try
            End If

    End Sub

End Class