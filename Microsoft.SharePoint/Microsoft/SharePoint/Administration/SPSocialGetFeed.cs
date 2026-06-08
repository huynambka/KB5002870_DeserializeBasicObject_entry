using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000039 RID: 57
	public class SPSocialGetFeed : SPSimpleUsageEvent
	{
		// Token: 0x060002D2 RID: 722 RVA: 0x00074BBE File Offset: 0x00072DBE
		public SPSocialGetFeed(string pMBEntityType, string pSiteId, string pWebId, string pFeedSource, string pNewest, string pYammerSwitchOn)
		{
			this.MBEntityType = pMBEntityType;
			this.SiteId = pSiteId;
			this.WebId = pWebId;
			this.FeedSource = pFeedSource;
			this.Newest = pNewest;
			this.YammerSwitchOn = pYammerSwitchOn;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00074BF3 File Offset: 0x00072DF3
		internal SPSocialGetFeed()
		{
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x00074BFC File Offset: 0x00072DFC
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "MBEntityType", this.MBEntityType },
					{ "SiteId", this.SiteId },
					{ "WebId", this.WebId },
					{ "FeedSource", this.FeedSource },
					{ "Newest", this.Newest },
					{ "YammerSwitchOn", this.YammerSwitchOn }
				};
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00074C76 File Offset: 0x00072E76
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SPSocialGetFeed", this.PropertyDictionary);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00074C88 File Offset: 0x00072E88
		public static void WriteLog(string pMBEntityType, string pSiteId, string pWebId, string pFeedSource, string pNewest, string pYammerSwitchOn)
		{
			SPSimpleUsageEventLog.WriteLog("SPSocialGetFeed", new Dictionary<string, object>
			{
				{ "MBEntityType", pMBEntityType },
				{ "SiteId", pSiteId },
				{ "WebId", pWebId },
				{ "FeedSource", pFeedSource },
				{ "Newest", pNewest },
				{ "YammerSwitchOn", pYammerSwitchOn }
			});
		}

		// Token: 0x040000DD RID: 221
		internal string MBEntityType;

		// Token: 0x040000DE RID: 222
		internal string SiteId;

		// Token: 0x040000DF RID: 223
		internal string WebId;

		// Token: 0x040000E0 RID: 224
		internal string FeedSource;

		// Token: 0x040000E1 RID: 225
		internal string Newest;

		// Token: 0x040000E2 RID: 226
		internal string YammerSwitchOn;
	}
}
