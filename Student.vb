Public Class Student
    Private _id As Integer
    Private _name As String
    Private _age As Integer

    Public Sub New(id As Integer, name As String, age As Integer)
        _id = id
        _name = name
        _age = age
    End Sub

    Public Property Id As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property

    Public Property Name As String
        Get
            Return _name
        End Get
        Set(value As String)
            _name = value
        End Set
    End Property

    Public Property Age As Integer
        Get
            Return _age
        End Get
        Set(value As Integer)
            _age = value
        End Set
    End Property

    Public Overrides Function ToString() As String
        Return Id & " - " & Name & " - " & Age & " years"
    End Function
End Class
