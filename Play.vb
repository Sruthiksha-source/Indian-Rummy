Imports System.Data.SQLite
Imports System.IO
'------------ PLAY FORM ----------------
Public Class Play

    'declaration of variables ---------------------------------------------------------------------------------
    'deck and card management
    Private SourceDeck As New List(Of String)
    Private Playingdeck As New List(Of String) 'will hold all the card identifier - 2 decks
    Private DiscardDeck As New List(Of String)() 'Holds the cards in the discard pile.

    'Player & AI cards
    Private PlayerCards As New List(Of String)() 'using a list to hold all the 13 cards
    Private AICards As New List(Of String)() 'Using list to hold 13 cards

    'Card Display and mapping
    Private CardDictionary As New Dictionary(Of String, String) 'will map the card identifiers to the image resources
    Private PlayerCardsPB As New List(Of PictureBox)
    Private AICardsPB As New List(Of PictureBox)

    'temporary card handling for Picking/Dropping
    Private TempBox = CType(Me.Controls("Temporary"), PictureBox)
    Private TempCardID As String = ""

    'Game Control flags
    Private PlayerTurnFlag As Boolean = True 'checks when it is the player's go or AI turn
    Private CardPicked As Boolean = False

    'Wildcard and AI difficulty
    Private WildCard As String ' holds the character of the wildcard.
    Private Difficulty As String
    Private AILevel As String

    'Discard Pile reference
    Private DiscardPB As PictureBox = CType(Me.Controls("DiscardPile"), PictureBox) 'references the discard Picture box
    Private CardBackimg As Image 'Holds the card design for the AI player cards
    Private CheckCardPicked As Boolean = False

    'Card Movement variables
    Private CardDrop As New List(Of PictureBox)
    Private CardMoved = False
    Private TempCardPB As PictureBox 'Temporary PB displays the user's card while dropping and picking up a card.

    Private Sub Play_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TempBox = CType(Me.Controls("Temporary"), PictureBox)
        PlayerCardsPB.AddRange(New PictureBox() {PlayerCard1, PlayerCard2, PlayerCard3, PlayerCard4, PlayerCard5,
                                                 PlayerCard6, PlayerCard7, PlayerCard8, PlayerCard9, PlayerCard10,
                                                 PlayerCard11, PlayerCard12, PlayerCard13})
        AICardsPB.AddRange(New PictureBox() {AICard1, AICard2, AICard3, AICard4, AICard5, AICard6, AICard7,
                                                       AICard8, AICard9, AICard10, AICard11, AICard12, AICard13})
        RetrievalData()
        'retreives the card image from the databse - used for the img in AICards
        RetrieveCardImg()
        'Initialises the deck and shuffles it
        InitialiseDeck()
        PDeckShuffle()
        InputPlayingDeck() 'populate the playingdeck
        'Initialise the Card Mapping
        CardMapping()
        'deal cards to both players
        DealDeck()
        'select the wild card
        SelectWildCard()
        'forget difficulty - focus on starting the game
        'MessageBox.Show("Game Starts! Player goes first, Select a card from your set to drop")


    End Sub

    'Play Design and Framework ----------------------------------------------------------------------------------------------------------------------

    'retrieves the card design, wallpaper and PlayerID
    Public Sub RetrievalData()
        Dim DataConnection As String = "Data Source= C:\NEA - Computer science\IndianRummyDatabase.db;Version=3;"

        Dim PlayerID As String = String.Empty
        Dim C_DesignBytes() As Byte = Nothing
        Dim W_DesignBytes() As Byte = Nothing
        'The query needs to fetch the last row of data
        Dim retrievalQuery As String = "SELECT PlayerID, CardDesign, WallpaperDesign
                                        FROM PlayerChoice
                                        ORDER BY ROWID DESC LIMIT 1;"
        Try
            Using DataB As New SQLiteConnection(DataConnection)
                DataB.Open() 'Open database
                Using cmd As New SQLiteCommand(retrievalQuery, DataB)
                    Using scan As SQLiteDataReader = cmd.ExecuteReader()
                        If scan.Read Then
                            'fetch playerID to be displayed
                            If Not IsDBNull(scan("PlayerID")) Then
                                Label1.Text = scan("PlayerID").ToString() 'Fetch PlayerID and input into Label
                            Else
                                Label1.Text = "Player1"
                            End If
                            'Card design fetched as byte array
                            If Not IsDBNull(scan("CardDesign")) Then
                                C_DesignBytes = DirectCast(scan("CardDesign"), Byte())
                                Using CDesign As New MemoryStream(C_DesignBytes)
                                    Deck.Image = Image.FromStream(CDesign)
                                End Using
                            Else
                                MessageBox.Show("No Card Design found")
                            End If
                            'Wallpaper design fetched as byte array
                            If Not IsDBNull(scan("WallpaperDesign")) Then
                                W_DesignBytes = DirectCast(scan("WallpaperDesign"), Byte())
                                Using Wdesign As New MemoryStream(W_DesignBytes)
                                    Me.BackgroundImage = Image.FromStream(Wdesign)
                                End Using
                            Else
                                MessageBox.Show("No wallpaper design found")
                            End If
                        Else
                            MessageBox.Show("No data found in the Player Choice table")
                        End If
                    End Using
                End Using
            End Using

        Catch ex As SQLiteException
            MessageBox.Show("An SQLite error has occurred:" & ex.Message)
        Catch ex As Exception
            MessageBox.Show("An error has occurred:" & ex.Message)
        End Try
    End Sub
    '----------------------------------------------------------------------------------------------------------

    ' GAMEPLAY' -----------------------------------------------------------------------------------------------

    'SETUP -----------------------------------------------

    'create all the subroutines -------------------------------------------------------------------------------
    Private Sub InitialiseDeck()
        'add all the 52 cards into the first deck
        Dim suits As New List(Of String) From {"Spade", "Clover", "Diamond", "Heart"}
        Dim ranks As New List(Of String) From {"2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A"}
        'looping through all the suits and ranks to add all the cards to the first deck
        For Each Suit In suits
            For Each rank In ranks
                Playingdeck.Add("_" & rank & "_" & Suit)
            Next
        Next

        'need to add the two jokers to the deck
        Playingdeck.Add("Joker_1")
        Playingdeck.Add("Joker_2")
        'first deck created - 54 cards

        'second deck - duplicates the first deck
        SourceDeck.AddRange(Playingdeck)
        SourceDeck.AddRange(Playingdeck)

    End Sub

    'shuffle the deck -----------------------------------------------------------------------------------------
    Private Sub PDeckShuffle()
        Dim randomize As New Random()
        SourceDeck = SourceDeck.OrderBy(Function(x) randomize.Next()).ToList() 'shuffles the deck randomly.
    End Sub

    'input the source deck into the playing deck
    Private Sub InputPlayingDeck()
        Playingdeck.Clear()
        Playingdeck.AddRange(SourceDeck)
    End Sub

    'map the the card values to the images
    Private Sub CardMapping()
        Dim TotalPlayingCards As New List(Of String) From {"_A_Diamond", "_A_Clover", "_A_Heart", "_A_Spade", "_2_Spade", "_2_Heart", "_2_Clover",
                                                           "_2_Diamond", "_3_Clover", "_3_Diamond", "_3_Heart", "_3_Spade", "_4_Clover", "_4_Diamond",
                                                           "_4_Heart", "_4_Spade", "_5_Clover", "_5_Diamond", "_5_Heart", "_5_Spade", "_6_Clover",
                                                           "_6_Diamond", "_6_Heart", "_6_Spade", "_7_Clover", "_7_Diamond", "_7_Heart", "_7_Spade", "_8_Clover",
                                                           "_8_Diamond", "_8_Heart", "_8_Spade", "_9_Clover", "_9_Diamond", "_9_Heart", "_9_Spade", "_10_Clover",
                                                           "_10_Diamond", "_10_Heart", "_10_Spade", "_J_Clover", "_J_Diamond", "_J_Heart", "_J_Spade", "_Q_Clover",
                                                           "_Q_Diamond", "_Q_Heart", "_Q_Spade", "_K_Clover", "_K_Diamond", "_K_Heart", "_K_Spade", "Joker_1",
                                                           "Joker_2"}
        For Each cardID In TotalPlayingCards
            CardDictionary.Add(cardID, cardID) ' The key is cardId, and the value is the same (direct mapping)
        Next
    End Sub

    'Need to deal 13 cards to AI player and user --------------------------------------------------------------
    Private Sub DealDeck()

        ' Ensure Playingdeck has enough cards
        If Playingdeck.Count < 108 Then
            MessageBox.Show("Not enough cards in the deck to deal!")
            Exit Sub
        End If
        'make sure the both players cards are empty
        PlayerCards.Clear()
        AICards.Clear()
        DiscardDeck.Clear()

        'deals 13 cards to each player
        For i As Integer = 0 To 12
            PlayerCards.Add(Playingdeck(0))
            Playingdeck.RemoveAt(0)
            AICards.Add(Playingdeck(0))
            Playingdeck.RemoveAt(0)
        Next


        For i As Integer = 0 To 12
            ' To access the Player pictureBoxes - PlayerCard1, PlayerCard2 etc.
            Dim playerPictureBox As PictureBox = CType(Me.Controls("PlayerCard" & (i + 1)), PictureBox)
            'Me.Controls allows me to dynamically find the control by the name
            playerPictureBox.Image = GetCardImg(PlayerCards(i))

            ' To access the AI pictureBoxes - AICard1, AICard2 etc.
            Dim aiPictureBox As PictureBox = CType(Me.Controls("AICard" & (i + 1)), PictureBox)
            aiPictureBox.Image = CardBackimg ' Only back design displayed to prevent the player from being able to see the AI cards.
        Next

        'Move one card to the discard deck so that there is a starting playing card
        DiscardDeck.Add(Playingdeck(0))
        Playingdeck.RemoveAt(0)

        'display the card as the top card of the discard deck
        DiscardPB = CType(Me.Controls("DiscardPile"), PictureBox)
        DiscardPB.Image = GetCardImg(DiscardDeck.Last)
    End Sub

    'need to retreive the card design from the database to se for AI cards
    Private Sub RetrieveCardImg()
        Try
            Dim DataConnection As String = "Data Source= C:\NEA - Computer science\IndianRummyDatabase.db;Version=3;"
            Dim CardQuery As String = "SELECT CardDesign
                                   FROM PlayerChoice
                                   ORDER BY ROWID DESC LIMIT 1;"
            Using DataB As New SQLiteConnection(DataConnection)
                DataB.Open()
                Using cmd As New SQLiteCommand(CardQuery, DataB)
                    Dim result = cmd.ExecuteScalar()

                    If result IsNot Nothing AndAlso TypeOf result Is Byte() Then
                        Dim BLOBData As Byte() = CType(result, Byte())
                        'Convert the design from BLOB to Image

                        Using CDesign As New IO.MemoryStream(BLOBData)
                            CardBackimg = Image.FromStream(CDesign)
                        End Using
                    Else
                        CardBackimg = My.Resources.CardBack_1 'default card in case nothing is retreived
                    End If

                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error retrieving the card design:" & ex.Message)
            CardBackimg = My.Resources.CardBack_1 'fallback in the case of error.

        End Try


    End Sub

    'get the card image for the indentifier --------------------------------------------------------------------
    Private Function GetCardImg(cardID As String) As Image 'takes the string CardID to retrieve the image version of the card via resource.
        'Return CType(My.Resources.ResourceManager.GetObject(CardDictionary(cardID)), Image)
        'After accessing the resources , resourcemanager is used to manage the resources and GetObject retrieves a resource by name.
        'CType - casting function converts the object to an Image Type
        If String.IsNullOrEmpty(cardID) Then
            MessageBox.Show("Error : CardID is null or empty")
            Return Nothing
        End If

        Console.WriteLine($"Checking CardID: {cardID}")



        If Not CardDictionary.ContainsKey(cardID) Then
            MessageBox.Show($"CardID {cardID} is not mapped in CardDictionary.")
            Return Nothing
        End If

        Dim resource = My.Resources.ResourceManager.GetObject(CardDictionary(cardID))
        If resource Is Nothing Then
            MessageBox.Show($"Card resource for {cardID} not found.")
            Return Nothing
        End If

        Return CType(resource, Image)

    End Function

    'get the wild card for the game
    Private Sub SelectWildCard()
        'PlayingDeck contains the remaining cards which wild card will be chosen from
        Dim randomise As New Random
        Dim CardCount As Integer = randomise.Next(Playingdeck.Count)

        'get wild card from the playing deck
        WildCard = Playingdeck(CardCount)
        'remove this card from the playing deck
        Playingdeck.RemoveAt(CardCount)
        'need to display the wildcard into a picturebox
        Dim WildCardPictureBox As PictureBox = CType(Me.Controls("WildCardBox"), PictureBox)
        WildCardPictureBox.Image = GetCardImg(WildCard)
    End Sub

    'STARTING THE GAME - Player Go
    'When the player picks up a card from the deck
    Private Sub PickCardFromDeck()
        If Playingdeck.Count > 0 Then
            'Pick the top card from the deck
            Dim PickedCard As String = Playingdeck(0)
            Playingdeck.RemoveAt(0)

            PlayerCards.Add(PickedCard)
            'need to display the card in temporary box 
            TempBox.Image = GetCardImg(PickedCard)
            'store the parameeter in the temp box
            TempCardID = PickedCard
            'Flag 
            CardPicked = True

            UpdatePlayerCards()
        Else
            MessageBox.Show("No more cards in the deck")
        End If
    End Sub
    Private Sub Deck_Click(sender As Object, e As EventArgs) Handles Deck.Click
        PickCardFromDeck()
    End Sub
    'when the player picks a card from the discard pile
    Private Sub PickCardFromDiscard()
        If DiscardDeck.Count > 0 Then
            'pick the top card
            Dim PickedCard As String = DiscardDeck.Last()
            DiscardDeck.RemoveAt(DiscardDeck.Count - 1)

            'add the card to playerCards
            PlayerCards.Add(PickedCard)

            'display the pickedcard in the tempBox
            TempBox.Image = GetCardImg(PickedCard)

            If DiscardDeck.Count > 0 Then
                DiscardPB.Image = GetCardImg(DiscardDeck.Last())
            Else
                ' If discard pile is empty, show message
                MessageBox.Show("No more cards in discard pile")
            End If
            'FLag to indicate card has been picked#
            CardPicked = True
        Else
            'If discard pile is empty, clear the discard pile 's image and informs the player
            DiscardPB.Image = Nothing
            MessageBox.Show("No cards in the discard pile")
        End If
    End Sub
    Private Sub DiscardPile_Click(sender As Object, e As EventArgs) Handles DiscardPile.Click
        PickCardFromDiscard()
    End Sub
    'subroutine for player to drop a card
    Private Sub PlayerDropCard(PickedCard As String)
        MessageBox.Show("Attempting to drop: " & PickedCard & vbCrLf &
                    "PlayerCards: " & String.Join(", ", PlayerCards))

        'check if card picked is within the playerCards
        If PlayerCards.Contains(PickedCard) Then
            PlayerCards.Remove(PickedCard)
            ' Add the card to the discard pile
            DiscardDeck.Add(PickedCard)

            ' Update the discard pile PictureBox to show the newly dropped card
            DiscardPB.Image = GetCardImg(PickedCard)

            ' Optionally, update the Player's hand (the PictureBoxes)
            UpdatePlayerCards()

            ' Clear TempBox 
            TempBox.Image = Nothing
            'Player Go is complete :)
            'Need to stop the player from accessing their cards
            DisablePlayerCards()

            MessageBox.Show("It's now the AI turn")
            PlayerTurnFlag = False

            AITurn()
        Else
            MessageBox.Show("Selected card not in your hand")
        End If
    End Sub

    'function that updates the player cards after executing a drop or pick card function
    Private Sub UpdatePlayerCards()
        ' Ensure the number of PictureBoxes and PlayerCards are in sync
        For i As Integer = 0 To PlayerCards.Count - 1
            ' Check if we have a PictureBox available for each card in PlayerCards
            If i < PlayerCardsPB.Count Then
                ' Update the PictureBox with the corresponding card image
                PlayerCardsPB(i).Image = GetCardImg(PlayerCards(i))
            End If
        Next
    End Sub

    Private Sub PlayerCard_Click(sender As Object, e As EventArgs) Handles PlayerCard1.Click, PlayerCard2.Click, PlayerCard3.Click, PlayerCard4.Click, PlayerCard5.Click, PlayerCard6.Click, PlayerCard7.Click, PlayerCard8.Click, PlayerCard9.Click, PlayerCard10.Click, PlayerCard11.Click, PlayerCard12.Click, PlayerCard13.Click
        ' Get the picked card ID from the clicked PictureBox
        Dim clickedPictureBox As PictureBox = CType(sender, PictureBox)
        ' Find the index 
        Dim cardIndex As Integer = PlayerCardsPB.IndexOf(clickedPictureBox)

        ' Ensure index is valid
        If cardIndex >= 0 AndAlso cardIndex < PlayerCards.Count Then
            ' Get the corresponding card ID from PlayerCards
            Dim pickedCard As String = PlayerCards(cardIndex)

            ' Call the drop card function with the card ID
            PlayerDropCard(pickedCard)
        Else
            MessageBox.Show("Selected card not found in your hand.")
        End If
    End Sub

    'To disable the player's cards
    Private Sub DisablePlayerCards()
        'disables any events for the pictureboxes named
        For Each PB As PictureBox In PlayerCardsPB
            PB.Enabled = False
        Next
    End Sub


    Private Sub EnablePlayerCards()
        ' Re-enable the click events for all the Player's PictureBoxes
        For Each pb As PictureBox In PlayerCardsPB
            pb.Enabled = True
        Next
    End Sub
    'logic for the AI to pick up the card without revealing it to the user
    Private Sub AIPickCard()
        If AICards.Count >= 13 Then
            MessageBox.Show("AI cannot pick more cards. It already has 13 cards.")
            Exit Sub
        End If

        'randomly decide whether to pick from the deck or discard pile
        Dim rnd As New Random
        Dim PickCardDiscard As Boolean = (rnd.Next(0, 2) = 0) 'Provides 50% chance to choose
        Dim PickedCard As String = ""

        If PickCardDiscard AndAlso DiscardDeck.Count > 0 Then
            'pick from discard pile
            PickedCard = DiscardDeck.Last()
            DiscardDeck.RemoveAt(DiscardDeck.Count - 1)
        ElseIf Playingdeck.Count > 0 Then
            'pick from the deck
            PickedCard = Playingdeck(0)
            Playingdeck.RemoveAt(0)
        Else
            MessageBox.Show("There are no cards left for the AI to pick")
        End If

        'to illustrate AI go then tempBox holds cardbackimg
        TempBox.Image = CardBackimg
        'add the picked card to the AI set
        AICards.Add(PickedCard)
        'need a moment to see the AI pick up their card
        System.Threading.Thread.Sleep(500)

        'update the AI hand visually
        For i As Integer = 0 To AICards.Count - 1
            Dim AIPB As PictureBox = CType(Me.Controls("AICard" & (i + 1)), PictureBox)
            If AIPB.Image Is Nothing Then
                AIPB.Image = CardBackimg
                Exit For
            End If
        Next

        TempBox.Image = Nothing
    End Sub

    'function to execute when AI drops a cards
    Private Sub AIDropCard_easy()
        If AICards.Count > 0 Then
            Dim rnd As New Random()
            Dim DropIndex As Integer = rnd.Next(0, AICards.Count)

            Dim droppedcard As String = AICards(DropIndex)
            'remove the card from the AI set
            AICards.RemoveAt(DropIndex)
            'add the dropped card to the discard pile
            DiscardDeck.Add(droppedcard)

            'clear the AI card Picturebox for the dropped card
            Dim AIPB As PictureBox = CType(Me.Controls("AICard" & (DropIndex + 1)), PictureBox)
            AIPB.Image = CardBackimg

            Dim DiscardCardImg As Image = GetCardImg(droppedcard)
            DiscardPB.Image = DiscardCardImg
        End If
    End Sub
    Private Sub AITurn()
        MessageBox.Show("AI is making a move...")
        AIPickCard() ' AI picks card
        System.Threading.Thread.Sleep(1000) ' 1 sec gap

        AIDropCard_easy() 'AI drops a card
        'need to check if AI cards can be melded
        CheckAIMeld()
        MessageBox.Show("It is your turn!")
        ' After the AI's turn, re-enable the player's ability to make moves
        PlayerTurnFlag = True
        EnablePlayerCards()
    End Sub

    'ending game logic
    'include the meld button to allow the game to end
    'need to find a sequences with and without joker

    'finds pure sequence = no jokers 
    Private Function FindPureSequence(card As List(Of String)) As List(Of String)
        Dim joinedBySuit = card.Where(Function(c) Not c.StartsWith("Joker")).GroupBy(Function(c) GetCardSuit(c))
        For Each SuitGroup In joinedBySuit
            Dim SortedC = SuitGroup.OrderBy(Function(c) GetCardRank(c)).ToList()
            Dim seq As New List(Of String)
            Dim lastrank As Integer? = Nothing
            For Each currentCard In SortedC
                Dim rank = GetCardRank(currentCard)
                If lastrank.HasValue AndAlso rank <> lastrank + 1 Then ' Fill gap with joker if available
                    seq.Clear()
                    lastrank = Nothing
                    Continue For
                End If
                seq.Add(currentCard) 'add the card in the pure run into the seq
                lastrank = rank

                If seq.Count >= 3 Then Return seq
            Next
        Next
        Return Nothing
    End Function

    'finds a sequence with jokers fillig gaps - later add the inclusion of the wild card
    Private Function FindSeqs(card As List(Of String)) As List(Of String)

        Dim joinedBySuit = card.Where(Function(c) Not c.StartsWith("Joker")).GroupBy(Function(c) GetCardSuit(c))

        'need to group the cards to check for a sequnce
        For Each SuitGroup In joinedBySuit
            Dim sortedC = SuitGroup.OrderBy(Function(c) GetCardRank(c)).ToList()
            Dim jokers = card.Where(Function(c) c.StartsWith("Joker")).ToList()
            Dim seq As New List(Of String)
            Dim lastrank As Integer? = Nothing
            For Each currentcard In sortedC
                Dim rank = GetCardRank(currentcard)
                If lastrank.HasValue AndAlso rank <> lastrank + 1 Then ' Fill gap with joker if available
                    Dim space = rank - lastrank - 1
                    If jokers.Count >= space Then
                        For i = 1 To space
                            seq.Add(jokers(0))
                            jokers.RemoveAt(0)
                        Next
                    Else
                        seq.Clear()
                        lastrank = Nothing
                        Continue For
                    End If
                End If
                seq.Add(currentcard)
                lastrank = rank
                If seq.Count >= 3 Then Return seq

            Next
        Next
        Return Nothing
    End Function
    'check for a triplet
    Private Function FindTri(card As List(Of String)) As List(Of String)
        Dim JoinedByRank = card.Where(Function(c) Not c.StartsWith("Joker")).GroupBy(Function(c) GetCardRank(c))

        For Each groupRank In JoinedByRank
            Dim UniqueSuits = groupRank.Select(Function(c) GetCardSuit(c)).Distinct().ToList()
            Dim jokers = card.Where(Function(c) c.StartsWith("Joker")).ToList()
            Dim triplet As New List(Of String)(groupRank)

            If UniqueSuits.Count + jokers.Count >= 3 Then
                While triplet.Count < 3 AndAlso jokers.Count > 0
                    triplet.Add(jokers(0))
                    jokers.RemoveAt(0)

                End While
                Return triplet
            End If
        Next
        Return Nothing
    End Function
    'need to extract the numerical rank of each card for sequences and triplets
    Private Function GetCardRank(card As String) As Integer
        If card.StartsWith("Joker") Then Return -1 ' Joker indicator
        Dim parts() As String = card.Split("_"c)
        Dim rank As String = parts(1)

        Select Case rank
            Case "A"
                Return 1
            Case "J"
                Return 11
            Case "Q"
                Return 12
            Case "K"
                Return 13
            Case Else
                Return Convert.ToInt32(rank)
        End Select
    End Function
    'this program works but there is multiple repition of invalid card format however an ouput message of the melded pattern and game over is sent

    ' Function to extract suit from card string
    Private Function GetCardSuit(card As String) As String
        If card.StartsWith("Joker") Then Return "Joker"
        Dim parts() As String = card.Split("_"c)
        Return parts(2)
    End Function
    'When meld button clicked all criteria must be checked
    Private Sub Meld_Click(sender As Object, e As EventArgs) Handles Meld.Click
        Dim seq As New List(Of List(Of String))
        Dim tri As New List(Of List(Of String))
        Dim CardsGrouped As New List(Of String) ' Holds the cards already grouped into a sequence or triplet

        ' Check for at least 1 pure sequence
        Dim PureSeq = FindPureSequence(PlayerCards) ' Checks whether the user cards have a sequence with no jokers
        If PureSeq IsNot Nothing Then
            seq.Add(PureSeq)
            CardsGrouped.AddRange(PureSeq) ' This sequence is added to CardsGrouped, invalidating them as closing cards
        Else
            MessageBox.Show("You need at least one pure sequence (no jokers) to meld.")
            Exit Sub
        End If

        ' Check for a sequence with joker or triplets
        Dim LastCard = PlayerCards.Except(CardsGrouped).ToList()
        Dim secondSequence = FindSeqs(LastCard) ' Checks for sequences in the remaining cards
        If secondSequence IsNot Nothing Then
            seq.Add(secondSequence)
            CardsGrouped.AddRange(secondSequence) ' Add the second sequence to CardsGrouped
        End If

        LastCard = PlayerCards.Except(CardsGrouped).ToList()
        Dim triplet = FindTri(LastCard)
        If triplet IsNot Nothing Then
            tri.Add(triplet)
            CardsGrouped.AddRange(triplet) ' Add the triplet to CardsGrouped
        End If

        LastCard = PlayerCards.Except(CardsGrouped).ToList()
        Dim extraSets = FindSeqs(LastCard)
        If extraSets Is Nothing Then extraSets = FindTri(LastCard)
        If extraSets IsNot Nothing Then
            seq.Add(extraSets)
            CardsGrouped.AddRange(extraSets)
        End If

        If seq.Count >= 2 AndAlso tri.Count >= 1 Then
            Dim closingC = PlayerCards.Except(CardsGrouped).FirstOrDefault()
            Dim message As String = "You have successfully melded!" & vbCrLf & vbCrLf
            message &= "Sequences:" & vbCrLf & String.Join(vbCrLf, seq.Select(Function(sequence) String.Join(",", sequence))) & vbCrLf & vbCrLf
            message &= "Triplets: " & vbCrLf & String.Join(vbCrLf, tri.Select(Function(tripleC) String.Join(",", tripleC))) & vbCrLf & vbCrLf
            If closingC IsNot Nothing Then
                message &= "Closing Card: " & closingC & vbCrLf
            Else
                message &= "No Closing Card." & vbCrLf
            End If
            MessageBox.Show(message, "Player Wins")
            MessageBox.Show("Game Over!", "End Game")
            Application.Exit()
        Else
            MessageBox.Show("You do not have a valid meld. Keep playing!", "Invalid Meld")
        End If
    End Sub
    'i have successfully checked th meld of the cards and ensured the game will end once the user has gotten all the required sets
    'there is mulptiple message boxes relesed where the user is unable to get a cretain card. - GetCardRank function
    'I need to now create subroutine to check whether AI cards can be melded
    Private Sub CheckAIMeld()
        Dim AIseq As New List(Of List(Of String))
        Dim AItri As New List(Of List(Of String))
        Dim AICardsGrouped As New List(Of String) ' holds the cards already grouped into a sequence or triplet etc.    End Sub

        Dim PureSeq = FindPureSequence(AICards) 'checks whether the user cards have a sequence with no jokers
        If PureSeq IsNot Nothing Then
            AIseq.Add(PureSeq)
            AICardsGrouped.AddRange(PureSeq) 'this sequence is added to cardsgrouped therefore invalidates them as closing card
        Else
            Exit Sub
        End If

        'check for a sequence with joker or triplets
        Dim LastCard = AICards.Except(AICardsGrouped).ToList()
        Dim seq2 = FindSeqs(LastCard) 'checks for triplets in the player's cards
        If seq2 IsNot Nothing Then
            AItri.Add(seq2)
            AICardsGrouped.AddRange(seq2) 'add the tiplet to cardGrouped therefore invalidates them as closing card

        End If

        LastCard = AICards.Except(AICardsGrouped).ToList()
        Dim triplet = FindTri(LastCard)
        If triplet IsNot Nothing Then
            AItri.Add(triplet)
            LastCard.AddRange(triplet)
        End If

        LastCard = AICards.Except(AICardsGrouped).ToList()
        Dim extrasets = FindSeqs(LastCard)
        If extrasets Is Nothing Then extrasets = FindTri(LastCard)
        If extrasets IsNot Nothing Then
            AIseq.Add(extrasets)
            AICardsGrouped.AddRange(extrasets)
        End If

        If AIseq.Count >= 2 AndAlso AItri.Count >= 1 Then
            Dim closingC = PlayerCards.Except(AICardsGrouped).FirstOrDefault()
            Dim message As String = "AI has successfully melded!" & vbCrLf & vbCrLf
            message &= "Sequences:" & vbCrLf & String.Join(vbCrLf, AIseq.Select(Function(sequence) String.Join(",", AIseq))) & vbCrLf & vbCrLf
            message &= "Triplets: " & vbCrLf & String.Join(vbCrLf, AItri.Select(Function(tripleC) String.Join(",", tripleC))) & vbCrLf & vbCrLf
            If closingC IsNot Nothing Then message &= "Closing Card:" & closingC & vbCrLf
            MessageBox.Show(message, "AI Wins")
            MessageBox.Show("Game Over!", "End Game")
            Application.Exit()
        Else
            MessageBox.Show("You do not have a valid meld. Keep playing!", "Invalid Meld")
        End If


    End Sub
End Class