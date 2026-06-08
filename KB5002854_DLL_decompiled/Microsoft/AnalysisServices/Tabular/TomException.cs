using System;
using System.Runtime.Serialization;

namespace Microsoft.AnalysisServices.Tabular;

[Serializable]
public class TomException : AmoException
{
	internal TomException()
	{
	}

	internal TomException(string message)
		: base(message)
	{
	}

	internal TomException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	internal TomException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
