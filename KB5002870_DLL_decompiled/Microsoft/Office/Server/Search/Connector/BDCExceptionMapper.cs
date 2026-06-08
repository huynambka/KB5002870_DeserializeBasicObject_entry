using System;
using System.Reflection;
using System.Text;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector;

public static class BDCExceptionMapper
{
	public static uint GetHresultFromException(Exception exception)
	{
		if (exception == null)
		{
			ULS.SendTraceTag(1705889u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Unexpected, "GetErrorMessageFromException: Parameter exception was null.");
			throw new ArgumentException("GetErrorMessageFromException: Parameter exception was null.");
		}
		uint result = 2147810577u;
		if (exception is BdcException && exception.InnerException != null && exception.InnerException is TargetInvocationException && exception.InnerException.InnerException != null)
		{
			exception = exception.InnerException.InnerException;
		}
		if (exception is OutOfMemoryException)
		{
			result = 2147942414u;
		}
		else if (exception is ObjectNotFoundException)
		{
			result = 2147810574u;
		}
		else if (exception is AccessDeniedException)
		{
			result = 2147942405u;
		}
		return result;
	}

	public static string GetErrorMessageFromException(Exception exception)
	{
		if (exception == null)
		{
			ULS.SendTraceTag(1705891u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Unexpected, "GetErrorMessageFromException: Parameter exception was null.");
			throw new ArgumentException("GetErrorMessageFromException: Parameter exception was null.");
		}
		string text = $"Error caused by exception: {exception.GetType()} {exception.Message}";
		if (exception is BdcException && exception.InnerException != null && exception.InnerException is TargetInvocationException && exception.InnerException.InnerException != null)
		{
			text += $": {exception.InnerException.InnerException.GetType()} {exception.InnerException.InnerException.Message}";
		}
		return text;
	}

	public static void LogException(Exception exception)
	{
		if (exception == null)
		{
			ULS.SendTraceTag(1705921u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Unexpected, "GetErrorMessageFromException: Parameter exception was null.");
			throw new ArgumentException("GetErrorMessageFromException: Parameter exception was null.");
		}
		new StringBuilder();
		ULS.SendTraceTag(1705922u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "The search connector framework caught an exception from BDC: {0}", exception.ToString());
	}
}
