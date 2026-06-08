using System;
using Cobalt;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200110C RID: 4364
	internal static class SPInstrumentationScopeShared
	{
		// Token: 0x0600AFAC RID: 44972 RVA: 0x0046B5FC File Offset: 0x004697FC
		public static void LogTargetFile(ConciseFileStateInfo targetFile)
		{
			if (targetFile != null)
			{
				SPInstrumentationScopeShared.LogTargetFile(targetFile.Exists ? targetFile.ConciseFileInfo.SiteId.ToString() : "<newfile>", targetFile.Exists ? targetFile.ConciseFileInfo.DocId.ToString() : "<newfile>", targetFile.DiagnosticPath.ToString());
			}
		}

		// Token: 0x0600AFAD RID: 44973 RVA: 0x0046B66C File Offset: 0x0046986C
		public static void LogTargetFile(ref SPFileInfo targetFile)
		{
			SPInstrumentationScopeShared.LogTargetFile(targetFile.siteId.ToString(), targetFile.docId.ToString(), targetFile.serverRelUrl);
		}

		// Token: 0x0600AFAE RID: 44974 RVA: 0x0046B69C File Offset: 0x0046989C
		public static void LogTargetFile(string siteId, string docId, string fullPath)
		{
			Log.Write(ComponentId.SharePoint, Log.Level.Info, "-SiteId {0} -DocId {1} -Url {2}", new object[] { siteId, docId, fullPath });
		}
	}
}
