using System;
using System.Data;
using Microsoft.Data.Sqlite;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace SqliteBrowser;

public partial class Form1 : Form
{
    private string? _connectionString;
    private string? _currentTableName;
    private string? _primaryKeyColumn;

    public Form1()
    {
        InitializeComponent();
    }

    private void openToolStripMenuItem_Click(object sender, EventArgs e)
    {
        using (OpenFileDialog ofd = new OpenFileDialog())
        {
            ofd.Filter = "SQLite Database|*.sqlite;*.db;*.db3|All Files|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Microsoft.Data.Sqlite connection string format is simpler
                _connectionString = $"Data Source={ofd.FileName}";
                LoadTables();
            }
        }
    }

    private void exitToolStripMenuItem_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }

    private void LoadTables()
    {
        treeViewTables.Nodes.Clear();
        dataGridViewStructure.DataSource = null;
        dataGridViewData.DataSource = null;
        _currentTableName = null;

        try
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT name FROM sqlite_master WHERE type='table' ORDER BY name;";
                using (var cmd = new SqliteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        treeViewTables.Nodes.Add(reader["name"].ToString());
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading tables: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void treeViewTables_AfterSelect(object sender, TreeViewEventArgs e)
    {
        if (e.Node == null) return;
        _currentTableName = e.Node.Text;
        LoadStructure(_currentTableName);
        LoadData(_currentTableName);
    }

    private void LoadStructure(string tableName)
    {
        try
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string sql = $"PRAGMA table_info({tableName})";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    DataTable dt = ExecuteReaderToDataTable(cmd);
                    dataGridViewStructure.DataSource = dt;
                }
            }
        }
        catch (Exception ex)
        {
             MessageBox.Show($"Error loading structure: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadData(string tableName)
    {
        try
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();

                // Detect primary key column
                _primaryKeyColumn = null;
                using (var pragmaCmd = new SqliteCommand($"PRAGMA table_info({tableName})", conn))
                using (var pragmaReader = pragmaCmd.ExecuteReader())
                {
                    while (pragmaReader.Read())
                    {
                        if (Convert.ToInt32(pragmaReader["pk"]) > 0)
                        {
                            _primaryKeyColumn = pragmaReader["name"].ToString();
                            break; // Use first PK column
                        }
                    }
                }

                string sql = $"SELECT * FROM {tableName}";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    DataTable dt = ExecuteReaderToDataTable(cmd);
                    dt.AcceptChanges(); // Clean baseline for change tracking
                    dataGridViewData.DataSource = dt;
                }
            }
        }
        catch (Exception ex)
        {
             MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Manual Helper to filling DataTable from SqliteDataReader
    private DataTable ExecuteReaderToDataTable(SqliteCommand cmd)
    {
        DataTable dt = new DataTable();
        using (var reader = cmd.ExecuteReader())
        {
            // Create columns
            for (int i = 0; i < reader.FieldCount; i++)
            {
                string name = reader.GetName(i);
                Type type = reader.GetFieldType(i);
                // Sqlite is dynamic, so GetFieldType might return legitimate types or JS-like behavior
                // For a browser it's safer to treat as object or string if unsure, 
                // but GetFieldType usually works well enough with Microsoft.Data.Sqlite
                dt.Columns.Add(name, type);
            }

            // Fill rows
            while (reader.Read())
            {
                DataRow row = dt.NewRow();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[i] = reader.GetValue(i);
                }
                dt.Rows.Add(row);
            }
        }
        return dt;
    }

    private string GenerateExportData(DataTable dt)
    {
        StringBuilder sb = new StringBuilder();

        // Headers
        for (int i = 0; i < dt.Columns.Count; i++)
        {
            sb.Append(dt.Columns[i].ColumnName);
            if (i < dt.Columns.Count - 1)
                sb.Append(",");
        }
        sb.AppendLine();

        // Rows
        foreach (DataRow row in dt.Rows)
        {
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                string value = row[i]?.ToString() ?? "";
                // Escape quotes and handle commas
                if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
                {
                    value = "\"" + value.Replace("\"", "\"\"") + "\"";
                }
                sb.Append(value);

                if (i < dt.Columns.Count - 1)
                    sb.Append(",");
            }
            sb.AppendLine();
        }

        return sb.ToString();
    }

    private void btnExport_Click(object sender, EventArgs e)
    {
        if (dataGridViewData.DataSource is not DataTable dt)
        {
             MessageBox.Show("No data to export.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
             return;
        }

        using (SaveFileDialog sfd = new SaveFileDialog())
        {
            sfd.Filter = "CSV File|*.csv|All Files|*.*";
            sfd.FileName = $"{_currentTableName}.csv";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string data = GenerateExportData(dt);
                    File.WriteAllText(sfd.FileName, data);
                    MessageBox.Show("Export successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    private void btnShowData_Click(object sender, EventArgs e)
    {
        if (dataGridViewData.DataSource is not DataTable dt)
        {
             MessageBox.Show("No data to show.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
             return;
        }

        try
        {
            string data = GenerateExportData(dt);
            ShowDataForm form = new ShowDataForm(data);
            form.Show(); 
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error generating data preview: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_currentTableName))
        {
            MessageBox.Show("No table selected.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (string.IsNullOrEmpty(_primaryKeyColumn))
        {
            MessageBox.Show(
                "This table has no primary key. Editing is not supported without a primary key.",
                "Cannot Save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (dataGridViewData.DataSource is not DataTable dt)
        {
            MessageBox.Show("No data to save.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        // Commit any in-progress edits in the grid
        dataGridViewData.EndEdit();

        DataTable? changes = dt.GetChanges();
        if (changes == null)
        {
            MessageBox.Show("No changes to save.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            SaveChanges(dt, _currentTableName, _primaryKeyColumn);
            dt.AcceptChanges();
            MessageBox.Show("Changes saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadData(_currentTableName); // Refresh from DB
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saving changes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveChanges(DataTable dt, string tableName, string pkColumn)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var transaction = conn.BeginTransaction();

        try
        {
            // Columns excluding the PK for INSERT/UPDATE
            var nonPkColumns = dt.Columns
                .Cast<DataColumn>()
                .Where(c => !c.ColumnName.Equals(pkColumn, StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (DataRow row in dt.Rows)
            {
                switch (row.RowState)
                {
                    case DataRowState.Added:
                    {
                        var colNames = string.Join(", ", nonPkColumns.Select(c => c.ColumnName));
                        var paramNames = string.Join(", ", nonPkColumns.Select(c => $"@{c.ColumnName}"));
                        string insertSql = $"INSERT INTO {tableName} ({colNames}) VALUES ({paramNames})";
                        using var cmd = new SqliteCommand(insertSql, conn, transaction);
                        foreach (var col in nonPkColumns)
                            cmd.Parameters.AddWithValue($"@{col.ColumnName}", row[col.ColumnName] ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                        break;
                    }
                    case DataRowState.Modified:
                    {
                        var setClauses = string.Join(", ", nonPkColumns.Select(c => $"{c.ColumnName}=@{c.ColumnName}"));
                        string updateSql = $"UPDATE {tableName} SET {setClauses} WHERE {pkColumn}=@pk";
                        using var cmd = new SqliteCommand(updateSql, conn, transaction);
                        foreach (var col in nonPkColumns)
                            cmd.Parameters.AddWithValue($"@{col.ColumnName}", row[col.ColumnName] ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@pk", row[pkColumn, DataRowVersion.Original]);
                        cmd.ExecuteNonQuery();
                        break;
                    }
                    case DataRowState.Deleted:
                    {
                        string deleteSql = $"DELETE FROM {tableName} WHERE {pkColumn}=@pk";
                        using var cmd = new SqliteCommand(deleteSql, conn, transaction);
                        cmd.Parameters.AddWithValue("@pk", row[pkColumn, DataRowVersion.Original]);
                        cmd.ExecuteNonQuery();
                        break;
                    }
                }
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
