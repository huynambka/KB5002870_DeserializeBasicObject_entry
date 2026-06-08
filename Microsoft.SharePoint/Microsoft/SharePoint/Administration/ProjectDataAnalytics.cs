using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200004B RID: 75
	public class ProjectDataAnalytics : SPSimpleUsageEvent
	{
		// Token: 0x0600032C RID: 812 RVA: 0x00075E08 File Offset: 0x00074008
		public ProjectDataAnalytics(string pDbName, string pDbServerName, Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, string pEntityType, string pCategory, string pCategoryName, string pName, int pValue)
		{
			this.DbName = pDbName;
			this.DbServerName = pDbServerName;
			this.SiteId = pSiteId;
			this.SiteUrl = pSiteUrl;
			this.SiteSubscriptionId2 = pSiteSubscriptionId2;
			this.EntityType = pEntityType;
			this.Category = pCategory;
			this.CategoryName = pCategoryName;
			this.Name = pName;
			this.Value = pValue;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00075E68 File Offset: 0x00074068
		internal ProjectDataAnalytics()
		{
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00075E70 File Offset: 0x00074070
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "DbName", this.DbName },
					{ "DbServerName", this.DbServerName },
					{ "SiteId", this.SiteId },
					{ "SiteUrl", this.SiteUrl },
					{ "SiteSubscriptionId2", this.SiteSubscriptionId2 },
					{ "EntityType", this.EntityType },
					{ "Category", this.Category },
					{ "CategoryName", this.CategoryName },
					{ "Name", this.Name },
					{ "Value", this.Value }
				};
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00075F3D File Offset: 0x0007413D
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ProjectDataAnalytics", this.PropertyDictionary);
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00075F50 File Offset: 0x00074150
		public static void WriteLog(string pDbName, string pDbServerName, Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, string pEntityType, string pCategory, string pCategoryName, string pName, int pValue)
		{
			SPSimpleUsageEventLog.WriteLog("ProjectDataAnalytics", new Dictionary<string, object>
			{
				{ "DbName", pDbName },
				{ "DbServerName", pDbServerName },
				{ "SiteId", pSiteId },
				{ "SiteUrl", pSiteUrl },
				{ "SiteSubscriptionId2", pSiteSubscriptionId2 },
				{ "EntityType", pEntityType },
				{ "Category", pCategory },
				{ "CategoryName", pCategoryName },
				{ "Name", pName },
				{ "Value", pValue }
			});
		}

		// Token: 0x0400012D RID: 301
		internal string DbName;

		// Token: 0x0400012E RID: 302
		internal string DbServerName;

		// Token: 0x0400012F RID: 303
		internal Guid SiteId;

		// Token: 0x04000130 RID: 304
		internal string SiteUrl;

		// Token: 0x04000131 RID: 305
		internal Guid SiteSubscriptionId2;

		// Token: 0x04000132 RID: 306
		internal string EntityType;

		// Token: 0x04000133 RID: 307
		internal string Category;

		// Token: 0x04000134 RID: 308
		internal string CategoryName;

		// Token: 0x04000135 RID: 309
		internal string Name;

		// Token: 0x04000136 RID: 310
		internal int Value;
	}
}
