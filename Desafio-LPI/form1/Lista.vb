Public Class frmlista

    Private Sub ldta_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    End Sub

    Private Sub btnsai_Click(sender As Object, e As EventArgs) Handles btnsai.Click
        Dim x
        x = MsgBox("Deseja realmente encerrar o programa?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Atenção!")
        If x = MsgBoxResult.Yes Then
            Me.Close()
        End If
    End Sub

    Private Sub Lista_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Avatares_Click(sender As Object, e As EventArgs) Handles btnavatares.Click
        frmavatares.Show()
        frmlista.Hide()
    End Sub
End Class