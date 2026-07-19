<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class application
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.stdname_txt = New System.Windows.Forms.TextBox()
        Me.pnum_txt = New System.Windows.Forms.TextBox()
        Me.pemail_txt = New System.Windows.Forms.TextBox()
        Me.typet_txt = New System.Windows.Forms.ComboBox()
        Me.subt_txt = New System.Windows.Forms.ComboBox()
        Me.grade_txt = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(57, 112)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(92, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Student's Name"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(57, 166)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(132, 16)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Parent's Phone Number"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(57, 219)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(82, 16)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Parent's Email"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(57, 271)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(95, 16)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Type of Tutoring"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(57, 319)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(111, 16)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Subject of Tutoring"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(57, 374)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(110, 16)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Grade in 12th Class"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.White
        Me.Button1.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(159, 433)
        Me.Button1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(97, 41)
        Me.Button1.TabIndex = 7
        Me.Button1.Text = "Schedule"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'stdname_txt
        '
        Me.stdname_txt.Location = New System.Drawing.Point(248, 112)
        Me.stdname_txt.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.stdname_txt.Name = "stdname_txt"
        Me.stdname_txt.Size = New System.Drawing.Size(287, 22)
        Me.stdname_txt.TabIndex = 8
        '
        'pnum_txt
        '
        Me.pnum_txt.Location = New System.Drawing.Point(248, 166)
        Me.pnum_txt.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.pnum_txt.Name = "pnum_txt"
        Me.pnum_txt.Size = New System.Drawing.Size(287, 22)
        Me.pnum_txt.TabIndex = 9
        '
        'pemail_txt
        '
        Me.pemail_txt.Location = New System.Drawing.Point(248, 219)
        Me.pemail_txt.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.pemail_txt.Name = "pemail_txt"
        Me.pemail_txt.Size = New System.Drawing.Size(287, 22)
        Me.pemail_txt.TabIndex = 10
        '
        'typet_txt
        '
        Me.typet_txt.FormattingEnabled = True
        Me.typet_txt.Items.AddRange(New Object() {"One-on-One Tutoring", "Tutoring of small groups of 3-4 students"})
        Me.typet_txt.Location = New System.Drawing.Point(248, 271)
        Me.typet_txt.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.typet_txt.Name = "typet_txt"
        Me.typet_txt.Size = New System.Drawing.Size(287, 24)
        Me.typet_txt.TabIndex = 11
        '
        'subt_txt
        '
        Me.subt_txt.FormattingEnabled = True
        Me.subt_txt.Items.AddRange(New Object() {"Animation & VFX", "Web Designing $ Development", "Software Engineering", "Digital Marketing", "Graphic Designing", "Mobile Application Development", "CADD(Computer Aided Design & Drawing)", "MS Office Certification Program"})
        Me.subt_txt.Location = New System.Drawing.Point(248, 319)
        Me.subt_txt.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.subt_txt.Name = "subt_txt"
        Me.subt_txt.Size = New System.Drawing.Size(287, 24)
        Me.subt_txt.TabIndex = 12
        '
        'grade_txt
        '
        Me.grade_txt.FormattingEnabled = True
        Me.grade_txt.Items.AddRange(New Object() {"A", "B", "C", "D", "E"})
        Me.grade_txt.Location = New System.Drawing.Point(248, 374)
        Me.grade_txt.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.grade_txt.Name = "grade_txt"
        Me.grade_txt.Size = New System.Drawing.Size(287, 24)
        Me.grade_txt.TabIndex = 13
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.White
        Me.Label8.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(130, 30)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(295, 29)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "Tutor Appointment Form"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(60, 458)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(0, 16)
        Me.Label9.TabIndex = 15
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(27, 485)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(0, 16)
        Me.Label10.TabIndex = 16
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.Location = New System.Drawing.Point(263, 433)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(81, 41)
        Me.Button2.TabIndex = 17
        Me.Button2.Text = "Update"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.White
        Me.Button3.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.Location = New System.Drawing.Point(350, 433)
        Me.Button3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(97, 41)
        Me.Button3.TabIndex = 18
        Me.Button3.Text = "Delete"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(5, 480)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(638, 150)
        Me.DataGridView1.TabIndex = 19
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button4.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.Location = New System.Drawing.Point(13, 433)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(65, 41)
        Me.Button4.TabIndex = 20
        Me.Button4.Text = "<<"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button5.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button5.Location = New System.Drawing.Point(506, 433)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(65, 42)
        Me.Button5.TabIndex = 21
        Me.Button5.Text = ">>"
        Me.Button5.UseVisualStyleBackColor = False
        '
        'application
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.ClientSize = New System.Drawing.Size(645, 634)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.grade_txt)
        Me.Controls.Add(Me.subt_txt)
        Me.Controls.Add(Me.typet_txt)
        Me.Controls.Add(Me.pemail_txt)
        Me.Controls.Add(Me.pnum_txt)
        Me.Controls.Add(Me.stdname_txt)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Arial Narrow", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "application"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = " "
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents stdname_txt As System.Windows.Forms.TextBox
    Friend WithEvents pnum_txt As System.Windows.Forms.TextBox
    Friend WithEvents pemail_txt As System.Windows.Forms.TextBox
    Friend WithEvents typet_txt As System.Windows.Forms.ComboBox
    Friend WithEvents subt_txt As System.Windows.Forms.ComboBox
    Friend WithEvents grade_txt As System.Windows.Forms.ComboBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents Button5 As System.Windows.Forms.Button
End Class
