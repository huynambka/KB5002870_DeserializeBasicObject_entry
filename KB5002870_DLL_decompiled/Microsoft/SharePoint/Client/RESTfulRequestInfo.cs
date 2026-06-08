using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;

namespace Microsoft.SharePoint.Client;

public sealed class RESTfulRequestInfo
{
	public Stream Body { get; private set; }

	public string Method { get; private set; }

	public string Path { get; private set; }

	public NameValueCollection QueryString { get; private set; }

	public IDictionary<string, string> Headers { get; private set; }

	public RESTfulRequestInfo(string method, string path, NameValueCollection queryString, IDictionary<string, string> headers, Stream body)
	{
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		if (queryString == null)
		{
			throw new ArgumentNullException("queryString");
		}
		if (headers == null)
		{
			throw new ArgumentNullException("headers");
		}
		if (body == null)
		{
			throw new ArgumentNullException("body");
		}
		Method = method;
		Path = path;
		QueryString = queryString;
		Headers = headers;
		Body = body;
	}
}
