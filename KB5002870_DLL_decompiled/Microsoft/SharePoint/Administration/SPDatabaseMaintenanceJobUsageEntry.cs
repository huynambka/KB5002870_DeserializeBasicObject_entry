using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDatabaseMaintenanceJobUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private string databaseName = string.Empty;

	private DateTime startTime = DateTime.MinValue;

	private DateTime endTime = DateTime.MinValue;

	private long duration;

	private string errorMessage = string.Empty;

	private bool success;

	private string jobName = string.Empty;

	private bool isSqlAzure;

	public override Type ParentType => typeof(SPDatabaseMaintenanceJobUsageProvider);

	public string DatabaseName
	{
		get
		{
			return databaseName;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(19760209u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The Database is null.");
				throw new ArgumentNullException("value");
			}
			databaseName = value;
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
				ULS.SendTraceTag(19760212u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The errorMessage is null.");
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
				ULS.SendTraceTag(19760213u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The JobName is null.");
				throw new ArgumentNullException("value");
			}
			jobName = value;
		}
	}

	public bool IsSqlAzure
	{
		get
		{
			return isSqlAzure;
		}
		set
		{
			isSqlAzure = value;
		}
	}

	internal SPDatabaseMaintenanceJobUsageEntry()
	{
	}

	internal SPDatabaseMaintenanceJobUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<string>("DatabaseName", out databaseName);
		info.TryGetValue<DateTime>("StartTime", out startTime);
		info.TryGetValue<DateTime>("EndTime", out endTime);
		info.TryGetValue<long>("Duration", out duration);
		info.TryGetValue<string>("ErrorMessage", out errorMessage);
		info.TryGetValue<bool>("Success", out success);
		info.TryGetValue<string>("JobName", out jobName);
		info.TryGetValue<bool>("IsSqlAzure", out isSqlAzure);
	}

	public SPDatabaseMaintenanceJobUsageEntry(object[] data)
		: base(data)
	{
		int num = 0;
		databaseName = (string)data[SPUsageEntry.CommonColumnCount + num++];
		startTime = (DateTime)data[SPUsageEntry.CommonColumnCount + num++];
		endTime = (DateTime)data[SPUsageEntry.CommonColumnCount + num++];
		duration = (long)data[SPUsageEntry.CommonColumnCount + num++];
		errorMessage = (string)data[SPUsageEntry.CommonColumnCount + num++];
		success = (bool)data[SPUsageEntry.CommonColumnCount + num++];
		jobName = (string)data[SPUsageEntry.CommonColumnCount + num++];
		isSqlAzure = (bool)data[SPUsageEntry.CommonColumnCount + num++];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("DatabaseName", databaseName);
		info.AddValue("StartTime", startTime);
		info.AddValue("EndTime", endTime);
		info.AddValue("Duration", duration);
		info.AddValue("ErrorMessage", errorMessage);
		info.AddValue("Success", success);
		info.AddValue("JobName", jobName);
		info.AddValue("IsSqlAzure", isSqlAzure);
	}
}
