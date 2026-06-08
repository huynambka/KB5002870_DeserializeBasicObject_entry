using System;
using System.Runtime.Serialization;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;

public class ParseException : Exception
{
	public int Position { get; set; }

	public ParseException()
	{
		Position = -1;
	}

	public ParseException(string msg)
		: base(msg)
	{
		Position = -1;
	}

	public ParseException(int pos, string msg)
		: base($"syntax error at position {pos}, {msg}")
	{
		Position = pos;
	}

	public ParseException(string msg, Exception innerException)
		: base(msg, innerException)
	{
		Position = -1;
	}

	public ParseException(SerializationInfo serInfo, StreamingContext ctx)
		: base(serInfo, ctx)
	{
		Position = -1;
	}
}
