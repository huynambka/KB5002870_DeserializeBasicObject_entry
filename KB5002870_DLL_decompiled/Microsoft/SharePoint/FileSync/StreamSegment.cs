namespace Microsoft.SharePoint.FileSync;

internal class StreamSegment
{
	public long Length { get; set; }

	public string SourceResourceId { get; set; }

	public string SourceETag { get; set; }
}
