using System;
using System.Net;

namespace Microsoft.Office.Web.Common.HttpUtils;

public class HttpWebResponseWrapper : WebResponseWrapper, IHttpWebResponse, IWebResponse, IDisposable
{
	private readonly HttpWebResponse _response;

	public WebResponse WrappedHttpWebResponse => _response;

	public CookieCollection Cookies
	{
		get
		{
			return _response.Cookies;
		}
		set
		{
			_response.Cookies = value;
		}
	}

	public string ContentEncoding => _response.ContentEncoding;

	public string CharacterSet => _response.CharacterSet;

	public string Server => _response.Server;

	public DateTime LastModified => _response.LastModified;

	public virtual HttpStatusCode StatusCode => _response.StatusCode;

	public string StatusDescription => _response.StatusDescription;

	public Version ProtocolVersion => _response.ProtocolVersion;

	public string Method => _response.Method;

	public static HttpWebResponseWrapper FromHttpWebResponse(HttpWebResponse response)
	{
		if (response == null)
		{
			return null;
		}
		return new HttpWebResponseWrapper(response);
	}

	public HttpWebResponseWrapper()
		: base(null)
	{
	}

	public HttpWebResponseWrapper(HttpWebResponse response)
		: base(response)
	{
		_response = response;
	}

	public virtual string GetResponseHeader(string headerName)
	{
		return _response.GetResponseHeader(headerName);
	}
}
