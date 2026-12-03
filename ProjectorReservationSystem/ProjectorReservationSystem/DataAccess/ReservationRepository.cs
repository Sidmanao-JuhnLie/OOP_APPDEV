using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using ProjectorReservationSystem.Models;

namespace ProjectorReservationSystem.DataAccess
{
    public class ReservationRepository
    {
        // CREATE: reduce stock + insert the reservation. Both succeed or both are undone (transaction).
        public bool Create(Reservation r)
        {
            using var conn = Database.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                var reduce = new SqlCommand(
                    @"UPDATE tbl_projector SET AvailableQty = AvailableQty - 1
                      WHERE Id = @pid AND Condition = 'Available' AND AvailableQty > 0", conn, tx);
                reduce.Parameters.AddWithValue("@pid", r.ProjectorId);

                if (reduce.ExecuteNonQuery() == 0)       // no row changed = out of stock
                {
                    tx.Rollback();
                    return false;
                }

                var insert = new SqlCommand(
                    @"INSERT INTO tbl_reservation (UserId, ProjectorId, ReservedDate, StartTime, EndTime)
                      VALUES (@uid, @pid, @date, @start, @end)", conn, tx);   // Status defaults to 'Pending'
                insert.Parameters.AddWithValue("@uid", r.UserId);
                insert.Parameters.AddWithValue("@pid", r.ProjectorId);
                insert.Parameters.AddWithValue("@date", r.ReservedDate.Date);
                insert.Parameters.AddWithValue("@start", r.StartTime);
                insert.Parameters.AddWithValue("@end", r.EndTime);
                insert.ExecuteNonQuery();

                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        // READ: pass a userId to see only that user's reservations, or null for everyone (admin)
        public List<Reservation> GetAll(int? userId = null)
        {
            var list = new List<Reservation>();
            using var conn = Database.GetConnection();
            conn.Open();

            string sql = @"SELECT r.Id, r.UserId, r.ProjectorId, r.ReservedDate, r.StartTime, r.EndTime, r.Status, r.UpdatedAt, r.UserSeen,
                                  u.FullName, p.Code
                           FROM tbl_reservation r
                           JOIN tbl_users u ON u.Id = r.UserId
                           JOIN tbl_projector p ON p.Id = r.ProjectorId";
            if (userId != null) sql += " WHERE r.UserId = @uid";
            sql += " ORDER BY r.Id DESC";

            var cmd = new SqlCommand(sql, conn);
            if (userId != null) cmd.Parameters.AddWithValue("@uid", userId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Reservation
                {
                    Id = (int)reader["Id"],
                    UserId = (int)reader["UserId"],
                    ProjectorId = (int)reader["ProjectorId"],
                    ReservedDate = (DateTime)reader["ReservedDate"],
                    StartTime = (string)reader["StartTime"],
                    EndTime = (string)reader["EndTime"],
                    Status = (string)reader["Status"],
                    UpdatedAt = (DateTime)reader["UpdatedAt"],
                    IsUnread = (int)reader["UserSeen"] == 0,
                    BorrowerName = (string)reader["FullName"],
                    ProjectorCode = (string)reader["Code"]
                });
            }
            return list;
        }

        // UPDATE status. Rejected / Returned give the projector back to stock.
        public void UpdateStatus(int id, string newStatus)
        {
            using var conn = Database.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            string oldStatus;
            int projectorId;
            var read = new SqlCommand("SELECT Status, ProjectorId FROM tbl_reservation WHERE Id = @id", conn, tx);
            read.Parameters.AddWithValue("@id", id);
            using (var reader = read.ExecuteReader())
            {
                if (!reader.Read()) return;
                oldStatus = (string)reader["Status"];
                projectorId = (int)reader["ProjectorId"];
            }

            if (oldStatus == newStatus) return;                       // nothing to change

            bool wasHolding = oldStatus is "Pending" or "Approved" or "In Use";
            bool nowHolding = newStatus is "Pending" or "Approved" or "In Use";

            if (wasHolding && !nowHolding)
            {
                // Rejected / Returned: give the unit back
                var back = new SqlCommand("UPDATE tbl_projector SET AvailableQty = AvailableQty + 1 WHERE Id = @pid", conn, tx);
                back.Parameters.AddWithValue("@pid", projectorId);
                back.ExecuteNonQuery();
            }
            else if (!wasHolding && nowHolding)
            {
                // re-opening a Rejected / Returned request: take a unit again
                var take = new SqlCommand("UPDATE tbl_projector SET AvailableQty = AvailableQty - 1 WHERE Id = @pid AND AvailableQty > 0", conn, tx);
                take.Parameters.AddWithValue("@pid", projectorId);
                if (take.ExecuteNonQuery() == 0)
                {
                    tx.Rollback();
                    throw new Exception("No unit of this projector is free, so this request cannot be re-opened.");
                }
            }

            var update = new SqlCommand(
                @"UPDATE tbl_reservation
                SET Status = @s, UpdatedAt = GETDATE(),
                UserSeen = CASE WHEN @s = 'Pending' THEN 1 ELSE 0 END
                WHERE Id = @id", conn, tx);
            update.Parameters.AddWithValue("@s", newStatus);
            update.Parameters.AddWithValue("@id", id);
            update.ExecuteNonQuery();

            tx.Commit();
        }

        // DELETE (gives the unit back if the reservation was still holding one)
        public void Delete(int id)
        {
            using var conn = Database.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            var back = new SqlCommand(
                @"UPDATE tbl_projector SET AvailableQty = AvailableQty + 1
                  WHERE Id = (SELECT ProjectorId FROM tbl_reservation WHERE Id = @id)
                    AND EXISTS (SELECT 1 FROM tbl_reservation WHERE Id = @id AND Status IN ('Pending','Approved','In Use'))", conn, tx);
            back.Parameters.AddWithValue("@id", id);
            back.ExecuteNonQuery();

            var del = new SqlCommand("DELETE FROM tbl_reservation WHERE Id = @id", conn, tx);
            del.Parameters.AddWithValue("@id", id);
            del.ExecuteNonQuery();

            tx.Commit();
        }

        // the user opened the bell: their decisions are now read
        public void MarkAllSeen(int userId)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            var cmd = new SqlCommand("UPDATE tbl_reservation SET UserSeen = 1 WHERE UserId = @uid AND UserSeen = 0", conn);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.ExecuteNonQuery();
        }
    }
}
