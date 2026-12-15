<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmcadastro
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
        Me.pctex1 = New System.Windows.Forms.PictureBox()
        Me.pctex2 = New System.Windows.Forms.PictureBox()
        Me.txtnome = New System.Windows.Forms.TextBox()
        Me.lblnome = New System.Windows.Forms.Label()
        Me.lblidade = New System.Windows.Forms.Label()
        Me.txtidade = New System.Windows.Forms.TextBox()
        Me.btnnovo = New System.Windows.Forms.Button()
        Me.btnexcluir = New System.Windows.Forms.Button()
        Me.btnadicionar = New System.Windows.Forms.Button()
        Me.btnsair = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.rdnex2 = New System.Windows.Forms.RadioButton()
        Me.rdnex1 = New System.Windows.Forms.RadioButton()
        Me.btnlista = New System.Windows.Forms.Button()
        CType(Me.pctex1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pctex2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'pctex1
        '
        Me.pctex1.Image = Global.form1.My.Resources.Resources.ExFemi
        Me.pctex1.Location = New System.Drawing.Point(0, 0)
        Me.pctex1.Name = "pctex1"
        Me.pctex1.Size = New System.Drawing.Size(180, 168)
        Me.pctex1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pctex1.TabIndex = 0
        Me.pctex1.TabStop = False
        '
        'pctex2
        '
        Me.pctex2.Image = Global.form1.My.Resources.Resources.ExMasc
        Me.pctex2.Location = New System.Drawing.Point(414, 0)
        Me.pctex2.Name = "pctex2"
        Me.pctex2.Size = New System.Drawing.Size(180, 168)
        Me.pctex2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pctex2.TabIndex = 1
        Me.pctex2.TabStop = False
        '
        'txtnome
        '
        Me.txtnome.Location = New System.Drawing.Point(198, 226)
        Me.txtnome.Name = "txtnome"
        Me.txtnome.Size = New System.Drawing.Size(222, 20)
        Me.txtnome.TabIndex = 4
        '
        'lblnome
        '
        Me.lblnome.BackColor = System.Drawing.Color.Indigo
        Me.lblnome.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblnome.ForeColor = System.Drawing.Color.White
        Me.lblnome.Location = New System.Drawing.Point(198, 200)
        Me.lblnome.Name = "lblnome"
        Me.lblnome.Size = New System.Drawing.Size(222, 23)
        Me.lblnome.TabIndex = 5
        Me.lblnome.Text = "Nome"
        Me.lblnome.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblidade
        '
        Me.lblidade.BackColor = System.Drawing.Color.Indigo
        Me.lblidade.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblidade.ForeColor = System.Drawing.Color.White
        Me.lblidade.Location = New System.Drawing.Point(198, 272)
        Me.lblidade.Name = "lblidade"
        Me.lblidade.Size = New System.Drawing.Size(222, 23)
        Me.lblidade.TabIndex = 6
        Me.lblidade.Text = "Idade"
        Me.lblidade.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'txtidade
        '
        Me.txtidade.Location = New System.Drawing.Point(198, 298)
        Me.txtidade.Name = "txtidade"
        Me.txtidade.Size = New System.Drawing.Size(222, 20)
        Me.txtidade.TabIndex = 7
        '
        'btnnovo
        '
        Me.btnnovo.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnnovo.Location = New System.Drawing.Point(12, 200)
        Me.btnnovo.Name = "btnnovo"
        Me.btnnovo.Size = New System.Drawing.Size(180, 46)
        Me.btnnovo.TabIndex = 8
        Me.btnnovo.Text = "Novo"
        Me.btnnovo.UseVisualStyleBackColor = True
        '
        'btnexcluir
        '
        Me.btnexcluir.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnexcluir.Location = New System.Drawing.Point(12, 272)
        Me.btnexcluir.Name = "btnexcluir"
        Me.btnexcluir.Size = New System.Drawing.Size(180, 46)
        Me.btnexcluir.TabIndex = 9
        Me.btnexcluir.Text = "Excluir"
        Me.btnexcluir.UseVisualStyleBackColor = True
        '
        'btnadicionar
        '
        Me.btnadicionar.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnadicionar.Location = New System.Drawing.Point(426, 200)
        Me.btnadicionar.Name = "btnadicionar"
        Me.btnadicionar.Size = New System.Drawing.Size(180, 46)
        Me.btnadicionar.TabIndex = 10
        Me.btnadicionar.Text = "Adicionar"
        Me.btnadicionar.UseVisualStyleBackColor = True
        '
        'btnsair
        '
        Me.btnsair.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsair.Location = New System.Drawing.Point(426, 272)
        Me.btnsair.Name = "btnsair"
        Me.btnsair.Size = New System.Drawing.Size(180, 46)
        Me.btnsair.TabIndex = 11
        Me.btnsair.Text = "Sair"
        Me.btnsair.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.BlueViolet
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.rdnex2)
        Me.GroupBox1.Controls.Add(Me.rdnex1)
        Me.GroupBox1.Controls.Add(Me.pctex1)
        Me.GroupBox1.Controls.Add(Me.pctex2)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(594, 168)
        Me.GroupBox1.TabIndex = 12
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "GroupBox1"
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Indigo
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(186, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(222, 23)
        Me.Label1.TabIndex = 13
        Me.Label1.Text = "Crie seu Avatar!"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'rdnex2
        '
        Me.rdnex2.AutoSize = True
        Me.rdnex2.Location = New System.Drawing.Point(394, 77)
        Me.rdnex2.Name = "rdnex2"
        Me.rdnex2.Size = New System.Drawing.Size(14, 13)
        Me.rdnex2.TabIndex = 5
        Me.rdnex2.TabStop = True
        Me.rdnex2.UseVisualStyleBackColor = True
        '
        'rdnex1
        '
        Me.rdnex1.AutoSize = True
        Me.rdnex1.Location = New System.Drawing.Point(186, 77)
        Me.rdnex1.Name = "rdnex1"
        Me.rdnex1.Size = New System.Drawing.Size(14, 13)
        Me.rdnex1.TabIndex = 4
        Me.rdnex1.TabStop = True
        Me.rdnex1.UseVisualStyleBackColor = True
        '
        'btnlista
        '
        Me.btnlista.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnlista.Location = New System.Drawing.Point(215, 335)
        Me.btnlista.Name = "btnlista"
        Me.btnlista.Size = New System.Drawing.Size(180, 46)
        Me.btnlista.TabIndex = 13
        Me.btnlista.Text = "Lista"
        Me.btnlista.UseVisualStyleBackColor = True
        '
        'frmcadastro
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.form1.My.Resources.Resources._9136359d1367bf96a345266859cdf919
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(617, 406)
        Me.Controls.Add(Me.btnlista)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btnsair)
        Me.Controls.Add(Me.btnadicionar)
        Me.Controls.Add(Me.btnexcluir)
        Me.Controls.Add(Me.btnnovo)
        Me.Controls.Add(Me.txtidade)
        Me.Controls.Add(Me.lblidade)
        Me.Controls.Add(Me.lblnome)
        Me.Controls.Add(Me.txtnome)
        Me.DoubleBuffered = True
        Me.Name = "frmcadastro"
        Me.Text = "Cadastro"
        CType(Me.pctex1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pctex2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pctex1 As System.Windows.Forms.PictureBox
    Friend WithEvents pctex2 As System.Windows.Forms.PictureBox
    Friend WithEvents txtnome As System.Windows.Forms.TextBox
    Friend WithEvents lblnome As System.Windows.Forms.Label
    Friend WithEvents lblidade As System.Windows.Forms.Label
    Friend WithEvents txtidade As System.Windows.Forms.TextBox
    Friend WithEvents btnnovo As System.Windows.Forms.Button
    Friend WithEvents btnexcluir As System.Windows.Forms.Button
    Friend WithEvents btnadicionar As System.Windows.Forms.Button
    Friend WithEvents btnsair As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents rdnex2 As System.Windows.Forms.RadioButton
    Friend WithEvents rdnex1 As System.Windows.Forms.RadioButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnlista As System.Windows.Forms.Button
End Class
