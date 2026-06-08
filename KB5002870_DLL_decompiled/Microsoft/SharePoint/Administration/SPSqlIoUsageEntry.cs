using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSqlIoUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private string m_Database;

	private string m_Table;

	private string m_Caller;

	private string m_Agent;

	private long m_LogicalReads;

	private long m_LogicalLobReads;

	private long m_PhysicalReads;

	private long m_PhysicalLobReads;

	public override Type ParentType => typeof(SPSqlIoUsageDefinition);

	public string Database
	{
		get
		{
			return m_Database;
		}
		set
		{
			m_Database = value;
		}
	}

	public string Table
	{
		get
		{
			return m_Table;
		}
		set
		{
			m_Table = value;
		}
	}

	public string Caller
	{
		get
		{
			return m_Caller;
		}
		set
		{
			m_Caller = value;
		}
	}

	public string Agent
	{
		get
		{
			return m_Agent;
		}
		set
		{
			m_Agent = value;
		}
	}

	public long LogicalReads
	{
		get
		{
			return m_LogicalReads;
		}
		set
		{
			m_LogicalReads = value;
		}
	}

	public long LogicalLobReads
	{
		get
		{
			return m_LogicalLobReads;
		}
		set
		{
			m_LogicalLobReads = value;
		}
	}

	public long PhysicalReads
	{
		get
		{
			return m_PhysicalReads;
		}
		set
		{
			m_PhysicalReads = value;
		}
	}

	public long PhysicalLobReads
	{
		get
		{
			return m_PhysicalLobReads;
		}
		set
		{
			m_PhysicalLobReads = value;
		}
	}

	internal SPSqlIoUsageEntry()
	{
	}

	internal SPSqlIoUsageEntry(SPKeyValuePairSerializationInfo info)
	{
		info.TryGetValue<string>("DatabaseName", out m_Database);
		info.TryGetValue<string>("Table Name", out m_Table);
		info.TryGetValue<string>("Caller", out m_Caller);
		info.TryGetValue<string>("Agent", out m_Agent);
		info.TryGetValue<long>("LogicalReads", out m_LogicalReads);
		info.TryGetValue<long>("LogicalLobReads", out m_LogicalLobReads);
		info.TryGetValue<long>("PhysicalReads", out m_PhysicalReads);
		info.TryGetValue<long>("PhysicalLobReads", out m_PhysicalLobReads);
	}

	public SPSqlIoUsageEntry(object[] value)
		: base(value)
	{
		m_Database = (string)value[SPUsageEntry.CommonColumnCount];
		m_Table = (string)value[SPUsageEntry.CommonColumnCount + 1];
		m_Caller = (string)value[SPUsageEntry.CommonColumnCount + 2];
		m_Agent = (string)value[SPUsageEntry.CommonColumnCount + 3];
		m_LogicalReads = (long)value[SPUsageEntry.CommonColumnCount + 4];
		m_LogicalLobReads = (long)value[SPUsageEntry.CommonColumnCount + 5];
		m_PhysicalReads = (long)value[SPUsageEntry.CommonColumnCount + 6];
		m_PhysicalLobReads = (long)value[SPUsageEntry.CommonColumnCount + 7];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("DatabaseName", m_Database);
		info.AddValue("TableName", m_Table);
		info.AddValue("Caller", m_Caller);
		info.AddValue("Agent", m_Agent);
		info.AddValue("LogicalReads", m_LogicalReads);
		info.AddValue("LogicalLobReads", m_LogicalLobReads);
		info.AddValue("PhysicalReads", m_PhysicalReads);
		info.AddValue("PhysicalLobReads", m_PhysicalLobReads);
	}
}
