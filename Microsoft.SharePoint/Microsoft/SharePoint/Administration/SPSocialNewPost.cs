using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200003A RID: 58
	public class SPSocialNewPost : SPSimpleUsageEvent
	{
		// Token: 0x060002D7 RID: 727 RVA: 0x00074CF0 File Offset: 0x00072EF0
		public SPSocialNewPost(string pMBEntityType, string pSiteId, string pWebId, string pPostType, int pLength, int pMentions, int pTags, int pLinks, int pAttachments, string pRootPostId, string pYammerSwitchOn)
		{
			this.MBEntityType = pMBEntityType;
			this.SiteId = pSiteId;
			this.WebId = pWebId;
			this.PostType = pPostType;
			this.Length = pLength;
			this.Mentions = pMentions;
			this.Tags = pTags;
			this.Links = pLinks;
			this.Attachments = pAttachments;
			this.RootPostId = pRootPostId;
			this.YammerSwitchOn = pYammerSwitchOn;
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00074D58 File Offset: 0x00072F58
		internal SPSocialNewPost()
		{
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x00074D60 File Offset: 0x00072F60
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "MBEntityType", this.MBEntityType },
					{ "SiteId", this.SiteId },
					{ "WebId", this.WebId },
					{ "PostType", this.PostType },
					{ "Length", this.Length },
					{ "Mentions", this.Mentions },
					{ "Tags", this.Tags },
					{ "Links", this.Links },
					{ "Attachments", this.Attachments },
					{ "RootPostId", this.RootPostId },
					{ "YammerSwitchOn", this.YammerSwitchOn }
				};
			}
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00074E48 File Offset: 0x00073048
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SPSocialNewPost", this.PropertyDictionary);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00074E5C File Offset: 0x0007305C
		public static void WriteLog(string pMBEntityType, string pSiteId, string pWebId, string pPostType, int pLength, int pMentions, int pTags, int pLinks, int pAttachments, string pRootPostId, string pYammerSwitchOn)
		{
			SPSimpleUsageEventLog.WriteLog("SPSocialNewPost", new Dictionary<string, object>
			{
				{ "MBEntityType", pMBEntityType },
				{ "SiteId", pSiteId },
				{ "WebId", pWebId },
				{ "PostType", pPostType },
				{ "Length", pLength },
				{ "Mentions", pMentions },
				{ "Tags", pTags },
				{ "Links", pLinks },
				{ "Attachments", pAttachments },
				{ "RootPostId", pRootPostId },
				{ "YammerSwitchOn", pYammerSwitchOn }
			});
		}

		// Token: 0x040000E3 RID: 227
		internal string MBEntityType;

		// Token: 0x040000E4 RID: 228
		internal string SiteId;

		// Token: 0x040000E5 RID: 229
		internal string WebId;

		// Token: 0x040000E6 RID: 230
		internal string PostType;

		// Token: 0x040000E7 RID: 231
		internal int Length;

		// Token: 0x040000E8 RID: 232
		internal int Mentions;

		// Token: 0x040000E9 RID: 233
		internal int Tags;

		// Token: 0x040000EA RID: 234
		internal int Links;

		// Token: 0x040000EB RID: 235
		internal int Attachments;

		// Token: 0x040000EC RID: 236
		internal string RootPostId;

		// Token: 0x040000ED RID: 237
		internal string YammerSwitchOn;
	}
}
