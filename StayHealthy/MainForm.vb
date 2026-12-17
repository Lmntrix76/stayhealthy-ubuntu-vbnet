' Examination Number: [INSERT EXAM NUMBER]
Imports System.Windows.Forms

Public Class MainForm
    Private decDistance As Decimal
    Private decTime As Decimal
    Private decPace As Decimal
    Private decTotalTime As Decimal
    Private decTotalDistance As Decimal
    Private decSpeed As Decimal

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        If txtTime.Text.Trim() = "" Then
            MsgBox("Provide time in minutes", vbCritical, "enter time")
            txtTime.Focus()
            Exit Sub
        End If
        If Not Decimal.TryParse(txtTime.Text, decTime) Then
            MsgBox("Please enter a numeric value", vbInformation, "Invalid input")
            txtTime.Clear()
            txtTime.Focus()
            Exit Sub
        End If

        decDistance = nudDistance.Value
        If decDistance = 0 Then
            MsgBox("Enter a distance greater than zero.", vbExclamation, "Distance")
            nudDistance.Focus()
            Exit Sub
        End If

        decPace = Math.Round(decTime / decDistance, 0)
        If decPace <= 0 Then
            MsgBox("Enter a positive time that gives a pace of at least one after rounding.", vbExclamation, "Time")
            txtTime.Focus()
            Exit Sub
        End If
        decTotalTime = decPace * decDistance
        decTotalDistance = decTotalTime / decPace
        decSpeed = Math.Round(60D / decPace, 0)

        txtPace.Text = decPace.ToString()
        txtTotalTime.Text = decTotalTime.ToString()
        txtTotalDistance.Text = decTotalDistance.ToString()
        txtSpeed.Text = decSpeed.ToString()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        nudDistance.Value = 0
        txtTime.Clear()
        txtPace.Clear()
        txtTotalTime.Clear()
        txtTotalDistance.Clear()
        txtSpeed.Clear()
        nudDistance.Focus()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class