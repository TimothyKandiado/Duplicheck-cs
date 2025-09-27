namespace Duplicheck.Cli;

internal static class DuplicateFileHandler
{
    public static void HandleDuplicateFiles(List<List<string>> duplicateFiles)
    {
        Console.WriteLine("Choose handling procedure: ");
        Console.WriteLine("0. Auto");
        Console.WriteLine("1. Manual");
        Console.WriteLine("Any to Cancel");
        
        var input = Console.ReadLine();

        long freedSpace = 0;

        if (input == "0")
        {
            freedSpace += AutoHandleDuplicateFiles(duplicateFiles);
        } 
        else if (input == "1")
        {
            freedSpace += ManualHandleDuplicateFiles(duplicateFiles);
        }
        
        Console.WriteLine($"Freed Space: {GetHumanReadableSize(freedSpace)}");
    }

    private static string GetHumanReadableSize(long size)
    {
        if (size < 1024)
        {
            return $"{size:N0}B";
        }
        else if (size < 1024 * 1024)
        {
            return $"{Math.Round(size / 1024.0, 2):N0}KB";
        }
        else if (size < 1024 * 1024 * 1024)
        {
            return $"{Math.Round(size / 1024.0 / 1024.0, 2):N0}MB";
        }
        else
        {
            return $"{Math.Round(size / 1024.0 / 1024.0 / 1024.0, 2):N0}GB";
        }
    }

    private static long AutoHandleDuplicateFiles(List<List<string>> duplicateFiles)
    {
        long freedSpace = 0;
        
        Console.WriteLine("Choose which files to keep: ");
        Console.WriteLine("0. Shortest file path");
        Console.WriteLine("1. Most recent file");
        Console.WriteLine("Any to Cancel");
            
        var input = Console.ReadLine();

        if (input == "0") // shortest file path
        {
            foreach (var duplicateFileGroup in duplicateFiles)
            {
                var fileToKeep = duplicateFileGroup.OrderBy(filepath => filepath.Length).First();

                foreach (var file in duplicateFileGroup)
                {
                    if (fileToKeep == file)
                    {
                        Console.WriteLine($"Keeping '{file}'");
                        continue;
                    }

                    try
                    {
                        var filesize = new FileInfo(fileToKeep).Length;
                        
                        Console.WriteLine($"Deleting '{file}'");
                        File.Delete(file);
                        freedSpace += filesize;
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Failed to delete '{file}': {e.Message}");
                    }
                }
            }
        }
        else if (input == "1") // most recent file
        {
            foreach (var duplicateFileGroup in duplicateFiles)
            {
                var fileToKeep = duplicateFileGroup.OrderBy(file =>
                {
                    try
                    {
                        var filedate = new FileInfo(file).LastWriteTime;
                        return filedate;
                    }
                    catch
                    {
                        return DateTime.Now;
                    }
                }).First();

                foreach (var file in duplicateFileGroup)
                {
                    if (fileToKeep == file)
                    {
                        Console.WriteLine($"Keeping '{file}'");
                        continue;
                    }
                    
                    var filesize = new FileInfo(file).Length;
                    Console.WriteLine($"Deleting '{file}'");
                    freedSpace += filesize;
                    try
                    {
                        File.Delete(file);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Failed to delete '{file}': {e.Message}");
                    }
                }
            }
        }
        
        return freedSpace;
    }
    
    private static long ManualHandleDuplicateFiles(List<List<string>> duplicateFiles)
    {
        long freedSpace = 0;
        for (var groupIndex = 0; groupIndex < duplicateFiles.Count; groupIndex++)
        {
            var duplicateFileGroup = duplicateFiles[groupIndex];
            
            Console.WriteLine($"{groupIndex + 1}. Choose which files to keep: \nEnter Q to Cancel\nEnter any key to skip");
            for (var fileIndex = 0; fileIndex < duplicateFileGroup.Count; fileIndex++)
            {
                var filePath = duplicateFileGroup[fileIndex];
                Console.WriteLine($"[{fileIndex}] - {filePath}");
            }
            var input = Console.ReadLine();

            if (String.Equals(input, "Q", StringComparison.OrdinalIgnoreCase)) return freedSpace;

            if (!int.TryParse(input, out var selectedFileIndex))
            {
                Console.WriteLine($"Invalid file index: {input}, skipping....");
                continue;
            };
            
            if (selectedFileIndex < 0 || selectedFileIndex >= duplicateFileGroup.Count)
            {
                Console.WriteLine("Invalid Selection, skipping...");
                continue;
            }
                
            var fileToKeep = duplicateFileGroup[selectedFileIndex];
            foreach (var file in duplicateFileGroup)
            {
                if (fileToKeep == file)
                {
                    Console.WriteLine($"Keeping '{file}'");
                    continue;
                }
                    
                var filesize = new FileInfo(file).Length;
                Console.WriteLine($"Deleting '{file}'");
                freedSpace += filesize;
                try
                {
                    File.Delete(file);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Failed to delete '{file}': {e.Message}");
                }
            }
        }
        
        return freedSpace;
    }
}