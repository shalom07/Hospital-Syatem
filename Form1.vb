Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnDiagnose_Click(sender As Object, e As EventArgs) Handles btnDiagnose.Click

        ' --- Check patient bio-data is filled before allowing symptom-based diagnosis ---
        If txtFirstName.Text.Trim = "" OrElse txtLastName.Text.Trim = "" OrElse txtAge.Text.Trim = "" Then
            MessageBox.Show("Please enter patient details before selecting symptoms.", "Missing Patient Details", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' --- Check contact details are filled ---
        If txtCounty.Text.Trim = "" OrElse txtSubCounty.Text.Trim = "" OrElse txtPhoneNumber.Text.Trim = "" Then
            MessageBox.Show("Please enter contact details before diagnosing.", "Missing Contact Details", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Count how many symptoms are ticked
        Dim tickCount As Integer = 0
        If chkLamp.Checked Then tickCount += 1
        If chkPainfulNipples.Checked Then tickCount += 1
        If chkSwell.Checked Then tickCount += 1
        If chkHeadache.Checked Then tickCount += 1
        If chkStomachache.Checked Then tickCount += 1
        If chkVomiting.Checked Then tickCount += 1

        'Error if no symptoms ticked
        If tickCount = 0 Then
            MessageBox.Show("Please select at least one symptom before diagnosing.", "No Symptoms Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' --- Project rule: must tick at least two symptoms to generate a report ---
        If tickCount < 2 Then
            MessageBox.Show("Please select at least two symptoms to generate a diagnostic report.", "Insufficient Symptoms", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Get gender as text
        Dim sexLabel As String = ""
        If rbMale.Checked Then
            sexLabel = "Male"
        ElseIf rbFemale.Checked Then
            sexLabel = "Female"
        End If

        ' Build the patient bio-data section
        Dim resultText As String = ""
        resultText &= "----- PATIENT DETAILS -----" & vbCrLf
        resultText &= "First Name: " & txtFirstName.Text & vbCrLf
        resultText &= "Middle Name: " & txtMiddleName.Text & vbCrLf
        resultText &= "Last Name: " & txtLastName.Text & vbCrLf
        resultText &= "Age: " & txtAge.Text & vbCrLf
        resultText &= "Gender: " & sexLabel & vbCrLf & vbCrLf

        ' Build the contact details section
        resultText &= "----- CONTACT DETAILS -----" & vbCrLf
        resultText &= "County: " & txtCounty.Text & vbCrLf
        resultText &= "Sub County: " & txtSubCounty.Text & vbCrLf
        resultText &= "Phone Number: " & txtPhoneNumber.Text & vbCrLf & vbCrLf

        ' --- Task 2: Diagnosis logic based on combination of symptoms (using Select Case) ---
        resultText &= "----- DIAGNOSIS -----" & vbCrLf

        Dim adviceMsg As String = ""

        Select Case True

            Case tickCount = 6
                ' Condition d: all symptoms ticked
                adviceMsg = "You are advised to go for further screening in the medical lab."

            Case chkLamp.Checked AndAlso chkPainfulNipples.Checked AndAlso chkSwell.Checked
                ' Condition a: lump, painful nipple, swelling breasts
                adviceMsg = "You are likely suffering from breast cancer. You are advised to visit the doctor."

            Case chkPainfulNipples.Checked AndAlso chkSwell.Checked AndAlso chkHeadache.Checked AndAlso chkVomiting.Checked
                ' Condition b: painful nipples, swelling breasts, headache, vomiting
                adviceMsg = "You are most likely pregnant. You are advised to see the doctor for more tests."

            Case tickCount = 2
                ' Condition c: any two symptoms
                adviceMsg = "Please visit the doctor for an advanced checkup."

            Case Else
                adviceMsg = "Please visit the doctor for an advanced checkup."

        End Select

        resultText &= adviceMsg

        ' Display the final report
        txtReport.Text = resultText
    End Sub
End Class
