<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class grid_items
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim GridLevelNode1 As DevExpress.XtraGrid.GridLevelNode = New DevExpress.XtraGrid.GridLevelNode()
        Me.GridControl1 = New DevExpress.XtraGrid.GridControl()
        Me.LayoutView1 = New DevExpress.XtraGrid.Views.Layout.LayoutView()
        Me.pic = New DevExpress.XtraGrid.Columns.LayoutViewColumn()
        Me.id = New DevExpress.XtraGrid.Columns.LayoutViewColumn()
        Me.name = New DevExpress.XtraGrid.Columns.LayoutViewColumn()
        Me.price_sale = New DevExpress.XtraGrid.Columns.LayoutViewColumn()
        Me.price_pur = New DevExpress.XtraGrid.Columns.LayoutViewColumn()
        Me.LayoutViewCard1 = New DevExpress.XtraGrid.Views.Layout.LayoutViewCard()
        Me.layoutViewField_pic = New DevExpress.XtraGrid.Views.Layout.LayoutViewField()
        Me.layoutViewField_id = New DevExpress.XtraGrid.Views.Layout.LayoutViewField()
        Me.layoutViewField_name = New DevExpress.XtraGrid.Views.Layout.LayoutViewField()
        Me.layoutViewField_price_sale = New DevExpress.XtraGrid.Views.Layout.LayoutViewField()
        Me.layoutViewField_price_pur = New DevExpress.XtraGrid.Views.Layout.LayoutViewField()
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutViewCard1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutViewField_pic, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutViewField_id, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutViewField_name, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutViewField_price_sale, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutViewField_price_pur, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GridControl1
        '
        Me.GridControl1.Dock = System.Windows.Forms.DockStyle.Fill
        GridLevelNode1.RelationName = "Level1"
        Me.GridControl1.LevelTree.Nodes.AddRange(New DevExpress.XtraGrid.GridLevelNode() {GridLevelNode1})
        Me.GridControl1.Location = New System.Drawing.Point(0, 0)
        Me.GridControl1.MainView = Me.LayoutView1
        Me.GridControl1.Name = "GridControl1"
        Me.GridControl1.Size = New System.Drawing.Size(796, 607)
        Me.GridControl1.TabIndex = 0
        Me.GridControl1.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.LayoutView1})
        '
        'LayoutView1
        '
        Me.LayoutView1.CardMinSize = New System.Drawing.Size(488, 408)
        Me.LayoutView1.CardVertInterval = 0
        Me.LayoutView1.Columns.AddRange(New DevExpress.XtraGrid.Columns.LayoutViewColumn() {Me.pic, Me.id, Me.name, Me.price_sale, Me.price_pur})
        Me.LayoutView1.GridControl = Me.GridControl1
        Me.LayoutView1.Name = "LayoutView1"
        Me.LayoutView1.OptionsItemText.AlignMode = DevExpress.XtraGrid.Views.Layout.FieldTextAlignMode.AutoSize
        Me.LayoutView1.OptionsItemText.TextToControlDistance = 0
        Me.LayoutView1.OptionsView.ShowCardCaption = False
        Me.LayoutView1.OptionsView.ViewMode = DevExpress.XtraGrid.Views.Layout.LayoutViewMode.MultiRow
        Me.LayoutView1.TemplateCard = Me.LayoutViewCard1
        '
        'pic
        '
        Me.pic.Caption = "."
        Me.pic.FieldName = "pic"
        Me.pic.LayoutViewField = Me.layoutViewField_pic
        Me.pic.Name = "pic"
        '
        'id
        '
        Me.id.Caption = "الرقم"
        Me.id.FieldName = "id"
        Me.id.LayoutViewField = Me.layoutViewField_id
        Me.id.Name = "id"
        '
        'name
        '
        Me.name.Caption = "الاسم"
        Me.name.FieldName = "name"
        Me.name.LayoutViewField = Me.layoutViewField_name
        Me.name.Name = "name"
        '
        'price_sale
        '
        Me.price_sale.Caption = "سعر الشراء"
        Me.price_sale.FieldName = "price_sale"
        Me.price_sale.LayoutViewField = Me.layoutViewField_price_sale
        Me.price_sale.Name = "price_sale"
        '
        'price_pur
        '
        Me.price_pur.Caption = "سعر البيع"
        Me.price_pur.FieldName = "price_pur"
        Me.price_pur.LayoutViewField = Me.layoutViewField_price_pur
        Me.price_pur.Name = "price_pur"
        '
        'LayoutViewCard1
        '
        Me.LayoutViewCard1.CustomizationFormText = "TemplateCard"
        Me.LayoutViewCard1.GroupBordersVisible = False
        Me.LayoutViewCard1.HeaderButtonsLocation = DevExpress.Utils.GroupElementLocation.AfterText
        Me.LayoutViewCard1.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.layoutViewField_pic, Me.layoutViewField_id, Me.layoutViewField_name, Me.layoutViewField_price_sale, Me.layoutViewField_price_pur})
        Me.LayoutViewCard1.Name = "LayoutViewCard1"
        Me.LayoutViewCard1.OptionsItemText.TextToControlDistance = 0
        Me.LayoutViewCard1.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 5, 5, 5)
        Me.LayoutViewCard1.Text = "TemplateCard"
        Me.LayoutViewCard1.TextLocation = DevExpress.Utils.Locations.[Default]
        '
        'layoutViewField_pic
        '
        Me.layoutViewField_pic.EditorPreferredWidth = 460
        Me.layoutViewField_pic.ImageOptions.Alignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.layoutViewField_pic.Location = New System.Drawing.Point(0, 0)
        Me.layoutViewField_pic.Name = "layoutViewField_pic"
        Me.layoutViewField_pic.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 5, 5, 5)
        Me.layoutViewField_pic.Size = New System.Drawing.Size(478, 30)
        Me.layoutViewField_pic.TextLocation = DevExpress.Utils.Locations.Left
        Me.layoutViewField_pic.TextSize = New System.Drawing.Size(8, 13)
        '
        'layoutViewField_id
        '
        Me.layoutViewField_id.EditorPreferredWidth = 440
        Me.layoutViewField_id.Location = New System.Drawing.Point(0, 30)
        Me.layoutViewField_id.Name = "layoutViewField_id"
        Me.layoutViewField_id.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 5, 5, 5)
        Me.layoutViewField_id.Size = New System.Drawing.Size(478, 30)
        Me.layoutViewField_id.TextLocation = DevExpress.Utils.Locations.Left
        Me.layoutViewField_id.TextSize = New System.Drawing.Size(28, 13)
        '
        'layoutViewField_name
        '
        Me.layoutViewField_name.EditorPreferredWidth = 435
        Me.layoutViewField_name.Location = New System.Drawing.Point(0, 60)
        Me.layoutViewField_name.Name = "layoutViewField_name"
        Me.layoutViewField_name.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 5, 5, 5)
        Me.layoutViewField_name.Size = New System.Drawing.Size(478, 30)
        Me.layoutViewField_name.TextLocation = DevExpress.Utils.Locations.Left
        Me.layoutViewField_name.TextSize = New System.Drawing.Size(33, 13)
        '
        'layoutViewField_price_sale
        '
        Me.layoutViewField_price_sale.EditorPreferredWidth = 409
        Me.layoutViewField_price_sale.Location = New System.Drawing.Point(0, 90)
        Me.layoutViewField_price_sale.Name = "layoutViewField_price_sale"
        Me.layoutViewField_price_sale.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 5, 5, 5)
        Me.layoutViewField_price_sale.Size = New System.Drawing.Size(478, 30)
        Me.layoutViewField_price_sale.TextLocation = DevExpress.Utils.Locations.Left
        Me.layoutViewField_price_sale.TextSize = New System.Drawing.Size(59, 13)
        '
        'layoutViewField_price_pur
        '
        Me.layoutViewField_price_pur.EditorPreferredWidth = 419
        Me.layoutViewField_price_pur.Location = New System.Drawing.Point(0, 120)
        Me.layoutViewField_price_pur.Name = "layoutViewField_price_pur"
        Me.layoutViewField_price_pur.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 5, 5, 5)
        Me.layoutViewField_price_pur.Size = New System.Drawing.Size(478, 278)
        Me.layoutViewField_price_pur.TextLocation = DevExpress.Utils.Locations.Left
        Me.layoutViewField_price_pur.TextSize = New System.Drawing.Size(49, 13)
        '
        'grid_items
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(796, 607)
        Me.Controls.Add(Me.GridControl1)
        Me.Text = "grid_items"
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutViewCard1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutViewField_pic, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutViewField_id, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutViewField_name, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutViewField_price_sale, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutViewField_price_pur, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GridControl1 As DevExpress.XtraGrid.GridControl
    Friend WithEvents LayoutView1 As DevExpress.XtraGrid.Views.Layout.LayoutView
    Friend WithEvents pic As DevExpress.XtraGrid.Columns.LayoutViewColumn
    Friend WithEvents id As DevExpress.XtraGrid.Columns.LayoutViewColumn
    Friend WithEvents name As DevExpress.XtraGrid.Columns.LayoutViewColumn
    Friend WithEvents price_sale As DevExpress.XtraGrid.Columns.LayoutViewColumn
    Friend WithEvents price_pur As DevExpress.XtraGrid.Columns.LayoutViewColumn
    Friend WithEvents layoutViewField_pic As DevExpress.XtraGrid.Views.Layout.LayoutViewField
    Friend WithEvents layoutViewField_id As DevExpress.XtraGrid.Views.Layout.LayoutViewField
    Friend WithEvents layoutViewField_name As DevExpress.XtraGrid.Views.Layout.LayoutViewField
    Friend WithEvents layoutViewField_price_sale As DevExpress.XtraGrid.Views.Layout.LayoutViewField
    Friend WithEvents layoutViewField_price_pur As DevExpress.XtraGrid.Views.Layout.LayoutViewField
    Friend WithEvents LayoutViewCard1 As DevExpress.XtraGrid.Views.Layout.LayoutViewCard
End Class
