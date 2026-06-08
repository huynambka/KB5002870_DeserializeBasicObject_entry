using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class WopiUserUnauthorizedException : FileUnknownException
{
	public WopiUserUnauthorizedException()
	{
	}

	public WopiUserUnauthorizedException(string s)
		: base(s)
	{
	}

	public WopiUserUnauthorizedException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
