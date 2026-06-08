using System;
using System.Runtime.Serialization;

namespace Microsoft.AnalysisServices;

[Serializable]
public class AmoException : Exception
{
	public AmoException()
	{
	}

	protected AmoException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public AmoException(string message)
		: base(message)
	{
	}

	public AmoException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
