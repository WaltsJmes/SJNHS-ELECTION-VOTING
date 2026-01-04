Imports System.Data.OleDb
Imports System.Drawing
Imports System.IO

Public Class CandidateForm

    ' Variable to store photo file path
    Private currentPhotoPath As String = ""

    Private Sub CandidateForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Setup Position ComboBox
        ComboBox1.Items.AddRange({"President", "Vice President", "Secretary", "Auditor", "Treasurer", "Protocol Officer", "P.I.O"})
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList

        ' Setup PictureBox
        If PictureBox1 IsNot Nothing Then
            PictureBox1.Size = New Size(219, 201)
            PictureBox1.BorderStyle = BorderStyle.FixedSingle
            PictureBox1.SizeMode = PictureBoxSizeMode.Normal
            CreateBlankPhoto()
        End If

        ' Initially disable Delete button (no candidate selected)
        btnDelete.Enabled = False
    End Sub

    ' ===== UPLOAD PHOTO BUTTON =====
    Private Sub btnUploadPhoto_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        Dim openFileDialog As New OpenFileDialog()
        openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
        openFileDialog.Title = "Select Candidate Photo"

        If openFileDialog.ShowDialog() = DialogResult.OK Then
            currentPhotoPath = openFileDialog.FileName
            LoadAndDisplayPhoto(currentPhotoPath)
        End If
    End Sub

    ' ===== LOAD AND DISPLAY PHOTO =====
    Private Sub LoadAndDisplayPhoto(filePath As String)
        Try
            Dim originalImage As Image = Image.FromFile(filePath)
            Dim fixedImage As New Bitmap(219, 201)

            Using graphics As Graphics = Graphics.FromImage(fixedImage)
                graphics.Clear(Color.White)
                graphics.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
                graphics.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
                graphics.DrawImage(originalImage, 0, 0, 219, 201)
            End Using

            PictureBox1.Image = fixedImage
            originalImage.Dispose()

        Catch ex As Exception
            MessageBox.Show("Error loading image: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===== CREATE BLANK PHOTO =====
    Private Sub CreateBlankPhoto()
        Dim blankImage As New Bitmap(219, 201)
        Using graphics As Graphics = Graphics.FromImage(blankImage)
            graphics.Clear(Color.White)
            graphics.DrawRectangle(Pens.LightGray, 0, 0, 218, 200)

            Using font As New Font("Arial", 10, FontStyle.Regular)
                Using brush As New SolidBrush(Color.Gray)
                    Dim text As String = "No Photo"
                    Dim textSize As SizeF = graphics.MeasureString(text, font)
                    Dim x As Integer = (219 - textSize.Width) \ 2
                    Dim y As Integer = (201 - textSize.Height) \ 2
                    graphics.DrawString(text, font, brush, x, y)
                End Using
            End Using
        End Using

        PictureBox1.Image = blankImage
        currentPhotoPath = ""
    End Sub

    ' --- FIND CANDIDATE BY LRN ---
    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        If String.IsNullOrWhiteSpace(txtLRN.Text) Then
            MessageBox.Show("Please enter LRN to search", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLRN.Focus()
            Return
        End If

        Try
            Module2.OpenDB()
            Dim sql As String = "SELECT * FROM CANDIDATES WHERE LRN = '" & txtLRN.Text.Trim() & "'"
            Module2.cmd.CommandText = sql
            Module2.dr = Module2.cmd.ExecuteReader()

            If Module2.dr.Read() Then
                txtCandidateID.Text = Module2.dr("CANDIDATE ID").ToString()
                txtFullName.Text = Module2.dr("FULLNAME").ToString()
                txtGrade.Text = Module2.dr("GRADE").ToString()
                txtSection.Text = Module2.dr("SECTION").ToString()
                ComboBox1.Text = Module2.dr("POSITION").ToString()
                txtLRN.Text = Module2.dr("LRN").ToString()

                ' Load photo
                Try
                    Dim photoInfo As String = Module2.dr("PHOTO").ToString()
                    If Not String.IsNullOrWhiteSpace(photoInfo) Then
                        Dim photosFolder As String = Application.StartupPath & "\CandidatePhotos\"
                        Dim possiblePath As String = photosFolder & photoInfo

                        If File.Exists(possiblePath) Then
                            LoadAndDisplayPhoto(possiblePath)
                            currentPhotoPath = possiblePath
                        Else
                            CreateBlankPhoto()
                        End If
                    Else
                        CreateBlankPhoto()
                    End If
                Catch
                    CreateBlankPhoto()
                End Try

                MessageBox.Show("Candidate found!", "Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
                btnUpdate.Enabled = True
                btnAdd.Enabled = False
                btnDelete.Enabled = True ' Enable Delete button when candidate found
            Else
                MessageBox.Show("Candidate not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearOtherFields()
                btnAdd.Enabled = True
                btnUpdate.Enabled = False
                btnDelete.Enabled = False ' Disable Delete button
            End If

            Module2.CloseRS()
            Module2.CloseDB()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Module2.CloseDB()
        End Try
    End Sub

    ' --- CHECK IF CANDIDATE EXISTS ---
    Private Function CheckIfCandidateExists(lrn As String) As Boolean
        Try
            Module2.OpenDB()
            Dim sql As String = "SELECT COUNT(*) FROM CANDIDATES WHERE LRN = '" & lrn & "'"
            Module2.cmd.CommandText = sql
            Dim count As Integer = CInt(Module2.cmd.ExecuteScalar())
            Module2.CloseDB()
            Return count > 0
        Catch
            Module2.CloseDB()
            Return False
        End Try
    End Function

    ' ===== DELETE CANDIDATE =====
    Private Sub DeleteCandidate()
        ' Check if a candidate is loaded
        If String.IsNullOrWhiteSpace(txtLRN.Text) Then
            MessageBox.Show("Please find a candidate first before deleting.",
                          "No Candidate Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Ask for confirmation
        Dim confirmMessage As String = "⚠️ WARNING: Delete this candidate permanently?" & vbCrLf & vbCrLf &
                                   "Candidate ID: " & txtCandidateID.Text & vbCrLf &
                                   "Full Name: " & txtFullName.Text & vbCrLf &
                                   "LRN: " & txtLRN.Text & vbCrLf &
                                   "Position: " & ComboBox1.Text & vbCrLf & vbCrLf &
                                   "This action cannot be undone!"

        If MessageBox.Show(confirmMessage, "CONFIRM DELETE",
                         MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
            Return
        End If

        ' Try to delete from database
        Try
            Module2.OpenDB()

            ' Delete from database
            Dim sql As String = "DELETE FROM CANDIDATES WHERE LRN = '" & txtLRN.Text & "'"
            Module2.cmd.CommandText = sql
            Dim rowsAffected As Integer = Module2.cmd.ExecuteNonQuery()

            Module2.CloseDB()

            If rowsAffected > 0 Then
                ' Try to delete photo file if exists
                Try
                    Dim photoFileName As String = GetCurrentPhotoFileName()
                    If Not String.IsNullOrWhiteSpace(photoFileName) Then
                        Dim photoPath As String = Application.StartupPath & "\CandidatePhotos\" & photoFileName
                        If File.Exists(photoPath) Then
                            File.Delete(photoPath)
                        End If
                    End If
                Catch ex As Exception
                    ' Silently ignore photo deletion errors
                End Try

                MessageBox.Show("✅ Candidate deleted successfully!",
                              "Delete Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Clear form
                ClearAllFields()
            Else
                MessageBox.Show("❌ Candidate not found or could not be deleted.",
                              "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show("❌ Error deleting candidate: " & ex.Message,
                          "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Module2.CloseDB()
        End Try
    End Sub

    ' ===== GET CURRENT PHOTO FILE NAME =====
    Private Function GetCurrentPhotoFileName() As String
        Try
            If Not String.IsNullOrWhiteSpace(txtCandidateID.Text) Then
                Module2.OpenDB()
                Dim sql As String = "SELECT PHOTO FROM CANDIDATES WHERE LRN = '" & txtLRN.Text & "'"
                Module2.cmd.CommandText = sql
                Dim result As Object = Module2.cmd.ExecuteScalar()
                Module2.CloseDB()

                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    Return result.ToString()
                End If
            End If
        Catch
            ' Ignore errors
        End Try
        Return ""
    End Function

    ' ===== SAVE PHOTO AND GET FILE PATH =====
    Private Function SavePhotoAndGetPath() As String
        If String.IsNullOrWhiteSpace(currentPhotoPath) Then
            Return "" ' No photo
        End If

        Try
            ' Create CandidatePhotos folder if it doesn't exist
            Dim photosFolder As String = Application.StartupPath & "\CandidatePhotos\"
            If Not Directory.Exists(photosFolder) Then
                Directory.CreateDirectory(photosFolder)
            End If

            ' Generate unique filename
            Dim candidateID As String = txtCandidateID.Text.Trim()
            If String.IsNullOrWhiteSpace(candidateID) Then
                candidateID = "CAND" & DateTime.Now.ToString("yyyyMMddHHmmss")
            End If

            ' Get file extension
            Dim extension As String = Path.GetExtension(currentPhotoPath)
            If String.IsNullOrEmpty(extension) Then
                extension = ".jpg"
            End If

            ' Create new filename
            Dim newFileName As String = candidateID & extension
            Dim newFilePath As String = photosFolder & newFileName

            ' Copy the photo
            File.Copy(currentPhotoPath, newFilePath, True)

            ' Return just the filename (not full path)
            Return newFileName

        Catch ex As Exception
            MessageBox.Show("Warning: Could not save photo. " & ex.Message,
                          "Photo Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return ""
        End Try
    End Function

    ' --- ADD NEW CANDIDATE ---
    Private Sub AddNewCandidate()
        If Not ValidateCandidateInput() Then
            Return
        End If

        If CheckIfCandidateExists(txtLRN.Text) Then
            MessageBox.Show("Candidate with LRN: " & txtLRN.Text & " already exists!",
                          "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Save photo and get filename
        Dim photoFileName As String = SavePhotoAndGetPath()

        ' Confirmation
        Dim confirmMessage As String = "Register this candidate?" & vbCrLf & vbCrLf &
                                  "CANDIDATE ID: " & txtCandidateID.Text & vbCrLf &
                                  "FULL NAME: " & txtFullName.Text & vbCrLf &
                                  "LRN: " & txtLRN.Text & vbCrLf &
                                  "GRADE & SECTION: " & txtGrade.Text & " - " & txtSection.Text & vbCrLf &
                                  "POSITION: " & ComboBox1.Text & vbCrLf &
                                  "PHOTO: " & IIf(String.IsNullOrEmpty(photoFileName), "No photo", "Photo included")

        If MessageBox.Show(confirmMessage, "CONFIRM CANDIDATE REGISTRATION",
                      MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Try
            Module2.OpenDB()

            ' INSERT with PHOTO field
            Dim sql As String = "INSERT INTO CANDIDATES " &
                       "([CANDIDATE ID], [FULLNAME], [GRADE], [SECTION], [LRN], [POSITION], [PHOTO]) " &
                       "VALUES ('" & txtCandidateID.Text.Replace("'", "''") & "','" &
                       txtFullName.Text.Replace("'", "''") & "','" &
                       txtGrade.Text & "','" &
                       txtSection.Text & "','" &
                       txtLRN.Text & "','" &
                       ComboBox1.Text.Replace("'", "''") & "','" &
                       photoFileName.Replace("'", "''") & "')"

            Module2.cmd.CommandText = sql
            Dim rowsAffected As Integer = Module2.cmd.ExecuteNonQuery()
            Module2.CloseDB()

            If rowsAffected > 0 Then
                MessageBox.Show("✅ CANDIDATE REGISTERED SUCCESSFULLY!", "REGISTRATION COMPLETE", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearAllFields()
            Else
                MessageBox.Show("⚠️ No candidate was added.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("❌ Error adding candidate: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Module2.CloseDB()
        End Try
    End Sub

    ' --- UPDATE EXISTING CANDIDATE ---
    Private Sub UpdateCandidate()
        If Not ValidateCandidateInput() Then
            Return
        End If

        ' Save new photo if uploaded
        Dim photoFileName As String = ""
        If Not String.IsNullOrWhiteSpace(currentPhotoPath) Then
            photoFileName = SavePhotoAndGetPath()
        End If

        Dim confirmMessage As String = "Update this candidate's information?" & vbCrLf & vbCrLf &
                                       "Candidate ID: " & txtCandidateID.Text & vbCrLf &
                                       "Name: " & txtFullName.Text & vbCrLf &
                                       "LRN: " & txtLRN.Text & vbCrLf &
                                       "Position: " & ComboBox1.Text & vbCrLf &
                                       "Grade & Section: " & txtGrade.Text & " - " & txtSection.Text & vbCrLf &
                                       "PHOTO: " & IIf(String.IsNullOrEmpty(photoFileName), "Keep existing", "Update photo")

        If MessageBox.Show(confirmMessage, "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Module2.OpenDB()

                ' Build UPDATE SQL
                Dim sql As String = "UPDATE CANDIDATES SET " &
                               "[CANDIDATE ID] = '" & txtCandidateID.Text.Replace("'", "''") & "', " &
                               "[FULLNAME] = '" & txtFullName.Text.Replace("'", "''") & "', " &
                               "[GRADE] = '" & txtGrade.Text & "', " &
                               "[SECTION] = '" & txtSection.Text & "', " &
                               "[POSITION] = '" & ComboBox1.Text.Replace("'", "''") & "'"

                ' Add photo update only if new photo was uploaded
                If Not String.IsNullOrEmpty(photoFileName) Then
                    sql &= ", [PHOTO] = '" & photoFileName.Replace("'", "''") & "'"
                End If

                sql &= " WHERE LRN = '" & txtLRN.Text & "'"

                Module2.cmd.CommandText = sql
                Dim rowsAffected As Integer = Module2.cmd.ExecuteNonQuery()
                Module2.CloseDB()

                If rowsAffected > 0 Then
                    MessageBox.Show("✅ Candidate updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("⚠️ No changes were made.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                ClearAllFields()

            Catch ex As Exception
                MessageBox.Show("❌ Error updating: " & ex.Message, "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Module2.CloseDB()
            End Try
        End If
    End Sub

    ' --- VALIDATE CANDIDATE INPUT ---
    Private Function ValidateCandidateInput() As Boolean
        Dim errorMessage As String = ""

        If String.IsNullOrWhiteSpace(txtCandidateID.Text) Then
            errorMessage &= "• Candidate ID is required" & vbCrLf
        End If

        If String.IsNullOrWhiteSpace(txtFullName.Text) Then
            errorMessage &= "• Full Name is required" & vbCrLf
        End If

        If String.IsNullOrWhiteSpace(txtGrade.Text) Then
            errorMessage &= "• Grade is required" & vbCrLf
        ElseIf Not IsNumeric(txtGrade.Text) Then
            errorMessage &= "• Grade must be a number (11 or 12)" & vbCrLf
        ElseIf CInt(txtGrade.Text) < 11 Or CInt(txtGrade.Text) > 12 Then
            errorMessage &= "• Grade must be 11 or 12 only" & vbCrLf
        End If

        If String.IsNullOrWhiteSpace(txtSection.Text) Then
            errorMessage &= "• Section is required" & vbCrLf
        End If

        If String.IsNullOrWhiteSpace(txtLRN.Text) Then
            errorMessage &= "• LRN is required" & vbCrLf
        ElseIf txtLRN.Text.Length <> 12 Then
            errorMessage &= "• LRN must be exactly 12 digits" & vbCrLf
        ElseIf Not IsNumeric(txtLRN.Text) Then
            errorMessage &= "• LRN must contain only numbers" & vbCrLf
        End If

        If String.IsNullOrWhiteSpace(ComboBox1.Text) Then
            errorMessage &= "• Please select a position" & vbCrLf
        End If

        If errorMessage.Length > 0 Then
            MessageBox.Show("PLEASE CORRECT THE FOLLOWING:" & vbCrLf & vbCrLf & errorMessage,
                      "INPUT VALIDATION", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Return True
    End Function

    ' --- CLEAR ALL FIELDS ---
    Private Sub ClearAllFields()
        txtCandidateID.Clear()
        txtFullName.Clear()
        txtGrade.Clear()
        txtSection.Clear()
        txtLRN.Clear()
        ComboBox1.SelectedIndex = -1
        txtLRN.Focus()
        btnAdd.Enabled = True
        btnUpdate.Enabled = False
        btnDelete.Enabled = False ' Disable Delete when clearing
        CreateBlankPhoto()
    End Sub

    ' --- CLEAR OTHER FIELDS (for find) ---
    Private Sub ClearOtherFields()
        txtCandidateID.Clear()
        txtFullName.Clear()
        txtGrade.Clear()
        txtSection.Clear()
        ComboBox1.SelectedIndex = -1
        CreateBlankPhoto()
    End Sub

    ' --- BUTTON CLICK EVENTS ---
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        AddNewCandidate()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        UpdateCandidate()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        DeleteCandidate()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearAllFields()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Dim mainForm As New MainForm()
        mainForm.Show()
        Me.Close()
    End Sub

    ' --- ENTER KEY SUPPORT ---
    Private Sub txtLRN_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtLRN.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            btnFind_Click(sender, e)
            e.Handled = True
        End If
    End Sub
End Class