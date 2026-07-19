Imports System.Data
Imports System.Data.SqlClient
Public Class Studentinfo
    Dim ConnectionString As String = ("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca65\Documents\Visual Studio 2010\Projects\Tutor management\Tutor management\tutor.mdf;Integrated Security=True;User Instance=True")
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
     
        Dim addno As String = addno_txt.Text.Trim()
        Dim name As String = name_txt.Text.Trim()
        Dim gender As String = If(Malerb.Checked, "Male", If(Femalerb.Checked, "Female", ""))
        Dim dob As String = DateTimePicker1.Text.Trim()

        Dim ystu As String = ystu_txt.Text.Trim()
        Dim yadd As String = yadd_txt.Text.Trim()
        Dim pname As String = pname_txt.Text.Trim()
        Dim qualification As String = qualification_txt.Text.Trim()
        Dim occupation As String = occupation_txt.Text.Trim()
        Dim mob As String = mob_txt.Text.Trim()
        Dim add As String = add_txt.Text.Trim()
        If String.IsNullOrEmpty(addno) Or String.IsNullOrEmpty(name) Or String.IsNullOrEmpty(gender) Or String.IsNullOrEmpty(dob) Or String.IsNullOrEmpty(ystu) Or String.IsNullOrEmpty(yadd) Or String.IsNullOrEmpty(pname) Or String.IsNullOrEmpty(qualification) Or String.IsNullOrEmpty(occupation) Or String.IsNullOrEmpty(mob) Or String.IsNullOrEmpty(add) Then
            Label16.Text = "Please fill all fields."
            Return

        End If
        Using con As New SqlConnection(ConnectionString)
            con.Open()

            Dim cmd As New SqlCommand("INSERT INTO studentinfo (addno,name,gender,dob,yearofstd,yearofadd,pname,qualification,occupation,mobile,address)VALUES(@addno,@name,@gender,@dob,@yearofstd,@yearofadd,@pname,@qualification,@occupation,@mobile,@address)", con)

            cmd.Parameters.AddWithValue("@addno", addno)
            cmd.Parameters.AddWithValue("@name", name)
            cmd.Parameters.AddWithValue("@gender", gender)
            cmd.Parameters.AddWithValue("@dob", dob)

            cmd.Parameters.AddWithValue("@yearofstd", ystu)
            cmd.Parameters.AddWithValue("@yearofadd", yadd)
            cmd.Parameters.AddWithValue("@pname", pname)
            cmd.Parameters.AddWithValue("@qualification", qualification)
            cmd.Parameters.AddWithValue("@occupation", occupation)
            cmd.Parameters.AddWithValue("@mobile", mob)
            cmd.Parameters.AddWithValue("@address", add)
            Try
                cmd.ExecuteNonQuery()
                Label17.Text = "Your information is saved !"
            Catch ex As Exception
                Label17.Text = "Error:" & ex.Message
            End Try
            report.Show()
            Me.Hide()


        End Using


    End Sub

    Private Sub Studentinfo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        addno_txt.Text = ""
        name_txt.Text = ""

        ystu_txt.Text = ""
        yadd_txt.Text = ""
        pname_txt.Text = ""
        qualification_txt.Text = ""
        occupation_txt.Text = ""
        mob_txt.Text = ""
        add_txt.Text = ""

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        about_us_page.Show()
        Me.Hide()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        application.Show()
        Me.Hide()
    End Sub
End Class