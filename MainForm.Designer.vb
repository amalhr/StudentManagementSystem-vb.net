'
' Created by SharpDevelop.
' User: amelh
' Date: 12/19/2025
' Time: 3:40 PM
' 
' To change this template use Tools | Options | Coding | Edit Standard Headers.
'
Partial Class MainForm
	Inherits System.Windows.Forms.Form
	
	''' <summary>
	''' Designer variable used to keep track of non-visual components.
	''' </summary>
	Private components As System.ComponentModel.IContainer
	
	''' <summary>
	''' Disposes resources used by the form.
	''' </summary>
	''' <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
	Protected Overrides Sub Dispose(ByVal disposing As Boolean)
		If disposing Then
			If components IsNot Nothing Then
				components.Dispose()
			End If
		End If
		MyBase.Dispose(disposing)
	End Sub
	
	''' <summary>
	''' This method is required for Windows Forms designer support.
	''' Do not change the method contents inside the source code editor. The Forms designer might
	''' not be able to load this method if it was changed manually.
	''' </summary>
	Private Sub InitializeComponent()
		Me.txtId = New System.Windows.Forms.TextBox()
		Me.txtName = New System.Windows.Forms.TextBox()
		Me.txtAge = New System.Windows.Forms.TextBox()
		Me.btnAdd = New System.Windows.Forms.Button()
		Me.btnDelete = New System.Windows.Forms.Button()
		Me.btnSearch = New System.Windows.Forms.Button()
		Me.ListBox1 = New System.Windows.Forms.ListBox()
		Me.txtSearch = New System.Windows.Forms.TextBox()
		Me.SuspendLayout
		'
		'txtId
		'
		Me.txtId.Location = New System.Drawing.Point(107, 138)
		Me.txtId.Name = "txtId"
		Me.txtId.Size = New System.Drawing.Size(119, 22)
		Me.txtId.TabIndex = 0
		'
		'txtName
		'
		Me.txtName.Location = New System.Drawing.Point(107, 196)
		Me.txtName.Name = "txtName"
		Me.txtName.Size = New System.Drawing.Size(119, 22)
		Me.txtName.TabIndex = 1
		'
		'txtAge
		'
		Me.txtAge.Location = New System.Drawing.Point(107, 243)
		Me.txtAge.Name = "txtAge"
		Me.txtAge.Size = New System.Drawing.Size(121, 22)
		Me.txtAge.TabIndex = 2
		'
		'btnAdd
		'
		Me.btnAdd.Location = New System.Drawing.Point(694, 210)
		Me.btnAdd.Name = "btnAdd"
		Me.btnAdd.Size = New System.Drawing.Size(116, 36)
		Me.btnAdd.TabIndex = 3
		Me.btnAdd.Text = "AddStudent"
		Me.btnAdd.UseVisualStyleBackColor = true
		AddHandler Me.btnAdd.Click, AddressOf Me.BtnAddClick
		'
		'btnDelete
		'
		Me.btnDelete.Location = New System.Drawing.Point(694, 131)
		Me.btnDelete.Name = "btnDelete"
		Me.btnDelete.Size = New System.Drawing.Size(116, 36)
		Me.btnDelete.TabIndex = 4
		Me.btnDelete.Text = "DeleteStudent"
		Me.btnDelete.UseVisualStyleBackColor = true
		AddHandler Me.btnDelete.Click, AddressOf Me.BtnDeleteClick
		'
		'btnSearch
		'
		Me.btnSearch.Location = New System.Drawing.Point(694, 55)
		Me.btnSearch.Name = "btnSearch"
		Me.btnSearch.Size = New System.Drawing.Size(116, 36)
		Me.btnSearch.TabIndex = 5
		Me.btnSearch.Text = "SearchStudent"
		Me.btnSearch.UseVisualStyleBackColor = true
		AddHandler Me.btnSearch.Click, AddressOf Me.BtnSearchClick
		'
		'ListBox1
		'
		Me.ListBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 19.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.ListBox1.FormattingEnabled = true
		Me.ListBox1.ItemHeight = 38
		Me.ListBox1.Location = New System.Drawing.Point(338, 55)
		Me.ListBox1.Name = "ListBox1"
		Me.ListBox1.Size = New System.Drawing.Size(227, 232)
		Me.ListBox1.TabIndex = 6
		'
		'txtSearch
		'
		Me.txtSearch.Location = New System.Drawing.Point(107, 291)
		Me.txtSearch.Name = "txtSearch"
		Me.txtSearch.Size = New System.Drawing.Size(121, 22)
		Me.txtSearch.TabIndex = 7
		'
		'MainForm
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(8!, 16!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(943, 517)
		Me.Controls.Add(Me.txtSearch)
		Me.Controls.Add(Me.ListBox1)
		Me.Controls.Add(Me.btnSearch)
		Me.Controls.Add(Me.btnDelete)
		Me.Controls.Add(Me.btnAdd)
		Me.Controls.Add(Me.txtAge)
		Me.Controls.Add(Me.txtName)
		Me.Controls.Add(Me.txtId)
		Me.Name = "MainForm"
		Me.Text = "StudentManagementSystem"
		Me.ResumeLayout(false)
		Me.PerformLayout
	End Sub
	Private txtSearch As System.Windows.Forms.TextBox
	Private ListBox1 As System.Windows.Forms.ListBox
	Private btnSearch As System.Windows.Forms.Button
	Private btnDelete As System.Windows.Forms.Button
	Private btnAdd As System.Windows.Forms.Button
	Private txtAge As System.Windows.Forms.TextBox
	Private txtName As System.Windows.Forms.TextBox
	Private txtId As System.Windows.Forms.TextBox
End Class
