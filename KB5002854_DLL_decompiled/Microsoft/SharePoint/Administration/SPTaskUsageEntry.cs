using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTaskUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private short m_Requests;

	private short m_Queries;

	private long m_QueryDurationSum;

	private short m_ServiceCalls;

	private long m_ServiceCallDurationSum;

	private long m_Duration;

	private string m_Title;

	private long m_SqlLogicalReads;

	private long m_CPUMCycles;

	private long m_CPUDuration;

	private long m_distributedCacheReads;

	private long m_distributedCacheReadsDuration;

	private long m_distributedCacheWrites;

	private long m_distributedCacheWritesDuration;

	private long m_distributedCacheMisses;

	private long m_distributedCacheReadsSize;

	private long m_distributedCacheWritesSize;

	private long m_distributedCacheHits;

	private long m_distributedCacheFailures;

	private long m_distributedCachedObjectsRequested;

	private long? m_ManagedMemoryBytes;

	private long? m_ManagedMemoryBytesLOH;

	private string m_ProcessName;

	private int m_ProcessId;

	public override Type ParentType => typeof(SPTaskUsageDefinition);

	public string Title
	{
		get
		{
			return m_Title;
		}
		set
		{
			m_Title = value;
		}
	}

	public short RequestCount
	{
		get
		{
			return m_Requests;
		}
		set
		{
			m_Requests = value;
		}
	}

	public short QueryCount
	{
		get
		{
			return m_Queries;
		}
		set
		{
			m_Queries = value;
		}
	}

	public long QueryDurationSum
	{
		get
		{
			return m_QueryDurationSum;
		}
		set
		{
			m_QueryDurationSum = value;
		}
	}

	public short ServiceCallCount
	{
		get
		{
			return m_ServiceCalls;
		}
		set
		{
			m_ServiceCalls = value;
		}
	}

	public long ServiceCallDurationSum
	{
		get
		{
			return m_ServiceCallDurationSum;
		}
		set
		{
			m_ServiceCallDurationSum = value;
		}
	}

	public long Duration
	{
		get
		{
			return m_Duration;
		}
		set
		{
			m_Duration = value;
		}
	}

	public long SqlLogicalReads
	{
		get
		{
			return m_SqlLogicalReads;
		}
		set
		{
			m_SqlLogicalReads = value;
		}
	}

	public long CPUMCycles
	{
		get
		{
			return m_CPUMCycles;
		}
		set
		{
			m_CPUMCycles = value;
		}
	}

	public long CPUDuration
	{
		get
		{
			return m_CPUDuration;
		}
		set
		{
			m_CPUDuration = value;
		}
	}

	public long DistributedCacheReads
	{
		get
		{
			return m_distributedCacheReads;
		}
		set
		{
			m_distributedCacheReads = value;
		}
	}

	public long DistributedCacheReadsDuration
	{
		get
		{
			return m_distributedCacheReadsDuration;
		}
		set
		{
			m_distributedCacheReadsDuration = value;
		}
	}

	public long DistributedCacheWrites
	{
		get
		{
			return m_distributedCacheWrites;
		}
		set
		{
			m_distributedCacheWrites = value;
		}
	}

	public long DistributedCacheWritesDuration
	{
		get
		{
			return m_distributedCacheWritesDuration;
		}
		set
		{
			m_distributedCacheWritesDuration = value;
		}
	}

	public long DistributedCacheWritesSize
	{
		get
		{
			return m_distributedCacheWritesSize;
		}
		set
		{
			m_distributedCacheWritesSize = value;
		}
	}

	public long DistributedCacheReadsSize
	{
		get
		{
			return m_distributedCacheReadsSize;
		}
		set
		{
			m_distributedCacheReadsSize = value;
		}
	}

	public long DistributedCacheMisses
	{
		get
		{
			return m_distributedCacheMisses;
		}
		set
		{
			m_distributedCacheMisses = value;
		}
	}

	public long DistributedCacheHits
	{
		get
		{
			return m_distributedCacheHits;
		}
		set
		{
			m_distributedCacheHits = value;
		}
	}

	public long DistributedCacheFailures
	{
		get
		{
			return m_distributedCacheFailures;
		}
		set
		{
			m_distributedCacheFailures = value;
		}
	}

	public long DistributedCachedObjectsRequested
	{
		get
		{
			return m_distributedCachedObjectsRequested;
		}
		set
		{
			m_distributedCachedObjectsRequested = value;
		}
	}

	public long? ManagedMemoryBytes
	{
		get
		{
			return m_ManagedMemoryBytes;
		}
		set
		{
			m_ManagedMemoryBytes = value;
		}
	}

	public long? ManagedMemoryBytesLOH
	{
		get
		{
			return m_ManagedMemoryBytesLOH;
		}
		set
		{
			m_ManagedMemoryBytesLOH = value;
		}
	}

	public string ProcessName
	{
		get
		{
			return m_ProcessName;
		}
		set
		{
			m_ProcessName = value;
		}
	}

	public int ProcessId
	{
		get
		{
			return m_ProcessId;
		}
		set
		{
			m_ProcessId = value;
		}
	}

	internal SPTaskUsageEntry()
	{
	}

	internal SPTaskUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<short>("RequestCount", out m_Requests);
		info.TryGetValue<short>("QueryCount", out m_Queries);
		info.TryGetValue<long>("QueryDurationSum", out m_QueryDurationSum);
		info.TryGetValue<short>("ServiceCallCount", out m_ServiceCalls);
		info.TryGetValue<long>("ServiceCallDurationSum", out m_ServiceCallDurationSum);
		info.TryGetValue<long>("Duration", out m_Duration);
		info.TryGetValue<string>("Title", out m_Title);
		info.TryGetValue<long>("SqlLogicalReads", out m_SqlLogicalReads);
		info.TryGetValue<long>("CPUMCycles", out m_CPUMCycles);
		info.TryGetValue<long>("DistributedCacheReads", out m_distributedCacheReads);
		info.TryGetValue<long>("DistributedCacheReadsDuration", out m_distributedCacheReadsDuration);
		info.TryGetValue<long>("DistributedCacheReadsSize", out m_distributedCacheReadsSize);
		info.TryGetValue<long>("DistributedCacheWrites", out m_distributedCacheWrites);
		info.TryGetValue<long>("DistributedCacheWritesDuration", out m_distributedCacheWritesDuration);
		info.TryGetValue<long>("DistributedCacheWritesSize", out m_distributedCacheWritesSize);
		info.TryGetValue<long>("DistributedCacheMisses", out m_distributedCacheMisses);
		info.TryGetValue<long>("DistributedCacheHits", out m_distributedCacheHits);
		info.TryGetValue<long>("DistributedCacheFailures", out m_distributedCacheFailures);
		info.TryGetValue<long>("DistributedCachedObjectsRequested", out m_distributedCachedObjectsRequested);
		info.TryGetValue<long?>("ManagedMemoryBytes", out m_ManagedMemoryBytes);
		info.TryGetValue<long?>("ManagedMemoryBytesLOH", out m_ManagedMemoryBytesLOH);
		info.TryGetValue<long>("CPUDuration", out m_CPUDuration);
		info.TryGetValue<string>("ProcessName", out m_ProcessName);
		info.TryGetValue<int>("ProcessId", out m_ProcessId);
	}

	internal static SPTaskUsageEntry FromDataRecord(IDataRecord dataRecord)
	{
		return new SPTaskUsageEntry(SPDiagnosticsEntry.GetKeyValuePairFromDataRecord(dataRecord));
	}

	public SPTaskUsageEntry(object[] values)
		: base(values)
	{
		SPUsageValueIterator sPUsageValueIterator = new SPUsageValueIterator(values);
		sPUsageValueIterator.Skip(SPUsageEntry.CommonColumnCount);
		RequestCount = sPUsageValueIterator.Next<short>();
		QueryCount = sPUsageValueIterator.Next<short>();
		m_QueryDurationSum = sPUsageValueIterator.Next<long>();
		ServiceCallCount = sPUsageValueIterator.Next<short>();
		m_ServiceCallDurationSum = sPUsageValueIterator.Next<long>();
		m_Duration = sPUsageValueIterator.Next<long>();
		m_Title = sPUsageValueIterator.Next<string>();
		m_SqlLogicalReads = sPUsageValueIterator.Next<long>();
		m_CPUMCycles = sPUsageValueIterator.Next<long>();
		m_distributedCacheReads = sPUsageValueIterator.Next<long>();
		m_distributedCacheReadsDuration = sPUsageValueIterator.Next<long>();
		m_distributedCacheReadsSize = sPUsageValueIterator.Next<long>();
		m_distributedCacheWrites = sPUsageValueIterator.Next<long>();
		m_distributedCacheWritesDuration = sPUsageValueIterator.Next<long>();
		m_distributedCacheWritesSize = sPUsageValueIterator.Next<long>();
		m_distributedCacheMisses = sPUsageValueIterator.Next<long>();
		m_distributedCacheHits = sPUsageValueIterator.Next<long>();
		m_distributedCacheFailures = sPUsageValueIterator.Next<long>();
		m_distributedCachedObjectsRequested = sPUsageValueIterator.Next<long>();
		m_ManagedMemoryBytes = sPUsageValueIterator.Next<long?>();
		m_ManagedMemoryBytesLOH = sPUsageValueIterator.Next<long?>();
		m_CPUDuration = sPUsageValueIterator.Next<long>();
		m_ProcessName = sPUsageValueIterator.Next<string>();
		m_ProcessId = sPUsageValueIterator.Next<int>();
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		GetBaseObjectData(info);
		info.AddValue("RequestCount", m_Requests);
		info.AddValue("QueryCount", m_Queries);
		info.AddValue("QueryDurationSum", m_QueryDurationSum);
		info.AddValue("ServiceCallCount", m_ServiceCalls);
		info.AddValue("ServiceCallDurationSum", m_ServiceCallDurationSum);
		info.AddValue("Duration", m_Duration);
		info.AddValue("Title", m_Title);
		info.AddValue("SqlLogicalReads", m_SqlLogicalReads);
		info.AddValue("CPUMCycles", m_CPUMCycles);
		info.AddValue("DistributedCacheReads", m_distributedCacheReads);
		info.AddValue("DistributedCacheReadsDuration", m_distributedCacheReadsDuration);
		info.AddValue("DistributedCacheWrites", m_distributedCacheWrites);
		info.AddValue("DistributedCacheWritesDuration", m_distributedCacheWritesDuration);
		info.AddValue("DistributedCacheReadsSize", m_distributedCacheReadsSize);
		info.AddValue("DistributedCacheWritesSize", m_distributedCacheWritesSize);
		info.AddValue("DistributedCacheMisses", m_distributedCacheMisses);
		info.AddValue("DistributedCacheHits", m_distributedCacheHits);
		info.AddValue("DistributedCacheFailures", m_distributedCacheFailures);
		info.AddValue("DistributedCachedObjectsRequested", m_distributedCachedObjectsRequested);
		info.AddValue("ManagedMemoryBytes", m_ManagedMemoryBytes);
		info.AddValue("ManagedMemoryBytesLOH", m_ManagedMemoryBytesLOH);
		info.AddValue("CPUDuration", m_CPUDuration);
		info.AddValue("ProcessName", m_ProcessName);
		info.AddValue("ProcessId", m_ProcessId);
	}
}
