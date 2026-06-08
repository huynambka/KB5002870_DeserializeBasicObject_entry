using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPSiteCreationUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid siteId = Guid.Empty;

	private string rootWebTemplate = string.Empty;

	private long creationTimeMs;

	private long sqlQueryCount;

	private long sqlQueryTime;

	private long sqlConnectionTime;

	private string slowestQueryDatabase = string.Empty;

	private long cpuDuration;

	private long cpuCycles;

	private long serviceCallDuration;

	private long serviceCallCount;

	private bool createFromSiteMaster;

	private bool batchTableCopy;

	private bool creatingSiteMaster;

	private long siteCopyTimeMs;

	private long rowCopyTimeMs;

	private long siteCopySqlQueryCount;

	private long featureActivationTimeMs;

	private long featureActivationSqlQueryCount;

	private bool siteDatabaseOnSqlAzure;

	private long databaseCheckMillisec;

	private long siteMasterCheckMillisec;

	private long configDBCreateSiteMillisec;

	private long spRequestCreateSiteMillisec;

	private long quotaTemplateMillisec;

	private long nonSiteMasterBasedCreationMillisec;

	private long ensureSiteMasterMillisec;

	private long updateSiteSettingsMillisec;

	private long updateRootWebPropertiesMillisec;

	private long copyFinalizationMillisec;

	private long updateSiteSettingsUserInfoMillisec;

	private long updateSiteSettingsOwnerMillisec;

	private long updateSiteSettingsSubscriptionMillisec;

	public override Type ParentType => typeof(SPSiteCreationUsageProvider);

	public Guid SiteId
	{
		get
		{
			return siteId;
		}
		set
		{
			siteId = value;
		}
	}

	public string RootWebTemplate
	{
		get
		{
			return rootWebTemplate;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(16868550u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The rootWebTemplate is null.");
				throw new ArgumentNullException("value");
			}
			rootWebTemplate = value;
		}
	}

	public long CreationTimeMs
	{
		get
		{
			return creationTimeMs;
		}
		set
		{
			creationTimeMs = value;
		}
	}

	public long SqlQueryCount
	{
		get
		{
			return sqlQueryCount;
		}
		set
		{
			sqlQueryCount = value;
		}
	}

	public long SqlQueryTime
	{
		get
		{
			return sqlQueryTime;
		}
		set
		{
			sqlQueryTime = value;
		}
	}

	public long SqlConnectionTime
	{
		get
		{
			return sqlConnectionTime;
		}
		set
		{
			sqlConnectionTime = value;
		}
	}

	public string SlowestQueryDatabase
	{
		get
		{
			return slowestQueryDatabase;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(16868551u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The slowestQueryDatabase is null.");
				throw new ArgumentNullException("value");
			}
			slowestQueryDatabase = value;
		}
	}

	public long CpuDuration
	{
		get
		{
			return cpuDuration;
		}
		set
		{
			cpuDuration = value;
		}
	}

	public long CpuCycles
	{
		get
		{
			return cpuCycles;
		}
		set
		{
			cpuCycles = value;
		}
	}

	public long ServiceCallDuration
	{
		get
		{
			return serviceCallDuration;
		}
		set
		{
			serviceCallDuration = value;
		}
	}

	public long ServiceCallCount
	{
		get
		{
			return serviceCallCount;
		}
		set
		{
			serviceCallCount = value;
		}
	}

	public bool CreatingSiteMaster
	{
		get
		{
			return creatingSiteMaster;
		}
		set
		{
			creatingSiteMaster = value;
		}
	}

	public bool CreateFromSiteMaster
	{
		get
		{
			return createFromSiteMaster;
		}
		set
		{
			createFromSiteMaster = value;
		}
	}

	public bool BatchTableCopy
	{
		get
		{
			return batchTableCopy;
		}
		set
		{
			batchTableCopy = value;
		}
	}

	public long SiteCopyTimeMs
	{
		get
		{
			return siteCopyTimeMs;
		}
		set
		{
			siteCopyTimeMs = value;
		}
	}

	public long RowCopyTimeMs
	{
		get
		{
			return rowCopyTimeMs;
		}
		set
		{
			rowCopyTimeMs = value;
		}
	}

	public long SiteCopySqlQueryCount
	{
		get
		{
			return siteCopySqlQueryCount;
		}
		set
		{
			siteCopySqlQueryCount = value;
		}
	}

	public long FeatureActivationTimeMs
	{
		get
		{
			return featureActivationTimeMs;
		}
		set
		{
			featureActivationTimeMs = value;
		}
	}

	public long FeatureActivationSqlQueryCount
	{
		get
		{
			return featureActivationSqlQueryCount;
		}
		set
		{
			featureActivationSqlQueryCount = value;
		}
	}

	public bool SiteDatabaseOnSqlAzure
	{
		get
		{
			return siteDatabaseOnSqlAzure;
		}
		set
		{
			siteDatabaseOnSqlAzure = value;
		}
	}

	public long DatabaseCheckMillisec
	{
		get
		{
			return databaseCheckMillisec;
		}
		set
		{
			databaseCheckMillisec = value;
		}
	}

	public long SiteMasterCheckMillisec
	{
		get
		{
			return siteMasterCheckMillisec;
		}
		set
		{
			siteMasterCheckMillisec = value;
		}
	}

	public long ConfigDBCreateSiteMillisec
	{
		get
		{
			return configDBCreateSiteMillisec;
		}
		set
		{
			configDBCreateSiteMillisec = value;
		}
	}

	public long SpRequestCreateSiteMillisec
	{
		get
		{
			return spRequestCreateSiteMillisec;
		}
		set
		{
			spRequestCreateSiteMillisec = value;
		}
	}

	public long QuotaTemplateMillisec
	{
		get
		{
			return quotaTemplateMillisec;
		}
		set
		{
			quotaTemplateMillisec = value;
		}
	}

	public long NonSiteMasterBasedCreationMillisec
	{
		get
		{
			return nonSiteMasterBasedCreationMillisec;
		}
		set
		{
			nonSiteMasterBasedCreationMillisec = value;
		}
	}

	public long EnsureSiteMasterMillisec
	{
		get
		{
			return ensureSiteMasterMillisec;
		}
		set
		{
			ensureSiteMasterMillisec = value;
		}
	}

	public long UpdateSiteSettingsMillisec
	{
		get
		{
			return updateSiteSettingsMillisec;
		}
		set
		{
			updateSiteSettingsMillisec = value;
		}
	}

	public long UpdateRootWebPropertiesMillisec
	{
		get
		{
			return updateRootWebPropertiesMillisec;
		}
		set
		{
			updateRootWebPropertiesMillisec = value;
		}
	}

	public long CopyFinalizationMillisec
	{
		get
		{
			return copyFinalizationMillisec;
		}
		set
		{
			copyFinalizationMillisec = value;
		}
	}

	public long UpdateSiteSettingsUserInfoMillisec
	{
		get
		{
			return updateSiteSettingsUserInfoMillisec;
		}
		set
		{
			updateSiteSettingsUserInfoMillisec = value;
		}
	}

	public long UpdateSiteSettingsOwnerMillisec
	{
		get
		{
			return updateSiteSettingsOwnerMillisec;
		}
		set
		{
			updateSiteSettingsOwnerMillisec = value;
		}
	}

	public long UpdateSiteSettingsSubscriptionMillisec
	{
		get
		{
			return updateSiteSettingsSubscriptionMillisec;
		}
		set
		{
			updateSiteSettingsSubscriptionMillisec = value;
		}
	}

	internal SPSiteCreationUsageEntry()
	{
	}

	internal SPSiteCreationUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid>("SiteId", out siteId);
		info.TryGetValue<string>("RootWebTemplate", out rootWebTemplate);
		info.TryGetValue<long>("CreationTimeMs", out creationTimeMs);
		info.TryGetValue<long>("SqlQueryCount", out sqlQueryCount);
		info.TryGetValue<long>("SqlQueryTime", out sqlQueryTime);
		info.TryGetValue<long>("SqlConnectionTime", out sqlConnectionTime);
		info.TryGetValue<string>("SlowestQueryDatabase", out slowestQueryDatabase);
		info.TryGetValue<long>("CpuDuration", out cpuDuration);
		info.TryGetValue<long>("CpuCycles", out cpuCycles);
		info.TryGetValue<long>("ServiceCallDuration", out serviceCallDuration);
		info.TryGetValue<long>("ServiceCallCount", out serviceCallCount);
		info.TryGetValue<bool>("CreatingSiteMaster", out creatingSiteMaster);
		info.TryGetValue<bool>("CreateFromSiteMaster", out createFromSiteMaster);
		info.TryGetValue<bool>("BatchTableCopy", out batchTableCopy);
		info.TryGetValue<long>("SiteCopyTimeMs", out siteCopyTimeMs);
		info.TryGetValue<long>("SiteCopySqlQueryCount", out siteCopySqlQueryCount);
		info.TryGetValue<long>("FeatureActivationTimeMs", out featureActivationTimeMs);
		info.TryGetValue<long>("FeatureActivationSqlQueryCount", out featureActivationSqlQueryCount);
		info.TryGetValue<long>("RowCopyTimeMs", out rowCopyTimeMs);
		info.TryGetValue<bool>("SiteDatabaseOnSqlAzure", out siteDatabaseOnSqlAzure);
		info.TryGetValue<long>("DatabaseCheckMillisec", out databaseCheckMillisec);
		info.TryGetValue<long>("SiteMasterCheckMillisec", out siteMasterCheckMillisec);
		info.TryGetValue<long>("ConfigDBCreateSiteMillisec", out configDBCreateSiteMillisec);
		info.TryGetValue<long>("SpRequestCreateSiteMillisec", out spRequestCreateSiteMillisec);
		info.TryGetValue<long>("QuotaTemplateMillisec", out quotaTemplateMillisec);
		info.TryGetValue<long>("NonSiteMasterBasedCreationMillisec", out nonSiteMasterBasedCreationMillisec);
		info.TryGetValue<long>("EnsureSiteMasterMillisec", out ensureSiteMasterMillisec);
		info.TryGetValue<long>("UpdateSiteSettingsMillisec", out updateSiteSettingsMillisec);
		info.TryGetValue<long>("UpdateRootWebPropertiesMillisec", out updateRootWebPropertiesMillisec);
		info.TryGetValue<long>("CopyFinalizationMillisec", out copyFinalizationMillisec);
		info.TryGetValue<long>("UpdateSiteSettingsUserInfoMillisec", out updateSiteSettingsUserInfoMillisec);
		info.TryGetValue<long>("UpdateSiteSettingsOwnerMillisec", out updateSiteSettingsOwnerMillisec);
		info.TryGetValue<long>("UpdateSiteSettingsSubscriptionMillisec", out updateSiteSettingsSubscriptionMillisec);
	}

	public SPSiteCreationUsageEntry(object[] data)
		: base(data)
	{
		int num = 0;
		siteId = (Guid)data[SPUsageEntry.CommonColumnCount + num++];
		rootWebTemplate = (string)data[SPUsageEntry.CommonColumnCount + num++];
		creationTimeMs = (long)data[SPUsageEntry.CommonColumnCount + num++];
		sqlQueryCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
		sqlQueryTime = (long)data[SPUsageEntry.CommonColumnCount + num++];
		sqlConnectionTime = (long)data[SPUsageEntry.CommonColumnCount + num++];
		slowestQueryDatabase = (string)data[SPUsageEntry.CommonColumnCount + num++];
		cpuDuration = (long)data[SPUsageEntry.CommonColumnCount + num++];
		cpuCycles = (long)data[SPUsageEntry.CommonColumnCount + num++];
		serviceCallDuration = (long)data[SPUsageEntry.CommonColumnCount + num++];
		serviceCallCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
		creatingSiteMaster = (bool)data[SPUsageEntry.CommonColumnCount + num++];
		createFromSiteMaster = (bool)data[SPUsageEntry.CommonColumnCount + num++];
		batchTableCopy = (bool)data[SPUsageEntry.CommonColumnCount + num++];
		siteCopyTimeMs = (long)data[SPUsageEntry.CommonColumnCount + num++];
		siteCopySqlQueryCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
		FeatureActivationTimeMs = (long)data[SPUsageEntry.CommonColumnCount + num++];
		FeatureActivationSqlQueryCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
		rowCopyTimeMs = (long)data[SPUsageEntry.CommonColumnCount + num++];
		siteDatabaseOnSqlAzure = (bool)data[SPUsageEntry.CommonColumnCount + num++];
		databaseCheckMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
		siteMasterCheckMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
		configDBCreateSiteMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
		spRequestCreateSiteMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
		quotaTemplateMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
		nonSiteMasterBasedCreationMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
		ensureSiteMasterMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
		updateSiteSettingsMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
		updateRootWebPropertiesMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
		copyFinalizationMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
		updateSiteSettingsUserInfoMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
		updateSiteSettingsOwnerMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
		updateSiteSettingsSubscriptionMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("SiteId", siteId);
		info.AddValue("RootWebTemplate", rootWebTemplate);
		info.AddValue("CreationTimeMs", creationTimeMs);
		info.AddValue("SqlQueryCount", sqlQueryCount);
		info.AddValue("SqlQueryTime", sqlQueryTime);
		info.AddValue("SqlConnectionTime", sqlConnectionTime);
		info.AddValue("SlowestQueryDatabase", slowestQueryDatabase);
		info.AddValue("CpuDuration", cpuDuration);
		info.AddValue("CpuCycles", cpuCycles);
		info.AddValue("ServiceCallDuration", serviceCallDuration);
		info.AddValue("ServiceCallCount", serviceCallCount);
		info.AddValue("CreatingSiteMaster", creatingSiteMaster);
		info.AddValue("CreateFromSiteMaster", createFromSiteMaster);
		info.AddValue("BatchTableCopy", batchTableCopy);
		info.AddValue("SiteCopyTimeMs", siteCopyTimeMs);
		info.AddValue("SiteCopySqlQueryCount", siteCopySqlQueryCount);
		info.AddValue("FeatureActivationTimeMs", featureActivationTimeMs);
		info.AddValue("FeatureActivationSqlQueryCount", featureActivationSqlQueryCount);
		info.AddValue("RowCopyTimeMs", rowCopyTimeMs);
		info.AddValue("SiteDatabaseOnSqlAzure", siteDatabaseOnSqlAzure);
		info.AddValue("DatabaseCheckMillisec", databaseCheckMillisec);
		info.AddValue("SiteMasterCheckMillisec", siteMasterCheckMillisec);
		info.AddValue("ConfigDBCreateSiteMillisec", configDBCreateSiteMillisec);
		info.AddValue("SpRequestCreateSiteMillisec", spRequestCreateSiteMillisec);
		info.AddValue("QuotaTemplateMillisec", quotaTemplateMillisec);
		info.AddValue("NonSiteMasterBasedCreationMillisec", nonSiteMasterBasedCreationMillisec);
		info.AddValue("EnsureSiteMasterMillisec", ensureSiteMasterMillisec);
		info.AddValue("UpdateSiteSettingsMillisec", updateSiteSettingsMillisec);
		info.AddValue("UpdateRootWebPropertiesMillisec", updateRootWebPropertiesMillisec);
		info.AddValue("CopyFinalizationMillisec", copyFinalizationMillisec);
		info.AddValue("UpdateSiteSettingsUserInfoMillisec", updateSiteSettingsUserInfoMillisec);
		info.AddValue("UpdateSiteSettingsOwnerMillisec", updateSiteSettingsOwnerMillisec);
		info.AddValue("UpdateSiteSettingsSubscriptionMillisec", updateSiteSettingsSubscriptionMillisec);
	}
}
