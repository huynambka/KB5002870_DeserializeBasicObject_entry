using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSqlLatencyUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private string m_DataSource;

	private string m_InitialCatalog;

	private string m_UserID;

	private int m_Count;

	private DateTime m_StartTime;

	private DateTime m_EndTime;

	private int m_Exceptions;

	private int m_Percentile50;

	private int m_Percentile75;

	private int m_Percentile90;

	private int m_Percentile95;

	private int m_Percentile99;

	private int m_MaxLatency;

	private int m_ConnectionExceptions;

	private int m_ConnectionPercentile50;

	private int m_ConnectionPercentile75;

	private int m_ConnectionPercentile90;

	private int m_ConnectionPercentile95;

	private int m_ConnectionPercentile99;

	private int m_ConnectionMaxLatency;

	public override Type ParentType => typeof(SPSqlLatencyUsageDefinition);

	public string DataSource
	{
		get
		{
			return m_DataSource;
		}
		set
		{
			m_DataSource = value;
		}
	}

	public string InitialCatalog
	{
		get
		{
			return m_InitialCatalog;
		}
		set
		{
			m_InitialCatalog = value;
		}
	}

	public string UserID
	{
		get
		{
			return m_UserID;
		}
		set
		{
			m_UserID = value;
		}
	}

	public int Count
	{
		get
		{
			return m_Count;
		}
		set
		{
			m_Count = value;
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
			m_StartTime = value;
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
			m_EndTime = value;
		}
	}

	public int Exceptions
	{
		get
		{
			return m_Exceptions;
		}
		set
		{
			m_Exceptions = value;
		}
	}

	public int Percentile50
	{
		get
		{
			return m_Percentile50;
		}
		set
		{
			m_Percentile50 = value;
		}
	}

	public int Percentile75
	{
		get
		{
			return m_Percentile75;
		}
		set
		{
			m_Percentile75 = value;
		}
	}

	public int Percentile90
	{
		get
		{
			return m_Percentile90;
		}
		set
		{
			m_Percentile90 = value;
		}
	}

	public int Percentile95
	{
		get
		{
			return m_Percentile95;
		}
		set
		{
			m_Percentile95 = value;
		}
	}

	public int Percentile99
	{
		get
		{
			return m_Percentile99;
		}
		set
		{
			m_Percentile99 = value;
		}
	}

	public int MaxLatency
	{
		get
		{
			return m_MaxLatency;
		}
		set
		{
			m_MaxLatency = value;
		}
	}

	public int ConnectionExceptions
	{
		get
		{
			return m_ConnectionExceptions;
		}
		set
		{
			m_ConnectionExceptions = value;
		}
	}

	public int ConnectionPercentile50
	{
		get
		{
			return m_ConnectionPercentile50;
		}
		set
		{
			m_ConnectionPercentile50 = value;
		}
	}

	public int ConnectionPercentile75
	{
		get
		{
			return m_ConnectionPercentile75;
		}
		set
		{
			m_ConnectionPercentile75 = value;
		}
	}

	public int ConnectionPercentile90
	{
		get
		{
			return m_ConnectionPercentile90;
		}
		set
		{
			m_ConnectionPercentile90 = value;
		}
	}

	public int ConnectionPercentile95
	{
		get
		{
			return m_ConnectionPercentile95;
		}
		set
		{
			m_ConnectionPercentile95 = value;
		}
	}

	public int ConnectionPercentile99
	{
		get
		{
			return m_ConnectionPercentile99;
		}
		set
		{
			m_ConnectionPercentile99 = value;
		}
	}

	public int ConnectionMaxLatency
	{
		get
		{
			return m_ConnectionMaxLatency;
		}
		set
		{
			m_ConnectionMaxLatency = value;
		}
	}

	internal SPSqlLatencyUsageEntry()
	{
	}

	internal SPSqlLatencyUsageEntry(SPKeyValuePairSerializationInfo info)
	{
		info.TryGetValue<string>("DataSource", out m_DataSource);
		info.TryGetValue<string>("InitialCatalog", out m_InitialCatalog);
		info.TryGetValue<string>("UserID", out m_UserID);
		info.TryGetValue<int>("Count", out m_Count);
		info.TryGetValue<DateTime>("StartTime", out m_StartTime);
		info.TryGetValue<DateTime>("EndTime", out m_EndTime);
		info.TryGetValue<int>("Exceptions", out m_Exceptions);
		info.TryGetValue<int>("Percentile50", out m_Percentile50);
		info.TryGetValue<int>("Percentile75", out m_Percentile75);
		info.TryGetValue<int>("Percentile90", out m_Percentile90);
		info.TryGetValue<int>("Percentile95", out m_Percentile95);
		info.TryGetValue<int>("Percentile99", out m_Percentile99);
		info.TryGetValue<int>("MaxLatency", out m_MaxLatency);
		info.TryGetValue<int>("ConnectionExceptions", out m_ConnectionExceptions);
		info.TryGetValue<int>("ConnectionPercentile50", out m_ConnectionPercentile50);
		info.TryGetValue<int>("ConnectionPercentile75", out m_ConnectionPercentile75);
		info.TryGetValue<int>("ConnectionPercentile90", out m_ConnectionPercentile90);
		info.TryGetValue<int>("ConnectionPercentile95", out m_ConnectionPercentile95);
		info.TryGetValue<int>("ConnectionPercentile99", out m_ConnectionPercentile99);
		info.TryGetValue<int>("ConnectionMaxLatency", out m_ConnectionMaxLatency);
	}

	public SPSqlLatencyUsageEntry(object[] value)
		: base(value)
	{
		m_DataSource = (string)value[SPUsageEntry.CommonColumnCount];
		m_InitialCatalog = (string)value[SPUsageEntry.CommonColumnCount + 1];
		m_UserID = (string)value[SPUsageEntry.CommonColumnCount + 2];
		m_Count = (int)value[SPUsageEntry.CommonColumnCount + 3];
		m_StartTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 4];
		m_EndTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 5];
		m_Exceptions = (int)value[SPUsageEntry.CommonColumnCount + 6];
		m_Percentile50 = (int)value[SPUsageEntry.CommonColumnCount + 7];
		m_Percentile75 = (int)value[SPUsageEntry.CommonColumnCount + 8];
		m_Percentile90 = (int)value[SPUsageEntry.CommonColumnCount + 9];
		m_Percentile95 = (int)value[SPUsageEntry.CommonColumnCount + 10];
		m_Percentile99 = (int)value[SPUsageEntry.CommonColumnCount + 11];
		m_MaxLatency = (int)value[SPUsageEntry.CommonColumnCount + 12];
		m_ConnectionExceptions = (int)value[SPUsageEntry.CommonColumnCount + 13];
		m_ConnectionPercentile50 = (int)value[SPUsageEntry.CommonColumnCount + 14];
		m_ConnectionPercentile75 = (int)value[SPUsageEntry.CommonColumnCount + 15];
		m_ConnectionPercentile90 = (int)value[SPUsageEntry.CommonColumnCount + 16];
		m_ConnectionPercentile95 = (int)value[SPUsageEntry.CommonColumnCount + 17];
		m_ConnectionPercentile99 = (int)value[SPUsageEntry.CommonColumnCount + 18];
		m_ConnectionMaxLatency = (int)value[SPUsageEntry.CommonColumnCount + 19];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("DataSource", m_DataSource);
		info.AddValue("InitialCatalog", m_InitialCatalog);
		info.AddValue("UserID", m_UserID);
		info.AddValue("Count", m_Count);
		info.AddValue("StartTime", m_StartTime);
		info.AddValue("EndTime", m_EndTime);
		info.AddValue("Exceptions", m_Exceptions);
		info.AddValue("Percentile50", m_Percentile50);
		info.AddValue("Percentile75", m_Percentile75);
		info.AddValue("Percentile90", m_Percentile90);
		info.AddValue("Percentile95", m_Percentile95);
		info.AddValue("Percentile99", m_Percentile99);
		info.AddValue("MaxLatency", m_MaxLatency);
		info.AddValue("ConnectionExceptions", m_Exceptions);
		info.AddValue("ConnectionPercentile50", m_ConnectionPercentile50);
		info.AddValue("ConnectionPercentile75", m_ConnectionPercentile75);
		info.AddValue("ConnectionPercentile90", m_ConnectionPercentile90);
		info.AddValue("ConnectionPercentile95", m_ConnectionPercentile95);
		info.AddValue("ConnectionPercentile99", m_ConnectionPercentile99);
		info.AddValue("ConnectionMaxLatency", m_MaxLatency);
	}
}
