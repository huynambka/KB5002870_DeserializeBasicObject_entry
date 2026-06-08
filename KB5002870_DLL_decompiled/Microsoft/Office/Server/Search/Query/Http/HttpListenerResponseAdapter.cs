using System;
using System.IO;
using System.Net;
using System.Text;

namespace Microsoft.Office.Server.Search.Query.Http;

public class HttpListenerResponseAdapter : HttpListenerResponseBase
{
	private readonly HttpListenerResponse httpResponse;

	public override int StatusCode
	{
		get
		{
			return httpResponse.StatusCode;
		}
		set
		{
			httpResponse.StatusCode = value;
		}
	}

	public override string StatusDescription
	{
		get
		{
			return httpResponse.StatusDescription;
		}
		set
		{
			httpResponse.StatusDescription = value;
		}
	}

	public override string ContentType
	{
		get
		{
			return httpResponse.ContentType;
		}
		set
		{
			httpResponse.ContentType = value;
		}
	}

	public override Encoding ContentEncoding
	{
		get
		{
			return httpResponse.ContentEncoding;
		}
		set
		{
			httpResponse.ContentEncoding = value;
		}
	}

	public override Stream OutputStream => httpResponse.OutputStream;

	public override int ContentLength
	{
		get
		{
			return Convert.ToInt32(httpResponse.ContentLength64);
		}
		set
		{
			httpResponse.ContentLength64 = Convert.ToInt64(value);
		}
	}

	public override WebHeaderCollection Headers
	{
		get
		{
			return httpResponse.Headers;
		}
		set
		{
			httpResponse.Headers.Clear();
			httpResponse.Headers.Add(value);
		}
	}

	public HttpListenerResponseAdapter(HttpListenerResponse response)
	{
		httpResponse = response;
	}

	public override void AddHeader(string name, string value)
	{
		httpResponse.AddHeader(name, value);
	}

	public override void Close()
	{
		httpResponse.Close();
	}
}
