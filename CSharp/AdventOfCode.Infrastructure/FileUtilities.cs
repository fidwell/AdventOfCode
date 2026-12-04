namespace AdventOfCode.Infrastructure;

public static class FileUtilities
{
    public static bool SetUpDirectories(string inputDirectory, int year)
    {
        if (!Directory.Exists(inputDirectory))
        {
            throw new DirectoryNotFoundException("Could not find directory", inputDirectory);
        }

        var thisYearDirectory = Path.Join(inputDirectory, year.ToString());
        if (!Directory.Exists(thisYearDirectory))
        {
            //if (isVerbose)
            //{
            //    ConsoleWriter.Info($"Creating new directory for {year}...");
            //}
            Directory.CreateDirectory(thisYearDirectory);
        }
        return true;
    }

    public static string GetInputFilePath(string inputDirectoryPath, int year, int day) =>
        Path.Combine(inputDirectoryPath, year.ToString(), $"puzzle{day:00}.txt");

    public static string GetExampleInputFilePath(string inputDirectoryPath, int year, int day, int part)
    {
        var exampleStringWithPart = $"_part{part}_example";
        var pathWithPart = Path.Combine(inputDirectoryPath, year.ToString(), $"puzzle{day:00}{exampleStringWithPart}.txt");
        if (File.Exists(pathWithPart))
        {
            return pathWithPart;
        }

        var exampleStringWithoutPart = $"_example";
        var fileWithoutPart = Path.Combine(inputDirectoryPath, year.ToString(), $"puzzle{day:00}{exampleStringWithoutPart}.txt");
        if (File.Exists(fileWithoutPart))
        {
            return fileWithoutPart;
        }

        throw new FileNotFoundException("Could not find input file.", fileWithoutPart);
    }
}
