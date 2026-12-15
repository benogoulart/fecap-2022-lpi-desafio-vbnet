Public Class frmavatares

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnexit.Click
        Dim x
        x = MsgBox("Deseja fechar o programa? Alterações não salvas serão excluídas!", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Atenção!")
        If x = MsgBoxResult.Yes Then
            Me.Close()
        End If
    End Sub

    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        frmlogin.Show()
        frmavatares.Hide()
    End Sub

    Private Sub frmavatares_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub
End Class