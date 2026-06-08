using System;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class EngineLock : IDisposable
{
	private bool disposed;

	internal EventHandler Disposing;

	internal EngineLock()
	{
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposing && !disposed)
		{
			disposed = true;
			if (Disposing != null)
			{
				Disposing(this, EventArgs.Empty);
			}
		}
	}

	~EngineLock()
	{
	}
}
