using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000044 RID: 68
	internal class YammerPanelWOPIError : SPSimpleUsageEvent
	{
		// Token: 0x06000309 RID: 777 RVA: 0x00075898 File Offset: 0x00073A98
		public YammerPanelWOPIError(int pErrorCode)
		{
			this.ErrorCode = pErrorCode;
		}

		// Token: 0x0600030A RID: 778 RVA: 0x000758A7 File Offset: 0x00073AA7
		internal YammerPanelWOPIError()
		{
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600030B RID: 779 RVA: 0x000758B0 File Offset: 0x00073AB0
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object> { { "ErrorCode", this.ErrorCode } };
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x000758DA File Offset: 0x00073ADA
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("YammerPanelWOPIError", this.PropertyDictionary);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x000758EC File Offset: 0x00073AEC
		public static void WriteLog(int pErrorCode)
		{
			SPSimpleUsageEventLog.WriteLog("YammerPanelWOPIError", new Dictionary<string, object> { { "ErrorCode", pErrorCode } });
		}

		// Token: 0x04000118 RID: 280
		internal int ErrorCode;
	}
}
