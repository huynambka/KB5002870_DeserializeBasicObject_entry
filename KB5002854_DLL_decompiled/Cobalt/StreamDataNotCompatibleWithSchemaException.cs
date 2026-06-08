using System;

namespace Cobalt;

public class StreamDataNotCompatibleWithSchemaException : Exception
{
	public StreamDataNotCompatibleWithSchemaException()
	{
	}

	public StreamDataNotCompatibleWithSchemaException(string message)
		: base(message)
	{
	}
}
