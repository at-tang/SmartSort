using System;
using System.Linq;
using System.Collections.Generic;

namespace SmartSort.DirectoryMonitor;
using System.IO;
    
public class DirectoryMonitor
{
    /*
     * DirectoryMonitor manages all activity relating
     * to tracking select directories
     */
    
    private List<FileSystemWatcher> watchers;

    public void Start(List<string> directories)
    {
        watchers = new List<FileSystemWatcher>();
        foreach (var dir in directories)
        {
            watchers.Add(new FileSystemWatcher(dir));
            var i = watchers.Count - 1;
            
            watchers[i].IncludeSubdirectories = false;
            watchers[i].NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.DirectoryName;
            watchers[i].EnableRaisingEvents = true;

            watchers[i].Created += (s, e) =>
            {
                Console.WriteLine(e.FullPath + " created! " + e.ChangeType);
            };
            
            
            
        }
        Console.WriteLine("All watchers initialized. Now tracking changes in the following folders:");
        foreach (string dir in directories)
        {
            Console.WriteLine(dir);
        }
    }

    public void Stop()
    {
        if (watchers != null)
        {
            foreach (FileSystemWatcher watcher in watchers)
            {
                watcher.EnableRaisingEvents = false;
                watcher.Dispose();
            }
        }
        
    }
}