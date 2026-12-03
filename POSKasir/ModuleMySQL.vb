Imports MySql.Data.MySqlClient

Public Module ModuleMySQL
    Public connString As String = "server=localhost;database=db_user_app;uid=root;pwd=;"

    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(connString)
    End Function
End Module