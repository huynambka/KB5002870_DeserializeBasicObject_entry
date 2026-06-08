using System;
using System.Linq;

namespace Microsoft.Office.Web.Common;

public class HttpRequestAsyncLogPrefix
{
	private readonly HttpRequestCaller _caller;

	private readonly string _operationName;

	private readonly string _extraInfo;

	private Lazy<string> _lazyString;

	private Lazy<string> _lazyPerfString;

	public HttpRequestAsyncLogPrefix(HttpRequestCaller caller)
		: this(caller, string.Empty, string.Empty)
	{
	}

	public HttpRequestAsyncLogPrefix(HttpRequestCaller caller, string operationName)
		: this(caller, operationName, string.Empty)
	{
	}

	public HttpRequestAsyncLogPrefix(HttpRequestCaller caller, string operationName, string extraInfo)
	{
		_caller = caller;
		_operationName = operationName;
		_extraInfo = extraInfo;
		_lazyString = new Lazy<string>(() => GetLazyString());
		_lazyPerfString = new Lazy<string>(() => GetPerfString());
	}

	private string GetLazyString()
	{
		return new string[3]
		{
			_caller.ToString(),
			_operationName,
			_extraInfo
		}.Aggregate((string a, string b) => (!string.IsNullOrEmpty(b)) ? (a + "," + b) : a);
	}

	public override string ToString()
	{
		return _lazyString.Value;
	}

	private string GetPerfString()
	{
		return new string[2]
		{
			_caller.ToString(),
			_operationName
		}.Aggregate((string a, string b) => (!string.IsNullOrEmpty(b)) ? (a + "." + b) : a);
	}

	public string ToPerfString()
	{
		return _lazyPerfString.Value;
	}
}
