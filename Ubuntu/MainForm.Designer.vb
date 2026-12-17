Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits Form

    Friend WithEvents lblHeading As Label
    Friend WithEvents grpDonation As GroupBox
    Friend WithEvents grpDistribution As GroupBox
    Friend WithEvents lblDonorName As Label
    Friend WithEvents txtDonorName As TextBox
    Friend WithEvents lblDate As Label
    Friend WithEvents dtpDate As DateTimePicker
    Friend WithEvents lblAmount As Label
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents lblReference As Label
    Friend WithEvents txtReference As TextBox
    Friend WithEvents lblWelfare As Label
    Friend WithEvents txtWelfare As TextBox
    Friend WithEvents lblHealth As Label
    Friend WithEvents txtHealth As TextBox
    Friend WithEvents lblEducation As Label
    Friend WithEvents txtEducation As TextBox
    Friend WithEvents btnCompute As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button

    Private Sub InitializeComponent()
        Me.SuspendLayout()
        Me.lblHeading = New Label()
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Text = "Ubuntu pledge system"
        Me.lblHeading.Location = New Point(15, 12)
        Me.lblHeading.Size = New Size(476, 58)
        Me.lblHeading.TabIndex = 0
        Me.lblHeading.Font = New Font("Georgia", 24.0!, FontStyle.Bold)
        Me.lblHeading.TextAlign = ContentAlignment.MiddleCenter
        Me.Controls.Add(Me.lblHeading)

        Me.grpDonation = New GroupBox()
        Me.grpDonation.Name = "grpDonation"
        Me.grpDonation.Text = "Donation details"
        Me.grpDonation.Location = New Point(14, 81)
        Me.grpDonation.Size = New Size(478, 174)
        Me.grpDonation.TabIndex = 1
        Me.Controls.Add(Me.grpDonation)

        Me.grpDistribution = New GroupBox()
        Me.grpDistribution.Name = "grpDistribution"
        Me.grpDistribution.Text = "Donation distribution details"
        Me.grpDistribution.Location = New Point(14, 266)
        Me.grpDistribution.Size = New Size(478, 144)
        Me.grpDistribution.TabIndex = 2
        Me.Controls.Add(Me.grpDistribution)

        Me.lblDonorName = New Label()
        Me.lblDonorName.Name = "lblDonorName"
        Me.lblDonorName.Text = "Donor name"
        Me.lblDonorName.Location = New Point(15, 33)
        Me.lblDonorName.Size = New Size(104, 24)
        Me.lblDonorName.TabIndex = 3
        grpDonation.Controls.Add(Me.lblDonorName)

        Me.txtDonorName = New TextBox()
        Me.txtDonorName.Name = "txtDonorName"
        Me.txtDonorName.Location = New Point(124, 29)
        Me.txtDonorName.Size = New Size(333, 25)
        Me.txtDonorName.TabIndex = 4
        grpDonation.Controls.Add(Me.txtDonorName)

        Me.lblDate = New Label()
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Text = "Date"
        Me.lblDate.Location = New Point(15, 68)
        Me.lblDate.Size = New Size(104, 24)
        Me.lblDate.TabIndex = 5
        grpDonation.Controls.Add(Me.lblDate)

        Me.dtpDate = New DateTimePicker()
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Location = New Point(124, 64)
        Me.dtpDate.Size = New Size(333, 25)
        Me.dtpDate.TabIndex = 6
        grpDonation.Controls.Add(Me.dtpDate)

        Me.lblAmount = New Label()
        Me.lblAmount.Name = "lblAmount"
        Me.lblAmount.Text = "Amount"
        Me.lblAmount.Location = New Point(15, 103)
        Me.lblAmount.Size = New Size(104, 24)
        Me.lblAmount.TabIndex = 7
        grpDonation.Controls.Add(Me.lblAmount)

        Me.txtAmount = New TextBox()
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Location = New Point(124, 99)
        Me.txtAmount.Size = New Size(333, 25)
        Me.txtAmount.TabIndex = 8
        grpDonation.Controls.Add(Me.txtAmount)

        Me.lblReference = New Label()
        Me.lblReference.Name = "lblReference"
        Me.lblReference.Text = "Reference no"
        Me.lblReference.Location = New Point(15, 138)
        Me.lblReference.Size = New Size(104, 24)
        Me.lblReference.TabIndex = 9
        grpDonation.Controls.Add(Me.lblReference)

        Me.txtReference = New TextBox()
        Me.txtReference.Name = "txtReference"
        Me.txtReference.Location = New Point(124, 134)
        Me.txtReference.Size = New Size(333, 25)
        Me.txtReference.TabIndex = 10
        Me.txtReference.ReadOnly = True
        Me.txtReference.TabStop = False
        grpDonation.Controls.Add(Me.txtReference)

        Me.lblWelfare = New Label()
        Me.lblWelfare.Name = "lblWelfare"
        Me.lblWelfare.Text = "Child welfare"
        Me.lblWelfare.Location = New Point(15, 34)
        Me.lblWelfare.Size = New Size(104, 24)
        Me.lblWelfare.TabIndex = 11
        grpDistribution.Controls.Add(Me.lblWelfare)

        Me.txtWelfare = New TextBox()
        Me.txtWelfare.Name = "txtWelfare"
        Me.txtWelfare.Location = New Point(124, 30)
        Me.txtWelfare.Size = New Size(333, 25)
        Me.txtWelfare.TabIndex = 12
        Me.txtWelfare.ReadOnly = True
        Me.txtWelfare.TabStop = False
        grpDistribution.Controls.Add(Me.txtWelfare)

        Me.lblHealth = New Label()
        Me.lblHealth.Name = "lblHealth"
        Me.lblHealth.Text = "Health care"
        Me.lblHealth.Location = New Point(15, 70)
        Me.lblHealth.Size = New Size(104, 24)
        Me.lblHealth.TabIndex = 13
        grpDistribution.Controls.Add(Me.lblHealth)

        Me.txtHealth = New TextBox()
        Me.txtHealth.Name = "txtHealth"
        Me.txtHealth.Location = New Point(124, 66)
        Me.txtHealth.Size = New Size(333, 25)
        Me.txtHealth.TabIndex = 14
        Me.txtHealth.ReadOnly = True
        Me.txtHealth.TabStop = False
        grpDistribution.Controls.Add(Me.txtHealth)

        Me.lblEducation = New Label()
        Me.lblEducation.Name = "lblEducation"
        Me.lblEducation.Text = "Education"
        Me.lblEducation.Location = New Point(15, 106)
        Me.lblEducation.Size = New Size(104, 24)
        Me.lblEducation.TabIndex = 15
        grpDistribution.Controls.Add(Me.lblEducation)

        Me.txtEducation = New TextBox()
        Me.txtEducation.Name = "txtEducation"
        Me.txtEducation.Location = New Point(124, 102)
        Me.txtEducation.Size = New Size(333, 25)
        Me.txtEducation.TabIndex = 16
        Me.txtEducation.ReadOnly = True
        Me.txtEducation.TabStop = False
        grpDistribution.Controls.Add(Me.txtEducation)

        Me.btnCompute = New Button()
        Me.btnCompute.Name = "btnCompute"
        Me.btnCompute.Text = "Compute"
        Me.btnCompute.Location = New Point(26, 425)
        Me.btnCompute.Size = New Size(121, 31)
        Me.btnCompute.TabIndex = 17
        Me.Controls.Add(Me.btnCompute)

        Me.btnClear = New Button()
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Text = "Clear"
        Me.btnClear.Location = New Point(188, 425)
        Me.btnClear.Size = New Size(121, 31)
        Me.btnClear.TabIndex = 18
        Me.Controls.Add(Me.btnClear)

        Me.btnExit = New Button()
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Text = "Exit"
        Me.btnExit.Location = New Point(350, 425)
        Me.btnExit.Size = New Size(121, 31)
        Me.btnExit.TabIndex = 19
        Me.Controls.Add(Me.btnExit)

        Me.AutoScaleMode = AutoScaleMode.Font
        Me.ClientSize = New Size(506, 474)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "[INSERT EXAM NUMBER]"
        Me.AcceptButton = Me.btnCompute
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub
End Class