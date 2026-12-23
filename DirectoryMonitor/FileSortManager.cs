using System;
using SmartSort.DataStorage;

namespace SmartSort.DirectoryMonitor;
using System.Collections.Generic;
using System.IO;

public class FileSortManager
{
    private Queue<string> _queue = new Queue<string>();
    private bool _active = false;
    private static DataStorageManager _dataStorageManager = new DataStorageManager();
    
    

    public void Enqueue(string dir)
    {
        _queue.Enqueue(dir);
        Sort();
        Console.WriteLine(dir + " enqueued!");
    }

    public string Dequeue()
    {
        if (_queue.Count == 0) return "";
        return _queue.Dequeue();
    }

    public void Sort()
    {
        if (_active) return; // Makes sure only one of this process is done at a time
        _active = true;
        while (_queue.Count > 0)
        {
            string nextItem = Dequeue();
            if (nextItem == "") return;
            
            string nextItemName = Path.GetFileName(nextItem);
            
            // Will likely create a separate function for optimal error handling later

            try
            {
                File.Move(nextItem, _dataStorageManager.CurrentData.Destination + "/" + nextItemName, true);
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