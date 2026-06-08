using System;
using System.Runtime.Serialization;

namespace Microsoft.AnalysisServices.Tabular;

[Serializable]
public class TomInternalException : TomException
{
	internal TomInternalException()
		: base(TomSR.Exception_InternalErrorOccured)
	{
	}

	internal TomInternalException(string debugMessage)
		: base(string.Format(TomSR.Exception_InternalErrorOccured))
	{
	}

	internal TomInternalException(string format, params object[] args)
		: this(string.Format(format, args))
	{
	}

	internal TomInternalException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
