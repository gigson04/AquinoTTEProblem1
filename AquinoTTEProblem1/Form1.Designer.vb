<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.txtArtifactName = New System.Windows.Forms.TextBox()
        Me.txtOriginalCountry = New System.Windows.Forms.TextBox()
        Me.txtYearDiscovered = New System.Windows.Forms.TextBox()
        Me.cmbConditioon = New System.Windows.Forms.ComboBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.cmbCondition = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnSaveArtifact = New System.Windows.Forms.Button()
        Me.btnUpdateArtifact = New System.Windows.Forms.Button()
        Me.btnDeleteArtifact = New System.Windows.Forms.Button()
        Me.btnLoadArtifact = New System.Windows.Forms.Button()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.btnConnect = New System.Windows.Forms.Button()
        Me.btnCreate = New System.Windows.Forms.Button()
        CType(Me.cmbCondition, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtArtifactName
        '
        Me.txtArtifactName.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtArtifactName.Location = New System.Drawing.Point(208, 121)
        Me.txtArtifactName.Name = "txtArtifactName"
        Me.txtArtifactName.Size = New System.Drawing.Size(215, 40)
        Me.txtArtifactName.TabIndex = 0
        '
        'txtOriginalCountry
        '
        Me.txtOriginalCountry.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOriginalCountry.Location = New System.Drawing.Point(208, 214)
        Me.txtOriginalCountry.Name = "txtOriginalCountry"
        Me.txtOriginalCountry.Size = New System.Drawing.Size(215, 40)
        Me.txtOriginalCountry.TabIndex = 1
        '
        'txtYearDiscovered
        '
        Me.txtYearDiscovered.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtYearDiscovered.Location = New System.Drawing.Point(208, 306)
        Me.txtYearDiscovered.Name = "txtYearDiscovered"
        Me.txtYearDiscovered.Size = New System.Drawing.Size(215, 40)
        Me.txtYearDiscovered.TabIndex = 2
        '
        'cmbConditioon
        '
        Me.cmbConditioon.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbConditioon.FormattingEnabled = True
        Me.cmbConditioon.Items.AddRange(New Object() {"Excellent", "Good", "Fair", "Poor"})
        Me.cmbConditioon.Location = New System.Drawing.Point(891, 74)
        Me.cmbConditioon.Name = "cmbConditioon"
        Me.cmbConditioon.Size = New System.Drawing.Size(215, 41)
        Me.cmbConditioon.TabIndex = 4
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(82, 467)
        Me.Panel1.TabIndex = 5
        '
        'cmbCondition
        '
        Me.cmbCondition.BackgroundColor = System.Drawing.SystemColors.ActiveCaption
        Me.cmbCondition.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.cmbCondition.Location = New System.Drawing.Point(450, 121)
        Me.cmbCondition.Name = "cmbCondition"
        Me.cmbCondition.Size = New System.Drawing.Size(656, 225)
        Me.cmbCondition.TabIndex = 6
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(92, 138)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(102, 16)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Artifact Name:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(88, 231)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(116, 16)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Original Country:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(92, 323)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(112, 16)
        Me.Label3.TabIndex = 9
        Me.Label3.Text = "Year Dicovered:"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel2.Location = New System.Drawing.Point(82, 418)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1112, 49)
        Me.Panel2.TabIndex = 10
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(82, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1112, 49)
        Me.Panel3.TabIndex = 11
        '
        'btnSaveArtifact
        '
        Me.btnSaveArtifact.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSaveArtifact.Location = New System.Drawing.Point(208, 372)
        Me.btnSaveArtifact.Name = "btnSaveArtifact"
        Me.btnSaveArtifact.Size = New System.Drawing.Size(161, 23)
        Me.btnSaveArtifact.TabIndex = 12
        Me.btnSaveArtifact.Text = "Save Artifact"
        Me.btnSaveArtifact.UseVisualStyleBackColor = True
        '
        'btnUpdateArtifact
        '
        Me.btnUpdateArtifact.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdateArtifact.Location = New System.Drawing.Point(450, 372)
        Me.btnUpdateArtifact.Name = "btnUpdateArtifact"
        Me.btnUpdateArtifact.Size = New System.Drawing.Size(161, 23)
        Me.btnUpdateArtifact.TabIndex = 13
        Me.btnUpdateArtifact.Text = "Update Artifact"
        Me.btnUpdateArtifact.UseVisualStyleBackColor = True
        '
        'btnDeleteArtifact
        '
        Me.btnDeleteArtifact.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDeleteArtifact.Location = New System.Drawing.Point(718, 372)
        Me.btnDeleteArtifact.Name = "btnDeleteArtifact"
        Me.btnDeleteArtifact.Size = New System.Drawing.Size(161, 23)
        Me.btnDeleteArtifact.TabIndex = 14
        Me.btnDeleteArtifact.Text = "Delete Artifact"
        Me.btnDeleteArtifact.UseVisualStyleBackColor = True
        '
        'btnLoadArtifact
        '
        Me.btnLoadArtifact.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLoadArtifact.Location = New System.Drawing.Point(945, 372)
        Me.btnLoadArtifact.Name = "btnLoadArtifact"
        Me.btnLoadArtifact.Size = New System.Drawing.Size(161, 23)
        Me.btnLoadArtifact.TabIndex = 15
        Me.btnLoadArtifact.Text = "Load Record"
        Me.btnLoadArtifact.UseVisualStyleBackColor = True
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel4.Location = New System.Drawing.Point(1112, 49)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(82, 369)
        Me.Panel4.TabIndex = 16
        '
        'btnConnect
        '
        Me.btnConnect.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnConnect.Location = New System.Drawing.Point(88, 65)
        Me.btnConnect.Name = "btnConnect"
        Me.btnConnect.Size = New System.Drawing.Size(161, 23)
        Me.btnConnect.TabIndex = 17
        Me.btnConnect.Text = "Connect"
        Me.btnConnect.UseVisualStyleBackColor = True
        '
        'btnCreate
        '
        Me.btnCreate.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCreate.Location = New System.Drawing.Point(284, 65)
        Me.btnCreate.Name = "btnCreate"
        Me.btnCreate.Size = New System.Drawing.Size(161, 23)
        Me.btnCreate.TabIndex = 18
        Me.btnCreate.Text = "Create"
        Me.btnCreate.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ClientSize = New System.Drawing.Size(1194, 467)
        Me.Controls.Add(Me.btnCreate)
        Me.Controls.Add(Me.btnConnect)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.btnLoadArtifact)
        Me.Controls.Add(Me.btnDeleteArtifact)
        Me.Controls.Add(Me.btnUpdateArtifact)
        Me.Controls.Add(Me.btnSaveArtifact)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cmbCondition)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.cmbConditioon)
        Me.Controls.Add(Me.txtYearDiscovered)
        Me.Controls.Add(Me.txtOriginalCountry)
        Me.Controls.Add(Me.txtArtifactName)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.cmbCondition, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtArtifactName As TextBox
    Friend WithEvents txtOriginalCountry As TextBox
    Friend WithEvents txtYearDiscovered As TextBox
    Friend WithEvents cmbConditioon As ComboBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents cmbCondition As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents btnSaveArtifact As Button
    Friend WithEvents btnUpdateArtifact As Button
    Friend WithEvents btnDeleteArtifact As Button
    Friend WithEvents btnLoadArtifact As Button
    Friend WithEvents Panel4 As Panel
    Friend WithEvents btnConnect As Button
    Friend WithEvents btnCreate As Button
End Class
