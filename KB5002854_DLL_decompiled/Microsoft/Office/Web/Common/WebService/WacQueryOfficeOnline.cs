using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.WebService;

public class WacQueryOfficeOnline : IAsyncResult
{
	private bool _completed;

	private object _state;

	private AsyncCallback _callback;

	private HttpContext _context;

	private OfficeOnlineConfig _conf;

	public object AsyncState => _state;

	public WaitHandle AsyncWaitHandle => null;

	public bool CompletedSynchronously => false;

	public bool IsCompleted => _completed;

	public WacQueryOfficeOnline(AsyncCallback callback, HttpContext context, object state, OfficeOnlineConfig conf)
	{
		_callback = callback;
		_context = context;
		_state = state;
		_conf = conf;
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
		if (context == null || context.Request.InputStream == null || context.Request.InputStream.Length <= 0)
		{
			return;
		}
		OfficeOnlineConfig conf = _conf;
		if (conf == null)
		{
			WriteError(context, "Unable to get Office Online configuration");
			return;
		}
		try
		{
			StringBuilder stringBuilder = null;
			bool result = false;
			for (int i = 0; i < context.Request.QueryString.Count; i = checked(i + 1))
			{
				string key = context.Request.QueryString.GetKey(i);
				string text = context.Request.QueryString[i];
				if (!(key == "similar" && bool.TryParse(text, out result) && result))
				{
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder("?");
					}
					else
					{
						stringBuilder.Append("&");
					}
					stringBuilder.Append(MsoSpHttpUtility.UrlKeyValueEncode(key, text));
				}
			}
			HttpWebRequest httpWebRequest = WebRequest.Create((result ? conf.ClipArtSeeSimilarUrl : conf.ClipArtServiceUrl) + stringBuilder.ToString()) as HttpWebRequest;
			httpWebRequest.UserAgent = context.Request.UserAgent;
			httpWebRequest.ContentType = context.Request.ContentType;
			httpWebRequest.Method = context.Request.HttpMethod;
			httpWebRequest.KeepAlive = false;
			if (OfficeOnlineConfig.HasProxy)
			{
				httpWebRequest.Proxy = new WebProxy(OfficeOnlineConfig.ProxyUrl);
			}
			StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
			using (StreamReader streamReader = new StreamReader(context.Request.InputStream))
			{
				streamWriter.Write(streamReader.ReadToEnd());
			}
			streamWriter.Close();
			HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse;
			using (StreamReader streamReader2 = new StreamReader(httpWebResponse.GetResponseStream()))
			{
				context.Response.Write(streamReader2.ReadToEnd());
			}
			httpWebResponse.Close();
			context.Response.Charset = httpWebResponse.CharacterSet;
			context.Response.ContentType = httpWebResponse.ContentType;
			if (!string.IsNullOrEmpty(httpWebResponse.ContentEncoding))
			{
				context.Response.ContentEncoding = Encoding.GetEncoding(httpWebResponse.ContentEncoding);
			}
		}
		catch (WebException ex)
		{
			ExceptionReporting.ReportExceptionTag(1752119657u, (LogCategory)686, ex, "Exception while sending a web request to OfficeOnline");
			context.Response.StatusCode = (int)ex.Status;
			WriteError(context, string.Format(CultureInfo.InvariantCulture, "Request to the clipart web service failed: {0}", new object[1] { ex.Message }));
		}
	}

	private void WriteError(HttpContext context, string message)
	{
		Log.ShipAssertTag(1752119658u, (LogCategory)686, false, "Communication with Office Online failed: {0}", message);
		context?.Response.Write(2.ToString(CultureInfo.InvariantCulture));
	}
}
