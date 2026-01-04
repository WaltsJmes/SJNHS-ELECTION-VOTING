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
        DataGridView1 = New DataGridView()
        CandidateID = New DataGridViewTextBoxColumn()
        FullName = New DataGridViewTextBoxColumn()
        Grade = New DataGridViewTextBoxColumn()
        Section = New DataGridViewTextBoxColumn()
        LRN = New DataGridViewTextBoxColumn()
        Position = New DataGridViewTextBoxColumn()
        PictureBox1 = New PictureBox()
        btnBack = New Button()
        TextBox1 = New TextBox()
        Label1 = New Label()
        btnClear = New Button()
        btnVote = New Button()
        btnSearch = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {CandidateID, FullName, Grade, Section, LRN, Position})
        DataGridView1.Location = New Point(346, 175)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(642, 409)
        DataGridView1.TabIndex = 0
        ' 
        ' CandidateID
        ' 
        CandidateID.HeaderText = "CandidateID"
        CandidateID.Name = "CandidateID"
        ' 
        ' FullName
        ' 
        FullName.HeaderText = "FullName"
        FullName.Name = "FullName"
        ' 
        ' Grade
        ' 
        Grade.HeaderText = "Grade"
        Grade.Name = "Grade"
        ' 
        ' Section
        ' 
        Section.HeaderText = "Section"
        Section.Name = "Section"
        ' 
        ' LRN
        ' 
        LRN.HeaderText = "LRN"
        LRN.Name = "LRN"
        ' 
        ' Position
        ' 
        Position.HeaderText = "Position"
        Position.Name = "Position"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Location = New Point(1010, 175)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(268, 223)
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.Transparent
        btnBack.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnBack.ForeColor = Color.Black
        btnBack.Location = New Point(59, 598)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(132, 77)
        btnBack.TabIndex = 18
        btnBack.Text = "Back to Dashboard"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox1.Location = New Point(730, 640)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(182, 35)
        TextBox1.TabIndex = 19
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(711, 598)
        Label1.Name = "Label1"
        Label1.Size = New Size(231, 30)
        Label1.TabIndex = 20
        Label1.Text = "Search Candidate LRN"
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.Transparent
        btnClear.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnClear.ForeColor = Color.Black
        btnClear.Location = New Point(59, 389)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(132, 44)
        btnClear.TabIndex = 21
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnVote
        ' 
        btnVote.BackColor = Color.Transparent
        btnVote.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnVote.ForeColor = Color.Black
        btnVote.Location = New Point(59, 286)
        btnVote.Name = "btnVote"
        btnVote.Size = New Size(132, 44)
        btnVote.TabIndex = 22
        btnVote.Text = "Vote"
        btnVote.UseVisualStyleBackColor = False
        ' 
        ' btnSearch
        ' 
        btnSearch.BackColor = Color.Transparent
        btnSearch.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSearch.ForeColor = Color.Black
        btnSearch.Location = New Point(59, 184)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(132, 44)
        btnSearch.TabIndex = 23
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = False
        ' 
        ' VotingForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.b65b8e8a_e0c5_429c_8ed6_96a99fd41ebb
        ClientSize = New Size(1337, 718)
        Controls.Add(btnSearch)
        Controls.Add(btnVote)
        Controls.Add(btnClear)
        Controls.Add(Label1)
        Controls.Add(TextBox1)
        Controls.Add(btnBack)
        Controls.Add(PictureBox1)
        Controls.Add(DataGridView1)
        Name = "VotingForm"
        Text = "VotingForm"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnBack As Button
    Friend WithEvents CandidateID As DataGridViewTextBoxColumn
    Friend WithEvents FullName As DataGridViewTextBoxColumn
    Friend WithEvents Grade As DataGridViewTextBoxColumn
    Friend WithEvents Section As DataGridViewTextBoxColumn
    Friend WithEvents LRN As DataGridViewTextBoxColumn
    Friend WithEvents Position As DataGridViewTextBoxColumn
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnClear As Button
    Friend WithEvents btnVote As Button
    Friend WithEvents btnSearch As Button
End Class
