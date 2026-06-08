using System;

namespace Microsoft.Office.Web.Common;

public class HttpRequestAsyncException : Exception
{
	public bool DomainDisallowed { get; set; }

	public HttpRequestAsyncException(string s)
		: base(s)
	{
	}

	public HttpRequestAsyncException(string s, Exception inner)
		: base(s, inner)
	{
	}

	public HttpRequestAsyncException(Exception inner)
		: base("HttpRequestAsync failure", inner)
	{
	}
}
