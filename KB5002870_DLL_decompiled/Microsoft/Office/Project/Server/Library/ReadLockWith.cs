using System;
using System.Threading;

namespace Microsoft.Office.Project.Server.Library;

internal class ReadLockWith : IDisposable
{
	private ReaderWriterLockSlim _rwlSlim;

	private bool _disposed;

	public ReadLockWith(ReaderWriterLockSlim rwlSlim)
	{
		_rwlSlim = rwlSlim;
		_rwlSlim.EnterReadLock();
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing)
			{
				_rwlSlim.ExitReadLock();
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
