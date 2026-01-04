

Imports System.Net

Public Class btnSave


    Private Sub VotingForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Setup ComboBoxes
        ComboBox1.Items.AddRange({"Academic", "TVL"})
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList

        ComboBox2.Items.AddRange({"STEM", "HUMSS", "ABM", "COOKERY", "BARTENDING", "EIM", "ICT"})
        ComboBox2.DropDownStyle = ComboBoxStyle.DropDownList

        ComboBox3.Items.AddRange({"Not Voted", "Voted"})
        ComboBox3.DropDownStyle = ComboBoxStyle.DropDownList
    End Sub

    ' --- FIND STUDENT BY LRN ---
    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        If String.IsNullOrWhiteSpace(txtLRN.Text) Then
            MessageBox.Show("Please enter LRN to search", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLRN.Focus()
            Return
        End If

        Try
            Module2.OpenDB()

            Dim sql As String = "SELECT * FROM [students voter] WHERE LRN = '" & txtLRN.Text.Trim() & "'"
            Module2.cmd.CommandText = sql
            Module2.dr = Module2.cmd.ExecuteReader()

            If Module2.dr.Read() Then
                ' Student found - fill form
                txtLastName.Text = Module2.dr(1).ToString()     ' LASTNAME
                txtFirstName.Text = Module2.dr(2).ToString()    ' FIRSTNAME
                txtMI.Text = Module2.dr(3).ToString()           ' [MIDDLE INITIAL]
                ComboBox1.Text = Module2.dr(4).ToString()       ' TRACK
                ComboBox2.Text = Module2.dr(5).ToString()       ' STRAND
                ComboBox3.Text = Module2.dr(6).ToString()       ' STATUS

                MessageBox.Show("Student found! You can edit information directly.",
                              "Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                ' Student not found - ready to add
                MessageBox.Show("Student not found. Fill information to add new student.",
                              "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearOtherFields()
            End If

            Module2.CloseRS()
            Module2.CloseDB()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Module2.CloseDB()
        End Try
    End Sub

    ' --- CHECK IF STUDENT EXISTS ---
    Private Function CheckIfStudentExists(lrn As String) As Boolean
        Try
            Module2.OpenDB()
            ' FIXED: Using [students voter] table consistently
            Dim sql As String = "SELECT COUNT(*) FROM [students voter] WHERE LRN = '" & lrn & "'"
            Module2.cmd.CommandText = sql
            Dim count As Integer = CInt(Module2.cmd.ExecuteScalar())
            Module2.CloseDB()
            Return count > 0
        Catch
            Module2.CloseDB()
            Return False
        End Try
    End Function

    ' --- CHECK IF VOTER EXISTS IN VOTER INFORMATION TABLE ---
    Private Function CheckIfVoterExists(lrn As String) As Boolean
        Try
            Module2.OpenDB()
            Dim sql As String = "SELECT COUNT(*) FROM [VOTER INFORMATION] WHERE LRN = '" & lrn & "'"
            Module2.cmd.CommandText = sql
            Dim count As Integer = CInt(Module2.cmd.ExecuteScalar())
            Module2.CloseDB()
            Return count > 0
        Catch
            Module2.CloseDB()
            Return False
        End Try
    End Function

    ' --- ADD NEW STUDENT TO VOTER INFORMATION ---
    Private Sub AddNewStudent()
        Try
            Module2.OpenDB()

            Dim s As String = "INSERT INTO [VOTER INFORMATION] " &
                       "(LRN, LASTNAME, FIRSTNAME, [MIDDLE INITIAL], TRACK, STRAND, STATUS) " &
                       "VALUES ('" & txtLRN.Text & "','" & txtLastName.Text & "','" &
                       txtFirstName.Text & "','" & txtMI.Text & "','" & ComboBox1.Text & "','" &
                       ComboBox2.Text & "','" & ComboBox3.Text & "')"

            Module2.ExecSQL(s)
            Module2.CloseRS()
            Module2.CloseDB()

            MessageBox.Show("✓ New student added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearAllFields()

        Catch ex As Exception
            MessageBox.Show("Error adding: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Module2.CloseDB()
        End Try
    End Sub

    ' --- UPDATE EXISTING STUDENT IN VOTER INFORMATION ---
    Private Sub UpdateStudent()
        Try
            Module2.OpenDB()

            Dim s As String = "UPDATE [VOTER INFORMATION] SET " &
                       "LASTNAME = '" & txtLastName.Text & "', " &
                       "FIRSTNAME = '" & txtFirstName.Text & "', " &
                       "[MIDDLE INITIAL] = '" & txtMI.Text & "', " &
                       "TRACK = '" & ComboBox1.Text & "', " &
                       "STRAND = '" & ComboBox2.Text & "', " &
                       "STATUS = '" & ComboBox3.Text & "' " &
                       "WHERE LRN = '" & txtLRN.Text & "'"

            Module2.cmd.CommandText = s
            Module2.cmd.ExecuteNonQuery()
            Module2.CloseDB()

            MessageBox.Show("✓ Student updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearAllFields()

        Catch ex As Exception
            MessageBox.Show("Error updating: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Module2.CloseDB()
        End Try
    End Sub

    ' --- VALIDATION ---
    Private Function ValidateInput() As Boolean
        If String.IsNullOrWhiteSpace(txtLRN.Text) Then
            MessageBox.Show("Please enter LRN", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLRN.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtLastName.Text) Then
            MessageBox.Show("Please enter Last Name", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLastName.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtFirstName.Text) Then
            MessageBox.Show("Please enter First Name", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtFirstName.Focus()
            Return False
        End If
        If ComboBox1.SelectedIndex = -1 Then
            MessageBox.Show("Please select Track", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            ComboBox1.Focus()
            Return False
        End If
        If ComboBox2.SelectedIndex = -1 Then
            MessageBox.Show("Please select Strand", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            ComboBox2.Focus()
            Return False
        End If
        If ComboBox3.SelectedIndex = -1 Then
            MessageBox.Show("Please select Status", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            ComboBox3.Focus()
            Return False
        End If
        Return True
    End Function

    ' --- CLEAR OTHER FIELDS ---
    Private Sub ClearOtherFields()
        txtLastName.Clear()
        txtFirstName.Clear()
        txtMI.Clear()
        ComboBox1.SelectedIndex = -1
        ComboBox2.SelectedIndex = -1
        ComboBox3.SelectedIndex = -1
        txtLastName.Focus()
    End Sub

    ' --- CLEAR ALL FIELDS ---
    Private Sub ClearAllFields()
        txtLRN.Clear()
        txtLastName.Clear()
        txtFirstName.Clear()
        txtMI.Clear()
        ComboBox1.SelectedIndex = -1
        ComboBox2.SelectedIndex = -1
        ComboBox3.SelectedIndex = -1
        txtLRN.Focus()
    End Sub

    ' --- CLEAR BUTTON ---
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearAllFields()
    End Sub

    ' --- PRESS ENTER IN LRN TO FIND ---
    Private Sub txtLRN_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtLRN.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            btnFind_Click(sender, e)
            e.Handled = True
        End If
    End Sub

    Private Sub btnBackToDashboard_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        ' Show MainForm
        Dim mainForm As New MainForm()
        mainForm.Show()

        ' Close current form
        Me.Close()
    End Sub

    Private Sub btnAddVoter_Click(sender As Object, e As EventArgs) Handles btnAddVoter.Click
        If String.IsNullOrWhiteSpace(txtLRN.Text) Then
            MessageBox.Show("Please enter LRN first", "Missing LRN", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLRN.Focus()
            Return
        End If

        ' Ask for confirmation
        If MessageBox.Show("Add this student as voter?" & vbCrLf & vbCrLf &
                      "LRN: " & txtLRN.Text & vbCrLf &
                      "Name: " & txtLastName.Text & ", " & txtFirstName.Text & vbCrLf &
                      "Strand: " & ComboBox2.Text,
                      "Confirm Add Voter", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

            ' Check if already exists in Students Voter table
            If CheckIfStudentExists(txtLRN.Text) Then
                MessageBox.Show("This student is already registered as a voter!",
                          "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Save to database
            SaveVoterToDatabase()
        End If
    End Sub

    ' --- SAVE VOTER TO DATABASE ---
    Private Sub SaveVoterToDatabase()
        Try
            Module2.OpenDB()

            Dim sql As String = "INSERT INTO [Students Voter] " &
                           "(LRN, LASTNAME, FIRSTNAME, [MIDDLE INITIAL], TRACK, STRAND, STATUS) " &
                           "VALUES ('" & txtLRN.Text & "','" & txtLastName.Text & "','" &
                           txtFirstName.Text & "','" & txtMI.Text & "','" & ComboBox1.Text & "','" &
                           ComboBox2.Text & "','Not Voted')"  ' Default status: Not Voted

            Module2.ExecSQL(sql)
            Module2.CloseRS()
            Module2.CloseDB()

            MessageBox.Show("✅ Voter added successfully!" & vbCrLf &
                       "LRN: " & txtLRN.Text & vbCrLf &
                       "Name: " & txtLastName.Text & ", " & txtFirstName.Text,
                       "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Optional: Clear form or just LRN for next entry
            txtLRN.Clear()
            txtLRN.Focus()

        Catch ex As Exception
            MessageBox.Show("❌ Error adding voter: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Module2.CloseDB()
        End Try
    End Sub

    ' --- UPDATE BUTTON FOR STUDENTS VOTER TABLE ---
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        ' Validate input
        If Not ValidateInput() Then
            Return
        End If

        ' Simple check: If LastName and FirstName are filled, assume we loaded from DB
        If String.IsNullOrWhiteSpace(txtLastName.Text) Or String.IsNullOrWhiteSpace(txtFirstName.Text) Then
            MessageBox.Show("Please use 'Find' button first to load student data.",
                          "Load Data First", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Check if student actually exists in the database
        If Not CheckIfStudentExists(txtLRN.Text) Then
            MessageBox.Show("Student not found in database. Please use 'Find' button first.",
                          "Student Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Confirmation
        Dim confirmMessage As String = "Update this student's information?" & vbCrLf & vbCrLf &
                                       "LRN: " & txtLRN.Text & vbCrLf &
                                       "Name: " & txtLastName.Text & ", " & txtFirstName.Text & vbCrLf &
                                       "Track: " & ComboBox1.Text & vbCrLf &
                                       "Strand: " & ComboBox2.Text & vbCrLf &
                                       "Status: " & ComboBox3.Text

        If MessageBox.Show(confirmMessage, "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Module2.OpenDB()

                ' Update in [students voter] table
                Dim sql As String = "UPDATE [students voter] SET " &
                               "LASTNAME = '" & txtLastName.Text & "', " &
                               "FIRSTNAME = '" & txtFirstName.Text & "', " &
                               "[MIDDLE INITIAL] = '" & txtMI.Text & "', " &
                               "TRACK = '" & ComboBox1.Text & "', " &
                               "STRAND = '" & ComboBox2.Text & "', " &
                               "STATUS = '" & ComboBox3.Text & "' " &
                               "WHERE LRN = '" & txtLRN.Text & "'"

                Module2.cmd.CommandText = sql
                Dim rowsAffected As Integer = Module2.cmd.ExecuteNonQuery()
                Module2.CloseDB()

                If rowsAffected > 0 Then
                    MessageBox.Show("✅ Student updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("⚠️ No changes were made.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                ' Clear form
                ClearAllFields()

            Catch ex As Exception
                MessageBox.Show("❌ Error: " & ex.Message, "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Module2.CloseDB()
            End Try
        End If
    End Sub
End Class