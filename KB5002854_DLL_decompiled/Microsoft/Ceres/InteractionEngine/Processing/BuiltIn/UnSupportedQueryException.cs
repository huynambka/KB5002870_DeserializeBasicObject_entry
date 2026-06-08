using System;
using System.Runtime.Serialization;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

[Serializable]
public class UnSupportedQueryException : Exception
{
	public UnSupportedQueryException()
	{
	}

	public UnSupportedQueryException(string message)
		: base(message)
	{
	}

	public UnSupportedQueryException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected UnSupportedQueryException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
