using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Analytics;

[Serializable]
public class ServiceNotFoundException : Exception
{
	public ServiceNotFoundException()
	{
	}

	public ServiceNotFoundException(string msg)
		: base(msg)
	{
	}

	public ServiceNotFoundException(string msg, Exception inner)
		: base(msg, inner)
	{
	}

	protected ServiceNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
