using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SuiteSearchSmiley : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PageImpressionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SmileyType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Message { get; private set; }

	public SuiteSearchSmiley(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("PageImpressionId", out var value))
		{
			PageImpressionId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SmileyType", out value))
		{
			SmileyType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Message", out value))
		{
			Message = value as string;
		}
	}
}
