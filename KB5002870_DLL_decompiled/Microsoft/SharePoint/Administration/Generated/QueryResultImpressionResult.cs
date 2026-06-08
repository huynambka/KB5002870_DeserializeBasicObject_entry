using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class QueryResultImpressionResult : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int BlockType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ResultPosition { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Url { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PageImpressionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DocId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string WebId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ListId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UniqueId { get; private set; }

	public QueryResultImpressionResult(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("BlockType", out var value) && value is int)
		{
			BlockType = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ResultPosition", out value) && value is int)
		{
			ResultPosition = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Url", out value))
		{
			Url = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PageImpressionId", out value))
		{
			PageImpressionId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DocId", out value) && value is long)
		{
			DocId = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteId", out value))
		{
			SiteId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("WebId", out value))
		{
			WebId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ListId", out value))
		{
			ListId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UniqueId", out value))
		{
			UniqueId = value as string;
		}
	}
}
