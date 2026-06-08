using System;

namespace Microsoft.Spatial;

public class ParseErrorException : Exception
{
	public ParseErrorException()
	{
	}

	public ParseErrorException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public ParseErrorException(string message)
		: base(message)
	{
	}
}
