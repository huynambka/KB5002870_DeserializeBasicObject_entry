using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal class AsyncRequestState
{
	internal string SessionId { get; private set; }

	internal Guid CorrelationId { get; private set; }

	internal string WebMethodName { get; private set; }

	internal AsyncRequestState(string webMethodName)
		: this(null, ULS.CorrelationGetVisibleID(), webMethodName)
	{
	}

	internal AsyncRequestState(string sessionId, Guid correlationId, string webMethodName)
	{
		SessionId = sessionId;
		CorrelationId = correlationId;
		WebMethodName = webMethodName;
	}
}
