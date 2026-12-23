using System;
using SmartSort.Classes;
using SmartSort.DataStorage;

namespace SmartSort.DirectoryMonitor;
using System.Collections.Generic;
using System.IO;

public class FileSortManager
{
    private Queue<TransferRequest> _queue = new Queue<TransferRequest>();
    private bool _active = false;
    private static DataStorageManager _dataStorageManager = new DataStorageManager();
    
    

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

            try
            {
                File.Move(nextItem.origin, _dataStorageManager.Load().Destination + "/" + nextItemName, true);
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