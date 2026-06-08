using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

internal sealed class ConsistentHashUriCollection : IDisposable
{
	public delegate IEnumerable<Uri> GetUris();

	private readonly ReaderWriterLockSlim m_lock = new ReaderWriterLockSlim();

	private StringConsistentHasher m_hasher;

	private DateTime m_expirationTime;

	private bool m_disposed;

	private const int c_lockTimeout = 5000;

	private const int c_consistentHasherNodes = 50;

	private const int c_expirationPeriodInSeconds = 600;

	private GetUris m_getUris;

	public ConsistentHashUriCollection(GetUris getUris)
	{
		m_getUris = getUris;
	}

	public Uri GetUri(string hashKey)
	{
		Uri result = null;
		if (!string.IsNullOrEmpty(hashKey) && EnsureValid() && m_lock.TryEnterReadLock(5000))
		{
			try
			{
				string bucketForItem = m_hasher.GetBucketForItem(hashKey);
				if (!string.IsNullOrEmpty(bucketForItem))
				{
					result = new Uri(bucketForItem);
					Log.TraceTag(1709969u, (LogCategory)684, Log.Level.Verbose, "ConsistentHashUriCollection got bucket {0} from the consistent hasher for key {1}", bucketForItem, hashKey);
				}
				else
				{
					Log.TraceTag(1709970u, (LogCategory)684, Log.Level.Warning, "ConsistentHashUriCollection did not get a valid bucket from the consistent hasher for key {0}", hashKey);
				}
			}
			finally
			{
				m_lock.ExitReadLock();
			}
		}
		return result;
	}

	public void RemoveUri(Uri uri)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		Log.TraceTag(1709971u, (LogCategory)684, Log.Level.Info, "Removing uri {0} from ConsistentHashUriCollection", uri.AbsoluteUri);
		if (!m_lock.TryEnterWriteLock(5000))
		{
			return;
		}
		try
		{
			if (m_hasher != null)
			{
				m_hasher.RemoveBucket(uri.AbsoluteUri);
			}
		}
		finally
		{
			m_lock.ExitWriteLock();
		}
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			if (m_lock != null)
			{
				m_lock.Dispose();
			}
			m_disposed = true;
			GC.SuppressFinalize(this);
		}
	}

	private bool EnsureValid()
	{
		if (m_hasher == null || !m_hasher.HasBuckets || m_expirationTime < DateTime.UtcNow)
		{
			if (m_lock.TryEnterWriteLock(5000))
			{
				try
				{
					if (m_hasher == null || !m_hasher.HasBuckets || m_expirationTime < DateTime.UtcNow)
					{
						Log.TraceTag(1709972u, (LogCategory)684, Log.Level.Verbose, "(Re)Populating hasher because it is {0}", (m_hasher == null) ? "initializing" : ((!m_hasher.HasBuckets) ? "empty" : "expired"));
						m_hasher = new StringConsistentHasher(50);
						List<string> list = new List<string>();
						foreach (Uri item in m_getUris())
						{
							list.Add(item.AbsoluteUri);
						}
						m_hasher.AddBuckets(list);
						m_expirationTime = DateTime.UtcNow.AddSeconds(600.0);
					}
				}
				finally
				{
					m_lock.ExitWriteLock();
				}
			}
			if (m_hasher == null || !m_hasher.HasBuckets || m_expirationTime < DateTime.UtcNow)
			{
				Log.TraceTag(1709973u, (LogCategory)684, Log.Level.Warning, "ConsistentHashUriCollection is not valid. {0}", (m_hasher == null) ? "Not initialized" : ((!m_hasher.HasBuckets) ? "Empty" : "Expired"));
				return false;
			}
		}
		return true;
	}
}
