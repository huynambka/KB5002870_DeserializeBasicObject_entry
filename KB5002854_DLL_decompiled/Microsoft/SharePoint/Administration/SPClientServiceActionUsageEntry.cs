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
public sealed class SPClientServiceActionUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid m_RequestId;

	private DateTime m_StartTime;

	private long m_Duration;

	private string m_ActionName;

	private string m_ExceptionDetails;

	private int m_ErrorCode;

	private int m_QueryCount;

	private long m_QueryDurationSum;

	private int m_ActionOrder;

	private long m_CPUDuration;

	private long m_ManagedMemoryBytes;

	private long m_ManagedMemoryBytesLOH;

	private string m_Description;

	public override Type ParentType => typeof(SPClientServiceActionUsageDefinition);

	public Guid RequestId
	{
		get
		{
			return m_RequestId;
		}
		set
		{
			m_RequestId = value;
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

	public long ManagedMemoryBytes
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

	public long ManagedMemoryBytesLOH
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

	public string ActionName
	{
		get
		{
			return m_ActionName;
		}
		set
		{
			m_ActionName = value;
		}
	}

	public string ExceptionDetails
	{
		get
		{
			return m_ExceptionDetails;
		}
		set
		{
			m_ExceptionDetails = value;
		}
	}

	public int ErrorCode
	{
		get
		{
			return m_ErrorCode;
		}
		set
		{
			m_ErrorCode = value;
		}
	}

	public int QueryCount
	{
		get
		{
			return m_QueryCount;
		}
		set
		{
			m_QueryCount = value;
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

	public int ActionOrder
	{
		get
		{
			return m_ActionOrder;
		}
		set
		{
			m_ActionOrder = value;
		}
	}

	public string Description
	{
		get
		{
			return m_Description;
		}
		set
		{
			m_Description = value;
		}
	}

	internal SPClientServiceActionUsageEntry()
	{
		m_StartTime = DateTime.UtcNow;
	}

	internal SPClientServiceActionUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid>("RequestId", out m_RequestId);
		info.TryGetValue<DateTime>("StartTime", out m_StartTime);
		info.TryGetValue<long>("Duration", out m_Duration);
		info.TryGetValue<string>("ActionName", out m_ActionName);
		info.TryGetValue<string>("ExceptionDetails", out m_ExceptionDetails);
		info.TryGetValue<int>("ErrorCode", out m_ErrorCode);
		info.TryGetValue<int>("QueryCount", out m_QueryCount);
		info.TryGetValue<long>("QueryDurationSum", out m_QueryDurationSum);
		info.TryGetValue<int>("ActionOrder", out m_ActionOrder);
		info.TryGetValue<long>("CPUDuration", out m_CPUDuration);
		info.TryGetValue<long>("ManagedMemoryBytes", out m_CPUDuration);
		info.TryGetValue<long>("ManagedMemoryBytesLOH", out m_CPUDuration);
		info.TryGetValue<string>("Description", out m_Description);
	}

	internal static SPClientServiceActionUsageEntry FromDataRecord(IDataRecord dataRecord)
	{
		return new SPClientServiceActionUsageEntry(SPDiagnosticsEntry.GetKeyValuePairFromDataRecord(dataRecord));
	}

	public SPClientServiceActionUsageEntry(object[] value)
		: base(value)
	{
		m_RequestId = (Guid)value[SPUsageEntry.CommonColumnCount];
		m_StartTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 1];
		m_Duration = (long)value[SPUsageEntry.CommonColumnCount + 2];
		m_ActionName = (string)value[SPUsageEntry.CommonColumnCount + 3];
		m_ExceptionDetails = (string)value[SPUsageEntry.CommonColumnCount + 4];
		m_ErrorCode = (int)value[SPUsageEntry.CommonColumnCount + 5];
		m_QueryCount = (int)value[SPUsageEntry.CommonColumnCount + 6];
		m_QueryDurationSum = (long)value[SPUsageEntry.CommonColumnCount + 7];
		m_ActionOrder = (int)value[SPUsageEntry.CommonColumnCount + 8];
		m_CPUDuration = (long)value[SPUsageEntry.CommonColumnCount + 9];
		m_ManagedMemoryBytes = (long)value[SPUsageEntry.CommonColumnCount + 10];
		m_ManagedMemoryBytesLOH = (long)value[SPUsageEntry.CommonColumnCount + 11];
		m_Description = (string)value[SPUsageEntry.CommonColumnCount + 12];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("RequestId", m_RequestId);
		info.AddValue("StartTime", m_StartTime);
		info.AddValue("Duration", m_Duration);
		info.AddValue("ActionName", m_ActionName);
		info.AddValue("ExceptionDetails", m_ExceptionDetails);
		info.AddValue("ErrorCode", m_ErrorCode);
		info.AddValue("QueryCount", m_QueryCount);
		info.AddValue("QueryDurationSum", m_QueryDurationSum);
		info.AddValue("ActionOrder", m_ActionOrder);
		info.AddValue("CPUDuration", m_CPUDuration);
		info.AddValue("ManagedMemoryBytes", m_ManagedMemoryBytes);
		info.AddValue("ManagedMemoryBytesLOH", m_ManagedMemoryBytesLOH);
		info.AddValue("Description", m_Description);
	}
}
