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
    
    private static string DirectoryPath { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SmartSort");
    private static string FilePath { get; } = Path.Combine(DirectoryPath, "appdata.json");

    public AppData CurrentData { get; private set; } = new AppData();

    public void Save()
    {
        /*
         * Saves all data locally by converting to JSON
         */
        Directory.CreateDirectory(DirectoryPath);

        string json = JsonSerializer.Serialize(CurrentData);
        File.WriteAllText(FilePath, json);
    }

    public AppData Load()
    {
        if (File.Exists(FilePath))
        {
            string json = File.ReadAllText(FilePath);
            CurrentData = JsonSerializer.Deserialize<AppData>(json) ??  new AppData();
         
        }
        return CurrentData;
    }
    
    public DataStorageManager()
    {
        Load();
    }

    public void ChangeDestination(string newDestination)
    {
        /*
         * A method to change the root folder destination where files
         * and other directories will be moved
         */
        AppData appData = Load();
        appData.Destination = newDestination;
        Save();
    }
    
    

}