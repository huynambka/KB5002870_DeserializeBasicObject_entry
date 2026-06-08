using System;

namespace Cobalt;

[Serializable]
public class ErrorExceptionTag : ErrorException
{
	public ErrorExceptionTag(uint tag, Error error)
		: base(error, tag)
	{
	}

	public ErrorExceptionTag(uint tag, Error error, Exception innerException)
		: base(error, innerException, tag)
	{
	}

	public ErrorExceptionTag(uint tag, ErrorValue errorValue)
		: base(errorValue, tag)
	{
	}

	public ErrorExceptionTag(uint tag, ErrorValue errorValue, string message)
		: base(errorValue, message, tag)
	{
	}
}
