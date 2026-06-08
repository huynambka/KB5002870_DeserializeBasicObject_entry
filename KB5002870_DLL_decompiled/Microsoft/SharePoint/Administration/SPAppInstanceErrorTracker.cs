using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal static class SPAppInstanceErrorTracker
{
	[ThreadStatic]
	private static Stack<SPAppInstanceErrorDetails> errorDetails;

	private static Stack<SPAppInstanceErrorDetails> ErrorDetails
	{
		get
		{
			if (errorDetails == null)
			{
				errorDetails = new Stack<SPAppInstanceErrorDetails>(7);
			}
			return errorDetails;
		}
	}

	internal static SPAppInstanceErrorDetails TopErrorContext
	{
		get
		{
			if (ErrorDetails.Count > 0)
			{
				return ErrorDetails.Peek();
			}
			return null;
		}
	}

	internal static void PushErrorContext(SPAppInstanceErrorType type, Type source, string detailToken)
	{
		ErrorDetails.Push(SPAppInstanceErrorDetails.Create(type, source, detailToken));
	}

	internal static void PopErrorContext()
	{
		ErrorDetails.Pop();
	}

	internal static SPAppInstanceErrorDetails GetCurrentError(Exception ex)
	{
		SPAppInstanceErrorDetails sPAppInstanceErrorDetails = TopErrorContext;
		if (sPAppInstanceErrorDetails == null)
		{
			ULS.SendTraceTag(2376226u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Returning unknown error since there are no tracked errors.");
			sPAppInstanceErrorDetails = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Configuration, null, "AppLifecycleError_Unknown");
		}
		if (ex != null)
		{
			sPAppInstanceErrorDetails.SetException(ex);
		}
		ErrorDetails.Clear();
		ULS.SendTraceTag(2376227u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Returning error with exception information. Type: {0}, Source: {1}, Detail: {2}, Correlation: {3}, Exception: {4}", sPAppInstanceErrorDetails.ErrorType, sPAppInstanceErrorDetails.Source, sPAppInstanceErrorDetails.ErrorDetail, sPAppInstanceErrorDetails.CorrelationId, ex);
		return sPAppInstanceErrorDetails;
	}
}
