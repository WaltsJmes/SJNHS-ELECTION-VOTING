Imports System.Data.OleDb
Imports System.Drawing
Imports System.IO

Public Class VotingForm

    Private Sub VotingForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Setup PictureBox for candidate photo
        PictureBox1.Size = New Size(268, 223)
        PictureBox1.BorderStyle = BorderStyle.FixedSingle
        PictureBox1.SizeMode = PictureBoxSizeMode.Normal

        ' Create blank photo initially
        CreateBlankPhoto()

        ' Clear DataGridView initially
        DataGridView1.Rows.Clear()

        ' Set focus to search box
        TextBox1.Focus()
    End Sub

    ' ===== CREATE BLANK PHOTO =====
    Private Sub CreateBlankPhoto()
        Dim blankImage As New Bitmap(268, 223)
        ' Use Graphics.FromImage instead of just Graphics
        Using g As Graphics = Graphics.FromImage(blankImage)
            g.Clear(Color.White)
            g.DrawRectangle(Pens.LightGray, 0, 0, 267, 222)

            Using font As New Font("Arial", 10, FontStyle.Regular)
                Using brush As New SolidBrush(Color.Gray)
                    Dim text As String = "No Photo"
                    Dim textSize As SizeF = g.MeasureString(text, font)
                    Dim x As Integer = (268 - textSize.Width) \ 2
                    Dim y As Integer = (223 - textSize.Height) \ 2
                    g.DrawString(text, font, brush, x, y)
                End Using
            End Using
        End Using

        PictureBox1.Image = blankImage
    End Sub

    ' ===== SEARCH BUTTON =====
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        If String.IsNullOrWhiteSpace(TextBox1.Text) Then
            MessageBox.Show("Please enter LRN to search", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBox1.Focus()
            Return
        End If

        Dim lrn As String = TextBox1.Text.Trim()

        Try
            Module2.OpenDB()

            ' Search in CANDIDATES table
            Dim sql As String = "SELECT * FROM CANDIDATES WHERE LRN = '" & lrn & "'"
            Module2.cmd.CommandText = sql
            Module2.dr = Module2.cmd.ExecuteReader()

            ' Clear DataGridView
            DataGridView1.Rows.Clear()

            If Module2.dr.Read() Then
                ' Candidate found - show in DataGridView
                DataGridView1.Rows.Add(
                    Module2.dr("CANDIDATE ID").ToString(),
                    Module2.dr("FULLNAME").ToString(),
                    Module2.dr("GRADE").ToString(),
                    Module2.dr("SECTION").ToString(),
                    Module2.dr("LRN").ToString(),
                    Module2.dr("POSITION").ToString()
                )

                ' Load photo
                Try
                    Dim photoFileName As String = Module2.dr("PHOTO").ToString()
                    If Not String.IsNullOrWhiteSpace(photoFileName) Then
                        Dim photoPath As String = Application.StartupPath & "\CandidatePhotos\" & photoFileName
                        If File.Exists(photoPath) Then
                            ' Load and resize to 268x223
                            Dim originalImage As Image = Image.FromFile(photoPath)
                            Dim fixedImage As New Bitmap(268, 223)

                            ' Use Graphics.FromImage
                            Using g As Graphics = Graphics.FromImage(fixedImage)
                                g.Clear(Color.White)
                                g.DrawImage(originalImage, 0, 0, 268, 223)
                            End Using

                            PictureBox1.Image = fixedImage
                            originalImage.Dispose()
                        Else
                            CreateBlankPhoto()
                        End If
                    Else
                        CreateBlankPhoto()
                    End If
                Catch
                    CreateBlankPhoto()
                End Try

            Else
                ' Candidate not found
                CreateBlankPhoto()
                MessageBox.Show("No candidate found with LRN: " & lrn, "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            Module2.CloseRS()
            Module2.CloseDB()

        Catch ex As Exception
            MessageBox.Show("Error searching: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Module2.CloseDB()
        End Try
    End Sub

    ' ===== CLEAR BUTTON =====
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        ' Clear PictureBox (show blank photo)
        CreateBlankPhoto()

        ' Clear search textbox
        TextBox1.Clear()

        ' Set focus back to search box
        TextBox1.Focus()
    End Sub

    ' ===== ENTER KEY TO SEARCH =====
    Private Sub txtSearchLRN_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            btnSearch_Click(sender, e)
            e.Handled = True
        End If
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Dim mainForm As New MainForm()
        mainForm.Show()
        Me.Close()
    End Sub
End Class