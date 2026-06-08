using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000093 RID: 147
	public class DelveEmbedClickLog : SPSimpleUsageEvent
	{
		// Token: 0x06000494 RID: 1172 RVA: 0x0007E7AB File Offset: 0x0007C9AB
		public DelveEmbedClickLog(Guid pDelveEmbedId, string pTargetUrl, string pLinkType, bool pRedirected)
		{
			this.DelveEmbedId = pDelveEmbedId;
			this.TargetUrl = pTargetUrl;
			this.LinkType = pLinkType;
			this.Redirected = pRedirected;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0007E7D0 File Offset: 0x0007C9D0
		internal DelveEmbedClickLog()
		{
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x0007E7D8 File Offset: 0x0007C9D8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "DelveEmbedId", this.DelveEmbedId },
					{ "TargetUrl", this.TargetUrl },
					{ "LinkType", this.LinkType },
					{ "Redirected", this.Redirected }
				};
			}
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0007E83A File Offset: 0x0007CA3A
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("DelveEmbedClickLog", this.PropertyDictionary);
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0007E84C File Offset: 0x0007CA4C
		public static void WriteLog(Guid pDelveEmbedId, string pTargetUrl, string pLinkType, bool pRedirected)
		{
			SPSimpleUsageEventLog.WriteLog("DelveEmbedClickLog", new Dictionary<string, object>
			{
				{ "DelveEmbedId", pDelveEmbedId },
				{ "TargetUrl", pTargetUrl },
				{ "LinkType", pLinkType },
				{ "Redirected", pRedirected }
			});
		}

		// Token: 0x040003C3 RID: 963
		internal Guid DelveEmbedId;

		// Token: 0x040003C4 RID: 964
		internal string TargetUrl;

		// Token: 0x040003C5 RID: 965
		internal string LinkType;

		// Token: 0x040003C6 RID: 966
		internal bool Redirected;
	}
}
