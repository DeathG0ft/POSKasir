Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient

Public Class FormLogin

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        If username = "" OrElse password = "" Then
            MessageBox.Show("Masukkan username dan password!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim roleUser As String = ""
        Dim IsLoginValid As Boolean = False

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "SELECT role FROM users WHERE username = @user AND password = @pass"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@user", username)
                    cmd.Parameters.AddWithValue("@pass", password)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            IsLoginValid = True
                            roleUser = reader("role").ToString()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Koneksi ke database gagal: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        If IsLoginValid Then
            MessageBox.Show("Login Berhasil! Selamat datang, " & username, "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Dim dashboard As New FormDashboard(username, roleUser)
            dashboard.Show()
            Me.Hide()
        Else
            MessageBox.Show("Username atau Password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btnToRegister_Click(sender As Object, e As EventArgs) Handles btnToRegister.Click
        FormRegister.Show()
        Me.Hide()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Login_Click(sender As Object, e As EventArgs) Handles Login.Click

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub TxtUsername_Enter(sender As Object, e As EventArgs) Handles txtUsername.Enter

    End Sub

    Private Sub TxtUsername_Leave(sender As Object, e As EventArgs) Handles txtUsername.Leave

    End Sub

    Private Sub TxtPassword_Enter(sender As Object, e As EventArgs) Handles txtPassword.Enter

    End Sub

    Private Sub TxtPassword_Leave(sender As Object, e As EventArgs) Handles txtPassword.Leave

    End Sub
End Class