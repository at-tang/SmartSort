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
    private static FileMoveService _fileMoveService = new FileMoveService();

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
            
            // Will likely create a separate function for optimal error handling later
            string optimalPath = _fileMoveService.DetermineBestLocation(nextItem.origin);


            try
            {
                if (IsDirectory(nextItem.origin))
                {
                    Directory.Move(nextItem.origin, optimalPath + "/" + nextItemName);
                    
                }
                else
                {
                    File.Move(nextItem.origin, optimalPath + "/" + nextItemName, true);
                }
            }
            catch (IOException e)
            {
                Console.WriteLine(e.Message);
  
            }
            catch
            {
                Console.WriteLine(nextItemName + " could not be moved!");
            }
  
            
            
        }

        _active = false;
    }
    
    
}