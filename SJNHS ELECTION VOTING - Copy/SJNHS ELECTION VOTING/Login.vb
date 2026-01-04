Public Class Login
    Dim attempts As Integer = 0
    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text
        Dim password As String = txtPassword.Text

        If username = "admin" AndAlso password = "12345" Then
            Me.Hide()
            SplashForm.Show()
        Else
            attempts += 1
            MessageBox.Show("Incorrect username or password! Attempt " & attempts & " of 3.",
                            "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            If attempts = 3 Then
                MessageBox.Show("Too many failed attempts. The system will now exit.",
                                "System Exit", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Application.Exit()
            End If
        End If

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtUsername.Clear()
        txtPassword.Clear()
        txtUsername.Focus()
    End Sub
End Class
