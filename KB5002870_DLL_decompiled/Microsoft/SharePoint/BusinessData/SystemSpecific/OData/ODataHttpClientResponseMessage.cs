using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal class ODataHttpClientResponseMessage : IBCSODataResponse, IODataResponseMessage, IDisposable
{
	private HttpWebResponse response;

	private int maxResponseSize;

	private IDictionary<string, string> responseHeaders = new Dictionary<string, string>();

	private ODataOperation operation;

	public int MaxResponseSize
	{
		get
		{
			return maxResponseSize;
		}
		set
		{
			maxResponseSize = value;
		}
	}

	public IEnumerable<KeyValuePair<string, string>> Headers
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public int StatusCode
	{
		get
		{
			return (int)response.StatusCode;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public string StatusDescription => response.StatusDescription;

	public long ContentLength => response.ContentLength;

	public WebHeaderCollection OriginalHeaders => response.Headers;

	public HttpWebResponse OriginalResponse => response;

	public ODataHttpClientResponseMessage(HttpWebResponse res, ODataOperation operation)
	{
		response = res;
		this.operation = operation;
	}

	public string GetHeader(string headerName)
	{
		if (string.IsNullOrWhiteSpace(headerName))
		{
			throw new ArgumentNullException("headerName");
		}
		string key = headerName.ToUpperInvariant();
		string result = null;
		if (responseHeaders.ContainsKey(key))
		{
			result = responseHeaders[key];
		}
		return result;
	}

	public Stream GetStream()
	{
		Stream responseStream = GetResponseStream();
		if (maxResponseSize > 0)
		{
			return new ThrottledStream(responseStream, maxResponseSize, operation);
		}
		return responseStream;
	}

	private Stream GetResponseStream()
	{
		string header = GetHeader("Content-Encoding");
		Stream responseStream = response.GetResponseStream();
		Stream stream = null;
		if (!string.IsNullOrEmpty(header))
		{
			return header switch
			{
				"gzip" => new GZipStream(responseStream, CompressionMode.Decompress), 
				"deflate" => new DeflateStream(responseStream, CompressionMode.Decompress), 
				_ => responseStream, 
			};
		}
		return responseStream;
	}

	public void SetHeader(string headerName, string headerValue)
	{
		if (string.IsNullOrWhiteSpace(headerName))
		{
			throw new ArgumentNullException("headerName");
		}
		if (string.IsNullOrWhiteSpace(headerValue))
		{
			throw new ArgumentNullException("headerValue");
		}
		string key = headerName.ToUpperInvariant();
		responseHeaders[key] = headerValue;
	}

	public void Dispose()
	{
		if (response != null)
		{
			response.Close();
			response = null;
		}
	}
}
