using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020000AC RID: 172
	internal class SqlServerQueryStats : SPSimpleUsageEvent
	{
		// Token: 0x06000511 RID: 1297 RVA: 0x00081D28 File Offset: 0x0007FF28
		public SqlServerQueryStats(string pSqlServerName, string pDatabaseName, int pIsSqlAzure, int pIsReadOnlyIntent, string pSprocName, string pQueryName, string pSqlHandle, int pStartOffset, int pEndOffset, string pQueryHash, string pQueryPlanHash, long pPlanGenerationNum, DateTime pCreationTime, DateTime pLastExecutionTime, int pTimezoneOffsetSeconds, long pExecutionCount, long pTotalWorkerTime, long pLastWorkerTime, long pMaxWorkerTime, long pTotalPhysicalReads, long pLastPhysicalReads, long pMaxPhysicalReads, long pTotalLogicalWrites, long pLastLogicalWrites, long pMaxLogicalWrites, long pTotalLogicalReads, long pLastLogicalReads, long pMaxLogicalReads, long pTotalElapsedTime, long pLastElapsedTIme, long pMaxElapsedTIme, long pTotalRows, long pLastRows, long pMaxRows, string pUnhashedQueryText)
		{
			this.SqlServerName = pSqlServerName;
			this.DatabaseName = pDatabaseName;
			this.IsSqlAzure = pIsSqlAzure;
			this.IsReadOnlyIntent = pIsReadOnlyIntent;
			this.SprocName = pSprocName;
			this.QueryName = pQueryName;
			this.SqlHandle = pSqlHandle;
			this.StartOffset = pStartOffset;
			this.EndOffset = pEndOffset;
			this.QueryHash = pQueryHash;
			this.QueryPlanHash = pQueryPlanHash;
			this.PlanGenerationNum = pPlanGenerationNum;
			this.CreationTime = pCreationTime;
			this.LastExecutionTime = pLastExecutionTime;
			this.TimezoneOffsetSeconds = pTimezoneOffsetSeconds;
			this.ExecutionCount = pExecutionCount;
			this.TotalWorkerTime = pTotalWorkerTime;
			this.LastWorkerTime = pLastWorkerTime;
			this.MaxWorkerTime = pMaxWorkerTime;
			this.TotalPhysicalReads = pTotalPhysicalReads;
			this.LastPhysicalReads = pLastPhysicalReads;
			this.MaxPhysicalReads = pMaxPhysicalReads;
			this.TotalLogicalWrites = pTotalLogicalWrites;
			this.LastLogicalWrites = pLastLogicalWrites;
			this.MaxLogicalWrites = pMaxLogicalWrites;
			this.TotalLogicalReads = pTotalLogicalReads;
			this.LastLogicalReads = pLastLogicalReads;
			this.MaxLogicalReads = pMaxLogicalReads;
			this.TotalElapsedTime = pTotalElapsedTime;
			this.LastElapsedTIme = pLastElapsedTIme;
			this.MaxElapsedTIme = pMaxElapsedTIme;
			this.TotalRows = pTotalRows;
			this.LastRows = pLastRows;
			this.MaxRows = pMaxRows;
			this.UnhashedQueryText = pUnhashedQueryText;
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00081E50 File Offset: 0x00080050
		internal SqlServerQueryStats()
		{
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x00081E58 File Offset: 0x00080058
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "SqlServerName", this.SqlServerName },
					{ "DatabaseName", this.DatabaseName },
					{ "IsSqlAzure", this.IsSqlAzure },
					{ "IsReadOnlyIntent", this.IsReadOnlyIntent },
					{ "SprocName", this.SprocName },
					{ "QueryName", this.QueryName },
					{ "SqlHandle", this.SqlHandle },
					{ "StartOffset", this.StartOffset },
					{ "EndOffset", this.EndOffset },
					{ "QueryHash", this.QueryHash },
					{ "QueryPlanHash", this.QueryPlanHash },
					{ "PlanGenerationNum", this.PlanGenerationNum },
					{ "CreationTime", this.CreationTime },
					{ "LastExecutionTime", this.LastExecutionTime },
					{ "TimezoneOffsetSeconds", this.TimezoneOffsetSeconds },
					{ "ExecutionCount", this.ExecutionCount },
					{ "TotalWorkerTime", this.TotalWorkerTime },
					{ "LastWorkerTime", this.LastWorkerTime },
					{ "MaxWorkerTime", this.MaxWorkerTime },
					{ "TotalPhysicalReads", this.TotalPhysicalReads },
					{ "LastPhysicalReads", this.LastPhysicalReads },
					{ "MaxPhysicalReads", this.MaxPhysicalReads },
					{ "TotalLogicalWrites", this.TotalLogicalWrites },
					{ "LastLogicalWrites", this.LastLogicalWrites },
					{ "MaxLogicalWrites", this.MaxLogicalWrites },
					{ "TotalLogicalReads", this.TotalLogicalReads },
					{ "LastLogicalReads", this.LastLogicalReads },
					{ "MaxLogicalReads", this.MaxLogicalReads },
					{ "TotalElapsedTime", this.TotalElapsedTime },
					{ "LastElapsedTIme", this.LastElapsedTIme },
					{ "MaxElapsedTIme", this.MaxElapsedTIme },
					{ "TotalRows", this.TotalRows },
					{ "LastRows", this.LastRows },
					{ "MaxRows", this.MaxRows },
					{ "UnhashedQueryText", this.UnhashedQueryText }
				};
			}
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00082146 File Offset: 0x00080346
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SqlServerQueryStats", this.PropertyDictionary);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00082158 File Offset: 0x00080358
		public static void WriteLog(string pSqlServerName, string pDatabaseName, int pIsSqlAzure, int pIsReadOnlyIntent, string pSprocName, string pQueryName, string pSqlHandle, int pStartOffset, int pEndOffset, string pQueryHash, string pQueryPlanHash, long pPlanGenerationNum, DateTime pCreationTime, DateTime pLastExecutionTime, int pTimezoneOffsetSeconds, long pExecutionCount, long pTotalWorkerTime, long pLastWorkerTime, long pMaxWorkerTime, long pTotalPhysicalReads, long pLastPhysicalReads, long pMaxPhysicalReads, long pTotalLogicalWrites, long pLastLogicalWrites, long pMaxLogicalWrites, long pTotalLogicalReads, long pLastLogicalReads, long pMaxLogicalReads, long pTotalElapsedTime, long pLastElapsedTIme, long pMaxElapsedTIme, long pTotalRows, long pLastRows, long pMaxRows, string pUnhashedQueryText)
		{
			SPSimpleUsageEventLog.WriteLog("SqlServerQueryStats", new Dictionary<string, object>
			{
				{ "SqlServerName", pSqlServerName },
				{ "DatabaseName", pDatabaseName },
				{ "IsSqlAzure", pIsSqlAzure },
				{ "IsReadOnlyIntent", pIsReadOnlyIntent },
				{ "SprocName", pSprocName },
				{ "QueryName", pQueryName },
				{ "SqlHandle", pSqlHandle },
				{ "StartOffset", pStartOffset },
				{ "EndOffset", pEndOffset },
				{ "QueryHash", pQueryHash },
				{ "QueryPlanHash", pQueryPlanHash },
				{ "PlanGenerationNum", pPlanGenerationNum },
				{ "CreationTime", pCreationTime },
				{ "LastExecutionTime", pLastExecutionTime },
				{ "TimezoneOffsetSeconds", pTimezoneOffsetSeconds },
				{ "ExecutionCount", pExecutionCount },
				{ "TotalWorkerTime", pTotalWorkerTime },
				{ "LastWorkerTime", pLastWorkerTime },
				{ "MaxWorkerTime", pMaxWorkerTime },
				{ "TotalPhysicalReads", pTotalPhysicalReads },
				{ "LastPhysicalReads", pLastPhysicalReads },
				{ "MaxPhysicalReads", pMaxPhysicalReads },
				{ "TotalLogicalWrites", pTotalLogicalWrites },
				{ "LastLogicalWrites", pLastLogicalWrites },
				{ "MaxLogicalWrites", pMaxLogicalWrites },
				{ "TotalLogicalReads", pTotalLogicalReads },
				{ "LastLogicalReads", pLastLogicalReads },
				{ "MaxLogicalReads", pMaxLogicalReads },
				{ "TotalElapsedTime", pTotalElapsedTime },
				{ "LastElapsedTIme", pLastElapsedTIme },
				{ "MaxElapsedTIme", pMaxElapsedTIme },
				{ "TotalRows", pTotalRows },
				{ "LastRows", pLastRows },
				{ "MaxRows", pMaxRows },
				{ "UnhashedQueryText", pUnhashedQueryText }
			});
		}

		// Token: 0x040004C1 RID: 1217
		internal string SqlServerName;

		// Token: 0x040004C2 RID: 1218
		internal string DatabaseName;

		// Token: 0x040004C3 RID: 1219
		internal int IsSqlAzure;

		// Token: 0x040004C4 RID: 1220
		internal int IsReadOnlyIntent;

		// Token: 0x040004C5 RID: 1221
		internal string SprocName;

		// Token: 0x040004C6 RID: 1222
		internal string QueryName;

		// Token: 0x040004C7 RID: 1223
		internal string SqlHandle;

		// Token: 0x040004C8 RID: 1224
		internal int StartOffset;

		// Token: 0x040004C9 RID: 1225
		internal int EndOffset;

		// Token: 0x040004CA RID: 1226
		internal string QueryHash;

		// Token: 0x040004CB RID: 1227
		internal string QueryPlanHash;

		// Token: 0x040004CC RID: 1228
		internal long PlanGenerationNum;

		// Token: 0x040004CD RID: 1229
		internal DateTime CreationTime;

		// Token: 0x040004CE RID: 1230
		internal DateTime LastExecutionTime;

		// Token: 0x040004CF RID: 1231
		internal int TimezoneOffsetSeconds;

		// Token: 0x040004D0 RID: 1232
		internal long ExecutionCount;

		// Token: 0x040004D1 RID: 1233
		internal long TotalWorkerTime;

		// Token: 0x040004D2 RID: 1234
		internal long LastWorkerTime;

		// Token: 0x040004D3 RID: 1235
		internal long MaxWorkerTime;

		// Token: 0x040004D4 RID: 1236
		internal long TotalPhysicalReads;

		// Token: 0x040004D5 RID: 1237
		internal long LastPhysicalReads;

		// Token: 0x040004D6 RID: 1238
		internal long MaxPhysicalReads;

		// Token: 0x040004D7 RID: 1239
		internal long TotalLogicalWrites;

		// Token: 0x040004D8 RID: 1240
		internal long LastLogicalWrites;

		// Token: 0x040004D9 RID: 1241
		internal long MaxLogicalWrites;

		// Token: 0x040004DA RID: 1242
		internal long TotalLogicalReads;

		// Token: 0x040004DB RID: 1243
		internal long LastLogicalReads;

		// Token: 0x040004DC RID: 1244
		internal long MaxLogicalReads;

		// Token: 0x040004DD RID: 1245
		internal long TotalElapsedTime;

		// Token: 0x040004DE RID: 1246
		internal long LastElapsedTIme;

		// Token: 0x040004DF RID: 1247
		internal long MaxElapsedTIme;

		// Token: 0x040004E0 RID: 1248
		internal long TotalRows;

		// Token: 0x040004E1 RID: 1249
		internal long LastRows;

		// Token: 0x040004E2 RID: 1250
		internal long MaxRows;

		// Token: 0x040004E3 RID: 1251
		internal string UnhashedQueryText;
	}
}
