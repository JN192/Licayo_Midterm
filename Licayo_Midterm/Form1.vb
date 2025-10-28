Imports System.Linq
Imports System.Text
Imports Microsoft.VisualBasic.Devices

Public Class Form1


    Private Class Artwork
        Public Property Title As String
        Public Property Artist As String
        Public Property Price As Decimal
        Public Property Category As String

        Public Sub New(title As String, artist As String, price As Decimal, category As String)
            Me.Title = title
            Me.Artist = artist
            Me.Price = price
            Me.Category = category
        End Sub
    End Class

    Private exhibition As New List(Of Artwork)()





    Private Sub btnAddArtwork_Click(sender As Object, e As EventArgs) Handles btnAddArtwork.Click
        Try

            Dim price As Decimal
            If String.IsNullOrWhiteSpace(txtTitle.Text) Then
                MessageBox.Show("Please enter a title.", "Input Error")
                Return
            End If

            If Not Decimal.TryParse(txtPrice.Text, price) Then
                MessageBox.Show("Please enter a valid numeric price.", "Input Error")
                Return
            End If

            If price <= 0 Then
                MessageBox.Show("Price must be greater than zero.", "Input Error")
                Return
            End If

            If cmbCategory.SelectedItem Is Nothing Then
                MessageBox.Show("Please select a category.", "Input Error")
                Return
            End If


            Dim newArt As New Artwork(
                txtTitle.Text.Trim(),
                txtArtist.Text.Trim(),
                price,
                cmbCategory.SelectedItem.ToString()
            )

            exhibition.Add(newArt)

            UpdateDataGridView()
            ClearInputFields()

        Catch ex As Exception
            MessageBox.Show($"Error: {ex.Message}", "System Error")
        End Try
    End Sub

    Private Sub btnAnalyzeExhibit_Click(sender As Object, e As EventArgs) Handles btnAnalyzeExhibit.Click
        If exhibition.Count = 0 Then
            txtAnalysisResult.Text = "No data to analyze."
            Return
        End If

        Dim analysis As New StringBuilder()



    End Sub

    Private Sub UpdateDataGridView()

        dgvArtworkList.DataSource = Nothing
        dgvArtworkList.DataSource = exhibition
        dgvArtworkList.AutoResizeColumns()
    End Sub

    Private Sub ClearInputFields()
        txtTitle.Clear()
        txtArtist.Clear()
        txtPrice.Clear()
        cmbCategory.SelectedIndex = -1
        txtTitle.Focus()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearInputFields()
        txtAnalysisResult.Clear()
        exhibition.Clear()
        dgvArtworkList.DataSource = Nothing
    End Sub

    Private Sub cmbCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCategory.SelectedIndexChanged

    End Sub
End Class
