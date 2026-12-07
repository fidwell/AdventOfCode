using AdventOfCode.Infrastructure;

namespace AdventOfCode.Tests.InfrastructureTests;

[TestClass]
public class FileUtilitiesTests
{
    [TestMethod]
    [DataRow(7, "puzzle07.txt", DisplayName = "Single-digit day")]
    [DataRow(12, "puzzle12.txt", DisplayName = "Two-digit day")]
    public void GetInputFilePath(int day, string expectedFileName) =>
        Assert.AreEqual(
            Path.Combine("input", "2026", expectedFileName),
            FileUtilities.GetInputFilePath("input", 2026, day));

    [TestMethod]
    public void GetExampleInputFilePath_PrefersThePartSpecificFile()
    {
        using var directory = new TemporaryDirectory();
        directory.WriteFile("shared", "2026", "puzzle07_example.txt");
        var partFile = directory.WriteFile("part 2", "2026", "puzzle07_part2_example.txt");

        Assert.AreEqual(partFile, FileUtilities.GetExampleInputFilePath(directory.FullPath, 2026, 7, 2));
    }

    [TestMethod]
    public void GetExampleInputFilePath_FallsBackToTheSharedFile()
    {
        using var directory = new TemporaryDirectory();
        var sharedFile = directory.WriteFile("shared", "2026", "puzzle07_example.txt");
        directory.WriteFile("part 1", "2026", "puzzle07_part1_example.txt");

        Assert.AreEqual(sharedFile, FileUtilities.GetExampleInputFilePath(directory.FullPath, 2026, 7, 2));
    }

    [TestMethod]
    public void GetExampleInputFilePath_WhenNoExampleExists_ThrowsWithTheSharedPath()
    {
        using var directory = new TemporaryDirectory();

        var exception = Assert.ThrowsExactly<FileNotFoundException>(
            () => FileUtilities.GetExampleInputFilePath(directory.FullPath, 2026, 7, 1));

        Assert.AreEqual(directory.PathTo("2026", "puzzle07_example.txt"), exception.FileName);
    }

    [TestMethod]
    public void SetUpDirectories_CreatesTheYearDirectory()
    {
        using var directory = new TemporaryDirectory();

        FileUtilities.SetUpDirectories(directory.FullPath, 2026);

        Assert.IsTrue(Directory.Exists(directory.PathTo("2026")));
    }

    [TestMethod]
    public void SetUpDirectories_KeepsAnExistingYearDirectory()
    {
        using var directory = new TemporaryDirectory();
        var existingFile = directory.WriteFile("input", "2026", "puzzle01.txt");

        FileUtilities.SetUpDirectories(directory.FullPath, 2026);

        Assert.IsTrue(File.Exists(existingFile));
    }

    [TestMethod]
    public void SetUpDirectories_WhenTheInputDirectoryIsMissing_Throws()
    {
        using var directory = new TemporaryDirectory();
        var missingDirectory = directory.PathTo("missing");

        Assert.ThrowsExactly<DirectoryNotFoundException>(() => FileUtilities.SetUpDirectories(missingDirectory, 2026));
        Assert.IsFalse(Directory.Exists(missingDirectory));
    }
}
