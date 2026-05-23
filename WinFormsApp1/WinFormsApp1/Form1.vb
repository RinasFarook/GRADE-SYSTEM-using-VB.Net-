Public Class Form1

    Private Sub btn1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn1.Click

        Dim tamil, english, ICT, average As Double

        If TxtTamil.Text = "" Or TxtEnglish.Text = "" Or txtICT.Text = "" Then
            MessageBox.Show("Please enter valid numbers")

        ElseIf Not IsNumeric(TxtTamil.Text) Or Not IsNumeric(TxtEnglish.Text) Or Not IsNumeric(txtICT.Text) Then
            MessageBox.Show("Please enter valid numbers")

        Else
            tamil = CDbl(TxtTamil.Text)
            english = CDbl(TxtEnglish.Text)
            ICT = CDbl(txtICT.Text)

            If tamil < 1 Or tamil > 100 Or english < 1 Or english > 100 Or ICT < 1 Or ICT > 100 Then
                MessageBox.Show("Marks must be between 1 - 100")

            Else
                average = (tamil + english + ICT) / 3

                If average >= 40 Then
                    lblResult.Text = "Pass"
                Else
                    lblResult.Text = "Fail"
                End If
            End If

        End If

    End Sub

End Class
