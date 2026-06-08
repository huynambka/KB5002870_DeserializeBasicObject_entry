using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.Client.Rest;

internal class RestRequestMessage : IODataRequestMessage
{
	private Stream m_inputStream;

	private Dictionary<string, string> m_headers;

	public IEnumerable<KeyValuePair<string, string>> Headers => m_headers;

	public string Method { get; set; }

	public Uri Url { get; set; }

	public RestRequestMessage(Stream inputStream, IDictionary<string, string> headers, string httpMethod)
	{
		if (inputStream == null)
		{
			inputStream = new MemoryStream();
		}
		m_inputStream = inputStream;
		m_headers = (Dictionary<string, string>)headers;
		Method = httpMethod;
	}

	public string GetHeader(string headerName)
	{
		if (m_headers.TryGetValue(headerName, out var value))
		{
			return value;
		}
		return null;
	}

	public Stream GetStream()
	{
		return m_inputStream;
	}

	public void SetHeader(string headerName, string headerValue)
	{
		m_headers[headerName] = headerValue;
	}
}
