<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmlista
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnsai = New System.Windows.Forms.Button()
        Me.lsvcadastro = New System.Windows.Forms.ListView()
        Me.nome = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.idade = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.btnavatares = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(87, 324)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(133, 47)
        Me.Button1.TabIndex = 1
        Me.Button1.Text = "Cadastro"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'btnsai
        '
        Me.btnsai.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsai.Location = New System.Drawing.Point(412, 324)
        Me.btnsai.Name = "btnsai"
        Me.btnsai.Size = New System.Drawing.Size(133, 47)
        Me.btnsai.TabIndex = 2
        Me.btnsai.Text = "Sair"
        Me.btnsai.UseVisualStyleBackColor = True
        '
        'lsvcadastro
        '
        Me.lsvcadastro.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.nome, Me.idade})
        Me.lsvcadastro.GridLines = True
        Me.lsvcadastro.Location = New System.Drawing.Point(48, 21)
        Me.lsvcadastro.Name = "lsvcadastro"
        Me.lsvcadastro.Size = New System.Drawing.Size(527, 279)
        Me.lsvcadastro.TabIndex = 3
        Me.lsvcadastro.UseCompatibleStateImageBehavior = False
        Me.lsvcadastro.View = System.Windows.Forms.View.Details
        '
        'nome
        '
        Me.nome.Text = "Nome"
        '
        'idade
        '
        Me.idade.Text = "Idade"
        '
        'btnavatares
        '
        Me.btnavatares.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnavatares.Location = New System.Drawing.Point(250, 324)
        Me.btnavatares.Name = "btnavatares"
        Me.btnavatares.Size = New System.Drawing.Size(133, 47)
        Me.btnavatares.TabIndex = 4
        Me.btnavatares.Text = "Avatares"
        Me.btnavatares.UseVisualStyleBackColor = True
        '
        'frmlista
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(630, 400)
        Me.Controls.Add(Me.btnavatares)
        Me.Controls.Add(Me.lsvcadastro)
        Me.Controls.Add(Me.btnsai)
        Me.Controls.Add(Me.Button1)
        Me.Name = "frmlista"
        Me.Text = "Lista"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents btnsai As System.Windows.Forms.Button
    Friend WithEvents lsvcadastro As System.Windows.Forms.ListView
    Friend WithEvents nome As System.Windows.Forms.ColumnHeader
    Friend WithEvents idade As System.Windows.Forms.ColumnHeader
    Friend WithEvents btnavatares As System.Windows.Forms.Button
End Class
