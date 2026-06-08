using System;
using System.IO;
using System.Net;

namespace Microsoft.Office.Web.Common.HttpUtils;

public class WebResponseWrapper : IWebResponse, IDisposable
{
	private readonly WebResponse _response;

	public WebResponse WrappedWebResponse => _response;

	public bool IsFromCache => _response.IsFromCache;

	public bool IsMutuallyAuthenticated => _response.IsMutuallyAuthenticated;

	public long ContentLength
	{
		get
		{
			return _response.ContentLength;
		}
		set
		{
			_response.ContentLength = value;
		}
	}

	public string ContentType
	{
		get
		{
			return _response.ContentType;
		}
		set
		{
			_response.ContentType = value;
		}
	}

	public Uri ResponseUri => _response.ResponseUri;

	public virtual WebHeaderCollection Headers => _response.Headers;

	public bool SupportsHeaders => _response.SupportsHeaders;

	public WebResponseWrapper(WebResponse response)
	{
		_response = response;
	}

	public void Close()
	{
		_response.Close();
	}

	public void Dispose()
	{
		if (_response != null)
		{
			_response.Dispose();
		}
		GC.SuppressFinalize(this);
	}

	public virtual Stream GetResponseStream()
	{
		return _response.GetResponseStream();
	}
}
