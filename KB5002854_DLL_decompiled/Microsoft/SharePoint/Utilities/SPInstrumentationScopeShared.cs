using Cobalt;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal static class SPInstrumentationScopeShared
{
	public static void LogTargetFile(ConciseFileStateInfo targetFile)
	{
		if (targetFile != null)
		{
			LogTargetFile(targetFile.Exists ? targetFile.ConciseFileInfo.SiteId.ToString() : "<newfile>", targetFile.Exists ? targetFile.ConciseFileInfo.DocId.ToString() : "<newfile>", targetFile.DiagnosticPath.ToString());
		}
	}

	public static void LogTargetFile(ref SPFileInfo targetFile)
	{
		LogTargetFile(targetFile.siteId.ToString(), targetFile.docId.ToString(), targetFile.serverRelUrl);
	}

	public static void LogTargetFile(string siteId, string docId, string fullPath)
	{
		Log.Write(ComponentId.SharePoint, Log.Level.Info, "-SiteId {0} -DocId {1} -Url {2}", siteId, docId, fullPath);
	}
}
