namespace Microsoft.Office.Server.Search.ContentProcessing.Feeding;

internal class RecrawlProgress
{
	public ulong TotalCount { get; set; }

	public ulong Successes { get; set; }

	public ulong Failures { get; set; }
}
