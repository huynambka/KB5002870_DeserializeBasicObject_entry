using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.ClickPredict;

[Serializable]
public class InvalidFeatureException : Exception
{
	public InvalidFeatureException()
	{
	}

	public InvalidFeatureException(string message)
		: base(message)
	{
	}

	public InvalidFeatureException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected InvalidFeatureException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
