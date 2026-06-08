using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200005E RID: 94
	public class StackTraceLog : SPSimpleUsageEvent
	{
		// Token: 0x0600038B RID: 907 RVA: 0x0007800E File Offset: 0x0007620E
		public StackTraceLog(string pStackTraceHash, string pLocation, string pOperation, string pInfo1, string pInfo2)
		{
			this.StackTraceHash = pStackTraceHash;
			this.Location = pLocation;
			this.Operation = pOperation;
			this.Info1 = pInfo1;
			this.Info2 = pInfo2;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0007803B File Offset: 0x0007623B
		internal StackTraceLog()
		{
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00078044 File Offset: 0x00076244
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "StackTraceHash", this.StackTraceHash },
					{ "Location", this.Location },
					{ "Operation", this.Operation },
					{ "Info1", this.Info1 },
					{ "Info2", this.Info2 }
				};
			}
		}

		// Token: 0x0600038E RID: 910 RVA: 0x000780AD File Offset: 0x000762AD
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("StackTraceLog", this.PropertyDictionary);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x000780C0 File Offset: 0x000762C0
		public static void WriteLog(string pStackTraceHash, string pLocation, string pOperation, string pInfo1, string pInfo2)
		{
			SPSimpleUsageEventLog.WriteLog("StackTraceLog", new Dictionary<string, object>
			{
				{ "StackTraceHash", pStackTraceHash },
				{ "Location", pLocation },
				{ "Operation", pOperation },
				{ "Info1", pInfo1 },
				{ "Info2", pInfo2 }
			});
		}

		// Token: 0x040001CD RID: 461
		internal string StackTraceHash;

		// Token: 0x040001CE RID: 462
		internal string Location;

		// Token: 0x040001CF RID: 463
		internal string Operation;

		// Token: 0x040001D0 RID: 464
		internal string Info1;

		// Token: 0x040001D1 RID: 465
		internal string Info2;
	}
}
