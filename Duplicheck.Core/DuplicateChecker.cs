namespace Duplicheck.Core;

public class DuplicateChecker
{
    public static async Task<List<List<string>>> FindDuplicateFiles(List<string> paths, IProgress<string> progressMessage)
    {
        if (paths.Count == 0) return new();
        
        var fileSet = new HashSet<string>();

        foreach (var path in paths)
        {
            try
            {
                var filesInPath = Directory.GetFiles(path, "*", SearchOption.AllDirectories);
                if (filesInPath.Length == 0) continue;

                foreach (var file in filesInPath) fileSet.Add(file);
            }
            catch (Exception e)
            {
                progressMessage.Report($"Exception occurred while searching files in '{path}': \n{e.Message}");
            }
        }
        
        var filesGroupedBySize = GroupFilesBySize(fileSet, progressMessage);

        var duplicateFilesBySize = filesGroupedBySize.Values.Where(f => f.Count > 1).ToList();
        
        progressMessage.Report($"Found {duplicateFilesBySize.Count} groups of files with same size.");

        var flattenedDuplicateFiles = duplicateFilesBySize.SelectMany(inner => inner);
        
        var filesGroupedByHash = await GroupFilesByHash(flattenedDuplicateFiles, progressMessage);
        
        var duplicatesByHash = filesGroupedByHash.Values.Where(f => f.Count > 1).ToList();
        
        progressMessage.Report($"Found {duplicatesByHash.Count} groups of files with same hash.");
        
        return duplicatesByHash;
    }


    private static Dictionary<long, List<string>> GroupFilesBySize(
        IEnumerable<string> paths,
        IProgress<string> progressMessage)
    {
        var groupFilesBySize = new Dictionary<long, List<string>>();
        
        foreach (var path in paths)
        {
            try
            {
                var fileSize = new FileInfo(path).Length;
                
                if (!groupFilesBySize.ContainsKey(fileSize)) groupFilesBySize.Add(fileSize, new List<string>());
                
                groupFilesBySize[fileSize].Add(path);
            }
            catch (Exception e)
            {
                progressMessage.Report($"Exception occurred while getting FileInfo for '{path}': {e.Message}");
            }
        }
        
        return groupFilesBySize;
    }

    private static async Task<Dictionary<string, List<string>>> GroupFilesByHash(IEnumerable<string> files, IProgress<string> progressMessage)
    {
        var groupsOfFilesByHash = new Dictionary<string, List<string>>();
        
        var tasks = new List<Task<(string file, string hash)>>();

        foreach (var file in files)
        {
            var task = Task.Run(() => (file, FileHasher.ComputeHash(file)));
            tasks.Add(task);
        }

        try
        {
            await Task.WhenAll(tasks);
        }
        catch (Exception _) { }

        foreach (var task in tasks)
        {
            if (task.IsFaulted)
            {
                progressMessage.Report(task.Exception!.Message);
            }
            else
            {
                var result = task.Result;
                
                if (!groupsOfFilesByHash.ContainsKey(result.hash)) 
                    groupsOfFilesByHash.Add(result.hash, new List<string>());
                
                groupsOfFilesByHash[result.hash].Add(result.file);
            }
        }

        return groupsOfFilesByHash;
    }
    
}