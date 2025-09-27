// See https://aka.ms/new-console-template for more information

using Duplicheck.Core;
using Duplicheck.Cli;

var path = "/mnt/Arizona/.Trash/Test";

var progressReporter = new Progress<string>(message => Console.WriteLine(message));

var duplicateFiles = await DuplicateChecker.FindDuplicateFiles([path], progressReporter);

if (duplicateFiles.Count == 0)
{
    Console.WriteLine("No duplicate files found.");
    return;
}

DuplicateFileHandler.HandleDuplicateFiles(duplicateFiles);
