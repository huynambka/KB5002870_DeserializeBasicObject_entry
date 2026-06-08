using System;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common.HttpUtils;

public class WebRequestWrapper : IWebRequest
{
	private readonly WebRequest _request;

	public WebRequest WrappedWebRequest => _request;

	public RequestCachePolicy CachePolicy
	{
		get
		{
			return _request.CachePolicy;
		}
		set
		{
			_request.CachePolicy = value;
		}
	}

	public string Method
	{
		get
		{
			return _request.Method;
		}
		set
		{
			_request.Method = value;
		}
	}

	public Uri RequestUri => _request.RequestUri;

	public string ConnectionGroupName
	{
		get
		{
			return _request.ConnectionGroupName;
		}
		set
		{
			_request.ConnectionGroupName = value;
		}
	}

	public WebHeaderCollection Headers
	{
		get
		{
			return _request.Headers;
		}
		set
		{
			_request.Headers = value;
		}
	}

	public long ContentLength
	{
		get
		{
			return _request.ContentLength;
		}
		set
		{
			_request.ContentLength = value;
		}
	}

	public string ContentType
	{
		get
		{
			return _request.ContentType;
		}
		set
		{
			_request.ContentType = value;
		}
	}

	public ICredentials Credentials
	{
		get
		{
			return _request.Credentials;
		}
		set
		{
			_request.Credentials = value;
		}
	}

	public bool UseDefaultCredentials
	{
		get
		{
			return _request.UseDefaultCredentials;
		}
		set
		{
			_request.UseDefaultCredentials = value;
		}
	}

	public IWebProxy Proxy
	{
		get
		{
			return _request.Proxy;
		}
		set
		{
			_request.Proxy = value;
		}
	}

	public bool PreAuthenticate
	{
		get
		{
			return _request.PreAuthenticate;
		}
		set
		{
			_request.PreAuthenticate = value;
		}
	}

	public int Timeout
	{
		get
		{
			return _request.Timeout;
		}
		set
		{
			_request.Timeout = value;
		}
	}

	public WebRequestWrapper(WebRequest request)
	{
		_request = request;
	}

	public Stream GetRequestStream()
	{
		return _request.GetRequestStream();
	}

	public virtual IWebResponse GetResponse()
	{
		return new WebResponseWrapper(_request.GetResponse());
	}

	public IAsyncResult BeginGetResponse(AsyncCallback callback, object state)
	{
		return _request.BeginGetResponse(callback, state);
	}

	public virtual IWebResponse EndGetResponse(IAsyncResult asyncResult)
	{
		return new WebResponseWrapper(_request.EndGetResponse(asyncResult));
	}

	public IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state)
	{
		return _request.BeginGetRequestStream(callback, state);
	}

	public Stream EndGetRequestStream(IAsyncResult asyncResult)
	{
		return _request.EndGetRequestStream(asyncResult);
	}

	public Task<Stream> GetRequestStreamAsync()
	{
		return _request.GetRequestStreamAsync();
	}

	public virtual async Task<IWebResponse> GetResponseAsync()
	{
		return new WebResponseWrapper(await _request.GetResponseAsync().ConfigureAwait(continueOnCapturedContext: false));
	}

	public void Abort()
	{
		_request.Abort();
	}
}
