' Examination Number: [INSERT EXAM NUMBER]
Imports System.Globalization
Imports System.Windows.Forms

Public Class MainForm
    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        Dim strName As String = txtDonorName.Text.Trim()
        Dim datDonation As Date = dtpDate.Value
        Dim decAmount As Decimal

        If strName.Length < 3 Then
            MsgBox("Enter at least three characters for the donor name.", vbExclamation, "Donor name")
            txtDonorName.Focus()
            Exit Sub
        End If
        If Not Decimal.TryParse(txtAmount.Text, decAmount) OrElse decAmount < 0 Then
            MsgBox("Enter a valid donation amount.", vbExclamation, "Amount")
            txtAmount.Focus()
            Exit Sub
        End If

        Dim strDate As String = datDonation.ToString("M/d/yyyy h:mm:ss tt", CultureInfo.InvariantCulture)
        txtReference.Text = strName.Substring(0, 3) & strDate & "/" & strName.Substring(3)

        txtWelfare.Text = RandAmount(decAmount * 0.3D)
        txtHealth.Text = RandAmount(decAmount * 0.4D)
        txtEducation.Text = RandAmount(decAmount * 0.3D)
    End Sub

    Private Function RandAmount(decValue As Decimal) As String
        Return "R" & decValue.ToString("N2", CultureInfo.InvariantCulture)
    End Function

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtDonorName.Clear()
        dtpDate.Value = Date.Now
        txtAmount.Clear()
        txtReference.Clear()
        txtWelfare.Clear()
        txtHealth.Clear()
        txtEducation.Clear()
        txtDonorName.Focus()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        If MsgBox("Are you sure you want to terminate the program", vbQuestion Or vbOKCancel, "Exit") = vbOK Then
            Me.Close()
        End If
    End Sub
End Class