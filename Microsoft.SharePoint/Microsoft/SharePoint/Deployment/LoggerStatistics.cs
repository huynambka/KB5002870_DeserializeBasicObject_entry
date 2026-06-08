using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017AD RID: 6061
	internal sealed class LoggerStatistics
	{
		// Token: 0x17004D5B RID: 19803
		// (get) Token: 0x0600FBA3 RID: 64419 RVA: 0x0063294A File Offset: 0x00630B4A
		public uint Errors
		{
			get
			{
				return this.m_Errors;
			}
		}

		// Token: 0x17004D5C RID: 19804
		// (get) Token: 0x0600FBA4 RID: 64420 RVA: 0x00632952 File Offset: 0x00630B52
		public uint Warnings
		{
			get
			{
				return this.m_Warnings;
			}
		}

		// Token: 0x17004D5D RID: 19805
		// (get) Token: 0x0600FBA5 RID: 64421 RVA: 0x0063295A File Offset: 0x00630B5A
		public uint Others
		{
			get
			{
				return this.m_Others;
			}
		}

		// Token: 0x17004D5E RID: 19806
		// (get) Token: 0x0600FBA6 RID: 64422 RVA: 0x00632964 File Offset: 0x00630B64
		public uint Total
		{
			get
			{
				uint num = this.Errors + this.Warnings;
				if (num < this.Errors || num < this.Warnings)
				{
					num = uint.MaxValue;
				}
				uint num2 = num;
				num += this.Others;
				if (num < this.Others || num < num2)
				{
					num = uint.MaxValue;
				}
				return num;
			}
		}

		// Token: 0x17004D5F RID: 19807
		// (get) Token: 0x0600FBA7 RID: 64423 RVA: 0x006329AE File Offset: 0x00630BAE
		public long ByteProcessed
		{
			get
			{
				return this.m_bytesProcessed;
			}
		}

		// Token: 0x17004D60 RID: 19808
		// (get) Token: 0x0600FBA8 RID: 64424 RVA: 0x006329B6 File Offset: 0x00630BB6
		// (set) Token: 0x0600FBA9 RID: 64425 RVA: 0x006329BE File Offset: 0x00630BBE
		public long FilesCreated { get; private set; }

		// Token: 0x17004D61 RID: 19809
		// (get) Token: 0x0600FBAA RID: 64426 RVA: 0x006329C7 File Offset: 0x00630BC7
		// (set) Token: 0x0600FBAB RID: 64427 RVA: 0x006329CF File Offset: 0x00630BCF
		public int ObjectsTotal { get; private set; }

		// Token: 0x17004D62 RID: 19810
		// (get) Token: 0x0600FBAC RID: 64428 RVA: 0x006329D8 File Offset: 0x00630BD8
		// (set) Token: 0x0600FBAD RID: 64429 RVA: 0x006329E0 File Offset: 0x00630BE0
		public int ObjectsProcessed { get; private set; }

		// Token: 0x17004D63 RID: 19811
		// (get) Token: 0x0600FBAE RID: 64430 RVA: 0x006329E9 File Offset: 0x00630BE9
		public Dictionary<string, LoggerStatistics.ObjectStats> ObjectStatsByType
		{
			get
			{
				return this.m_ObjectStatsByType;
			}
		}

		// Token: 0x17004D64 RID: 19812
		// (get) Token: 0x0600FBAF RID: 64431 RVA: 0x006329F1 File Offset: 0x00630BF1
		public Dictionary<string, LoggerStatistics.FileStats> CreatedOrUpdatedFileStatsBySize
		{
			get
			{
				return this.m_FileStatsBySize;
			}
		}

		// Token: 0x0600FBB0 RID: 64432 RVA: 0x006329F9 File Offset: 0x00630BF9
		public void IncrementErrors()
		{
			LoggerStatistics.Increment(ref this.m_Errors);
		}

		// Token: 0x0600FBB1 RID: 64433 RVA: 0x00632A06 File Offset: 0x00630C06
		public void IncrementWarnings()
		{
			LoggerStatistics.Increment(ref this.m_Warnings);
		}

		// Token: 0x0600FBB2 RID: 64434 RVA: 0x00632A13 File Offset: 0x00630C13
		public void IncrementOthers()
		{
			LoggerStatistics.Increment(ref this.m_Others);
		}

		// Token: 0x0600FBB3 RID: 64435 RVA: 0x00632A20 File Offset: 0x00630C20
		public void AddToByteProcessed(long bytes)
		{
			this.m_bytesProcessed += bytes;
		}

		// Token: 0x0600FBB4 RID: 64436 RVA: 0x00632A30 File Offset: 0x00630C30
		public void IncrementFile()
		{
			this.FilesCreated += 1L;
		}

		// Token: 0x0600FBB5 RID: 64437 RVA: 0x00632A41 File Offset: 0x00630C41
		public void SetObjectsTotal(int value)
		{
			this.ObjectsTotal = value;
		}

		// Token: 0x0600FBB6 RID: 64438 RVA: 0x00632A4A File Offset: 0x00630C4A
		public void SetObjectsProcessed(int value)
		{
			this.ObjectsProcessed = value;
		}

		// Token: 0x0600FBB7 RID: 64439 RVA: 0x00632A54 File Offset: 0x00630C54
		public void IncrementFileStats(long processedBytes, long downloadTime, long creationTime)
		{
			this.IncrementFile();
			this.AddToByteProcessed(processedBytes);
			string sizeBucket = LoggerStatistics.GetSizeBucket(processedBytes);
			LoggerStatistics.FileStats fileStats = (this.m_FileStatsBySize.ContainsKey(sizeBucket) ? this.m_FileStatsBySize[sizeBucket] : new LoggerStatistics.FileStats());
			fileStats.IncrementCount();
			fileStats.IncrementTotalSize(processedBytes);
			fileStats.IncrementCreationTime(creationTime);
			fileStats.IncrementDownloadTime(downloadTime);
			this.m_FileStatsBySize[sizeBucket] = fileStats;
		}

		// Token: 0x0600FBB8 RID: 64440 RVA: 0x00632AC0 File Offset: 0x00630CC0
		public void IncrementObjectStats(string type, long totalTime, bool incrementObjectCount = true)
		{
			LoggerStatistics.ObjectStats objectStats = (this.m_ObjectStatsByType.ContainsKey(type) ? this.m_ObjectStatsByType[type] : new LoggerStatistics.ObjectStats());
			if (incrementObjectCount)
			{
				objectStats.IncrementCount();
			}
			objectStats.IncrementTotalTime(totalTime);
			this.m_ObjectStatsByType[type] = objectStats;
		}

		// Token: 0x0600FBB9 RID: 64441 RVA: 0x00632B0C File Offset: 0x00630D0C
		public void IncrementObjectAccumulatedVersions(string type, long versionCount)
		{
			LoggerStatistics.ObjectStats objectStats = (this.m_ObjectStatsByType.ContainsKey(type) ? this.m_ObjectStatsByType[type] : new LoggerStatistics.ObjectStats());
			objectStats.IncrementAccumulatedVersions(versionCount);
			this.m_ObjectStatsByType[type] = objectStats;
		}

		// Token: 0x0600FBBA RID: 64442 RVA: 0x00632B4F File Offset: 0x00630D4F
		internal void Reset()
		{
			this.m_Warnings = 0U;
			this.m_Errors = 0U;
			this.m_Others = 0U;
		}

		// Token: 0x0600FBBB RID: 64443 RVA: 0x00632B66 File Offset: 0x00630D66
		private static void Increment(ref uint value)
		{
			if (value < 4294967295U)
			{
				value += 1U;
			}
		}

		// Token: 0x0600FBBC RID: 64444 RVA: 0x00632B73 File Offset: 0x00630D73
		private static string GetSizeBucket(long sizeBytes)
		{
			if (sizeBytes >= 1024L)
			{
				return LoggerStatistics.FileSizeBucket[LoggerStatistics.GetSizeBucketKB(sizeBytes / 1024L, 1)];
			}
			return LoggerStatistics.FileSizeBucket[0];
		}

		// Token: 0x0600FBBD RID: 64445 RVA: 0x00632BA2 File Offset: 0x00630DA2
		private static int GetSizeBucketKB(long sizeKB, int bucket)
		{
			if (sizeKB >= 10L && bucket != 7)
			{
				return LoggerStatistics.GetSizeBucketKB(sizeKB / 10L, ++bucket);
			}
			return bucket;
		}

		// Token: 0x04009B4F RID: 39759
		private uint m_Errors;

		// Token: 0x04009B50 RID: 39760
		private uint m_Warnings;

		// Token: 0x04009B51 RID: 39761
		private uint m_Others;

		// Token: 0x04009B52 RID: 39762
		private long m_bytesProcessed;

		// Token: 0x04009B53 RID: 39763
		private Dictionary<string, LoggerStatistics.FileStats> m_FileStatsBySize = new Dictionary<string, LoggerStatistics.FileStats>();

		// Token: 0x04009B54 RID: 39764
		private Dictionary<string, LoggerStatistics.ObjectStats> m_ObjectStatsByType = new Dictionary<string, LoggerStatistics.ObjectStats>();

		// Token: 0x04009B55 RID: 39765
		private static Dictionary<int, string> FileSizeBucket = new Dictionary<int, string>
		{
			{ 0, "0-1K" },
			{ 1, "1-10K" },
			{ 2, "10-100K" },
			{ 3, "100K-1M" },
			{ 4, "1-10M" },
			{ 5, "10-100M" },
			{ 6, "100M-1G" },
			{ 7, ">=1G" }
		};

		// Token: 0x020017AE RID: 6062
		internal class FileStats
		{
			// Token: 0x17004D65 RID: 19813
			// (get) Token: 0x0600FBC0 RID: 64448 RVA: 0x00632C57 File Offset: 0x00630E57
			// (set) Token: 0x0600FBC1 RID: 64449 RVA: 0x00632C5F File Offset: 0x00630E5F
			public long Count { get; private set; }

			// Token: 0x17004D66 RID: 19814
			// (get) Token: 0x0600FBC2 RID: 64450 RVA: 0x00632C68 File Offset: 0x00630E68
			// (set) Token: 0x0600FBC3 RID: 64451 RVA: 0x00632C70 File Offset: 0x00630E70
			public long TotalSize { get; private set; }

			// Token: 0x17004D67 RID: 19815
			// (get) Token: 0x0600FBC4 RID: 64452 RVA: 0x00632C79 File Offset: 0x00630E79
			// (set) Token: 0x0600FBC5 RID: 64453 RVA: 0x00632C81 File Offset: 0x00630E81
			public long TotalDownloadTime { get; private set; }

			// Token: 0x17004D68 RID: 19816
			// (get) Token: 0x0600FBC6 RID: 64454 RVA: 0x00632C8A File Offset: 0x00630E8A
			// (set) Token: 0x0600FBC7 RID: 64455 RVA: 0x00632C92 File Offset: 0x00630E92
			public long TotalCreationTime { get; private set; }

			// Token: 0x0600FBC8 RID: 64456 RVA: 0x00632C9B File Offset: 0x00630E9B
			public void IncrementCount()
			{
				this.Count += 1L;
			}

			// Token: 0x0600FBC9 RID: 64457 RVA: 0x00632CAC File Offset: 0x00630EAC
			public void IncrementTotalSize(long size)
			{
				this.TotalSize += size;
			}

			// Token: 0x0600FBCA RID: 64458 RVA: 0x00632CBC File Offset: 0x00630EBC
			public void IncrementDownloadTime(long time)
			{
				this.TotalDownloadTime += time;
			}

			// Token: 0x0600FBCB RID: 64459 RVA: 0x00632CCC File Offset: 0x00630ECC
			public void IncrementCreationTime(long time)
			{
				this.TotalCreationTime += time;
			}
		}

		// Token: 0x020017AF RID: 6063
		internal class ObjectStats
		{
			// Token: 0x17004D69 RID: 19817
			// (get) Token: 0x0600FBCD RID: 64461 RVA: 0x00632CE4 File Offset: 0x00630EE4
			// (set) Token: 0x0600FBCE RID: 64462 RVA: 0x00632CEC File Offset: 0x00630EEC
			public long Count { get; private set; }

			// Token: 0x17004D6A RID: 19818
			// (get) Token: 0x0600FBCF RID: 64463 RVA: 0x00632CF5 File Offset: 0x00630EF5
			// (set) Token: 0x0600FBD0 RID: 64464 RVA: 0x00632CFD File Offset: 0x00630EFD
			public long TotalTime { get; private set; }

			// Token: 0x17004D6B RID: 19819
			// (get) Token: 0x0600FBD1 RID: 64465 RVA: 0x00632D06 File Offset: 0x00630F06
			// (set) Token: 0x0600FBD2 RID: 64466 RVA: 0x00632D0E File Offset: 0x00630F0E
			public long AccumulatedVersions { get; private set; }

			// Token: 0x17004D6C RID: 19820
			// (get) Token: 0x0600FBD3 RID: 64467 RVA: 0x00632D17 File Offset: 0x00630F17
			// (set) Token: 0x0600FBD4 RID: 64468 RVA: 0x00632D1F File Offset: 0x00630F1F
			public long ObjectsWithVersions { get; private set; }

			// Token: 0x0600FBD5 RID: 64469 RVA: 0x00632D28 File Offset: 0x00630F28
			public void IncrementCount()
			{
				this.Count += 1L;
			}

			// Token: 0x0600FBD6 RID: 64470 RVA: 0x00632D39 File Offset: 0x00630F39
			public void IncrementTotalTime(long time)
			{
				this.TotalTime += time;
			}

			// Token: 0x0600FBD7 RID: 64471 RVA: 0x00632D49 File Offset: 0x00630F49
			public void IncrementAccumulatedVersions(long count)
			{
				this.AccumulatedVersions += count;
				this.ObjectsWithVersions += 1L;
			}
		}
	}
}
