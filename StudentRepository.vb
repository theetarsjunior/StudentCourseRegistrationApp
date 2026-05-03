Imports Microsoft.Data.Sqlite
Imports System.IO
Imports System.Windows.Forms

Namespace StudentCourseRegistrationApp
    Public Class StudentRepository
        Private ReadOnly _connectionString As String

        Public Sub New()
            Dim dbPath As String = Path.Combine(Application.StartupPath, "registrations.db")
            _connectionString = $"Data Source={dbPath}"
            EnsureDatabase()
        End Sub

        Private Sub EnsureDatabase()
            Using connection As New SqliteConnection(_connectionString)
                connection.Open()
                Dim createTableSql As String =
                    "CREATE TABLE IF NOT EXISTS Students (" &
                    "StudentId TEXT PRIMARY KEY, " &
                    "FullName TEXT NOT NULL, " &
                    "CourseCode TEXT NOT NULL, " &
                    "Units INTEGER NOT NULL, " &
                    "RoleType TEXT NOT NULL, " &
                    "AssignedLab TEXT NULL" &
                    ");"

                Using command As New SqliteCommand(createTableSql, connection)
                    command.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        Public Function Add(student As Student) As Boolean
            Using connection As New SqliteConnection(_connectionString)
                connection.Open()

                Dim roleType As String = "Student"
                Dim assignedLab As String = Nothing

                If TypeOf student Is TeachingAssistant Then
                    roleType = "TeachingAssistant"
                    assignedLab = DirectCast(student, TeachingAssistant).AssignedLab
                End If

                Dim sql As String =
                    "INSERT INTO Students (StudentId, FullName, CourseCode, Units, RoleType, AssignedLab) " &
                    "VALUES (@StudentId, @FullName, @CourseCode, @Units, @RoleType, @AssignedLab);"

                Using command As New SqliteCommand(sql, connection)
                    command.Parameters.AddWithValue("@StudentId", student.StudentId)
                    command.Parameters.AddWithValue("@FullName", student.FullName)
                    command.Parameters.AddWithValue("@CourseCode", student.CourseCode)
                    command.Parameters.AddWithValue("@Units", student.Units)
                    command.Parameters.AddWithValue("@RoleType", roleType)
                    command.Parameters.AddWithValue("@AssignedLab", If(assignedLab, CType(DBNull.Value, Object)))

                    Try
                        command.ExecuteNonQuery()
                        Return True
                    Catch ex As SqliteException When ex.SqliteErrorCode = 19
                        Return False
                    End Try
                End Using
            End Using
        End Function

        Public Function GetAll() As List(Of Student)
            Dim records As New List(Of Student)()

            Using connection As New SqliteConnection(_connectionString)
                connection.Open()
                Dim sql As String =
                    "SELECT StudentId, FullName, CourseCode, Units, RoleType, AssignedLab " &
                    "FROM Students ORDER BY StudentId;"

                Using command As New SqliteCommand(sql, connection)
                    Using reader As SqliteDataReader = command.ExecuteReader()
                        While reader.Read()
                            Dim studentId As String = reader.GetString(0)
                            Dim fullName As String = reader.GetString(1)
                            Dim courseCode As String = reader.GetString(2)
                            Dim units As Integer = reader.GetInt32(3)
                            Dim roleType As String = reader.GetString(4)
                            Dim assignedLab As String = If(reader.IsDBNull(5), String.Empty, reader.GetString(5))

                            If roleType = "TeachingAssistant" Then
                                records.Add(New TeachingAssistant(studentId, fullName, courseCode, units, assignedLab))
                            Else
                                records.Add(New Student(studentId, fullName, courseCode, units))
                            End If
                        End While
                    End Using
                End Using
            End Using

            Return records
        End Function

        Public Function Count() As Integer
            Using connection As New SqliteConnection(_connectionString)
                connection.Open()
                Using command As New SqliteCommand("SELECT COUNT(*) FROM Students;", connection)
                    Return Convert.ToInt32(command.ExecuteScalar())
                End Using
            End Using
        End Function
    End Class
End Namespace
