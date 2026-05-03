Namespace StudentCourseRegistrationApp
    Public MustInherit Class Person
        Public Property FullName As String

        Protected Sub New(fullName As String)
            Me.FullName = fullName
        End Sub

        Public MustOverride Function GetRoleDescription() As String
    End Class

    Public Class Student
        Inherits Person

        Private _studentId As String

        Public Property StudentId As String
            Get
                Return _studentId
            End Get
            Set(value As String)
                If String.IsNullOrWhiteSpace(value) Then
                    Throw New ArgumentException("Student ID cannot be empty.")
                End If

                _studentId = value.Trim().ToUpperInvariant()
            End Set
        End Property

        Public Property CourseCode As String
        Public Property Units As Integer

        Public Sub New(studentId As String, fullName As String, courseCode As String, units As Integer)
            MyBase.New(fullName)
            Me.StudentId = studentId
            Me.CourseCode = courseCode.Trim().ToUpperInvariant()
            Me.Units = units
        End Sub

        Public Overrides Function GetRoleDescription() As String
            Return "Registered Student"
        End Function

        Public Overrides Function ToString() As String
            Return $"{StudentId} - {FullName} ({CourseCode}, {Units} units)"
        End Function
    End Class

    Public Class TeachingAssistant
        Inherits Student

        Public Property AssignedLab As String

        Public Sub New(studentId As String, fullName As String, courseCode As String, units As Integer, assignedLab As String)
            MyBase.New(studentId, fullName, courseCode, units)
            Me.AssignedLab = assignedLab
        End Sub

        Public Overrides Function GetRoleDescription() As String
            Return "Teaching Assistant (Student + Helper Duties)"
        End Function
    End Class
End Namespace
