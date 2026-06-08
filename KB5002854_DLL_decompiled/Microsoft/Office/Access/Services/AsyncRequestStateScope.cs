using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal class AsyncRequestStateScope : IDisposable
{
	internal AsyncRequestStateScope(AsyncRequestState state)
	{
		ULS.CorrelationStart(state.CorrelationId);
		ULSUtilities.LogSessionId(state.SessionId);
		ULSUtilities.LogWebMethodName(state.WebMethodName);
		ULSUtilities.LogCurrentUserName();
	}

	public virtual void Dispose()
	{
		ULS.CorrelationEnd();
	}
}
