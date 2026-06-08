using System;
using System.Runtime.Serialization;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

[Serializable]
public class InvalidCollapseSpecException : Exception
{
	public InvalidCollapseSpecException()
	{
	}

	public InvalidCollapseSpecException(string message)
		: base(message)
	{
	}

	public InvalidCollapseSpecException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected InvalidCollapseSpecException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
