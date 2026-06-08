using System;
using System.Net;
using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common.HttpUtils;

public class HttpWebRequestWrapper : WebRequestWrapper, IHttpWebRequest, IWebRequest
{
	private readonly HttpWebRequest _request;

	public HttpWebRequest WrappedHttpWebRequest => _request;

	public bool AllowAutoRedirect
	{
		get
		{
			return _request.AllowAutoRedirect;
		}
		set
		{
			_request.AllowAutoRedirect = value;
		}
	}

	public bool AllowWriteStreamBuffering
	{
		get
		{
			return _request.AllowWriteStreamBuffering;
		}
		set
		{
			_request.AllowWriteStreamBuffering = value;
		}
	}

	public bool AllowReadStreamBuffering
	{
		get
		{
			return _request.AllowReadStreamBuffering;
		}
		set
		{
			_request.AllowReadStreamBuffering = value;
		}
	}

	public bool KeepAlive
	{
		get
		{
			return _request.KeepAlive;
		}
		set
		{
			_request.KeepAlive = value;
		}
	}

	public bool Pipelined
	{
		get
		{
			return _request.Pipelined;
		}
		set
		{
			_request.Pipelined = value;
		}
	}

	public bool SendChunked
	{
		get
		{
			return _request.SendChunked;
		}
		set
		{
			_request.SendChunked = value;
		}
	}

	public int MaximumResponseHeadersLength
	{
		get
		{
			return _request.MaximumResponseHeadersLength;
		}
		set
		{
			_request.MaximumResponseHeadersLength = value;
		}
	}

	public int ReadWriteTimeout
	{
		get
		{
			return _request.ReadWriteTimeout;
		}
		set
		{
			_request.ReadWriteTimeout = value;
		}
	}

	public int ContinueTimeout
	{
		get
		{
			return _request.ContinueTimeout;
		}
		set
		{
			_request.ContinueTimeout = value;
		}
	}

	public string Host
	{
		get
		{
			return _request.Host;
		}
		set
		{
			_request.Host = value;
		}
	}

	public int MaximumAutomaticRedirections
	{
		get
		{
			return _request.MaximumAutomaticRedirections;
		}
		set
		{
			_request.MaximumAutomaticRedirections = value;
		}
	}

	public Version ProtocolVersion
	{
		get
		{
			return _request.ProtocolVersion;
		}
		set
		{
			_request.ProtocolVersion = value;
		}
	}

	public string MediaType
	{
		get
		{
			return _request.MediaType;
		}
		set
		{
			_request.MediaType = value;
		}
	}

	public string TransferEncoding
	{
		get
		{
			return _request.TransferEncoding;
		}
		set
		{
			_request.TransferEncoding = value;
		}
	}

	public string Connection
	{
		get
		{
			return _request.Connection;
		}
		set
		{
			_request.Connection = value;
		}
	}

	public string Accept
	{
		get
		{
			return _request.Accept;
		}
		set
		{
			_request.Accept = value;
		}
	}

	public string Referer
	{
		get
		{
			return _request.Referer;
		}
		set
		{
			_request.Referer = value;
		}
	}

	public string UserAgent
	{
		get
		{
			return _request.UserAgent;
		}
		set
		{
			_request.UserAgent = value;
		}
	}

	public string Expect
	{
		get
		{
			return _request.Expect;
		}
		set
		{
			_request.Expect = value;
		}
	}

	public DateTime IfModifiedSince
	{
		get
		{
			return _request.IfModifiedSince;
		}
		set
		{
			_request.IfModifiedSince = value;
		}
	}

	public DateTime Date
	{
		get
		{
			return _request.Date;
		}
		set
		{
			_request.Date = value;
		}
	}

	public ServicePoint ServicePoint => _request.ServicePoint;

	public HttpWebRequestWrapper(HttpWebRequest request)
		: base(request)
	{
		_request = request;
	}

	public override IWebResponse GetResponse()
	{
		try
		{
			return new HttpWebResponseWrapper((HttpWebResponse)_request.GetResponse());
		}
		catch (WebException exception)
		{
			throw new WebExceptionWrapper(exception);
		}
	}

	public override async Task<IWebResponse> GetResponseAsync()
	{
		return new HttpWebResponseWrapper((HttpWebResponse)(await _request.GetResponseAsync()));
	}

	public override IWebResponse EndGetResponse(IAsyncResult asyncResult)
	{
		return new HttpWebResponseWrapper((HttpWebResponse)_request.EndGetResponse(asyncResult));
	}
}
