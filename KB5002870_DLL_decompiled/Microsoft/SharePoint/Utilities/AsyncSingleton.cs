using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class AsyncSingleton<TDerived> where TDerived : new()
{
	private static Timer m_createSingletonTimer = new Timer(ThreadProcCreateSingleton, null, 0, -1);

	public static TDerived Singleton { get; private set; }

	protected AsyncSingleton()
	{
	}

	private static void ThreadProcCreateSingleton(object state)
	{
		try
		{
			if (Singleton == null)
			{
				ULS.SendTraceTag(17363743u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "{0}: Attempting start", typeof(TDerived).Name);
				TDerived singleton = new TDerived();
				Singleton = singleton;
				ULS.SendTraceTag(17363744u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "{0}: Start success", typeof(TDerived).Name);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17363745u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "{0}: Failed to start with error: {1}", typeof(TDerived).Name, ex);
			m_createSingletonTimer.Change(15000, -1);
		}
	}
}
