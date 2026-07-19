Imports System.Data.SqlClient
Public Class report
    Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca65\Documents\Visual Studio 2010\Projects\Tutor management\Tutor management\tutor.mdf;Integrated Security=True;User Instance=True")
    Private Sub report_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim cmd As New SqlCommand("Select * from studentinfo", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim dataTable As New DataTable()
        Try
            con.Open()
            Dim dt As New DataTable()
            dt.Load(cmd.ExecuteReader())
            DataGridView1.DataSource = dt
            da.Fill(dataTable)
            DataGridView1.DataSource = dataTable
        Catch ex As Exception
            MsgBox("Data Showing Failed")
        Finally
            con.Close()
        End Try
    End Sub
    Private Sub LoadData()

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        application.Show()
        Me.Hide()
    End Sub
End Class