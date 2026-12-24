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


public class FileMoveService
{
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
        
        string[] dirs = Directory.GetDirectories(DataStorageService.Load().Destination);
        Console.WriteLine(string.Join(",", dirs));
        
        // Determine similarities :=======================================
        
        foreach (string dir in dirs)
        {
            // Compare
            
            List<Dir> dirEmbeds = store.FindDirectory(Path.GetFileName(dir));
            float[] dirVector;
            string embedText = $"{Path.GetFileName(dir)} ";
            
            if (dirEmbeds.Count == 0)
            {
                /*
                 * If no vector exists, then create one
                 */
                
            
                string[] sampleFiles =  Directory.GetFiles(dir);
                string[] sampleDirs = Directory.GetDirectories(dir);

                if (sampleFiles.Length > 0)
                {
                    embedText += $"{Path.GetFileName(sampleFiles[0])} ";
                }
                dirVector = embeddingService.Embed(embedText);

                Dir newDir = new Dir();
                newDir.path = dir;
                newDir.vector = dirVector;
                newDir.description = "";
                store.CreateDirectory(newDir);

                List<Dir> dirDB = store.FindDirectory(newDir.path);
                Console.WriteLine($"Created DB entry for: {dirDB[0].path}");
                

            }
            else
            {
                dirVector = dirEmbeds[0].vector;
            }
            
            float similarity = EmbeddingService.CosineSimilarity(dirVector, originVector);
            
            Console.WriteLine($"Similarity between:\n{CleanText(Path.GetFileName(origin))}\n{embedText}\nSimilarity Score: {similarity}\n=======\n");

            if (similarity > highestScore && similarity > BASE_LIMIT)
            {
                highestScore = similarity;
                optimalPath = dir;
            }

        }

        embeddingService.Dispose();
        store.Dispose();
        
        return optimalPath;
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