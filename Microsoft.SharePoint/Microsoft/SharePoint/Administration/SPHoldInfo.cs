using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000075 RID: 117
	internal class SPHoldInfo : SPSimpleUsageEvent
	{
		// Token: 0x060003FE RID: 1022 RVA: 0x0007A174 File Offset: 0x00078374
		public SPHoldInfo(Guid pSiteId, Guid pHoldId, Guid pCaseId, DateTime pHoldAddedDate, DateTime pHoldDeletedDate)
		{
			this.SiteId = pSiteId;
			this.HoldId = pHoldId;
			this.CaseId = pCaseId;
			this.HoldAddedDate = pHoldAddedDate;
			this.HoldDeletedDate = pHoldDeletedDate;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0007A1A1 File Offset: 0x000783A1
		internal SPHoldInfo()
		{
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x0007A1AC File Offset: 0x000783AC
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "SiteId", this.SiteId },
					{ "HoldId", this.HoldId },
					{ "CaseId", this.CaseId },
					{ "HoldAddedDate", this.HoldAddedDate },
					{ "HoldDeletedDate", this.HoldDeletedDate }
				};
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0007A22E File Offset: 0x0007842E
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SPHoldInfo", this.PropertyDictionary);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0007A240 File Offset: 0x00078440
		public static void WriteLog(Guid pSiteId, Guid pHoldId, Guid pCaseId, DateTime pHoldAddedDate, DateTime pHoldDeletedDate)
		{
			SPSimpleUsageEventLog.WriteLog("SPHoldInfo", new Dictionary<string, object>
			{
				{ "SiteId", pSiteId },
				{ "HoldId", pHoldId },
				{ "CaseId", pCaseId },
				{ "HoldAddedDate", pHoldAddedDate },
				{ "HoldDeletedDate", pHoldDeletedDate }
			});
		}

		// Token: 0x04000262 RID: 610
		internal Guid SiteId;

		// Token: 0x04000263 RID: 611
		internal Guid HoldId;

		// Token: 0x04000264 RID: 612
		internal Guid CaseId;

		// Token: 0x04000265 RID: 613
		internal DateTime HoldAddedDate;

		// Token: 0x04000266 RID: 614
		internal DateTime HoldDeletedDate;
	}
}
