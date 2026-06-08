using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDatabaseWaitStatisticsEntry : SPUsageEntry, ISerializableUsageEntry
{
	private string waitType = string.Empty;

	private long waits;

	private long waitMilliseconds;

	private long maximumWaitMilliseconds;

	private long signalWaitMMilliseconds;

	private long dataPeriodMilliseconds;

	private string databaseServer = string.Empty;

	public override Type ParentType => typeof(SPDatabaseWaitStatisticsProvider);

	public string WaitType
	{
		get
		{
			return waitType;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(5572161u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The wait type is null.");
				throw new ArgumentNullException("value");
			}
			waitType = value;
		}
	}

	public long Waits
	{
		get
		{
			return waits;
		}
		set
		{
			if (value < 0)
			{
				ULS.SendTraceTag(5572162u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The wait count is negative.");
				throw new ArgumentOutOfRangeException("value");
			}
			waits = value;
		}
	}

	public long WaitMilliseconds
	{
		get
		{
			return waitMilliseconds;
		}
		set
		{
			if (value < 0)
			{
				ULS.SendTraceTag(5572163u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The total wait time is negative.");
				throw new ArgumentOutOfRangeException("value");
			}
			waitMilliseconds = value;
		}
	}

	public long MaximumWaitMilliseconds
	{
		get
		{
			return maximumWaitMilliseconds;
		}
		set
		{
			if (value < 0)
			{
				ULS.SendTraceTag(5572164u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The maximum wait time is negative.");
				throw new ArgumentOutOfRangeException("value");
			}
			maximumWaitMilliseconds = value;
		}
	}

	public long SignalWaitMilliseconds
	{
		get
		{
			return signalWaitMMilliseconds;
		}
		set
		{
			if (value < 0)
			{
				ULS.SendTraceTag(5572165u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The signal wait time is negative.");
				throw new ArgumentOutOfRangeException("value");
			}
			signalWaitMMilliseconds = value;
		}
	}

	public long DataPeriodMilliseconds
	{
		get
		{
			return dataPeriodMilliseconds;
		}
		set
		{
			if (value < 0)
			{
				ULS.SendTraceTag(5572166u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The data duration is negative.");
				throw new ArgumentOutOfRangeException("value");
			}
			dataPeriodMilliseconds = value;
		}
	}

	public string DatabaseServer
	{
		get
		{
			return databaseServer;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(6398738u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The database server is null.");
				throw new ArgumentNullException("value");
			}
			databaseServer = value;
		}
	}

	internal SPDatabaseWaitStatisticsEntry()
	{
	}

	internal SPDatabaseWaitStatisticsEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<string>("WaitType", out waitType);
		info.TryGetValue<long>("Waits", out waits);
		info.TryGetValue<long>("WaitMs", out waitMilliseconds);
		info.TryGetValue<long>("MaximumWaitMs", out maximumWaitMilliseconds);
		info.TryGetValue<long>("SignalWaitMs", out signalWaitMMilliseconds);
		info.TryGetValue<long>("DataPeriodMs", out dataPeriodMilliseconds);
		info.TryGetValue<string>("DatabaseServer", out databaseServer);
	}

	public SPDatabaseWaitStatisticsEntry(object[] data)
		: base(data)
	{
		int num = 0;
		waitType = (string)data[SPUsageEntry.CommonColumnCount + num++];
		waits = (long)data[SPUsageEntry.CommonColumnCount + num++];
		waitMilliseconds = (long)data[SPUsageEntry.CommonColumnCount + num++];
		maximumWaitMilliseconds = (long)data[SPUsageEntry.CommonColumnCount + num++];
		signalWaitMMilliseconds = (long)data[SPUsageEntry.CommonColumnCount + num++];
		dataPeriodMilliseconds = (long)data[SPUsageEntry.CommonColumnCount + num++];
		databaseServer = (string)data[SPUsageEntry.CommonColumnCount + num++];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("WaitType", waitType);
		info.AddValue("Waits", waits);
		info.AddValue("WaitMs", waitMilliseconds);
		info.AddValue("MaximumWaitMs", maximumWaitMilliseconds);
		info.AddValue("SignalWaitMs", signalWaitMMilliseconds);
		info.AddValue("DataPeriodMs", dataPeriodMilliseconds);
		info.AddValue("DatabaseServer", databaseServer);
	}
}
