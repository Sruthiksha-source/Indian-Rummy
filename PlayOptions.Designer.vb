<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class PlayOptions
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Start = New System.Windows.Forms.Button()
        Me.LevelOfDifficulty = New System.Windows.Forms.GroupBox()
        Me.RadioButton3 = New System.Windows.Forms.RadioButton()
        Me.RadioButton2 = New System.Windows.Forms.RadioButton()
        Me.RadioButton1 = New System.Windows.Forms.RadioButton()
        Me.NoOfPlayers = New System.Windows.Forms.GroupBox()
        Me.RadioButton5 = New System.Windows.Forms.RadioButton()
        Me.RadioButton4 = New System.Windows.Forms.RadioButton()
        Me.MaxScoreOptions = New System.Windows.Forms.GroupBox()
        Me.RadioButton8 = New System.Windows.Forms.RadioButton()
        Me.RadioButton7 = New System.Windows.Forms.RadioButton()
        Me.RadioButton6 = New System.Windows.Forms.RadioButton()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.IDPlayer = New System.Windows.Forms.TextBox()
        Me.LevelOfDifficulty.SuspendLayout()
        Me.NoOfPlayers.SuspendLayout()
        Me.MaxScoreOptions.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Franklin Gothic Medium", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(373, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(136, 70)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Play"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Franklin Gothic Medium", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(27, 107)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(196, 28)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Level Of Difficulty"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Franklin Gothic Medium", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(27, 216)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(156, 28)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "No. of players"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(28, 342)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(488, 23)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "Maximum Score (score to be reached to end the game)"
        '
        'Start
        '
        Me.Start.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.Start.Font = New System.Drawing.Font("Franklin Gothic Medium", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Start.Location = New System.Drawing.Point(731, 365)
        Me.Start.Name = "Start"
        Me.Start.Size = New System.Drawing.Size(168, 125)
        Me.Start.TabIndex = 14
        Me.Start.Text = "START GAME"
        Me.Start.UseVisualStyleBackColor = False
        '
        'LevelOfDifficulty
        '
        Me.LevelOfDifficulty.Controls.Add(Me.RadioButton3)
        Me.LevelOfDifficulty.Controls.Add(Me.RadioButton2)
        Me.LevelOfDifficulty.Controls.Add(Me.RadioButton1)
        Me.LevelOfDifficulty.Location = New System.Drawing.Point(32, 154)
        Me.LevelOfDifficulty.Name = "LevelOfDifficulty"
        Me.LevelOfDifficulty.Size = New System.Drawing.Size(630, 40)
        Me.LevelOfDifficulty.TabIndex = 15
        Me.LevelOfDifficulty.TabStop = False
        '
        'RadioButton3
        '
        Me.RadioButton3.AutoSize = True
        Me.RadioButton3.Location = New System.Drawing.Point(440, 10)
        Me.RadioButton3.Name = "RadioButton3"
        Me.RadioButton3.Size = New System.Drawing.Size(87, 24)
        Me.RadioButton3.TabIndex = 2
        Me.RadioButton3.TabStop = True
        Me.RadioButton3.Text = "Difficult"
        Me.RadioButton3.UseVisualStyleBackColor = True
        '
        'RadioButton2
        '
        Me.RadioButton2.AutoSize = True
        Me.RadioButton2.Location = New System.Drawing.Point(249, 10)
        Me.RadioButton2.Name = "RadioButton2"
        Me.RadioButton2.Size = New System.Drawing.Size(102, 24)
        Me.RadioButton2.TabIndex = 1
        Me.RadioButton2.TabStop = True
        Me.RadioButton2.Text = "Moderate"
        Me.RadioButton2.UseVisualStyleBackColor = True
        '
        'RadioButton1
        '
        Me.RadioButton1.AutoSize = True
        Me.RadioButton1.Location = New System.Drawing.Point(47, 10)
        Me.RadioButton1.Name = "RadioButton1"
        Me.RadioButton1.Size = New System.Drawing.Size(69, 24)
        Me.RadioButton1.TabIndex = 0
        Me.RadioButton1.TabStop = True
        Me.RadioButton1.Text = "Easy"
        Me.RadioButton1.UseVisualStyleBackColor = True
        '
        'NoOfPlayers
        '
        Me.NoOfPlayers.Controls.Add(Me.RadioButton5)
        Me.NoOfPlayers.Controls.Add(Me.RadioButton4)
        Me.NoOfPlayers.Location = New System.Drawing.Point(32, 266)
        Me.NoOfPlayers.Name = "NoOfPlayers"
        Me.NoOfPlayers.Size = New System.Drawing.Size(630, 41)
        Me.NoOfPlayers.TabIndex = 16
        Me.NoOfPlayers.TabStop = False
        '
        'RadioButton5
        '
        Me.RadioButton5.AutoSize = True
        Me.RadioButton5.Location = New System.Drawing.Point(249, 10)
        Me.RadioButton5.Name = "RadioButton5"
        Me.RadioButton5.Size = New System.Drawing.Size(91, 24)
        Me.RadioButton5.TabIndex = 1
        Me.RadioButton5.TabStop = True
        Me.RadioButton5.Text = "3-Player"
        Me.RadioButton5.UseVisualStyleBackColor = True
        '
        'RadioButton4
        '
        Me.RadioButton4.AutoSize = True
        Me.RadioButton4.Location = New System.Drawing.Point(47, 10)
        Me.RadioButton4.Name = "RadioButton4"
        Me.RadioButton4.Size = New System.Drawing.Size(91, 24)
        Me.RadioButton4.TabIndex = 0
        Me.RadioButton4.TabStop = True
        Me.RadioButton4.Text = "2-Player"
        Me.RadioButton4.UseVisualStyleBackColor = True
        '
        'MaxScoreOptions
        '
        Me.MaxScoreOptions.Controls.Add(Me.RadioButton8)
        Me.MaxScoreOptions.Controls.Add(Me.RadioButton7)
        Me.MaxScoreOptions.Controls.Add(Me.RadioButton6)
        Me.MaxScoreOptions.Location = New System.Drawing.Point(32, 398)
        Me.MaxScoreOptions.Name = "MaxScoreOptions"
        Me.MaxScoreOptions.Size = New System.Drawing.Size(630, 40)
        Me.MaxScoreOptions.TabIndex = 16
        Me.MaxScoreOptions.TabStop = False
        '
        'RadioButton8
        '
        Me.RadioButton8.AutoSize = True
        Me.RadioButton8.Location = New System.Drawing.Point(440, 10)
        Me.RadioButton8.Name = "RadioButton8"
        Me.RadioButton8.Size = New System.Drawing.Size(108, 24)
        Me.RadioButton8.TabIndex = 2
        Me.RadioButton8.TabStop = True
        Me.RadioButton8.Text = "200 points"
        Me.RadioButton8.UseVisualStyleBackColor = True
        '
        'RadioButton7
        '
        Me.RadioButton7.AutoSize = True
        Me.RadioButton7.Location = New System.Drawing.Point(243, 10)
        Me.RadioButton7.Name = "RadioButton7"
        Me.RadioButton7.Size = New System.Drawing.Size(108, 24)
        Me.RadioButton7.TabIndex = 1
        Me.RadioButton7.TabStop = True
        Me.RadioButton7.Text = "150 points"
        Me.RadioButton7.UseVisualStyleBackColor = True
        '
        'RadioButton6
        '
        Me.RadioButton6.AutoSize = True
        Me.RadioButton6.Location = New System.Drawing.Point(47, 10)
        Me.RadioButton6.Name = "RadioButton6"
        Me.RadioButton6.Size = New System.Drawing.Size(108, 24)
        Me.RadioButton6.TabIndex = 0
        Me.RadioButton6.TabStop = True
        Me.RadioButton6.Text = "100 points"
        Me.RadioButton6.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Franklin Gothic Medium", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(703, 107)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(161, 28)
        Me.Label5.TabIndex = 17
        Me.Label5.Text = "Enter PlayerID"
        '
        'IDPlayer
        '
        Me.IDPlayer.Location = New System.Drawing.Point(688, 161)
        Me.IDPlayer.Name = "IDPlayer"
        Me.IDPlayer.Size = New System.Drawing.Size(196, 26)
        Me.IDPlayer.TabIndex = 18
        Me.IDPlayer.Text = "Player 1"
        '
        'PlayOptions
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(929, 576)
        Me.Controls.Add(Me.IDPlayer)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.MaxScoreOptions)
        Me.Controls.Add(Me.NoOfPlayers)
        Me.Controls.Add(Me.LevelOfDifficulty)
        Me.Controls.Add(Me.Start)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "PlayOptions"
        Me.Text = "Play 1"
        Me.LevelOfDifficulty.ResumeLayout(False)
        Me.LevelOfDifficulty.PerformLayout()
        Me.NoOfPlayers.ResumeLayout(False)
        Me.NoOfPlayers.PerformLayout()
        Me.MaxScoreOptions.ResumeLayout(False)
        Me.MaxScoreOptions.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Start As Button
    Friend WithEvents LevelOfDifficulty As GroupBox
    Friend WithEvents RadioButton3 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents NoOfPlayers As GroupBox
    Friend WithEvents RadioButton5 As RadioButton
    Friend WithEvents RadioButton4 As RadioButton
    Friend WithEvents MaxScoreOptions As GroupBox
    Friend WithEvents RadioButton8 As RadioButton
    Friend WithEvents RadioButton7 As RadioButton
    Friend WithEvents RadioButton6 As RadioButton
    Friend WithEvents Label5 As Label
    Friend WithEvents IDPlayer As TextBox
End Class
