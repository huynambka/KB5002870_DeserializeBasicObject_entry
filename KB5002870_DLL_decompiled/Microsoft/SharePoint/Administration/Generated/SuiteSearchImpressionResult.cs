using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SuiteSearchImpressionResult : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PageImpressionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string BlockIndex { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ChangedDate { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ResultId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ResultPosition { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ResultType { get; private set; }

	public SuiteSearchImpressionResult(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("PageImpressionId", out var value))
		{
			PageImpressionId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("BlockIndex", out value))
		{
			BlockIndex = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ChangedDate", out value))
		{
			ChangedDate = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ResultId", out value))
		{
			ResultId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ResultPosition", out value))
		{
			ResultPosition = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ResultType", out value))
		{
			ResultType = value as string;
		}
	}
}
