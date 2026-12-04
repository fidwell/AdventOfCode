namespace AdventOfCode.Infrastructure;

public sealed class DateUtilities(TimeProvider timeProvider)
{
    /// <summary>
    /// Generates a list of all calendar day numbers that have a valid puzzle for the given year.
    /// </summary>
    /// <param name="year">The year to get puzzles for.</param>
    /// <returns>An IEnumerable of ints, where each int corresponds to a calendar day.</returns>
    public IEnumerable<int> ValidDaysForYear(int year) =>
        Enumerable.Range(1, PuzzlesPerYear(year)).Where(day => !IsInTheFuture(year, day));

    /// <summary>
    /// The final puzzle each year only needs to solve one part. This
    /// allows us to check whether the given day is the final year's
    /// puzzle, so we can skip the second part.
    /// </summary>
    /// <returns>Whether the given day's puzzle has a second part or not.</returns>
    public static bool HasPartTwo(int year, int day) => PuzzlesPerYear(year) != day;

    /// <summary>
    /// Determines whether there was a valid Advent of Code puzzle
    /// for the given day.
    /// </summary>
    /// <returns>False if the day is in the future, even if there will be a puzzle that day.</returns>
    public bool IsValidDay(int year, int day) =>
        day >= 1 && day <= PuzzlesPerYear(year) && !IsInTheFuture(year, day);

    /// <summary>
    /// Indicate whether Advent of Code was active during the given year.
    /// </summary>
    /// <returns>True if there were active puzzles in the current year;
    /// false if puzzles for this year are planned but unreleased</returns>
    public bool IsValidYear(int year) =>
        year >= 2015 && ValidDaysForYear(year).Any();

    /// <summary>
    /// Gets whatever today's date is in Eastern Standard Time, since
    /// that is the time zone that Advent of Code operates in.
    /// </summary>
    public DateTime TodayEST() =>
        timeProvider.GetUtcNow().ToOffset(TimeSpan.FromHours(-5)).Date;

    private static int PuzzlesPerYear(int year) => year < 2025 ? 25 : 12;

    private bool IsInTheFuture(int year, int day)
    {
        try
        {
            var date = new DateTime(year, 12, day);
            return date > TodayEST();
        }
        catch
        {
            // Invalid date parameters; return true so we skip this day.
            return true;
        }
    }
}
