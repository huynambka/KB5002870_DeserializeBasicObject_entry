using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal abstract class AsyncArgsWithCallback<T> : AsyncArgs where T : AsyncArgs
{
	private AsyncHandler<T> m_callback;

	private int m_callbackWasCalled;

	internal void OneTimeCallback(T args)
	{
		try
		{
			int num = Interlocked.Exchange(ref m_callbackWasCalled, 1);
			_ = 1;
			if (m_callback != null && num == 0)
			{
				try
				{
					m_callback(args);
					return;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(78239u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "AsyncArgsWithcallback.OneTimeCallback: There was an error when calling the callback on an async operation. Error was: {0}", ex);
					return;
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(78241u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "AsyncArgsWithcallback.OneTimeCallback: There was an error when trying to callback on an async operation. Error was: {0}", ex2);
			throw;
		}
	}

	internal void SetCallback(AsyncHandler<T> callback)
	{
		RuntimeHelpers.PrepareDelegate(callback);
		m_callback = callback;
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
		}
		finally
		{
			base.Dispose(disposing);
		}
	}
}
