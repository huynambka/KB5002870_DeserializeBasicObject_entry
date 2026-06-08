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
public sealed class SPTimerJobUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid m_ServiceId;

	private Guid m_WebApplicationId;

	private Guid m_JobId;

	private Guid m_ServerId;

	private int m_Status;

	private DateTime m_StartTime;

	private DateTime m_EndTime;

	private string m_WebApplicationName;

	private string m_JobTitle;

	private int m_Requests;

	private int m_Queries;

	private long m_QueryDurationSum;

	private short m_ServiceCalls;

	private long m_ServiceCallDurationSum;

	private long m_Duration;

	private long m_CPUMCycles;

	private long m_CPUDuration;

	private long? m_ManagedMemoryBytes;

	private long? m_ManagedMemoryBytesLOH;

	public override Type ParentType => typeof(SPTimerJobUsageDefinition);

	public Guid ServiceId
	{
		get
		{
			return m_ServiceId;
		}
		set
		{
			m_ServiceId = value;
		}
	}

	public Guid WebApplicationId
	{
		get
		{
			return m_WebApplicationId;
		}
		set
		{
			m_WebApplicationId = value;
		}
	}

	public Guid JobId
	{
		get
		{
			return m_JobId;
		}
		set
		{
			m_JobId = value;
		}
	}

	public Guid ServerId
	{
		get
		{
			return m_ServerId;
		}
		set
		{
			m_ServerId = value;
		}
	}

	public int Status
	{
		get
		{
			return m_Status;
		}
		set
		{
			m_Status = value;
		}
	}

	public DateTime StartTime
	{
		get
		{
			return m_StartTime;
		}
		set
		{
			m_StartTime = value.ToUniversalTime();
		}
	}

	public DateTime EndTime
	{
		get
		{
			return m_EndTime;
		}
		set
		{
			m_EndTime = value.ToUniversalTime();
		}
	}

	public string WebApplicationName
	{
		get
		{
			return m_WebApplicationName;
		}
		set
		{
			m_WebApplicationName = value;
		}
	}

	public string JobTitle
	{
		get
		{
			return m_JobTitle;
		}
		set
		{
			m_JobTitle = value;
		}
	}

	public int RequestCount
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

	public int QueryCount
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

	internal SPTimerJobUsageEntry()
	{
		m_StartTime = (m_EndTime = DateTime.UtcNow);
	}

	internal SPTimerJobUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid>("ServiceId", out m_ServiceId);
		info.TryGetValue<Guid>("WebApplicationId", out m_WebApplicationId);
		info.TryGetValue<Guid>("JobId", out m_JobId);
		info.TryGetValue<Guid>("ServerId", out m_ServerId);
		info.TryGetValue<int>("Status", out m_Status);
		info.TryGetValue<DateTime>("StartTime", out m_StartTime);
		info.TryGetValue<DateTime>("EndTime", out m_EndTime);
		info.TryGetValue<string>("WebApplicationName", out m_WebApplicationName);
		info.TryGetValue<string>("JobTitle", out m_JobTitle);
		info.TryGetValue<int>("RequestCount", out m_Requests);
		info.TryGetValue<int>("QueryCount", out m_Queries);
		info.TryGetValue<long>("QueryDurationSum", out m_QueryDurationSum);
		info.TryGetValue<short>("ServiceCallCount", out m_ServiceCalls);
		info.TryGetValue<long>("ServiceCallDurationSum", out m_ServiceCallDurationSum);
		info.TryGetValue<long>("Duration", out m_Duration);
		info.TryGetValue<long>("CPUMCycles", out m_CPUMCycles);
		info.TryGetValue<long>("CPUDuration", out m_CPUDuration);
		info.TryGetValue<long?>("ManagedMemoryBytes", out m_ManagedMemoryBytes);
		info.TryGetValue<long?>("ManagedMemoryBytesLOH", out m_ManagedMemoryBytesLOH);
	}

	internal static SPTimerJobUsageEntry FromDataRecord(IDataRecord dataRecord)
	{
		return new SPTimerJobUsageEntry(SPDiagnosticsEntry.GetKeyValuePairFromDataRecord(dataRecord));
	}

	public SPTimerJobUsageEntry(object[] value)
		: base(value)
	{
		m_ServiceId = (Guid)value[SPUsageEntry.CommonColumnCount];
		m_WebApplicationId = (Guid)value[SPUsageEntry.CommonColumnCount + 1];
		m_JobId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
		m_ServerId = (Guid)value[SPUsageEntry.CommonColumnCount + 3];
		m_Status = (int)value[SPUsageEntry.CommonColumnCount + 4];
		m_StartTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 5];
		m_EndTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 6];
		m_WebApplicationName = (string)value[SPUsageEntry.CommonColumnCount + 7];
		m_JobTitle = (string)value[SPUsageEntry.CommonColumnCount + 8];
		m_Requests = (int)value[SPUsageEntry.CommonColumnCount + 9];
		QueryCount = (int)value[SPUsageEntry.CommonColumnCount + 10];
		m_QueryDurationSum = (long)value[SPUsageEntry.CommonColumnCount + 11];
		m_ServiceCalls = (short)value[SPUsageEntry.CommonColumnCount + 12];
		m_ServiceCallDurationSum = (long)value[SPUsageEntry.CommonColumnCount + 13];
		m_Duration = (long)value[SPUsageEntry.CommonColumnCount + 14];
		m_CPUMCycles = (long)value[SPUsageEntry.CommonColumnCount + 15];
		m_CPUDuration = (long)value[SPUsageEntry.CommonColumnCount + 16];
		m_ManagedMemoryBytes = (long?)value[SPUsageEntry.CommonColumnCount + 17];
		m_ManagedMemoryBytesLOH = (long?)value[SPUsageEntry.CommonColumnCount + 18];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("ServiceId", m_ServiceId);
		info.AddValue("WebApplicationId", m_WebApplicationId);
		info.AddValue("JobId", m_JobId);
		info.AddValue("ServerId", m_ServerId);
		info.AddValue("Status", m_Status);
		info.AddValue("StartTime", m_StartTime);
		info.AddValue("EndTime", m_EndTime);
		info.AddValue("WebApplicationName", m_WebApplicationName);
		info.AddValue("JobTitle", m_JobTitle);
		info.AddValue("RequestCount", m_Requests);
		info.AddValue("QueryCount", m_Queries);
		info.AddValue("QueryDurationSum", m_QueryDurationSum);
		info.AddValue("ServiceCallCount", m_ServiceCalls);
		info.AddValue("ServiceCallDurationSum", m_ServiceCallDurationSum);
		info.AddValue("Duration", m_Duration);
		info.AddValue("CPUMCycles", m_CPUMCycles);
		info.AddValue("CPUDuration", m_CPUDuration);
		info.AddValue("ManagedMemoryBytes", m_ManagedMemoryBytes);
		info.AddValue("ManagedMemoryBytesLOH", m_ManagedMemoryBytesLOH);
	}
}
