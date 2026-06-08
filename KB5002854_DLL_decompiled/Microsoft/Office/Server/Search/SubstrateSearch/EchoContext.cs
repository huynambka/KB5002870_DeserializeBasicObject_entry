using System;
using System.Threading;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class EchoContext<T>
{
	internal T Parameters { get; private set; }

	internal ExecutionContext ExecutionContext { get; private set; }

	internal SPServiceContext SPServiceContext { get; private set; }

	internal Guid CorrelationId { get; private set; }

	internal EchoContext(T parameters, ExecutionContext executionContext, SPServiceContext serviceContext, Guid correlationId)
	{
		Parameters = parameters;
		ExecutionContext = executionContext;
		SPServiceContext = serviceContext;
		CorrelationId = correlationId;
	}
}
