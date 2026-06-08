using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal class MemoryResponseMessage : IODataResponseMessage, IDisposable
{
	private Stream stream;

	private IDictionary<string, string> headers;

	private int statusCode;

	public IEnumerable<KeyValuePair<string, string>> Headers => headers;

	public int StatusCode
	{
		get
		{
			return statusCode;
		}
		set
		{
			statusCode = value;
		}
	}

	public MemoryResponseMessage(byte[] entry)
	{
		if (entry == null)
		{
			throw new ArgumentNullException("entry");
		}
		stream = new MemoryStream(entry, 0, entry.Length);
		headers = new Dictionary<string, string>();
	}

	public string GetHeader(string headerName)
	{
		headers.TryGetValue(headerName, out var value);
		return value;
	}

	public void SetHeader(string headerName, string headerValue)
	{
		headers[headerName] = headerValue;
	}

	public Stream GetStream()
	{
		return stream;
	}

	public void Dispose()
	{
		if (stream != null)
		{
			stream.Dispose();
			stream = null;
		}
	}
}
