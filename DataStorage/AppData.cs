using System.Collections.Generic;

namespace SmartSort.DataStorage;

public class AppData
{
    /*
     * A class containing all stored data
     */
    public List<string> WatchedDirectories { get; set; } = new();
    public string Destination { get; set; } = "";
    public int Depth {get; set;} = 2;
}