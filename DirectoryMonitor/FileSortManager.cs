using System;

namespace SmartSort.DirectoryMonitor;
using System.Collections.Generic;
public class FileSortManager
{
    private Queue<string> _queue = new Queue<string>();
    private bool _active = false;

    public void Enqueue(string dir)
    {
        _queue.Enqueue(dir);
        Sort();
        Console.WriteLine(dir + " enqueued!");
    }

    public string Dequeue()
    {
        return _queue.Dequeue();
    }

    public void Sort()
    {
        if (_active) return; // Makes sure only one of this process is done at a time
        _active = true;
        while (_queue.Count > 0)
        {
            string nextItem = Dequeue();
        }

        _active = false;
    }
    
    
}