using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteInfoUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid? m_SiteId;

	private Guid? m_ContentDBId;

	private DateTime m_TimeCreated;

	private long m_DiskUsed;

	private long m_DiskQuota;

	private DateTime m_LastContentChange;

	private Guid? m_SubscriptionId;

	private bool m_Deleted;

	private string m_PlatformVersion;

	private string m_SiteOwnerUserLogin;

	private string m_SiteOwnerSystemUserKey;

	private int? m_AuditFlags;

	private bool m_TrimAuditLog;

	private string m_SiteSecondaryOwnerLogin;

	private bool m_ShareByEmailEnabled;

	private bool m_ShareByLinkEnabled;

	private int? m_DocumentCount;

	private string m_SiteUrl;

	private bool m_IsOneDrive;

	private string m_SiteOwnerName;

	private string m_SiteSecondaryOwnerName;

	private long m_StorageMetricsTotalSize;

	private Guid? m_GroupId;

	private int? m_GridFarmId;

	private string m_SiteClassification;

	private Guid? m_HubSiteId;

	private string m_GeoLocation;

	private Guid? m_TenantInstanceId;

	public override Type ParentType => typeof(SPSiteInfoUsageDefinition);

	public Guid? SiteId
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

	public Guid? ContentDBId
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

	public long DiskUsed
	{
		get
		{
			return m_DiskUsed;
		}
		set
		{
			m_DiskUsed = value;
		}
	}

	public long DiskQuota
	{
		get
		{
			return m_DiskQuota;
		}
		set
		{
			m_DiskQuota = value;
		}
	}

	public DateTime LastContentChange
	{
		get
		{
			return m_LastContentChange;
		}
		set
		{
			m_LastContentChange = value;
		}
	}

	public Guid? SubscriptionId
	{
		get
		{
			return m_SubscriptionId;
		}
		set
		{
			m_SubscriptionId = value;
		}
	}

	public bool Deleted
	{
		get
		{
			return m_Deleted;
		}
		set
		{
			m_Deleted = value;
		}
	}

	public string PlatformVersion
	{
		get
		{
			return m_PlatformVersion;
		}
		set
		{
			m_PlatformVersion = value;
		}
	}

	public string SiteOwnerUserLogin
	{
		get
		{
			return m_SiteOwnerUserLogin;
		}
		set
		{
			m_SiteOwnerUserLogin = value;
		}
	}

	public string SiteOwnerSystemUserKey
	{
		get
		{
			return m_SiteOwnerSystemUserKey;
		}
		set
		{
			m_SiteOwnerSystemUserKey = value;
		}
	}

	public int? AuditFlags
	{
		get
		{
			return m_AuditFlags;
		}
		set
		{
			m_AuditFlags = value;
		}
	}

	public bool TrimAuditLog
	{
		get
		{
			return m_TrimAuditLog;
		}
		set
		{
			m_TrimAuditLog = value;
		}
	}

	public string SiteSecondaryOwnerLogin
	{
		get
		{
			return m_SiteSecondaryOwnerLogin;
		}
		set
		{
			m_SiteSecondaryOwnerLogin = value;
		}
	}

	public bool ShareByEmailEnabled
	{
		get
		{
			return m_ShareByEmailEnabled;
		}
		set
		{
			m_ShareByEmailEnabled = value;
		}
	}

	public bool ShareByLinkEnabled
	{
		get
		{
			return m_ShareByLinkEnabled;
		}
		set
		{
			m_ShareByLinkEnabled = value;
		}
	}

	public int? DocumentCount
	{
		get
		{
			return m_DocumentCount;
		}
		set
		{
			m_DocumentCount = value;
		}
	}

	public string SiteUrl
	{
		get
		{
			return m_SiteUrl;
		}
		set
		{
			m_SiteUrl = value;
		}
	}

	public bool IsOneDrive
	{
		get
		{
			return m_IsOneDrive;
		}
		set
		{
			m_IsOneDrive = value;
		}
	}

	public string SiteOwnerName
	{
		get
		{
			return m_SiteOwnerName;
		}
		set
		{
			m_SiteOwnerName = value;
		}
	}

	public string SiteSecondaryOwnerName
	{
		get
		{
			return m_SiteSecondaryOwnerName;
		}
		set
		{
			m_SiteSecondaryOwnerName = value;
		}
	}

	public long StorageMetricsTotalSize
	{
		get
		{
			return m_StorageMetricsTotalSize;
		}
		set
		{
			m_StorageMetricsTotalSize = value;
		}
	}

	public Guid? GroupId
	{
		get
		{
			return m_GroupId;
		}
		set
		{
			m_GroupId = value;
		}
	}

	public int? GridFarmId
	{
		get
		{
			return m_GridFarmId;
		}
		set
		{
			m_GridFarmId = value;
		}
	}

	public string SiteClassification
	{
		get
		{
			return m_SiteClassification;
		}
		set
		{
			m_SiteClassification = value;
		}
	}

	public Guid? HubSiteId
	{
		get
		{
			return m_HubSiteId;
		}
		set
		{
			m_HubSiteId = value;
		}
	}

	public string GeoLocation
	{
		get
		{
			return m_GeoLocation;
		}
		set
		{
			m_GeoLocation = value;
		}
	}

	public Guid? TenantInstanceId
	{
		get
		{
			return m_TenantInstanceId;
		}
		set
		{
			m_TenantInstanceId = value;
		}
	}

	internal SPSiteInfoUsageEntry()
	{
	}

	internal SPSiteInfoUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid?>("SiteId", out m_SiteId);
		info.TryGetValue<Guid?>("ContentDBId", out m_ContentDBId);
		info.TryGetValue<DateTime>("TimeCreated", out m_TimeCreated);
		info.TryGetValue<long>("DiskUsed", out m_DiskUsed);
		info.TryGetValue<long>("DiskQuota", out m_DiskQuota);
		info.TryGetValue<DateTime>("LastContentChange", out m_LastContentChange);
		info.TryGetValue<Guid?>("SubscriptionId", out m_SubscriptionId);
		info.TryGetValue<bool>("Deleted", out m_Deleted);
		info.TryGetValue<string>("PlatformVersion", out m_PlatformVersion);
		info.TryGetValue<string>("SiteOwnerUserLogin", out m_SiteOwnerUserLogin);
		info.TryGetValue<string>("SiteOwnerSystemUserKey", out m_SiteOwnerSystemUserKey);
		info.TryGetValue<int?>("AuditFlags", out m_AuditFlags);
		info.TryGetValue<bool>("TrimAuditLog", out m_TrimAuditLog);
		info.TryGetValue<string>("SiteSecondaryOwnerLogin", out m_SiteSecondaryOwnerLogin);
		info.TryGetValue<bool>("ShareByEmailEnabled", out m_ShareByEmailEnabled);
		info.TryGetValue<bool>("ShareByLinkEnabled", out m_ShareByLinkEnabled);
		info.TryGetValue<int?>("DocumentCount", out m_DocumentCount);
		info.TryGetValue<string>("SiteUrl", out m_SiteUrl);
		info.TryGetValue<bool>("IsOneDrive", out m_IsOneDrive);
		info.TryGetValue<string>("SiteOwnerName", out m_SiteOwnerName);
		info.TryGetValue<string>("SiteSecondaryOwnerName", out m_SiteSecondaryOwnerName);
		info.TryGetValue<long>("StorageMetricsTotalSize", out m_StorageMetricsTotalSize);
		info.TryGetValue<Guid?>("GroupId", out m_GroupId);
		info.TryGetValue<int?>("GridFarmId", out m_GridFarmId);
		info.TryGetValue<string>("SiteClassification", out m_SiteClassification);
		info.TryGetValue<Guid?>("HubSiteId", out m_HubSiteId);
		info.TryGetValue<string>("GeoLocation", out m_GeoLocation);
		info.TryGetValue<Guid?>("TenantInstanceId", out m_TenantInstanceId);
	}

	public SPSiteInfoUsageEntry(object[] value)
		: base(value)
	{
		m_SiteId = (Guid?)value[SPUsageEntry.CommonColumnCount];
		m_ContentDBId = (Guid?)value[SPUsageEntry.CommonColumnCount + 1];
		m_TimeCreated = (DateTime)value[SPUsageEntry.CommonColumnCount + 2];
		m_DiskUsed = (long)value[SPUsageEntry.CommonColumnCount + 3];
		m_DiskQuota = (long)value[SPUsageEntry.CommonColumnCount + 4];
		m_LastContentChange = (DateTime)value[SPUsageEntry.CommonColumnCount + 5];
		m_SubscriptionId = (Guid)value[SPUsageEntry.CommonColumnCount + 6];
		m_Deleted = (bool)value[SPUsageEntry.CommonColumnCount + 7];
		m_PlatformVersion = (string)value[SPUsageEntry.CommonColumnCount + 8];
		m_SiteOwnerUserLogin = (string)value[SPUsageEntry.CommonColumnCount + 9];
		m_SiteOwnerSystemUserKey = (string)value[SPUsageEntry.CommonColumnCount + 10];
		m_AuditFlags = (int?)value[SPUsageEntry.CommonColumnCount + 11];
		m_TrimAuditLog = (bool)value[SPUsageEntry.CommonColumnCount + 12];
		m_SiteSecondaryOwnerLogin = (string)value[SPUsageEntry.CommonColumnCount + 13];
		m_ShareByEmailEnabled = (bool)value[SPUsageEntry.CommonColumnCount + 14];
		m_ShareByLinkEnabled = (bool)value[SPUsageEntry.CommonColumnCount + 15];
		m_DocumentCount = (int)value[SPUsageEntry.CommonColumnCount + 16];
		m_SiteUrl = (string)value[SPUsageEntry.CommonColumnCount + 17];
		m_IsOneDrive = (bool)value[SPUsageEntry.CommonColumnCount + 18];
		m_SiteOwnerName = (string)value[SPUsageEntry.CommonColumnCount + 19];
		m_SiteSecondaryOwnerName = (string)value[SPUsageEntry.CommonColumnCount + 20];
		m_StorageMetricsTotalSize = (long)value[SPUsageEntry.CommonColumnCount + 21];
		m_GroupId = (Guid?)value[SPUsageEntry.CommonColumnCount + 22];
		m_GridFarmId = (int?)value[SPUsageEntry.CommonColumnCount + 23];
		m_SiteClassification = (string)value[SPUsageEntry.CommonColumnCount + 24];
		m_HubSiteId = (Guid?)value[SPUsageEntry.CommonColumnCount + 25];
		m_GeoLocation = (string)value[SPUsageEntry.CommonColumnCount + 26];
		m_TenantInstanceId = (Guid?)value[SPUsageEntry.CommonColumnCount + 27];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("SiteId", m_SiteId);
		info.AddValue("ContentDBId", m_ContentDBId);
		info.AddValue("TimeCreated", m_TimeCreated);
		info.AddValue("DiskUsed", m_DiskUsed);
		info.AddValue("DiskQuota", m_DiskQuota);
		info.AddValue("LastContentChange", m_LastContentChange);
		info.AddValue("SubscriptionId", m_SubscriptionId);
		info.AddValue("Deleted", m_Deleted);
		info.AddValue("PlatformVersion", m_PlatformVersion);
		info.AddValue("SiteOwnerUserLogin", m_SiteOwnerUserLogin);
		info.AddValue("SiteOwnerSystemUserKey", m_SiteOwnerSystemUserKey);
		info.AddValue("AuditFlags", m_AuditFlags);
		info.AddValue("TrimAuditLog", m_TrimAuditLog);
		info.AddValue("SiteSecondaryOwnerLogin", m_SiteSecondaryOwnerLogin);
		info.AddValue("ShareByEmailEnabled", m_ShareByEmailEnabled);
		info.AddValue("ShareByLinkEnabled", m_ShareByLinkEnabled);
		info.AddValue("DocumentCount", m_DocumentCount);
		info.AddValue("SiteUrl", m_SiteUrl);
		info.AddValue("IsOneDrive", m_IsOneDrive);
		info.AddValue("SiteOwnerName", m_SiteOwnerName);
		info.AddValue("SiteSecondaryOwnerName", m_SiteSecondaryOwnerName);
		info.AddValue("StorageMetricsTotalSize", m_StorageMetricsTotalSize);
		info.AddValue("GroupId", m_GroupId);
		info.AddValue("GridFarmId", m_GridFarmId);
		info.AddValue("SiteClassification", m_SiteClassification);
		info.AddValue("HubSiteId", m_HubSiteId);
		info.AddValue("GeoLocation", m_GeoLocation);
		info.AddValue("TenantInstanceId", m_TenantInstanceId);
	}
}
