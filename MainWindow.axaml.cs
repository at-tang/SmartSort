using System;
using Avalonia.Controls;
using System.Collections.Generic;

namespace SmartSort;

public partial class MainWindow : Window
{
    private DirectoryMonitor.DirectoryMonitor _monitor = new();
    public MainWindow()
    {
        InitializeComponent();
        List<string> directories = new List<string>();
        directories.Add("/Users/aidantang/Downloads/test");
        _monitor.Start(directories);
    }

    protected override void OnClosed(EventArgs e)
    {
        _monitor.Stop();
        base.OnClosed(e);
    }
}