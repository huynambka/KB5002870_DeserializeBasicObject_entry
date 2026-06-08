using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class CheckUserAccessException : IStorageException
{
	public CheckUserAccessException(string s)
		: base(s)
	{
	}

	public CheckUserAccessException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
