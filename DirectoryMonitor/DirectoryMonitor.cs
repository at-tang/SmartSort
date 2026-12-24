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
    private DataStorageService _dataStorageService;
    private FileSortService _fileSortService;

    public DirectoryMonitor()
    {
        _dataStorageService = new DataStorageService();
        _watchers = new List<FileSystemWatcher>();
        _fileSortService = new FileSortService();
        Start();
    }

    public void Start()
    {
        List<string> directories = _dataStorageService.CurrentData.WatchedDirectories;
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
                _fileSortService.Enqueue(e.FullPath);
            };
            _dataStorageService.Save();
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