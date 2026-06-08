using System;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Library;

internal sealed class SetCorrelationUidMonitor : IDisposable
{
	private bool _correlationStarted;

	private bool disposed;

	public Guid CorrelationUid { get; private set; }

	public SetCorrelationUidMonitor(Guid correlationUid)
	{
		CorrelationUid = correlationUid;
		Guid guid = ULS.CorrelationGetVisibleID();
		if (guid != CorrelationUid)
		{
			ULS.CorrelationStart(CorrelationUid);
			_correlationStarted = true;
		}
	}

	private void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing && _correlationStarted)
			{
				ULS.CorrelationEnd();
			}
			disposed = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
