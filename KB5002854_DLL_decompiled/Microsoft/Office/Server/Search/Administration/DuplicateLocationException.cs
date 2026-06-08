using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
public class DuplicateLocationException : Exception
{
	public DuplicateLocationException()
	{
	}

	public DuplicateLocationException(string message)
		: base(message)
	{
	}

	public DuplicateLocationException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public DuplicateLocationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
