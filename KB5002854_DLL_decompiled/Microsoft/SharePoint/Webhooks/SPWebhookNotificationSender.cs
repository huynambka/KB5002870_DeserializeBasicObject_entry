using System;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Webhooks;

internal class SPWebhookNotificationSender
{
	private const int NotificationTimeoutInMs = 5000;

	private const string NotificationContentType = "application/json";

	private JavaScriptSerializer serializer;

	public SPWebhookNotificationSender(JavaScriptSerializer serializer)
	{
		this.serializer = serializer;
	}

	internal SPWebhookNotificationStatus SendWebhookNotification(SPWorkItem workItem, SPWebhookWorkItemProperties workItemProperties, Guid webId)
	{
		SPWebhookNotificationStatus sPWebhookNotificationStatus = SPWebhookNotificationStatus.ErrorUnknown;
		string text = ((workItem != null) ? workItem.Id.ToString() : "N/A");
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWebhookNotificationSender_SendWebhookNotification", TaggingUtilities.ReserveTag(18409233u), TaggingUtilities.ReserveTag(18409234u), TaggingUtilities.ReserveTag(18409235u), SPLogType.Diagnostic))
		{
			SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, new SPSiteSubscriptionIdentifier(workItemProperties.TenantId));
			SPServiceContextScope sPServiceContextScope = new SPServiceContextScope(context);
			try
			{
				Uri callbackUri = workItemProperties.CallbackUri;
				HttpWebRequest httpWebRequest = CreateNotificationWebRequest(callbackUri, workItemProperties.Context);
				SPWebhookNotificationPayload sPWebhookNotificationPayload = new SPWebhookNotificationPayload();
				sPWebhookNotificationPayload.AddEvent(new SPWebhookNotificationEvent(workItemProperties, webId));
				string value = serializer.Serialize(sPWebhookNotificationPayload);
				try
				{
					ULS.SendTraceTag(18163148u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Sending notification for work item ID: [{0}]", text);
					using (StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream(), Encoding.UTF8))
					{
						streamWriter.Write(value);
					}
					using HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
					SPWebhookUtilities.LogHttpWebResponse(httpWebResponse);
					sPWebhookNotificationStatus = GetStatusFromHttpStatusCode(httpWebResponse.StatusCode, SPWebhookNotificationStatus.Success);
				}
				catch (WebException webException)
				{
					sPWebhookNotificationStatus = HandleNotificationWebException(webException);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(18163150u, ULSCat.msoulscat_WSS_General, ex, "Caught Exception calling the webhook.");
					sPWebhookNotificationStatus = SPWebhookNotificationStatus.ErrorException;
				}
				switch (sPWebhookNotificationStatus)
				{
				case SPWebhookNotificationStatus.Success:
					sPReliabilityMonitor.Success();
					break;
				case SPWebhookNotificationStatus.ErrorClientError:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409236u), "HTTP ClientError response code.");
					break;
				case SPWebhookNotificationStatus.ErrorExpectedClientError:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763554u), "Expected HTTP ClientError response code.");
					break;
				case SPWebhookNotificationStatus.ErrorException:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409237u), "Caught an uncategorized Exception.");
					break;
				case SPWebhookNotificationStatus.ErrorNotFound:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19251396u), "HTTP NotFound response code.");
					break;
				case SPWebhookNotificationStatus.ErrorRedirect:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409238u), "HTTP Redirect response code.");
					break;
				case SPWebhookNotificationStatus.ErrorServerError:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409239u), "HTTP ServerError response code.");
					break;
				case SPWebhookNotificationStatus.ErrorTimeout:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19251397u), "Timeout sending notification.");
					break;
				case SPWebhookNotificationStatus.ErrorWebException:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409241u), "Caught an uncategorized WebException.");
					break;
				default:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409242u), "Unknown error.");
					break;
				}
			}
			finally
			{
				sPServiceContextScope?.Dispose();
			}
		}
		ULS.SendTraceTag(18163151u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Work item ID: [{0}]; Final Status: [{1}]", text, sPWebhookNotificationStatus);
		return sPWebhookNotificationStatus;
	}

	internal static HttpWebRequest CreateNotificationWebRequest(Uri callbackUri, string context)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(callbackUri);
		SPWebhookUtilities.ConfigureHttpWebRequest(httpWebRequest, 5000, context);
		httpWebRequest.ContentType = "application/json";
		return httpWebRequest;
	}

	internal static SPWebhookNotificationStatus HandleNotificationWebException(WebException webException)
	{
		SPWebhookNotificationStatus result = SPWebhookNotificationStatus.ErrorWebException;
		if (webException != null)
		{
			if (webException.Status == WebExceptionStatus.Timeout)
			{
				ULS.SendTraceTag(18163152u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Encountered a timeout calling the webhook.");
				result = SPWebhookNotificationStatus.ErrorTimeout;
			}
			else if (webException.Response is HttpWebResponse httpWebResponse)
			{
				result = GetStatusFromHttpStatusCode(httpWebResponse.StatusCode, SPWebhookNotificationStatus.ErrorWebException);
			}
			ULS.SendExceptionTag(18163153u, ULSCat.msoulscat_WSS_General, webException, "Caught WebException calling the webhook.");
			SPWebhookUtilities.LogWebException(webException);
		}
		return result;
	}

	internal static SPWebhookNotificationStatus GetStatusFromHttpStatusCode(HttpStatusCode httpStatusCode, SPWebhookNotificationStatus defaultStatus)
	{
		SPWebhookNotificationStatus result = SPWebhookNotificationStatus.ErrorUnknown;
		bool flag = false;
		if (httpStatusCode == HttpStatusCode.NotFound)
		{
			ULS.SendTraceTag(19251398u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Response code returned by webhook was NotFound [{0}].  Will treat as NotFound.", httpStatusCode);
			result = SPWebhookNotificationStatus.ErrorNotFound;
			flag = true;
		}
		else if (!SPKillSwitch.IsActivated(SPWebhookUtilities.WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
		{
			switch (httpStatusCode)
			{
			case HttpStatusCode.Conflict:
				ULS.SendTraceTag(21763555u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Response code returned by webhook was Conflict [{0}].  Will treat as an expected client failure.", httpStatusCode);
				result = SPWebhookNotificationStatus.ErrorExpectedClientError;
				flag = true;
				break;
			case HttpStatusCode.Forbidden:
				ULS.SendTraceTag(21763584u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Response code returned by webhook was Forbidden [{0}].  Will treat as an expected client failure.", httpStatusCode);
				result = SPWebhookNotificationStatus.ErrorExpectedClientError;
				flag = true;
				break;
			case HttpStatusCode.Unauthorized:
				ULS.SendTraceTag(21763585u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Response code returned by webhook was Unauthorized [{0}].  Will treat as an expected client failure.", httpStatusCode);
				result = SPWebhookNotificationStatus.ErrorExpectedClientError;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			if (httpStatusCode < HttpStatusCode.OK)
			{
				ULS.SendTraceTag(18367188u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Response code returned by webhook was less than 200 [{0}].  Will treat as a failure.", httpStatusCode);
				result = SPWebhookNotificationStatus.ErrorUnknown;
			}
			else if (httpStatusCode <= (HttpStatusCode)299)
			{
				ULS.SendTraceTag(18367189u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Response code returned by webhook was Successful [{0}].  Will treat as default [{1}].", httpStatusCode, defaultStatus);
				result = defaultStatus;
			}
			else if (httpStatusCode <= (HttpStatusCode)399)
			{
				ULS.SendTraceTag(18163149u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Response code returned by webhook was a redirect [{0}].  Will treat as a failure.", httpStatusCode);
				result = SPWebhookNotificationStatus.ErrorRedirect;
			}
			else if (httpStatusCode <= (HttpStatusCode)499)
			{
				ULS.SendTraceTag(18367190u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Response code returned by webhook was a Client Error [{0}].  Will treat as a client failure.", httpStatusCode);
				result = SPWebhookNotificationStatus.ErrorClientError;
			}
			else if (httpStatusCode <= (HttpStatusCode)599)
			{
				ULS.SendTraceTag(18367191u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Response code returned by webhook was a Server Error [{0}].  Will treat as a server failure.", httpStatusCode);
				result = SPWebhookNotificationStatus.ErrorServerError;
			}
			else
			{
				ULS.SendTraceTag(18367192u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Response code returned by webhook was 600 or greater [{0}].  Will treat as a failure.", httpStatusCode);
				result = SPWebhookNotificationStatus.ErrorUnknown;
			}
		}
		return result;
	}
}
