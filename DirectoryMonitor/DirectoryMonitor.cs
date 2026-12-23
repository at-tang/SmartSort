using System;
using System.Linq;
using System.Collections.Generic;
using SmartSort.DataStorage;

namespace SmartSort.DirectoryMonitor;
using System.IO;
    
public class DirectoryMonitor
{
    /*
     * DirectoryMonitor manages all activity relating
     * to tracking select directories, and sort them.
     */
    
    private List<FileSystemWatcher> _watchers;
    private DataStorageManager _dataStorageManager;
    private FileSortManager _fileSortManager;

    public DirectoryMonitor()
    {
        _dataStorageManager = new DataStorageManager();
        _watchers = new List<FileSystemWatcher>();
        _fileSortManager = new FileSortManager();
        Start();
    }

    public void Start()
    {
        List<string> directories = _dataStorageManager.CurrentData.WatchedDirectories;
        // Set up all directories to watch
        foreach (var dir in directories)
        {
            _watchers.Add(new FileSystemWatcher(dir));
            var i = _watchers.Count - 1;
            
            _watchers[i].IncludeSubdirectories = false;
            _watchers[i].NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.DirectoryName;
            _watchers[i].EnableRaisingEvents = true;

            _watchers[i].Created += (s, e) =>
            {
                _fileSortManager.Enqueue(e.FullPath);
            };
            _dataStorageManager.Save();
        }
        
        // Complete 
        Console.WriteLine($"All watchers initialized.\nSaving to\n Now tracking changes in the following folders:");
        foreach (string dir in directories)
        {
            Console.WriteLine(dir);
        }
    }

    public void Stop()
    {
        if (_watchers != null)
        {
            foreach (FileSystemWatcher watcher in _watchers)
            {
                watcher.EnableRaisingEvents = false;
                watcher.Dispose();
            }
        }
        
    }
}