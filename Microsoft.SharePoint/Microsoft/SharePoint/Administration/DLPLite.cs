using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200006E RID: 110
	internal class DLPLite : SPSimpleUsageEvent
	{
		// Token: 0x060003DB RID: 987 RVA: 0x0007927B File Offset: 0x0007747B
		public DLPLite(string pEventType, string pMessage)
		{
			this.EventType = pEventType;
			this.Message = pMessage;
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00079291 File Offset: 0x00077491
		internal DLPLite()
		{
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060003DD RID: 989 RVA: 0x0007929C File Offset: 0x0007749C
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "EventType", this.EventType },
					{ "Message", this.Message }
				};
			}
		}

		// Token: 0x060003DE RID: 990 RVA: 0x000792D2 File Offset: 0x000774D2
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("DLPLite", this.PropertyDictionary);
		}

		// Token: 0x060003DF RID: 991 RVA: 0x000792E4 File Offset: 0x000774E4
		public static void WriteLog(string pEventType, string pMessage)
		{
			SPSimpleUsageEventLog.WriteLog("DLPLite", new Dictionary<string, object>
			{
				{ "EventType", pEventType },
				{ "Message", pMessage }
			});
		}

		// Token: 0x0400021C RID: 540
		internal string EventType;

		// Token: 0x0400021D RID: 541
		internal string Message;
	}
}
