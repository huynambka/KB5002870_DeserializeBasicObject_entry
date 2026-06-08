using System;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Webhooks
{
	// Token: 0x02002446 RID: 9286
	internal class SPWebhookNotificationSender
	{
		// Token: 0x06016D91 RID: 93585 RVA: 0x008B85D5 File Offset: 0x008B67D5
		public SPWebhookNotificationSender(JavaScriptSerializer serializer)
		{
			this.serializer = serializer;
		}

		// Token: 0x06016D92 RID: 93586 RVA: 0x008B85E4 File Offset: 0x008B67E4
		internal SPWebhookNotificationStatus SendWebhookNotification(SPWorkItem workItem, SPWebhookWorkItemProperties workItemProperties, Guid webId)
		{
			SPWebhookNotificationStatus spwebhookNotificationStatus = SPWebhookNotificationStatus.ErrorUnknown;
			string text = ((workItem != null) ? workItem.Id.ToString() : "N/A");
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWebhookNotificationSender_SendWebhookNotification", TaggingUtilities.ReserveTag(18409233U), TaggingUtilities.ReserveTag(18409234U), TaggingUtilities.ReserveTag(18409235U), SPLogType.Diagnostic, null))
			{
				SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, new SPSiteSubscriptionIdentifier(workItemProperties.TenantId));
				using (new SPServiceContextScope(context))
				{
					Uri callbackUri = workItemProperties.CallbackUri;
					HttpWebRequest httpWebRequest = SPWebhookNotificationSender.CreateNotificationWebRequest(callbackUri, workItemProperties.Context);
					SPWebhookNotificationPayload spwebhookNotificationPayload = new SPWebhookNotificationPayload();
					spwebhookNotificationPayload.AddEvent(new SPWebhookNotificationEvent(workItemProperties, webId));
					string text2 = this.serializer.Serialize(spwebhookNotificationPayload);
					try
					{
						ULS.SendTraceTag(18163148U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Sending notification for work item ID: [{0}]", new object[] { text });
						using (StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream(), Encoding.UTF8))
						{
							streamWriter.Write(text2);
						}
						using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
						{
							SPWebhookUtilities.LogHttpWebResponse(httpWebResponse);
							spwebhookNotificationStatus = SPWebhookNotificationSender.GetStatusFromHttpStatusCode(httpWebResponse.StatusCode, SPWebhookNotificationStatus.Success);
						}
					}
					catch (WebException ex)
					{
						spwebhookNotificationStatus = SPWebhookNotificationSender.HandleNotificationWebException(ex);
					}
					catch (Exception ex2)
					{
						ULS.SendExceptionTag(18163150U, ULSCat.msoulscat_WSS_General, ex2, "Caught Exception calling the webhook.", new object[0]);
						spwebhookNotificationStatus = SPWebhookNotificationStatus.ErrorException;
					}
					switch (spwebhookNotificationStatus)
					{
					case SPWebhookNotificationStatus.Success:
						spreliabilityMonitor.Success(null);
						goto IL_0278;
					case SPWebhookNotificationStatus.ErrorException:
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409237U), "Caught an uncategorized Exception.", null);
						goto IL_0278;
					case SPWebhookNotificationStatus.ErrorWebException:
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409241U), "Caught an uncategorized WebException.", null);
						goto IL_0278;
					case SPWebhookNotificationStatus.ErrorRedirect:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409238U), "HTTP Redirect response code.", null);
						goto IL_0278;
					case SPWebhookNotificationStatus.ErrorClientError:
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409236U), "HTTP ClientError response code.", null);
						goto IL_0278;
					case SPWebhookNotificationStatus.ErrorServerError:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409239U), "HTTP ServerError response code.", null);
						goto IL_0278;
					case SPWebhookNotificationStatus.ErrorTimeout:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19251397U), "Timeout sending notification.", null);
						goto IL_0278;
					case SPWebhookNotificationStatus.ErrorNotFound:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19251396U), "HTTP NotFound response code.", null);
						goto IL_0278;
					case SPWebhookNotificationStatus.ErrorExpectedClientError:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763554U), "Expected HTTP ClientError response code.", null);
						goto IL_0278;
					}
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409242U), "Unknown error.", null);
					IL_0278:;
				}
			}
			ULS.SendTraceTag(18163151U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Work item ID: [{0}]; Final Status: [{1}]", new object[] { text, spwebhookNotificationStatus });
			return spwebhookNotificationStatus;
		}

		// Token: 0x06016D93 RID: 93587 RVA: 0x008B8948 File Offset: 0x008B6B48
		internal static HttpWebRequest CreateNotificationWebRequest(Uri callbackUri, string context)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(callbackUri);
			SPWebhookUtilities.ConfigureHttpWebRequest(httpWebRequest, 5000, context);
			httpWebRequest.ContentType = "application/json";
			return httpWebRequest;
		}

		// Token: 0x06016D94 RID: 93588 RVA: 0x008B897C File Offset: 0x008B6B7C
		internal static SPWebhookNotificationStatus HandleNotificationWebException(WebException webException)
		{
			SPWebhookNotificationStatus spwebhookNotificationStatus = SPWebhookNotificationStatus.ErrorWebException;
			if (webException != null)
			{
				if (webException.Status == WebExceptionStatus.Timeout)
				{
					ULS.SendTraceTag(18163152U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Encountered a timeout calling the webhook.");
					spwebhookNotificationStatus = SPWebhookNotificationStatus.ErrorTimeout;
				}
				else
				{
					HttpWebResponse httpWebResponse = webException.Response as HttpWebResponse;
					if (httpWebResponse != null)
					{
						spwebhookNotificationStatus = SPWebhookNotificationSender.GetStatusFromHttpStatusCode(httpWebResponse.StatusCode, SPWebhookNotificationStatus.ErrorWebException);
					}
				}
				ULS.SendExceptionTag(18163153U, ULSCat.msoulscat_WSS_General, webException, "Caught WebException calling the webhook.", new object[0]);
				SPWebhookUtilities.LogWebException(webException);
			}
			return spwebhookNotificationStatus;
		}

		// Token: 0x06016D95 RID: 93589 RVA: 0x008B89F0 File Offset: 0x008B6BF0
		internal static SPWebhookNotificationStatus GetStatusFromHttpStatusCode(HttpStatusCode httpStatusCode, SPWebhookNotificationStatus defaultStatus)
		{
			SPWebhookNotificationStatus spwebhookNotificationStatus = SPWebhookNotificationStatus.ErrorUnknown;
			bool flag = false;
			if (httpStatusCode == HttpStatusCode.NotFound)
			{
				ULS.SendTraceTag(19251398U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Response code returned by webhook was NotFound [{0}].  Will treat as NotFound.", new object[] { httpStatusCode });
				spwebhookNotificationStatus = SPWebhookNotificationStatus.ErrorNotFound;
				flag = true;
			}
			else if (!SPKillSwitch.IsActivated(SPWebhookUtilities.WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
			{
				if (httpStatusCode == HttpStatusCode.Conflict)
				{
					ULS.SendTraceTag(21763555U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Response code returned by webhook was Conflict [{0}].  Will treat as an expected client failure.", new object[] { httpStatusCode });
					spwebhookNotificationStatus = SPWebhookNotificationStatus.ErrorExpectedClientError;
					flag = true;
				}
				else if (httpStatusCode == HttpStatusCode.Forbidden)
				{
					ULS.SendTraceTag(21763584U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Response code returned by webhook was Forbidden [{0}].  Will treat as an expected client failure.", new object[] { httpStatusCode });
					spwebhookNotificationStatus = SPWebhookNotificationStatus.ErrorExpectedClientError;
					flag = true;
				}
				else if (httpStatusCode == HttpStatusCode.Unauthorized)
				{
					ULS.SendTraceTag(21763585U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Response code returned by webhook was Unauthorized [{0}].  Will treat as an expected client failure.", new object[] { httpStatusCode });
					spwebhookNotificationStatus = SPWebhookNotificationStatus.ErrorExpectedClientError;
					flag = true;
				}
			}
			if (!flag)
			{
				if (httpStatusCode < HttpStatusCode.OK)
				{
					ULS.SendTraceTag(18367188U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Response code returned by webhook was less than 200 [{0}].  Will treat as a failure.", new object[] { httpStatusCode });
					spwebhookNotificationStatus = SPWebhookNotificationStatus.ErrorUnknown;
				}
				else if (httpStatusCode <= (HttpStatusCode)299)
				{
					ULS.SendTraceTag(18367189U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Response code returned by webhook was Successful [{0}].  Will treat as default [{1}].", new object[] { httpStatusCode, defaultStatus });
					spwebhookNotificationStatus = defaultStatus;
				}
				else if (httpStatusCode <= (HttpStatusCode)399)
				{
					ULS.SendTraceTag(18163149U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Response code returned by webhook was a redirect [{0}].  Will treat as a failure.", new object[] { httpStatusCode });
					spwebhookNotificationStatus = SPWebhookNotificationStatus.ErrorRedirect;
				}
				else if (httpStatusCode <= (HttpStatusCode)499)
				{
					ULS.SendTraceTag(18367190U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Response code returned by webhook was a Client Error [{0}].  Will treat as a client failure.", new object[] { httpStatusCode });
					spwebhookNotificationStatus = SPWebhookNotificationStatus.ErrorClientError;
				}
				else if (httpStatusCode <= (HttpStatusCode)599)
				{
					ULS.SendTraceTag(18367191U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Response code returned by webhook was a Server Error [{0}].  Will treat as a server failure.", new object[] { httpStatusCode });
					spwebhookNotificationStatus = SPWebhookNotificationStatus.ErrorServerError;
				}
				else
				{
					ULS.SendTraceTag(18367192U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Response code returned by webhook was 600 or greater [{0}].  Will treat as a failure.", new object[] { httpStatusCode });
					spwebhookNotificationStatus = SPWebhookNotificationStatus.ErrorUnknown;
				}
			}
			return spwebhookNotificationStatus;
		}

		// Token: 0x0400E97C RID: 59772
		private const int NotificationTimeoutInMs = 5000;

		// Token: 0x0400E97D RID: 59773
		private const string NotificationContentType = "application/json";

		// Token: 0x0400E97E RID: 59774
		private JavaScriptSerializer serializer;
	}
}
