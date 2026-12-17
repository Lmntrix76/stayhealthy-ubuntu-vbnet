Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits Form

    Friend WithEvents lblHeading As Label
    Friend WithEvents lblDistance As Label
    Friend WithEvents nudDistance As NumericUpDown
    Friend WithEvents lblTime As Label
    Friend WithEvents txtTime As TextBox
    Friend WithEvents lblPace As Label
    Friend WithEvents txtPace As TextBox
    Friend WithEvents lblTotalTime As Label
    Friend WithEvents txtTotalTime As TextBox
    Friend WithEvents lblTotalDistance As Label
    Friend WithEvents txtTotalDistance As TextBox
    Friend WithEvents lblSpeed As Label
    Friend WithEvents txtSpeed As TextBox
    Friend WithEvents btnCalculate As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button

    Private Sub InitializeComponent()
        Me.SuspendLayout()
        Me.lblHeading = New Label()
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Text = "Stay healthy"
        Me.lblHeading.Location = New Point(15, 12)
        Me.lblHeading.Size = New Size(350, 58)
        Me.lblHeading.TabIndex = 0
        Me.lblHeading.Font = New Font("Segoe UI", 30.0!, FontStyle.Regular)
        Me.lblHeading.TextAlign = ContentAlignment.MiddleCenter
        Me.Controls.Add(Me.lblHeading)

        Me.lblDistance = New Label()
        Me.lblDistance.Name = "lblDistance"
        Me.lblDistance.Text = "Distance (km)"
        Me.lblDistance.Location = New Point(27, 92)
        Me.lblDistance.Size = New Size(120, 24)
        Me.lblDistance.TabIndex = 1
        Me.Controls.Add(Me.lblDistance)

        Me.nudDistance = New NumericUpDown()
        Me.nudDistance.Name = "nudDistance"
        Me.nudDistance.Location = New Point(151, 88)
        Me.nudDistance.Size = New Size(186, 25)
        Me.nudDistance.TabIndex = 2
        Me.nudDistance.Maximum = 100000D
        Me.Controls.Add(Me.nudDistance)

        Me.lblTime = New Label()
        Me.lblTime.Name = "lblTime"
        Me.lblTime.Text = "Time (min)"
        Me.lblTime.Location = New Point(27, 129)
        Me.lblTime.Size = New Size(120, 24)
        Me.lblTime.TabIndex = 3
        Me.Controls.Add(Me.lblTime)

        Me.txtTime = New TextBox()
        Me.txtTime.Name = "txtTime"
        Me.txtTime.Location = New Point(151, 125)
        Me.txtTime.Size = New Size(186, 25)
        Me.txtTime.TabIndex = 4
        Me.Controls.Add(Me.txtTime)

        Me.lblPace = New Label()
        Me.lblPace.Name = "lblPace"
        Me.lblPace.Text = "Pace"
        Me.lblPace.Location = New Point(27, 188)
        Me.lblPace.Size = New Size(120, 24)
        Me.lblPace.TabIndex = 5
        Me.Controls.Add(Me.lblPace)

        Me.txtPace = New TextBox()
        Me.txtPace.Name = "txtPace"
        Me.txtPace.Location = New Point(151, 184)
        Me.txtPace.Size = New Size(186, 25)
        Me.txtPace.TabIndex = 6
        Me.txtPace.ReadOnly = True
        Me.txtPace.TabStop = False
        Me.Controls.Add(Me.txtPace)

        Me.lblTotalTime = New Label()
        Me.lblTotalTime.Name = "lblTotalTime"
        Me.lblTotalTime.Text = "Total time"
        Me.lblTotalTime.Location = New Point(27, 224)
        Me.lblTotalTime.Size = New Size(120, 24)
        Me.lblTotalTime.TabIndex = 7
        Me.Controls.Add(Me.lblTotalTime)

        Me.txtTotalTime = New TextBox()
        Me.txtTotalTime.Name = "txtTotalTime"
        Me.txtTotalTime.Location = New Point(151, 220)
        Me.txtTotalTime.Size = New Size(186, 25)
        Me.txtTotalTime.TabIndex = 8
        Me.txtTotalTime.ReadOnly = True
        Me.txtTotalTime.TabStop = False
        Me.Controls.Add(Me.txtTotalTime)

        Me.lblTotalDistance = New Label()
        Me.lblTotalDistance.Name = "lblTotalDistance"
        Me.lblTotalDistance.Text = "Total distance"
        Me.lblTotalDistance.Location = New Point(27, 260)
        Me.lblTotalDistance.Size = New Size(120, 24)
        Me.lblTotalDistance.TabIndex = 9
        Me.Controls.Add(Me.lblTotalDistance)

        Me.txtTotalDistance = New TextBox()
        Me.txtTotalDistance.Name = "txtTotalDistance"
        Me.txtTotalDistance.Location = New Point(151, 256)
        Me.txtTotalDistance.Size = New Size(186, 25)
        Me.txtTotalDistance.TabIndex = 10
        Me.txtTotalDistance.ReadOnly = True
        Me.txtTotalDistance.TabStop = False
        Me.Controls.Add(Me.txtTotalDistance)

        Me.lblSpeed = New Label()
        Me.lblSpeed.Name = "lblSpeed"
        Me.lblSpeed.Text = "Speed"
        Me.lblSpeed.Location = New Point(27, 296)
        Me.lblSpeed.Size = New Size(120, 24)
        Me.lblSpeed.TabIndex = 11
        Me.Controls.Add(Me.lblSpeed)

        Me.txtSpeed = New TextBox()
        Me.txtSpeed.Name = "txtSpeed"
        Me.txtSpeed.Location = New Point(151, 292)
        Me.txtSpeed.Size = New Size(186, 25)
        Me.txtSpeed.TabIndex = 12
        Me.txtSpeed.ReadOnly = True
        Me.txtSpeed.TabStop = False
        Me.Controls.Add(Me.txtSpeed)

        Me.btnCalculate = New Button()
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Text = "Calculate"
        Me.btnCalculate.Location = New Point(151, 339)
        Me.btnCalculate.Size = New Size(186, 31)
        Me.btnCalculate.TabIndex = 13
        Me.Controls.Add(Me.btnCalculate)

        Me.btnClear = New Button()
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Text = "Clear"
        Me.btnClear.Location = New Point(151, 377)
        Me.btnClear.Size = New Size(186, 31)
        Me.btnClear.TabIndex = 14
        Me.Controls.Add(Me.btnClear)

        Me.btnExit = New Button()
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Text = "Exit"
        Me.btnExit.Location = New Point(151, 415)
        Me.btnExit.Size = New Size(186, 31)
        Me.btnExit.TabIndex = 15
        Me.Controls.Add(Me.btnExit)

        Me.AutoScaleMode = AutoScaleMode.Font
        Me.ClientSize = New Size(377, 460)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "[INSERT EXAM NUMBER]"
        Me.AcceptButton = Me.btnCalculate
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub
End Class