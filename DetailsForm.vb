Imports System.Windows.Forms

Namespace StudentCourseRegistrationApp
    Public Class DetailsForm
        Inherits Form

        Private ReadOnly dgv As New DataGridView()
        Private ReadOnly btnClose As New Button()

        Public Sub New(students As List(Of Student))
            Text = "Registration Details"
            Width = 720
            Height = 420
            StartPosition = FormStartPosition.CenterParent

            BuildInterface(students)
        End Sub

        Private Sub BuildInterface(students As List(Of Student))
            Dim lblInfo As New Label With {
                .Text = "All Registered Students (Second Form)",
                .Left = 20,
                .Top = 20,
                .Width = 400,
                .Font = New Font("Segoe UI", 11, FontStyle.Bold)
            }

            dgv.SetBounds(20, 55, 660, 260)
            dgv.ReadOnly = True
            dgv.AllowUserToAddRows = False
            dgv.AllowUserToDeleteRows = False
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect

            dgv.Columns.Add("StudentId", "Student ID")
            dgv.Columns.Add("FullName", "Full Name")
            dgv.Columns.Add("CourseCode", "Course")
            dgv.Columns.Add("Units", "Units")
            dgv.Columns.Add("Role", "Role")

            For Each s In students
                dgv.Rows.Add(s.StudentId, s.FullName, s.CourseCode, s.Units.ToString(), s.GetRoleDescription())
            Next

            btnClose.Text = "Close"
            btnClose.SetBounds(580, 325, 100, 34)
            AddHandler btnClose.Click, Sub(sender, e) Close()

            Controls.AddRange(New Control() {lblInfo, dgv, btnClose})
        End Sub
    End Class
End Namespace
