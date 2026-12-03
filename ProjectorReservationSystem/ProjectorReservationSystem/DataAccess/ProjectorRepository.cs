using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using ProjectorReservationSystem.Models;

namespace ProjectorReservationSystem.DataAccess
{
    public class ProjectorRepository
    {
        // READ
        public List<Projector> GetAll()
        {
            var list = new List<Projector>();
            using var conn = Database.GetConnection();
            conn.Open();

            var cmd = new SqlCommand("SELECT * FROM tbl_projector ORDER BY Code", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Projector
                {
                    Id = (int)reader["Id"],
                    Code = (string)reader["Code"],
                    Model = (string)reader["Model"],
                    Location = (string)reader["Location"],
                    Condition = (string)reader["Condition"],
                    LastChecked = (DateTime)reader["LastChecked"],
                    TotalQty = (int)reader["TotalQty"],
                    AvailableQty = (int)reader["AvailableQty"]
                });
            }
            return list;
        }

        // CREATE
        public void Add(Projector p)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            var cmd = new SqlCommand(
                @"INSERT INTO tbl_projector (Code, Model, Location, Condition, LastChecked, TotalQty, AvailableQty)
                  VALUES (@code, @model, @loc, @cond, @checked, @total, @avail)", conn);
            cmd.Parameters.AddWithValue("@code", p.Code);
            cmd.Parameters.AddWithValue("@model", p.Model);
            cmd.Parameters.AddWithValue("@loc", p.Location);
            cmd.Parameters.AddWithValue("@cond", p.Condition);
            cmd.Parameters.AddWithValue("@checked", DateTime.Today);
            cmd.Parameters.AddWithValue("@total", p.TotalQty);
            cmd.Parameters.AddWithValue("@avail", p.AvailableQty);
            cmd.ExecuteNonQuery();
        }

        public void Update(Projector p)
        {
            using var conn = Database.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            // how many units are reserved right now = old total - old available
            var read = new SqlCommand("SELECT TotalQty, AvailableQty FROM tbl_projector WHERE Id = @id", conn, tx);
            read.Parameters.AddWithValue("@id", p.Id);
            int reserved;
            using (var reader = read.ExecuteReader())
            {
                if (!reader.Read()) return;
                reserved = (int)reader["TotalQty"] - (int)reader["AvailableQty"];
            }

            if (p.TotalQty < reserved)
            {
                tx.Rollback();
                throw new Exception(reserved + " unit(s) are reserved right now, so the total cannot be lower than " + reserved + ".");
            }

            var cmd = new SqlCommand(
                @"UPDATE tbl_projector
          SET Code = @code, Model = @model, Location = @loc, Condition = @cond,
              LastChecked = @checked, TotalQty = @total, AvailableQty = @avail
          WHERE Id = @id", conn, tx);
            cmd.Parameters.AddWithValue("@code", p.Code);
            cmd.Parameters.AddWithValue("@model", p.Model);
            cmd.Parameters.AddWithValue("@loc", p.Location);
            cmd.Parameters.AddWithValue("@cond", p.Condition);
            cmd.Parameters.AddWithValue("@checked", DateTime.Today);
            cmd.Parameters.AddWithValue("@total", p.TotalQty);
            cmd.Parameters.AddWithValue("@avail", p.TotalQty - reserved);     // free units = new total - reserved
            cmd.Parameters.AddWithValue("@id", p.Id);
            cmd.ExecuteNonQuery();

            tx.Commit();
        }

        public void UpdateCondition(int id, string condition)
        {
            using var conn = Database.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            var cmd = new SqlCommand(
                "UPDATE tbl_projector SET Condition = @c, LastChecked = @d WHERE Id = @id", conn, tx);
            cmd.Parameters.AddWithValue("@c", condition);
            cmd.Parameters.AddWithValue("@d", DateTime.Today);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            // back to Available = the repair is finished, so close its open repair logs
            if (condition == "Available")
            {
                var close = new SqlCommand(
                    "UPDATE tbl_repair_log SET Status = 'Completed' WHERE ProjectorId = @id AND Status = 'Under Repair'", conn, tx);
                close.Parameters.AddWithValue("@id", id);
                close.ExecuteNonQuery();
            }

            tx.Commit();
        }

        // DELETE (fails if the projector already has reservations, because of the foreign key)
        public void Delete(int id)
        {
            try
    {
        using var conn = Database.GetConnection();
        conn.Open();

        var cmd = new SqlCommand("DELETE FROM tbl_projector WHERE Id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();      // its repair logs are deleted automatically (ON DELETE CASCADE)
    }
    catch (SqlException ex) when (ex.Number == 547)     // 547 = foreign key conflict
    {
        throw new Exception("This projector has reservation history, so it can't be deleted.\n" +
                            "Use Update condition and set it to Broken instead.");
    }
        }
    }
}
