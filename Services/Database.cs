using System;
using System.Collections.Generic;
using BisectionApp.Models;
using Microsoft.Data.Sqlite;

namespace BisectionApp.Services;

public class Database
{
    private const string ConnectionString = "Data Source=calculations.db";

    public Database()
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Calculations (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            A REAL NOT NULL,
            B REAL NOT NULL,
            Epsilon REAL NOT NULL,
            Root REAL NOT NULL,
            Date TEXT NOT NULL)";
        cmd.ExecuteNonQuery();
    }

    public void Save(Calculation c)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Calculations (A, B, Epsilon, Root, Date) VALUES (@a, @b, @e, @r, @d)";
        cmd.Parameters.AddWithValue("@a", c.A);
        cmd.Parameters.AddWithValue("@b", c.B);
        cmd.Parameters.AddWithValue("@e", c.Epsilon);
        cmd.Parameters.AddWithValue("@r", c.Root);
        cmd.Parameters.AddWithValue("@d", c.Date.ToString("yyyy-MM-dd HH:mm:ss"));
        cmd.ExecuteNonQuery();
    }

    public List<Calculation> GetAll()
    {
        var list = new List<Calculation>();
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, A, B, Epsilon, Root, Date FROM Calculations ORDER BY Id DESC";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Calculation
            {
                Id = r.GetInt32(0),
                A = r.GetDouble(1),
                B = r.GetDouble(2),
                Epsilon = r.GetDouble(3),
                Root = r.GetDouble(4),
                Date = DateTime.Parse(r.GetString(5))
            });
        }
        return list;
    }
}
