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
        
        var v1 = ai.Embed("2026 CRA tax return pdf");
        var v2 = ai.Embed("income tax filing document");
        var v3 = ai.Embed("beach vacation photos");
        Console.WriteLine($"Tax vs Tax: {EmbeddingService.CosineSimilarity(v1, v2):F3}");
        Console.WriteLine($"Tax vs Beach: {EmbeddingService.CosineSimilarity(v1, v3):F3}");


    }

    protected override void OnClosed(EventArgs e)
    {
        _monitor.Stop();
        base.OnClosed(e);
    }
}