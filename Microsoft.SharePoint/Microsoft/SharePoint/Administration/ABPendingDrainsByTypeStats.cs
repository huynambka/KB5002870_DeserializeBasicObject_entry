using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020000AF RID: 175
	internal class ABPendingDrainsByTypeStats : SPSimpleUsageEvent
	{
		// Token: 0x06000520 RID: 1312 RVA: 0x000828B8 File Offset: 0x00080AB8
		public ABPendingDrainsByTypeStats(string pDBName, string pClassification, int pBlobCount, long pBlobSize, int pDeadBlobCount, long pDeadBlobSize, bool pIsAzure, int pSizeReservedMB, int pSizeUsedMB, int pDeletedSiteCount, int pSiteCount, int pUsedPagesMB, DateTime pOldestDeletedBlob, DateTime pOldestDeadBlob, long pEventCacheRowCount, string pSqlServerName, string pAzureEdition, string pAzureServiceObjective, string pAzureElasticPoolName, int pAzureElasticPoolDTUs, int pAzureDBMaxDTUs, int pAzureAuditEnabled, int pTotalPagesMB)
		{
			this.DBName = pDBName;
			this.Classification = pClassification;
			this.BlobCount = pBlobCount;
			this.BlobSize = pBlobSize;
			this.DeadBlobCount = pDeadBlobCount;
			this.DeadBlobSize = pDeadBlobSize;
			this.IsAzure = pIsAzure;
			this.SizeReservedMB = pSizeReservedMB;
			this.SizeUsedMB = pSizeUsedMB;
			this.DeletedSiteCount = pDeletedSiteCount;
			this.SiteCount = pSiteCount;
			this.UsedPagesMB = pUsedPagesMB;
			this.OldestDeletedBlob = pOldestDeletedBlob;
			this.OldestDeadBlob = pOldestDeadBlob;
			this.EventCacheRowCount = pEventCacheRowCount;
			this.SqlServerName = pSqlServerName;
			this.AzureEdition = pAzureEdition;
			this.AzureServiceObjective = pAzureServiceObjective;
			this.AzureElasticPoolName = pAzureElasticPoolName;
			this.AzureElasticPoolDTUs = pAzureElasticPoolDTUs;
			this.AzureDBMaxDTUs = pAzureDBMaxDTUs;
			this.AzureAuditEnabled = pAzureAuditEnabled;
			this.TotalPagesMB = pTotalPagesMB;
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00082980 File Offset: 0x00080B80
		internal ABPendingDrainsByTypeStats()
		{
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x00082988 File Offset: 0x00080B88
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "DBName", this.DBName },
					{ "Classification", this.Classification },
					{ "BlobCount", this.BlobCount },
					{ "BlobSize", this.BlobSize },
					{ "DeadBlobCount", this.DeadBlobCount },
					{ "DeadBlobSize", this.DeadBlobSize },
					{ "IsAzure", this.IsAzure },
					{ "SizeReservedMB", this.SizeReservedMB },
					{ "SizeUsedMB", this.SizeUsedMB },
					{ "DeletedSiteCount", this.DeletedSiteCount },
					{ "SiteCount", this.SiteCount },
					{ "UsedPagesMB", this.UsedPagesMB },
					{ "OldestDeletedBlob", this.OldestDeletedBlob },
					{ "OldestDeadBlob", this.OldestDeadBlob },
					{ "EventCacheRowCount", this.EventCacheRowCount },
					{ "SqlServerName", this.SqlServerName },
					{ "AzureEdition", this.AzureEdition },
					{ "AzureServiceObjective", this.AzureServiceObjective },
					{ "AzureElasticPoolName", this.AzureElasticPoolName },
					{ "AzureElasticPoolDTUs", this.AzureElasticPoolDTUs },
					{ "AzureDBMaxDTUs", this.AzureDBMaxDTUs },
					{ "AzureAuditEnabled", this.AzureAuditEnabled },
					{ "TotalPagesMB", this.TotalPagesMB }
				};
			}
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00082B78 File Offset: 0x00080D78
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ABPendingDrainsByTypeStats", this.PropertyDictionary);
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00082B8C File Offset: 0x00080D8C
		public static void WriteLog(string pDBName, string pClassification, int pBlobCount, long pBlobSize, int pDeadBlobCount, long pDeadBlobSize, bool pIsAzure, int pSizeReservedMB, int pSizeUsedMB, int pDeletedSiteCount, int pSiteCount, int pUsedPagesMB, DateTime pOldestDeletedBlob, DateTime pOldestDeadBlob, long pEventCacheRowCount, string pSqlServerName, string pAzureEdition, string pAzureServiceObjective, string pAzureElasticPoolName, int pAzureElasticPoolDTUs, int pAzureDBMaxDTUs, int pAzureAuditEnabled, int pTotalPagesMB)
		{
			SPSimpleUsageEventLog.WriteLog("ABPendingDrainsByTypeStats", new Dictionary<string, object>
			{
				{ "DBName", pDBName },
				{ "Classification", pClassification },
				{ "BlobCount", pBlobCount },
				{ "BlobSize", pBlobSize },
				{ "DeadBlobCount", pDeadBlobCount },
				{ "DeadBlobSize", pDeadBlobSize },
				{ "IsAzure", pIsAzure },
				{ "SizeReservedMB", pSizeReservedMB },
				{ "SizeUsedMB", pSizeUsedMB },
				{ "DeletedSiteCount", pDeletedSiteCount },
				{ "SiteCount", pSiteCount },
				{ "UsedPagesMB", pUsedPagesMB },
				{ "OldestDeletedBlob", pOldestDeletedBlob },
				{ "OldestDeadBlob", pOldestDeadBlob },
				{ "EventCacheRowCount", pEventCacheRowCount },
				{ "SqlServerName", pSqlServerName },
				{ "AzureEdition", pAzureEdition },
				{ "AzureServiceObjective", pAzureServiceObjective },
				{ "AzureElasticPoolName", pAzureElasticPoolName },
				{ "AzureElasticPoolDTUs", pAzureElasticPoolDTUs },
				{ "AzureDBMaxDTUs", pAzureDBMaxDTUs },
				{ "AzureAuditEnabled", pAzureAuditEnabled },
				{ "TotalPagesMB", pTotalPagesMB }
			});
		}

		// Token: 0x040004FF RID: 1279
		internal string DBName;

		// Token: 0x04000500 RID: 1280
		internal string Classification;

		// Token: 0x04000501 RID: 1281
		internal int BlobCount;

		// Token: 0x04000502 RID: 1282
		internal long BlobSize;

		// Token: 0x04000503 RID: 1283
		internal int DeadBlobCount;

		// Token: 0x04000504 RID: 1284
		internal long DeadBlobSize;

		// Token: 0x04000505 RID: 1285
		internal bool IsAzure;

		// Token: 0x04000506 RID: 1286
		internal int SizeReservedMB;

		// Token: 0x04000507 RID: 1287
		internal int SizeUsedMB;

		// Token: 0x04000508 RID: 1288
		internal int DeletedSiteCount;

		// Token: 0x04000509 RID: 1289
		internal int SiteCount;

		// Token: 0x0400050A RID: 1290
		internal int UsedPagesMB;

		// Token: 0x0400050B RID: 1291
		internal DateTime OldestDeletedBlob;

		// Token: 0x0400050C RID: 1292
		internal DateTime OldestDeadBlob;

		// Token: 0x0400050D RID: 1293
		internal long EventCacheRowCount;

		// Token: 0x0400050E RID: 1294
		internal string SqlServerName;

		// Token: 0x0400050F RID: 1295
		internal string AzureEdition;

		// Token: 0x04000510 RID: 1296
		internal string AzureServiceObjective;

		// Token: 0x04000511 RID: 1297
		internal string AzureElasticPoolName;

		// Token: 0x04000512 RID: 1298
		internal int AzureElasticPoolDTUs;

		// Token: 0x04000513 RID: 1299
		internal int AzureDBMaxDTUs;

		// Token: 0x04000514 RID: 1300
		internal int AzureAuditEnabled;

		// Token: 0x04000515 RID: 1301
		internal int TotalPagesMB;
	}
}
