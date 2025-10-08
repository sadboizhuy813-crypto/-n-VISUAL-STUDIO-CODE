<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Me.dtvsinhvien = New System.Windows.Forms.DataGridView()
        CType(Me.dtvsinhvien, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dtvsinhvien
        '
        Me.dtvsinhvien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtvsinhvien.Location = New System.Drawing.Point(66, 24)
        Me.dtvsinhvien.Name = "dtvsinhvien"
        Me.dtvsinhvien.RowHeadersWidth = 51
        Me.dtvsinhvien.RowTemplate.Height = 24
        Me.dtvsinhvien.Size = New System.Drawing.Size(655, 240)
        Me.dtvsinhvien.TabIndex = 0
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(813, 470)
        Me.Controls.Add(Me.dtvsinhvien)
        Me.Name = "Form2"
        Me.Text = "Form2"
        CType(Me.dtvsinhvien, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents dtvsinhvien As DataGridView
End Class
