using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.PageInstrumentation
{
	// Token: 0x020038CB RID: 14539
	internal class PageImpressionListBloomCache : IPageImpressionListCache
	{
		// Token: 0x06021ADE RID: 137950 RVA: 0x00BBE09C File Offset: 0x00BBC29C
		internal PageImpressionListBloomCache()
		{
			this.bloomFilter = new BloomFilter<PageImpressionListBloomCache.PageImpressionCacheEntry>(2400000);
			if (this.bloomFilter != null)
			{
				ULS.SendTraceTag(3287246U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Page impression list cache bloom filter initialized with {0} bits and false-positive probability {1:F10}", new object[]
				{
					this.bloomFilter.M,
					this.bloomFilter.FalsePositiveProbability(100000)
				});
			}
		}

		// Token: 0x06021ADF RID: 137951 RVA: 0x00BBE11C File Offset: 0x00BBC31C
		private void DropCache()
		{
			this.bloomFilter.Clear();
			this.itemsInFilter = 0;
			ULS.SendTraceTag(3287247U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Page impression list cache bloom filter exceeded its limit of {0} items and reset.", new object[] { 100000 });
		}

		// Token: 0x06021AE0 RID: 137952 RVA: 0x00BBE168 File Offset: 0x00BBC368
		public bool NeedLogging(byte[] listHash)
		{
			bool flag2;
			lock (this.cacheLock)
			{
				PageImpressionListBloomCache.PageImpressionCacheEntry pageImpressionCacheEntry = new PageImpressionListBloomCache.PageImpressionCacheEntry();
				pageImpressionCacheEntry.listHash = listHash;
				if (this.bloomFilter.Query(pageImpressionCacheEntry))
				{
					flag2 = false;
				}
				else
				{
					if (this.itemsInFilter >= 100000)
					{
						this.DropCache();
					}
					this.itemsInFilter++;
					this.bloomFilter.Add(pageImpressionCacheEntry);
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x0401B15C RID: 110940
		private const int cacheMaxSize = 100000;

		// Token: 0x0401B15D RID: 110941
		private const int bitsPerItem = 24;

		// Token: 0x0401B15E RID: 110942
		private object cacheLock = new object();

		// Token: 0x0401B15F RID: 110943
		private int itemsInFilter;

		// Token: 0x0401B160 RID: 110944
		private BloomFilter<PageImpressionListBloomCache.PageImpressionCacheEntry> bloomFilter;

		// Token: 0x020038CC RID: 14540
		internal class PageImpressionCacheEntry
		{
			// Token: 0x06021AE1 RID: 137953 RVA: 0x00BBE1F4 File Offset: 0x00BBC3F4
			public override int GetHashCode()
			{
				if (!this.hashComputed)
				{
					this.hashComputed = true;
					if (this.listHash != null)
					{
						this.hash = 17;
						for (int i = 0; i < this.listHash.Length; i++)
						{
							this.hash += 31 * this.hash + (int)this.listHash[i];
						}
					}
					else
					{
						this.hash = 0;
					}
				}
				return this.hash;
			}

			// Token: 0x0401B161 RID: 110945
			public byte[] listHash;

			// Token: 0x0401B162 RID: 110946
			private bool hashComputed;

			// Token: 0x0401B163 RID: 110947
			private int hash;
		}
	}
}
