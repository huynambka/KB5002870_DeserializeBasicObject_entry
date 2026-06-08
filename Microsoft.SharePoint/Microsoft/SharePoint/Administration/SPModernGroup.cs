using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000074 RID: 116
	internal class SPModernGroup : SPSimpleUsageEvent
	{
		// Token: 0x060003F9 RID: 1017 RVA: 0x0007A0C0 File Offset: 0x000782C0
		public SPModernGroup(Guid pSiteId, Guid pGroupId)
		{
			this.SiteId = pSiteId;
			this.GroupId = pGroupId;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0007A0D6 File Offset: 0x000782D6
		internal SPModernGroup()
		{
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x0007A0E0 File Offset: 0x000782E0
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "SiteId", this.SiteId },
					{ "GroupId", this.GroupId }
				};
			}
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0007A120 File Offset: 0x00078320
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SPModernGroup", this.PropertyDictionary);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0007A134 File Offset: 0x00078334
		public static void WriteLog(Guid pSiteId, Guid pGroupId)
		{
			SPSimpleUsageEventLog.WriteLog("SPModernGroup", new Dictionary<string, object>
			{
				{ "SiteId", pSiteId },
				{ "GroupId", pGroupId }
			});
		}

		// Token: 0x04000260 RID: 608
		internal Guid SiteId;

		// Token: 0x04000261 RID: 609
		internal Guid GroupId;
	}
}
