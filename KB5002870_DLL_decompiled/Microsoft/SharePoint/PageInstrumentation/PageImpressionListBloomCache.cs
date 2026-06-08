using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.PageInstrumentation;

internal class PageImpressionListBloomCache : IPageImpressionListCache
{
	internal class PageImpressionCacheEntry
	{
		public byte[] listHash;

		private bool hashComputed;

		private int hash;

		public override int GetHashCode()
		{
			if (!hashComputed)
			{
				hashComputed = true;
				if (listHash != null)
				{
					hash = 17;
					for (int i = 0; i < listHash.Length; i++)
					{
						hash += 31 * hash + listHash[i];
					}
				}
				else
				{
					hash = 0;
				}
			}
			return hash;
		}
	}

	private const int cacheMaxSize = 100000;

	private const int bitsPerItem = 24;

	private object cacheLock = new object();

	private int itemsInFilter;

	private BloomFilter<PageImpressionCacheEntry> bloomFilter;

	internal PageImpressionListBloomCache()
	{
		bloomFilter = new BloomFilter<PageImpressionCacheEntry>(2400000);
		if (bloomFilter != null)
		{
			ULS.SendTraceTag(3287246u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Page impression list cache bloom filter initialized with {0} bits and false-positive probability {1:F10}", bloomFilter.M, bloomFilter.FalsePositiveProbability(100000));
		}
	}

	private void DropCache()
	{
		bloomFilter.Clear();
		itemsInFilter = 0;
		ULS.SendTraceTag(3287247u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Page impression list cache bloom filter exceeded its limit of {0} items and reset.", 100000);
	}

	public bool NeedLogging(byte[] listHash)
	{
		lock (cacheLock)
		{
			PageImpressionCacheEntry pageImpressionCacheEntry = new PageImpressionCacheEntry();
			pageImpressionCacheEntry.listHash = listHash;
			if (bloomFilter.Query(pageImpressionCacheEntry))
			{
				return false;
			}
			if (itemsInFilter >= 100000)
			{
				DropCache();
			}
			itemsInFilter++;
			bloomFilter.Add(pageImpressionCacheEntry);
			return true;
		}
	}
}
