Imports MySql.Data.MySqlClient

Public Class FormDashboard
    Private loggedInUser As String
    Private loggedInRole As String

    Public Sub New(username As String, role As String)
        InitializeComponent()
        loggedInUser = username
        loggedInRole = role
    End Sub

    Private Sub FormDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblWelcome.Text = "Selamat datang, "
        lblUserInfo.Text = loggedInUser & " (" & loggedInRole & ")"
        LoadDataUsers()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnToLogout.Click
        Dim result As DialogResult = MessageBox.Show("Apakah Anda yakin ingin logout?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            FormLogin.Show()
            Me.Close()
        End If
    End Sub

    Private Sub LoadDataUsers()
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "SELECT id, username, role FROM users"

                Using cmd As New MySqlCommand(query, conn)
                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)

                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub lblKasir_Click(sender As Object, e As EventArgs) Handles lblKasir.Click
        PanelKasir.Visible = True
        PanelProduk.Visible = False
        PanelKaryawan.Visible = False
        PanelTransaksi.Visible = False
    End Sub

    Private Sub lblProduk_Click(sender As Object, e As EventArgs) Handles lblProduk.Click
        PanelKasir.Visible = False
        PanelProduk.Visible = True
        PanelKaryawan.Visible = False
        PanelTransaksi.Visible = False
    End Sub

    Private Sub lblKaryawan_Click(sender As Object, e As EventArgs) Handles lblKaryawan.Click
        PanelKasir.Visible = False
        PanelProduk.Visible = False
        PanelKaryawan.Visible = True
        PanelTransaksi.Visible = False
    End Sub

    Private Sub lblTransaksi_Click(sender As Object, e As EventArgs) Handles lblTransaksi.Click
        PanelKasir.Visible = False
        PanelProduk.Visible = False
        PanelKaryawan.Visible = False
        PanelTransaksi.Visible = True
    End Sub
End Class