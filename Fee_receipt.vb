Imports System.Data.SqlClient
Public Class Fee_receipt
    Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca65\Documents\Visual Studio 2010\Projects\Tutor management\Tutor management\tutor.mdf;Integrated Security=True;User Instance=True")
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim cmd As New SqlCommand("Insert into freceipt values('" + recno_txt.Text + "','" + stdno_txt.Text + "','" + stdname_txt.Text + "','" + recdate_txt.Text + "','" + cid_txt.Text + "','" + rate_txt.Text + "','" + cname_txt.Text + "')", con)
        con.Open()
        cmd.ExecuteNonQuery()
        MsgBox("Data Inserted")
        con.Close()
        showdata()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim cmd As New SqlCommand("update freceipt set Recno='" + recno_txt.Text + "',Stdno='" + stdno_txt.Text + "',Stdname='" + stdname_txt.Text + "',Recdate='" + recdate_txt.Text + "',Rate='" + rate_txt.Text + "',Coursename='" + cname_txt.Text + "' where Courseid='" + cid_txt.Text + "'", con)
        con.Open()
        cmd.ExecuteNonQuery()
        MsgBox("Data Updated")
        con.Close()
        showdata()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim cmd As New SqlCommand("Delete From freceipt where Courseid='" + cid_txt.Text + "'", con)
        con.Open()
        cmd.ExecuteNonQuery()
        MsgBox("Data Deleted")
        con.Close()
        showdata()
    End Sub
    Public Sub showdata()
        Dim cmd As New SqlCommand("Select * from freceipt", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable()
        da.Fill(dt)
        DataGridView1.DataSource = dt

    End Sub

    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        TeacherRegistration.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Form1.Show()
        Me.Hide()
    End Sub

    Private Sub Fee_receipt_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        showdata()
    End Sub
End Class