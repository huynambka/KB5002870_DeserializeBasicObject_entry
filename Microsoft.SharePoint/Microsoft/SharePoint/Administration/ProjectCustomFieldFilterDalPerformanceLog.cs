using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000052 RID: 82
	internal class ProjectCustomFieldFilterDalPerformanceLog : SPSimpleUsageEvent
	{
		// Token: 0x0600034F RID: 847 RVA: 0x00076D4C File Offset: 0x00074F4C
		public ProjectCustomFieldFilterDalPerformanceLog(Guid pCorrelationId, Guid pSiteId, string pSiteUrl, int pLocalCFsDisplayedCount, int pEnterpriseCFSDisplayedCount, DateTime pCFSQLQueryStart, DateTime pCFSQLQueryEnd, bool pCFSQLQueryFailed)
		{
			this.CorrelationId = pCorrelationId;
			this.SiteId = pSiteId;
			this.SiteUrl = pSiteUrl;
			this.LocalCFsDisplayedCount = pLocalCFsDisplayedCount;
			this.EnterpriseCFSDisplayedCount = pEnterpriseCFSDisplayedCount;
			this.CFSQLQueryStart = pCFSQLQueryStart;
			this.CFSQLQueryEnd = pCFSQLQueryEnd;
			this.CFSQLQueryFailed = pCFSQLQueryFailed;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00076D9C File Offset: 0x00074F9C
		internal ProjectCustomFieldFilterDalPerformanceLog()
		{
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000351 RID: 849 RVA: 0x00076DA4 File Offset: 0x00074FA4
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "CorrelationId", this.CorrelationId },
					{ "SiteId", this.SiteId },
					{ "SiteUrl", this.SiteUrl },
					{ "LocalCFsDisplayedCount", this.LocalCFsDisplayedCount },
					{ "EnterpriseCFSDisplayedCount", this.EnterpriseCFSDisplayedCount },
					{ "CFSQLQueryStart", this.CFSQLQueryStart },
					{ "CFSQLQueryEnd", this.CFSQLQueryEnd },
					{ "CFSQLQueryFailed", this.CFSQLQueryFailed }
				};
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00076E63 File Offset: 0x00075063
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ProjectCustomFieldFilterDalPerformanceLog", this.PropertyDictionary);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00076E78 File Offset: 0x00075078
		public static void WriteLog(Guid pCorrelationId, Guid pSiteId, string pSiteUrl, int pLocalCFsDisplayedCount, int pEnterpriseCFSDisplayedCount, DateTime pCFSQLQueryStart, DateTime pCFSQLQueryEnd, bool pCFSQLQueryFailed)
		{
			SPSimpleUsageEventLog.WriteLog("ProjectCustomFieldFilterDalPerformanceLog", new Dictionary<string, object>
			{
				{ "CorrelationId", pCorrelationId },
				{ "SiteId", pSiteId },
				{ "SiteUrl", pSiteUrl },
				{ "LocalCFsDisplayedCount", pLocalCFsDisplayedCount },
				{ "EnterpriseCFSDisplayedCount", pEnterpriseCFSDisplayedCount },
				{ "CFSQLQueryStart", pCFSQLQueryStart },
				{ "CFSQLQueryEnd", pCFSQLQueryEnd },
				{ "CFSQLQueryFailed", pCFSQLQueryFailed }
			});
		}

		// Token: 0x04000178 RID: 376
		internal Guid CorrelationId;

		// Token: 0x04000179 RID: 377
		internal Guid SiteId;

		// Token: 0x0400017A RID: 378
		internal string SiteUrl;

		// Token: 0x0400017B RID: 379
		internal int LocalCFsDisplayedCount;

		// Token: 0x0400017C RID: 380
		internal int EnterpriseCFSDisplayedCount;

		// Token: 0x0400017D RID: 381
		internal DateTime CFSQLQueryStart;

		// Token: 0x0400017E RID: 382
		internal DateTime CFSQLQueryEnd;

		// Token: 0x0400017F RID: 383
		internal bool CFSQLQueryFailed;
	}
}
