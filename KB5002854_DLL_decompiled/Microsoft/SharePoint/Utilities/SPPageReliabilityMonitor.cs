using System;
using System.Collections.Generic;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities;

internal class SPPageReliabilityMonitor : SPReliabilityMonitor
{
	protected readonly uint threadAbortExceptionTag;

	internal SPPageReliabilityMonitor(string pageName, uint startTag, uint successTag, uint unexpectedFailureTag, uint threadAbortExceptionTag, SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null)
		: base(pageName, startTag, successTag, unexpectedFailureTag, logType, properties)
	{
		this.threadAbortExceptionTag = threadAbortExceptionTag;
	}

	internal void UnexpectedFailure(Exception ex, string comment, HttpContext context, uint unexpectedFailureTag)
	{
		if (context == null)
		{
			UnexpectedFailure(unexpectedFailureTag, scenarioName + " - httpContext is null");
		}
		else if (context.Response == null)
		{
			UnexpectedFailure(unexpectedFailureTag, scenarioName + " - response is null");
		}
		else if (ex == null)
		{
			UnexpectedFailure(unexpectedFailureTag, scenarioName + " - exception is null");
		}
		else if (ex is ThreadAbortException)
		{
			if (!context.Response.IsClientConnected)
			{
				ExpectedFailure(threadAbortExceptionTag, scenarioName + " - ThreadAbortException page closed by client");
			}
			else if (HandleRedirectionFailureIfNecessary(context))
			{
				string message = $"{scenarioName} - Redirecting to {context.Response.RedirectLocation}.";
				ExpectedFailure(threadAbortExceptionTag, message);
			}
			else
			{
				UnexpectedFailure(threadAbortExceptionTag, scenarioName + " - ThreadAbortException");
			}
		}
		else
		{
			UnexpectedFailure(unexpectedFailureTag, scenarioName + " - " + comment + " - " + ex.ToString());
		}
	}

	internal bool HandleRedirectionFailureIfNecessary(HttpContext context)
	{
		if (context != null && context.Response != null && context.Response.IsRequestBeingRedirected)
		{
			string message = $"{scenarioName} - Redirecting to {context.Response.RedirectLocation}.";
			ExpectedFailure(threadAbortExceptionTag, message);
			return true;
		}
		return false;
	}

	internal bool ExpectRedirection(HttpContext context)
	{
		if (context != null && context.Response != null && context.Response.IsRequestBeingRedirected)
		{
			Success();
			return true;
		}
		UnexpectedFailure(threadAbortExceptionTag, scenarioName + " - Did not redirect");
		return false;
	}
}
