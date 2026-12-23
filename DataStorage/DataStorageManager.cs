using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SmartSort.DataStorage;

public class DataStorageManager
{
    /*
     * A class for managing locally stored data that persists between launches
     * of the application.
     */
    
    private string FilePath { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SmartSort");

    private AppData appData { get; set; } = new AppData();

    public void Save()
    {
        /*
         * Saves all data locally by converting to JSON
         */
        Directory.CreateDirectory(FilePath);
        string json = JsonSerializer.Serialize(appData);
        File.WriteAllText(FilePath, json);
    }

    public void Load()
    {
        if (File.Exists(FilePath))
        {
            string json = File.ReadAllText(FilePath);
            appData = JsonSerializer.Deserialize<AppData>(json) ??  new AppData();
            Save();
        }
    }
    
    public DataStorageManager()
    {
        Load();
    }

}