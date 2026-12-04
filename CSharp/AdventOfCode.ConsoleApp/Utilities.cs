namespace AdventOfCode.ConsoleApp;

internal static class Utilities
{
    /// <summary>
    /// The final puzzle each year only needs to solve one part. This
    /// allows us to check whether the given day is the final year's
    /// puzzle, so we can skip the second part.
    /// </summary>
    /// <param name="year"></param>
    /// <param name="day"></param>
    /// <returns>Whether the given day's puzzle has a second part or not.</returns>
    internal static bool HasPartTwo(int year, int day) => PuzzlesPerYear(year) != day;

    /// <summary>
    /// Generates a list of all calendar day numbers that have a valid puzzle for the given year.
    /// </summary>
    /// <param name="year">The year to get puzzles for.</param>
    /// <returns>An IEnumerable of ints, where each int corresponds to a calendar day.</returns>
    internal static IEnumerable<int> DaysForYear(int year) =>
        Enumerable.Range(1, PuzzlesPerYear(year)).Where(day => !IsInTheFuture(year, day));

    /// <summary>
    /// Determine whether Advent of Code was active during the given year.
    /// </summary>
    /// <param name="year"></param>
    /// <returns></returns>
    internal static bool IsValidYear(int year) => year >= 2015 && year <= DateTime.Today.Year;

    /// <summary>
    /// Determines whether there was a valid Advent of Code puzzle
    /// for the given day.
    /// </summary>
    /// <param name="year"></param>
    /// <param name="day"></param>
    /// <returns>false if the day is in the future, even if there will be a puzzle that day.</returns>
    internal static bool IsValidDay(int year, int day) =>
        day >= 1 && day <= PuzzlesPerYear(year);

    /// <summary>
    /// Gets whatever today's date is in Eastern Standard Time, since
    /// that is the time zone that Advent of Code operates in.
    /// </summary>
    internal static DateTime TodayEST() =>
        TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"));

    private static int PuzzlesPerYear(int year) => year < 2025 ? 25 : 12;

    private static bool IsInTheFuture(int year, int day)
    {
        try
        {
            var date = new DateTime(year, 12, day);
            return date > DateTime.Today;
        }
        catch
        {
            // Invalid date parameters; return true so we skip this day.
            return true;
        }
    }
}
