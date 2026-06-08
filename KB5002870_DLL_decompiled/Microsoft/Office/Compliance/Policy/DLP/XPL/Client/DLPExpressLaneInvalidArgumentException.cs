using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

[Serializable]
public class DLPExpressLaneInvalidArgumentException : DLPExpressLaneException
{
	internal DLPExpressLaneInvalidArgumentException()
	{
	}

	internal DLPExpressLaneInvalidArgumentException(string message)
		: base(message)
	{
	}

	internal DLPExpressLaneInvalidArgumentException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected DLPExpressLaneInvalidArgumentException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
