Imports MySql.Data.MySqlClient
Imports System.Data

Public Class Form1

    Dim conn As MySqlConnection
    Dim COMMAND As MySqlCommand

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Optionally load data on form load if connection is established elsewhere
        ' LoadData()
    End Sub

    Private Sub btnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click
        conn = New MySqlConnection("server=localhost; userid=root; password=root; database=museum_db;")
        Try
            conn.Open()
            MessageBox.Show("Connection Successful")
            ' Optionally load data after successful connection
            LoadData()
        Catch ex As MySqlException
            MessageBox.Show("Connection Failed: " & ex.Message)
            If conn IsNot Nothing Then conn.Close()
        End Try
    End Sub

    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        Dim query As String = "INSERT INTO `museum_db`.`artifacts_tbl` (`artifact_name`, `country`, `year_found`,`condition` ) VALUES (@artifact_name, @country, @yearfound, @condition);"
        Try
            Using Conn As MySqlConnection = New MySqlConnection("server=localhost; userid=root; password=root; database=museum_db;")
                Conn.Open()
                Using cmd As New MySqlCommand(query, Conn)
                    cmd.Parameters.AddWithValue("@artifact_name", txtArtifactName.Text)
                    cmd.Parameters.AddWithValue("@country", (txtOriginalCountry.Text))
                    cmd.Parameters.AddWithValue("@yearfound", (txtYearDiscovered.Text))
                    cmd.Parameters.AddWithValue("@condition", cmbCondition.Text)

                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record Inserted Successfully")
                    ClearFields()
                    LoadData()
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub btnSaveArtifact_Click(sender As Object, e As EventArgs) Handles btnSaveArtifact.Click

        Dim query As String = "INSERT INTO `museum_db`.`artifacts_tbl` (`artifact_name`, `country`, `year_found`,`condition` ) VALUES (@artifact_name, @country, @yearfound, @condition);"
        Try
            Using Conn As MySqlConnection = New MySqlConnection("server=localhost; userid=root; password=root; database=museum_db;")
                Conn.Open()
                Using cmd As New MySqlCommand(query, Conn)
                    cmd.Parameters.AddWithValue("@artifact_name", txtArtifactName.Text)
                    cmd.Parameters.AddWithValue("@country", (txtOriginalCountry.Text))
                    cmd.Parameters.AddWithValue("@year_found", (txtYearDiscovered.Text))
                    cmd.Parameters.AddWithValue("@condition", cmbCondition.Text)

                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record Saved Successfully")
                    ClearFields()
                    LoadData()
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnUpdateArtifact_Click(sender As Object, e As EventArgs) Handles btnUpdateArtifact.Click
        If cmbCondition.SelectedRows.Count = 0 Then
            MsgBox("Please select a record to update.")
            Return
        End If

        If String.IsNullOrWhiteSpace(txtArtifactName.Text) Or String.IsNullOrWhiteSpace(txtOriginalCountry.Text) Or String.IsNullOrWhiteSpace(txtYearDiscovered.Text) Or String.IsNullOrWhiteSpace(cmbCondition.Text) Then
            MsgBox("Please fill in all fields.")
            Return
        End If

        Dim selectedRow As DataGridViewRow = cmbCondition.SelectedRows(0)
        Dim id As Integer = Convert.ToInt32(selectedRow.Cells("id").Value)
        Dim query As String = "UPDATE artifacts_tbl SET artifact_name = @artifact_name, country = @country, year_found = @year_found, `condition` = @condition WHERE id = @id;"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=museum_db;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@artifact_name", txtArtifactName.Text)
                    cmd.Parameters.AddWithValue("@country", txtOriginalCountry.Text)
                    cmd.Parameters.AddWithValue("@year_found", txtYearDiscovered.Text)
                    cmd.Parameters.AddWithValue("@condition", cmbCondition.Text)
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MsgBox("Record updated successfully.")
            LoadData()
            ClearFields()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnDeleteArtifact_Click(sender As Object, e As EventArgs) Handles btnDeleteArtifact.Click
        If cmbCondition.SelectedRows.Count = 0 Then
            MsgBox("Please select a record to delete.")
            Return
        End If

        Dim result As DialogResult = MsgBox("Are you sure you want to delete this record?", MsgBoxStyle.YesNo)
        If result = DialogResult.No Then Return

        Dim selectedRow As DataGridViewRow = cmbCondition.SelectedRows(0)
        Dim id As Integer = Convert.ToInt32(selectedRow.Cells("id").Value)
        Dim query As String = "DELETE FROM artifacts_tbl WHERE id = @id;"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=museum_db;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MsgBox("Record deleted successfully.")
            LoadData()
            ClearFields()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnLoadArtifact_Click(sender As Object, e As EventArgs) Handles btnLoadArtifact.Click
        LoadData()
    End Sub

    Private Sub LoadData()
        Dim query As String = "SELECT * FROM museum_db.artifacts_tbl;"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=museum_db;")
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                cmbCondition.DataSource = table
                If cmbCondition.Columns.Contains("id") Then
                    cmbCondition.Columns("id").Visible = False
                End If
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ClearFields()
        txtArtifactName.Text = ""
        txtOriginalCountry.Text = ""
        txtYearDiscovered.Text = ""
        cmbCondition.Text = ""
    End Sub

    Private Sub cmbCondition_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles cmbCondition.CellContentClick
        If cmbCondition.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = cmbCondition.SelectedRows(0)
            txtArtifactName.Text = selectedRow.Cells("artifact_name").Value.ToString()
            txtOriginalCountry.Text = selectedRow.Cells("country").Value.ToString()
            txtYearDiscovered.Text = selectedRow.Cells("year_found").Value.ToString()
            cmbCondition.Text = selectedRow.Cells("condition").Value.ToString()
        End If
    End Sub

    Private Sub cmbConditioon_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbConditioon.SelectedIndexChanged
        If cmbConditioon.SelectedItem IsNot Nothing Then
            Dim selectedCondition As String = cmbConditioon.SelectedItem.ToString()
            If selectedCondition = "All" Or String.IsNullOrEmpty(selectedCondition) Then

                LoadData()
            Else
                FilterDataByCondition(selectedCondition)
            End If
        End If
    End Sub


    Private Sub FilterDataByCondition(condition As String)
        Dim query As String = "SELECT * FROM museum_db.artifacts_tbl WHERE `condition` = @condition;"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=museum_db;")
                Dim adapter As New MySqlDataAdapter(query, conn)
                adapter.SelectCommand.Parameters.AddWithValue("@condition", condition)
                Dim table As New DataTable()
                adapter.Fill(table)
                cmbCondition.DataSource = table
                If cmbCondition.Columns.Contains("id") Then
                    cmbCondition.Columns("id").Visible = False
                End If
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


End Class