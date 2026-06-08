using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Resources;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using OneDrive.Activity.Email;
using OneDrive.Activity.Events;
using OneDrive.Activity.Identity;
using OneDrive.Activity.Notifications;
using OneDrive.Activity.Serialization;

namespace Microsoft.SharePoint.MicroService
{
	// Token: 0x02001D18 RID: 7448
	public static class NotificationManager
	{
		// Token: 0x060126B8 RID: 75448 RVA: 0x007122B5 File Offset: 0x007104B5
		public static string SendPushNotification(ActivityEvent activityEvent, List<ActivityIdentity> recipients, SPWeb web)
		{
			return NotificationManager.SendPushNotification(activityEvent, recipients, web, CultureInfo.CurrentUICulture, null, null, null);
		}

		// Token: 0x060126B9 RID: 75449 RVA: 0x007122C7 File Offset: 0x007104C7
		internal static string SendPushNotification(ActivityEvent activityEvent, List<ActivityIdentity> recipients, SPWeb web, List<string> ccRecipients, List<string> bccRecipients)
		{
			return NotificationManager.SendPushNotification(activityEvent, recipients, web, CultureInfo.CurrentUICulture, null, ccRecipients, bccRecipients);
		}

		// Token: 0x060126BA RID: 75450 RVA: 0x007122DC File Offset: 0x007104DC
		internal static string SendPushNotification(ActivityEvent activityEvent, List<ActivityIdentity> recipients, SPWeb web, CultureInfo cultureInfo, SPServiceContext serviceContext = null, List<string> ccRecipients = null, List<string> bccRecipients = null)
		{
			string text;
			NotificationManager.SendOrQueueBackgroundPushNotification(activityEvent, recipients, web, cultureInfo, ccRecipients, bccRecipients, out text);
			return text;
		}

		// Token: 0x060126BB RID: 75451 RVA: 0x007122FC File Offset: 0x007104FC
		internal static bool SendPushNotificationWithBackgroundRequest(ActivityEvent activityEvent, List<ActivityIdentity> recipients, SPWeb web, CultureInfo cultureInfo, SPServiceContext serviceContext = null, List<string> ccRecipients = null, List<string> bccRecipients = null)
		{
			string text;
			return NotificationManager.SendOrQueueBackgroundPushNotification(activityEvent, recipients, web, cultureInfo, ccRecipients, bccRecipients, out text);
		}

		// Token: 0x060126BC RID: 75452 RVA: 0x00712318 File Offset: 0x00710518
		private static bool SendOrQueueBackgroundPushNotification(ActivityEvent activityEvent, List<ActivityIdentity> recipients, SPWeb web, CultureInfo cultureInfo, List<string> ccRecipients, List<string> bccRecipients, out string result)
		{
			result = null;
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SendPushNotificationRequest", TaggingUtilities.ReserveTag(18358431U), TaggingUtilities.ReserveTag(18358432U), TaggingUtilities.ReserveTag(18358433U), SPLogType.Engagement, null))
			{
				try
				{
					using (SPSmtpClient spsmtpClient = new SPSmtpClient(web.Site))
					{
						ResourceManager sprm = CoreResource._SPRM;
						List<string> list;
						MailMessage emailMessage = ActivityEmailer.GetEmailMessage<ActivityEvent>(activityEvent, sprm, cultureInfo, recipients, out list);
						if (list.Count > 0)
						{
							ULS.SendTraceTag(36541320U, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.High, "Notificationmanager.SendOrQueueBackgroundPushNotification: Unable to resolve the following email addresses: {0}", new object[] { string.Join(",", list.ToArray()) });
						}
						ULS.SendTraceTag(36541321U, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.Medium, "Notificationmanager.SendOrQueueBackgroundPushNotification: Sending email to {0}", new object[] { emailMessage.To.ToString() });
						if (!SPMailMessageHelper.TrySendMailMessage(spsmtpClient, emailMessage, null, null, false, false, null))
						{
							ULS.SendTraceTag(36541322U, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.Unexpected, "Notificationmanager.SendOrQueueBackgroundPushNotification: Failed to send email to {0}", new object[] { emailMessage.To.ToString() });
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36541323U), string.Format(CultureInfo.InvariantCulture, "Failed to send email.", new object[0]), null);
							flag = false;
						}
						else
						{
							spreliabilityMonitor.Success(null);
							flag = true;
						}
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18974434U), ex.ToString(), null);
					throw;
				}
			}
			return flag;
		}

		// Token: 0x060126BD RID: 75453 RVA: 0x007124E0 File Offset: 0x007106E0
		public static string CreatePushNotificationSubscription(string payload, string mysiteUrl)
		{
			string text2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreatePushNotificationSubscriptionRequest", TaggingUtilities.ReserveTag(18974435U), TaggingUtilities.ReserveTag(18974464U), TaggingUtilities.ReserveTag(18974465U), SPLogType.Engagement, null))
			{
				try
				{
					byte[] bytes = Encoding.ASCII.GetBytes(payload);
					ULS.SendTraceTag(19138134U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Serializing subscription for mysite url {0}.", new object[] { mysiteUrl });
					Dictionary<string, string> dictionary = NotificationManager.GenerateHttpHeadersForPushNotificationSubscription(mysiteUrl);
					string text = NotificationManager.MakeRequestWithRetries(bytes, MicroServiceUtilities.RequestType.POST, "api/v2/pushnotificationsubscriptions", dictionary, null, false);
					if (!string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(19138135U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Request was successfull returned with body {0}.", new object[] { text });
						spreliabilityMonitor.Success(null);
						text2 = text;
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18974467U), string.Format(CultureInfo.InvariantCulture, "Request failed after using primary and backup urls.", new object[0]), null);
						text2 = null;
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18974468U), ex.ToString(), null);
					throw;
				}
			}
			return text2;
		}

		// Token: 0x060126BE RID: 75454 RVA: 0x00712608 File Offset: 0x00710808
		public static string UpdatePushNotificationSubscription(string payload, string subscriptionId, string mysiteUrl)
		{
			string text3;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("UpdatePushNotificationSubscriptionRequest", TaggingUtilities.ReserveTag(18974469U), TaggingUtilities.ReserveTag(18974470U), TaggingUtilities.ReserveTag(18974471U), SPLogType.Engagement, null))
			{
				try
				{
					byte[] bytes = Encoding.ASCII.GetBytes(payload);
					ULS.SendTraceTag(19138136U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Updating subscription id {0} for mysite url {1}.", new object[] { subscriptionId, mysiteUrl });
					string text = string.Format("api/v2/pushnotificationsubscriptions?id={0}", subscriptionId);
					Dictionary<string, string> dictionary = NotificationManager.GenerateHttpHeadersForPushNotificationSubscription(mysiteUrl);
					string text2 = NotificationManager.MakeRequestWithRetries(bytes, MicroServiceUtilities.RequestType.PUT, text, dictionary, null, false);
					if (!string.IsNullOrEmpty(text2))
					{
						ULS.SendTraceTag(19138137U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Request was successfull returned with body {0}.", new object[] { text2 });
						spreliabilityMonitor.Success(null);
						text3 = text2;
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18974473U), string.Format(CultureInfo.InvariantCulture, "Request failed after using primary and backup urls.", new object[0]), null);
						text3 = null;
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18974474U), ex.ToString(), null);
					throw;
				}
			}
			return text3;
		}

		// Token: 0x060126BF RID: 75455 RVA: 0x00712744 File Offset: 0x00710944
		public static void DeletePushNotificationSubscription(string subscriptionId, string mysiteUrl)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("DeletePushNotificationSubscriptionRequest", TaggingUtilities.ReserveTag(18974475U), TaggingUtilities.ReserveTag(18974476U), TaggingUtilities.ReserveTag(18974477U), SPLogType.Engagement, null))
			{
				try
				{
					ULS.SendTraceTag(19138138U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Deleting subscription id {0} for mysite url {1}.", new object[] { subscriptionId, mysiteUrl });
					string text = string.Format("api/v2/pushnotificationsubscriptions?id={0}", subscriptionId);
					Dictionary<string, string> dictionary = NotificationManager.GenerateHttpHeadersForPushNotificationSubscription(mysiteUrl);
					string text2 = NotificationManager.MakeRequestWithRetries(null, MicroServiceUtilities.RequestType.DELETE, text, dictionary, null, false);
					if (text2 != null)
					{
						ULS.SendTraceTag(19138139U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Request was successfull returned with body {0}.", new object[] { text2 });
						spreliabilityMonitor.Success(null);
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18974479U), string.Format(CultureInfo.InvariantCulture, "Request failed after using primary and backup urls.", new object[0]), null);
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18974480U), ex.ToString(), null);
					throw;
				}
			}
		}

		// Token: 0x060126C0 RID: 75456 RVA: 0x00712864 File Offset: 0x00710A64
		public static string GetNotificationSubscriptions(string mysiteUrl)
		{
			string text2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetNotificationSubscriptionsRequest", TaggingUtilities.ReserveTag(36440198U), TaggingUtilities.ReserveTag(36440199U), TaggingUtilities.ReserveTag(36440200U), SPLogType.Engagement, null))
			{
				try
				{
					ULS.SendTraceTag(36440201U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Getting subscriptions for mysite url {0}.", new object[] { mysiteUrl });
					Dictionary<string, string> dictionary = NotificationManager.GenerateHttpHeadersForPushNotificationSubscription(mysiteUrl);
					string text = NotificationManager.MakeRequestWithRetries(null, MicroServiceUtilities.RequestType.GET, "api/v2/pushnotificationsubscriptions", dictionary, null, false);
					if (text != null)
					{
						ULS.SendTraceTag(36440202U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Request was successfull returned with body {0}.", new object[] { text });
						spreliabilityMonitor.Success(null);
						text2 = text;
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36440203U), string.Format(CultureInfo.InvariantCulture, "Request failed after using primary and backup urls.", new object[0]), null);
						text2 = null;
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36440204U), ex.ToString(), null);
					throw;
				}
			}
			return text2;
		}

		// Token: 0x060126C1 RID: 75457 RVA: 0x0071297C File Offset: 0x00710B7C
		internal static string MakeRequestWithRetries(byte[] bytes, MicroServiceUtilities.RequestType requestType, string APIPath, Dictionary<string, string> httpHeaders, SPServiceContext serviceContext = null, bool isTimerJob = false)
		{
			string[] array = MicroServiceUtilities.GetServiceEndpointUrlWithCookie("notify").ToArray();
			return NotificationManager.MakeRequestWithRetries(array, bytes, requestType, APIPath, httpHeaders, serviceContext, isTimerJob);
		}

		// Token: 0x060126C2 RID: 75458 RVA: 0x007129A8 File Offset: 0x00710BA8
		internal static byte[] PrepareBinaryPayload(ActivityEvent activityEvent, List<ActivityIdentity> recipients, List<string> ccRecipients, List<string> bccRecipients)
		{
			ActivityEventNotificationJsonSerializer activityEventNotificationJsonSerializer = new ActivityEventNotificationJsonSerializer(null, false);
			ActivityEventNotification activityEventNotification = new ActivityEventNotification();
			activityEventNotification.ActivityEvent = activityEvent;
			activityEventNotification.Recipients = recipients;
			ActivityEventNotification activityEventNotification2 = new ActivityEventNotification
			{
				ActivityEvent = activityEvent,
				Recipients = recipients,
				CcRecipients = ccRecipients,
				BccRecipients = bccRecipients
			};
			ULS.SendTraceTag(36234392U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Serializing activity event {0}.", new object[] { activityEvent.ActivityType });
			return activityEventNotificationJsonSerializer.SerializeToBytes(activityEventNotification2);
		}

		// Token: 0x060126C3 RID: 75459 RVA: 0x00712A30 File Offset: 0x00710C30
		private static string MakeRequestWithRetries(string[] serviceUrls, byte[] bytes, MicroServiceUtilities.RequestType requestType, string APIPath, Dictionary<string, string> httpHeaders, SPServiceContext serviceContext = null, bool isTimerJob = false)
		{
			if (serviceUrls == null || serviceUrls.Count<string>() == 0)
			{
				ULS.SendTraceTag(21606618U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Microservice urls are missing.");
				return null;
			}
			try
			{
				int num = 3 * serviceUrls.Length;
				for (int i = 0; i < num; i++)
				{
					string text = serviceUrls[i % serviceUrls.Length];
					string text2 = SPUrlUtility.CombineUrl(text, APIPath);
					ULS.SendTraceTag(21606619U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "Making {0} request with current retry {1} to url {2}.", new object[]
					{
						requestType.ToString(),
						i,
						text2
					});
					try
					{
						if (serviceContext == null)
						{
							serviceContext = MicroServiceUtilities.GetServiceContext();
						}
						ICredentials spcredentialForAppOnly = MicroServiceUtilities.GetSPCredentialForAppOnly(serviceContext);
						WebRequest webRequest = MicroServiceUtilities.CreateWebRequestToMicroservice(text2, requestType, bytes, spcredentialForAppOnly, 10000, "application/json;odata=verbose", isTimerJob);
						foreach (string text3 in httpHeaders.Keys)
						{
							webRequest.Headers.Add(text3, httpHeaders[text3]);
						}
						string microserviceSharePointTenantId = MicroServiceUtilities.GetMicroserviceSharePointTenantId("notify", serviceContext);
						ULS.SendTraceTag(21606620U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Adding tenant Id header to the request: {0}.", new object[] { microserviceSharePointTenantId });
						webRequest.Headers["X-TenantId"] = microserviceSharePointTenantId;
						webRequest.Headers["X-RetryAttempt"] = (i + 1).ToString();
						webRequest.Headers["X-MaxRetryCount"] = num.ToString();
						if (!SPKillSwitch.IsActivated(NotificationManager.sendCallerIdentificationKillSwitch, "04/13/2018", "sendCallerIdentificationKillSwitch"))
						{
							webRequest.Headers["X-SpoCallerAppid"] = NotificationManager.GetCallerIdentificationForNotificationService();
						}
						using (WebResponse response = webRequest.GetResponse())
						{
							HttpStatusCode statusCode = ((HttpWebResponse)response).StatusCode;
							ULS.SendTraceTag(21606621U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Received status code {0}.", new object[] { statusCode });
							using (StreamReader streamReader = new StreamReader(response.GetResponseStream()))
							{
								if (NotificationManager.successHttpCodes.Contains(statusCode))
								{
									string text4 = streamReader.ReadToEnd().Trim();
									ULS.SendTraceTag(21606622U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Successful request with status code {0} to {1} with result: {2}.", new object[]
									{
										statusCode.ToString(),
										text2,
										text4
									});
									return text4;
								}
								ULS.SendTraceTag(21606623U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Unfailed request with status code {0} with attempt to {1} ", new object[]
								{
									statusCode.ToString(),
									text2
								});
								return null;
							}
						}
					}
					catch (Exception ex)
					{
						if (i == num - 1)
						{
							ULS.SendExceptionTag(21606624U, ULSCat.msoulscat_WSS_MicroServices, ex, "Encountered a network error after trying all servers with max retries: {0}", new object[] { ex.ToString() });
							throw;
						}
						if (ex is WebException)
						{
							WebException ex2 = ex as WebException;
							if (ex2.Response != null)
							{
								HttpStatusCode statusCode2 = ((HttpWebResponse)ex2.Response).StatusCode;
								if (NotificationManager.noRetryHttpCodes.Contains(statusCode2))
								{
									ULS.SendExceptionTag(21606625U, ULSCat.msoulscat_WSS_MicroServices, ex2, "Encountered a no-retry status code {0} from {1}.", new object[]
									{
										statusCode2.ToString(),
										text2
									});
									throw;
								}
								ULS.SendExceptionTag(22365202U, ULSCat.msoulscat_WSS_MicroServices, ex2, "Encountered a retry status code {0} with total attempt {1} from {2}. Retrying next one.", new object[]
								{
									statusCode2.ToString(),
									i,
									text2
								});
							}
						}
						else
						{
							ULS.SendExceptionTag(22365203U, ULSCat.msoulscat_WSS_MicroServices, ex, "Exception occured with total attempt {0} when calling endpoint {1}. Retrying next one.", new object[] { i, text2 });
						}
					}
				}
			}
			catch (Exception ex3)
			{
				ULS.SendExceptionTag(21606627U, ULSCat.msoulscat_WSS_MicroServices, ex3, "Failure hapenned after all retries.", new object[0]);
				throw;
			}
			return null;
		}

		// Token: 0x060126C4 RID: 75460 RVA: 0x00712EB0 File Offset: 0x007110B0
		private static Dictionary<string, string> GenerateHttpHeadersForPushNotificationSubscription(string mysiteUrl)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string text = HttpContext.Current.Request.Headers["Accept-Language"];
			if (!string.IsNullOrWhiteSpace(text))
			{
				dictionary.Add("Accept-Language", text);
			}
			if (!string.IsNullOrWhiteSpace(mysiteUrl))
			{
				dictionary.Add("X-MySiteUrl", mysiteUrl);
			}
			return dictionary;
		}

		// Token: 0x060126C5 RID: 75461 RVA: 0x00712F06 File Offset: 0x00711106
		private static string GetCallerIdentificationForNotificationService()
		{
			if (SPAppRequestContext.Current == null)
			{
				return "NativeApp";
			}
			return SPAppRequestContext.Current.ClientId;
		}

		// Token: 0x0400C269 RID: 49769
		internal const string AADAppId = "3138fe80-4087-4b04-80a6-8866c738028a";

		// Token: 0x0400C26A RID: 49770
		internal const string MicroServiceName = "notify";

		// Token: 0x0400C26B RID: 49771
		internal const string PushNotificationAPIPath = "api/pushnotifications";

		// Token: 0x0400C26C RID: 49772
		internal const string PushNotificationSubscriptionAPIPath = "api/v2/pushnotificationsubscriptions";

		// Token: 0x0400C26D RID: 49773
		internal const string PushNotificationSubscriptionAPIPathWithId = "api/v2/pushnotificationsubscriptions?id={0}";

		// Token: 0x0400C26E RID: 49774
		internal const string AcceptLanguageHeader = "Accept-Language";

		// Token: 0x0400C26F RID: 49775
		private const string MySiteUrlHeader = "X-MySiteUrl";

		// Token: 0x0400C270 RID: 49776
		private const string SpoCallerAppIdHeader = "X-SpoCallerAppid";

		// Token: 0x0400C271 RID: 49777
		private const string TenantIdHeader = "X-TenantId";

		// Token: 0x0400C272 RID: 49778
		private const string RetryAttemptHeader = "X-RetryAttempt";

		// Token: 0x0400C273 RID: 49779
		private const string MaxRetryCountHeader = "X-MaxRetryCount";

		// Token: 0x0400C274 RID: 49780
		private const int MaxRetryCount = 3;

		// Token: 0x0400C275 RID: 49781
		private const int MaxTimeout = 10000;

		// Token: 0x0400C276 RID: 49782
		private const int DefaultWorkItemDelayInMinutes = 5;

		// Token: 0x0400C277 RID: 49783
		private static readonly Guid RefactoredRetryLogicKillSwitch = new Guid("632E71E0-361B-4339-A7F1-16E2747A6013");

		// Token: 0x0400C278 RID: 49784
		private static readonly Guid RefactorForReuseCodeKillswitch = new Guid("1F3FF59C-F7BB-4DB6-8714-2499E5D76951");

		// Token: 0x0400C279 RID: 49785
		private static readonly Guid sendCallerIdentificationKillSwitch = new Guid("B5BA874D-0114-4025-A021-32F39EAED5AF");

		// Token: 0x0400C27A RID: 49786
		private static List<HttpStatusCode> retryHttpCodes = new List<HttpStatusCode>
		{
			HttpStatusCode.InternalServerError,
			HttpStatusCode.ServiceUnavailable,
			HttpStatusCode.BadGateway,
			HttpStatusCode.GatewayTimeout
		};

		// Token: 0x0400C27B RID: 49787
		private static List<HttpStatusCode> successHttpCodes = new List<HttpStatusCode>
		{
			HttpStatusCode.OK,
			HttpStatusCode.NoContent
		};

		// Token: 0x0400C27C RID: 49788
		private static List<HttpStatusCode> noRetryHttpCodes = new List<HttpStatusCode>
		{
			HttpStatusCode.BadRequest,
			HttpStatusCode.NotImplemented,
			HttpStatusCode.MethodNotAllowed
		};
	}
}
