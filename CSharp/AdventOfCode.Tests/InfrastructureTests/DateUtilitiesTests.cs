using System.Globalization;
using AdventOfCode.Infrastructure;
using Microsoft.Extensions.Time.Testing;

namespace AdventOfCode.Tests.InfrastructureTests;

[TestClass]
public class DateUtilitiesTests
{
    private const string NoonUtcDecember4th2026 = "2026-12-04T12:00:00Z";

    [TestMethod]
    [DataRow("2026-12-04T04:59:59Z", 2026, 12, 3, DisplayName = "Before midnight Eastern")]
    [DataRow("2026-12-04T05:00:00Z", 2026, 12, 4, DisplayName = "At midnight Eastern")]
    [DataRow("2027-01-01T03:00:00Z", 2026, 12, 31, DisplayName = "New year in UTC but not in Eastern")]
    public void TodayEST(string utcNow, int expectedYear, int expectedMonth, int expectedDay)
    {
        var dates = CreateDateUtilities(utcNow);
        Assert.AreEqual(new DateTime(expectedYear, expectedMonth, expectedDay), dates.TodayEST());
    }

    [TestMethod]
    [DataRow(2024, 1, true, DisplayName = "First day")]
    [DataRow(2024, 25, true, DisplayName = "Last day before 2025")]
    [DataRow(2024, 26, false, DisplayName = "After last day before 2025")]
    [DataRow(2025, 12, true, DisplayName = "Last day from 2025")]
    [DataRow(2025, 13, false, DisplayName = "After last day from 2025")]
    [DataRow(2026, 0, false, DisplayName = "Day zero")]
    [DataRow(2026, -1, false, DisplayName = "Negative day")]
    [DataRow(2026, 4, true, DisplayName = "Today")]
    [DataRow(2026, 5, false, DisplayName = "Tomorrow")]
    [DataRow(2027, 1, false, DisplayName = "Next year")]
    public void IsValidDay(int year, int day, bool expected)
    {
        var dates = CreateDateUtilities(NoonUtcDecember4th2026);
        Assert.AreEqual(expected, dates.IsValidDay(year, day));
    }

    [TestMethod]
    [DataRow("2026-12-04T04:59:59Z", false, DisplayName = "One second before unlock")]
    [DataRow("2026-12-04T05:00:00Z", true, DisplayName = "At unlock")]
    public void IsValidDay_AtUnlockTime(string utcNow, bool expected)
    {
        var dates = CreateDateUtilities(utcNow);
        Assert.AreEqual(expected, dates.IsValidDay(2026, 4));
    }

    [TestMethod]
    [DataRow(NoonUtcDecember4th2026, 2014, false, DisplayName = "Before the first event")]
    [DataRow(NoonUtcDecember4th2026, 2015, true, DisplayName = "First event")]
    [DataRow(NoonUtcDecember4th2026, 2026, true, DisplayName = "Current event")]
    [DataRow(NoonUtcDecember4th2026, 2027, false, DisplayName = "Next year")]
    [DataRow("2027-11-30T12:00:00Z", 2027, false, DisplayName = "Current year before December")]
    [DataRow("2027-11-30T12:00:00Z", 2026, true, DisplayName = "Previous year before December")]
    [DataRow("2026-12-01T04:59:59Z", 2026, false, DisplayName = "One second before the first unlock")]
    [DataRow("2026-12-01T05:00:00Z", 2026, true, DisplayName = "At the first unlock")]
    [DataRow(NoonUtcDecember4th2026, 10000, false, DisplayName = "Outside the DateTime range")]
    public void IsValidYear(string utcNow, int year, bool expected)
    {
        var dates = CreateDateUtilities(utcNow);
        Assert.AreEqual(expected, dates.IsValidYear(year));
    }

    [TestMethod]
    [DataRow(2015, 25, DisplayName = "Past year before 2025")]
    [DataRow(2025, 12, DisplayName = "Past year from 2025")]
    [DataRow(2026, 4, DisplayName = "Current year")]
    [DataRow(2027, 0, DisplayName = "Next year")]
    public void ValidDaysForYear(int year, int expectedLastDay)
    {
        var dates = CreateDateUtilities(NoonUtcDecember4th2026);
        var expected = Enumerable.Range(1, expectedLastDay).ToList();
        Assert.AreSequenceEqual(expected, [.. dates.ValidDaysForYear(year)]);
    }

    [TestMethod]
    [DataRow(2024, 24, true, DisplayName = "Second-last day before 2025")]
    [DataRow(2024, 25, false, DisplayName = "Last day before 2025")]
    [DataRow(2025, 11, true, DisplayName = "Second-last day from 2025")]
    [DataRow(2025, 12, false, DisplayName = "Last day from 2025")]
    public void HasPartTwo(int year, int day, bool expected) =>
        Assert.AreEqual(expected, DateUtilities.HasPartTwo(year, day));

    private static DateUtilities CreateDateUtilities(string utcNow) =>
        new(new FakeTimeProvider(DateTimeOffset.Parse(utcNow, CultureInfo.InvariantCulture)));
}
