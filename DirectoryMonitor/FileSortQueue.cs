using System;
using System.Linq;
using System.Threading;
using SmartSort.AI;
using SmartSort.Classes;
using SmartSort.DataStorage;
using SmartSort.DirectoryMonitor.Functions;

namespace SmartSort.DirectoryMonitor;
using System.Collections.Generic;
using System.IO;

public class FileSortQueue
{
    private Queue<TransferRequest> _queue = new Queue<TransferRequest>();
    private bool _active = false;
    private readonly object _lock = new object();
    private readonly Dictionary<string, DateTime> _recent = new(StringComparer.OrdinalIgnoreCase);
    private readonly TimeSpan _cooldown = TimeSpan.FromSeconds(2);
    
    private readonly SemaphoreSlim _drainGate = new(1, 1); // For Sort()
    
    private static DataStorageService _dataStorageService = new DataStorageService();
    private static LocateDestinationService _locateDestinationService = new LocateDestinationService();

    public readonly EmbeddingService EmbeddingService = new();


    

    public void Enqueue(string dir, int numRetries = 0)
    {
        string key = Path.GetFullPath(dir)
            .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        DateTime now = DateTime.UtcNow;
        
        lock (_lock)
        {
            if (_recent.TryGetValue(key, out DateTime lastSeen) && now - lastSeen < _cooldown)
                return;

            _recent[key] = now;
            
            TransferRequest request = new TransferRequest(dir, numRetries);
            _queue.Enqueue(request);
            Sort();
            Console.WriteLine(dir + " enqueued!");
        }
        
    }

    public TransferRequest Dequeue()
    {
        if (_queue.Count == 0) return new TransferRequest("");
        return _queue.Dequeue();
    }

    public void Sort()
    {
        if (_active) return; // Makes sure only one of this process is done at a time
        _active = true;
        while (_queue.Count > 0)
        {
            TransferRequest nextItem = Dequeue();
            if (nextItem.origin == "") return;
            string nextItemName = Path.GetFileName(nextItem.origin);
            
            string optimalPath = _locateDestinationService.DetermineBestLocation(nextItem.origin);
            
            MoveFile(nextItem.origin, optimalPath + "/" +  nextItemName);
            
        }

        _active = false;
    }

    private void MoveFile(string originPath, string destinationPath)
    /*
     * Moves a file or directory from originPath to destinationPath
     *
     * originPath: The absolute path to the target
     * destinationPath: The absolute path to the destination, INCLUDING the target's new name, if any
     */
    {
        try
        {
            // To make sure files aren't accidentally overwritten, program
            // must first guarantee a unique name
            int i = 2;
            while (Path.Exists(destinationPath))
            {
                string dir = Path.GetDirectoryName(destinationPath) ?? string.Empty;
                string ext = Path.GetExtension(destinationPath);
                string name = Path.GetFileNameWithoutExtension(destinationPath);
                
                if (string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(ext))
                {
                    name = ext;
                    ext = string.Empty;
                }

                destinationPath = Path.Combine(dir, $"{name} ({i}){ext}");
            }
            
            // Move file / directory
            
            if (IsDirectory(originPath))
            {
                Directory.Move(originPath, destinationPath);
                    
            }
            else
            {
                File.Move(originPath, destinationPath, true);
            }
        }
        catch (IOException e)
        {
            Console.WriteLine(e.Message);
  
        }
        catch
        {
            Console.WriteLine(Path.GetFileName(originPath) + " could not be moved!");
        }
        
    }
    
    // Helpers :=========================================================
    
    public bool IsDirectory(string path)
    /*
     * returns a boolean value on if the given path represents
     * a directory or not
     */
    {
        if (Path.Exists(path))
        {
            FileAttributes attributes = File.GetAttributes(path);

            if (attributes.HasFlag(FileAttributes.Directory))
            {
                return true;
            }
            
        }
        return false;
    }
    
    
}