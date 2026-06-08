using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Office.Server.Search.Query;

internal sealed class PagingCookieCache
{
	private const int LockTimeout = 100000;

	private static PagingCookieCache instance = new PagingCookieCache();

	private ReaderWriterLock rwLock = new ReaderWriterLock();

	private IDictionary<int, PagingCookie> cookiesByThread = new Dictionary<int, PagingCookie>();

	public static PagingCookieCache Instance => instance;

	public PagingCookie PagingCookie
	{
		get
		{
			rwLock.AcquireReaderLock(100000);
			try
			{
				PagingCookie value = null;
				cookiesByThread.TryGetValue(Thread.CurrentThread.ManagedThreadId, out value);
				if (value == null)
				{
					value = new PagingCookie();
				}
				LockCookie lockCookie = rwLock.UpgradeToWriterLock(100000);
				try
				{
					cookiesByThread[Thread.CurrentThread.ManagedThreadId] = value;
				}
				finally
				{
					rwLock.DowngradeFromWriterLock(ref lockCookie);
				}
				return value;
			}
			finally
			{
				rwLock.ReleaseReaderLock();
			}
		}
		set
		{
			rwLock.AcquireWriterLock(100000);
			try
			{
				cookiesByThread[Thread.CurrentThread.ManagedThreadId] = value;
			}
			finally
			{
				rwLock.ReleaseWriterLock();
			}
		}
	}

	private PagingCookieCache()
	{
	}
}
