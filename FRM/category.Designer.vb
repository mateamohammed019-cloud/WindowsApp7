<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class category
    Inherits master

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.pic = New DevExpress.XtraEditors.PictureEdit()
        Me.NAME = New DevExpress.XtraEditors.LabelControl()
        Me.ID = New DevExpress.XtraEditors.LabelControl()
        Me.CATEGORY_NAME = New DevExpress.XtraEditors.TextEdit()
        Me.TextEdit1 = New DevExpress.XtraEditors.TextEdit()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.DESCRIBE = New DevExpress.XtraEditors.TextEdit()
        Me.BehaviorManager1 = New DevExpress.Utils.Behaviors.BehaviorManager(Me.components)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.pic.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CATEGORY_NAME.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextEdit1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.DESCRIBE.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BehaviorManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Bar3
        '
        Me.Bar3.BarAppearance.Normal.BackColor = System.Drawing.Color.Transparent
        Me.Bar3.BarAppearance.Normal.BorderColor = System.Drawing.Color.Black
        Me.Bar3.BarAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bar3.BarAppearance.Normal.Options.UseBackColor = True
        Me.Bar3.BarAppearance.Normal.Options.UseBorderColor = True
        Me.Bar3.BarAppearance.Normal.Options.UseFont = True
        Me.Bar3.OptionsBar.MultiLine = True
        Me.Bar3.OptionsBar.UseWholeRow = True
        '
        'Bar4
        '
        Me.Bar4.OptionsBar.AllowQuickCustomization = False
        Me.Bar4.OptionsBar.DrawDragBorder = False
        Me.Bar4.OptionsBar.UseWholeRow = True
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.SimpleButton1)
        Me.GroupControl1.Controls.Add(Me.pic)
        Me.GroupControl1.Controls.Add(Me.NAME)
        Me.GroupControl1.Controls.Add(Me.ID)
        Me.GroupControl1.Controls.Add(Me.CATEGORY_NAME)
        Me.GroupControl1.Controls.Add(Me.TextEdit1)
        Me.GroupControl1.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupControl1.Location = New System.Drawing.Point(0, 25)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(720, 272)
        Me.GroupControl1.TabIndex = 4
        Me.GroupControl1.Text = "GroupControl1"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Location = New System.Drawing.Point(32, 215)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(273, 39)
        Me.SimpleButton1.TabIndex = 3
        Me.SimpleButton1.Text = "اختيار صورة"
        '
        'pic
        '
        Me.pic.Location = New System.Drawing.Point(32, 40)
        Me.pic.Name = "pic"
        Me.pic.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.[Auto]
        Me.pic.Size = New System.Drawing.Size(273, 169)
        Me.pic.TabIndex = 2
        '
        'NAME
        '
        Me.NAME.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NAME.Appearance.Options.UseFont = True
        Me.NAME.Location = New System.Drawing.Point(627, 102)
        Me.NAME.Name = "NAME"
        Me.NAME.Size = New System.Drawing.Size(33, 16)
        Me.NAME.TabIndex = 1
        Me.NAME.Text = "الاسم"
        '
        'ID
        '
        Me.ID.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ID.Appearance.Options.UseFont = True
        Me.ID.Location = New System.Drawing.Point(627, 58)
        Me.ID.Name = "ID"
        Me.ID.Size = New System.Drawing.Size(26, 16)
        Me.ID.TabIndex = 1
        Me.ID.Text = "الكود"
        '
        'CATEGORY_NAME
        '
        Me.CATEGORY_NAME.Location = New System.Drawing.Point(345, 99)
        Me.CATEGORY_NAME.Name = "CATEGORY_NAME"
        Me.CATEGORY_NAME.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CATEGORY_NAME.Properties.Appearance.Options.UseFont = True
        Me.CATEGORY_NAME.Size = New System.Drawing.Size(254, 24)
        Me.CATEGORY_NAME.TabIndex = 0
        '
        'TextEdit1
        '
        Me.TextEdit1.Location = New System.Drawing.Point(345, 55)
        Me.TextEdit1.Name = "TextEdit1"
        Me.TextEdit1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextEdit1.Properties.Appearance.Options.UseFont = True
        Me.TextEdit1.Size = New System.Drawing.Size(254, 24)
        Me.TextEdit1.TabIndex = 0
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.DESCRIBE)
        Me.GroupControl2.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupControl2.Location = New System.Drawing.Point(0, 297)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(720, 126)
        Me.GroupControl2.TabIndex = 5
        Me.GroupControl2.Text = "الوصف"
        '
        'DESCRIBE
        '
        Me.DESCRIBE.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DESCRIBE.Location = New System.Drawing.Point(2, 20)
        Me.DESCRIBE.Name = "DESCRIBE"
        Me.DESCRIBE.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DESCRIBE.Properties.Appearance.Options.UseFont = True
        Me.DESCRIBE.Properties.Appearance.Options.UseTextOptions = True
        Me.DESCRIBE.Properties.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
        Me.DESCRIBE.Properties.AutoHeight = False
        Me.DESCRIBE.Size = New System.Drawing.Size(716, 104)
        Me.DESCRIBE.TabIndex = 0
        '
        'category
        '
        Me.Appearance.BackColor = System.Drawing.Color.White
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(720, 619)
        Me.Controls.Add(Me.GroupControl2)
        Me.Controls.Add(Me.GroupControl1)
        Me.Text = "category"
        Me.Controls.SetChildIndex(Me.GroupControl1, 0)
        Me.Controls.SetChildIndex(Me.GroupControl2, 0)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.pic.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CATEGORY_NAME.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextEdit1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.DESCRIBE.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BehaviorManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents NAME As DevExpress.XtraEditors.LabelControl
    Friend WithEvents ID As DevExpress.XtraEditors.LabelControl
    Friend WithEvents CATEGORY_NAME As DevExpress.XtraEditors.TextEdit
    Friend WithEvents TextEdit1 As DevExpress.XtraEditors.TextEdit
    Friend WithEvents pic As DevExpress.XtraEditors.PictureEdit
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents DESCRIBE As DevExpress.XtraEditors.TextEdit
    Friend WithEvents BehaviorManager1 As DevExpress.Utils.Behaviors.BehaviorManager
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
End Class
