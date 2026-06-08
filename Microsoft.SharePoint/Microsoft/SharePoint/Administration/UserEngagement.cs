using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000038 RID: 56
	public class UserEngagement : SPSimpleUsageEvent
	{
		// Token: 0x060002CD RID: 717 RVA: 0x0007493C File Offset: 0x00072B3C
		public UserEngagement(string pEngagementName, string pUserAgent, string pProperties, string pUserKey, Guid pEngagementId, string pLogType, long pDuration, string pSource, string pClientLanguage, string pServerLanguage, string pSiteId, string pWebId, string pListId, string pGroupId)
		{
			this.EngagementName = pEngagementName;
			this.UserAgent = pUserAgent;
			this.Properties = pProperties;
			this.UserKey = pUserKey;
			this.EngagementId = pEngagementId;
			this.LogType = pLogType;
			this.Duration = pDuration;
			this.Source = pSource;
			this.ClientLanguage = pClientLanguage;
			this.ServerLanguage = pServerLanguage;
			this.SiteId = pSiteId;
			this.WebId = pWebId;
			this.ListId = pListId;
			this.GroupId = pGroupId;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x000749BC File Offset: 0x00072BBC
		internal UserEngagement()
		{
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060002CF RID: 719 RVA: 0x000749C4 File Offset: 0x00072BC4
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "EngagementName", this.EngagementName },
					{ "UserAgent", this.UserAgent },
					{ "Properties", this.Properties },
					{ "UserKey", this.UserKey },
					{ "EngagementId", this.EngagementId },
					{ "LogType", this.LogType },
					{ "Duration", this.Duration },
					{ "Source", this.Source },
					{ "ClientLanguage", this.ClientLanguage },
					{ "ServerLanguage", this.ServerLanguage },
					{ "SiteId", this.SiteId },
					{ "WebId", this.WebId },
					{ "ListId", this.ListId },
					{ "GroupId", this.GroupId }
				};
			}
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00074AD0 File Offset: 0x00072CD0
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("UserEngagement", this.PropertyDictionary);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00074AE4 File Offset: 0x00072CE4
		public static void WriteLog(string pEngagementName, string pUserAgent, string pProperties, string pUserKey, Guid pEngagementId, string pLogType, long pDuration, string pSource, string pClientLanguage, string pServerLanguage, string pSiteId, string pWebId, string pListId, string pGroupId)
		{
			SPSimpleUsageEventLog.WriteLog("UserEngagement", new Dictionary<string, object>
			{
				{ "EngagementName", pEngagementName },
				{ "UserAgent", pUserAgent },
				{ "Properties", pProperties },
				{ "UserKey", pUserKey },
				{ "EngagementId", pEngagementId },
				{ "LogType", pLogType },
				{ "Duration", pDuration },
				{ "Source", pSource },
				{ "ClientLanguage", pClientLanguage },
				{ "ServerLanguage", pServerLanguage },
				{ "SiteId", pSiteId },
				{ "WebId", pWebId },
				{ "ListId", pListId },
				{ "GroupId", pGroupId }
			});
		}

		// Token: 0x040000CF RID: 207
		internal string EngagementName;

		// Token: 0x040000D0 RID: 208
		internal string UserAgent;

		// Token: 0x040000D1 RID: 209
		internal string Properties;

		// Token: 0x040000D2 RID: 210
		internal string UserKey;

		// Token: 0x040000D3 RID: 211
		internal Guid EngagementId;

		// Token: 0x040000D4 RID: 212
		internal string LogType;

		// Token: 0x040000D5 RID: 213
		internal long Duration;

		// Token: 0x040000D6 RID: 214
		internal string Source;

		// Token: 0x040000D7 RID: 215
		internal string ClientLanguage;

		// Token: 0x040000D8 RID: 216
		internal string ServerLanguage;

		// Token: 0x040000D9 RID: 217
		internal string SiteId;

		// Token: 0x040000DA RID: 218
		internal string WebId;

		// Token: 0x040000DB RID: 219
		internal string ListId;

		// Token: 0x040000DC RID: 220
		internal string GroupId;
	}
}
