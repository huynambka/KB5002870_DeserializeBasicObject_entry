using System;

namespace Microsoft.Office.Server.Search.Query.Ims.LoadBalancer;

public sealed class UnknownEndpointException : Exception
{
	public UnknownEndpointException(string message)
		: base(message)
	{
	}
}
