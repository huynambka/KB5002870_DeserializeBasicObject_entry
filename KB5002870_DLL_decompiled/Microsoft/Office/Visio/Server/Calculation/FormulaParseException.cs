using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.Calculation;

[Serializable]
public class FormulaParseException : Exception
{
	public FormulaParseException()
	{
	}

	public FormulaParseException(string message)
		: base(message)
	{
	}

	public FormulaParseException(string message, Exception exception)
		: base(message, exception)
	{
	}

	protected FormulaParseException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
