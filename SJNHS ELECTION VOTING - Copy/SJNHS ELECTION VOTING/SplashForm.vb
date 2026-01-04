Imports System.Reflection.Emit
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class SplashForm
    Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Timer1.Interval = 50
        Timer1.Start()
        ProgressBar1.Value = 0
        Label1.Text = "0%"
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If ProgressBar1.Value < 100 Then
            ProgressBar1.Value += 2
            Label1.Text = ProgressBar1.Value.ToString() & "%"
        Else
            Timer1.Stop()

            Me.Hide()
            Dim mainForm As New MainForm()
            mainForm.Show()
            Me.Close()
        End If
    End Sub

End Class



