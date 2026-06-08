using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.ClickPredict;

[Serializable]
public class CompileFeaturesException : Exception
{
	public CompileFeaturesException()
	{
	}

	public CompileFeaturesException(string message)
		: base(message)
	{
	}

	public CompileFeaturesException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected CompileFeaturesException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
