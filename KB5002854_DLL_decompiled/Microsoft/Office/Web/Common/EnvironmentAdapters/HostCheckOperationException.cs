using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class HostCheckOperationException : FileUnknownException
{
	public int HttpStatusCode { get; private set; }

	public HostCheckOperationException()
	{
	}

	public HostCheckOperationException(string s, int httpStatusCode)
		: base(s)
	{
		HttpStatusCode = httpStatusCode;
	}

	public HostCheckOperationException(string s, Exception inner)
		: base(s, inner)
	{
	}

	public HostCheckOperationException(string s, int httpStatusCode, Exception inner)
		: base(s, inner)
	{
		HttpStatusCode = httpStatusCode;
	}
}
