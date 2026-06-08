using System;
using System.Collections.Generic;
using System.IO;
using System.Net;

namespace AngleSharp.Network.Default;

public sealed class Response : IResponse, IDisposable
{
	public HttpStatusCode StatusCode { get; set; }

	public Url Address { get; set; }

	public IDictionary<string, string> Headers { get; set; }

	public Stream Content { get; set; }

	public Response()
	{
		Headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		StatusCode = HttpStatusCode.Accepted;
	}

	void IDisposable.Dispose()
	{
		if (Content != null)
		{
			Content.Dispose();
		}
		Headers.Clear();
	}
}
