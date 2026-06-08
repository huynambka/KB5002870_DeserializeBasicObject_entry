using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class OfflineOfficeGraphEdge : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string QueryId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long FromNodeId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ToNodeId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FeatureName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FeatureValue { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime FeatureComputationTime { get; private set; }

	public OfflineOfficeGraphEdge(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("QueryId", out var value))
		{
			QueryId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("FromNodeId", out value) && value is long)
		{
			FromNodeId = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ToNodeId", out value) && value is long)
		{
			ToNodeId = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("FeatureName", out value))
		{
			FeatureName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("FeatureValue", out value))
		{
			FeatureValue = value as string;
		}
		if (entry.CustomProperties.TryGetValue("FeatureComputationTime", out value) && value is DateTime)
		{
			FeatureComputationTime = (DateTime)value;
		}
	}
}
