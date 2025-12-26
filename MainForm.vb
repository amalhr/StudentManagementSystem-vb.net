Public Class MainForm
	Dim students As New List(Of student)
	
    Private Sub BtnAddClick(sender As Object, e As EventArgs) 
        Dim id As Integer = Integer.Parse(txtId.Text)
        Dim name As String = txtName.Text
        Dim age As Integer = Integer.Parse(txtAge.Text)

        Dim s As New Student(id, name, age)
        students.Add(s)

        ListBox1.Items.Add(s.ToString())
        ClearFields()
    End Sub

    Private Sub BtnDeleteClick(sender As Object, e As EventArgs) 
        If ListBox1.SelectedIndex <> -1 Then
            students.RemoveAt(ListBox1.SelectedIndex)
            ListBox1.Items.RemoveAt(ListBox1.SelectedIndex)
        End If
    End Sub

    Private Sub BtnSearchClick(sender As Object, e As EventArgs) 
        For Each s As Student In students
            If s.Name.ToLower() = txtSearch.Text.ToLower() Then
                MessageBox.Show(s.ToString())
                Exit For
            End If
        Next
    End Sub

    Private Sub ClearFields()
        txtId.Clear()
        txtName.Clear()
        txtAge.Clear()
    End Sub

End Class