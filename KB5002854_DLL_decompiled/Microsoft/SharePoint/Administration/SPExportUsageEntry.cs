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
internal sealed class SPExportUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid m_SiteId;

	private Guid m_WebId;

	private Guid m_Id;

	private string m_Url;

	private string m_ObjectType;

	private short m_QueryCount;

	private long m_Duration;

	private long m_SqlDuration;

	public override Type ParentType => typeof(SPExportUsageDefinition);

	public Guid SiteId
	{
		get
		{
			return m_SiteId;
		}
		set
		{
			m_SiteId = value;
		}
	}

	public Guid WebId
	{
		get
		{
			return m_WebId;
		}
		set
		{
			m_WebId = value;
		}
	}

	public Guid Id
	{
		get
		{
			return m_Id;
		}
		set
		{
			m_Id = value;
		}
	}

	public string Url
	{
		get
		{
			return m_Url;
		}
		set
		{
			m_Url = value;
		}
	}

	public string ObjectType
	{
		get
		{
			return m_ObjectType;
		}
		set
		{
			m_ObjectType = value;
		}
	}

	public short QueryCount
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

	public long SqlDuration
	{
		get
		{
			return m_SqlDuration;
		}
		set
		{
			m_SqlDuration = value;
		}
	}

	internal SPExportUsageEntry()
	{
	}

	internal static SPExportUsageEntry FromDataRecord(IDataRecord dataRecord)
	{
		return new SPExportUsageEntry(SPDiagnosticsEntry.GetKeyValuePairFromDataRecord(dataRecord));
	}

	public SPExportUsageEntry(object[] objArray)
		: base(objArray)
	{
		m_SiteId = (Guid)objArray[SPUsageEntry.CommonColumnCount];
		m_WebId = (Guid)objArray[SPUsageEntry.CommonColumnCount + 1];
		m_Id = (Guid)objArray[SPUsageEntry.CommonColumnCount + 2];
		m_Url = (string)objArray[SPUsageEntry.CommonColumnCount + 3];
		m_ObjectType = (string)objArray[SPUsageEntry.CommonColumnCount + 4];
		m_QueryCount = (short)objArray[SPUsageEntry.CommonColumnCount + 5];
		m_Duration = (long)objArray[SPUsageEntry.CommonColumnCount + 6];
		m_SqlDuration = (long)objArray[SPUsageEntry.CommonColumnCount + 7];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("SiteId", m_SiteId);
		info.AddValue("WebId", m_WebId);
		info.AddValue("Id", m_Id);
		info.AddValue("Url", m_Url);
		info.AddValue("ObjectType", m_ObjectType);
		info.AddValue("QueryCount", m_QueryCount);
		info.AddValue("Duration", m_Duration);
		info.AddValue("SqlDuration", m_SqlDuration);
	}

	internal SPExportUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid>("SiteId", out m_SiteId);
		info.TryGetValue<Guid>("WebId", out m_WebId);
		info.TryGetValue<Guid>("Id", out m_Id);
		info.TryGetValue<string>("ObjectType", out m_ObjectType);
		info.TryGetValue<string>("Url", out m_Url);
		info.TryGetValue<short>("QueryCount", out m_QueryCount);
		info.TryGetValue<long>("Duration", out m_Duration);
		info.TryGetValue<long>("SqlDuration", out m_SqlDuration);
	}
}
