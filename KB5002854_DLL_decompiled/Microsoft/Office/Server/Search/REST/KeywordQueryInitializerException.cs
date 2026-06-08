using System;

namespace Microsoft.Office.Server.Search.REST;

internal sealed class KeywordQueryInitializerException : Exception
{
	public KeywordQueryInitializerException()
	{
	}

	public KeywordQueryInitializerException(string message)
		: base(message)
	{
	}

	public KeywordQueryInitializerException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
