Imports System.Data
Imports System.Data.SqlClient
Public Class registration
    Dim connectionString As String = ("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca65\Documents\Visual Studio 2010\Projects\Tutor management\Tutor management\tutor.mdf;Integrated Security=True;User Instance=True")
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim fname As String = fname_txt.Text.Trim()
        Dim lname As String = lname_txt.Text.Trim()
        Dim num As String = num_txt.Text.Trim()
        Dim email As String = email_txt.Text.Trim()
        If String.IsNullOrEmpty(fname) Or String.IsNullOrEmpty(lname) Or String.IsNullOrEmpty(num) Or String.IsNullOrEmpty(email) Then
            Label11.Text = "Please fill all fields."
            Return
        End If

        Using con As New SqlConnection(connectionString)
            con.Open()

            Dim cmd As New SqlCommand("INSERT INTO registration (FirstName,LastName,PhoneNumber,Email) VALUES(@fname,@lname,@num,@email)", con)
            cmd.Parameters.AddWithValue("@fname", fname)
            cmd.Parameters.AddWithValue("@lname", lname)
            cmd.Parameters.AddWithValue("@num", num)
            cmd.Parameters.AddWithValue("@email", email)
            Try
                cmd.ExecuteNonQuery()
                Label10.Text = "Register Successful!"
            Catch ex As Exception
                Label10.Text = "Error:" & ex.Message
            End Try
            
        End Using
    End Sub

    Private Sub registration_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Form1.Show()
        Me.Hide()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        homepage.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        fname_txt.Text = ""
        lname_txt.Text = ""
        num_txt.Text = ""
        email_txt.Text = ""
    End Sub
End Class