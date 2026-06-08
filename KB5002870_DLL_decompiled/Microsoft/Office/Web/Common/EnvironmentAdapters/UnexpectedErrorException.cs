using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class UnexpectedErrorException : IStorageException
{
	public UnexpectedErrorException(string s)
		: base(s)
	{
	}

	public UnexpectedErrorException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
