using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.UserProfiles;

internal class LogObj
{
	internal enum ELogType
	{
		LanguageAndRegionSyncLog = 3,
		OMLog = 0,
		SweepLog = 1,
		SyncLog = 2
	}

	internal ELogType LogType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int PerfmonInstanceHandle
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal LogObj(ELogType logType, SPWebApplication wa, SPContentDatabase cdb, int perfmonInstanceHandle)
	{
	}

	internal string FormattedLog(UserProfile up, SPSite site, string strFormat, params object[] rgobj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string FormattedLog(SPSite site, string strFormat, params object[] rgobj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string FormattedLog(string strFormat, params object[] rgobj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
