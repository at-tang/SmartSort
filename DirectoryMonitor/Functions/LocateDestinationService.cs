using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using SmartSort.AI;
using SmartSort.DataStorage;
using SmartSort.Persistence;

namespace SmartSort.DirectoryMonitor.Functions;


public class LocateDestinationService
{
    /*
     * A class for determining the ideal directory location
     * for a file/directory to be transferred to
     */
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
        EmbeddingService embeddingService = new EmbeddingService();
        SqliteService store = new SqliteService();
        
        var originVector = embeddingService.Embed(CleanText(Path.GetFileName(origin)));
        
        // Get all relevant directories :=======================================

        int depth = DataStorageService.Load().Depth;
        List<string> dirs = FindAllCandidateDirectories(DataStorageService.Load().Destination, depth);
        Console.WriteLine("Dirs Found :==========================================");
        foreach (string dir in dirs)
        {
            Console.Write(dir);
        }
        Console.WriteLine("========================================");
     
        
        // Determine similarities :=======================================
        Dictionary<string, float[]> similarityScores =  new Dictionary<string, float[]>();
        
        foreach (string dir in dirs)
        {
            // Compare
            
            List<Dir> dirEmbeds = store.FindDirectory(dir);
            float[] dirVector;
            string embedText = $"{Path.GetFileName(dir)} ";
            
            if (dirEmbeds.Count == 0)
            {
                dirVector = CreateNewDirectoryEmbedding(
                        dir, 
                        embeddingService, 
                        store)
                    .vector;
            }
            else dirVector = dirEmbeds[0].vector;
            
            
            float similarity = EmbeddingService.CosineSimilarity(dirVector, originVector);
            
            if (similarity > highestScore && similarity > BASE_LIMIT)
            {
                highestScore = similarity;
                optimalPath = dir;
            }
            
            similarityScores.Add(dir,  dirVector);

        }
        
        // Clean-up and Return :======================
        Console.WriteLine($"Similarity scores for {origin}:" + similarityScores);

        embeddingService.Dispose();
        store.Dispose();
        
        return optimalPath;
    }
    

    public Dir CreateNewDirectoryEmbedding(string path, EmbeddingService es, SqliteService sql)
    {
        /*
         * Create a new Directory object within the database
         * for an absolute path argument
         */

        String embedText = $"{Path.GetFileName(path)} ";
        string[] sampleFiles =  Directory.GetFiles(path);
        string[] sampleDirs = Directory.GetDirectories(path);

        // Add 
        if (sampleFiles.Length > 0)
        {
            for (int i = 0; i < Math.Min(sampleFiles.Length, 3); i++)
            {
                embedText += $"{Path.GetFileName(sampleFiles[0])} ";
                
            }
            
        }
        
        float[] dirVector = es.Embed(embedText);

        Dir newDir = new Dir();
        newDir.path = path;
        newDir.vector = dirVector;
        newDir.description = "";
        sql.CreateDirectory(newDir);

        return newDir;
    }
    
    // Helpers :===================================================================\
    
    private static List<string> FindAllCandidateDirectories(string path, int targetDepth, int currentDepth = 0)
    {
        /*
         * Using a given absolute path, find all directories at a specific depth level
         */
        List<string> result = new List<string>();
        if (targetDepth == 0)
        {
            result.Add(path);
        }
        else if (targetDepth == currentDepth)
        {
            result.Add(path);
            
        }
        else if (targetDepth > currentDepth)
        {
            List<string> allDirs = Directory.GetDirectories(path).ToList();
            foreach (string dir in allDirs)
            {
                result.AddRange(FindAllCandidateDirectories(dir, targetDepth, currentDepth + 1));
            }
        }
        return result;
    }
    
    
    public static string CleanText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        var sb = new StringBuilder(text.Length + 8);
        bool prevWasSpace = true;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (c == '-' || c == '_')
            {
                if (!prevWasSpace)
                {
                    sb.Append(' ');
                    prevWasSpace = true;
                }
                continue;
            }

            if (i > 0 && char.IsUpper(c))
            {
                char prev = text[i - 1];
                bool nextIsLower = i + 1 < text.Length && char.IsLower(text[i + 1]);

                // Split camelCase/digit->upper ("camelCase", "v2Spec") or acronym->word ("RISCVOrg" -> "RISCV Org")
                if ((!char.IsWhiteSpace(prev) && prev != '-' && prev != '_' && (!char.IsUpper(prev) || nextIsLower)) && !prevWasSpace)
                {
                    sb.Append(' ');
                }
            }

            sb.Append(c);
            prevWasSpace = char.IsWhiteSpace(c);
        }

        return sb.ToString().Trim();
    }
    
    
}