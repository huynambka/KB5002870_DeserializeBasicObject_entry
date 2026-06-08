using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class WopiBadRequestException : FileUnknownException
{
	public WopiBadRequestException()
	{
	}

	public WopiBadRequestException(string s)
		: base(s)
	{
	}

	public WopiBadRequestException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
