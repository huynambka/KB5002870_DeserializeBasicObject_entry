using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.ConversionServices;

internal class Correlator : IDisposable
{
	private bool m_disposed;

	private bool m_started;

	internal Correlator(Guid guid)
	{
		Guid guid2 = ULS.CorrelationGet();
		if (guid2 != guid)
		{
			ULS.CorrelationStart(guid);
			m_started = true;
		}
	}

	internal Correlator(Ucid ucid)
		: this((Guid)ucid)
	{
	}

	internal Correlator()
		: this(Guid.NewGuid())
	{
	}

	protected virtual void Dispose(bool managed)
	{
		if (!m_disposed)
		{
			if (managed && m_started)
			{
				ULS.CorrelationEnd();
				m_started = false;
			}
			m_disposed = true;
		}
	}

	void IDisposable.Dispose()
	{
		Dispose(managed: true);
		GC.SuppressFinalize(this);
	}
}
