
Imports System.Data.SqlClient
Public Class application
    Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca65\Documents\Visual Studio 2010\Projects\Tutor management\Tutor management\tutor.mdf;Integrated Security=True;User Instance=True")
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim cmd As New SqlCommand("Insert into application values('" + stdname_txt.Text + "','" + pnum_txt.Text + "','" + pemail_txt.Text + "','" + typet_txt.Text + "','" + subt_txt.Text + "','" + grade_txt.Text + "')", con)
        con.Open()
        cmd.ExecuteNonQuery()
        MsgBox("Data Inserted")
        con.Close()
        showdata()

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim cmd As New SqlCommand("update application set pnum='" + pnum_txt.Text + "',pemail='" + pemail_txt.Text + "',typet'" + typet_txt.Text + "',subt='" + subt_txt.Text + "',grade='" + grade_txt.Text + "' where  stdname='" + stdname_txt.Text + "'", con)
        con.Open()
        cmd.ExecuteNonQuery()
        MsgBox("Data Updated")
        con.Close()
        showdata()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim cmd As New SqlCommand("Delete From application where stdname='" + stdname_txt.Text + "'", con)
        con.Open()
        cmd.ExecuteNonQuery()
        MsgBox("Data Deleted")
        con.Close()
        showdata()
    End Sub

    Private Sub Button2_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim cmd As New SqlCommand("update application set pnum='" + pnum_txt.Text + "',pemail='" + pemail_txt.Text + "',typet='" + typet_txt.Text + "',subt='" + subt_txt.Text + "',grade='" + grade_txt.Text + "' where  stdname='" + stdname_txt.Text + "'", con)
        con.Open()
        cmd.ExecuteNonQuery()
        MsgBox("Data Updated")
        con.Close()
        showdata()
    End Sub
    Public Sub showdata()
        Dim cmd As New SqlCommand("Select * from application", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable()
        da.Fill(dt)
        DataGridView1.DataSource = dt
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Studentinfo.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Coursedetails.Show()
        Me.Hide()
    End Sub

    Private Sub application_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        showdata()
    End Sub
End Class