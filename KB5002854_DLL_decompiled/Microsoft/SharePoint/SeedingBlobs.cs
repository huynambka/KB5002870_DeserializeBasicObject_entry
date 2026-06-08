using System;
using System.Collections.Generic;
using Cobalt;

namespace Microsoft.SharePoint;

internal class SeedingBlobs
{
	private List<HostBlobStore.Blob> m_seedList = new List<HostBlobStore.Blob>();

	private ulong m_maxBsn;

	public int Count
	{
		get
		{
			if (m_seedList != null)
			{
				return m_seedList.Count;
			}
			return 0;
		}
	}

	public BlobTagExcludeFilter? ExcludeFilter { get; private set; }

	public void Configure(PrefetchResult prefetchResult)
	{
		switch (prefetchResult)
		{
		case PrefetchResult.HasFullStore:
			ExcludeFilter = BlobTagExcludeFilter.None;
			break;
		case PrefetchResult.HasAllPrefetchBlobs:
			ExcludeFilter = BlobTagExcludeFilter.ExcludeLeafOrOdbData;
			break;
		default:
			throw new NotSupportedException("Not supported prefetching configuration.");
		case PrefetchResult.None:
			break;
		}
	}

	public bool AddBlob(HostBlobStore.Blob hostBlob)
	{
		int count = m_seedList.Count;
		int num = m_seedList.FindIndex((HostBlobStore.Blob x) => x.HostBlobId == hostBlob.HostBlobId);
		if (num == -1)
		{
			m_seedList.Add(hostBlob);
		}
		else if (m_seedList[num].Bsn < hostBlob.Bsn)
		{
			m_seedList.RemoveAt(num);
			m_seedList.Add(hostBlob);
		}
		if (m_maxBsn < hostBlob.Bsn)
		{
			m_maxBsn = hostBlob.Bsn;
		}
		return m_seedList.Count > count;
	}

	public IEnumerable<HostBlobStore.Blob> GetBlobs()
	{
		return m_seedList;
	}

	public ulong GetMaxBsn()
	{
		return m_maxBsn;
	}
}
