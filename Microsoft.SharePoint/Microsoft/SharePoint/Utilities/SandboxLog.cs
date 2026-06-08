using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security.SandboxLogging;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200203B RID: 8251
	internal class SandboxLog : ILog
	{
		// Token: 0x06014504 RID: 83204 RVA: 0x007DCE2D File Offset: 0x007DB02D
		public bool DebugAssertTag(uint tag, string formatString, params object[] args)
		{
			ULS.SendTraceTag(tag, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, formatString, args);
			return true;
		}

		// Token: 0x06014505 RID: 83205 RVA: 0x007DCE40 File Offset: 0x007DB040
		public bool HandleDebugAssertTag(uint tag, string message)
		{
			ULS.SendTraceTag(tag, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "{0}", new object[] { message });
			return true;
		}

		// Token: 0x06014506 RID: 83206 RVA: 0x007DCE6C File Offset: 0x007DB06C
		public void HandleShipAssertSzTag(uint tag, string message)
		{
			ULS.SendTraceTag(tag, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "{0}", new object[] { message });
		}

		// Token: 0x06014507 RID: 83207 RVA: 0x007DCE97 File Offset: 0x007DB097
		public void HandleShipAssertTag(uint tag)
		{
			ULS.SendTraceTag(tag, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "Ship assert failed");
		}

		// Token: 0x06014508 RID: 83208 RVA: 0x007DCEAC File Offset: 0x007DB0AC
		public void HandleTraceTag(uint tag, UlsTraceLevel level, string message)
		{
			ULS.SendTraceTag(tag, ULSCat.msoulscat_Csi_General, (ULSTraceLevel)level, "{0}", new object[] { message });
		}
	}
}
