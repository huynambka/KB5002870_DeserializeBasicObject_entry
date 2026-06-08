using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020000A6 RID: 166
	public class ActivitySiphonResponseLogNonAudit : SPSimpleUsageEvent
	{
		// Token: 0x060004F3 RID: 1267 RVA: 0x000810B1 File Offset: 0x0007F2B1
		public ActivitySiphonResponseLogNonAudit(Guid pEventId, DateTime pEventTimestampUtc, bool pSucceeded)
		{
			this.EventId = pEventId;
			this.EventTimestampUtc = pEventTimestampUtc;
			this.Succeeded = pSucceeded;
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x000810CE File Offset: 0x0007F2CE
		internal ActivitySiphonResponseLogNonAudit()
		{
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x000810D8 File Offset: 0x0007F2D8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "EventId", this.EventId },
					{ "EventTimestampUtc", this.EventTimestampUtc },
					{ "Succeeded", this.Succeeded }
				};
			}
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0008112E File Offset: 0x0007F32E
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ActivitySiphonResponseLogNonAudit", this.PropertyDictionary);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00081140 File Offset: 0x0007F340
		public static void WriteLog(Guid pEventId, DateTime pEventTimestampUtc, bool pSucceeded)
		{
			SPSimpleUsageEventLog.WriteLog("ActivitySiphonResponseLogNonAudit", new Dictionary<string, object>
			{
				{ "EventId", pEventId },
				{ "EventTimestampUtc", pEventTimestampUtc },
				{ "Succeeded", pSucceeded }
			});
		}

		// Token: 0x04000486 RID: 1158
		internal Guid EventId;

		// Token: 0x04000487 RID: 1159
		internal DateTime EventTimestampUtc;

		// Token: 0x04000488 RID: 1160
		internal bool Succeeded;
	}
}
