using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SearchTopologyRemotingStatistics : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime CounterResetTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string NodeName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ConnectionRetries { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ConnectionTimeouts { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long EndpointRetries { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long StaleServiceReferenceExceptions { get; private set; }

	public SearchTopologyRemotingStatistics(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("CounterResetTime", out var value) && value is DateTime)
		{
			CounterResetTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("NodeName", out value))
		{
			NodeName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ConnectionRetries", out value) && value is long)
		{
			ConnectionRetries = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ConnectionTimeouts", out value) && value is long)
		{
			ConnectionTimeouts = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("EndpointRetries", out value) && value is long)
		{
			EndpointRetries = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("StaleServiceReferenceExceptions", out value) && value is long)
		{
			StaleServiceReferenceExceptions = (long)value;
		}
	}
}
