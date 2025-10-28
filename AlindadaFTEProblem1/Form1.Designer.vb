<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        Me.txtTitle = New System.Windows.Forms.TextBox()
        Me.txtArtist = New System.Windows.Forms.TextBox()
        Me.cboCategory = New System.Windows.Forms.ComboBox()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnAnalyze = New System.Windows.Forms.Button()
        Me.bntClear = New System.Windows.Forms.Button()
        Me.lstArtworks = New System.Windows.Forms.ListBox()
        Me.txtResult = New System.Windows.Forms.TextBox()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'txtTitle
        '
        Me.txtTitle.BackColor = System.Drawing.SystemColors.ControlDark
        Me.txtTitle.Location = New System.Drawing.Point(12, 12)
        Me.txtTitle.Multiline = True
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.Size = New System.Drawing.Size(263, 58)
        Me.txtTitle.TabIndex = 0
        Me.txtTitle.Text = "Artwork Title"
        '
        'txtArtist
        '
        Me.txtArtist.BackColor = System.Drawing.SystemColors.ControlDark
        Me.txtArtist.Location = New System.Drawing.Point(12, 76)
        Me.txtArtist.Multiline = True
        Me.txtArtist.Name = "txtArtist"
        Me.txtArtist.Size = New System.Drawing.Size(263, 58)
        Me.txtArtist.TabIndex = 1
        Me.txtArtist.Text = "Artist Name"
        '
        'cboCategory
        '
        Me.cboCategory.BackColor = System.Drawing.SystemColors.WindowFrame
        Me.cboCategory.FormattingEnabled = True
        Me.cboCategory.Items.AddRange(New Object() {"Paintings", "Sculpture", "Digital Art", "Photography", "Crafts"})
        Me.cboCategory.Location = New System.Drawing.Point(12, 143)
        Me.cboCategory.Name = "cboCategory"
        Me.cboCategory.Size = New System.Drawing.Size(263, 21)
        Me.cboCategory.TabIndex = 3
        Me.cboCategory.Text = "Category"
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.btnAdd.Location = New System.Drawing.Point(12, 315)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(95, 39)
        Me.btnAdd.TabIndex = 4
        Me.btnAdd.Text = "Add Artwork"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'btnAnalyze
        '
        Me.btnAnalyze.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.btnAnalyze.Location = New System.Drawing.Point(12, 360)
        Me.btnAnalyze.Name = "btnAnalyze"
        Me.btnAnalyze.Size = New System.Drawing.Size(95, 39)
        Me.btnAnalyze.TabIndex = 6
        Me.btnAnalyze.Text = "Analyze Exhibit"
        Me.btnAnalyze.UseVisualStyleBackColor = False
        '
        'bntClear
        '
        Me.bntClear.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.bntClear.Location = New System.Drawing.Point(135, 315)
        Me.bntClear.Name = "bntClear"
        Me.bntClear.Size = New System.Drawing.Size(89, 39)
        Me.bntClear.TabIndex = 7
        Me.bntClear.Text = "Clear"
        Me.bntClear.UseVisualStyleBackColor = False
        '
        'lstArtworks
        '
        Me.lstArtworks.FormattingEnabled = True
        Me.lstArtworks.Items.AddRange(New Object() {"Sunrise Bloom", "Metal Dreams", "Pixel Heart"})
        Me.lstArtworks.Location = New System.Drawing.Point(12, 170)
        Me.lstArtworks.Name = "lstArtworks"
        Me.lstArtworks.Size = New System.Drawing.Size(263, 95)
        Me.lstArtworks.TabIndex = 8
        '
        'txtResult
        '
        Me.txtResult.BackColor = System.Drawing.SystemColors.ControlDark
        Me.txtResult.Location = New System.Drawing.Point(12, 423)
        Me.txtResult.Multiline = True
        Me.txtResult.Name = "txtResult"
        Me.txtResult.Size = New System.Drawing.Size(263, 129)
        Me.txtResult.TabIndex = 12
        Me.txtResult.Text = "Result"
        '
        'txtPrice
        '
        Me.txtPrice.Location = New System.Drawing.Point(12, 271)
        Me.txtPrice.Multiline = True
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(175, 38)
        Me.txtPrice.TabIndex = 13
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(282, 564)
        Me.Controls.Add(Me.txtPrice)
        Me.Controls.Add(Me.txtResult)
        Me.Controls.Add(Me.lstArtworks)
        Me.Controls.Add(Me.bntClear)
        Me.Controls.Add(Me.btnAnalyze)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.cboCategory)
        Me.Controls.Add(Me.txtArtist)
        Me.Controls.Add(Me.txtTitle)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtTitle As TextBox
    Friend WithEvents txtArtist As TextBox
    Friend WithEvents cboCategory As ComboBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnAnalyze As Button
    Friend WithEvents bntClear As Button
    Friend WithEvents lstArtworks As ListBox
    Friend WithEvents txtResult As TextBox
    Friend WithEvents txtPrice As TextBox
End Class
