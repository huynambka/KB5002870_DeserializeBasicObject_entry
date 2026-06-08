using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Runtime;

internal class CultureDataManager : ServerScriptDataManager
{
	internal static string CacheEntryId => "Microsoft.Office.InfoPath.Server.Runtime.CultureDataManager";

	internal static ServerScriptDataManager GetFromCache()
	{
		return ServerScriptDataManager.GetFromCache<CultureDataManager>(CacheEntryId);
	}

	internal override ServerScriptDataManagerEntry EnsureData(int lcid)
	{
		CultureDataEntry cultureDataEntry = null;
		try
		{
			cultureDataEntry = new CultureDataEntry(CultureInfo.GetCultureInfo(lcid));
		}
		catch (ArgumentException)
		{
			ULS.ShipAssertTag(1831874615u, ULSCat.msoulscat_formservices_runtime, false, "CultureDataManager - lcid not supported");
			return null;
		}
		ULS.SendTraceTag(1831874616u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "[Culture] Taking lock for EnsureData");
		_readWriteLock.AcquireWriterLock(500);
		try
		{
			if (!_dataCollection.ContainsKey(lcid))
			{
				_dataCollection.Add(lcid, cultureDataEntry);
			}
		}
		finally
		{
			_readWriteLock.ReleaseWriterLock();
			ULS.SendTraceTag(1831874617u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "[Culture] Released lock for EnsureData");
		}
		return cultureDataEntry;
	}
}
