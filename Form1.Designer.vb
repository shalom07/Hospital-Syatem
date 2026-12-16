<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblFName = New Label()
        lblMiddleName = New Label()
        lblAge = New Label()
        lblGender = New Label()
        txtFirstName = New TextBox()
        txtMiddleName = New TextBox()
        txtAge = New TextBox()
        txtPhoneNumber = New Label()
        txtPhone = New TextBox()
        GroupBox1 = New GroupBox()
        rbFemale = New RadioButton()
        rbMale = New RadioButton()
        txtLastName = New TextBox()
        lblLastName = New Label()
        GroupBox2 = New GroupBox()
        txtCounty = New TextBox()
        txtSubCounty = New TextBox()
        lblSubCounty = New Label()
        lblCounty = New Label()
        GroupBox3 = New GroupBox()
        chkVomiting = New CheckBox()
        chkStomachache = New CheckBox()
        chkHeadache = New CheckBox()
        chkSwell = New CheckBox()
        chkPainfulNipples = New CheckBox()
        chkLamp = New CheckBox()
        btnDiagnose = New Button()
        txtReport = New TextBox()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox3.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblFName
        ' 
        lblFName.AutoSize = True
        lblFName.Location = New Point(15, 27)
        lblFName.Name = "lblFName"
        lblFName.Size = New Size(92, 25)
        lblFName.TabIndex = 0
        lblFName.Text = "FirstName"
        ' 
        ' lblMiddleName
        ' 
        lblMiddleName.AutoSize = True
        lblMiddleName.Location = New Point(15, 74)
        lblMiddleName.Name = "lblMiddleName"
        lblMiddleName.Size = New Size(114, 25)
        lblMiddleName.TabIndex = 1
        lblMiddleName.Text = "MiddleName"
        ' 
        ' lblAge
        ' 
        lblAge.AutoSize = True
        lblAge.Location = New Point(16, 167)
        lblAge.Name = "lblAge"
        lblAge.Size = New Size(44, 25)
        lblAge.TabIndex = 3
        lblAge.Text = "Age"
        ' 
        ' lblGender
        ' 
        lblGender.AutoSize = True
        lblGender.Location = New Point(15, 204)
        lblGender.Name = "lblGender"
        lblGender.Size = New Size(69, 25)
        lblGender.TabIndex = 4
        lblGender.Text = "Gender"
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(216, 21)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(196, 31)
        txtFirstName.TabIndex = 5
        ' 
        ' txtMiddleName
        ' 
        txtMiddleName.Location = New Point(216, 68)
        txtMiddleName.Name = "txtMiddleName"
        txtMiddleName.Size = New Size(196, 31)
        txtMiddleName.TabIndex = 6
        ' 
        ' txtAge
        ' 
        txtAge.Location = New Point(216, 152)
        txtAge.Name = "txtAge"
        txtAge.Size = New Size(196, 31)
        txtAge.TabIndex = 8
        ' 
        ' txtPhoneNumber
        ' 
        txtPhoneNumber.AutoSize = True
        txtPhoneNumber.Location = New Point(15, 150)
        txtPhoneNumber.Name = "txtPhoneNumber"
        txtPhoneNumber.Size = New Size(127, 25)
        txtPhoneNumber.TabIndex = 10
        txtPhoneNumber.Text = "PhoneNumber"
        ' 
        ' txtPhone
        ' 
        txtPhone.Location = New Point(216, 144)
        txtPhone.Name = "txtPhone"
        txtPhone.Size = New Size(196, 31)
        txtPhone.TabIndex = 11
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(rbFemale)
        GroupBox1.Controls.Add(rbMale)
        GroupBox1.Controls.Add(txtLastName)
        GroupBox1.Controls.Add(lblLastName)
        GroupBox1.Controls.Add(lblFName)
        GroupBox1.Controls.Add(lblMiddleName)
        GroupBox1.Controls.Add(txtAge)
        GroupBox1.Controls.Add(lblGender)
        GroupBox1.Controls.Add(txtFirstName)
        GroupBox1.Controls.Add(txtMiddleName)
        GroupBox1.Controls.Add(lblAge)
        GroupBox1.Location = New Point(12, 12)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(465, 253)
        GroupBox1.TabIndex = 12
        GroupBox1.TabStop = False
        GroupBox1.Text = "Patient Details"
        ' 
        ' rbFemale
        ' 
        rbFemale.AutoSize = True
        rbFemale.Location = New Point(342, 204)
        rbFemale.Name = "rbFemale"
        rbFemale.Size = New Size(93, 29)
        rbFemale.TabIndex = 10
        rbFemale.TabStop = True
        rbFemale.Text = "Female"
        rbFemale.UseVisualStyleBackColor = True
        ' 
        ' rbMale
        ' 
        rbMale.AutoSize = True
        rbMale.Location = New Point(201, 200)
        rbMale.Name = "rbMale"
        rbMale.Size = New Size(75, 29)
        rbMale.TabIndex = 9
        rbMale.TabStop = True
        rbMale.Text = "Male"
        rbMale.UseVisualStyleBackColor = True
        ' 
        ' txtLastName
        ' 
        txtLastName.Location = New Point(216, 115)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(196, 31)
        txtLastName.TabIndex = 8
        ' 
        ' lblLastName
        ' 
        lblLastName.AutoSize = True
        lblLastName.Location = New Point(18, 121)
        lblLastName.Name = "lblLastName"
        lblLastName.Size = New Size(90, 25)
        lblLastName.TabIndex = 7
        lblLastName.Text = "LastName"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(txtCounty)
        GroupBox2.Controls.Add(txtSubCounty)
        GroupBox2.Controls.Add(lblSubCounty)
        GroupBox2.Controls.Add(txtPhone)
        GroupBox2.Controls.Add(txtPhoneNumber)
        GroupBox2.Controls.Add(lblCounty)
        GroupBox2.Location = New Point(502, 12)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(465, 255)
        GroupBox2.TabIndex = 13
        GroupBox2.TabStop = False
        GroupBox2.Text = "Contact"
        ' 
        ' txtCounty
        ' 
        txtCounty.Location = New Point(216, 30)
        txtCounty.Name = "txtCounty"
        txtCounty.Size = New Size(196, 31)
        txtCounty.TabIndex = 13
        ' 
        ' txtSubCounty
        ' 
        txtSubCounty.Location = New Point(216, 90)
        txtSubCounty.Name = "txtSubCounty"
        txtSubCounty.Size = New Size(196, 31)
        txtSubCounty.TabIndex = 12
        ' 
        ' lblSubCounty
        ' 
        lblSubCounty.AutoSize = True
        lblSubCounty.Location = New Point(16, 96)
        lblSubCounty.Name = "lblSubCounty"
        lblSubCounty.Size = New Size(100, 25)
        lblSubCounty.TabIndex = 1
        lblSubCounty.Text = "SubCounty"
        ' 
        ' lblCounty
        ' 
        lblCounty.AutoSize = True
        lblCounty.Location = New Point(15, 36)
        lblCounty.Name = "lblCounty"
        lblCounty.Size = New Size(69, 25)
        lblCounty.TabIndex = 0
        lblCounty.Text = "County"
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(chkVomiting)
        GroupBox3.Controls.Add(chkStomachache)
        GroupBox3.Controls.Add(chkHeadache)
        GroupBox3.Controls.Add(chkSwell)
        GroupBox3.Controls.Add(chkPainfulNipples)
        GroupBox3.Controls.Add(chkLamp)
        GroupBox3.Location = New Point(30, 333)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(300, 325)
        GroupBox3.TabIndex = 14
        GroupBox3.TabStop = False
        GroupBox3.Text = "Symptoms"
        ' 
        ' chkVomiting
        ' 
        chkVomiting.AutoSize = True
        chkVomiting.Location = New Point(69, 281)
        chkVomiting.Name = "chkVomiting"
        chkVomiting.Size = New Size(110, 29)
        chkVomiting.TabIndex = 5
        chkVomiting.Text = "Vomiting"
        chkVomiting.UseVisualStyleBackColor = True
        ' 
        ' chkStomachache
        ' 
        chkStomachache.AutoSize = True
        chkStomachache.Location = New Point(69, 228)
        chkStomachache.Name = "chkStomachache"
        chkStomachache.Size = New Size(143, 29)
        chkStomachache.TabIndex = 4
        chkStomachache.Text = "Stomachache"
        chkStomachache.UseVisualStyleBackColor = True
        ' 
        ' chkHeadache
        ' 
        chkHeadache.AutoSize = True
        chkHeadache.Location = New Point(69, 175)
        chkHeadache.Name = "chkHeadache"
        chkHeadache.Size = New Size(116, 29)
        chkHeadache.TabIndex = 3
        chkHeadache.Text = "Headache"
        chkHeadache.UseVisualStyleBackColor = True
        ' 
        ' chkSwell
        ' 
        chkSwell.AutoSize = True
        chkSwell.Location = New Point(69, 122)
        chkSwell.Name = "chkSwell"
        chkSwell.Size = New Size(156, 29)
        chkSwell.TabIndex = 2
        chkSwell.Text = "Swelling Breast"
        chkSwell.UseVisualStyleBackColor = True
        ' 
        ' chkPainfulNipples
        ' 
        chkPainfulNipples.AutoSize = True
        chkPainfulNipples.Location = New Point(69, 75)
        chkPainfulNipples.Name = "chkPainfulNipples"
        chkPainfulNipples.Size = New Size(155, 29)
        chkPainfulNipples.TabIndex = 1
        chkPainfulNipples.Text = "Painful Nipples"
        chkPainfulNipples.UseVisualStyleBackColor = True
        ' 
        ' chkLamp
        ' 
        chkLamp.AutoSize = True
        chkLamp.Location = New Point(69, 30)
        chkLamp.Name = "chkLamp"
        chkLamp.Size = New Size(185, 29)
        chkLamp.TabIndex = 0
        chkLamp.Text = "Lamp in the breast"
        chkLamp.UseVisualStyleBackColor = True
        ' 
        ' btnDiagnose
        ' 
        btnDiagnose.BackColor = Color.OrangeRed
        btnDiagnose.Location = New Point(417, 342)
        btnDiagnose.Name = "btnDiagnose"
        btnDiagnose.Size = New Size(112, 40)
        btnDiagnose.TabIndex = 15
        btnDiagnose.Text = "Diagnose"
        btnDiagnose.UseVisualStyleBackColor = False
        ' 
        ' txtReport
        ' 
        txtReport.Location = New Point(571, 273)
        txtReport.Multiline = True
        txtReport.Name = "txtReport"
        txtReport.ReadOnly = True
        txtReport.ScrollBars = ScrollBars.Vertical
        txtReport.Size = New Size(506, 423)
        txtReport.TabIndex = 16
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.LightCoral
        ClientSize = New Size(1298, 708)
        Controls.Add(txtReport)
        Controls.Add(btnDiagnose)
        Controls.Add(GroupBox3)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Name = "Form1"
        Text = "BREAST CANCER DIAGNOSTIC SYSTEM"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblFName As Label
    Friend WithEvents lblMiddleName As Label
    Friend WithEvents lblAge As Label
    Friend WithEvents lblGender As Label
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtMiddleName As TextBox
    Friend WithEvents txtAge As TextBox
    Friend WithEvents txtPhoneNumber As Label
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents lblLastName As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lblSubCounty As Label
    Friend WithEvents lblCounty As Label
    Friend WithEvents txtCounty As TextBox
    Friend WithEvents txtSubCounty As TextBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents chkPainfulNipples As CheckBox
    Friend WithEvents chkLamp As CheckBox
    Friend WithEvents chkVomiting As CheckBox
    Friend WithEvents chkStomachache As CheckBox
    Friend WithEvents chkHeadache As CheckBox
    Friend WithEvents chkSwell As CheckBox
    Friend WithEvents btnDiagnose As Button
    Friend WithEvents txtReport As TextBox
    Friend WithEvents rbFemale As RadioButton
    Friend WithEvents rbMale As RadioButton

End Class
