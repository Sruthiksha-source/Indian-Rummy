<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Settings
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
        Me.Design_C = New System.Windows.Forms.Button()
        Me.Design_W = New System.Windows.Forms.Button()
        Me.RadioButton1 = New System.Windows.Forms.RadioButton()
        Me.C_Designs = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Franklin Gothic Medium", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(285, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(298, 91)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Settings"
        '
        'Design_C
        '
        Me.Design_C.BackColor = System.Drawing.SystemColors.Info
        Me.Design_C.Font = New System.Drawing.Font("Franklin Gothic Medium", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Design_C.Location = New System.Drawing.Point(236, 133)
        Me.Design_C.Name = "Design_C"
        Me.Design_C.Size = New System.Drawing.Size(386, 78)
        Me.Design_C.TabIndex = 2
        Me.Design_C.Text = "Card Designs"
        Me.Design_C.UseVisualStyleBackColor = False
        '
        'Design_W
        '
        Me.Design_W.BackColor = System.Drawing.SystemColors.Info
        Me.Design_W.Font = New System.Drawing.Font("Franklin Gothic Medium", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Design_W.Location = New System.Drawing.Point(222, 243)
        Me.Design_W.Name = "Design_W"
        Me.Design_W.Size = New System.Drawing.Size(422, 78)
        Me.Design_W.TabIndex = 3
        Me.Design_W.Text = "Wallpaper designs"
        Me.Design_W.UseVisualStyleBackColor = False
        '
        'RadioButton1
        '
        Me.RadioButton1.AutoSize = True
        Me.RadioButton1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadioButton1.Location = New System.Drawing.Point(375, 366)
        Me.RadioButton1.Name = "RadioButton1"
        Me.RadioButton1.Size = New System.Drawing.Size(104, 36)
        Me.RadioButton1.TabIndex = 4
        Me.RadioButton1.TabStop = True
        Me.RadioButton1.Text = "Hints"
        Me.RadioButton1.UseVisualStyleBackColor = True
        '
        'C_Designs
        '
        Me.C_Designs.BackColor = System.Drawing.Color.WhiteSmoke
        Me.C_Designs.ForeColor = System.Drawing.Color.Red
        Me.C_Designs.Location = New System.Drawing.Point(222, 421)
        Me.C_Designs.Multiline = True
        Me.C_Designs.Name = "C_Designs"
        Me.C_Designs.Size = New System.Drawing.Size(461, 49)
        Me.C_Designs.TabIndex = 5
        Me.C_Designs.Text = "*Hints will allow automatic messages to pop up when the user creates a comination" &
    ""
        '
        'Form5
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(916, 514)
        Me.Controls.Add(Me.C_Designs)
        Me.Controls.Add(Me.RadioButton1)
        Me.Controls.Add(Me.Design_W)
        Me.Controls.Add(Me.Design_C)
        Me.Controls.Add(Me.Label1)
        Me.KeyPreview = True
        Me.Name = "Form5"
        Me.Text = "Settings"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Design_C As Button
    Friend WithEvents Design_W As Button
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents C_Designs As TextBox
End Class
