using System;
using System.Runtime.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[Serializable]
public class MeasureDescriptionInvalidException : Exception
{
	public MeasureDescriptionInvalidException()
	{
	}

	public MeasureDescriptionInvalidException(string message)
		: base(message)
	{
	}

	public MeasureDescriptionInvalidException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected MeasureDescriptionInvalidException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public MeasureDescriptionInvalidException(Exception inner)
		: base(StorageSR.MeasureDescriptionInvalidException_Message, inner)
	{
	}
}
