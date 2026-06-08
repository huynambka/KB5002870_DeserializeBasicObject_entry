using System;
using System.Runtime.Serialization;

namespace Microsoft.AnalysisServices.Xmla;

[Serializable]
public sealed class ResponseFormatException : Exception
{
	internal ResponseFormatException(Exception e)
		: base(XmlaSR.UnknownServerResponseFormat, e)
	{
	}

	internal ResponseFormatException(string message, string debugMessage)
		: base(GetExceptionMessage(message, debugMessage))
	{
	}

	internal ResponseFormatException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	internal ResponseFormatException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	private static string GetExceptionMessage(string message, string debugMessage)
	{
		return message;
	}
}
