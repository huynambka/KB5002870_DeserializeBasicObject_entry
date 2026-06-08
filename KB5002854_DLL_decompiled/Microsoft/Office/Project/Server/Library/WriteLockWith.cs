using System;
using System.Threading;

namespace Microsoft.Office.Project.Server.Library;

internal class WriteLockWith : IDisposable
{
	private ReaderWriterLockSlim _rwlSlim;

	private bool _disposed;

	public WriteLockWith(ReaderWriterLockSlim rwlSlim)
	{
		_rwlSlim = rwlSlim;
		_rwlSlim.EnterWriteLock();
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing)
			{
				_rwlSlim.ExitWriteLock();
			}
			_disposed = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
