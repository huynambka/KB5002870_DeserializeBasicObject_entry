using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Monitoring;

[DataContract]
public sealed class QueryHealthMonitoringSettings
{
	[DataMember]
	public bool VerboseQueryMonitoring;

	[DataMember]
	public int VerboseLatencyThreshold = 60000;

	[DataMember]
	public string[] VerboseFilters = new string[Enum.GetValues(typeof(QueryAggregatorFilterType)).Length];

	[DataMember]
	public bool[] AggregatorFilters = new bool[Enum.GetValues(typeof(QueryAggregatorFilterType)).Length];

	[DataMember]
	public int AggregatedBufferFlushTimeoutMinutes = 1;

	[DataMember]
	public int BufferFlushThreshold = 5000;

	[DataMember]
	public int LatencyTrendBucketMs = 50;

	[DataMember]
	public bool LatencyTrendUseAggregation;

	[DataMember]
	public int MaxSizeMb = 12288;

	[DataMember]
	public int RetentionPeriodDays = 14;

	public QueryHealthMonitoringSettings()
	{
		for (int i = 0; i < AggregatorFilters.Length; i++)
		{
			AggregatorFilters[i] = false;
			VerboseFilters[i] = "";
		}
	}

	internal static int NumFilters()
	{
		return Enum.GetValues(typeof(QueryAggregatorFilterType)).Length;
	}
}
