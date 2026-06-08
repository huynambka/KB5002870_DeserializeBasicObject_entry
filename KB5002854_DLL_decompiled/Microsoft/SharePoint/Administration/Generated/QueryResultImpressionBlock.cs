using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class QueryResultImpressionBlock : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid BlockId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int BlockIndex { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int BlockType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int QueryConditionRuleType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TotalResultCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PageImpressionId { get; private set; }

	public QueryResultImpressionBlock(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("BlockId", out var value) && value is Guid)
		{
			BlockId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("BlockIndex", out value) && value is int)
		{
			BlockIndex = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("BlockType", out value) && value is int)
		{
			BlockType = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("QueryConditionRuleType", out value) && value is int)
		{
			QueryConditionRuleType = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalResultCount", out value))
		{
			TotalResultCount = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PageImpressionId", out value))
		{
			PageImpressionId = value as string;
		}
	}
}
