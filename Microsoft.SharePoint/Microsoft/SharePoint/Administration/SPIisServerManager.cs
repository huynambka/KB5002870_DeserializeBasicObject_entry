using System;
using System.Reflection;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200072C RID: 1836
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal static class SPIisServerManager
	{
		// Token: 0x060047A8 RID: 18344 RVA: 0x002341FC File Offset: 0x002323FC
		internal static void CommitChanges(SPIisServerManager.ApplyChanges applyChanges)
		{
			int num = 0;
			for (;;)
			{
				using (ServerManager serverManager = new ServerManager())
				{
					try
					{
						if (!applyChanges(serverManager))
						{
							ULS.SendTraceTag(1719154481U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "IIS configuration changes do not need to be committed.");
							break;
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1719154482U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "An exception occured while applying IIS configuration changes: {0}", new object[] { ex.Message });
						throw;
					}
					try
					{
						serverManager.CommitChanges();
						ULS.SendTraceTag(1719154483U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Committed IIS configuration changes.");
						break;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1719154484U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "An exception occured while committing IIS configuration changes: {0}", new object[] { ex2.Message });
						num++;
						if (num >= 5)
						{
							ULS.SendTraceTag(1719154485U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Reached the retry limit for committing IIS configuration changes, the operation must be rerun.");
							throw;
						}
						Thread.Sleep(1000);
					}
					continue;
				}
				break;
			}
		}

		// Token: 0x04002CEE RID: 11502
		private const int RETRY_COMMIT_LIMIT = 5;

		// Token: 0x04002CEF RID: 11503
		private const int RETRY_COMMIT_DELAY = 1000;

		// Token: 0x0200072D RID: 1837
		// (Invoke) Token: 0x060047AA RID: 18346
		internal delegate bool ApplyChanges(ServerManager serverManager);
	}
}
