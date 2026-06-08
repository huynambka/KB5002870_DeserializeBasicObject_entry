using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
public class PluggableAccessCheckException : Exception
{
	public PluggableAccessCheckException()
	{
	}

	public PluggableAccessCheckException(string message)
		: base(message)
	{
	}

	public PluggableAccessCheckException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected PluggableAccessCheckException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
