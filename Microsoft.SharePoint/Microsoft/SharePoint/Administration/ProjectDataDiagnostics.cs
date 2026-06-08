using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200004F RID: 79
	public class ProjectDataDiagnostics : SPSimpleUsageEvent
	{
		// Token: 0x06000340 RID: 832 RVA: 0x00076658 File Offset: 0x00074858
		public ProjectDataDiagnostics(string pDbName, string pDbServerName, Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, string pEntityType, string pTestName, string pTestResult, int pTestValue)
		{
			this.DbName = pDbName;
			this.DbServerName = pDbServerName;
			this.SiteId = pSiteId;
			this.SiteUrl = pSiteUrl;
			this.SiteSubscriptionId2 = pSiteSubscriptionId2;
			this.EntityType = pEntityType;
			this.TestName = pTestName;
			this.TestResult = pTestResult;
			this.TestValue = pTestValue;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x000766B0 File Offset: 0x000748B0
		internal ProjectDataDiagnostics()
		{
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000342 RID: 834 RVA: 0x000766B8 File Offset: 0x000748B8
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
					{ "TestName", this.TestName },
					{ "TestResult", this.TestResult },
					{ "TestValue", this.TestValue }
				};
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00076774 File Offset: 0x00074974
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ProjectDataDiagnostics", this.PropertyDictionary);
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00076788 File Offset: 0x00074988
		public static void WriteLog(string pDbName, string pDbServerName, Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, string pEntityType, string pTestName, string pTestResult, int pTestValue)
		{
			SPSimpleUsageEventLog.WriteLog("ProjectDataDiagnostics", new Dictionary<string, object>
			{
				{ "DbName", pDbName },
				{ "DbServerName", pDbServerName },
				{ "SiteId", pSiteId },
				{ "SiteUrl", pSiteUrl },
				{ "SiteSubscriptionId2", pSiteSubscriptionId2 },
				{ "EntityType", pEntityType },
				{ "TestName", pTestName },
				{ "TestResult", pTestResult },
				{ "TestValue", pTestValue }
			});
		}

		// Token: 0x04000156 RID: 342
		internal string DbName;

		// Token: 0x04000157 RID: 343
		internal string DbServerName;

		// Token: 0x04000158 RID: 344
		internal Guid SiteId;

		// Token: 0x04000159 RID: 345
		internal string SiteUrl;

		// Token: 0x0400015A RID: 346
		internal Guid SiteSubscriptionId2;

		// Token: 0x0400015B RID: 347
		internal string EntityType;

		// Token: 0x0400015C RID: 348
		internal string TestName;

		// Token: 0x0400015D RID: 349
		internal string TestResult;

		// Token: 0x0400015E RID: 350
		internal int TestValue;
	}
}
