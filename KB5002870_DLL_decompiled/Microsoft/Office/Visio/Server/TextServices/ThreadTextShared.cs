using System;
using Microsoft.Office.Visio.Utility;

namespace Microsoft.Office.Visio.Server.TextServices;

internal sealed class ThreadTextShared : IDisposable
{
	private MThreadTextShared threadTextShared;

	private bool isDisposed;

	public ThreadTextShared()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		threadTextShared = new MThreadTextShared();
	}

	public void Dispose()
	{
		try
		{
			if (!isDisposed && threadTextShared != null)
			{
				threadTextShared.Shutdown();
				threadTextShared.Dispose();
				threadTextShared = null;
			}
		}
		finally
		{
			isDisposed = true;
			GC.SuppressFinalize(this);
		}
	}
}
