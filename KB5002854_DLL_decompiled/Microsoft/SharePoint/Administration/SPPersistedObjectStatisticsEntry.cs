using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPersistedObjectStatisticsEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid objectId = Guid.Empty;

	private string objectType = string.Empty;

	private string objectName = string.Empty;

	private string operation = string.Empty;

	private int countOfChildObjectsAffected;

	private bool isUserRequest = true;

	private int totalDurationMs;

	private long cpuDuration;

	private string processName = string.Empty;

	private int processId;

	public override Type ParentType => typeof(SPPersistedObjectStatisticsProvider);

	public Guid ObjectId
	{
		get
		{
			return objectId;
		}
		set
		{
			objectId = value;
		}
	}

	public string ObjectType
	{
		get
		{
			return objectType;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(7701888u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "ObjectType is null.");
				throw new ArgumentNullException("value");
			}
			objectType = value;
		}
	}

	public string ObjectName
	{
		get
		{
			return objectName;
		}
		set
		{
			objectName = value;
		}
	}

	public string Operation
	{
		get
		{
			return operation;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(7701889u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Operation is null.");
				throw new ArgumentNullException("value");
			}
			operation = value;
		}
	}

	public int CountOfChildObjectsAffected
	{
		get
		{
			return countOfChildObjectsAffected;
		}
		set
		{
			if (value < 0)
			{
				ULS.SendTraceTag(7701890u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "CountOfChildObjectsAffected is less than 0.");
				throw new ArgumentOutOfRangeException("value");
			}
			countOfChildObjectsAffected = value;
		}
	}

	public bool IsUserRequest
	{
		get
		{
			return isUserRequest;
		}
		set
		{
			isUserRequest = value;
		}
	}

	public int TotalDurationMs
	{
		get
		{
			return totalDurationMs;
		}
		set
		{
			if (value < 0)
			{
				ULS.SendTraceTag(7701891u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "TotalDurationMs is less than 0.");
				throw new ArgumentOutOfRangeException("value");
			}
			totalDurationMs = value;
		}
	}

	public long CPUDuration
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

	public string ProcessName
	{
		get
		{
			return processName;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(7701892u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "ProcessName is null.");
				throw new ArgumentNullException("value");
			}
			processName = value;
		}
	}

	public int ProcessId
	{
		get
		{
			return processId;
		}
		set
		{
			if (value < 0)
			{
				ULS.SendTraceTag(7701893u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "ProcessId is less than zero.");
				throw new ArgumentOutOfRangeException("value");
			}
			processId = value;
		}
	}

	internal SPPersistedObjectStatisticsEntry()
	{
	}

	internal SPPersistedObjectStatisticsEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid>("ObjectId", out objectId);
		info.TryGetValue<string>("ObjectType", out objectType);
		info.TryGetValue<string>("ObjectName", out objectName);
		info.TryGetValue<string>("Operation", out operation);
		info.TryGetValue<int>("CountOfChildObjectsAffected", out countOfChildObjectsAffected);
		info.TryGetValue<bool>("IsUserRequest", out isUserRequest);
		info.TryGetValue<int>("TotalDurationMs", out totalDurationMs);
		info.TryGetValue<long>("CPUDuration", out cpuDuration);
		info.TryGetValue<string>("ProcessName", out processName);
		info.TryGetValue<int>("ProcessId", out processId);
	}

	public SPPersistedObjectStatisticsEntry(object[] data)
		: base(data)
	{
		int num = 0;
		ObjectId = (Guid)data[SPUsageEntry.CommonColumnCount + num++];
		ObjectType = (string)data[SPUsageEntry.CommonColumnCount + num++];
		ObjectName = (string)data[SPUsageEntry.CommonColumnCount + num++];
		Operation = (string)data[SPUsageEntry.CommonColumnCount + num++];
		CountOfChildObjectsAffected = (int)data[SPUsageEntry.CommonColumnCount + num++];
		IsUserRequest = (bool)data[SPUsageEntry.CommonColumnCount + num++];
		TotalDurationMs = (int)data[SPUsageEntry.CommonColumnCount + num++];
		CPUDuration = (long)data[SPUsageEntry.CommonColumnCount + num++];
		ProcessName = (string)data[SPUsageEntry.CommonColumnCount + num++];
		ProcessId = (int)data[SPUsageEntry.CommonColumnCount + num++];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("ObjectId", objectId);
		info.AddValue("ObjectType", objectType);
		info.AddValue("ObjectName", objectName);
		info.AddValue("Operation", operation);
		info.AddValue("CountOfChildObjectsAffected", countOfChildObjectsAffected);
		info.AddValue("IsUserRequest", isUserRequest);
		info.AddValue("TotalDurationMs", totalDurationMs);
		info.AddValue("CPUDuration", cpuDuration);
		info.AddValue("ProcessName", processName);
		info.AddValue("ProcessId", processId);
	}
}
