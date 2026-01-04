<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CandidateForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CandidateForm))
        btnAdd = New Button()
        btnClear = New Button()
        btnFind = New Button()
        btnUpdate = New Button()
        Label1 = New Label()
        txtCandidateID = New TextBox()
        Label2 = New Label()
        txtFullName = New TextBox()
        Label3 = New Label()
        txtGrade = New TextBox()
        Label4 = New Label()
        txtSection = New TextBox()
        Label5 = New Label()
        txtLRN = New TextBox()
        Label6 = New Label()
        ComboBox1 = New ComboBox()
        btnBack = New Button()
        Label7 = New Label()
        PictureBox1 = New PictureBox()
        btnUpload = New Button()
        btnDelete = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.Transparent
        btnAdd.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnAdd.ForeColor = Color.Black
        btnAdd.Location = New Point(52, 177)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(132, 44)
        btnAdd.TabIndex = 1
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.Transparent
        btnClear.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnClear.ForeColor = Color.Black
        btnClear.Location = New Point(52, 240)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(132, 44)
        btnClear.TabIndex = 2
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnFind
        ' 
        btnFind.BackColor = Color.Transparent
        btnFind.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnFind.ForeColor = Color.Black
        btnFind.Location = New Point(52, 303)
        btnFind.Name = "btnFind"
        btnFind.Size = New Size(132, 44)
        btnFind.TabIndex = 3
        btnFind.Text = "Find"
        btnFind.UseVisualStyleBackColor = False
        ' 
        ' btnUpdate
        ' 
        btnUpdate.BackColor = Color.Transparent
        btnUpdate.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnUpdate.ForeColor = Color.Black
        btnUpdate.Location = New Point(52, 375)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(132, 44)
        btnUpdate.TabIndex = 4
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(305, 183)
        Label1.Name = "Label1"
        Label1.Size = New Size(134, 30)
        Label1.TabIndex = 5
        Label1.Text = "Candidate ID"
        ' 
        ' txtCandidateID
        ' 
        txtCandidateID.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtCandidateID.Location = New Point(445, 184)
        txtCandidateID.Name = "txtCandidateID"
        txtCandidateID.Size = New Size(205, 33)
        txtCandidateID.TabIndex = 6
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(305, 247)
        Label2.Name = "Label2"
        Label2.Size = New Size(101, 30)
        Label2.TabIndex = 7
        Label2.Text = "FullName"
        ' 
        ' txtFullName
        ' 
        txtFullName.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtFullName.Location = New Point(445, 247)
        txtFullName.Name = "txtFullName"
        txtFullName.Size = New Size(205, 33)
        txtFullName.TabIndex = 8
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(322, 317)
        Label3.Name = "Label3"
        Label3.Size = New Size(68, 30)
        Label3.TabIndex = 9
        Label3.Text = "Grade"
        ' 
        ' txtGrade
        ' 
        txtGrade.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtGrade.Location = New Point(445, 318)
        txtGrade.Name = "txtGrade"
        txtGrade.Size = New Size(205, 33)
        txtGrade.TabIndex = 10
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(322, 381)
        Label4.Name = "Label4"
        Label4.Size = New Size(81, 30)
        Label4.TabIndex = 11
        Label4.Text = "Section"
        ' 
        ' txtSection
        ' 
        txtSection.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSection.Location = New Point(445, 386)
        txtSection.Name = "txtSection"
        txtSection.Size = New Size(205, 33)
        txtSection.TabIndex = 12
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(338, 462)
        Label5.Name = "Label5"
        Label5.Size = New Size(52, 30)
        Label5.TabIndex = 13
        Label5.Text = "LRN"
        ' 
        ' txtLRN
        ' 
        txtLRN.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLRN.Location = New Point(445, 459)
        txtLRN.Name = "txtLRN"
        txtLRN.Size = New Size(205, 33)
        txtLRN.TabIndex = 14
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(322, 535)
        Label6.Name = "Label6"
        Label6.Size = New Size(86, 30)
        Label6.TabIndex = 15
        Label6.Text = "Position"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(449, 536)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(201, 33)
        ComboBox1.TabIndex = 16
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.Transparent
        btnBack.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnBack.ForeColor = Color.Black
        btnBack.Location = New Point(52, 573)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(132, 77)
        btnBack.TabIndex = 17
        btnBack.Text = "Back to Dashboard"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(1012, 151)
        Label7.Name = "Label7"
        Label7.Size = New Size(168, 30)
        Label7.TabIndex = 18
        Label7.Text = "Candidate Photo"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BorderStyle = BorderStyle.FixedSingle
        PictureBox1.Location = New Point(989, 194)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(219, 201)
        PictureBox1.TabIndex = 19
        PictureBox1.TabStop = False
        ' 
        ' btnUpload
        ' 
        btnUpload.BackColor = Color.Transparent
        btnUpload.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnUpload.ForeColor = Color.Black
        btnUpload.Location = New Point(1012, 424)
        btnUpload.Name = "btnUpload"
        btnUpload.Size = New Size(182, 44)
        btnUpload.TabIndex = 20
        btnUpload.Text = "Upload Photo"
        btnUpload.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.Transparent
        btnDelete.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnDelete.ForeColor = Color.Black
        btnDelete.Location = New Point(52, 448)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(132, 44)
        btnDelete.TabIndex = 21
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' CandidateForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        ClientSize = New Size(1342, 721)
        Controls.Add(btnDelete)
        Controls.Add(btnUpload)
        Controls.Add(PictureBox1)
        Controls.Add(Label7)
        Controls.Add(btnBack)
        Controls.Add(ComboBox1)
        Controls.Add(Label6)
        Controls.Add(txtLRN)
        Controls.Add(Label5)
        Controls.Add(txtSection)
        Controls.Add(Label4)
        Controls.Add(txtGrade)
        Controls.Add(Label3)
        Controls.Add(txtFullName)
        Controls.Add(Label2)
        Controls.Add(txtCandidateID)
        Controls.Add(Label1)
        Controls.Add(btnUpdate)
        Controls.Add(btnFind)
        Controls.Add(btnClear)
        Controls.Add(btnAdd)
        Name = "CandidateForm"
        Text = "CandidateForm"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnAdd As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnFind As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtCandidateID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtGrade As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtSection As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtLRN As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents btnBack As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnUpload As Button
    Friend WithEvents btnDelete As Button
End Class
