using System.Net;

namespace AdventOfCode.Infrastructure;

public sealed record DownloadResult(DownloadStatus Status, HttpStatusCode? StatusCode = null, string? Reason = null)
{
    public bool HasInput => Status is DownloadStatus.AlreadyExists or DownloadStatus.Downloaded;
}
