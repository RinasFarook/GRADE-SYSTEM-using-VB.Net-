<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        lblResult = New Label()
        Label5 = New Label()
        TxtTamil = New TextBox()
        TxtEnglish = New TextBox()
        txtICT = New TextBox()
        btn1 = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(208, 148)
        Label1.Name = "Label1"
        Label1.Size = New Size(47, 20)
        Label1.TabIndex = 0
        Label1.Text = "Tamil"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(208, 188)
        Label2.Name = "Label2"
        Label2.Size = New Size(59, 20)
        Label2.TabIndex = 1
        Label2.Text = "English"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(208, 238)
        Label3.Name = "Label3"
        Label3.Size = New Size(32, 20)
        Label3.TabIndex = 2
        Label3.Text = "ICT"
        ' 
        ' lblResult
        ' 
        lblResult.AutoSize = True
        lblResult.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblResult.Location = New Point(375, 316)
        lblResult.Name = "lblResult"
        lblResult.Size = New Size(0, 20)
        lblResult.TabIndex = 3
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(275, 316)
        Label5.Name = "Label5"
        Label5.RightToLeft = RightToLeft.Yes
        Label5.Size = New Size(49, 20)
        Label5.TabIndex = 4
        Label5.Text = "Result"
        ' 
        ' TxtTamil
        ' 
        TxtTamil.Location = New Point(304, 149)
        TxtTamil.Name = "TxtTamil"
        TxtTamil.Size = New Size(170, 23)
        TxtTamil.TabIndex = 5
        ' 
        ' TxtEnglish
        ' 
        TxtEnglish.Location = New Point(304, 189)
        TxtEnglish.Name = "TxtEnglish"
        TxtEnglish.Size = New Size(170, 23)
        TxtEnglish.TabIndex = 6
        ' 
        ' txtICT
        ' 
        txtICT.Location = New Point(304, 235)
        txtICT.Name = "txtICT"
        txtICT.Size = New Size(170, 23)
        txtICT.TabIndex = 7
        ' 
        ' btn1
        ' 
        btn1.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btn1.Location = New Point(243, 361)
        btn1.Name = "btn1"
        btn1.Size = New Size(208, 52)
        btn1.TabIndex = 8
        btn1.Text = "Check Result"
        btn1.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btn1)
        Controls.Add(txtICT)
        Controls.Add(TxtEnglish)
        Controls.Add(TxtTamil)
        Controls.Add(Label5)
        Controls.Add(lblResult)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblResult As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents TxtTamil As TextBox
    Friend WithEvents TxtEnglish As TextBox
    Friend WithEvents txtICT As TextBox
    Friend WithEvents btn1 As Button

End Class
