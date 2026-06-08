using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SuiteSearchClick : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PageImpressionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ClickBlockIndex { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ClickResultIndex { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ClickType { get; private set; }

	public SuiteSearchClick(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("PageImpressionId", out var value))
		{
			PageImpressionId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ClickBlockIndex", out value))
		{
			ClickBlockIndex = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ClickResultIndex", out value))
		{
			ClickResultIndex = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ClickType", out value))
		{
			ClickType = value as string;
		}
	}
}
