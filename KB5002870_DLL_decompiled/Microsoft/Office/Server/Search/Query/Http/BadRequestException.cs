using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Http;

[Serializable]
public class BadRequestException : Exception
{
	public BadRequestException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected BadRequestException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public static BadRequestException WrapNewInvalidOperationException(string message)
	{
		InvalidOperationException inner = new InvalidOperationException(message);
		return new BadRequestException(message, inner);
	}
}
