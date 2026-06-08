using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000063 RID: 99
	public class ProjectUsageData : SPSimpleUsageEvent
	{
		// Token: 0x060003A4 RID: 932 RVA: 0x0007855A File Offset: 0x0007675A
		public ProjectUsageData(Guid pSiteId, string pSiteUrl, string pAction, string pEntity, string pSource, Guid pEntityUid, string pPropertyBag)
		{
			this.SiteId = pSiteId;
			this.SiteUrl = pSiteUrl;
			this.Action = pAction;
			this.Entity = pEntity;
			this.Source = pSource;
			this.EntityUid = pEntityUid;
			this.PropertyBag = pPropertyBag;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00078597 File Offset: 0x00076797
		internal ProjectUsageData()
		{
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x000785A0 File Offset: 0x000767A0
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "SiteId", this.SiteId },
					{ "SiteUrl", this.SiteUrl },
					{ "Action", this.Action },
					{ "Entity", this.Entity },
					{ "Source", this.Source },
					{ "EntityUid", this.EntityUid },
					{ "PropertyBag", this.PropertyBag }
				};
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00078635 File Offset: 0x00076835
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ProjectUsageData", this.PropertyDictionary);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00078648 File Offset: 0x00076848
		public static void WriteLog(Guid pSiteId, string pSiteUrl, string pAction, string pEntity, string pSource, Guid pEntityUid, string pPropertyBag)
		{
			SPSimpleUsageEventLog.WriteLog("ProjectUsageData", new Dictionary<string, object>
			{
				{ "SiteId", pSiteId },
				{ "SiteUrl", pSiteUrl },
				{ "Action", pAction },
				{ "Entity", pEntity },
				{ "Source", pSource },
				{ "EntityUid", pEntityUid },
				{ "PropertyBag", pPropertyBag }
			});
		}

		// Token: 0x040001E4 RID: 484
		internal Guid SiteId;

		// Token: 0x040001E5 RID: 485
		internal string SiteUrl;

		// Token: 0x040001E6 RID: 486
		internal string Action;

		// Token: 0x040001E7 RID: 487
		internal string Entity;

		// Token: 0x040001E8 RID: 488
		internal string Source;

		// Token: 0x040001E9 RID: 489
		internal Guid EntityUid;

		// Token: 0x040001EA RID: 490
		internal string PropertyBag;
	}
}
