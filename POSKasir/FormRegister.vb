Imports MySql.Data.MySqlClient
Public Class FormRegister
    Private Sub FormRegister_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbRole.Items.Clear()
        cmbRole.Items.Add("Admin")
        cmbRole.Items.Add("User")
        cmbRole.SelectedIndex = 0
    End Sub
    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Dim username As String = txtRegUsername.Text.Trim()
        Dim password As String = txtRegPassword.Text.Trim()
        Dim role As String = cmbRole.SelectedItem.ToString().Trim()

        If username = "" OrElse password = "" Then
            MessageBox.Show("Username dan Password tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "INSERT INTO users (username, password, role) VALUES (@user, @pass, @role)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@user", username)
                    cmd.Parameters.AddWithValue("@pass", password)
                    cmd.Parameters.AddWithValue("@role", role)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Registrasi berhasil! Silakan login.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            FormLogin.Show()
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal mendaftar (Username mungkin sudah digunakan): " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        FormLogin.Show()
        Me.Close()
    End Sub

    Private Sub TxtU(sender As Object, e As EventArgs) Handles txtRegUsername.Enter

    End Sub
End Class