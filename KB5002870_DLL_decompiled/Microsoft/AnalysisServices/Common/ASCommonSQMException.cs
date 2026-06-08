using System;
using System.Runtime.Serialization;

namespace Microsoft.AnalysisServices.Common;

[Serializable]
internal class ASCommonSQMException : Exception
{
	internal ASCommonSQMException()
	{
	}

	internal ASCommonSQMException(string message)
		: base(message)
	{
	}

	internal ASCommonSQMException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected ASCommonSQMException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
