using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.Client.Rest;

internal class RestResponseMessage : IODataResponseMessageAsync, IODataResponseMessage
{
	private readonly Stream m_stream;

	private Dictionary<string, string> m_headers;

	public IEnumerable<KeyValuePair<string, string>> Headers => m_headers;

	public int StatusCode { get; set; }

	public RestResponseMessage(Stream stream)
	{
		m_stream = stream;
		m_headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
	}

	public string GetHeader(string headerName)
	{
		string value = null;
		m_headers.TryGetValue(headerName, out value);
		return value;
	}

	public Stream GetStream()
	{
		return m_stream;
	}

	public Task<Stream> GetStreamAsync()
	{
		TaskCompletionSource<Stream> taskCompletionSource = new TaskCompletionSource<Stream>();
		taskCompletionSource.SetResult(m_stream);
		return taskCompletionSource.Task;
	}

	public void SetHeader(string headerName, string headerValue)
	{
		m_headers[headerName] = headerValue;
	}

	internal string GetContentType()
	{
		if (m_headers.TryGetValue("Content-Type", out var value))
		{
			if ((value.IndexOf("xml", StringComparison.OrdinalIgnoreCase) >= 0 || value.IndexOf("json", StringComparison.OrdinalIgnoreCase) >= 0) && value.IndexOf("charset", StringComparison.OrdinalIgnoreCase) < 0)
			{
				return value + ";charset=utf-8";
			}
			return value;
		}
		return null;
	}
}
