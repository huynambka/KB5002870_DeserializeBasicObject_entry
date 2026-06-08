using System.Collections;
using System.Net;

namespace Microsoft.Office.Web.Common.HttpUtils;

public class WebExceptionWrapper : WebException
{
	private readonly WebException _exception;

	public override IDictionary Data => _exception.Data;

	public override string HelpLink
	{
		get
		{
			return _exception.HelpLink;
		}
		set
		{
			_exception.HelpLink = value;
		}
	}

	public override string Message => _exception.Message;

	public override string Source
	{
		get
		{
			return _exception.Source;
		}
		set
		{
			_exception.Source = value;
		}
	}

	public override string StackTrace => _exception.StackTrace;

	public new WebResponse Response => _exception.Response;

	public virtual IWebResponse WrappedResponse
	{
		get
		{
			if (_exception.Response is HttpWebResponse)
			{
				return new HttpWebResponseWrapper((HttpWebResponse)_exception.Response);
			}
			return new WebResponseWrapper(_exception.Response);
		}
	}

	public new virtual WebExceptionStatus Status => _exception.Status;

	public WebExceptionWrapper(WebException exception)
	{
		_exception = exception;
	}

	public override string ToString()
	{
		return _exception.ToString();
	}
}
