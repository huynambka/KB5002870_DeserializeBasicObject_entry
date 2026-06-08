using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Office.Web.Common.HttpUtils;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public abstract class AServerToServerRequest<TResponse> : IServerToServerRequest<TResponse>, IWireSerializable
{
	protected const string ContentTypeHeaderName = "Content-Type";

	private readonly BuildHttpRequestAsyncDelegate _buildHttpRequestDelegate;

	private readonly HttpWebResponseWrapperFactory _httpWebResponseWrapperFactory;

	private readonly Func<IWireSerializer> _serializerFactory;

	private readonly Func<Stream> _requestResponseStreamFactory;

	protected abstract PerfMeasurementId PerfMeasurementId { get; }

	protected abstract string LogName { get; }

	protected abstract LogCategory LogCategory { get; }

	protected abstract string HttpMethod { get; }

	protected abstract string EndpointUrl { get; }

	protected abstract HttpRequestCaller HttpRequestCaller { get; }

	protected abstract string ContentType { get; }

	protected abstract string UserAgent { get; }

	protected abstract int ResponseLength { get; }

	protected abstract int RequestTimeoutInMs { get; }

	private string Serialization => _serializerFactory().SerializeObject(this);

	public abstract void Serialize(IWireSerializer serializer);

	protected abstract TResponse ParseResponse(HttpRequestAsyncResult httpRequestResult, Stream responseStream);

	protected abstract TResponse CreateFailureResponse();

	protected AServerToServerRequest(Func<IWireSerializer> serializerFactory)
		: this(serializerFactory, (Func<Stream>)(() => new MemoryStream()), (BuildHttpRequestAsyncDelegate)HttpRequestAsync.BuildHttpRequestAsync, (HttpWebResponseWrapperFactory)HttpWebResponseWrapper.FromHttpWebResponse)
	{
	}

	protected AServerToServerRequest(Func<IWireSerializer> serializerFactory, Func<Stream> requestResponseStreamFactory, BuildHttpRequestAsyncDelegate buildHttpRequestDelegate, HttpWebResponseWrapperFactory httpWebResponseWrapperFactory)
	{
		_serializerFactory = serializerFactory;
		_requestResponseStreamFactory = requestResponseStreamFactory;
		_buildHttpRequestDelegate = buildHttpRequestDelegate;
		_httpWebResponseWrapperFactory = httpWebResponseWrapperFactory;
	}

	public async Task<TResponse> ExecuteRequest()
	{
		Log.TraceTag(6350236u, LogCategory, Log.Level.Verbose, LogMessage("Execute Request"));
		using (PerfMeasurementFactory.StartNew(PerfMeasurementId))
		{
			return await ExecuteRequestInternal();
		}
	}

	protected async Task<TResponse> ExecuteRequestInternal()
	{
		using Stream responseStream = _requestResponseStreamFactory();
		using Stream requestStream = _requestResponseStreamFactory();
		NameValueCollection requestHeaders = CreateHeaders();
		IHttpRequestAsync httpRequestAsync;
		try
		{
			Log.TraceTag(6350237u, LogCategory, Log.Level.Verbose, LogMessage("Creating request object"));
			httpRequestAsync = CreateRequest(requestStream, responseStream, requestHeaders);
			httpRequestAsync.ContentType = ContentType;
		}
		catch (Exception ex)
		{
			ExceptionReporting.ReportExceptionTag(6350238u, LogCategory, ex, LogMessage("Exception creating a request: {0}", ex.Message));
			if (ex.IsFatal())
			{
				throw;
			}
			return CreateFailureResponse();
		}
		using (httpRequestAsync)
		{
			Log.TraceTag(6350239u, LogCategory, Log.Level.Verbose, LogMessage("About to send a request"));
			HttpRequestAsyncResult httpRequestAsyncResult = await SendRequest(httpRequestAsync);
			return (httpRequestAsyncResult == null) ? CreateFailureResponse() : ParseResponse(httpRequestAsyncResult, responseStream);
		}
	}

	private IHttpRequestAsync CreateRequest(Stream requestStream, Stream responseStream, NameValueCollection requestHeaders)
	{
		if (string.IsNullOrEmpty(EndpointUrl))
		{
			throw new InvalidOperationException("Can't create HttpRequest, Endpoint is Null or Empty.");
		}
		WriteRequestBody(requestStream);
		return _buildHttpRequestDelegate(EndpointUrl, HttpMethod, new HttpRequestAsyncLogPrefix(HttpRequestCaller, LogName), null, null, null, null, requestHeaders, UserAgent, (requestStream.Length == 0L) ? null : requestStream, checked((int)requestStream.Length), responseStream, ResponseLength, RequestTimeoutInMs);
	}

	private async Task<HttpRequestAsyncResult> SendRequest(IHttpRequestAsync request)
	{
		try
		{
			Log.TraceTag(6350240u, (LogCategory)841, Log.Level.Verbose, "{0}: Sending the request", LogName);
			return await request.StartAsTask(null);
		}
		catch (WebException ex)
		{
			HttpWebResponseWrapper httpWebResponseWrapper = _httpWebResponseWrapperFactory(ex.Response as HttpWebResponse);
			if (httpWebResponseWrapper != null)
			{
				string firstXCharsOfStream = StringUtils.GetFirstXCharsOfStream(httpWebResponseWrapper.GetResponseStream(), 500);
				ExceptionReporting.ReportExceptionTag(6350241u, LogCategory, ex, LogMessage("WebException executing server request: Response: {0} for endpoint {1} with status {2}", firstXCharsOfStream, EndpointUrl, httpWebResponseWrapper.StatusCode));
			}
			else
			{
				ExceptionReporting.ReportExceptionTag(6350242u, LogCategory, ex, LogMessage("Unexpected WebException during execution of server request with message {0}", ex.Message));
			}
		}
		catch (Exception ex2)
		{
			ExceptionReporting.ReportExceptionTag(6350243u, LogCategory, ex2, LogMessage("Unhandled WebException during execution of server request with message {0}", ex2.Message));
			if (ex2.IsFatal())
			{
				throw;
			}
		}
		return null;
	}

	protected virtual NameValueCollection CreateHeaders()
	{
		return new NameValueCollection();
	}

	protected virtual void WriteRequestBody(Stream requestStream)
	{
		string serialization = Serialization;
		if (!string.IsNullOrEmpty(serialization))
		{
			byte[] bytes = Encoding.UTF8.GetBytes(serialization);
			requestStream.Write(bytes, 0, bytes.Length);
			requestStream.Seek(0L, SeekOrigin.Begin);
		}
	}

	protected string LogMessage(string format, params object[] args)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[2]
		{
			LogName,
			string.Format(CultureInfo.InvariantCulture, format, args)
		});
	}
}
