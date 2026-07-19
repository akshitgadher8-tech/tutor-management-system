Imports System.Data.SqlClient
Public Class TeacherRegistration
    Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca65\Documents\Visual Studio 2010\Projects\Tutor management\Tutor management\tutor.mdf;Integrated Security=True;User Instance=True")
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim cmd As New SqlCommand("Insert into tdetail values('" + tid_txt.Text + "','" + tname_txt.Text + "','" + DateTimePicker1.Text + "','" + email_txt.Text + "','" + qul_txt.Text + "','" + exp_txt.Text + "','" + spl_txt.Text + "','" + city_txt.Text + "','" + pno_txt.Text + "')", con)
        con.Open()
        cmd.ExecuteNonQuery()
        MsgBox("Data Inserted")
        con.Close()
        showdata()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim cmd As New SqlCommand("Delete From tdetail where Teacherid='" + tid_txt.Text + "'", con)
        con.Open()
        cmd.ExecuteNonQuery()
        MsgBox("Data Deleted")
        con.Close()
        showdata()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim cmd As New SqlCommand("update tdetail set Teachername='" + tid_txt.Text + "',Bdate='" + DateTimePicker1.Text + "',Email='" + email_txt.Text + "',Qualification='" + qul_txt.Text + "',Experience='" + exp_txt.Text + "',Specialization='" + spl_txt.Text + "',City='" + city_txt.Text + "',Phoneno='" + pno_txt.Text + "' Where Teacherid='" + tid_txt.Text + "'", con)
        con.Open()
        cmd.ExecuteNonQuery()
        MsgBox("Data Updated")
        con.Close()
        showdata()
    End Sub
    Public Sub showdata()
        Dim cmd As New SqlCommand("Select * from tdetail", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable()
        da.Fill(dt)
        DataGridView1.DataSource = dt
    End Sub

    Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim cmd As New SqlCommand("Insert into tdetail values('" + tid_txt.Text + "','" + tname_txt.Text + "','" + DateTimePicker1.Text + "','" + email_txt.Text + "','" + qul_txt.Text + "','" + exp_txt.Text + "','" + spl_txt.Text + "','" + city_txt.Text + "','" + pno_txt.Text + "')", con)
        con.Open()
        cmd.ExecuteNonQuery()
        MsgBox("Data Inserted")
        con.Close()
        showdata()
    End Sub

    Private Sub Form3_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        showdata()
    End Sub

    Private Sub Button3_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim cmd As New SqlCommand("update tdetail set Teachername='" + tid_txt.Text + "',Bdate='" + DateTimePicker1.Text + "',Email='" + email_txt.Text + "',Qualification='" + qul_txt.Text + "',Experience='" + exp_txt.Text + "',Specialization='" + spl_txt.Text + "',City='" + city_txt.Text + "',Phoneno='" + pno_txt.Text + "' Where Teacherid='" + tid_txt.Text + "'", con)
        con.Open()
        cmd.ExecuteNonQuery()
        MsgBox("Data Updated")
        con.Close()
        showdata()
    End Sub

    Private Sub Button2_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim cmd As New SqlCommand("Delete From tdetail where Teacherid='" + tid_txt.Text + "'", con)
        con.Open()
        cmd.ExecuteNonQuery()
        MsgBox("Data Deleted")
        con.Close()
        showdata()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Coursedetails.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Fee_receipt.Show()
        Me.Hide()
    End Sub
End Class