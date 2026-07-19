Imports System.Data
Imports System.Data.SqlClient
Public Class Form1
    Dim ConnectionString As String = ("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca65\Documents\Visual Studio 2010\Projects\Tutor management\Tutor management\tutor.mdf;Integrated Security=True;User Instance=True")
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim uname As String = user_txt.Text.Trim()
        Dim pw As String = pass_txt.Text.Trim()

        If String.IsNullOrEmpty(uname) Or String.IsNullOrEmpty(pw) Then
            Label7.Text = "Please fill all fields."
            Return

        End If
        Using con As New SqlConnection(ConnectionString)
            con.Open()

            Dim cmd As New SqlCommand("INSERT INTO login (username,password) VALUES (@username,@password)", con)
            cmd.Parameters.AddWithValue("@username", uname)
            cmd.Parameters.AddWithValue("@password", pw)
            Try
                cmd.ExecuteNonQuery()
                Label5.Text = "Login Successful!"
            Catch ex As Exception
                Label5.Text = "Error:" & ex.Message
            End Try



        End Using

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        user_txt.Text = ""
        pass_txt.Text = ""
    End Sub

    Private Sub Label5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        application.Show()
        Me.Hide()
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        registration.Show()
        Me.Hide()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        about_us_page.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        homepage.Show()
        Me.Hide()
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Studentinfo.Show()
        Me.Hide()
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        application.Show()
        Me.Hide()
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        Coursedetails.Show()
        Me.Hide()
    End Sub

    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button9.Click
        TeacherRegistration.Show()
        Me.Hide()
    End Sub

    Private Sub Button11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Label5_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Fee_receipt.Show()
        Me.Hide()
    End Sub

    ''' Private Sub Button12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button12.Click
    ''   report.Show()
    '  Me.Hide()
    '  End Sub

    Private Sub Button14_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button14.Click
        homepage.Show()
        Me.Hide()
    End Sub

    Private Sub Button11_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button11.Click
        Fee_receipt.Show()
        Me.Hide()
    End Sub

    Private Sub Button10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button10.Click
        classd.Show()
        Me.Hide()
    End Sub
End Class
