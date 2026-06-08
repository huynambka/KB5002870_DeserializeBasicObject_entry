using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SuiteSearchImpressionBlock : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PageImpressionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string BlockIndex { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string BlockType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Latency { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SourcePageImpressionId { get; private set; }

	public SuiteSearchImpressionBlock(SPLogEventUsageEntry entry)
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
		if (entry.CustomProperties.TryGetValue("BlockType", out value))
		{
			BlockType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Latency", out value))
		{
			Latency = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SourcePageImpressionId", out value))
		{
			SourcePageImpressionId = value as string;
		}
	}
}
