using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.WebServices;

public class ChameleonFacadeTimeout : IDisposable
{
	private ChameleonFacade facade;

	public ChameleonFacadeTimeout(ChameleonFacade facade, TimeSpan timeout)
	{
		this.facade = facade;
		this.facade.Timeout = (int)timeout.TotalMilliseconds;
		ULS.SendTraceTag(24421251u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: Using timeout [{0}] ms", this.facade.Timeout);
	}

	public void Dispose()
	{
		facade.Timeout = -1;
	}
}
