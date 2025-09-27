// See https://aka.ms/new-console-template for more information

using Duplicheck.Core;
using Duplicheck.Cli;

var path = Directory.GetCurrentDirectory(); // present working directory by default
var paths = new [] { path };
if (args.Length >= 1)
{
    paths = args;
}

var progressReporter = new Progress<string>(message => Console.WriteLine(message));

Console.WriteLine("=== Duplicheck CLI ===");
Console.WriteLine($"Running in directories [{string.Join(',', paths)}]");

var duplicateFiles = await DuplicateChecker.FindDuplicateFiles(paths.ToList(), progressReporter);

if (duplicateFiles.Count == 0)
{
    Console.WriteLine("No duplicate files found.");
    return;
}

DuplicateFileHandler.HandleDuplicateFiles(duplicateFiles);
