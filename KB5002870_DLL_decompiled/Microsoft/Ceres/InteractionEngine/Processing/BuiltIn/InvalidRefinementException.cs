using System;
using System.Runtime.Serialization;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

[Serializable]
public class InvalidRefinementException : Exception
{
	public InvalidRefinementException()
	{
	}

	public InvalidRefinementException(string message)
		: base(message)
	{
	}

	public InvalidRefinementException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected InvalidRefinementException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
