using AdventOfCode.Core;

namespace AdventOfCode.Tests.CoreTests;

[TestClass]
public class EnumerableExtensionTests
{
    [TestMethod]
    public void AllPermutationsTest()
    {
        var permutations = new List<string> { "a", "b", "c" }.AllPermutations();
        Assert.HasCount(6, permutations);

        Assert.ContainsSingle(p => Enumerable.SequenceEqual(p, ["a", "b", "c"]), permutations);
        Assert.ContainsSingle(p => Enumerable.SequenceEqual(p, ["a", "c", "b"]), permutations);
        Assert.ContainsSingle(p => Enumerable.SequenceEqual(p, ["b", "a", "c"]), permutations);
        Assert.ContainsSingle(p => Enumerable.SequenceEqual(p, ["b", "c", "a"]), permutations);
        Assert.ContainsSingle(p => Enumerable.SequenceEqual(p, ["c", "a", "b"]), permutations);
        Assert.ContainsSingle(p => Enumerable.SequenceEqual(p, ["c", "b", "a"]), permutations);
    }
}
