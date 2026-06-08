using System;

namespace Microsoft.SharePoint.Utilities;

internal class DisposableUpgradeSemaphore : IDisposable
{
	private static class SingletonQueuedSemaphore
	{
		private static volatile QueuedSemaphore _queuedSemaphore;

		private static readonly object _syncRoot = new object();

		public static QueuedSemaphore Instance
		{
			get
			{
				if (_queuedSemaphore == null)
				{
					lock (_syncRoot)
					{
						if (_queuedSemaphore == null)
						{
							_queuedSemaphore = new QueuedSemaphore(0, 1);
						}
					}
				}
				return _queuedSemaphore;
			}
		}
	}

	public const int MaxAllowed = 1;

	private bool _inSemaphore;

	private bool _disposed;

	public bool Enter()
	{
		if (_disposed)
		{
			throw new InvalidOperationException("You are trying to use an upgrade semaphore that has been disposed.");
		}
		_inSemaphore = SingletonQueuedSemaphore.Instance.WaitOne(250);
		return _inSemaphore;
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			if (_inSemaphore)
			{
				SingletonQueuedSemaphore.Instance.Release();
			}
			_inSemaphore = false;
			_disposed = true;
		}
	}
}
