using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDocInfoUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid m_DocumentId;

	private Guid m_SiteId;

	private Guid m_WebId;

	private Guid? m_ListId;

	private byte m_Type;

	private long? m_Size;

	private string m_DirName;

	private string m_Extension;

	private DateTime m_TimeCreated;

	private DateTime m_TimeLastModified;

	private Guid m_ScopeId;

	private bool m_IsCurrentVersion;

	private int m_IsCheckedoutToLocal;

	private int m_SampleType;

	private double m_SamplePercentage;

	private int m_SharedPrincipalCount;

	private Guid m_ContentDBId;

	private int m_MajorVersion;

	private int m_MinorVersion;

	public override Type ParentType => typeof(SPDocInfoUsageDefinition);

	public Guid DocumentId
	{
		get
		{
			return m_DocumentId;
		}
		set
		{
			m_DocumentId = value;
		}
	}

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

	public Guid? ListId
	{
		get
		{
			return m_ListId;
		}
		set
		{
			m_ListId = value;
		}
	}

	public byte ObjectType
	{
		get
		{
			return m_Type;
		}
		set
		{
			m_Type = value;
		}
	}

	public long? Size
	{
		get
		{
			return m_Size;
		}
		set
		{
			m_Size = value;
		}
	}

	public string DirName
	{
		get
		{
			return m_DirName;
		}
		set
		{
			m_DirName = value;
		}
	}

	public string Extension
	{
		get
		{
			return m_Extension;
		}
		set
		{
			m_Extension = value;
		}
	}

	public DateTime TimeCreated
	{
		get
		{
			return m_TimeCreated;
		}
		set
		{
			m_TimeCreated = value;
		}
	}

	public DateTime TimeLastModified
	{
		get
		{
			return m_TimeLastModified;
		}
		set
		{
			m_TimeLastModified = value;
		}
	}

	public Guid ScopeId
	{
		get
		{
			return m_ScopeId;
		}
		set
		{
			m_ScopeId = value;
		}
	}

	public bool IsCurrentVersion
	{
		get
		{
			return m_IsCurrentVersion;
		}
		set
		{
			m_IsCurrentVersion = value;
		}
	}

	public int IsCheckedoutToLocal
	{
		get
		{
			return m_IsCheckedoutToLocal;
		}
		set
		{
			m_IsCheckedoutToLocal = value;
		}
	}

	public int SampleType
	{
		get
		{
			return m_SampleType;
		}
		set
		{
			m_SampleType = value;
		}
	}

	public double SamplePercentage
	{
		get
		{
			return m_SamplePercentage;
		}
		set
		{
			m_SamplePercentage = value;
		}
	}

	public int SharedPrincipalCount
	{
		get
		{
			return m_SharedPrincipalCount;
		}
		set
		{
			m_SharedPrincipalCount = value;
		}
	}

	public Guid ContentDBId
	{
		get
		{
			return m_ContentDBId;
		}
		set
		{
			m_ContentDBId = value;
		}
	}

	public int MajorVersion
	{
		get
		{
			return m_MajorVersion;
		}
		set
		{
			m_MajorVersion = value;
		}
	}

	public int MinorVersion
	{
		get
		{
			return m_MinorVersion;
		}
		set
		{
			m_MinorVersion = value;
		}
	}

	internal SPDocInfoUsageEntry()
	{
	}

	internal SPDocInfoUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid>("DocumentId", out m_DocumentId);
		info.TryGetValue<Guid>("SiteId", out m_SiteId);
		info.TryGetValue<Guid>("WebId", out m_WebId);
		info.TryGetValue<Guid?>("ListId", out m_ListId);
		info.TryGetValue<byte>("Type", out m_Type);
		info.TryGetValue<long?>("Size", out m_Size);
		info.TryGetValue<string>("DirName", out m_DirName);
		info.TryGetValue<string>("Extension", out m_Extension);
		info.TryGetValue<DateTime>("TimeCreated", out m_TimeCreated);
		info.TryGetValue<DateTime>("TimeLastModified", out m_TimeLastModified);
		info.TryGetValue<Guid>("ScopeId", out m_ScopeId);
		info.TryGetValue<bool>("IsCurrentVersion", out m_IsCurrentVersion);
		info.TryGetValue<int>("IsCheckedoutToLocal", out m_IsCheckedoutToLocal);
		info.TryGetValue<int>("SampleType", out m_SampleType);
		info.TryGetValue<double>("SamplePercentage", out m_SamplePercentage);
		info.TryGetValue<int>("SharedPrincipalCount", out m_SharedPrincipalCount);
		info.TryGetValue<Guid>("ContentDBId", out m_ContentDBId);
		info.TryGetValue<int>("MajorVersion", out m_MajorVersion);
		info.TryGetValue<int>("MinorVersion", out m_MinorVersion);
	}

	public SPDocInfoUsageEntry(object[] value)
		: base(value)
	{
		m_DocumentId = (Guid)value[SPUsageEntry.CommonColumnCount];
		m_SiteId = (Guid)value[SPUsageEntry.CommonColumnCount + 1];
		m_WebId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
		m_ListId = (Guid?)value[SPUsageEntry.CommonColumnCount + 3];
		m_Type = (byte)value[SPUsageEntry.CommonColumnCount + 4];
		m_Size = (long?)value[SPUsageEntry.CommonColumnCount + 5];
		m_DirName = (string)value[SPUsageEntry.CommonColumnCount + 6];
		m_Extension = (string)value[SPUsageEntry.CommonColumnCount + 7];
		m_TimeCreated = (DateTime)value[SPUsageEntry.CommonColumnCount + 8];
		m_TimeLastModified = (DateTime)value[SPUsageEntry.CommonColumnCount + 9];
		m_ScopeId = (Guid)value[SPUsageEntry.CommonColumnCount + 10];
		m_IsCurrentVersion = (bool)value[SPUsageEntry.CommonColumnCount + 11];
		m_IsCheckedoutToLocal = (int)value[SPUsageEntry.CommonColumnCount + 12];
		m_SampleType = (int)value[SPUsageEntry.CommonColumnCount + 13];
		m_SamplePercentage = (double)value[SPUsageEntry.CommonColumnCount + 14];
		m_SharedPrincipalCount = (int)value[SPUsageEntry.CommonColumnCount + 15];
		m_ContentDBId = (Guid)value[SPUsageEntry.CommonColumnCount + 16];
		m_MajorVersion = (int)value[SPUsageEntry.CommonColumnCount + 17];
		m_MinorVersion = (int)value[SPUsageEntry.CommonColumnCount + 18];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("DocumentId", m_DocumentId);
		info.AddValue("SiteId", m_SiteId);
		info.AddValue("WebId", m_WebId);
		info.AddValue("ListId", m_ListId);
		info.AddValue("Type", m_Type);
		info.AddValue("Size", m_Size);
		info.AddValue("DirName", m_DirName);
		info.AddValue("Extension", m_Extension);
		info.AddValue("TimeCreated", m_TimeCreated);
		info.AddValue("TimeLastModified", m_TimeLastModified);
		info.AddValue("ScopeId", m_ScopeId);
		info.AddValue("IsCurrentVersion", m_IsCurrentVersion);
		info.AddValue("IsCheckedoutToLocal", m_IsCheckedoutToLocal);
		info.AddValue("SampleType", m_SampleType);
		info.AddValue("SamplePercentage", m_SamplePercentage);
		info.AddValue("SharedPrincipalCount", m_SharedPrincipalCount);
		info.AddValue("ContentDBId", m_ContentDBId);
		info.AddValue("MajorVersion", m_MajorVersion);
		info.AddValue("MinorVersion", m_MinorVersion);
	}
}
