Public Class VotingForm
    Private Sub VotingForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If DataGridView1.Columns.Count = 0 Then
            DataGridView1.Columns.Add("LRN", "LRN")
            DataGridView1.Columns.Add("LASTNAME", "LASTNAME")
            DataGridView1.Columns.Add("FIRSTNAME", "FIRSTNAME")
            DataGridView1.Columns.Add("MIDDLEINITIAL", "MIDDLE INITIAL")
            DataGridView1.Columns.Add("TRACK", "TRACK")
            DataGridView1.Columns.Add("STRAND", "STRAND")
            DataGridView1.Columns.Add("STATUS", "STATUS")
        End If

        ComboBox1.Items.Clear()
        ComboBox1.Items.Add("Academic")
        ComboBox1.Items.Add("TVL")
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList

        ComboBox2.Items.Clear()
        ComboBox2.Items.Add("STEM")
        ComboBox2.Items.Add("HUMSS")
        ComboBox2.Items.Add("ABM")
        ComboBox2.Items.Add("COOKERY")
        ComboBox2.Items.Add("BARTENDING")
        ComboBox2.Items.Add("EIM")
        ComboBox2.Items.Add("ICT")
        ComboBox2.DropDownStyle = ComboBoxStyle.DropDownList

        ComboBox3.Items.Clear()
        ComboBox3.Items.Add("Not Voted")
        ComboBox3.Items.Add("Voted")
        ComboBox3.DropDownStyle = ComboBoxStyle.DropDownList
    End Sub

    Private Sub btnAddVoter_Click(sender As Object, e As EventArgs) Handles btnAddVoter.Click
        ' VALIDATION
        If String.IsNullOrWhiteSpace(txtLRN.Text) Then
            MessageBox.Show("Please enter LRN", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLRN.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtLastName.Text) Then
            MessageBox.Show("Please enter Last Name", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLastName.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtFirstName.Text) Then
            MessageBox.Show("Please enter First Name", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtFirstName.Focus()
            Return
        End If

        If ComboBox1.SelectedIndex = -1 Then
            MessageBox.Show("Please select a Track", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            ComboBox1.Focus()
            Return
        End If

        If ComboBox2.SelectedIndex = -1 Then
            MessageBox.Show("Please select a Strand", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            ComboBox2.Focus()
            Return
        End If

        If ComboBox3.SelectedIndex = -1 Then
            MessageBox.Show("Please select a Status", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            ComboBox3.Focus()
            Return
        End If

        ' SAVE TO DATABASE (THIS IS WHAT'S MISSING!)
        Try
            conn.Open()
            Dim cmd As New SqlCommand("INSERT INTO Voters (LRN, LastName, FirstName, Track, Strand, Status) VALUES (@lrn, @lastname, @firstname, @track, @strand, @status)", conn)
            cmd.Parameters.AddWithValue("@lrn", txtLRN.Text)
            cmd.Parameters.AddWithValue("@lastname", txtLastName.Text)
            cmd.Parameters.AddWithValue("@firstname", txtFirstName.Text)
            cmd.Parameters.AddWithValue("@track", ComboBox1.Text)
            cmd.Parameters.AddWithValue("@strand", ComboBox2.Text)
            cmd.Parameters.AddWithValue("@status", ComboBox3.Text)

            cmd.ExecuteNonQuery()
            conn.Close()

            MessageBox.Show("Voter saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' CLEAR FIELDS
            txtLRN.Clear()
            txtLastName.Clear()
            txtFirstName.Clear()
            ComboBox1.SelectedIndex = -1
            ComboBox2.SelectedIndex = -1
            ComboBox3.SelectedIndex = -1

            ' REFRESH DATAGRIDVIEW
            LoadVotersData()

        Catch ex As Exception
            MessageBox.Show("Error saving voter: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            conn.Close()
        End Try
    End Sub

    ' ADD THIS FUNCTION TO LOAD DATA TO GRID
    Private Sub LoadVotersData()
        Try
            conn.Open()
            Dim adapter As New SqlDataAdapter("SELECT * FROM Voters", conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            dgvVoters.DataSource = dt
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    ' CALL LoadVotersData WHEN FORM LOADS
    Private Sub YourFormName_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadVotersData()
    End Sub

End Class
