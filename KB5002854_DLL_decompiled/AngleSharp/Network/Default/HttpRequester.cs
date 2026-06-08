using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using AngleSharp.Extensions;

namespace AngleSharp.Network.Default;

[DebuggerStepThrough]
public sealed class HttpRequester : IRequester
{
	private sealed class RequestState
	{
		private readonly CookieContainer _cookies;

		private readonly HttpWebRequest _http;

		private readonly IRequest _request;

		private readonly byte[] _buffer;

		public RequestState(IRequest request, IDictionary<string, string> headers)
		{
			string orDefault = request.Headers.GetOrDefault(HeaderNames.Cookie, string.Empty);
			_cookies = new CookieContainer();
			_request = request;
			_http = WebRequest.Create(request.Address) as HttpWebRequest;
			_http.CookieContainer = _cookies;
			_http.Method = request.Method.ToString().ToUpperInvariant();
			_buffer = new byte[4096];
			foreach (KeyValuePair<string, string> header in headers)
			{
				AddHeader(header.Key, header.Value);
			}
			foreach (KeyValuePair<string, string> header2 in request.Headers)
			{
				AddHeader(header2.Key, header2.Value);
			}
			_cookies.SetCookies(_http.RequestUri, orDefault);
		}

		public async Task<IResponse> RequestAsync(CancellationToken cancellationToken)
		{
			cancellationToken.Register(_http.Abort);
			if (_request.Method == HttpMethod.Post || _request.Method == HttpMethod.Put)
			{
				SendRequest(await Task.Factory.FromAsync((Func<AsyncCallback, object, IAsyncResult>)_http.BeginGetRequestStream, (Func<IAsyncResult, Stream>)_http.EndGetRequestStream, (object)null).ConfigureAwait(continueOnCapturedContext: false));
			}
			WebResponse webResponse;
			try
			{
				webResponse = await Task.Factory.FromAsync((Func<AsyncCallback, object, IAsyncResult>)_http.BeginGetResponse, (Func<IAsyncResult, WebResponse>)_http.EndGetResponse, (object)null).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (WebException ex)
			{
				webResponse = ex.Response;
			}
			return GetResponse(webResponse as HttpWebResponse);
		}

		private void SendRequest(Stream target)
		{
			Stream content = _request.Content;
			while (content != null)
			{
				int num = content.Read(_buffer, 0, 4096);
				if (num != 0)
				{
					target.Write(_buffer, 0, num);
					continue;
				}
				break;
			}
		}

		private Response GetResponse(HttpWebResponse response)
		{
			if (response != null)
			{
				CookieCollection cookies = _cookies.GetCookies(response.ResponseUri);
				var enumerable = response.Headers.AllKeys.Select((string m) => new
				{
					Key = m,
					Value = response.Headers[m]
				});
				Response response2 = new Response
				{
					Content = response.GetResponseStream(),
					StatusCode = response.StatusCode,
					Address = Url.Convert(response.ResponseUri)
				};
				foreach (var item in enumerable)
				{
					response2.Headers.Add(item.Key, item.Value);
				}
				if (cookies.Count > 0)
				{
					IEnumerable<string> values = from m in cookies.OfType<Cookie>()
						select m.ToString();
					response2.Headers[HeaderNames.SetCookie] = string.Join(", ", values);
				}
				return response2;
			}
			return null;
		}

		private void AddHeader(string key, string value)
		{
			if (key == HeaderNames.Accept)
			{
				_http.Accept = value;
			}
			else if (key == HeaderNames.ContentType)
			{
				_http.ContentType = value;
			}
			else if (key == HeaderNames.Expect)
			{
				SetProperty(HeaderNames.Expect, value);
			}
			else if (key == HeaderNames.Date)
			{
				SetProperty(HeaderNames.Date, DateTime.Parse(value));
			}
			else if (key == HeaderNames.Host)
			{
				SetProperty(HeaderNames.Host, value);
			}
			else if (key == HeaderNames.IfModifiedSince)
			{
				SetProperty("IfModifiedSince", DateTime.Parse(value));
			}
			else if (key == HeaderNames.Referer)
			{
				SetProperty(HeaderNames.Referer, value);
			}
			else if (key == HeaderNames.UserAgent)
			{
				SetProperty("UserAgent", value);
			}
			else if (key != HeaderNames.Connection && key != HeaderNames.Range && key != HeaderNames.ContentLength && key != HeaderNames.TransferEncoding)
			{
				_http.Headers[key] = value;
			}
		}

		private void SetProperty(string name, object value)
		{
			PropertyInfo value2 = null;
			if (!_propCache.TryGetValue(name, out value2))
			{
				lock (_propCache)
				{
					if (!_propCache.TryGetValue(name, out value2))
					{
						value2 = _http.GetType().GetProperty(name);
						_propCache.Add(name, value2);
					}
				}
			}
			if (_restricted.Contains(name) || !(value2 != null) || !value2.CanWrite)
			{
				return;
			}
			try
			{
				value2.SetValue(_http, value, null);
			}
			catch
			{
				lock (_restricted)
				{
					if (!_restricted.Contains(name))
					{
						_restricted.Add(name);
					}
				}
			}
		}
	}

	private const int BufferSize = 4096;

	private static readonly string _version = typeof(HttpRequester).GetTypeInfo().Assembly.GetCustomAttribute<AssemblyFileVersionAttribute>().Version;

	private static readonly string _agentName = "AngleSharp/" + _version;

	private static readonly Dictionary<string, PropertyInfo> _propCache = new Dictionary<string, PropertyInfo>();

	private static readonly List<string> _restricted = new List<string>();

	private TimeSpan _timeOut;

	private readonly Dictionary<string, string> _headers;

	public IDictionary<string, string> Headers => _headers;

	public TimeSpan Timeout
	{
		get
		{
			return _timeOut;
		}
		set
		{
			_timeOut = value;
		}
	}

	public HttpRequester(string userAgent = null)
	{
		_timeOut = new TimeSpan(0, 0, 0, 45);
		_headers = new Dictionary<string, string>();
		_headers.Add("User-Agent", userAgent ?? _agentName);
	}

	public bool SupportsProtocol(string protocol)
	{
		return protocol.IsOneOf(ProtocolNames.Http, ProtocolNames.Https);
	}

	public Task<IResponse> RequestAsync(IRequest request, CancellationToken cancellationToken)
	{
		return new RequestState(request, _headers).RequestAsync(cancellationToken);
	}
}
