Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class InterfaceWindow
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(InterfaceWindow))
        Me.MenuBar = New System.Windows.Forms.MenuStrip()
        Me.ProgramMainMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.InformationMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.ProgramMenuSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.QuitMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.KeyMainMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.DeleteKeyMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.NewKeyMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.ValueMainMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.DeleteValueMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.ModifyValueMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.NewValueMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.SplitContainer = New System.Windows.Forms.SplitContainer()
        Me.KeyInformationBox = New System.Windows.Forms.TextBox()
        Me.KeyListBox = New System.Windows.Forms.ListBox()
        Me.ValueTableBox = New System.Windows.Forms.DataGridView()
        Me.TypeColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NameColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.KeyPathBox = New System.Windows.Forms.TextBox()
        Me.MenuBar.SuspendLayout()
        CType(Me.SplitContainer, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer.Panel1.SuspendLayout()
        Me.SplitContainer.Panel2.SuspendLayout()
        Me.SplitContainer.SuspendLayout()
        CType(Me.ValueTableBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuBar
        '
        Me.MenuBar.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ProgramMainMenu, Me.KeyMainMenu, Me.ValueMainMenu})
        Me.MenuBar.Location = New System.Drawing.Point(0, 0)
        Me.MenuBar.Name = "MenuBar"
        Me.MenuBar.Padding = New System.Windows.Forms.Padding(4, 2, 0, 2)
        Me.MenuBar.Size = New System.Drawing.Size(1010, 24)
        Me.MenuBar.TabIndex = 1
        Me.MenuBar.Text = "MenuStrip1"
        '
        'ProgramMainMenu
        '
        Me.ProgramMainMenu.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.InformationMenu, Me.ProgramMenuSeparator1, Me.QuitMenu})
        Me.ProgramMainMenu.Name = "ProgramMainMenu"
        Me.ProgramMainMenu.Size = New System.Drawing.Size(65, 20)
        Me.ProgramMainMenu.Text = "&Program"
        '
        'InformationMenu
        '
        Me.InformationMenu.Name = "InformationMenu"
        Me.InformationMenu.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.I), System.Windows.Forms.Keys)
        Me.InformationMenu.Size = New System.Drawing.Size(174, 22)
        Me.InformationMenu.Text = "&Information"
        '
        'ProgramMenuSeparator1
        '
        Me.ProgramMenuSeparator1.Name = "ProgramMenuSeparator1"
        Me.ProgramMenuSeparator1.Size = New System.Drawing.Size(171, 6)
        '
        'QuitMenu
        '
        Me.QuitMenu.Name = "QuitMenu"
        Me.QuitMenu.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Q), System.Windows.Forms.Keys)
        Me.QuitMenu.Size = New System.Drawing.Size(174, 22)
        Me.QuitMenu.Text = "&Quit"
        '
        'KeyMainMenu
        '
        Me.KeyMainMenu.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DeleteKeyMenu, Me.NewKeyMenu})
        Me.KeyMainMenu.Name = "KeyMainMenu"
        Me.KeyMainMenu.Size = New System.Drawing.Size(38, 20)
        Me.KeyMainMenu.Text = "&Key"
        '
        'DeleteKeyMenu
        '
        Me.DeleteKeyMenu.Name = "DeleteKeyMenu"
        Me.DeleteKeyMenu.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.D), System.Windows.Forms.Keys)
        Me.DeleteKeyMenu.Size = New System.Drawing.Size(171, 22)
        Me.DeleteKeyMenu.Text = "&Delete Key"
        '
        'NewKeyMenu
        '
        Me.NewKeyMenu.Name = "NewKeyMenu"
        Me.NewKeyMenu.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.K), System.Windows.Forms.Keys)
        Me.NewKeyMenu.Size = New System.Drawing.Size(171, 22)
        Me.NewKeyMenu.Text = "&New Key"
        '
        'ValueMainMenu
        '
        Me.ValueMainMenu.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DeleteValueMenu, Me.ModifyValueMenu, Me.NewValueMenu})
        Me.ValueMainMenu.Name = "ValueMainMenu"
        Me.ValueMainMenu.Size = New System.Drawing.Size(47, 20)
        Me.ValueMainMenu.Text = "&Value"
        '
        'DeleteValueMenu
        '
        Me.DeleteValueMenu.Name = "DeleteValueMenu"
        Me.DeleteValueMenu.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.R), System.Windows.Forms.Keys)
        Me.DeleteValueMenu.Size = New System.Drawing.Size(188, 22)
        Me.DeleteValueMenu.Text = "&Delete Value"
        '
        'ModifyValueMenu
        '
        Me.ModifyValueMenu.Name = "ModifyValueMenu"
        Me.ModifyValueMenu.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.M), System.Windows.Forms.Keys)
        Me.ModifyValueMenu.Size = New System.Drawing.Size(188, 22)
        Me.ModifyValueMenu.Text = "&Modify Value"
        '
        'NewValueMenu
        '
        Me.NewValueMenu.Name = "NewValueMenu"
        Me.NewValueMenu.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.V), System.Windows.Forms.Keys)
        Me.NewValueMenu.Size = New System.Drawing.Size(188, 22)
        Me.NewValueMenu.Text = "&New Value"
        '
        'SplitContainer
        '
        Me.SplitContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer.Location = New System.Drawing.Point(0, 24)
        Me.SplitContainer.Name = "SplitContainer"
        '
        'SplitContainer.Panel1
        '
        Me.SplitContainer.Panel1.Controls.Add(Me.KeyInformationBox)
        Me.SplitContainer.Panel1.Controls.Add(Me.KeyListBox)
        '
        'SplitContainer.Panel2
        '
        Me.SplitContainer.Panel2.Controls.Add(Me.ValueTableBox)
        Me.SplitContainer.Size = New System.Drawing.Size(1010, 477)
        Me.SplitContainer.SplitterDistance = 519
        Me.SplitContainer.TabIndex = 2
        '
        'KeyInformationBox
        '
        Me.KeyInformationBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.KeyInformationBox.Location = New System.Drawing.Point(12, 421)
        Me.KeyInformationBox.Name = "KeyInformationBox"
        Me.KeyInformationBox.ReadOnly = True
        Me.KeyInformationBox.Size = New System.Drawing.Size(496, 20)
        Me.KeyInformationBox.TabIndex = 2
        '
        'KeyListBox
        '
        Me.KeyListBox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.KeyListBox.FormattingEnabled = True
        Me.KeyListBox.Location = New System.Drawing.Point(12, 12)
        Me.KeyListBox.Name = "KeyListBox"
        Me.KeyListBox.Size = New System.Drawing.Size(496, 394)
        Me.KeyListBox.TabIndex = 0
        '
        'ValueTableBox
        '
        Me.ValueTableBox.AllowUserToAddRows = False
        Me.ValueTableBox.AllowUserToDeleteRows = False
        Me.ValueTableBox.AllowUserToResizeColumns = False
        Me.ValueTableBox.AllowUserToResizeRows = False
        Me.ValueTableBox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ValueTableBox.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ValueTableBox.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.TypeColumn, Me.NameColumn, Me.DataColumn})
        Me.ValueTableBox.Location = New System.Drawing.Point(13, 12)
        Me.ValueTableBox.MultiSelect = False
        Me.ValueTableBox.Name = "ValueTableBox"
        Me.ValueTableBox.ReadOnly = True
        Me.ValueTableBox.RowHeadersVisible = False
        Me.ValueTableBox.RowHeadersWidth = 51
        Me.ValueTableBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.ValueTableBox.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.ValueTableBox.Size = New System.Drawing.Size(460, 429)
        Me.ValueTableBox.TabIndex = 1
        '
        'TypeColumn
        '
        Me.TypeColumn.Frozen = True
        Me.TypeColumn.HeaderText = "Type:"
        Me.TypeColumn.MinimumWidth = 6
        Me.TypeColumn.Name = "TypeColumn"
        Me.TypeColumn.ReadOnly = True
        Me.TypeColumn.Width = 125
        '
        'NameColumn
        '
        Me.NameColumn.Frozen = True
        Me.NameColumn.HeaderText = "Name:"
        Me.NameColumn.MinimumWidth = 6
        Me.NameColumn.Name = "NameColumn"
        Me.NameColumn.ReadOnly = True
        Me.NameColumn.Width = 125
        '
        'DataColumn
        '
        Me.DataColumn.Frozen = True
        Me.DataColumn.HeaderText = "Data:"
        Me.DataColumn.MinimumWidth = 6
        Me.DataColumn.Name = "DataColumn"
        Me.DataColumn.ReadOnly = True
        Me.DataColumn.Width = 125
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.KeyPathBox)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 472)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1010, 29)
        Me.Panel1.TabIndex = 8
        '
        'KeyPathBox
        '
        Me.KeyPathBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.KeyPathBox.Location = New System.Drawing.Point(12, 4)
        Me.KeyPathBox.Name = "KeyPathBox"
        Me.KeyPathBox.ReadOnly = True
        Me.KeyPathBox.Size = New System.Drawing.Size(986, 20)
        Me.KeyPathBox.TabIndex = 3
        '
        'InterfaceWindow
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1010, 501)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.SplitContainer)
        Me.Controls.Add(Me.MenuBar)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MainMenuStrip = Me.MenuBar
        Me.Name = "InterfaceWindow"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.MenuBar.ResumeLayout(False)
        Me.MenuBar.PerformLayout()
        Me.SplitContainer.Panel1.ResumeLayout(False)
        Me.SplitContainer.Panel1.PerformLayout()
        Me.SplitContainer.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer.ResumeLayout(False)
        CType(Me.ValueTableBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MenuBar As MenuStrip
    Friend WithEvents ProgramMainMenu As ToolStripMenuItem
    Friend WithEvents KeyMainMenu As ToolStripMenuItem
    Friend WithEvents ValueMainMenu As ToolStripMenuItem
    Friend WithEvents InformationMenu As ToolStripMenuItem
    Friend WithEvents ProgramMenuSeparator1 As ToolStripSeparator
    Friend WithEvents QuitMenu As ToolStripMenuItem
    Friend WithEvents DeleteKeyMenu As ToolStripMenuItem
    Friend WithEvents NewKeyMenu As ToolStripMenuItem
    Friend WithEvents DeleteValueMenu As ToolStripMenuItem
    Friend WithEvents ModifyValueMenu As ToolStripMenuItem
    Friend WithEvents NewValueMenu As ToolStripMenuItem
    Friend WithEvents SplitContainer As SplitContainer
    Friend WithEvents ValueTableBox As DataGridView
    Friend WithEvents Panel1 As Panel
    Friend WithEvents KeyPathBox As TextBox
    Friend WithEvents KeyInformationBox As TextBox
    Friend WithEvents KeyListBox As ListBox
    Friend WithEvents TypeColumn As DataGridViewTextBoxColumn
    Friend WithEvents NameColumn As DataGridViewTextBoxColumn
    Friend WithEvents DataColumn As DataGridViewTextBoxColumn
End Class
