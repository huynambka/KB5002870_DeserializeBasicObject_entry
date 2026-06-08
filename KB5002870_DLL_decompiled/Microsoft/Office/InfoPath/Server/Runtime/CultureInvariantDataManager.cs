using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Runtime;

internal class CultureInvariantDataManager : ServerScriptDataManager
{
	internal static string CacheEntryId => "Microsoft.Office.InfoPath.Server.Runtime.CultureInvariantDataManager";

	internal static ServerScriptDataManager GetFromCache()
	{
		return ServerScriptDataManager.GetFromCache<CultureInvariantDataManager>(CacheEntryId);
	}

	internal override ServerScriptDataManagerEntry EnsureData(int browser)
	{
		CultureInvariantDataEntry cultureInvariantDataEntry = new CultureInvariantDataEntry((BrowserType)browser);
		ULS.SendTraceTag(1831874657u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "[ServerScriptDataManager] Taking lock for EnsureData");
		_readWriteLock.AcquireWriterLock(500);
		try
		{
			if (!_dataCollection.ContainsKey(browser))
			{
				_dataCollection.Add(browser, cultureInvariantDataEntry);
			}
		}
		finally
		{
			_readWriteLock.ReleaseWriterLock();
			ULS.SendTraceTag(1831874658u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "[Culture] Released lock for EnsureData");
		}
		return cultureInvariantDataEntry;
	}
}
