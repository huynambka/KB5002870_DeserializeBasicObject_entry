using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020000A5 RID: 165
	public class ActivitySiphonResponseLog : SPSimpleUsageEvent
	{
		// Token: 0x060004EE RID: 1262 RVA: 0x00080FD0 File Offset: 0x0007F1D0
		public ActivitySiphonResponseLog(Guid pEventId, DateTime pEventTimestampUtc, bool pSucceeded)
		{
			this.EventId = pEventId;
			this.EventTimestampUtc = pEventTimestampUtc;
			this.Succeeded = pSucceeded;
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00080FED File Offset: 0x0007F1ED
		internal ActivitySiphonResponseLog()
		{
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00080FF8 File Offset: 0x0007F1F8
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

		// Token: 0x060004F1 RID: 1265 RVA: 0x0008104E File Offset: 0x0007F24E
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ActivitySiphonResponseLog", this.PropertyDictionary);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00081060 File Offset: 0x0007F260
		public static void WriteLog(Guid pEventId, DateTime pEventTimestampUtc, bool pSucceeded)
		{
			SPSimpleUsageEventLog.WriteLog("ActivitySiphonResponseLog", new Dictionary<string, object>
			{
				{ "EventId", pEventId },
				{ "EventTimestampUtc", pEventTimestampUtc },
				{ "Succeeded", pSucceeded }
			});
		}

		// Token: 0x04000483 RID: 1155
		internal Guid EventId;

		// Token: 0x04000484 RID: 1156
		internal DateTime EventTimestampUtc;

		// Token: 0x04000485 RID: 1157
		internal bool Succeeded;
	}
}
