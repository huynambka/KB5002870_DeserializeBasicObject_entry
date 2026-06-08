using System;
using System.Runtime.Serialization;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.Offlining;

[Serializable]
public sealed class InvalidTokenForViewException : RuntimeException
{
	public InvalidTokenForViewException()
	{
	}

	public InvalidTokenForViewException(string message)
		: base(message)
	{
	}

	public InvalidTokenForViewException(string message, Exception inner)
		: base(message, inner)
	{
	}

	private InvalidTokenForViewException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
