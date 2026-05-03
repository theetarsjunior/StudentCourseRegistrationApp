Imports System.Windows.Forms

Namespace StudentCourseRegistrationApp
    Public Class MainForm
        Inherits Form

        Private ReadOnly _repo As New StudentRepository()

        Private ReadOnly txtStudentId As New TextBox()
        Private ReadOnly txtName As New TextBox()
        Private ReadOnly cmbCourse As New ComboBox()
        Private ReadOnly nudUnits As New NumericUpDown()
        Private ReadOnly chkIsTa As New CheckBox()
        Private ReadOnly txtLab As New TextBox()
        Private ReadOnly btnAdd As New Button()
        Private ReadOnly btnOpenDetails As New Button()
        Private ReadOnly lblFeedback As New Label()
        Private ReadOnly lstStudents As New ListBox()

        Public Sub New()
            Text = "Student Course Registration"
            Width = 850
            Height = 560
            StartPosition = FormStartPosition.CenterScreen
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False

            BuildInterface()
            WireEvents()
            RefreshStudentList()
        End Sub

        Private Sub BuildInterface()
            Dim lblTitle As New Label With {
                .Text = "Student Course Registration System",
                .Left = 20,
                .Top = 20,
                .Width = 450,
                .Font = New Font("Segoe UI", 14, FontStyle.Bold)
            }

            Dim lblStudentId As New Label With {.Text = "Student ID:", .Left = 20, .Top = 75, .Width = 90}
            txtStudentId.SetBounds(120, 70, 220, 30)

            Dim lblName As New Label With {.Text = "Full Name:", .Left = 20, .Top = 115, .Width = 90}
            txtName.SetBounds(120, 110, 220, 30)

            Dim lblCourse As New Label With {.Text = "Course:", .Left = 20, .Top = 155, .Width = 90}
            cmbCourse.SetBounds(120, 150, 220, 30)
            cmbCourse.DropDownStyle = ComboBoxStyle.DropDownList
            cmbCourse.Items.AddRange(New String() {"BIT2311", "BIT2205", "BIT2101", "ICS3102"})
            cmbCourse.SelectedIndex = 0

            Dim lblUnits As New Label With {.Text = "Units:", .Left = 20, .Top = 195, .Width = 90}
            nudUnits.SetBounds(120, 190, 100, 30)
            nudUnits.Minimum = 1
            nudUnits.Maximum = 8
            nudUnits.Value = 3

            chkIsTa.Text = "Register as Teaching Assistant"
            chkIsTa.SetBounds(20, 230, 260, 28)

            Dim lblLab As New Label With {.Text = "Assigned Lab:", .Left = 20, .Top = 265, .Width = 90}
            txtLab.SetBounds(120, 260, 220, 30)
            txtLab.Enabled = False

            btnAdd.Text = "Add Registration"
            btnAdd.SetBounds(20, 310, 150, 36)

            btnOpenDetails.Text = "Open Details Form"
            btnOpenDetails.SetBounds(190, 310, 150, 36)

            lblFeedback.SetBounds(20, 358, 350, 70)
            lblFeedback.ForeColor = Color.DarkGreen

            Dim lblListTitle As New Label With {
                .Text = "Registered Students:",
                .Left = 400,
                .Top = 75,
                .Width = 200,
                .Font = New Font("Segoe UI", 10, FontStyle.Bold)
            }

            lstStudents.SetBounds(400, 105, 410, 320)

            Controls.AddRange(New Control() {
                lblTitle, lblStudentId, txtStudentId, lblName, txtName, lblCourse, cmbCourse,
                lblUnits, nudUnits, chkIsTa, lblLab, txtLab, btnAdd, btnOpenDetails, lblFeedback,
                lblListTitle, lstStudents
            })
        End Sub

        Private Sub WireEvents()
            AddHandler chkIsTa.CheckedChanged, AddressOf OnTaCheckedChanged
            AddHandler btnAdd.Click, AddressOf OnAddRegistration
            AddHandler btnOpenDetails.Click, AddressOf OnOpenDetails
        End Sub

        Private Sub OnTaCheckedChanged(sender As Object, e As EventArgs)
            txtLab.Enabled = chkIsTa.Checked
            If Not chkIsTa.Checked Then
                txtLab.Text = String.Empty
            End If
        End Sub

        Private Sub OnAddRegistration(sender As Object, e As EventArgs)
            Try
                If String.IsNullOrWhiteSpace(txtName.Text) Then
                    lblFeedback.ForeColor = Color.DarkRed
                    lblFeedback.Text = "Please enter the student's full name."
                    Return
                End If

                Dim person As Student
                If chkIsTa.Checked Then
                    If String.IsNullOrWhiteSpace(txtLab.Text) Then
                        lblFeedback.ForeColor = Color.DarkRed
                        lblFeedback.Text = "Enter assigned lab for a teaching assistant."
                        Return
                    End If

                    person = New TeachingAssistant(
                        txtStudentId.Text,
                        txtName.Text,
                        cmbCourse.Text,
                        CInt(nudUnits.Value),
                        txtLab.Text
                    )
                Else
                    person = New Student(txtStudentId.Text, txtName.Text, cmbCourse.Text, CInt(nudUnits.Value))
                End If

                If Not _repo.Add(person) Then
                    lblFeedback.ForeColor = Color.DarkRed
                    lblFeedback.Text = "Student ID already exists."
                    Return
                End If

                lblFeedback.ForeColor = Color.DarkGreen
                lblFeedback.Text = $"{person.GetRoleDescription()} saved successfully."
                RefreshStudentList()
                ClearInput()
            Catch ex As Exception
                lblFeedback.ForeColor = Color.DarkRed
                lblFeedback.Text = $"Error: {ex.Message}"
            End Try
        End Sub

        Private Sub OnOpenDetails(sender As Object, e As EventArgs)
            Dim detailsForm As New DetailsForm(_repo.GetAll())
            detailsForm.ShowDialog(Me)
        End Sub

        Private Sub RefreshStudentList()
            lstStudents.Items.Clear()
            For Each student In _repo.GetAll()
                lstStudents.Items.Add(student.ToString())
            Next
        End Sub

        Private Sub ClearInput()
            txtStudentId.Text = String.Empty
            txtName.Text = String.Empty
            cmbCourse.SelectedIndex = 0
            nudUnits.Value = 3
            chkIsTa.Checked = False
            txtLab.Text = String.Empty
            txtStudentId.Focus()
        End Sub
    End Class
End Namespace
