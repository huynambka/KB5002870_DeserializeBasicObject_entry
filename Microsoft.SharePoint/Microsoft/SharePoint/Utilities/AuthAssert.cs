using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200350D RID: 13581
	internal static class AuthAssert
	{
		// Token: 0x0601FA11 RID: 129553 RVA: 0x00AF8F50 File Offset: 0x00AF7150
		public static void SendEvent(uint eventId, string message)
		{
			try
			{
				if (string.IsNullOrEmpty(message))
				{
					message = AuthAssert.NoMessageMessage;
				}
				ULS.SendTraceTag(eventId, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, message);
				string text = string.Format(CultureInfo.InvariantCulture, AuthAssert.EventMessageFormat, new object[]
				{
					ULS.CorrelationGetVisibleID().ToString(),
					message
				});
				ULS.SendMappedEventTag(eventId, ULSEvent.eventAuth_Assert, new object[] { text });
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(6113490U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ex, "AuthAssert.SendEvent failed with exception.", new object[0]);
			}
		}

		// Token: 0x0601FA12 RID: 129554 RVA: 0x00AF8FF8 File Offset: 0x00AF71F8
		public static void SendEvent(uint eventId, string formatString, params object[] args)
		{
			string text = string.Empty;
			try
			{
				text = string.Format(CultureInfo.InvariantCulture, formatString, args);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6113491U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "AuthAssert.SendEvent: Format failed with exception. Format string: '{0}' Exception: '{1}'.", new object[]
				{
					formatString ?? "Null",
					ex.ToString()
				});
				text = formatString ?? string.Empty;
			}
			AuthAssert.SendEvent(eventId, text);
		}

		// Token: 0x04019E2C RID: 106028
		private static readonly string EventMessageFormat = "ULS Correlation: '{0}' Message: '{1}'.";

		// Token: 0x04019E2D RID: 106029
		private static readonly string NoMessageMessage = "No message was supplied for this failure. Please see ULS logs for the supplied correlation ID for more information.";
	}
}
