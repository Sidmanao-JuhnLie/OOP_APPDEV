using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using ProjectorReservationSystem.Models;

namespace ProjectorReservationSystem.DataAccess
{
    public class RepairRepository
    {
        // READ: all repair logs, newest first
        public List<RepairLog> GetAll()
        {
            var list = new List<RepairLog>();
            using var conn = Database.GetConnection();
            conn.Open();

            var cmd = new SqlCommand(
                @"SELECT l.Id, l.ProjectorId, p.Code, l.LoggedDate, l.Issue, l.Technician, l.Status
                  FROM tbl_repair_log l
                  JOIN tbl_projector p ON p.Id = l.ProjectorId
                  ORDER BY l.LoggedDate DESC, l.Id DESC", conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new RepairLog
                {
                    Id = (int)reader["Id"],
                    ProjectorId = (int)reader["ProjectorId"],
                    ProjectorCode = (string)reader["Code"],
                    LoggedDate = (DateTime)reader["LoggedDate"],
                    Issue = (string)reader["Issue"],
                    Technician = (string)reader["Technician"],
                    Status = (string)reader["Status"]
                });
            }
            return list;
        }

        // CREATE: save the log AND update the projector's condition (one transaction)
        public void Add(RepairLog log)
        {
            using var conn = Database.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            var insert = new SqlCommand(
                @"INSERT INTO tbl_repair_log (ProjectorId, LoggedDate, Issue, Technician, Status)
                  VALUES (@pid, @date, @issue, @tech, @status)", conn, tx);
            insert.Parameters.AddWithValue("@pid", log.ProjectorId);
            insert.Parameters.AddWithValue("@date", DateTime.Today);
            insert.Parameters.AddWithValue("@issue", log.Issue);
            insert.Parameters.AddWithValue("@tech", log.Technician);
            insert.Parameters.AddWithValue("@status", log.Status);
            insert.ExecuteNonQuery();

            SetProjectorCondition(conn, tx, log.ProjectorId, log.Status);
            tx.Commit();
        }

        // UPDATE: change a log's status (for example Under Repair -> Completed)
        public void UpdateStatus(int logId, string status)
        {
            using var conn = Database.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            var read = new SqlCommand("SELECT ProjectorId FROM tbl_repair_log WHERE Id = @id", conn, tx);
            read.Parameters.AddWithValue("@id", logId);
            object? result = read.ExecuteScalar();
            if (result == null) return;
            int projectorId = (int)result;

            var update = new SqlCommand("UPDATE tbl_repair_log SET Status = @s WHERE Id = @id", conn, tx);
            update.Parameters.AddWithValue("@s", status);
            update.Parameters.AddWithValue("@id", logId);
            update.ExecuteNonQuery();

            SetProjectorCondition(conn, tx, projectorId, status);
            tx.Commit();
        }

        // DELETE
        public void Delete(int logId)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            var cmd = new SqlCommand("DELETE FROM tbl_repair_log WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", logId);
            cmd.ExecuteNonQuery();
        }

        // Under Repair  -> projector Condition = 'Under Repair'
        // Completed     -> projector Condition = 'Available'
        private void SetProjectorCondition(SqlConnection conn, SqlTransaction tx, int projectorId, string repairStatus)
        {
            string condition = repairStatus == "Completed" ? "Available" : "Under Repair";

            var cmd = new SqlCommand(
                "UPDATE tbl_projector SET Condition = @c, LastChecked = @d WHERE Id = @pid", conn, tx);
            cmd.Parameters.AddWithValue("@c", condition);
            cmd.Parameters.AddWithValue("@d", DateTime.Today);
            cmd.Parameters.AddWithValue("@pid", projectorId);
            cmd.ExecuteNonQuery();
        }
    }
}
