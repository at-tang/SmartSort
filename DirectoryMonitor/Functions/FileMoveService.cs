using System;
using System.IO;
using System.Linq;
using SmartSort.AI;
using SmartSort.DataStorage;

namespace SmartSort.DirectoryMonitor.Functions;


public class FileMoveService
{
    public EmbeddingService EmbeddingService =  new EmbeddingService();
    public DataStorageService DataStorageService = new DataStorageService();

    public string DetermineBestLocation(string origin)
    {
        /*
         * Given a specific file path, determine the best location
         * for that file to be redirected to
         *
         * Returns only a string containing the absolute path of the best fitting folder
         */
        
        var BASE_LIMIT = 0.2;

        string optimalPath = DataStorageService.Load().Destination + "/" + "MISCELLANEOUS";
        var highestScore = 0.00;
        
        var originVector = EmbeddingService.Embed(Path.GetFileName(origin));
        
        // Get all relevant directories :=======================================
        
        string[] dirs = Directory.GetDirectories(DataStorageService.Load().Destination);
        Console.WriteLine(string.Join(",", dirs));
        
        // Determine similarities :=======================================
        
        foreach (string dir in dirs)
        {
            string embedText = $"{Path.GetFileName(dir)} ";
            
            string[] sampleFiles =  Directory.GetFiles(dir);
            string[] sampleDirs = Directory.GetDirectories(dir);

            if (sampleFiles.Length > 0)
            {
                embedText += $"{Path.GetFileName(sampleFiles[0])} ";
            }
            
            // Compare
            
            var dirVector = EmbeddingService.Embed(embedText);
            float similarity = EmbeddingService.CosineSimilarity(dirVector, originVector);
            
            Console.WriteLine($"Similarity between:\n{Path.GetFileName(origin)}\n{embedText}\nSimilarity Score: {similarity}\n=======\n");

            if (similarity > highestScore && similarity > BASE_LIMIT)
            {
                highestScore = similarity;
                optimalPath = dir;
            }

        }

        return optimalPath;
    }
    
    
}