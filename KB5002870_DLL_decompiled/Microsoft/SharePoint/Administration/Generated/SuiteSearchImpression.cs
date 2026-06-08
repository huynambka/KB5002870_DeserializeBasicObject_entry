using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SuiteSearchImpression : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PageImpressionId { get; private set; }

	public SuiteSearchImpression(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("PageImpressionId", out var value))
		{
			PageImpressionId = value as string;
		}
	}
}
