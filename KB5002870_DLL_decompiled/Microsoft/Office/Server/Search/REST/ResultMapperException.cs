using System;

namespace Microsoft.Office.Server.Search.REST;

internal sealed class ResultMapperException : Exception
{
	public ResultMapperException()
	{
	}

	public ResultMapperException(string message)
		: base(message)
	{
	}
}
