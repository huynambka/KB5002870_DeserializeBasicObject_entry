using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal static class AuthAssert
{
	private static readonly string EventMessageFormat = "ULS Correlation: '{0}' Message: '{1}'.";

	private static readonly string NoMessageMessage = "No message was supplied for this failure. Please see ULS logs for the supplied correlation ID for more information.";

	public static void SendEvent(uint eventId, string message)
	{
		try
		{
			if (string.IsNullOrEmpty(message))
			{
				message = NoMessageMessage;
			}
			ULS.SendTraceTag(eventId, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, message);
			string text = string.Format(CultureInfo.InvariantCulture, EventMessageFormat, new object[2]
			{
				ULS.CorrelationGetVisibleID().ToString(),
				message
			});
			ULS.SendMappedEventTag(eventId, ULSEvent.eventAuth_Assert, text);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(6113490u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ex, "AuthAssert.SendEvent failed with exception.");
		}
	}

	public static void SendEvent(uint eventId, string formatString, params object[] args)
	{
		string empty = string.Empty;
		try
		{
			empty = string.Format(CultureInfo.InvariantCulture, formatString, args);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6113491u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "AuthAssert.SendEvent: Format failed with exception. Format string: '{0}' Exception: '{1}'.", formatString ?? "Null", ex.ToString());
			empty = formatString ?? string.Empty;
		}
		SendEvent(eventId, empty);
	}
}
