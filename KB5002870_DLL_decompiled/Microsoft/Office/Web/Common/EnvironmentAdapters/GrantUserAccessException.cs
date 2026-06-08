using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class GrantUserAccessException : IStorageException
{
	public GrantUserAccessException(string s)
		: base(s)
	{
	}

	public GrantUserAccessException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
