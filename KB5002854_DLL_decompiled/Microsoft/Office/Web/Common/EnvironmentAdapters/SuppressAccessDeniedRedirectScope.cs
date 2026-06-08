using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public sealed class SuppressAccessDeniedRedirectScope : IDisposable
{
	private IDisposable _innerScope;

	private bool _disposed;

	public SuppressAccessDeniedRedirectScope(IDisposable innerScope)
	{
		_innerScope = innerScope;
	}

	~SuppressAccessDeniedRedirectScope()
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
