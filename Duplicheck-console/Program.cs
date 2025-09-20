// See https://aka.ms/new-console-template for more information

using Duplicheck;

var path = "/mnt/Arizona/.Trash/Test";

var progressReporter = new Progress<string>(message => Console.WriteLine(message));

var duplicateFiles = await DuplicateChecker.FindDuplicateFiles([path], progressReporter);

Console.WriteLine($"Found {duplicateFiles.Count} groups of duplicate files");

foreach (var duplicateGroup in duplicateFiles)
{
    Console.WriteLine($"==== {duplicateGroup.Count} Duplicate Files ====");

    foreach (var file in duplicateGroup)
    {
        Console.WriteLine($"\t=> {file}");
    }
}