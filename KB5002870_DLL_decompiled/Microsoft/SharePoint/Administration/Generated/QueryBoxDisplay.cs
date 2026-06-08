using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class QueryBoxDisplay : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string WebTemplate { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PageTemplate { get; private set; }

	public QueryBoxDisplay(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("WebTemplate", out var value))
		{
			WebTemplate = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PageTemplate", out value))
		{
			PageTemplate = value as string;
		}
	}
}
