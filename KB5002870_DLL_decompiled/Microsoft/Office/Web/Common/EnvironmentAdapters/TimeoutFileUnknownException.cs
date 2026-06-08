using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class TimeoutFileUnknownException : FileUnknownException
{
	public TimeoutFileUnknownException()
	{
	}

	public TimeoutFileUnknownException(string s)
		: base(s)
	{
	}

	public TimeoutFileUnknownException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
