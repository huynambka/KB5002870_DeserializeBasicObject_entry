using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Text;

namespace Microsoft.Office.Server.Search.Query.Http;

public class HttpListenerRequestAdapter : HttpListenerRequestBase
{
	private readonly HttpListenerRequest httpRequest;

	public override NameValueCollection Headers => httpRequest.Headers;

	public override NameValueCollection QueryString => httpRequest.QueryString;

	public override Stream InputStream => httpRequest.InputStream;

	public override string ContentType => httpRequest.ContentType;

	public override Encoding ContentEncoding => httpRequest.ContentEncoding;

	public override int ContentLength => Convert.ToInt32(httpRequest.ContentLength64);

	public override string RawUrl => httpRequest.RawUrl;

	public override Uri Url => httpRequest.Url;

	public override IPEndPoint RemoteEndPoint => httpRequest.RemoteEndPoint;

	public override string UserHostAddress => httpRequest.UserHostAddress;

	public override IPEndPoint LocalEndPoint => httpRequest.LocalEndPoint;

	public HttpListenerRequestAdapter(HttpListenerRequest request)
	{
		httpRequest = request;
	}
}
