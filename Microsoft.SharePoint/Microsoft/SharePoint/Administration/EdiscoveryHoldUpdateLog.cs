using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000097 RID: 151
	internal class EdiscoveryHoldUpdateLog : SPSimpleUsageEvent
	{
		// Token: 0x060004A8 RID: 1192 RVA: 0x0007F1A0 File Offset: 0x0007D3A0
		public EdiscoveryHoldUpdateLog(Guid pSiteSubscriptionId, Guid pEDiscoverySiteId, Guid pCaseId, Guid pHoldId, string pActionType, string pSourceType, string pHoldStatus)
		{
			this.SiteSubscriptionId = pSiteSubscriptionId;
			this.EDiscoverySiteId = pEDiscoverySiteId;
			this.CaseId = pCaseId;
			this.HoldId = pHoldId;
			this.ActionType = pActionType;
			this.SourceType = pSourceType;
			this.HoldStatus = pHoldStatus;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0007F1DD File Offset: 0x0007D3DD
		internal EdiscoveryHoldUpdateLog()
		{
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x0007F1E8 File Offset: 0x0007D3E8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "SiteSubscriptionId", this.SiteSubscriptionId },
					{ "EDiscoverySiteId", this.EDiscoverySiteId },
					{ "CaseId", this.CaseId },
					{ "HoldId", this.HoldId },
					{ "ActionType", this.ActionType },
					{ "SourceType", this.SourceType },
					{ "HoldStatus", this.HoldStatus }
				};
			}
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0007F287 File Offset: 0x0007D487
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("EdiscoveryHoldUpdateLog", this.PropertyDictionary);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x0007F29C File Offset: 0x0007D49C
		public static void WriteLog(Guid pSiteSubscriptionId, Guid pEDiscoverySiteId, Guid pCaseId, Guid pHoldId, string pActionType, string pSourceType, string pHoldStatus)
		{
			SPSimpleUsageEventLog.WriteLog("EdiscoveryHoldUpdateLog", new Dictionary<string, object>
			{
				{ "SiteSubscriptionId", pSiteSubscriptionId },
				{ "EDiscoverySiteId", pEDiscoverySiteId },
				{ "CaseId", pCaseId },
				{ "HoldId", pHoldId },
				{ "ActionType", pActionType },
				{ "SourceType", pSourceType },
				{ "HoldStatus", pHoldStatus }
			});
		}

		// Token: 0x040003F3 RID: 1011
		internal Guid SiteSubscriptionId;

		// Token: 0x040003F4 RID: 1012
		internal Guid EDiscoverySiteId;

		// Token: 0x040003F5 RID: 1013
		internal Guid CaseId;

		// Token: 0x040003F6 RID: 1014
		internal Guid HoldId;

		// Token: 0x040003F7 RID: 1015
		internal string ActionType;

		// Token: 0x040003F8 RID: 1016
		internal string SourceType;

		// Token: 0x040003F9 RID: 1017
		internal string HoldStatus;
	}
}
