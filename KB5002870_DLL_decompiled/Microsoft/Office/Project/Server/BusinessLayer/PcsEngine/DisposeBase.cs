using System;
using System.Diagnostics;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal abstract class DisposeBase : IDisposable
{
	private bool m_fDisposed;

	private StackTrace m_disposeStack;

	public void Dispose()
	{
		Dispose(fDisposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool fDisposing)
	{
		if (!m_fDisposed)
		{
			if (fDisposing)
			{
				DisposeManaged();
			}
			DisposeUnmanaged();
			if (FShowStackIfDisposedAndAccessed() && m_disposeStack == null)
			{
				m_disposeStack = new StackTrace();
			}
			m_fDisposed = true;
		}
	}

	public static void DisposeMember<T>(ref T obj) where T : class, IDisposable
	{
		if (obj != null)
		{
			IDisposable disposable = obj;
			obj = null;
			disposable.Dispose();
		}
	}

	~DisposeBase()
	{
		Dispose(fDisposing: false);
	}

	protected virtual void DisposeManaged()
	{
	}

	protected virtual void DisposeUnmanaged()
	{
	}

	protected virtual bool FShowStackIfDisposedAndAccessed()
	{
		return false;
	}

	protected void ValidateNotDisposed()
	{
		if (m_fDisposed)
		{
			if (FShowStackIfDisposedAndAccessed())
			{
				throw new ObjectDisposedException(string.Format(CultureInfo.InvariantCulture, "ERROR: {0} - Already disposed by {1}", new object[2]
				{
					GetType().ToString(),
					(m_disposeStack == null) ? "" : m_disposeStack.ToString()
				}));
			}
			throw new ObjectDisposedException(GetType().ToString());
		}
	}
}
