<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class VotingForm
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
        btnAddVoter = New Button()
        btnEditVoter = New Button()
        btnDelete = New Button()
        btnClear = New Button()
        btnBack = New Button()
        Label1 = New Label()
        Label2 = New Label()
        txtLRN = New TextBox()
        Label3 = New Label()
        txtLastName = New TextBox()
        Label4 = New Label()
        txtFirstName = New TextBox()
        Label5 = New Label()
        txtMI = New TextBox()
        Label6 = New Label()
        ComboBox1 = New ComboBox()
        Label7 = New Label()
        ComboBox2 = New ComboBox()
        Label8 = New Label()
        ComboBox3 = New ComboBox()
        DataGridView1 = New DataGridView()
        LRN = New DataGridViewTextBoxColumn()
        LASTNAME = New DataGridViewTextBoxColumn()
        FIRSTNAME = New DataGridViewTextBoxColumn()
        MIDDLEINITIAL = New DataGridViewTextBoxColumn()
        TRACK = New DataGridViewTextBoxColumn()
        STRAND = New DataGridViewTextBoxColumn()
        STATUS = New DataGridViewTextBoxColumn()
        btnSave = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnAddVoter
        ' 
        btnAddVoter.BackColor = Color.Transparent
        btnAddVoter.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnAddVoter.ForeColor = Color.Black
        btnAddVoter.Location = New Point(51, 174)
        btnAddVoter.Name = "btnAddVoter"
        btnAddVoter.Size = New Size(132, 43)
        btnAddVoter.TabIndex = 0
        btnAddVoter.Text = "Add Voter"
        btnAddVoter.UseVisualStyleBackColor = False
        ' 
        ' btnEditVoter
        ' 
        btnEditVoter.BackColor = Color.Transparent
        btnEditVoter.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnEditVoter.ForeColor = Color.Black
        btnEditVoter.Location = New Point(51, 236)
        btnEditVoter.Name = "btnEditVoter"
        btnEditVoter.Size = New Size(132, 43)
        btnEditVoter.TabIndex = 1
        btnEditVoter.Text = "Edit Voter"
        btnEditVoter.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.Transparent
        btnDelete.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnDelete.ForeColor = Color.Black
        btnDelete.Location = New Point(51, 363)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(132, 43)
        btnDelete.TabIndex = 2
        btnDelete.Text = "Delete Voter"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.Transparent
        btnClear.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnClear.ForeColor = Color.Black
        btnClear.Location = New Point(51, 434)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(132, 43)
        btnClear.TabIndex = 3
        btnClear.Text = "Clear Form"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.Transparent
        btnBack.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnBack.ForeColor = Color.Black
        btnBack.Location = New Point(51, 512)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(132, 77)
        btnBack.TabIndex = 4
        btnBack.Text = "Back to Dashboard"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 15.75F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(312, 148)
        Label1.Name = "Label1"
        Label1.Size = New Size(229, 30)
        Label1.TabIndex = 5
        Label1.Text = "VOTER INFORMATION"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(396, 210)
        Label2.Name = "Label2"
        Label2.Size = New Size(46, 25)
        Label2.TabIndex = 6
        Label2.Text = "LRN"
        ' 
        ' txtLRN
        ' 
        txtLRN.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLRN.Location = New Point(448, 210)
        txtLRN.Name = "txtLRN"
        txtLRN.Size = New Size(260, 27)
        txtLRN.TabIndex = 7
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(330, 245)
        Label3.Name = "Label3"
        Label3.Size = New Size(112, 25)
        Label3.TabIndex = 8
        Label3.Text = "LAST NAME"
        ' 
        ' txtLastName
        ' 
        txtLastName.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLastName.Location = New Point(448, 243)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(260, 27)
        txtLastName.TabIndex = 9
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(327, 281)
        Label4.Name = "Label4"
        Label4.Size = New Size(115, 25)
        Label4.TabIndex = 10
        Label4.Text = "FIRST NAME"
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtFirstName.Location = New Point(448, 281)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(260, 27)
        txtFirstName.TabIndex = 11
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(298, 318)
        Label5.Name = "Label5"
        Label5.Size = New Size(144, 25)
        Label5.TabIndex = 12
        Label5.Text = "MIDDLE INITIAL"
        ' 
        ' txtMI
        ' 
        txtMI.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtMI.Location = New Point(448, 325)
        txtMI.Name = "txtMI"
        txtMI.Size = New Size(260, 27)
        txtMI.TabIndex = 13
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(341, 372)
        Label6.Name = "Label6"
        Label6.Size = New Size(68, 25)
        Label6.TabIndex = 14
        Label6.Text = "TRACK"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(448, 373)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(260, 28)
        ComboBox1.TabIndex = 15
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(341, 418)
        Label7.Name = "Label7"
        Label7.Size = New Size(82, 25)
        Label7.TabIndex = 16
        Label7.Text = "STRAND"
        ' 
        ' ComboBox2
        ' 
        ComboBox2.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ComboBox2.FormattingEnabled = True
        ComboBox2.Location = New Point(448, 418)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(260, 28)
        ComboBox2.TabIndex = 17
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(341, 465)
        Label8.Name = "Label8"
        Label8.Size = New Size(75, 25)
        Label8.TabIndex = 18
        Label8.Text = "STATUS"
        ' 
        ' ComboBox3
        ' 
        ComboBox3.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ComboBox3.FormattingEnabled = True
        ComboBox3.Location = New Point(448, 466)
        ComboBox3.Name = "ComboBox3"
        ComboBox3.Size = New Size(260, 28)
        ComboBox3.TabIndex = 19
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {LRN, LASTNAME, FIRSTNAME, MIDDLEINITIAL, TRACK, STRAND, STATUS})
        DataGridView1.Location = New Point(467, 500)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(741, 194)
        DataGridView1.TabIndex = 20
        ' 
        ' LRN
        ' 
        LRN.HeaderText = "LRN"
        LRN.Name = "LRN"
        ' 
        ' LASTNAME
        ' 
        LASTNAME.HeaderText = "LASTNAME"
        LASTNAME.Name = "LASTNAME"
        ' 
        ' FIRSTNAME
        ' 
        FIRSTNAME.HeaderText = "FIRSTNAME"
        FIRSTNAME.Name = "FIRSTNAME"
        ' 
        ' MIDDLEINITIAL
        ' 
        MIDDLEINITIAL.HeaderText = "MIDDLEINITIAL"
        MIDDLEINITIAL.Name = "MIDDLEINITIAL"
        ' 
        ' TRACK
        ' 
        TRACK.HeaderText = "TRACK"
        TRACK.Name = "TRACK"
        ' 
        ' STRAND
        ' 
        STRAND.HeaderText = "STRAND"
        STRAND.Name = "STRAND"
        ' 
        ' STATUS
        ' 
        STATUS.HeaderText = "STATUS"
        STATUS.Name = "STATUS"
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.Transparent
        btnSave.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSave.ForeColor = Color.Black
        btnSave.Location = New Point(51, 300)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(132, 43)
        btnSave.TabIndex = 21
        btnSave.Text = "SAVE"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' VotingForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources._3800bf33_f7b0_4df1_90b2_bff504c3dfc8
        ClientSize = New Size(1343, 718)
        Controls.Add(btnSave)
        Controls.Add(DataGridView1)
        Controls.Add(ComboBox3)
        Controls.Add(Label8)
        Controls.Add(ComboBox2)
        Controls.Add(Label7)
        Controls.Add(ComboBox1)
        Controls.Add(Label6)
        Controls.Add(txtMI)
        Controls.Add(Label5)
        Controls.Add(txtFirstName)
        Controls.Add(Label4)
        Controls.Add(txtLastName)
        Controls.Add(Label3)
        Controls.Add(txtLRN)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnBack)
        Controls.Add(btnClear)
        Controls.Add(btnDelete)
        Controls.Add(btnEditVoter)
        Controls.Add(btnAddVoter)
        Name = "VotingForm"
        Text = "VotingForm"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnAddVoter As Button
    Friend WithEvents btnEditVoter As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtLRN As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtMI As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents Label8 As Label
    Friend WithEvents ComboBox3 As ComboBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents LRN As DataGridViewTextBoxColumn
    Friend WithEvents LASTNAME As DataGridViewTextBoxColumn
    Friend WithEvents FIRSTNAME As DataGridViewTextBoxColumn
    Friend WithEvents MIDDLEINITIAL As DataGridViewTextBoxColumn
    Friend WithEvents TRACK As DataGridViewTextBoxColumn
    Friend WithEvents STRAND As DataGridViewTextBoxColumn
    Friend WithEvents STATUS As DataGridViewTextBoxColumn
    Friend WithEvents btnSave As Button
End Class
