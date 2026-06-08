using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPFeatureActivationUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid siteId = Guid.Empty;

	private string rootWebTemplate = string.Empty;

	private Guid webId = Guid.Empty;

	private string webTemplate = string.Empty;

	private string featureName = string.Empty;

	private Guid featureId = Guid.Empty;

	private long activationTimeMs;

	private long sqlQueryCount;

	private long sqlQueryTime;

	private long sqlConnectionTime;

	private string slowestQueryDatabase = string.Empty;

	private long cpuDuration;

	private long cpuCycles;

	private long serviceCallDuration;

	private long serviceCallCount;

	private string featureActivationPhase = string.Empty;

	private bool isAsynchronousFeatureActivationPhase;

	public override Type ParentType => typeof(SPFeatureActivationUsageProvider);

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

	public Guid WebId
	{
		get
		{
			return webId;
		}
		set
		{
			webId = value;
		}
	}

	public string WebTemplate
	{
		get
		{
			return webTemplate;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(16868544u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The webTemplate is null.");
				throw new ArgumentNullException("value");
			}
			webTemplate = value;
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
				ULS.SendTraceTag(16868545u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The rootWebTemplate is null.");
				throw new ArgumentNullException("value");
			}
			rootWebTemplate = value;
		}
	}

	public string FeatureName
	{
		get
		{
			return featureName;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(16868546u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The featureName is null.");
				throw new ArgumentNullException("value");
			}
			featureName = value;
		}
	}

	public Guid FeatureId
	{
		get
		{
			return featureId;
		}
		set
		{
			featureId = value;
		}
	}

	public long ActivationTimeMs
	{
		get
		{
			return activationTimeMs;
		}
		set
		{
			activationTimeMs = value;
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
				ULS.SendTraceTag(16868548u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The slowestQueryDatabase is null.");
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

	public string FeatureActivationPhase
	{
		get
		{
			return featureActivationPhase;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(17400529u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The FeatureActivationPhase is null.");
				throw new ArgumentNullException("value");
			}
			featureActivationPhase = value;
		}
	}

	public bool IsAsynchronousFeatureActivationPhase
	{
		get
		{
			return isAsynchronousFeatureActivationPhase;
		}
		set
		{
			isAsynchronousFeatureActivationPhase = value;
		}
	}

	internal SPFeatureActivationUsageEntry()
	{
	}

	internal SPFeatureActivationUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid>("SiteId", out siteId);
		info.TryGetValue<string>("RootWebTemplate", out rootWebTemplate);
		info.TryGetValue<Guid>("WebId", out webId);
		info.TryGetValue<string>("WebTemplate", out webTemplate);
		info.TryGetValue<string>("FeatureName", out featureName);
		info.TryGetValue<Guid>("FeatureId", out featureId);
		info.TryGetValue<long>("ActivationTimeMs", out activationTimeMs);
		info.TryGetValue<long>("SqlQueryCount", out sqlQueryCount);
		info.TryGetValue<long>("SqlQueryTime", out sqlQueryTime);
		info.TryGetValue<long>("SqlConnectionTime", out sqlConnectionTime);
		info.TryGetValue<string>("SlowestQueryDatabase", out slowestQueryDatabase);
		info.TryGetValue<long>("CpuDuration", out cpuDuration);
		info.TryGetValue<long>("CpuCycles", out cpuCycles);
		info.TryGetValue<long>("ServiceCallDuration", out serviceCallDuration);
		info.TryGetValue<long>("ServiceCallCount", out serviceCallCount);
		info.TryGetValue<string>("FeatureActivationPhase", out featureActivationPhase);
		info.TryGetValue<bool>("IsAsynchronousFeatureActivationPhase", out isAsynchronousFeatureActivationPhase);
	}

	public SPFeatureActivationUsageEntry(object[] data)
		: base(data)
	{
		int num = 0;
		siteId = (Guid)data[SPUsageEntry.CommonColumnCount + num++];
		rootWebTemplate = (string)data[SPUsageEntry.CommonColumnCount + num++];
		webId = (Guid)data[SPUsageEntry.CommonColumnCount + num++];
		webTemplate = (string)data[SPUsageEntry.CommonColumnCount + num++];
		featureName = (string)data[SPUsageEntry.CommonColumnCount + num++];
		featureId = (Guid)data[SPUsageEntry.CommonColumnCount + num++];
		activationTimeMs = (long)data[SPUsageEntry.CommonColumnCount + num++];
		sqlQueryCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
		sqlQueryTime = (long)data[SPUsageEntry.CommonColumnCount + num++];
		sqlConnectionTime = (long)data[SPUsageEntry.CommonColumnCount + num++];
		slowestQueryDatabase = (string)data[SPUsageEntry.CommonColumnCount + num++];
		cpuDuration = (long)data[SPUsageEntry.CommonColumnCount + num++];
		cpuCycles = (long)data[SPUsageEntry.CommonColumnCount + num++];
		serviceCallDuration = (long)data[SPUsageEntry.CommonColumnCount + num++];
		serviceCallCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
		featureActivationPhase = (string)data[SPUsageEntry.CommonColumnCount + num++];
		isAsynchronousFeatureActivationPhase = (bool)data[SPUsageEntry.CommonColumnCount + num++];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("SiteId", siteId);
		info.AddValue("RootWebTemplate", rootWebTemplate);
		info.AddValue("WebId", webId);
		info.AddValue("WebTemplate", webTemplate);
		info.AddValue("FeatureName", featureName);
		info.AddValue("FeatureId", featureId);
		info.AddValue("ActivationTimeMs", activationTimeMs);
		info.AddValue("SqlQueryCount", sqlQueryCount);
		info.AddValue("SqlQueryTime", sqlQueryTime);
		info.AddValue("SqlConnectionTime", sqlConnectionTime);
		info.AddValue("SlowestQueryDatabase", slowestQueryDatabase);
		info.AddValue("CpuDuration", cpuDuration);
		info.AddValue("CpuCycles", cpuCycles);
		info.AddValue("ServiceCallDuration", serviceCallDuration);
		info.AddValue("ServiceCallCount", serviceCallCount);
		info.AddValue("FeatureActivationPhase", featureActivationPhase);
		info.AddValue("IsAsynchronousFeatureActivationPhase", isAsynchronousFeatureActivationPhase);
	}
}
