using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.Monitor;

internal class PolicySyncLatencyInformation
{
	private readonly Func<TimeSpan, TimeSpan> getLatencyValueDelegate;

	public ConfigurationObjectType ObjectType { get; set; }

	public int Count { get; set; }

	public Dictionary<LatencyType, TimeSpan> Latencies { get; private set; }

	public PolicySyncLatencyInformation(ConfigurationObjectType objectType, int count)
		: this(objectType, count, null)
	{
	}

	internal PolicySyncLatencyInformation(ConfigurationObjectType objectType, int count, Func<TimeSpan, TimeSpan> getLatencyValueDelegate)
	{
		Latencies = new Dictionary<LatencyType, TimeSpan>();
		ObjectType = objectType;
		Count = count;
		this.getLatencyValueDelegate = getLatencyValueDelegate;
	}

	public override string ToString()
	{
		ArgumentValidator.ThrowIfCollectionNullOrEmpty("Latencies", Latencies);
		string[] value = Latencies.Select((KeyValuePair<LatencyType, TimeSpan> entry) => $"{entry.Key}={(int)GetLatencyValue(entry.Value).TotalSeconds}").ToArray();
		return string.Format("Object={0},Count={1},{2};", ObjectType, Count, string.Join(",", value));
	}

	private TimeSpan GetLatencyValue(TimeSpan latency)
	{
		if (getLatencyValueDelegate == null)
		{
			return latency;
		}
		return getLatencyValueDelegate(latency);
	}
}
