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
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;
using OneDrive.Activity.Email;
using OneDrive.Activity.Events;
using OneDrive.Activity.Identity;
using OneDrive.Activity.Notifications;
using OneDrive.Activity.Serialization;

namespace Microsoft.SharePoint.MicroService;

public static class NotificationManager
{
	internal const string AADAppId = "3138fe80-4087-4b04-80a6-8866c738028a";

	internal const string MicroServiceName = "notify";

	internal const string PushNotificationAPIPath = "api/pushnotifications";

	internal const string PushNotificationSubscriptionAPIPath = "api/v2/pushnotificationsubscriptions";

	internal const string PushNotificationSubscriptionAPIPathWithId = "api/v2/pushnotificationsubscriptions?id={0}";

	internal const string AcceptLanguageHeader = "Accept-Language";

	private const string MySiteUrlHeader = "X-MySiteUrl";

	private const string SpoCallerAppIdHeader = "X-SpoCallerAppid";

	private const string TenantIdHeader = "X-TenantId";

	private const string RetryAttemptHeader = "X-RetryAttempt";

	private const string MaxRetryCountHeader = "X-MaxRetryCount";

	private const int MaxRetryCount = 3;

	private const int MaxTimeout = 10000;

	private const int DefaultWorkItemDelayInMinutes = 5;

	private static readonly Guid RefactoredRetryLogicKillSwitch = new Guid("632E71E0-361B-4339-A7F1-16E2747A6013");

	private static readonly Guid RefactorForReuseCodeKillswitch = new Guid("1F3FF59C-F7BB-4DB6-8714-2499E5D76951");

	private static readonly Guid sendCallerIdentificationKillSwitch = new Guid("B5BA874D-0114-4025-A021-32F39EAED5AF");

	private static List<HttpStatusCode> retryHttpCodes = new List<HttpStatusCode>
	{
		HttpStatusCode.InternalServerError,
		HttpStatusCode.ServiceUnavailable,
		HttpStatusCode.BadGateway,
		HttpStatusCode.GatewayTimeout
	};

	private static List<HttpStatusCode> successHttpCodes = new List<HttpStatusCode>
	{
		HttpStatusCode.OK,
		HttpStatusCode.NoContent
	};

	private static List<HttpStatusCode> noRetryHttpCodes = new List<HttpStatusCode>
	{
		HttpStatusCode.BadRequest,
		HttpStatusCode.NotImplemented,
		HttpStatusCode.MethodNotAllowed
	};

	public static string SendPushNotification(ActivityEvent activityEvent, List<ActivityIdentity> recipients, SPWeb web)
	{
		return SendPushNotification(activityEvent, recipients, web, CultureInfo.CurrentUICulture);
	}

	internal static string SendPushNotification(ActivityEvent activityEvent, List<ActivityIdentity> recipients, SPWeb web, List<string> ccRecipients, List<string> bccRecipients)
	{
		return SendPushNotification(activityEvent, recipients, web, CultureInfo.CurrentUICulture, null, ccRecipients, bccRecipients);
	}

	internal static string SendPushNotification(ActivityEvent activityEvent, List<ActivityIdentity> recipients, SPWeb web, CultureInfo cultureInfo, SPServiceContext serviceContext = null, List<string> ccRecipients = null, List<string> bccRecipients = null)
	{
		SendOrQueueBackgroundPushNotification(activityEvent, recipients, web, cultureInfo, ccRecipients, bccRecipients, out var result);
		return result;
	}

	internal static bool SendPushNotificationWithBackgroundRequest(ActivityEvent activityEvent, List<ActivityIdentity> recipients, SPWeb web, CultureInfo cultureInfo, SPServiceContext serviceContext = null, List<string> ccRecipients = null, List<string> bccRecipients = null)
	{
		string result;
		return SendOrQueueBackgroundPushNotification(activityEvent, recipients, web, cultureInfo, ccRecipients, bccRecipients, out result);
	}

	private static bool SendOrQueueBackgroundPushNotification(ActivityEvent activityEvent, List<ActivityIdentity> recipients, SPWeb web, CultureInfo cultureInfo, List<string> ccRecipients, List<string> bccRecipients, out string result)
	{
		result = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SendPushNotificationRequest", TaggingUtilities.ReserveTag(18358431u), TaggingUtilities.ReserveTag(18358432u), TaggingUtilities.ReserveTag(18358433u));
		try
		{
			using SPSmtpClient smtpClient = new SPSmtpClient(web.Site);
			ResourceManager sPRM = CoreResource._SPRM;
			List<string> list = default(List<string>);
			System.Net.Mail.MailMessage emailMessage = ActivityEmailer.GetEmailMessage<ActivityEvent>(activityEvent, sPRM, cultureInfo, recipients, ref list);
			if (list.Count > 0)
			{
				ULS.SendTraceTag(36541320u, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.High, "Notificationmanager.SendOrQueueBackgroundPushNotification: Unable to resolve the following email addresses: {0}", string.Join(",", list.ToArray()));
			}
			ULS.SendTraceTag(36541321u, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.Medium, "Notificationmanager.SendOrQueueBackgroundPushNotification: Sending email to {0}", emailMessage.To.ToString());
			if (!SPMailMessageHelper.TrySendMailMessage(smtpClient, emailMessage))
			{
				ULS.SendTraceTag(36541322u, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.Unexpected, "Notificationmanager.SendOrQueueBackgroundPushNotification: Failed to send email to {0}", emailMessage.To.ToString());
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36541323u), string.Format(CultureInfo.InvariantCulture, "Failed to send email."));
				return false;
			}
			sPReliabilityMonitor.Success();
			return true;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18974434u), ex.ToString());
			throw;
		}
	}

	public static string CreatePushNotificationSubscription(string payload, string mysiteUrl)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreatePushNotificationSubscriptionRequest", TaggingUtilities.ReserveTag(18974435u), TaggingUtilities.ReserveTag(18974464u), TaggingUtilities.ReserveTag(18974465u));
		try
		{
			byte[] bytes = Encoding.ASCII.GetBytes(payload);
			ULS.SendTraceTag(19138134u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Serializing subscription for mysite url {0}.", mysiteUrl);
			Dictionary<string, string> httpHeaders = GenerateHttpHeadersForPushNotificationSubscription(mysiteUrl);
			string text = MakeRequestWithRetries(bytes, MicroServiceUtilities.RequestType.POST, "api/v2/pushnotificationsubscriptions", httpHeaders);
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(19138135u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Request was successfull returned with body {0}.", text);
				sPReliabilityMonitor.Success();
				return text;
			}
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18974467u), string.Format(CultureInfo.InvariantCulture, "Request failed after using primary and backup urls."));
			return null;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18974468u), ex.ToString());
			throw;
		}
	}

	public static string UpdatePushNotificationSubscription(string payload, string subscriptionId, string mysiteUrl)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UpdatePushNotificationSubscriptionRequest", TaggingUtilities.ReserveTag(18974469u), TaggingUtilities.ReserveTag(18974470u), TaggingUtilities.ReserveTag(18974471u));
		try
		{
			byte[] bytes = Encoding.ASCII.GetBytes(payload);
			ULS.SendTraceTag(19138136u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Updating subscription id {0} for mysite url {1}.", subscriptionId, mysiteUrl);
			string aPIPath = $"api/v2/pushnotificationsubscriptions?id={subscriptionId}";
			Dictionary<string, string> httpHeaders = GenerateHttpHeadersForPushNotificationSubscription(mysiteUrl);
			string text = MakeRequestWithRetries(bytes, MicroServiceUtilities.RequestType.PUT, aPIPath, httpHeaders);
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(19138137u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Request was successfull returned with body {0}.", text);
				sPReliabilityMonitor.Success();
				return text;
			}
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18974473u), string.Format(CultureInfo.InvariantCulture, "Request failed after using primary and backup urls."));
			return null;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18974474u), ex.ToString());
			throw;
		}
	}

	public static void DeletePushNotificationSubscription(string subscriptionId, string mysiteUrl)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DeletePushNotificationSubscriptionRequest", TaggingUtilities.ReserveTag(18974475u), TaggingUtilities.ReserveTag(18974476u), TaggingUtilities.ReserveTag(18974477u));
		try
		{
			ULS.SendTraceTag(19138138u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Deleting subscription id {0} for mysite url {1}.", subscriptionId, mysiteUrl);
			string aPIPath = $"api/v2/pushnotificationsubscriptions?id={subscriptionId}";
			Dictionary<string, string> httpHeaders = GenerateHttpHeadersForPushNotificationSubscription(mysiteUrl);
			string text = MakeRequestWithRetries(null, MicroServiceUtilities.RequestType.DELETE, aPIPath, httpHeaders);
			if (text != null)
			{
				ULS.SendTraceTag(19138139u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Request was successfull returned with body {0}.", text);
				sPReliabilityMonitor.Success();
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18974479u), string.Format(CultureInfo.InvariantCulture, "Request failed after using primary and backup urls."));
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18974480u), ex.ToString());
			throw;
		}
	}

	public static string GetNotificationSubscriptions(string mysiteUrl)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetNotificationSubscriptionsRequest", TaggingUtilities.ReserveTag(36440198u), TaggingUtilities.ReserveTag(36440199u), TaggingUtilities.ReserveTag(36440200u));
		try
		{
			ULS.SendTraceTag(36440201u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Getting subscriptions for mysite url {0}.", mysiteUrl);
			Dictionary<string, string> httpHeaders = GenerateHttpHeadersForPushNotificationSubscription(mysiteUrl);
			string text = MakeRequestWithRetries(null, MicroServiceUtilities.RequestType.GET, "api/v2/pushnotificationsubscriptions", httpHeaders);
			if (text != null)
			{
				ULS.SendTraceTag(36440202u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Request was successfull returned with body {0}.", text);
				sPReliabilityMonitor.Success();
				return text;
			}
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36440203u), string.Format(CultureInfo.InvariantCulture, "Request failed after using primary and backup urls."));
			return null;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36440204u), ex.ToString());
			throw;
		}
	}

	internal static string MakeRequestWithRetries(byte[] bytes, MicroServiceUtilities.RequestType requestType, string APIPath, Dictionary<string, string> httpHeaders, SPServiceContext serviceContext = null, bool isTimerJob = false)
	{
		string[] serviceUrls = MicroServiceUtilities.GetServiceEndpointUrlWithCookie("notify").ToArray();
		return MakeRequestWithRetries(serviceUrls, bytes, requestType, APIPath, httpHeaders, serviceContext, isTimerJob);
	}

	internal static byte[] PrepareBinaryPayload(ActivityEvent activityEvent, List<ActivityIdentity> recipients, List<string> ccRecipients, List<string> bccRecipients)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		ActivityEventNotificationJsonSerializer val = new ActivityEventNotificationJsonSerializer((JsonSerializerSettings)null, false);
		ActivityEventNotification val2 = new ActivityEventNotification();
		val2.ActivityEvent = activityEvent;
		val2.Recipients = recipients;
		ActivityEventNotification val3 = val2;
		ActivityEventNotification val4 = new ActivityEventNotification();
		val4.ActivityEvent = activityEvent;
		val4.Recipients = recipients;
		val4.CcRecipients = ccRecipients;
		val4.BccRecipients = bccRecipients;
		val3 = val4;
		ULS.SendTraceTag(36234392u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Serializing activity event {0}.", activityEvent.ActivityType);
		return val.SerializeToBytes(val3);
	}

	private static string MakeRequestWithRetries(string[] serviceUrls, byte[] bytes, MicroServiceUtilities.RequestType requestType, string APIPath, Dictionary<string, string> httpHeaders, SPServiceContext serviceContext = null, bool isTimerJob = false)
	{
		if (serviceUrls == null || serviceUrls.Count() == 0)
		{
			ULS.SendTraceTag(21606618u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Microservice urls are missing.");
			return null;
		}
		try
		{
			int num = 3 * serviceUrls.Length;
			for (int i = 0; i < num; i++)
			{
				string baseUrlPath = serviceUrls[i % serviceUrls.Length];
				string text = SPUrlUtility.CombineUrl(baseUrlPath, APIPath);
				ULS.SendTraceTag(21606619u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "Making {0} request with current retry {1} to url {2}.", requestType.ToString(), i, text);
				try
				{
					if (serviceContext == null)
					{
						serviceContext = MicroServiceUtilities.GetServiceContext();
					}
					ICredentials sPCredentialForAppOnly = MicroServiceUtilities.GetSPCredentialForAppOnly(serviceContext);
					WebRequest webRequest = MicroServiceUtilities.CreateWebRequestToMicroservice(text, requestType, bytes, sPCredentialForAppOnly, 10000, "application/json;odata=verbose", isTimerJob);
					foreach (string key in httpHeaders.Keys)
					{
						webRequest.Headers.Add(key, httpHeaders[key]);
					}
					string microserviceSharePointTenantId = MicroServiceUtilities.GetMicroserviceSharePointTenantId("notify", serviceContext);
					ULS.SendTraceTag(21606620u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Adding tenant Id header to the request: {0}.", microserviceSharePointTenantId);
					webRequest.Headers["X-TenantId"] = microserviceSharePointTenantId;
					webRequest.Headers["X-RetryAttempt"] = (i + 1).ToString();
					webRequest.Headers["X-MaxRetryCount"] = num.ToString();
					if (!SPKillSwitch.IsActivated(sendCallerIdentificationKillSwitch, "04/13/2018", "sendCallerIdentificationKillSwitch"))
					{
						webRequest.Headers["X-SpoCallerAppid"] = GetCallerIdentificationForNotificationService();
					}
					using WebResponse webResponse = webRequest.GetResponse();
					HttpStatusCode statusCode = ((HttpWebResponse)webResponse).StatusCode;
					ULS.SendTraceTag(21606621u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Received status code {0}.", statusCode);
					using StreamReader streamReader = new StreamReader(webResponse.GetResponseStream());
					if (successHttpCodes.Contains(statusCode))
					{
						string text2 = streamReader.ReadToEnd().Trim();
						ULS.SendTraceTag(21606622u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Successful request with status code {0} to {1} with result: {2}.", statusCode.ToString(), text, text2);
						return text2;
					}
					ULS.SendTraceTag(21606623u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Unfailed request with status code {0} with attempt to {1} ", statusCode.ToString(), text);
					return null;
				}
				catch (Exception ex)
				{
					if (i == num - 1)
					{
						ULS.SendExceptionTag(21606624u, ULSCat.msoulscat_WSS_MicroServices, ex, "Encountered a network error after trying all servers with max retries: {0}", ex.ToString());
						throw;
					}
					if (ex is WebException)
					{
						WebException ex2 = ex as WebException;
						if (ex2.Response != null)
						{
							HttpStatusCode statusCode2 = ((HttpWebResponse)ex2.Response).StatusCode;
							if (noRetryHttpCodes.Contains(statusCode2))
							{
								ULS.SendExceptionTag(21606625u, ULSCat.msoulscat_WSS_MicroServices, ex2, "Encountered a no-retry status code {0} from {1}.", statusCode2.ToString(), text);
								throw;
							}
							ULS.SendExceptionTag(22365202u, ULSCat.msoulscat_WSS_MicroServices, ex2, "Encountered a retry status code {0} with total attempt {1} from {2}. Retrying next one.", statusCode2.ToString(), i, text);
						}
					}
					else
					{
						ULS.SendExceptionTag(22365203u, ULSCat.msoulscat_WSS_MicroServices, ex, "Exception occured with total attempt {0} when calling endpoint {1}. Retrying next one.", i, text);
					}
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(21606627u, ULSCat.msoulscat_WSS_MicroServices, ex3, "Failure hapenned after all retries.");
			throw;
		}
		return null;
	}

	private static Dictionary<string, string> GenerateHttpHeadersForPushNotificationSubscription(string mysiteUrl)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string value = HttpContext.Current.Request.Headers["Accept-Language"];
		if (!string.IsNullOrWhiteSpace(value))
		{
			dictionary.Add("Accept-Language", value);
		}
		if (!string.IsNullOrWhiteSpace(mysiteUrl))
		{
			dictionary.Add("X-MySiteUrl", mysiteUrl);
		}
		return dictionary;
	}

	private static string GetCallerIdentificationForNotificationService()
	{
		if (SPAppRequestContext.Current == null)
		{
			return "NativeApp";
		}
		return SPAppRequestContext.Current.ClientId;
	}
}
