using System;

namespace Microsoft.Office.Web.Common;

public sealed class MonitoredScope : IDisposable
{
	private IDisposable _innerScope;

	private bool _disposed;

	public MonitoredScope(IDisposable innerScope)
	{
		_innerScope = innerScope;
	}

	~MonitoredScope()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing && _innerScope != null)
			{
				_innerScope.Dispose();
			}
			_innerScope = null;
			_disposed = true;
		}
	}
}
