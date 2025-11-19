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
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.GrSuppElements = New System.Windows.Forms.GroupBox()
        Me.from = New System.Windows.Forms.CheckBox()
        Me.frit = New System.Windows.Forms.CheckBox()
        Me.dess = New System.Windows.Forms.CheckBox()
        Me.rdpizza = New System.Windows.Forms.RadioButton()
        Me.rdburger = New System.Windows.Forms.RadioButton()
        Me.rdpates = New System.Windows.Forms.RadioButton()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lstboison = New System.Windows.Forms.ListBox()
        Me.annu = New System.Windows.Forms.Button()
        Me.btn_commander_click = New System.Windows.Forms.Button()
        Me.lblAfficher = New System.Windows.Forms.Label()
        Me.GrSuppElements.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GrSuppElements
        '
        Me.GrSuppElements.Controls.Add(Me.from)
        Me.GrSuppElements.Controls.Add(Me.frit)
        Me.GrSuppElements.Controls.Add(Me.dess)
        Me.GrSuppElements.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GrSuppElements.Location = New System.Drawing.Point(87, 298)
        Me.GrSuppElements.Name = "GrSuppElements"
        Me.GrSuppElements.Size = New System.Drawing.Size(200, 150)
        Me.GrSuppElements.TabIndex = 4
        Me.GrSuppElements.TabStop = False
        Me.GrSuppElements.Text = "Supplement"
        '
        'from
        '
        Me.from.AutoSize = True
        Me.from.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.from.Location = New System.Drawing.Point(26, 45)
        Me.from.Name = "from"
        Me.from.Size = New System.Drawing.Size(119, 29)
        Me.from.TabIndex = 5
        Me.from.Text = "Fromage"
        Me.from.UseVisualStyleBackColor = True
        '
        'frit
        '
        Me.frit.AutoSize = True
        Me.frit.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.frit.Location = New System.Drawing.Point(26, 80)
        Me.frit.Name = "frit"
        Me.frit.Size = New System.Drawing.Size(88, 29)
        Me.frit.TabIndex = 6
        Me.frit.Text = "Frites"
        Me.frit.UseVisualStyleBackColor = True
        '
        'dess
        '
        Me.dess.AutoSize = True
        Me.dess.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dess.Location = New System.Drawing.Point(26, 115)
        Me.dess.Name = "dess"
        Me.dess.Size = New System.Drawing.Size(108, 29)
        Me.dess.TabIndex = 7
        Me.dess.Text = "Dessert"
        Me.dess.UseVisualStyleBackColor = True
        '
        'rdpizza
        '
        Me.rdpizza.AutoSize = True
        Me.rdpizza.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdpizza.Location = New System.Drawing.Point(28, 101)
        Me.rdpizza.Name = "rdpizza"
        Me.rdpizza.Size = New System.Drawing.Size(86, 29)
        Me.rdpizza.TabIndex = 8
        Me.rdpizza.TabStop = True
        Me.rdpizza.Text = "Pizza"
        Me.rdpizza.UseVisualStyleBackColor = True
        '
        'rdburger
        '
        Me.rdburger.AutoSize = True
        Me.rdburger.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdburger.Location = New System.Drawing.Point(28, 49)
        Me.rdburger.Name = "rdburger"
        Me.rdburger.Size = New System.Drawing.Size(97, 29)
        Me.rdburger.TabIndex = 9
        Me.rdburger.TabStop = True
        Me.rdburger.Text = "Burger"
        Me.rdburger.UseVisualStyleBackColor = True
        '
        'rdpates
        '
        Me.rdpates.AutoSize = True
        Me.rdpates.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdpates.Location = New System.Drawing.Point(28, 156)
        Me.rdpates.Name = "rdpates"
        Me.rdpates.Size = New System.Drawing.Size(88, 29)
        Me.rdpates.TabIndex = 10
        Me.rdpates.TabStop = True
        Me.rdpates.Text = "Pates"
        Me.rdpates.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.rdburger)
        Me.GroupBox2.Controls.Add(Me.rdpates)
        Me.GroupBox2.Controls.Add(Me.rdpizza)
        Me.GroupBox2.Location = New System.Drawing.Point(87, 41)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(200, 227)
        Me.GroupBox2.TabIndex = 11
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "GroupBox2"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(478, 41)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(89, 25)
        Me.Label1.TabIndex = 12
        Me.Label1.Text = "Boisson"
        '
        'lstboison
        '
        Me.lstboison.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstboison.FormattingEnabled = True
        Me.lstboison.ItemHeight = 25
        Me.lstboison.Location = New System.Drawing.Point(573, 41)
        Me.lstboison.Name = "lstboison"
        Me.lstboison.Size = New System.Drawing.Size(120, 79)
        Me.lstboison.TabIndex = 13
        '
        'annu
        '
        Me.annu.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.annu.Location = New System.Drawing.Point(618, 384)
        Me.annu.Name = "annu"
        Me.annu.Size = New System.Drawing.Size(115, 39)
        Me.annu.TabIndex = 14
        Me.annu.Text = "Annuler"
        Me.annu.UseVisualStyleBackColor = True
        '
        'btn_commander_click
        '
        Me.btn_commander_click.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_commander_click.Location = New System.Drawing.Point(449, 384)
        Me.btn_commander_click.Name = "btn_commander_click"
        Me.btn_commander_click.Size = New System.Drawing.Size(163, 39)
        Me.btn_commander_click.TabIndex = 15
        Me.btn_commander_click.Text = "Commander"
        Me.btn_commander_click.UseVisualStyleBackColor = True
        '
        'lblAfficher
        '
        Me.lblAfficher.AutoSize = True
        Me.lblAfficher.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAfficher.Location = New System.Drawing.Point(586, 243)
        Me.lblAfficher.Name = "lblAfficher"
        Me.lblAfficher.Size = New System.Drawing.Size(0, 25)
        Me.lblAfficher.TabIndex = 16
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblAfficher)
        Me.Controls.Add(Me.btn_commander_click)
        Me.Controls.Add(Me.annu)
        Me.Controls.Add(Me.lstboison)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GrSuppElements)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.GrSuppElements.ResumeLayout(False)
        Me.GrSuppElements.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents GrSuppElements As GroupBox
    Friend WithEvents from As CheckBox
    Friend WithEvents frit As CheckBox
    Friend WithEvents dess As CheckBox
    Friend WithEvents rdpizza As RadioButton
    Friend WithEvents rdburger As RadioButton
    Friend WithEvents rdpates As RadioButton
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lstboison As ListBox
    Friend WithEvents annu As Button
    Friend WithEvents btn_commander_click As Button
    Friend WithEvents lblAfficher As Label
End Class
