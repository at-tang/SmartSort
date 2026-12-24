using System;
using Avalonia.Controls;
using System.Collections.Generic;
using SmartSort.AI;
using SmartSort.DataStorage;

namespace SmartSort;

public partial class MainWindow : Window
{
    private DirectoryMonitor.DirectoryMonitor _monitor;

    public MainWindow()
    {
        InitializeComponent();
        List<string> directories = new List<string>();
        directories.Add("/Users/aidantang/Downloads/test");
        _monitor = new DirectoryMonitor.DirectoryMonitor();
        EmbeddingService ai = new EmbeddingService();
        Console.WriteLine(ai.DescribeModel());


    }

    protected override void OnClosed(EventArgs e)
    {
        _monitor.Stop();
        base.OnClosed(e);
    }
}