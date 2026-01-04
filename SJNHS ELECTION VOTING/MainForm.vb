Public Class MainForm
    Private Sub btnCandidate_Click(sender As Object, e As EventArgs) Handles btnCandidate.Click
        CandidateForm.Show()
        Me.Hide()
    End Sub

    Private Sub btnStudentVoter_Click(sender As Object, e As EventArgs) Handles btnStudentVoter.Click
        btnSave.Show()
        Me.Hide()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        VotingForm.Show()
        Me.Hide()
    End Sub

End Class