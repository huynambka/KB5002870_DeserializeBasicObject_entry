using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSqlExceptionsUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private string m_DataSource;

	private string m_InitialCatalog;

	private string m_UserID;

	private int m_ExceptionNumber;

	private int m_Count;

	private DateTime m_StartTime;

	private DateTime m_EndTime;

	private bool m_Retried;

	private string m_ProcessName;

	public override Type ParentType => typeof(SPSqlExceptionsUsageDefinition);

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

	public int ExceptionNumber
	{
		get
		{
			return m_ExceptionNumber;
		}
		set
		{
			m_ExceptionNumber = value;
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

	public bool Retried
	{
		get
		{
			return m_Retried;
		}
		set
		{
			m_Retried = value;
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

	internal SPSqlExceptionsUsageEntry()
	{
	}

	internal SPSqlExceptionsUsageEntry(SPKeyValuePairSerializationInfo info)
	{
		info.TryGetValue<string>("DataSource", out m_DataSource);
		info.TryGetValue<string>("InitialCatalog", out m_InitialCatalog);
		info.TryGetValue<string>("UserID", out m_UserID);
		info.TryGetValue<int>("ExceptionNumber", out m_ExceptionNumber);
		info.TryGetValue<int>("Count", out m_Count);
		info.TryGetValue<DateTime>("StartTime", out m_StartTime);
		info.TryGetValue<DateTime>("EndTime", out m_EndTime);
		info.TryGetValue<bool>("Retried", out m_Retried);
		info.TryGetValue<string>("ProcessName", out m_ProcessName);
	}

	public SPSqlExceptionsUsageEntry(object[] value)
		: base(value)
	{
		m_DataSource = (string)value[SPUsageEntry.CommonColumnCount];
		m_InitialCatalog = (string)value[SPUsageEntry.CommonColumnCount + 1];
		m_UserID = (string)value[SPUsageEntry.CommonColumnCount + 2];
		m_ExceptionNumber = (int)value[SPUsageEntry.CommonColumnCount + 3];
		m_Count = (int)value[SPUsageEntry.CommonColumnCount + 4];
		m_StartTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 5];
		m_EndTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 6];
		m_Retried = (bool)value[SPUsageEntry.CommonColumnCount + 7];
		m_ProcessName = (string)value[SPUsageEntry.CommonColumnCount + 8];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("DataSource", m_DataSource);
		info.AddValue("InitialCatalog", m_InitialCatalog);
		info.AddValue("UserID", m_UserID);
		info.AddValue("ExceptionNumber", m_ExceptionNumber);
		info.AddValue("Count", m_Count);
		info.AddValue("StartTime", m_StartTime);
		info.AddValue("EndTime", m_EndTime);
		info.AddValue("Retried", m_Retried);
		info.AddValue("ProcessName", m_ProcessName);
	}
}
