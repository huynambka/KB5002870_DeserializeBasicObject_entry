using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class QueryBoxUsage : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PageUrl { get; private set; }

	public QueryBoxUsage(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("PageUrl", out var value))
		{
			PageUrl = value as string;
		}
	}
}
