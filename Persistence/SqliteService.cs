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

public class SqliteService : IAsyncDisposable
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
        {
            System.IO.Directory.CreateDirectory(appDataPath);
        }
        
        _connectionString = $"Data Source={dbPath}";
        
        InitializeSchema();
        _connection = new SqliteConnection(_connectionString);
        _connection.Open();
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

    public async Task CreateDirectory(Dir dir)
    {
        /*
         * Create a directory object in the SQL sdatabase
         */
        await using var cmd = _connection.CreateCommand();
        
        // Convert float[] to BLOB
        byte[] newVector = MemoryMarshal.AsBytes(dir.vector.AsSpan()).ToArray();
        
        // SQLite command

        cmd.CommandText = "INSERT INTO Directories (path, description, vector) VALUES ($path, $description, $vector)";
        cmd.Parameters.AddWithValue("$path", dir.path);
        cmd.Parameters.AddWithValue("$description", dir.description);
        cmd.Parameters.AddWithValue("$vector", newVector);
        await cmd.ExecuteNonQueryAsync();

    }

    public async Task<List<Dir>> FindDirectory(string path)
    /*
     * Find all relevant directories based on a given path string
     */
    {
        await using var cmd = _connection.CreateCommand();
        
        cmd.CommandText = "SELECT id, path, description, vector FROM Directories WHERE path=@path";
        cmd.Parameters.AddWithValue("@path", path);
        var result = new List<Dir>();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var blob = (byte[])(reader[3]); // For vector
            
            Dir curr = new Dir();
            curr.id = reader.GetInt32(0);
            curr.path = reader.GetString(1);
            curr.description = reader.GetString(2);
            curr.vector = MemoryMarshal.Cast<byte, float>(blob).ToArray();
            result.Add(curr);
        }
        return result;
    }

    
    public async ValueTask DisposeAsync()
    {
        await _connection.DisposeAsync();
        _writeLock.Dispose();
    }
    
}