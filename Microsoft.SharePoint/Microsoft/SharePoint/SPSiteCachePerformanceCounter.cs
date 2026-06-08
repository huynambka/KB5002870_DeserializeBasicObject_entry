using System;
using System.Threading;

namespace Microsoft.SharePoint
{
	// Token: 0x02001671 RID: 5745
	internal class SPSiteCachePerformanceCounter
	{
		// Token: 0x0600E934 RID: 59700 RVA: 0x005B3E2C File Offset: 0x005B202C
		internal SPSiteCachePerformanceCounter()
		{
			this.m_TotalSiteIdLookupInMemoryCacheHit = 0L;
			this.m_TotalSiteIdLookupInMemoryCacheMiss = 0L;
			this.m_TotalSiteIdLookupFileSystemCacheHit = 0L;
			this.m_TotalSiteIdLookupFileSystemCacheMiss = 0L;
			this.m_TotalSiteIdLookupDatabaseHit = 0L;
			this.m_TotalSiteIdLookupDatabaseMiss = 0L;
			this.m_TotalWebAppIdLookupInMemoryCacheHit = 0L;
			this.m_TotalWebAppIdLookupInMemoryCacheMiss = 0L;
			this.m_TotalWebAppIdLookupFileSystemCacheHit = 0L;
			this.m_TotalWebAppIdLookupFileSystemCacheMiss = 0L;
			this.m_TotalWebAppIdLookupDatabaseHit = 0L;
			this.m_TotalWebAppIdLookupDatabaseMiss = 0L;
			this.m_TotalHNSCLookupInMemoryCacheHit = 0L;
			this.m_TotalHNSCLookupInMemoryCacheMiss = 0L;
			this.m_TotalHNSCLookupFileSystemCacheHit = 0L;
			this.m_TotalHNSCLookupFileSystemCacheMiss = 0L;
			this.m_TotalHNSCLookupDatabaseHit = 0L;
			this.m_TotalHNSCLookupDatabaseMiss = 0L;
		}

		// Token: 0x1700473C RID: 18236
		// (get) Token: 0x0600E935 RID: 59701 RVA: 0x005B3ECF File Offset: 0x005B20CF
		internal long TotalSiteIdLookupInMemoryCacheHit
		{
			get
			{
				return this.m_TotalSiteIdLookupInMemoryCacheHit;
			}
		}

		// Token: 0x0600E936 RID: 59702 RVA: 0x005B3ED7 File Offset: 0x005B20D7
		internal void IncrementTotalSiteIdLookupInMemoryCacheHit()
		{
			Interlocked.Increment(ref this.m_TotalSiteIdLookupInMemoryCacheHit);
		}

		// Token: 0x1700473D RID: 18237
		// (get) Token: 0x0600E937 RID: 59703 RVA: 0x005B3EE5 File Offset: 0x005B20E5
		internal long TotalSiteIdLookupInMemoryCacheMiss
		{
			get
			{
				return this.m_TotalSiteIdLookupInMemoryCacheMiss;
			}
		}

		// Token: 0x0600E938 RID: 59704 RVA: 0x005B3EED File Offset: 0x005B20ED
		internal void IncrementTotalSiteIdLookupInMemoryCacheMiss()
		{
			Interlocked.Increment(ref this.m_TotalSiteIdLookupInMemoryCacheMiss);
		}

		// Token: 0x1700473E RID: 18238
		// (get) Token: 0x0600E939 RID: 59705 RVA: 0x005B3EFB File Offset: 0x005B20FB
		internal long TotalSiteIdLookupFileSystemCacheHit
		{
			get
			{
				return this.m_TotalSiteIdLookupFileSystemCacheHit;
			}
		}

		// Token: 0x0600E93A RID: 59706 RVA: 0x005B3F03 File Offset: 0x005B2103
		internal void IncrementTotalSiteIdLookupFileSystemCacheHit()
		{
			Interlocked.Increment(ref this.m_TotalSiteIdLookupFileSystemCacheHit);
		}

		// Token: 0x1700473F RID: 18239
		// (get) Token: 0x0600E93B RID: 59707 RVA: 0x005B3F11 File Offset: 0x005B2111
		internal long TotalSiteIdLookupFileSystemCacheMiss
		{
			get
			{
				return this.m_TotalSiteIdLookupFileSystemCacheMiss;
			}
		}

		// Token: 0x0600E93C RID: 59708 RVA: 0x005B3F19 File Offset: 0x005B2119
		internal void IncrementTotalSiteIdLookupFileSystemCacheMiss()
		{
			Interlocked.Increment(ref this.m_TotalSiteIdLookupFileSystemCacheMiss);
		}

		// Token: 0x17004740 RID: 18240
		// (get) Token: 0x0600E93D RID: 59709 RVA: 0x005B3F27 File Offset: 0x005B2127
		internal long TotalSiteIdLookupDatabaseHit
		{
			get
			{
				return this.m_TotalSiteIdLookupDatabaseHit;
			}
		}

		// Token: 0x0600E93E RID: 59710 RVA: 0x005B3F2F File Offset: 0x005B212F
		internal void IncrementTotalSiteIdLookupDatabaseHit()
		{
			Interlocked.Increment(ref this.m_TotalSiteIdLookupDatabaseHit);
		}

		// Token: 0x17004741 RID: 18241
		// (get) Token: 0x0600E93F RID: 59711 RVA: 0x005B3F3D File Offset: 0x005B213D
		internal long TotalSiteIdLookupDatabaseMiss
		{
			get
			{
				return this.m_TotalSiteIdLookupDatabaseMiss;
			}
		}

		// Token: 0x0600E940 RID: 59712 RVA: 0x005B3F45 File Offset: 0x005B2145
		internal void IncrementTotalSiteIdLookupDatabaseMiss()
		{
			Interlocked.Increment(ref this.m_TotalSiteIdLookupDatabaseMiss);
		}

		// Token: 0x17004742 RID: 18242
		// (get) Token: 0x0600E941 RID: 59713 RVA: 0x005B3F53 File Offset: 0x005B2153
		internal long TotalWebAppIdLookupInMemoryCacheHit
		{
			get
			{
				return this.m_TotalWebAppIdLookupInMemoryCacheHit;
			}
		}

		// Token: 0x0600E942 RID: 59714 RVA: 0x005B3F5B File Offset: 0x005B215B
		internal void IncrementTotalWebAppIdLookupInMemoryCacheHit()
		{
			Interlocked.Increment(ref this.m_TotalWebAppIdLookupInMemoryCacheHit);
		}

		// Token: 0x17004743 RID: 18243
		// (get) Token: 0x0600E943 RID: 59715 RVA: 0x005B3F69 File Offset: 0x005B2169
		internal long TotalWebAppIdLookupInMemoryCacheMiss
		{
			get
			{
				return this.m_TotalWebAppIdLookupInMemoryCacheMiss;
			}
		}

		// Token: 0x0600E944 RID: 59716 RVA: 0x005B3F71 File Offset: 0x005B2171
		internal void IncrementTotalWebAppIdLookupInMemoryCacheMiss()
		{
			Interlocked.Increment(ref this.m_TotalWebAppIdLookupInMemoryCacheMiss);
		}

		// Token: 0x17004744 RID: 18244
		// (get) Token: 0x0600E945 RID: 59717 RVA: 0x005B3F7F File Offset: 0x005B217F
		internal long TotalWebAppIdLookupFileSystemCacheHit
		{
			get
			{
				return this.m_TotalWebAppIdLookupFileSystemCacheHit;
			}
		}

		// Token: 0x0600E946 RID: 59718 RVA: 0x005B3F87 File Offset: 0x005B2187
		internal void IncrementTotalWebAppIdLookupFileSystemCacheHit()
		{
			Interlocked.Increment(ref this.m_TotalWebAppIdLookupFileSystemCacheHit);
		}

		// Token: 0x17004745 RID: 18245
		// (get) Token: 0x0600E947 RID: 59719 RVA: 0x005B3F95 File Offset: 0x005B2195
		internal long TotalWebAppIdLookupFileSystemCacheMiss
		{
			get
			{
				return this.m_TotalWebAppIdLookupFileSystemCacheMiss;
			}
		}

		// Token: 0x0600E948 RID: 59720 RVA: 0x005B3F9D File Offset: 0x005B219D
		internal void IncrementTotalWebAppIdLookupFileSystemCacheMiss()
		{
			Interlocked.Increment(ref this.m_TotalWebAppIdLookupFileSystemCacheMiss);
		}

		// Token: 0x17004746 RID: 18246
		// (get) Token: 0x0600E949 RID: 59721 RVA: 0x005B3FAB File Offset: 0x005B21AB
		internal long TotalWebAppIdLookupDatabaseHit
		{
			get
			{
				return this.m_TotalWebAppIdLookupDatabaseHit;
			}
		}

		// Token: 0x0600E94A RID: 59722 RVA: 0x005B3FB3 File Offset: 0x005B21B3
		internal void IncrementTotalWebAppIdLookupDatabaseHit()
		{
			Interlocked.Increment(ref this.m_TotalWebAppIdLookupDatabaseHit);
		}

		// Token: 0x17004747 RID: 18247
		// (get) Token: 0x0600E94B RID: 59723 RVA: 0x005B3FC1 File Offset: 0x005B21C1
		internal long TotalWebAppIdLookupDatabaseMiss
		{
			get
			{
				return this.m_TotalWebAppIdLookupDatabaseMiss;
			}
		}

		// Token: 0x0600E94C RID: 59724 RVA: 0x005B3FC9 File Offset: 0x005B21C9
		internal void IncrementTotalWebAppIdLookupDatabaseMiss()
		{
			Interlocked.Increment(ref this.m_TotalWebAppIdLookupDatabaseMiss);
		}

		// Token: 0x17004748 RID: 18248
		// (get) Token: 0x0600E94D RID: 59725 RVA: 0x005B3FD7 File Offset: 0x005B21D7
		internal long TotalHNSCLookupInMemoryCacheHit
		{
			get
			{
				return this.m_TotalHNSCLookupInMemoryCacheHit;
			}
		}

		// Token: 0x0600E94E RID: 59726 RVA: 0x005B3FDF File Offset: 0x005B21DF
		internal void IncrementTotalHNSCLookupInMemoryCacheHit()
		{
			Interlocked.Increment(ref this.m_TotalHNSCLookupInMemoryCacheHit);
		}

		// Token: 0x17004749 RID: 18249
		// (get) Token: 0x0600E94F RID: 59727 RVA: 0x005B3FED File Offset: 0x005B21ED
		internal long TotalHNSCLookupInMemoryCacheMiss
		{
			get
			{
				return this.m_TotalHNSCLookupInMemoryCacheMiss;
			}
		}

		// Token: 0x0600E950 RID: 59728 RVA: 0x005B3FF5 File Offset: 0x005B21F5
		internal void IncrementTotalHNSCLookupInMemoryCacheMiss()
		{
			Interlocked.Increment(ref this.m_TotalHNSCLookupInMemoryCacheMiss);
		}

		// Token: 0x1700474A RID: 18250
		// (get) Token: 0x0600E951 RID: 59729 RVA: 0x005B4003 File Offset: 0x005B2203
		internal long TotalHNSCLookupFileSystemCacheHit
		{
			get
			{
				return this.m_TotalHNSCLookupFileSystemCacheHit;
			}
		}

		// Token: 0x0600E952 RID: 59730 RVA: 0x005B400B File Offset: 0x005B220B
		internal void IncrementTotalHNSCLookupFileSystemCacheHit()
		{
			Interlocked.Increment(ref this.m_TotalHNSCLookupFileSystemCacheHit);
		}

		// Token: 0x1700474B RID: 18251
		// (get) Token: 0x0600E953 RID: 59731 RVA: 0x005B4019 File Offset: 0x005B2219
		internal long TotalHNSCLookupFileSystemCacheMiss
		{
			get
			{
				return this.m_TotalHNSCLookupFileSystemCacheMiss;
			}
		}

		// Token: 0x0600E954 RID: 59732 RVA: 0x005B4021 File Offset: 0x005B2221
		internal void IncrementTotalHNSCLookupFileSystemCacheMiss()
		{
			Interlocked.Increment(ref this.m_TotalHNSCLookupFileSystemCacheMiss);
		}

		// Token: 0x1700474C RID: 18252
		// (get) Token: 0x0600E955 RID: 59733 RVA: 0x005B402F File Offset: 0x005B222F
		internal long TotalHNSCLookupDatabaseHit
		{
			get
			{
				return this.m_TotalHNSCLookupDatabaseHit;
			}
		}

		// Token: 0x0600E956 RID: 59734 RVA: 0x005B4037 File Offset: 0x005B2237
		internal void IncrementTotalHNSCLookupDatabaseHit()
		{
			Interlocked.Increment(ref this.m_TotalHNSCLookupDatabaseHit);
		}

		// Token: 0x1700474D RID: 18253
		// (get) Token: 0x0600E957 RID: 59735 RVA: 0x005B4045 File Offset: 0x005B2245
		internal long TotalHNSCLookupDatabaseMiss
		{
			get
			{
				return this.m_TotalHNSCLookupDatabaseMiss;
			}
		}

		// Token: 0x0600E958 RID: 59736 RVA: 0x005B404D File Offset: 0x005B224D
		internal void IncrementTotalHNSCLookupDatabaseMiss()
		{
			Interlocked.Increment(ref this.m_TotalHNSCLookupDatabaseMiss);
		}

		// Token: 0x04009296 RID: 37526
		private long m_TotalSiteIdLookupInMemoryCacheHit;

		// Token: 0x04009297 RID: 37527
		private long m_TotalSiteIdLookupInMemoryCacheMiss;

		// Token: 0x04009298 RID: 37528
		private long m_TotalSiteIdLookupFileSystemCacheHit;

		// Token: 0x04009299 RID: 37529
		private long m_TotalSiteIdLookupFileSystemCacheMiss;

		// Token: 0x0400929A RID: 37530
		private long m_TotalSiteIdLookupDatabaseHit;

		// Token: 0x0400929B RID: 37531
		private long m_TotalSiteIdLookupDatabaseMiss;

		// Token: 0x0400929C RID: 37532
		private long m_TotalWebAppIdLookupInMemoryCacheHit;

		// Token: 0x0400929D RID: 37533
		private long m_TotalWebAppIdLookupInMemoryCacheMiss;

		// Token: 0x0400929E RID: 37534
		private long m_TotalWebAppIdLookupFileSystemCacheHit;

		// Token: 0x0400929F RID: 37535
		private long m_TotalWebAppIdLookupFileSystemCacheMiss;

		// Token: 0x040092A0 RID: 37536
		private long m_TotalWebAppIdLookupDatabaseHit;

		// Token: 0x040092A1 RID: 37537
		private long m_TotalWebAppIdLookupDatabaseMiss;

		// Token: 0x040092A2 RID: 37538
		private long m_TotalHNSCLookupInMemoryCacheHit;

		// Token: 0x040092A3 RID: 37539
		private long m_TotalHNSCLookupInMemoryCacheMiss;

		// Token: 0x040092A4 RID: 37540
		private long m_TotalHNSCLookupFileSystemCacheHit;

		// Token: 0x040092A5 RID: 37541
		private long m_TotalHNSCLookupFileSystemCacheMiss;

		// Token: 0x040092A6 RID: 37542
		private long m_TotalHNSCLookupDatabaseHit;

		// Token: 0x040092A7 RID: 37543
		private long m_TotalHNSCLookupDatabaseMiss;
	}
}
