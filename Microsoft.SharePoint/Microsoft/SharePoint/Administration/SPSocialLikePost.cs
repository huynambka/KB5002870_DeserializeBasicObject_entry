using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200003B RID: 59
	public class SPSocialLikePost : SPSimpleUsageEvent
	{
		// Token: 0x060002DC RID: 732 RVA: 0x00074F1E File Offset: 0x0007311E
		public SPSocialLikePost(string pMBEntityType, string pSiteId, string pWebId, string pLikeOp, string pTargetedPost, int pLikers, string pYammerSwitchOn)
		{
			this.MBEntityType = pMBEntityType;
			this.SiteId = pSiteId;
			this.WebId = pWebId;
			this.LikeOp = pLikeOp;
			this.TargetedPost = pTargetedPost;
			this.Likers = pLikers;
			this.YammerSwitchOn = pYammerSwitchOn;
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00074F5B File Offset: 0x0007315B
		internal SPSocialLikePost()
		{
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060002DE RID: 734 RVA: 0x00074F64 File Offset: 0x00073164
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "MBEntityType", this.MBEntityType },
					{ "SiteId", this.SiteId },
					{ "WebId", this.WebId },
					{ "LikeOp", this.LikeOp },
					{ "TargetedPost", this.TargetedPost },
					{ "Likers", this.Likers },
					{ "YammerSwitchOn", this.YammerSwitchOn }
				};
			}
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00074FF4 File Offset: 0x000731F4
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SPSocialLikePost", this.PropertyDictionary);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00075008 File Offset: 0x00073208
		public static void WriteLog(string pMBEntityType, string pSiteId, string pWebId, string pLikeOp, string pTargetedPost, int pLikers, string pYammerSwitchOn)
		{
			SPSimpleUsageEventLog.WriteLog("SPSocialLikePost", new Dictionary<string, object>
			{
				{ "MBEntityType", pMBEntityType },
				{ "SiteId", pSiteId },
				{ "WebId", pWebId },
				{ "LikeOp", pLikeOp },
				{ "TargetedPost", pTargetedPost },
				{ "Likers", pLikers },
				{ "YammerSwitchOn", pYammerSwitchOn }
			});
		}

		// Token: 0x040000EE RID: 238
		internal string MBEntityType;

		// Token: 0x040000EF RID: 239
		internal string SiteId;

		// Token: 0x040000F0 RID: 240
		internal string WebId;

		// Token: 0x040000F1 RID: 241
		internal string LikeOp;

		// Token: 0x040000F2 RID: 242
		internal string TargetedPost;

		// Token: 0x040000F3 RID: 243
		internal int Likers;

		// Token: 0x040000F4 RID: 244
		internal string YammerSwitchOn;
	}
}
