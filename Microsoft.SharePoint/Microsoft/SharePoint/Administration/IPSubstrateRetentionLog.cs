using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200009C RID: 156
	internal class IPSubstrateRetentionLog : SPSimpleUsageEvent
	{
		// Token: 0x060004C1 RID: 1217 RVA: 0x0007FEE3 File Offset: 0x0007E0E3
		public IPSubstrateRetentionLog(Guid pSiteSubscriptionId, DateTime pStartTime, DateTime pEndTime, string pActionType, int pTotalItems, int pSuccessItems)
		{
			this.SiteSubscriptionId = pSiteSubscriptionId;
			this.StartTime = pStartTime;
			this.EndTime = pEndTime;
			this.ActionType = pActionType;
			this.TotalItems = pTotalItems;
			this.SuccessItems = pSuccessItems;
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0007FF18 File Offset: 0x0007E118
		internal IPSubstrateRetentionLog()
		{
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0007FF20 File Offset: 0x0007E120
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "SiteSubscriptionId", this.SiteSubscriptionId },
					{ "StartTime", this.StartTime },
					{ "EndTime", this.EndTime },
					{ "ActionType", this.ActionType },
					{ "TotalItems", this.TotalItems },
					{ "SuccessItems", this.SuccessItems }
				};
			}
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0007FFB3 File Offset: 0x0007E1B3
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("IPSubstrateRetentionLog", this.PropertyDictionary);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0007FFC8 File Offset: 0x0007E1C8
		public static void WriteLog(Guid pSiteSubscriptionId, DateTime pStartTime, DateTime pEndTime, string pActionType, int pTotalItems, int pSuccessItems)
		{
			SPSimpleUsageEventLog.WriteLog("IPSubstrateRetentionLog", new Dictionary<string, object>
			{
				{ "SiteSubscriptionId", pSiteSubscriptionId },
				{ "StartTime", pStartTime },
				{ "EndTime", pEndTime },
				{ "ActionType", pActionType },
				{ "TotalItems", pTotalItems },
				{ "SuccessItems", pSuccessItems }
			});
		}

		// Token: 0x04000434 RID: 1076
		internal Guid SiteSubscriptionId;

		// Token: 0x04000435 RID: 1077
		internal DateTime StartTime;

		// Token: 0x04000436 RID: 1078
		internal DateTime EndTime;

		// Token: 0x04000437 RID: 1079
		internal string ActionType;

		// Token: 0x04000438 RID: 1080
		internal int TotalItems;

		// Token: 0x04000439 RID: 1081
		internal int SuccessItems;
	}
}
