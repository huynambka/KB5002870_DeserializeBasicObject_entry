using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000062 RID: 98
	internal class PulseWeb : SPSimpleUsageEvent
	{
		// Token: 0x0600039F RID: 927 RVA: 0x000784BB File Offset: 0x000766BB
		public PulseWeb(string pEventType, string pMessage)
		{
			this.EventType = pEventType;
			this.Message = pMessage;
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x000784D1 File Offset: 0x000766D1
		internal PulseWeb()
		{
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x000784DC File Offset: 0x000766DC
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

		// Token: 0x060003A2 RID: 930 RVA: 0x00078512 File Offset: 0x00076712
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("PulseWeb", this.PropertyDictionary);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00078524 File Offset: 0x00076724
		public static void WriteLog(string pEventType, string pMessage)
		{
			SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
			{
				{ "EventType", pEventType },
				{ "Message", pMessage }
			});
		}

		// Token: 0x040001E2 RID: 482
		internal string EventType;

		// Token: 0x040001E3 RID: 483
		internal string Message;
	}
}
