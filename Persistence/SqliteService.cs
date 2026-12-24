using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace SmartSort.Persistence;

public struct Dir
{
    public int id;
    public string path;
    public string description;
    public float[] vector;
}

public class SqliteService
{
    private readonly string _connectionString;
    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private readonly SqliteConnection _connection;
    
    string dbPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
        "SmartSort", 
        "smartsort.db"
        );
    
    string appDataPath =  Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
        "SmartSort"
        );
    
    // Constructor : ===========================================================
    
    public SqliteService()
    {
        if (!Path.Exists(appDataPath))
        { // Create SmartSort application data folder if not here
            System.IO.Directory.CreateDirectory(appDataPath);
        }

        if (!File.Exists(dbPath))
        { // Create db file if doesn't exist yet
            File.Create(dbPath).Dispose();
        }
        
        _connectionString = $"Data Source={dbPath}";
        
        
        _connection = new SqliteConnection(_connectionString);
        _connection.Open();
        
        InitializeSchema();
    }

    private void InitializeSchema()
    {
        using var cmd = _connection.CreateCommand();
        cmd.CommandText = """
                          PRAGMA journal_mode = WAL;
                          PRAGMA synchronous = NORMAL;
                          PRAGMA busy_timeout = 5000;
                          PRAGMA foreign_keys = ON;

                          CREATE TABLE IF NOT EXISTS Directories (
                              id            INTEGER PRIMARY KEY AUTOINCREMENT,
                              path          TEXT NOT NULL UNIQUE,
                              description   TEXT NOT NULL DEFAULT '',
                              vector BLOB NOT NULL
                          );
                          """;
        cmd.ExecuteNonQuery();       
    }
    
    // Methods :==========================================================

    public void CreateDirectory(Dir dir)
    {
        /*
         * Create a directory object in the SQL sdatabase
         */
        using var cmd = _connection.CreateCommand();
        
        // Convert float[] to BLOB
        byte[] newVector = MemoryMarshal.AsBytes(dir.vector.AsSpan()).ToArray();
        
        // SQLite command

        try
        {
            cmd.CommandText =
                "INSERT INTO Directories (path, description, vector) " +
                "VALUES ($path, $description, $vector)";
            cmd.Parameters.AddWithValue("$path", dir.path);
            cmd.Parameters.AddWithValue("$description", dir.description);
            cmd.Parameters.AddWithValue("$vector", newVector);
            cmd.ExecuteNonQuery();
        }
        catch (SqliteException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("Could not create directory");
        }
    }

    public List<Dir> FindDirectory(string path)
    /*
     * Find all relevant directories based on a given path string
     */
    {

        Console.WriteLine(path);
        using var cmd = _connection.CreateCommand();
        
        cmd.CommandText = "SELECT id, path, description, vector FROM Directories WHERE path=$path";
        cmd.Parameters.AddWithValue("$path", path);
        
        var result = new List<Dir>();
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            float[] vector = Array.Empty<float>();
            
            // Check if vector is valid
            if (!reader.IsDBNull(3))
            {
                var blob = (byte[])reader[3];
                if (blob.Length % sizeof(float) != 0)
                    throw new InvalidDataException($"Invalid vector BLOB length: {blob.Length}");

                vector = MemoryMarshal.Cast<byte, float>(blob).ToArray();
            }

            // Construct 
            var curr = new Dir
            {
                id = (int)reader.GetInt64(0),
                path = reader.GetString(1),
                description = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                vector = vector
            };
            
            Console.WriteLine(curr.id + " added!");

            result.Add(curr);
        }
        return result;
    }

    
    public void Dispose()
    {
        _connection.Dispose();
        _writeLock.Dispose();
    }
    
}