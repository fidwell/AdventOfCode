namespace AdventOfCode.Infrastructure;

public static class FileUtilities
{
    public static void SetUpDirectories(string inputDirectory, int year)
    {
        if (!Directory.Exists(inputDirectory))
        {
            throw new DirectoryNotFoundException("Could not find directory", inputDirectory);
        }

        var thisYearDirectory = Path.Join(inputDirectory, year.ToString());
        if (!Directory.Exists(thisYearDirectory))
        {
            Directory.CreateDirectory(thisYearDirectory);
        }
    }

    public static string GetInputFilePath(string inputDirectoryPath, int year, int day) =>
        PuzzleFilePath(inputDirectoryPath, year, day, string.Empty);

    public static string GetExampleInputFilePath(string inputDirectoryPath, int year, int day, int part)
    {
        var exampleStringWithPart = $"_part{part}_example";
        var pathWithPart = PuzzleFilePath(inputDirectoryPath, year, day, exampleStringWithPart);
        if (File.Exists(pathWithPart))
        {
            return pathWithPart;
        }

        var exampleStringWithoutPart = $"_example";
        var fileWithoutPart = PuzzleFilePath(inputDirectoryPath, year, day, exampleStringWithoutPart);
        if (File.Exists(fileWithoutPart))
        {
            return fileWithoutPart;
        }

        throw new FileNotFoundException("Could not find input file.", fileWithoutPart);
    }

    public static bool DoesFileExist(string filePath) => File.Exists(filePath);

    private static string PuzzleFilePath(string inputDirectoryPath, int year, int day, string suffix) =>
        Path.Combine(inputDirectoryPath, year.ToString(), $"puzzle{day:00}{suffix}.txt");
}
