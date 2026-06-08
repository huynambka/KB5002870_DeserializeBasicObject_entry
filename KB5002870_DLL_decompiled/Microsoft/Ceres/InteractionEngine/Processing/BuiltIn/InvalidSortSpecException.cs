using System;
using System.Runtime.Serialization;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

[Serializable]
public class InvalidSortSpecException : Exception
{
	public InvalidSortSpecException()
	{
	}

	public InvalidSortSpecException(string message)
		: base(message)
	{
	}

	public InvalidSortSpecException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected InvalidSortSpecException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
