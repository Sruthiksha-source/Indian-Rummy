Imports System.Data.SQLite
'---------------- DATABASE MODULE - executes code for the creation and connection of the SQL Database ----------------------------------
Module DatabaseModule
    'to connect with database need to create use string
    Dim DataConnection As String = "Data Source= C:\NEA - Computer science\IndianRummyDatabase.db;Version=3;"
    'Need to check that connection has been made.
    Public Sub TestDatabaseConnection()
        Dim DataConnection As String = "Data Source=Data\IndianRummyDatabase.db;Version=3;"

        Try 'Uses Try..Catch ex function to check for connection to database.
            Using DataB As New SQLiteConnection(DataConnection)
                DataB.Open() ' 'Open the connection to database - establishes the connection

                If DataB.State = ConnectionState.Open Then 'Checks if the connection has been opened
                    MessageBox.Show("Connection to the database was successful!")
                End If
            End Using

        Catch ex As Exception
            ' If the connection isnt open error has happened which is catched and message is outputted.
            MessageBox.Show("Failed to connect to the database. Error: " & ex.Message)
        End Try
    End Sub
    'SQLite databases should hold the PlayerID, difficulty, no.of players, Scores per round and cumaated score and the max score.
    'Need to be able to connect to the database to retrieve this information.

    '1. Table 1 - store playerID, wallpaperDesigns, CardDesigns, No.OF players, Difficulty. Primary Key = PlayerID
    Public Sub PlayerChoiceTable()
        Dim choiceQuery As String = "CREATE TABLE IF NOT EXISTS PlayerChoice (PlayerID TEXT PRIMARY KEY, 
                            WallpaperDesign BLOB NOT NULL , 
							CardDesign BLOB NOT NULL , 
							NoOfPlayers INTEGER NOT NULL , 
							Diffculty TEXT NOT NULL);"
        Using DataB As New SQLiteConnection(DataConnection)
            Try
                DataB.Open()
                Using cmd As New SQLiteCommand(choiceQuery, DataB)
                    cmd.ExecuteNonQuery()
                End Using
                Console.WriteLine("Table 'Player Choice' created successfully")
            Catch ex As Exception
                Console.WriteLine("Error table 'Player Choice' not created")
            End Try
        End Using
    End Sub


    '2. Table 2 - Store Round, PlayerID, score,accscore
    Public Sub Scoreboardtbl()
        Dim ScoresQuery As String = "CREATE TABLE IF NOT EXISTS ScoreBoardtbl (
	                        Round INTEGER PRIMARY KEY AUTOINCREMENT,
	                        PlayerID TEXT NOT NULL,
	                        Score INTEGER NOT NULL,
	                        AccScore INTEGER NOT NULL,
	                        MaxScore INTEGER NOT NULL,
	                        FOREIGN KEY(PlayerID) REFERENCES Player (PlayerID));"
        Using DataB As New SQLiteConnection(DataConnection)
            Try
                DataB.Open()
                Using cmd As New SQLiteCommand(ScoresQuery, DataB)
                    cmd.ExecuteNonQuery()
                End Using
                Console.WriteLine("Table 'Scoreboard table' created successfully")
            Catch ex As Exception
                Console.WriteLine("Error table 'Scoreboard table' not created")
            End Try
        End Using
    End Sub



End Module
