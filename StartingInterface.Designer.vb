<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class StartingInterface
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Play = New System.Windows.Forms.Button()
        Me.Rules = New System.Windows.Forms.Button()
        Me.Settings = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Franklin Gothic Medium", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(183, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(535, 91)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "INDIAN RUMMY" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Play
        '
        Me.Play.BackColor = System.Drawing.SystemColors.Info
        Me.Play.Font = New System.Drawing.Font("Franklin Gothic Medium", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Play.Location = New System.Drawing.Point(345, 130)
        Me.Play.Name = "Play"
        Me.Play.Size = New System.Drawing.Size(208, 79)
        Me.Play.TabIndex = 1
        Me.Play.Text = "Play"
        Me.Play.UseVisualStyleBackColor = False
        '
        'Rules
        '
        Me.Rules.BackColor = System.Drawing.SystemColors.Info
        Me.Rules.Font = New System.Drawing.Font("Franklin Gothic Medium", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Rules.Location = New System.Drawing.Point(345, 254)
        Me.Rules.Name = "Rules"
        Me.Rules.Size = New System.Drawing.Size(208, 79)
        Me.Rules.TabIndex = 2
        Me.Rules.Text = "Rules"
        Me.Rules.UseVisualStyleBackColor = False
        '
        'Settings
        '
        Me.Settings.BackColor = System.Drawing.SystemColors.Info
        Me.Settings.Font = New System.Drawing.Font("Franklin Gothic Medium", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Settings.Location = New System.Drawing.Point(345, 374)
        Me.Settings.Name = "Settings"
        Me.Settings.Size = New System.Drawing.Size(208, 79)
        Me.Settings.TabIndex = 3
        Me.Settings.Text = "Settings"
        Me.Settings.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(160, 479)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(183, 31)
        Me.Button1.TabIndex = 4
        Me.Button1.Text = "CheckDatabase link"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'StartingInterface
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(904, 547)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Settings)
        Me.Controls.Add(Me.Rules)
        Me.Controls.Add(Me.Play)
        Me.Controls.Add(Me.Label1)
        Me.KeyPreview = True
        Me.Name = "StartingInterface"
        Me.Text = "Starting Interface"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Play As Button
    Friend WithEvents Rules As Button
    Friend WithEvents Settings As Button
    Friend WithEvents Button1 As Button
End Class
