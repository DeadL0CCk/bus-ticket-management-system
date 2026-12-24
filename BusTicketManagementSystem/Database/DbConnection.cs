using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace BusTicketingSystem.Database
{
    public class DbConnection
    {
        private readonly string _connStr =
            @"Data Source=DEADLOCK-PC\MSSQLSERVER01;Initial Catalog=BusTicketingDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connStr);
        }

        public DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
        {
            var table = new DataTable();
            using SqlConnection conn = GetConnection();
            using SqlCommand cmd = CreateCommand(query, conn, parameters);
            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(table);
            return table;
        }

        public int ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
        {
            using SqlConnection conn = GetConnection();
            using SqlCommand cmd = CreateCommand(query, conn, parameters);
            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        public object? ExecuteScalar(string query, SqlParameter[]? parameters = null)
        {
            using SqlConnection conn = GetConnection();
            using SqlCommand cmd = CreateCommand(query, conn, parameters);
            conn.Open();
            return cmd.ExecuteScalar();
        }

        public void ExecuteInTransaction(Action<SqlConnection, SqlTransaction> work)
        {
            using SqlConnection conn = GetConnection();
            conn.Open();
            using SqlTransaction transaction = conn.BeginTransaction();
            try
            {
                work(conn, transaction);
                transaction.Commit();
            }
            catch
            {
                try { transaction.Rollback(); } catch { }
                throw;
            }
        }

        private static SqlCommand CreateCommand(string query, SqlConnection conn, SqlParameter[]? parameters)
        {
            var cmd = new SqlCommand(query, conn);
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }

            return cmd;
        }
    }
}
