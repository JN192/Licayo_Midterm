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
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.txtAnalysisResult = New System.Windows.Forms.TextBox()
        Me.cmbCategory = New System.Windows.Forms.ComboBox()
        Me.btnAddArtwork = New System.Windows.Forms.Button()
        Me.txtArtist = New System.Windows.Forms.TextBox()
        Me.txtTitle = New System.Windows.Forms.TextBox()
        Me.btnAnalyzeExhibit = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.dgvArtworkList = New System.Windows.Forms.DataGridView()
        CType(Me.dgvArtworkList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtPrice
        '
        Me.txtPrice.Location = New System.Drawing.Point(56, 109)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(100, 20)
        Me.txtPrice.TabIndex = 0
        Me.txtPrice.Text = "Price"
        '
        'txtAnalysisResult
        '
        Me.txtAnalysisResult.Location = New System.Drawing.Point(230, 360)
        Me.txtAnalysisResult.Name = "txtAnalysisResult"
        Me.txtAnalysisResult.Size = New System.Drawing.Size(100, 20)
        Me.txtAnalysisResult.TabIndex = 1
        Me.txtAnalysisResult.Text = "Analysis Result"
        '
        'cmbCategory
        '
        Me.cmbCategory.FormattingEnabled = True
        Me.cmbCategory.Items.AddRange(New Object() {"Painting", "Sculpture", "Digital Art", "Photography", "Crafts"})
        Me.cmbCategory.Location = New System.Drawing.Point(56, 149)
        Me.cmbCategory.Name = "cmbCategory"
        Me.cmbCategory.Size = New System.Drawing.Size(121, 21)
        Me.cmbCategory.TabIndex = 3
        '
        'btnAddArtwork
        '
        Me.btnAddArtwork.Location = New System.Drawing.Point(56, 195)
        Me.btnAddArtwork.Name = "btnAddArtwork"
        Me.btnAddArtwork.Size = New System.Drawing.Size(75, 23)
        Me.btnAddArtwork.TabIndex = 4
        Me.btnAddArtwork.Text = "Add Artwork"
        Me.btnAddArtwork.UseVisualStyleBackColor = True
        '
        'txtArtist
        '
        Me.txtArtist.Location = New System.Drawing.Point(56, 63)
        Me.txtArtist.Name = "txtArtist"
        Me.txtArtist.Size = New System.Drawing.Size(100, 20)
        Me.txtArtist.TabIndex = 5
        Me.txtArtist.Text = "Artist"
        '
        'txtTitle
        '
        Me.txtTitle.Location = New System.Drawing.Point(56, 22)
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.Size = New System.Drawing.Size(100, 20)
        Me.txtTitle.TabIndex = 6
        Me.txtTitle.Text = "Title"
        '
        'btnAnalyzeExhibit
        '
        Me.btnAnalyzeExhibit.Location = New System.Drawing.Point(230, 386)
        Me.btnAnalyzeExhibit.Name = "btnAnalyzeExhibit"
        Me.btnAnalyzeExhibit.Size = New System.Drawing.Size(75, 23)
        Me.btnAnalyzeExhibit.TabIndex = 7
        Me.btnAnalyzeExhibit.Text = "Analyze Exhibit"
        Me.btnAnalyzeExhibit.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(624, 372)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 23)
        Me.btnClear.TabIndex = 8
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'dgvArtworkList
        '
        Me.dgvArtworkList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvArtworkList.Location = New System.Drawing.Point(230, 204)
        Me.dgvArtworkList.Name = "dgvArtworkList"
        Me.dgvArtworkList.Size = New System.Drawing.Size(441, 150)
        Me.dgvArtworkList.TabIndex = 9
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.dgvArtworkList)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnAnalyzeExhibit)
        Me.Controls.Add(Me.txtTitle)
        Me.Controls.Add(Me.txtArtist)
        Me.Controls.Add(Me.btnAddArtwork)
        Me.Controls.Add(Me.cmbCategory)
        Me.Controls.Add(Me.txtAnalysisResult)
        Me.Controls.Add(Me.txtPrice)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.dgvArtworkList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtPrice As TextBox
    Friend WithEvents txtAnalysisResult As TextBox
    Friend WithEvents cmbCategory As ComboBox
    Friend WithEvents btnAddArtwork As Button
    Friend WithEvents txtArtist As TextBox
    Friend WithEvents txtTitle As TextBox
    Friend WithEvents btnAnalyzeExhibit As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents dgvArtworkList As DataGridView
End Class
