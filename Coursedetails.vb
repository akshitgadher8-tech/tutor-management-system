
Imports System.Data.SqlClient
Public Class Coursedetails
    Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca65\Documents\Visual Studio 2010\Projects\Tutor management\Tutor management\tutor.mdf;Integrated Security=True;User Instance=True")
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim cmd As New SqlCommand("Insert into course values('" + sname_txt.Text + "','" + cid_txt.Text + "','" + CheckedListBox1.Text + "')", con)
        con.Open()
        cmd.ExecuteNonQuery()
        MsgBox("Data Inserted")
        con.Close()
        showdata()

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim cmd As New SqlCommand("delete from course where Courseid='" + cid_txt.Text + "'", con)
        con.Open()
        cmd.ExecuteNonQuery()
        MsgBox("Data Deleted")
        con.Close()
        showdata()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim cmd As New SqlCommand("update course set Stdname='" + sname_txt.Text + "',Scourse='" + CheckedListBox1.Text + "' where Courseid= '" + cid_txt.Text + "'", con)
        con.Open()
        cmd.ExecuteNonQuery()
        MsgBox("Data Updated")
        con.Close()
        showdata()
    End Sub
    Public Sub showdata()
        Dim cmd As New SqlCommand("Select * from course", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable()
        da.Fill(dt)
        DataGridView1.DataSource = dt
    End Sub

    Private Sub Coursedetails_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        showdata()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        application.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        TeacherRegistration.Show()
        Me.Hide()
    End Sub
End Class

