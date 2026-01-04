Public Class MainForm
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Me.Hide()
        Dim votingForm As New VotingForm()
        votingForm.Show()
    End Sub
End Class


