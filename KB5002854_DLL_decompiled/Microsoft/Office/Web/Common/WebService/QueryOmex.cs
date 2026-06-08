using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Web;

namespace Microsoft.Office.Web.Common.WebService;

internal class QueryOmex : IAsyncResult
{
	private bool _completed;

	private object _state;

	private AsyncCallback _callback;

	private HttpContext _context;

	private string _omexUrl;

	private Guid _correlation;

	public object AsyncState => _state;

	public WaitHandle AsyncWaitHandle => null;

	public bool CompletedSynchronously => false;

	public bool IsCompleted => _completed;

	public QueryOmex(AsyncCallback callback, HttpContext context, object state, string omexUrl)
	{
		_callback = callback;
		_context = context;
		_state = state;
		_omexUrl = omexUrl;
		_correlation = Log.CorrelationGet();
	}

	public void Query()
	{
		ThreadPool.QueueUserWorkItem(QueryAsync, null);
	}

	private void QueryAsync(object workItemState)
	{
		ProcessRequest(_context);
		_completed = true;
		_callback(this);
	}

	public void ProcessRequest(HttpContext context)
	{
		using (new CorrelationStarter(_correlation))
		{
			Log.TraceTag(6070481u, (LogCategory)861, Log.Level.Info, "Processing Omex web request");
			if (context == null || context.Request.InputStream == null)
			{
				return;
			}
			if (_omexUrl == null)
			{
				Log.TraceTag(6070482u, (LogCategory)861, Log.Level.Info, "Unable to get Office Marketplace endpoint configuration");
				WriteError(context, "Unable to get Office Marketplace endpoint configuration");
				return;
			}
			using PerfMeasurementScoper perfMeasurementScoper = PerfMeasurementFactory.StartNew((PerfMeasurementId)140);
			try
			{
				string requestData = null;
				string responseData = null;
				DateTime utcNow = DateTime.UtcNow;
				bool logHostRequestsFromContext = AApplication.GetLogHostRequestsFromContext(_context);
				HttpWebRequest httpWebRequest = WebRequest.Create(_omexUrl + context.Request.Url.Query) as HttpWebRequest;
				httpWebRequest.UserAgent = context.Request.UserAgent;
				httpWebRequest.ContentType = context.Request.ContentType;
				httpWebRequest.Method = context.Request.HttpMethod;
				httpWebRequest.KeepAlive = false;
				httpWebRequest.Timeout = ProxyRequestTimeout();
				if (context.Request.InputStream.Length > 0)
				{
					using StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
					using StreamReader streamReader = new StreamReader(context.Request.InputStream);
					string text = streamReader.ReadToEnd();
					streamWriter.Write(text);
					if (logHostRequestsFromContext)
					{
						requestData = text;
					}
				}
				Log.TraceTag(6070483u, (LogCategory)861, Log.Level.Info, "Sending Apps for Office request to {0}", httpWebRequest.RequestUri);
				HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse;
				using (StreamReader streamReader2 = new StreamReader(httpWebResponse.GetResponseStream()))
				{
					string text2 = streamReader2.ReadToEnd();
					context.Response.Write(text2);
					if (logHostRequestsFromContext)
					{
						responseData = text2;
					}
				}
				httpWebResponse.Close();
				context.Response.Charset = httpWebResponse.CharacterSet;
				context.Response.ContentType = httpWebResponse.ContentType;
				if (!string.IsNullOrEmpty(httpWebResponse.ContentEncoding))
				{
					context.Response.ContentEncoding = Encoding.GetEncoding(httpWebResponse.ContentEncoding);
				}
				if (logHostRequestsFromContext)
				{
					string sessionId = context.Items["X-UserSessionId"] as string;
					Guid token = Guid.Empty;
					HttpRequestLogger.Instance.LogRequestIfNeeded("AppsForOfficeProxy", requestData, httpWebRequest.Headers, utcNow, httpWebRequest.RequestUri.ToString(), context.Request.HttpMethod, sessionId, ref token);
					HttpRequestLogger.Instance.LogResponseIfNeeded("AppsForOfficeProxy", responseData, httpWebResponse.Headers, utcNow, httpWebResponse.StatusCode, sessionId, token);
				}
			}
			catch (WebException ex)
			{
				ExceptionReporting.ReportExceptionTag(6070484u, (LogCategory)861, ex, "Exception while sending a web request to Office Marketplace web service");
				context.Response.StatusCode = (int)ex.Status;
				WriteError(context, string.Format(CultureInfo.InvariantCulture, "Request to the Office Marketplace web service failed: {0}", new object[1] { ex.Message }));
				perfMeasurementScoper.SetLogInfo(isSuccessful: false, "AppsForOfficeRequestProcessing failed");
			}
		}
	}

	private void WriteError(HttpContext context, string message)
	{
		Log.ShipAssertTag(6070485u, (LogCategory)861, false, "Communication with Office Store failed: {0}", message);
		context?.Response.Write(message);
	}

	private int ProxyRequestTimeout()
	{
		return checked(Config.GetValue("AppsForOfficeProxyRequestTimeoutInSeconds", 10) * 1000);
	}
}
