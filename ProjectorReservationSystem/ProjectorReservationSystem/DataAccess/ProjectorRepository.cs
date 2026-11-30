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

        // UPDATE
        public void Update(Projector p)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            var cmd = new SqlCommand(
                @"UPDATE tbl_projector
                  SET Code=@code, Model=@model, Location=@loc, Condition=@cond,
                      LastChecked=@checked, TotalQty=@total, AvailableQty=@avail
                  WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@code", p.Code);
            cmd.Parameters.AddWithValue("@model", p.Model);
            cmd.Parameters.AddWithValue("@loc", p.Location);
            cmd.Parameters.AddWithValue("@cond", p.Condition);
            cmd.Parameters.AddWithValue("@checked", DateTime.Today);
            cmd.Parameters.AddWithValue("@total", p.TotalQty);
            cmd.Parameters.AddWithValue("@avail", p.AvailableQty);
            cmd.Parameters.AddWithValue("@id", p.Id);
            cmd.ExecuteNonQuery();
        }

        // DELETE (fails if the projector already has reservations, because of the foreign key)
        public void Delete(int id)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            var cmd = new SqlCommand("DELETE FROM tbl_projector WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
