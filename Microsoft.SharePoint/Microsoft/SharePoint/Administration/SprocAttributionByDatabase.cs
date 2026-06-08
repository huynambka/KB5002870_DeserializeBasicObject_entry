using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020000AB RID: 171
	internal class SprocAttributionByDatabase : SPSimpleUsageEvent
	{
		// Token: 0x0600050C RID: 1292 RVA: 0x000817BC File Offset: 0x0007F9BC
		public SprocAttributionByDatabase(string pDatabaseName, string pSprocName, string pType, string pTypeDescription, string pSqlHandle, DateTime pCacheTime, DateTime pLastExecutionTime, long pExecutionCount, long pTotalWorkerTime, long pLastWorkerTime, long pMinWorkerTime, long pMaxWorkerTime, long pTotalPhysicalReads, long pLastPhysicalReads, long pMinPhysicalReads, long pMaxPhysicalReads, long pTotalLogicalWrites, long pLastLogicalWrites, long pMinLogicalWrites, long pMaxLogicalWrites, long pTotalLogicalReads, long pLastLogicalReads, long pMinLogicalReads, long pMaxLogicalReads, long pTotalElapsedTime, long pLastElapsedTIme, long pMinElapsedTime, long pMaxElapsedTIme)
		{
			this.DatabaseName = pDatabaseName;
			this.SprocName = pSprocName;
			this.Type = pType;
			this.TypeDescription = pTypeDescription;
			this.SqlHandle = pSqlHandle;
			this.CacheTime = pCacheTime;
			this.LastExecutionTime = pLastExecutionTime;
			this.ExecutionCount = pExecutionCount;
			this.TotalWorkerTime = pTotalWorkerTime;
			this.LastWorkerTime = pLastWorkerTime;
			this.MinWorkerTime = pMinWorkerTime;
			this.MaxWorkerTime = pMaxWorkerTime;
			this.TotalPhysicalReads = pTotalPhysicalReads;
			this.LastPhysicalReads = pLastPhysicalReads;
			this.MinPhysicalReads = pMinPhysicalReads;
			this.MaxPhysicalReads = pMaxPhysicalReads;
			this.TotalLogicalWrites = pTotalLogicalWrites;
			this.LastLogicalWrites = pLastLogicalWrites;
			this.MinLogicalWrites = pMinLogicalWrites;
			this.MaxLogicalWrites = pMaxLogicalWrites;
			this.TotalLogicalReads = pTotalLogicalReads;
			this.LastLogicalReads = pLastLogicalReads;
			this.MinLogicalReads = pMinLogicalReads;
			this.MaxLogicalReads = pMaxLogicalReads;
			this.TotalElapsedTime = pTotalElapsedTime;
			this.LastElapsedTIme = pLastElapsedTIme;
			this.MinElapsedTime = pMinElapsedTime;
			this.MaxElapsedTIme = pMaxElapsedTIme;
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x000818AC File Offset: 0x0007FAAC
		internal SprocAttributionByDatabase()
		{
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x000818B4 File Offset: 0x0007FAB4
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "DatabaseName", this.DatabaseName },
					{ "SprocName", this.SprocName },
					{ "Type", this.Type },
					{ "TypeDescription", this.TypeDescription },
					{ "SqlHandle", this.SqlHandle },
					{ "CacheTime", this.CacheTime },
					{ "LastExecutionTime", this.LastExecutionTime },
					{ "ExecutionCount", this.ExecutionCount },
					{ "TotalWorkerTime", this.TotalWorkerTime },
					{ "LastWorkerTime", this.LastWorkerTime },
					{ "MinWorkerTime", this.MinWorkerTime },
					{ "MaxWorkerTime", this.MaxWorkerTime },
					{ "TotalPhysicalReads", this.TotalPhysicalReads },
					{ "LastPhysicalReads", this.LastPhysicalReads },
					{ "MinPhysicalReads", this.MinPhysicalReads },
					{ "MaxPhysicalReads", this.MaxPhysicalReads },
					{ "TotalLogicalWrites", this.TotalLogicalWrites },
					{ "LastLogicalWrites", this.LastLogicalWrites },
					{ "MinLogicalWrites", this.MinLogicalWrites },
					{ "MaxLogicalWrites", this.MaxLogicalWrites },
					{ "TotalLogicalReads", this.TotalLogicalReads },
					{ "LastLogicalReads", this.LastLogicalReads },
					{ "MinLogicalReads", this.MinLogicalReads },
					{ "MaxLogicalReads", this.MaxLogicalReads },
					{ "TotalElapsedTime", this.TotalElapsedTime },
					{ "LastElapsedTIme", this.LastElapsedTIme },
					{ "MinElapsedTime", this.MinElapsedTime },
					{ "MaxElapsedTIme", this.MaxElapsedTIme }
				};
			}
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00081B17 File Offset: 0x0007FD17
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SprocAttributionByDatabase", this.PropertyDictionary);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00081B2C File Offset: 0x0007FD2C
		public static void WriteLog(string pDatabaseName, string pSprocName, string pType, string pTypeDescription, string pSqlHandle, DateTime pCacheTime, DateTime pLastExecutionTime, long pExecutionCount, long pTotalWorkerTime, long pLastWorkerTime, long pMinWorkerTime, long pMaxWorkerTime, long pTotalPhysicalReads, long pLastPhysicalReads, long pMinPhysicalReads, long pMaxPhysicalReads, long pTotalLogicalWrites, long pLastLogicalWrites, long pMinLogicalWrites, long pMaxLogicalWrites, long pTotalLogicalReads, long pLastLogicalReads, long pMinLogicalReads, long pMaxLogicalReads, long pTotalElapsedTime, long pLastElapsedTIme, long pMinElapsedTime, long pMaxElapsedTIme)
		{
			SPSimpleUsageEventLog.WriteLog("SprocAttributionByDatabase", new Dictionary<string, object>
			{
				{ "DatabaseName", pDatabaseName },
				{ "SprocName", pSprocName },
				{ "Type", pType },
				{ "TypeDescription", pTypeDescription },
				{ "SqlHandle", pSqlHandle },
				{ "CacheTime", pCacheTime },
				{ "LastExecutionTime", pLastExecutionTime },
				{ "ExecutionCount", pExecutionCount },
				{ "TotalWorkerTime", pTotalWorkerTime },
				{ "LastWorkerTime", pLastWorkerTime },
				{ "MinWorkerTime", pMinWorkerTime },
				{ "MaxWorkerTime", pMaxWorkerTime },
				{ "TotalPhysicalReads", pTotalPhysicalReads },
				{ "LastPhysicalReads", pLastPhysicalReads },
				{ "MinPhysicalReads", pMinPhysicalReads },
				{ "MaxPhysicalReads", pMaxPhysicalReads },
				{ "TotalLogicalWrites", pTotalLogicalWrites },
				{ "LastLogicalWrites", pLastLogicalWrites },
				{ "MinLogicalWrites", pMinLogicalWrites },
				{ "MaxLogicalWrites", pMaxLogicalWrites },
				{ "TotalLogicalReads", pTotalLogicalReads },
				{ "LastLogicalReads", pLastLogicalReads },
				{ "MinLogicalReads", pMinLogicalReads },
				{ "MaxLogicalReads", pMaxLogicalReads },
				{ "TotalElapsedTime", pTotalElapsedTime },
				{ "LastElapsedTIme", pLastElapsedTIme },
				{ "MinElapsedTime", pMinElapsedTime },
				{ "MaxElapsedTIme", pMaxElapsedTIme }
			});
		}

		// Token: 0x040004A5 RID: 1189
		internal string DatabaseName;

		// Token: 0x040004A6 RID: 1190
		internal string SprocName;

		// Token: 0x040004A7 RID: 1191
		internal string Type;

		// Token: 0x040004A8 RID: 1192
		internal string TypeDescription;

		// Token: 0x040004A9 RID: 1193
		internal string SqlHandle;

		// Token: 0x040004AA RID: 1194
		internal DateTime CacheTime;

		// Token: 0x040004AB RID: 1195
		internal DateTime LastExecutionTime;

		// Token: 0x040004AC RID: 1196
		internal long ExecutionCount;

		// Token: 0x040004AD RID: 1197
		internal long TotalWorkerTime;

		// Token: 0x040004AE RID: 1198
		internal long LastWorkerTime;

		// Token: 0x040004AF RID: 1199
		internal long MinWorkerTime;

		// Token: 0x040004B0 RID: 1200
		internal long MaxWorkerTime;

		// Token: 0x040004B1 RID: 1201
		internal long TotalPhysicalReads;

		// Token: 0x040004B2 RID: 1202
		internal long LastPhysicalReads;

		// Token: 0x040004B3 RID: 1203
		internal long MinPhysicalReads;

		// Token: 0x040004B4 RID: 1204
		internal long MaxPhysicalReads;

		// Token: 0x040004B5 RID: 1205
		internal long TotalLogicalWrites;

		// Token: 0x040004B6 RID: 1206
		internal long LastLogicalWrites;

		// Token: 0x040004B7 RID: 1207
		internal long MinLogicalWrites;

		// Token: 0x040004B8 RID: 1208
		internal long MaxLogicalWrites;

		// Token: 0x040004B9 RID: 1209
		internal long TotalLogicalReads;

		// Token: 0x040004BA RID: 1210
		internal long LastLogicalReads;

		// Token: 0x040004BB RID: 1211
		internal long MinLogicalReads;

		// Token: 0x040004BC RID: 1212
		internal long MaxLogicalReads;

		// Token: 0x040004BD RID: 1213
		internal long TotalElapsedTime;

		// Token: 0x040004BE RID: 1214
		internal long LastElapsedTIme;

		// Token: 0x040004BF RID: 1215
		internal long MinElapsedTime;

		// Token: 0x040004C0 RID: 1216
		internal long MaxElapsedTIme;
	}
}
