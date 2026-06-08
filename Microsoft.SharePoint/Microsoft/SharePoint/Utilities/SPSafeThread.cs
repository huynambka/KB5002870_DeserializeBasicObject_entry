using System;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FB0 RID: 8112
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSafeThread
	{
		// Token: 0x0601401E RID: 81950 RVA: 0x007BE9E0 File Offset: 0x007BCBE0
		public static void Execute(SPSafeThread.CodeToRun codeToRun)
		{
			try
			{
				if (codeToRun != null)
				{
					codeToRun();
				}
			}
			catch (Exception ex)
			{
				try
				{
					ULSTraceLevel ulstraceLevel = ULSTraceLevel.Monitorable;
					ThreadAbortException ex2 = ex as ThreadAbortException;
					if (ex2 != null)
					{
						ulstraceLevel = ULSTraceLevel.Verbose;
					}
					ULS.SendTraceTag(1872718U, ULSCat.msoulscat_WSS_General, ulstraceLevel, "The background thread crashed with exception : '{0}' Stack Trace : '{1}'", new object[] { ex.Message, ex.StackTrace });
				}
				catch
				{
				}
			}
		}

		// Token: 0x0601401F RID: 81951 RVA: 0x007BEA5C File Offset: 0x007BCC5C
		private SPSafeThread()
		{
		}

		// Token: 0x02001FB1 RID: 8113
		// (Invoke) Token: 0x06014021 RID: 81953
		public delegate void CodeToRun();
	}
}
