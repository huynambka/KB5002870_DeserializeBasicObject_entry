using System;
using System.Threading;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000788 RID: 1928
	internal class SPCachePerformanceProvider
	{
		// Token: 0x06004B22 RID: 19234 RVA: 0x0024AECC File Offset: 0x002490CC
		internal SPCachePerformanceProvider()
		{
			this.memoryCacheCount = (this.fileCacheCount = (this.dbReadCount = (this.cacheClearCount = 0L)));
			this.dbUpdateCount = (this.fileUpdateCount = (this.memoryUpdateCount = 0L));
			this.totalReadOperationCount = (this.totalSLAReadOperationCount = 0L);
			this.totalWriteOperationCount = (this.totalSLAWriteOperationCount = 0L);
		}

		// Token: 0x06004B23 RID: 19235 RVA: 0x0024AF44 File Offset: 0x00249144
		internal void IncrementMemoryCacheCounter()
		{
			Interlocked.Increment(ref this.memoryCacheCount);
		}

		// Token: 0x06004B24 RID: 19236 RVA: 0x0024AF52 File Offset: 0x00249152
		internal void IncrementFileCacheCounter()
		{
			Interlocked.Increment(ref this.fileCacheCount);
		}

		// Token: 0x06004B25 RID: 19237 RVA: 0x0024AF60 File Offset: 0x00249160
		internal void IncrementDBReadCounter()
		{
			Interlocked.Increment(ref this.dbReadCount);
		}

		// Token: 0x06004B26 RID: 19238 RVA: 0x0024AF6E File Offset: 0x0024916E
		internal void IncrementCacheClearCounter()
		{
			Interlocked.Increment(ref this.cacheClearCount);
		}

		// Token: 0x06004B27 RID: 19239 RVA: 0x0024AF7C File Offset: 0x0024917C
		internal void IncrementDBUpdateCounter()
		{
			Interlocked.Increment(ref this.dbUpdateCount);
		}

		// Token: 0x06004B28 RID: 19240 RVA: 0x0024AF8A File Offset: 0x0024918A
		internal void IncrementFileUpdateCounter()
		{
			Interlocked.Increment(ref this.fileUpdateCount);
		}

		// Token: 0x06004B29 RID: 19241 RVA: 0x0024AF98 File Offset: 0x00249198
		internal void IncrementMemoryUpdateCounter()
		{
			Interlocked.Increment(ref this.memoryUpdateCount);
		}

		// Token: 0x06004B2A RID: 19242 RVA: 0x0024AFA6 File Offset: 0x002491A6
		internal void IncrementTotalReadOperationCounter()
		{
			Interlocked.Increment(ref this.totalReadOperationCount);
		}

		// Token: 0x06004B2B RID: 19243 RVA: 0x0024AFB4 File Offset: 0x002491B4
		internal void IncrementTotalSLAReadOperationCounter()
		{
			Interlocked.Increment(ref this.totalSLAReadOperationCount);
		}

		// Token: 0x06004B2C RID: 19244 RVA: 0x0024AFC2 File Offset: 0x002491C2
		internal void IncrementTotalWriteOperationCounter()
		{
			Interlocked.Increment(ref this.totalWriteOperationCount);
		}

		// Token: 0x06004B2D RID: 19245 RVA: 0x0024AFD0 File Offset: 0x002491D0
		internal void IncrementTotalSLAWriteOperationCounter()
		{
			Interlocked.Increment(ref this.totalSLAWriteOperationCount);
		}

		// Token: 0x06004B2E RID: 19246 RVA: 0x0024AFDE File Offset: 0x002491DE
		internal long GetMemoryCacheCounter()
		{
			return this.memoryCacheCount;
		}

		// Token: 0x06004B2F RID: 19247 RVA: 0x0024AFE6 File Offset: 0x002491E6
		internal long GetFileCacheCounter()
		{
			return this.fileCacheCount;
		}

		// Token: 0x06004B30 RID: 19248 RVA: 0x0024AFEE File Offset: 0x002491EE
		internal long GetDBReadCounter()
		{
			return this.dbReadCount;
		}

		// Token: 0x06004B31 RID: 19249 RVA: 0x0024AFF6 File Offset: 0x002491F6
		internal long GetCacheClearCounter()
		{
			return this.cacheClearCount;
		}

		// Token: 0x06004B32 RID: 19250 RVA: 0x0024AFFE File Offset: 0x002491FE
		internal long GetFileUpdateCounter()
		{
			return this.fileUpdateCount;
		}

		// Token: 0x06004B33 RID: 19251 RVA: 0x0024B006 File Offset: 0x00249206
		internal long GetDBUpdateCounter()
		{
			return this.dbUpdateCount;
		}

		// Token: 0x06004B34 RID: 19252 RVA: 0x0024B00E File Offset: 0x0024920E
		internal long GetMemoryUpdateCounter()
		{
			return this.memoryUpdateCount;
		}

		// Token: 0x06004B35 RID: 19253 RVA: 0x0024B016 File Offset: 0x00249216
		internal long GetTotalReadOperationCounter()
		{
			return this.totalReadOperationCount;
		}

		// Token: 0x06004B36 RID: 19254 RVA: 0x0024B01E File Offset: 0x0024921E
		internal long GetTotalSLAReadOperationCounter()
		{
			return this.totalSLAReadOperationCount;
		}

		// Token: 0x06004B37 RID: 19255 RVA: 0x0024B026 File Offset: 0x00249226
		internal long GetTotalWriteOperationCounter()
		{
			return this.totalWriteOperationCount;
		}

		// Token: 0x06004B38 RID: 19256 RVA: 0x0024B02E File Offset: 0x0024922E
		internal long GetTotalSLAWriteOperationCounter()
		{
			return this.totalSLAWriteOperationCount;
		}

		// Token: 0x04002E7E RID: 11902
		private long memoryCacheCount;

		// Token: 0x04002E7F RID: 11903
		private long fileCacheCount;

		// Token: 0x04002E80 RID: 11904
		private long dbReadCount;

		// Token: 0x04002E81 RID: 11905
		private long cacheClearCount;

		// Token: 0x04002E82 RID: 11906
		private long dbUpdateCount;

		// Token: 0x04002E83 RID: 11907
		private long fileUpdateCount;

		// Token: 0x04002E84 RID: 11908
		private long memoryUpdateCount;

		// Token: 0x04002E85 RID: 11909
		private long totalReadOperationCount;

		// Token: 0x04002E86 RID: 11910
		private long totalSLAReadOperationCount;

		// Token: 0x04002E87 RID: 11911
		private long totalWriteOperationCount;

		// Token: 0x04002E88 RID: 11912
		private long totalSLAWriteOperationCount;
	}
}
