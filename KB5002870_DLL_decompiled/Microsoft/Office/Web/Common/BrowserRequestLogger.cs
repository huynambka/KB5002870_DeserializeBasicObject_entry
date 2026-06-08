using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Web;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class BrowserRequestLogger : ARequestLogger
{
	private static Lazy<BrowserRequestLogger> _instance = new Lazy<BrowserRequestLogger>(() => new BrowserRequestLogger());

	protected override string Protocol => "Browser";

	public static BrowserRequestLogger Instance => _instance.Value;

	private BrowserRequestLogger()
	{
	}

	private string GetSessionId(HttpContextBase context)
	{
		string text = null;
		object obj = context.Items["X-UserSessionId"];
		if (obj != null)
		{
			text = obj as string;
		}
		else
		{
			text = AApplication.GetUserSessionIdFromContext(context);
			if (string.IsNullOrEmpty(text))
			{
				text = context.Response.Headers["X-UserSessionId"];
			}
		}
		return text;
	}

	private static string GetExtraInfo(HttpContextBase context)
	{
		return context.Request.Url.LocalPath;
	}

	public void LogRequestIfNeeded(HttpContext context, string sessionId)
	{
		LogRequestIfNeeded(new HttpContextWrapper(context), sessionId);
	}

	public void LogRequestIfNeeded(HttpContextBase context, string sessionId)
	{
		if (context == null)
		{
			Log.TraceTag(2885392u, (LogCategory)670, Log.Level.Verbose, "LogHostRequests: Not logging browser's request because the context is null.");
			return;
		}
		if (!AApplication.GetLogHostRequestsFromContext(context))
		{
			context.Items["X-LogHostRequests"] = false;
			Log.TraceTag(2885393u, (LogCategory)670, Log.Level.Verbose, "LogHostRequests: Not logging browser's request because the client didn't ask us to.");
			return;
		}
		string extraInfo = GetExtraInfo(context);
		Guid token = Guid.Empty;
		if (!CanLog(isRequest: true, extraInfo, sessionId, ref token))
		{
			return;
		}
		try
		{
			context.Items["X-LogHostRequests"] = true;
			context.Items["X-RequestLoggerToken"] = token;
			ResponseDuplicationFilterStream responseDuplicationFilterStream = new ResponseDuplicationFilterStream(context.Response.Filter);
			context.Items["X-LogHostFilter"] = responseDuplicationFilterStream;
			context.Response.Filter = responseDuplicationFilterStream;
			if (GetPaths(extraInfo, context.Timestamp.ToUniversalTime(), sessionId, token, out var _, out var requestFilename, out var _))
			{
				Log.TraceTag(2934816u, (LogCategory)670, Log.Level.Verbose, "LogHostRequests: Logging browser request.");
				context.Request.SaveAs(requestFilename, includeHeaders: true);
			}
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			ExceptionReporting.ReportExceptionTag(2885394u, (LogCategory)670, ex, "");
		}
	}

	public void LogResponseIfNeeded(HttpContext context)
	{
		LogResponseIfNeeded(new HttpContextWrapper(context));
	}

	public void LogResponseIfNeeded(HttpContextBase context)
	{
		if (context == null)
		{
			Log.TraceTag(2885395u, (LogCategory)670, Log.Level.Verbose, "LogHostRequests: Not logging browser's response because the context is null.");
			return;
		}
		if (!AApplication.GetLogHostRequestsFromContext(context))
		{
			Log.TraceTag(2885396u, (LogCategory)670, Log.Level.Verbose, "LogHostRequests: Not logging browser's response because the client didn't ask us to.");
			return;
		}
		string sessionId = GetSessionId(context);
		string extraInfo = GetExtraInfo(context);
		Guid token = (context.Items["X-RequestLoggerToken"] as Guid?).GetValueOrDefault(Guid.Empty);
		if (!CanLog(isRequest: false, extraInfo, sessionId, ref token))
		{
			return;
		}
		try
		{
			object obj = context.Items["X-LogHostFilter"];
			if (obj == null)
			{
				Log.ShipAssertTag(2885397u, (LogCategory)670, condition: false, "LogHostRequests: Not logging browser's response because the LogHostRequestFilter was missing.");
				return;
			}
			if (!(obj is ResponseDuplicationFilterStream responseDuplicationFilterStream))
			{
				Log.ShipAssertTag(2885398u, (LogCategory)670, false, "LogHostRequests: Not logging browser's response because the LogHostRequestFilter had the wrong type. [AssemblyQualifiedName: {0}]", obj.GetType().AssemblyQualifiedName);
				return;
			}
			MemoryStream copiedStream = responseDuplicationFilterStream.GetCopiedStream();
			long length = responseDuplicationFilterStream.Length;
			if (GetPaths(extraInfo, context.Timestamp.ToUniversalTime(), sessionId, token, out var directory, out var requestFilename, out var responseFilename))
			{
				Log.TraceTag(2934817u, (LogCategory)670, Log.Level.Verbose, "LogHostRequests: Logging browser response.");
				HttpStatusCode statusCode = (HttpStatusCode)context.Response.StatusCode;
				List<string> preHeaders = PreHeadersResponse(statusCode);
				LogToDisk(copiedStream, context.Response.Headers, responseFilename, preHeaders, length, length > 0);
				CreateSazFile(directory, requestFilename, responseFilename, context.Timestamp.ToUniversalTime(), statusCode);
			}
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			ExceptionReporting.ReportExceptionTag(2885399u, (LogCategory)670, ex, "");
		}
	}
}
