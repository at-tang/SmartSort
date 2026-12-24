using System;
using System.Linq;
using SmartSort.AI;
using SmartSort.Classes;
using SmartSort.DataStorage;
using SmartSort.DirectoryMonitor.Functions;

namespace SmartSort.DirectoryMonitor;
using System.Collections.Generic;
using System.IO;

public class FileSortService
{
    private Queue<TransferRequest> _queue = new Queue<TransferRequest>();
    private bool _active = false;
    private static DataStorageService _dataStorageService = new DataStorageService();
    private static LocateDestinationService _locateDestinationService = new LocateDestinationService();

    public readonly EmbeddingService EmbeddingService = new();

    public bool IsDirectory(string path)
    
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


    
    

    public void Enqueue(string dir, int numRetries = 0)
    {
        TransferRequest request = new TransferRequest(dir, numRetries);
        _queue.Enqueue(request);
        Sort();
        Console.WriteLine(dir + " enqueued!");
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

    public void MoveFile(string originPath, string destinationPath)
    /*
     * Moves a file or directory from originPath to destinationPath
     *
     * originPath: The absolute path to the target
     * destinationPath: The absolute path to the destination, INCLUDING the target's new name, if any
     */
    {
        try
        {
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
    
    
}