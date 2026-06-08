using System;
using System.Collections.Concurrent;
using System.Threading;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class BatchQueueNotification : IDisposable
{
	private static ConcurrentDictionary<int, BatchQueueNotification> s_batchQueueNotificationDictionary = new ConcurrentDictionary<int, BatchQueueNotification>();

	private IPlatformContext _context;

	private int _jobCount;

	private int _referenceCount;

	private int _ctorThreadId = Thread.CurrentThread.ManagedThreadId;

	private bool _disposed;

	public static BatchQueueNotification GetInstance(IPlatformContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		BatchQueueNotification orAdd = s_batchQueueNotificationDictionary.GetOrAdd(Thread.CurrentThread.ManagedThreadId, (int tid) => new BatchQueueNotification(context));
		ThrowHelper.ThrowIfDisposed(orAdd._disposed, "BatchQueueNotification");
		ThrowHelper.ThrowIfOnDifferentThread(orAdd._ctorThreadId, "BatchQueueNotification is not thread safe.");
		orAdd._referenceCount++;
		return orAdd;
	}

	public static BatchQueueNotification LookupInstance()
	{
		BatchQueueNotification value = null;
		if (s_batchQueueNotificationDictionary.TryGetValue(Thread.CurrentThread.ManagedThreadId, out value))
		{
			ThrowHelper.ThrowIfDisposed(value._disposed, "BatchQueueNotification");
			ThrowHelper.ThrowIfOnDifferentThread(value._ctorThreadId, "BatchQueueNotification is not thread safe.");
		}
		return value;
	}

	private BatchQueueNotification(IPlatformContext context)
	{
		_context = context;
	}

	public void AccumulateJobNotification(int jobCount)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "BatchQueueNotification");
		ThrowHelper.ThrowIfOnDifferentThread(_ctorThreadId, "BatchQueueNotification is not thread safe.");
		_jobCount += jobCount;
	}

	private void Dispose(bool disposing)
	{
		_referenceCount--;
		if (!_disposed && disposing && _referenceCount <= 0)
		{
			if (s_batchQueueNotificationDictionary.TryRemove(_ctorThreadId, out var _))
			{
				QueueUtils.NotifyJobsAvailableToQueueService(_context, _jobCount);
			}
			_disposed = true;
		}
	}

	public void Dispose()
	{
		ThrowHelper.ThrowIfOnDifferentThread(_ctorThreadId, "BatchQueueNotification is not thread safe.");
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
