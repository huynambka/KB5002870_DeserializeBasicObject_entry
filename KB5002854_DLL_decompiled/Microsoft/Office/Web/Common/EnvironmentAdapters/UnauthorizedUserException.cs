using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class UnauthorizedUserException : IStorageException
{
	public UnauthorizedUserException(string s)
		: base(s)
	{
	}

	public UnauthorizedUserException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
