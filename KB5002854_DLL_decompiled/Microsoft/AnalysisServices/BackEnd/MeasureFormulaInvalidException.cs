using System;
using System.Runtime.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[Serializable]
public class MeasureFormulaInvalidException : Exception
{
	public MeasureFormulaInvalidException()
	{
	}

	public MeasureFormulaInvalidException(string message)
		: base(message)
	{
	}

	public MeasureFormulaInvalidException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected MeasureFormulaInvalidException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
