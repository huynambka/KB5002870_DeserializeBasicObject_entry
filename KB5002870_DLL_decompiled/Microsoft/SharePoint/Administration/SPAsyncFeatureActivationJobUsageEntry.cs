using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPAsyncFeatureActivationJobUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid siteId = Guid.Empty;

	private string contentDatabase = string.Empty;

	private string webTemplate = string.Empty;

	private DateTime startTime = DateTime.MinValue;

	private DateTime endTime = DateTime.MinValue;

	private long duration;

	private long waitTime;

	private long retryCount;

	private string errorMessage = string.Empty;

	private bool success;

	private long sqlQueryCount;

	private long sqlQueryTime;

	private long sqlConnectionTime;

	private string slowestQueryDatabase = string.Empty;

	private long cpuDuration;

	private long cpuCycles;

	private long serviceCallDuration;

	private long serviceCallCount;

	private string jobName = string.Empty;

	public override Type ParentType => typeof(SPAsyncFeatureActivationJobUsageProvider);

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

	public string ContentDatabase
	{
		get
		{
			return contentDatabase;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(17609997u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The contentDatabase is null.");
				throw new ArgumentNullException("value");
			}
			contentDatabase = value;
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
				ULS.SendTraceTag(17609998u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The webTemplate is null.");
				throw new ArgumentNullException("value");
			}
			webTemplate = value;
		}
	}

	public DateTime StartTime
	{
		get
		{
			return startTime;
		}
		set
		{
			startTime = value;
		}
	}

	public DateTime EndTime
	{
		get
		{
			return endTime;
		}
		set
		{
			endTime = value;
		}
	}

	public long Duration
	{
		get
		{
			return duration;
		}
		set
		{
			duration = value;
		}
	}

	public long WaitTime
	{
		get
		{
			return waitTime;
		}
		set
		{
			waitTime = value;
		}
	}

	public long RetryCount
	{
		get
		{
			return retryCount;
		}
		set
		{
			retryCount = value;
		}
	}

	public string ErrorMessage
	{
		get
		{
			return errorMessage;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(17610001u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The errorMessage is null.");
				throw new ArgumentNullException("value");
			}
			errorMessage = value;
		}
	}

	public bool Success
	{
		get
		{
			return success;
		}
		set
		{
			success = value;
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
				ULS.SendTraceTag(17610002u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The slowestQueryDatabase is null.");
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

	public string JobName
	{
		get
		{
			return jobName;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(18362717u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The JobName is null.");
				throw new ArgumentNullException("value");
			}
			jobName = value;
		}
	}

	internal SPAsyncFeatureActivationJobUsageEntry()
	{
	}

	internal SPAsyncFeatureActivationJobUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid>("SiteId", out siteId);
		info.TryGetValue<string>("ContentDatabase", out contentDatabase);
		info.TryGetValue<string>("WebTemplate", out webTemplate);
		info.TryGetValue<DateTime>("StartTime", out startTime);
		info.TryGetValue<DateTime>("EndTime", out endTime);
		info.TryGetValue<long>("Duration", out duration);
		info.TryGetValue<long>("WaitTime", out waitTime);
		info.TryGetValue<long>("RetryCount", out retryCount);
		info.TryGetValue<string>("ErrorMessage", out errorMessage);
		info.TryGetValue<bool>("Success", out success);
		info.TryGetValue<long>("SqlQueryCount", out sqlQueryCount);
		info.TryGetValue<long>("SqlQueryTime", out sqlQueryTime);
		info.TryGetValue<long>("SqlConnectionTime", out sqlConnectionTime);
		info.TryGetValue<string>("SlowestQueryDatabase", out slowestQueryDatabase);
		info.TryGetValue<long>("CpuDuration", out cpuDuration);
		info.TryGetValue<long>("CpuCycles", out cpuCycles);
		info.TryGetValue<long>("ServiceCallDuration", out serviceCallDuration);
		info.TryGetValue<long>("ServiceCallCount", out serviceCallCount);
		info.TryGetValue<string>("JobName", out jobName);
	}

	public SPAsyncFeatureActivationJobUsageEntry(object[] data)
		: base(data)
	{
		int num = 0;
		siteId = (Guid)data[SPUsageEntry.CommonColumnCount + num++];
		contentDatabase = (string)data[SPUsageEntry.CommonColumnCount + num++];
		webTemplate = (string)data[SPUsageEntry.CommonColumnCount + num++];
		startTime = (DateTime)data[SPUsageEntry.CommonColumnCount + num++];
		endTime = (DateTime)data[SPUsageEntry.CommonColumnCount + num++];
		duration = (long)data[SPUsageEntry.CommonColumnCount + num++];
		waitTime = (long)data[SPUsageEntry.CommonColumnCount + num++];
		retryCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
		errorMessage = (string)data[SPUsageEntry.CommonColumnCount + num++];
		success = (bool)data[SPUsageEntry.CommonColumnCount + num++];
		sqlQueryCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
		sqlQueryTime = (long)data[SPUsageEntry.CommonColumnCount + num++];
		sqlConnectionTime = (long)data[SPUsageEntry.CommonColumnCount + num++];
		slowestQueryDatabase = (string)data[SPUsageEntry.CommonColumnCount + num++];
		cpuDuration = (long)data[SPUsageEntry.CommonColumnCount + num++];
		cpuCycles = (long)data[SPUsageEntry.CommonColumnCount + num++];
		serviceCallDuration = (long)data[SPUsageEntry.CommonColumnCount + num++];
		serviceCallCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
		jobName = (string)data[SPUsageEntry.CommonColumnCount + num++];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("SiteId", siteId);
		info.AddValue("ContentDatabase", contentDatabase);
		info.AddValue("WebTemplate", webTemplate);
		info.AddValue("StartTime", startTime);
		info.AddValue("EndTime", endTime);
		info.AddValue("Duration", duration);
		info.AddValue("WaitTime", waitTime);
		info.AddValue("RetryCount", retryCount);
		info.AddValue("ErrorMessage", errorMessage);
		info.AddValue("Success", success);
		info.AddValue("SqlQueryCount", sqlQueryCount);
		info.AddValue("SqlQueryTime", sqlQueryTime);
		info.AddValue("SqlConnectionTime", sqlConnectionTime);
		info.AddValue("SlowestQueryDatabase", slowestQueryDatabase);
		info.AddValue("CpuDuration", cpuDuration);
		info.AddValue("CpuCycles", cpuCycles);
		info.AddValue("ServiceCallDuration", serviceCallDuration);
		info.AddValue("ServiceCallCount", serviceCallCount);
		info.AddValue("JobName", jobName);
	}
}
