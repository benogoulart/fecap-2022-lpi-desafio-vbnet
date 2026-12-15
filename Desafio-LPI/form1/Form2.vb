Public Class frmcadastro

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblidade.Click

    End Sub

    Private Sub btnsair_Click(sender As Object, e As EventArgs) Handles btnsair.Click
        Dim x
        x = MsgBox("Deseja encerrar o programa? Alterações não salvas serão excluídas!", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Atenção!")
        If x = MsgBoxResult.Yes Then
            Me.Close()
        End If
    End Sub

    Private Sub btnnovo_Click(sender As Object, e As EventArgs) Handles btnnovo.Click
        Dim y
        y = MsgBox("Você está prestes a começar um Avatar do zero! Alterações não salvas serão excluídas! Caso queira salvar suas alterações, clique em ADICIONAR", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, "Atenção!")
        If y = MsgBoxResult.Ok Then
            rdnex1.Checked = False
            rdnex2.Checked = False

            txtnome.Text = ""
            txtidade.Text = ""
        End If
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub btnadicionar_Click(sender As Object, e As EventArgs) Handles btnadicionar.Click
        Dim item As New ListViewItem(txtnome.Text$)
        item.SubItems.Add(txtidade.Text$)

        frmlista.lsvcadastro.Items.Add(item)
    End Sub

    Private Sub btnexcluir_Click(sender As Object, e As EventArgs) Handles btnexcluir.Click
        txtnome.Text = ""
        txtidade.Text = ""
    End Sub

    Private Sub frmcadastro_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnlista_Click(sender As Object, e As EventArgs) Handles btnlista.Click
        frmlista.Show()
    End Sub
End Class