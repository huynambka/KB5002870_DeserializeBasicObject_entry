using System;
using System.Collections.Generic;
using Cobalt;

namespace Microsoft.SharePoint
{
	// Token: 0x02001461 RID: 5217
	internal class SeedingBlobs
	{
		// Token: 0x0600D254 RID: 53844 RVA: 0x00537DE0 File Offset: 0x00535FE0
		public void Configure(PrefetchResult prefetchResult)
		{
			switch (prefetchResult)
			{
			case PrefetchResult.None:
				return;
			case PrefetchResult.HasAllPrefetchBlobs:
				this.ExcludeFilter = new BlobTagExcludeFilter?(BlobTagExcludeFilter.ExcludeLeafOrOdbData);
				return;
			case PrefetchResult.HasFullStore:
				this.ExcludeFilter = new BlobTagExcludeFilter?(BlobTagExcludeFilter.None);
				return;
			}
			throw new NotSupportedException("Not supported prefetching configuration.");
		}

		// Token: 0x1700401C RID: 16412
		// (get) Token: 0x0600D255 RID: 53845 RVA: 0x00537E2C File Offset: 0x0053602C
		public int Count
		{
			get
			{
				if (this.m_seedList != null)
				{
					return this.m_seedList.Count;
				}
				return 0;
			}
		}

		// Token: 0x1700401D RID: 16413
		// (get) Token: 0x0600D256 RID: 53846 RVA: 0x00537E43 File Offset: 0x00536043
		// (set) Token: 0x0600D257 RID: 53847 RVA: 0x00537E4B File Offset: 0x0053604B
		public BlobTagExcludeFilter? ExcludeFilter { get; private set; }

		// Token: 0x0600D258 RID: 53848 RVA: 0x00537E74 File Offset: 0x00536074
		public bool AddBlob(HostBlobStore.Blob hostBlob)
		{
			int count = this.m_seedList.Count;
			int num = this.m_seedList.FindIndex((HostBlobStore.Blob x) => x.HostBlobId == hostBlob.HostBlobId);
			if (num == -1)
			{
				this.m_seedList.Add(hostBlob);
			}
			else if (this.m_seedList[num].Bsn < hostBlob.Bsn)
			{
				this.m_seedList.RemoveAt(num);
				this.m_seedList.Add(hostBlob);
			}
			if (this.m_maxBsn < hostBlob.Bsn)
			{
				this.m_maxBsn = hostBlob.Bsn;
			}
			return this.m_seedList.Count > count;
		}

		// Token: 0x0600D259 RID: 53849 RVA: 0x00537F36 File Offset: 0x00536136
		public IEnumerable<HostBlobStore.Blob> GetBlobs()
		{
			return this.m_seedList;
		}

		// Token: 0x0600D25A RID: 53850 RVA: 0x00537F3E File Offset: 0x0053613E
		public ulong GetMaxBsn()
		{
			return this.m_maxBsn;
		}

		// Token: 0x040085B7 RID: 34231
		private List<HostBlobStore.Blob> m_seedList = new List<HostBlobStore.Blob>();

		// Token: 0x040085B8 RID: 34232
		private ulong m_maxBsn;
	}
}
