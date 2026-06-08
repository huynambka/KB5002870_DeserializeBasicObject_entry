using System;
using System.Runtime.Serialization;

namespace Microsoft.AnalysisServices;

[Serializable]
public sealed class ResponseFormatException : AmoException
{
	internal ResponseFormatException(Exception e)
		: base(XmlaSR.UnknownServerResponseFormat, e)
	{
	}

	public ResponseFormatException(string message)
		: base(message)
	{
	}

	internal ResponseFormatException(string message, string debugMessage)
		: base(GetExceptionMessage(message, debugMessage))
	{
	}

	public ResponseFormatException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private ResponseFormatException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	private static string GetExceptionMessage(string message, string debugMessage)
	{
		return message;
	}
}
