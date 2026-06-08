using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

[Serializable]
public class DLPExpressLaneInvalidOperationException : DLPExpressLaneException
{
	internal DLPExpressLaneInvalidOperationException()
	{
	}

	internal DLPExpressLaneInvalidOperationException(string message)
		: base(message)
	{
	}

	internal DLPExpressLaneInvalidOperationException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected DLPExpressLaneInvalidOperationException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
