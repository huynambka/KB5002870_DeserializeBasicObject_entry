using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Runtime;

internal class MainCSSManager : ServerScriptDataManager
{
	internal static string CacheEntryId => "Microsoft.Office.InfoPath.Server.Runtime.MainCSSManager";

	internal static MainCSSManager GetFromCache()
	{
		return ServerScriptDataManager.GetFromCache<MainCSSManager>(CacheEntryId);
	}

	internal override ServerScriptDataManagerEntry EnsureData(int lcid)
	{
		MainCSSEntry mainCSSEntry = null;
		try
		{
			mainCSSEntry = new MainCSSEntry(string.Concat(lcid));
		}
		catch (ArgumentException)
		{
			ULS.ShipAssertTag(1831874922u, ULSCat.msoulscat_formservices_runtime, false, "MainCSSManager - lcid not supported: {0}", lcid);
			return null;
		}
		ULS.SendTraceTag(1831874923u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "[MainCSS] Taking lock for EnsureData");
		_readWriteLock.AcquireWriterLock(500);
		try
		{
			if (!_dataCollection.ContainsKey(lcid))
			{
				_dataCollection.Add(lcid, mainCSSEntry);
			}
		}
		finally
		{
			_readWriteLock.ReleaseWriterLock();
			ULS.SendTraceTag(1831874924u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "[MainCSS] Released lock for EnsureData");
		}
		return mainCSSEntry;
	}
}
