using System;
using System.Threading;

namespace Microsoft.Office.Project.Server.Library;

internal class UpgradeableReadLockWith : IDisposable
{
	private ReaderWriterLockSlim _rwlSlim;

	private bool _disposed;

	public UpgradeableReadLockWith(ReaderWriterLockSlim rwlSlim)
	{
		_rwlSlim = rwlSlim;
		_rwlSlim.EnterUpgradeableReadLock();
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing)
			{
				_rwlSlim.ExitUpgradeableReadLock();
			}
			_disposed = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}
}
