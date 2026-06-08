using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.ClickPredict;

[Serializable]
public class IncompatibleModelsException : Exception
{
	public IncompatibleModelsException()
	{
	}

	public IncompatibleModelsException(string message)
		: base(message)
	{
	}

	public IncompatibleModelsException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected IncompatibleModelsException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
