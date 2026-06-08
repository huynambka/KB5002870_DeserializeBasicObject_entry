using System;
using System.Threading;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class GeminiAdomdCommand : IDisposable
{
	private bool disposed;

	private static Semaphore connectionSemaphore = new Semaphore(1, 1);

	public GeminiAdomdCommand()
	{
		connectionSemaphore.WaitOne();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing)
			{
				connectionSemaphore.Release(1);
			}
			disposed = true;
		}
	}
}
