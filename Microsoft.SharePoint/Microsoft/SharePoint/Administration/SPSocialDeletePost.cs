using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200003C RID: 60
	public class SPSocialDeletePost : SPSimpleUsageEvent
	{
		// Token: 0x060002E1 RID: 737 RVA: 0x00075082 File Offset: 0x00073282
		public SPSocialDeletePost(string pMBEntityType, string pSiteId, string pWebId, string pTargetedPost, string pYammerSwitchOn)
		{
			this.MBEntityType = pMBEntityType;
			this.SiteId = pSiteId;
			this.WebId = pWebId;
			this.TargetedPost = pTargetedPost;
			this.YammerSwitchOn = pYammerSwitchOn;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x000750AF File Offset: 0x000732AF
		internal SPSocialDeletePost()
		{
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x000750B8 File Offset: 0x000732B8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "MBEntityType", this.MBEntityType },
					{ "SiteId", this.SiteId },
					{ "WebId", this.WebId },
					{ "TargetedPost", this.TargetedPost },
					{ "YammerSwitchOn", this.YammerSwitchOn }
				};
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00075121 File Offset: 0x00073321
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SPSocialDeletePost", this.PropertyDictionary);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00075134 File Offset: 0x00073334
		public static void WriteLog(string pMBEntityType, string pSiteId, string pWebId, string pTargetedPost, string pYammerSwitchOn)
		{
			SPSimpleUsageEventLog.WriteLog("SPSocialDeletePost", new Dictionary<string, object>
			{
				{ "MBEntityType", pMBEntityType },
				{ "SiteId", pSiteId },
				{ "WebId", pWebId },
				{ "TargetedPost", pTargetedPost },
				{ "YammerSwitchOn", pYammerSwitchOn }
			});
		}

		// Token: 0x040000F5 RID: 245
		internal string MBEntityType;

		// Token: 0x040000F6 RID: 246
		internal string SiteId;

		// Token: 0x040000F7 RID: 247
		internal string WebId;

		// Token: 0x040000F8 RID: 248
		internal string TargetedPost;

		// Token: 0x040000F9 RID: 249
		internal string YammerSwitchOn;
	}
}
