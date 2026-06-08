using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SearchTopologyInvocationStatistics : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime CounterResetTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string NodeName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string EndpointId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int InvocationCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MinExecutionMilliseconds { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MaxExecutionMilliseconds { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AvgExecutionMilliseconds { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AvgNetworkMilliseconds { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MinTxDataSize { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MaxTxDataSize { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AvgTxDataSize { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long AggregateTxDataSize { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MinRxDataSize { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MaxRxDataSize { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AvgRxDataSize { get; private set; }

	public SearchTopologyInvocationStatistics(SPLogEventUsageEntry entry)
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
		if (entry.CustomProperties.TryGetValue("EndpointId", out value))
		{
			EndpointId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("InvocationCount", out value) && value is int)
		{
			InvocationCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("MinExecutionMilliseconds", out value) && value is long)
		{
			MinExecutionMilliseconds = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MaxExecutionMilliseconds", out value) && value is long)
		{
			MaxExecutionMilliseconds = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("AvgExecutionMilliseconds", out value) && value is double)
		{
			AvgExecutionMilliseconds = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("AvgNetworkMilliseconds", out value) && value is double)
		{
			AvgNetworkMilliseconds = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("MinTxDataSize", out value) && value is long)
		{
			MinTxDataSize = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MaxTxDataSize", out value) && value is long)
		{
			MaxTxDataSize = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("AvgTxDataSize", out value) && value is double)
		{
			AvgTxDataSize = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("AggregateTxDataSize", out value) && value is long)
		{
			AggregateTxDataSize = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MinRxDataSize", out value) && value is long)
		{
			MinRxDataSize = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MaxRxDataSize", out value) && value is long)
		{
			MaxRxDataSize = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("AvgRxDataSize", out value) && value is double)
		{
			AvgRxDataSize = (double)value;
		}
	}
}
