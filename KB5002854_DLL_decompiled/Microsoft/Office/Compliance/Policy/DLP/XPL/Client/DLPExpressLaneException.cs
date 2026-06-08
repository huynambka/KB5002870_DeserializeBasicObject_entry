using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

[Serializable]
public class DLPExpressLaneException : Exception
{
	public DLPExpressLaneException()
	{
	}

	public DLPExpressLaneException(string message)
		: base(message)
	{
	}

	public DLPExpressLaneException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected DLPExpressLaneException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
