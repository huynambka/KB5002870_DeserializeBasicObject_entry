using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000051 RID: 81
	internal class ProjectFilterDalPerformanceLog : SPSimpleUsageEvent
	{
		// Token: 0x0600034A RID: 842 RVA: 0x00076A3C File Offset: 0x00074C3C
		public ProjectFilterDalPerformanceLog(Guid pCorrelationId, Guid pSiteId, string pSiteUrl, Guid pViewUid, string pDataSetName, string pTableName, int pFieldsQueriedCount, int pServerSideFiltersCount, int pLocalCFServerSideFiltersCount, int pEnterpriseCFServerSideFiltersCount, int pLocalCFsUsedCount, int pEnterpriseCFsUsedCount, DateTime pSQLQueryStart, DateTime pSQLQueryEnd, bool pSQLQueryFailed)
		{
			this.CorrelationId = pCorrelationId;
			this.SiteId = pSiteId;
			this.SiteUrl = pSiteUrl;
			this.ViewUid = pViewUid;
			this.DataSetName = pDataSetName;
			this.TableName = pTableName;
			this.FieldsQueriedCount = pFieldsQueriedCount;
			this.ServerSideFiltersCount = pServerSideFiltersCount;
			this.LocalCFServerSideFiltersCount = pLocalCFServerSideFiltersCount;
			this.EnterpriseCFServerSideFiltersCount = pEnterpriseCFServerSideFiltersCount;
			this.LocalCFsUsedCount = pLocalCFsUsedCount;
			this.EnterpriseCFsUsedCount = pEnterpriseCFsUsedCount;
			this.SQLQueryStart = pSQLQueryStart;
			this.SQLQueryEnd = pSQLQueryEnd;
			this.SQLQueryFailed = pSQLQueryFailed;
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00076AC4 File Offset: 0x00074CC4
		internal ProjectFilterDalPerformanceLog()
		{
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00076ACC File Offset: 0x00074CCC
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "CorrelationId", this.CorrelationId },
					{ "SiteId", this.SiteId },
					{ "SiteUrl", this.SiteUrl },
					{ "ViewUid", this.ViewUid },
					{ "DataSetName", this.DataSetName },
					{ "TableName", this.TableName },
					{ "FieldsQueriedCount", this.FieldsQueriedCount },
					{ "ServerSideFiltersCount", this.ServerSideFiltersCount },
					{ "LocalCFServerSideFiltersCount", this.LocalCFServerSideFiltersCount },
					{ "EnterpriseCFServerSideFiltersCount", this.EnterpriseCFServerSideFiltersCount },
					{ "LocalCFsUsedCount", this.LocalCFsUsedCount },
					{ "EnterpriseCFsUsedCount", this.EnterpriseCFsUsedCount },
					{ "SQLQueryStart", this.SQLQueryStart },
					{ "SQLQueryEnd", this.SQLQueryEnd },
					{ "SQLQueryFailed", this.SQLQueryFailed }
				};
			}
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00076C1B File Offset: 0x00074E1B
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ProjectFilterDalPerformanceLog", this.PropertyDictionary);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00076C30 File Offset: 0x00074E30
		public static void WriteLog(Guid pCorrelationId, Guid pSiteId, string pSiteUrl, Guid pViewUid, string pDataSetName, string pTableName, int pFieldsQueriedCount, int pServerSideFiltersCount, int pLocalCFServerSideFiltersCount, int pEnterpriseCFServerSideFiltersCount, int pLocalCFsUsedCount, int pEnterpriseCFsUsedCount, DateTime pSQLQueryStart, DateTime pSQLQueryEnd, bool pSQLQueryFailed)
		{
			SPSimpleUsageEventLog.WriteLog("ProjectFilterDalPerformanceLog", new Dictionary<string, object>
			{
				{ "CorrelationId", pCorrelationId },
				{ "SiteId", pSiteId },
				{ "SiteUrl", pSiteUrl },
				{ "ViewUid", pViewUid },
				{ "DataSetName", pDataSetName },
				{ "TableName", pTableName },
				{ "FieldsQueriedCount", pFieldsQueriedCount },
				{ "ServerSideFiltersCount", pServerSideFiltersCount },
				{ "LocalCFServerSideFiltersCount", pLocalCFServerSideFiltersCount },
				{ "EnterpriseCFServerSideFiltersCount", pEnterpriseCFServerSideFiltersCount },
				{ "LocalCFsUsedCount", pLocalCFsUsedCount },
				{ "EnterpriseCFsUsedCount", pEnterpriseCFsUsedCount },
				{ "SQLQueryStart", pSQLQueryStart },
				{ "SQLQueryEnd", pSQLQueryEnd },
				{ "SQLQueryFailed", pSQLQueryFailed }
			});
		}

		// Token: 0x04000169 RID: 361
		internal Guid CorrelationId;

		// Token: 0x0400016A RID: 362
		internal Guid SiteId;

		// Token: 0x0400016B RID: 363
		internal string SiteUrl;

		// Token: 0x0400016C RID: 364
		internal Guid ViewUid;

		// Token: 0x0400016D RID: 365
		internal string DataSetName;

		// Token: 0x0400016E RID: 366
		internal string TableName;

		// Token: 0x0400016F RID: 367
		internal int FieldsQueriedCount;

		// Token: 0x04000170 RID: 368
		internal int ServerSideFiltersCount;

		// Token: 0x04000171 RID: 369
		internal int LocalCFServerSideFiltersCount;

		// Token: 0x04000172 RID: 370
		internal int EnterpriseCFServerSideFiltersCount;

		// Token: 0x04000173 RID: 371
		internal int LocalCFsUsedCount;

		// Token: 0x04000174 RID: 372
		internal int EnterpriseCFsUsedCount;

		// Token: 0x04000175 RID: 373
		internal DateTime SQLQueryStart;

		// Token: 0x04000176 RID: 374
		internal DateTime SQLQueryEnd;

		// Token: 0x04000177 RID: 375
		internal bool SQLQueryFailed;
	}
}
