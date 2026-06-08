using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Http;

[Serializable]
public class MethodNotFoundException : Exception
{
	public MethodNotFoundException(string message)
		: base(message)
	{
	}

	protected MethodNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
