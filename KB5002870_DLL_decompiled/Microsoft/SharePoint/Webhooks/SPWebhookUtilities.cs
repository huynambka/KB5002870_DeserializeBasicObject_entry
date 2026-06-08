using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Webhooks;

internal static class SPWebhookUtilities
{
	internal enum SupportedEvents
	{
		ItemAdded = 10001,
		ItemUpdated,
		ItemDeleted,
		ItemCheckedIn,
		ItemCheckedOut,
		ItemUncheckedOut,
		ItemAttachmentAdded,
		ItemAttachmentDeleted,
		ItemFileMoved,
		ItemFileConverted,
		ItemVersionDeleted
	}

	private const int MaxSubscriptionsForResource = 100;

	internal const string ClientStateHeaderName = "ClientState";

	private const int ValidationTimeoutInMs = 5000;

	private const string ValidationChallengeQueryParameter = "validationtoken";

	internal const string EngagementPrefix = "Webhooks";

	internal static readonly string SPWebhookEventReceiverName = typeof(SPWebhookItemEventReceiver).FullName;

	private static readonly string SPWebhookItemEventReceiverAssemblyFullName = typeof(SPWebhookItemEventReceiver).Assembly.FullName;

	private static readonly string SPWebhookItemEventReceiverClassFullName = typeof(SPWebhookItemEventReceiver).FullName;

	private static readonly string SPVroomWebhookItemEventReceiverAssemblyFullName = "Microsoft.Vroom.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	private static readonly string SPVroomWebhookItemEventReceiverClassFullName = "Microsoft.Vroom.Providers.SPVroomWebhookItemEventReceiver";

	private static readonly Guid WebhookConfigureKeepAliveKillSwitchId = new Guid("C8F97DEE-658F-43AD-8D6D-66295B9FCD37");

	internal static readonly Guid WebhookLoggingImprovementsFeb2017KillSwitchId = new Guid("03B8A12C-34BB-41C8-B962-637B335D13F5");

	internal static readonly Guid DeleteExpiredEventReceiversKillSwitch = new Guid("{18B21E21-EE62-4AC1-90A4-1A56263B09F2}");

	internal static readonly Guid WebhookUpdateResourceDataKillSwitchId = new Guid("85CF1693-6E64-49CE-8599-8D6C4F6F54E9");

	private static readonly Guid DoNotBlockAllErDeletesOnSingleFailureKillSwitch = Guid.Parse("fffb81b7-1a91-4044-9ca5-4603c9d9f365");

	internal static Guid AddWebhook(SPList list, string callbackUrl, string context, DateTime expirationDateTime, Type customERType = null, string resourceData = null)
	{
		if (!SPKillSwitch.IsActivated(WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
		{
			ULS.SendTraceTag(21763594u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Attempting to add a webhook subscription for callback url {0}, expiration {1}", callbackUrl, expirationDateTime.ToUniversalTime());
		}
		ValidateNotificationUrlValue(callbackUrl);
		ValidateClientStateValue(context);
		ValidateExpirationDateTimeValue(expirationDateTime);
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWebhookUtilities_AddWebhook", TaggingUtilities.ReserveTag(18409297u), TaggingUtilities.ReserveTag(18409298u), TaggingUtilities.ReserveTag(18409299u), SPLogType.Diagnostic);
		int num = 0;
		foreach (SPEventReceiverDefinition item in WebhookEventReceivers(list))
		{
			if (item.Url == callbackUrl)
			{
				SPWebhookProperties sPWebhookProperties = new SPWebhookProperties();
				if (sPWebhookProperties.TryDeserializeFromString(item.Data))
				{
					sPReliabilityMonitor.Success();
					return sPWebhookProperties.Id;
				}
			}
			if (item.Type == SPEventReceiverType.ItemAdded)
			{
				num++;
			}
		}
		if (num >= 100)
		{
			string message = SPResource.GetString("WebHookTooManySubscriptionsForResource", 100);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18912071u), message);
			InvalidOperationException ex = new InvalidOperationException(message);
			ex.Data.Add("SPResourceString", "WebHookTooManySubscriptionsForResource");
			throw ex;
		}
		if (ValidateCallbackUrl(callbackUrl, context))
		{
			string appIdentifier = null;
			int userId = 0;
			bool flag = false;
			SPAppRequestContext current2 = SPAppRequestContext.Current;
			if (current2 != null)
			{
				flag = current2.IsAppOnlyRequest;
				appIdentifier = current2.AppIdentifier;
			}
			if (!flag && list != null && list.ParentWeb != null && list.ParentWeb.CurrentUser != null)
			{
				userId = list.ParentWeb.CurrentUser.ID;
			}
			Guid result;
			if (SPKillSwitch.IsActivated(WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
			{
				result = AddWebhookEventReceivers(list, callbackUrl, context, expirationDateTime, userId, appIdentifier, customERType, resourceData);
			}
			else
			{
				try
				{
					result = AddWebhookEventReceivers(list, callbackUrl, context, expirationDateTime, userId, appIdentifier, customERType, resourceData);
				}
				catch (UnauthorizedAccessException)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763595u), "Did not have permission to add event receivers for webhook");
					throw;
				}
			}
			sPReliabilityMonitor.Success();
			return result;
		}
		ULS.SendTraceTag(17313858u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Callback url did not validate {0}", callbackUrl);
		sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409300u), "Callback url did not validate");
		throw new InvalidOperationException(SPResource.GetString("WebHookNotificationUrlValidationFailed", callbackUrl));
	}

	private static void RemoveWebhooks(SPList list, Guid id, bool deleteExpiredWebhooks)
	{
		bool flag = SPKillSwitch.IsActivated(DeleteExpiredEventReceiversKillSwitch, "10/16/2017", "Delete expired event receivers");
		if (!flag && deleteExpiredWebhooks && !Guid.Empty.Equals(id))
		{
			throw new ArgumentException("deleteExpiredWebhooks");
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWebhookUtilities_RemoveWebhook", TaggingUtilities.ReserveTag(19251401u), TaggingUtilities.ReserveTag(19251402u), TaggingUtilities.ReserveTag(19251403u), SPLogType.Diagnostic);
		Stack<SPEventReceiverDefinition> stack = new Stack<SPEventReceiverDefinition>();
		bool flag2 = false;
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (SPEventReceiverDefinition item in WebhookEventReceivers(list))
		{
			SPWebhookProperties sPWebhookProperties = new SPWebhookProperties();
			if (!sPWebhookProperties.TryDeserializeFromString(item.Data) || ((flag || !deleteExpiredWebhooks || !(sPWebhookProperties.ExpirationDateTime.ToUniversalTime() < DateTime.UtcNow)) && !(sPWebhookProperties.Id == id)))
			{
				continue;
			}
			stack.Push(item);
			bool flag3 = false;
			if (flag ? (!flag2) : (!hashSet.Contains(sPWebhookProperties.Id)))
			{
				string value = string.Empty;
				try
				{
					Uri uri = new Uri(item.Url);
					value = uri.Host;
				}
				catch (UriFormatException)
				{
				}
				SPUserEngagement.WriteLog("WebhooksRemoveWebhook", new Dictionary<string, object>
				{
					{ "SubId", id },
					{ "ListId", list.ID },
					{
						"WebId",
						list.ParentWeb.ID
					},
					{
						"SiteId",
						list.ParentWeb.Site.ID
					},
					{ "TenantId", sPWebhookProperties.TenantId },
					{ "AppId", item.AppIdentifier },
					{ "CallbackHost", value }
				});
				if (!flag)
				{
					hashSet.Add(sPWebhookProperties.Id);
				}
				else
				{
					flag2 = true;
				}
			}
		}
		if (SPKillSwitch.IsActivated(WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
		{
			SPEventReceiverDefinition sPEventReceiverDefinition = null;
			while (stack.Count > 0)
			{
				sPEventReceiverDefinition = stack.Pop();
				sPEventReceiverDefinition.Delete();
			}
		}
		else
		{
			bool flag4 = SPKillSwitch.IsActivated(DoNotBlockAllErDeletesOnSingleFailureKillSwitch, "20171117", "DoNotBlockAllErDeletesOnSingleFailureKillSwitch");
			int count = stack.Count;
			List<Exception> list2 = new List<Exception>();
			while (stack.Count > 0)
			{
				try
				{
					SPEventReceiverDefinition sPEventReceiverDefinition2 = stack.Pop();
					sPEventReceiverDefinition2.Delete();
				}
				catch (Exception ex2)
				{
					if (ex2 is UnauthorizedAccessException)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763596u), "Did not have permission to delete event receivers for webhook");
					}
					if (flag4)
					{
						throw;
					}
					list2.Add(ex2);
				}
			}
			ULS.SendTraceTag(25731670u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Successfully deleted {0} of {1} event receivers", count - list2.Count, count);
			if (list2.Count > 0)
			{
				throw new AggregateException("At least one event receiver failed to delete", list2);
			}
		}
		sPReliabilityMonitor.Success();
	}

	internal static void RemoveExpiredWebhooks(SPList list)
	{
		RemoveWebhooks(list, Guid.Empty, deleteExpiredWebhooks: true);
	}

	internal static void RemoveWebhook(SPList list, Guid id)
	{
		RemoveWebhooks(list, id, deleteExpiredWebhooks: false);
	}

	internal static void UpdateWebhook(SPList list, Guid id, string notificationUrl, string context, DateTime expirationDateTime, string resourceData = null)
	{
		if (!SPKillSwitch.IsActivated(WebhookUpdateResourceDataKillSwitchId, "10/20/2017", "Pass resourceData when updating web hooks"))
		{
			UpdateWebhook(list, id, notificationUrl, context, expirationDateTime, setExpirationDateTime: true, resourceData);
		}
		else
		{
			UpdateWebhook(list, id, notificationUrl, context, expirationDateTime, setExpirationDateTime: true);
		}
	}

	private static void UpdateWebhook(SPList list, Guid id, string notificationUrl, string context, DateTime expirationDateTime, bool setExpirationDateTime, string resourceData = null)
	{
		if (!SPKillSwitch.IsActivated(WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
		{
			ULS.SendTraceTag(21763597u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Attempting to update a webhook subscription for ID {0}, callback url {1}, expiration {2}", id, notificationUrl, expirationDateTime.ToUniversalTime());
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWebhookUtilities_UpdateWebhook", TaggingUtilities.ReserveTag(18409301u), TaggingUtilities.ReserveTag(18409302u), TaggingUtilities.ReserveTag(18409303u), SPLogType.Diagnostic);
		Stack<SPEventReceiverDefinition> stack = new Stack<SPEventReceiverDefinition>();
		bool flag = false;
		bool flag2 = false;
		foreach (SPEventReceiverDefinition item in WebhookEventReceivers(list))
		{
			SPWebhookProperties sPWebhookProperties = new SPWebhookProperties();
			if (!sPWebhookProperties.TryDeserializeFromString(item.Data) || !(sPWebhookProperties.Id == id))
			{
				continue;
			}
			bool flag3 = false;
			bool flag4 = false;
			if (item.Url != notificationUrl)
			{
				if (!flag)
				{
					if (!SPKillSwitch.IsActivated(WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
					{
						ULS.SendTraceTag(21763598u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Attempting to validate callback url {0}", notificationUrl);
					}
					ValidateNotificationUrlValue(notificationUrl);
					if (!ValidateCallbackUrl(notificationUrl, context))
					{
						ULS.SendTraceTag(17313859u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Callback url did not validate {0}", notificationUrl);
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409304u), "Callback url did not validate");
						throw new InvalidOperationException(SPResource.GetString("WebHookNotificationUrlValidationFailed", notificationUrl));
					}
					flag = true;
				}
				item.Url = notificationUrl;
				flag3 = true;
			}
			if (resourceData != sPWebhookProperties.Resource)
			{
				ValidateResourceData(resourceData);
				sPWebhookProperties.Resource = resourceData;
				flag3 = true;
			}
			if (context != sPWebhookProperties.Context)
			{
				ValidateClientStateValue(context);
				sPWebhookProperties.Context = context;
				flag3 = true;
			}
			if (setExpirationDateTime && expirationDateTime != sPWebhookProperties.ExpirationDateTime)
			{
				ValidateExpirationDateTimeValue(expirationDateTime);
				flag4 = expirationDateTime > sPWebhookProperties.ExpirationDateTime;
				sPWebhookProperties.ExpirationDateTime = expirationDateTime;
				flag3 = true;
			}
			if (!flag3)
			{
				continue;
			}
			item.Data = sPWebhookProperties.SerializeToString();
			stack.Push(item);
			if (!flag2)
			{
				string value = string.Empty;
				try
				{
					Uri uri = new Uri(item.Url);
					value = uri.Host;
				}
				catch (UriFormatException)
				{
				}
				SPUserEngagement.WriteLog("WebhooksUpdateWebhook", new Dictionary<string, object>
				{
					{ "SubId", id },
					{ "ListId", list.ID },
					{
						"WebId",
						list.ParentWeb.ID
					},
					{
						"SiteId",
						list.ParentWeb.Site.ID
					},
					{ "TenantId", sPWebhookProperties.TenantId },
					{ "AppId", item.AppIdentifier },
					{ "CallbackHost", value },
					{ "IsRenewal", flag4 }
				});
				flag2 = true;
			}
		}
		if (SPKillSwitch.IsActivated(WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
		{
			SPEventReceiverDefinition sPEventReceiverDefinition = null;
			while (stack.Count > 0)
			{
				sPEventReceiverDefinition = stack.Pop();
				sPEventReceiverDefinition.Update();
			}
		}
		else
		{
			try
			{
				SPEventReceiverDefinition sPEventReceiverDefinition2 = null;
				while (stack.Count > 0)
				{
					sPEventReceiverDefinition2 = stack.Pop();
					sPEventReceiverDefinition2.Update();
				}
			}
			catch (UnauthorizedAccessException)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763599u), "Did not have permission to update event receivers for webhook");
				throw;
			}
		}
		sPReliabilityMonitor.Success();
	}

	internal static void ConfigureHttpWebRequest(HttpWebRequest webRequest, int timeoutInMs, string context)
	{
		webRequest.Method = "POST";
		webRequest.Timeout = timeoutInMs;
		webRequest.ReadWriteTimeout = timeoutInMs;
		webRequest.AllowAutoRedirect = false;
		if (!string.IsNullOrEmpty(context))
		{
			webRequest.Headers["ClientState"] = context;
		}
		ConfigurePushChannelHttpWebRequestIfApplicable(webRequest);
	}

	internal static void ConfigurePushChannelHttpWebRequestIfApplicable(HttpWebRequest webRequest)
	{
		if (PushChannelManager.AddAuthenticationIfPushChannelRequest(webRequest))
		{
			SPUserEngagement.WriteLog("WebhooksConfigureHttpWebRequest-AddPushChannelAuth", new Dictionary<string, object> { 
			{
				"CallbackHost",
				webRequest.RequestUri.Host
			} });
		}
	}

	internal static IEnumerable<SPEventReceiverDefinition> WebhookEventReceivers(SPList list)
	{
		foreach (SPEventReceiverDefinition eventReceiver in list.EventReceivers)
		{
			if (eventReceiver.Name == SPWebhookEventReceiverName || (eventReceiver.Assembly == SPVroomWebhookItemEventReceiverAssemblyFullName && eventReceiver.Class == SPVroomWebhookItemEventReceiverClassFullName))
			{
				yield return eventReceiver;
			}
		}
	}

	private static Guid AddWebhookEventReceivers(SPList list, string callbackUrl, string context, DateTime expirationDateTime, int userId, string appIdentifier, Type customERType = null, string resourceData = null)
	{
		SPWebhookProperties sPWebhookProperties = new SPWebhookProperties();
		sPWebhookProperties.Context = context;
		sPWebhookProperties.ExpirationDateTime = expirationDateTime;
		sPWebhookProperties.Resource = resourceData;
		if (list != null && list.ParentWeb != null && list.ParentWeb.Site != null && list.ParentWeb.Site.SiteSubscription != null && list.ParentWeb.Site.SiteSubscription.Id != null)
		{
			sPWebhookProperties.TenantId = list.ParentWeb.Site.SiteSubscription.Id.Id;
		}
		else
		{
			sPWebhookProperties.TenantId = Guid.Empty;
		}
		sPWebhookProperties.UserId = userId;
		foreach (SupportedEvents value2 in Enum.GetValues(typeof(SupportedEvents)))
		{
			SPEventReceiverDefinition sPEventReceiverDefinition = list.EventReceivers.Add();
			string assembly = SPWebhookItemEventReceiverAssemblyFullName;
			string text = SPWebhookItemEventReceiverClassFullName;
			if (customERType != null)
			{
				assembly = customERType.Assembly.FullName;
				text = customERType.FullName;
				if (!typeof(SPWebhookItemEventReceiver).IsAssignableFrom(customERType))
				{
					string text2 = $"Type {customERType.FullName} does not derive from {SPWebhookItemEventReceiverClassFullName} so cannot be used as a webhook event receiver";
					ULS.SendTraceTag(25514954u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2);
					throw new ArgumentException(text2, "customERType");
				}
			}
			sPEventReceiverDefinition.Name = SPWebhookEventReceiverName;
			sPEventReceiverDefinition.Assembly = assembly;
			sPEventReceiverDefinition.Class = text;
			sPEventReceiverDefinition.Type = (SPEventReceiverType)value2;
			sPEventReceiverDefinition.Synchronization = SPEventReceiverSynchronization.Asynchronous;
			sPEventReceiverDefinition.AppIdentifier = appIdentifier;
			sPEventReceiverDefinition.Url = callbackUrl;
			sPEventReceiverDefinition.UrlUse = SPEventReceiverUrlUse.DataOnly;
			sPEventReceiverDefinition.Data = sPWebhookProperties.SerializeToString();
			sPEventReceiverDefinition.Update();
		}
		string value = string.Empty;
		try
		{
			Uri uri = new Uri(callbackUrl);
			value = uri.Host;
		}
		catch (UriFormatException)
		{
		}
		SPUserEngagement.WriteLog("WebhooksAddWebhookEventReceivers", new Dictionary<string, object>
		{
			{ "SubId", sPWebhookProperties.Id },
			{ "ListId", list.ID },
			{
				"WebId",
				list.ParentWeb.ID
			},
			{
				"SiteId",
				list.ParentWeb.Site.ID
			},
			{ "TenantId", sPWebhookProperties.TenantId },
			{ "AppId", appIdentifier },
			{ "CallbackHost", value }
		});
		return sPWebhookProperties.Id;
	}

	private static bool ValidateCallbackUrl(string callbackUrl, string context)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWebhookUtilities_ValidateCallbackUrl", TaggingUtilities.ReserveTag(18409305u), TaggingUtilities.ReserveTag(18409306u), TaggingUtilities.ReserveTag(18409307u), SPLogType.Diagnostic);
		string text = Guid.NewGuid().ToString();
		Uri uri = null;
		try
		{
			UriBuilder uriBuilder = new UriBuilder(new Uri(callbackUrl));
			string text2 = string.Format("{0}={1}", "validationtoken", text);
			if (uriBuilder.Query != null && uriBuilder.Query.Length > 1)
			{
				uriBuilder.Query = uriBuilder.Query.Substring(1) + "&" + text2;
			}
			else
			{
				uriBuilder.Query = text2;
			}
			uri = uriBuilder.Uri;
		}
		catch (UriFormatException ex)
		{
			string text3 = "Caught exception creating the callback validation URL.  Failing validation.";
			ULS.SendExceptionTag(18113303u, ULSCat.msoulscat_WSS_General, ex, text3);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409308u), text3);
			return false;
		}
		if (uri == null)
		{
			string text4 = "Validation URL is null.  Failing validation.";
			ULS.SendTraceTag(18113304u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text4);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409309u), text4);
			return false;
		}
		HttpWebRequest httpWebRequest;
		try
		{
			httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(uri, SPContext.Current);
		}
		catch (SPException ex2)
		{
			string text5 = "Caught SPException calling SPWebRequest.SafeCreate.  This exception type is typically thrown for a blocked request (loopback or intranet).  Failing validation.";
			ULS.SendExceptionTag(19251404u, ULSCat.msoulscat_WSS_General, ex2, text5);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19251405u), text5);
			return false;
		}
		ConfigureHttpWebRequest(httpWebRequest, 5000, context);
		httpWebRequest.ContentLength = 0L;
		try
		{
			using HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			LogHttpWebResponse(httpWebResponse);
			if (httpWebResponse.StatusCode != HttpStatusCode.OK)
			{
				string text6 = string.Format(CultureInfo.InvariantCulture, "Response code returned by callback validation was not OK [{0}].  Failing validation.", new object[1] { httpWebResponse.StatusCode });
				ULS.SendTraceTag(18113305u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text6);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409310u), text6);
				return false;
			}
			using Stream stream = httpWebResponse.GetResponseStream();
			using StreamReader streamReader = new StreamReader(stream);
			int length = text.Length;
			char[] array = new char[length];
			int num = streamReader.ReadBlock(array, 0, length);
			if (num < length)
			{
				string text7 = string.Format(CultureInfo.InvariantCulture, "Challenge response contained fewer characters [{0}] than expected [{1}].  Failing validation.", new object[2] { num, length });
				ULS.SendTraceTag(18113306u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text7);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409311u), text7);
				return false;
			}
			if (!streamReader.EndOfStream)
			{
				string text8 = string.Format(CultureInfo.InvariantCulture, "Challenge response contains more characters than expected [{0}].  Failing validation.", new object[1] { length });
				ULS.SendTraceTag(18113307u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text8);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409312u), text8);
				return false;
			}
			string a = new string(array);
			if (!string.Equals(a, text, StringComparison.Ordinal))
			{
				string text9 = "Challenge response did not equal expected value.  Failing validation.";
				ULS.SendTraceTag(18113308u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text9);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409313u), text9);
				return false;
			}
			ULS.SendTraceTag(18113309u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Callback validation passed.");
			sPReliabilityMonitor.Success();
			return true;
		}
		catch (WebException webException)
		{
			LogValidationWebException(webException);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409314u), "Caught WebException calling the webhook to validate it.  Failing validation.");
			return false;
		}
		catch (Exception ex3)
		{
			string text10 = "Caught Exception calling the webhook to validate it.  Failing validation.";
			ULS.SendExceptionTag(18113310u, ULSCat.msoulscat_WSS_General, ex3, text10);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409315u), text10);
			return false;
		}
	}

	private static void LogValidationWebException(WebException webException)
	{
		if (webException != null)
		{
			if (webException.Status == WebExceptionStatus.Timeout)
			{
				ULS.SendTraceTag(18113311u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Encountered a timeout calling the webhook to validate it.");
			}
			ULS.SendExceptionTag(18113312u, ULSCat.msoulscat_WSS_General, webException, "Caught WebException calling the webhook to validate it.  Failing validation.");
			LogWebException(webException);
		}
	}

	internal static void LogWebException(WebException webException)
	{
		if (webException != null)
		{
			ULS.SendTraceTag(18113313u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebException.Status: {0}", webException.Status.ToString());
			ULS.SendTraceTag(18113314u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebException.Message: {0}", webException.Message);
			LogHttpWebResponse(webException.Response as HttpWebResponse);
		}
	}

	internal static void LogHttpWebResponse(HttpWebResponse httpWebResponse)
	{
		if (httpWebResponse != null)
		{
			ULS.SendTraceTag(18113315u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "HttpWebResponse.StatusCode: {0}", httpWebResponse.StatusCode.ToString());
			ULS.SendTraceTag(18113344u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "HttpWebResponse.ContentType: {0}", httpWebResponse.ContentType);
			ULS.SendTraceTag(18113345u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "HttpWebResponse.ContentLength: {0}", httpWebResponse.ContentLength);
		}
	}

	private static void ValidateClientStateValue(string clientState)
	{
		int num = 80;
		if (clientState != null && clientState.Length > num)
		{
			string message = SPResource.GetString("WebHookParameterValueTooLong", "clientState");
			throw new ArgumentException(message, "clientState");
		}
	}

	private static void ValidateResourceData(string resourceData)
	{
		int num = 60;
		if (resourceData != null && resourceData.Length > num)
		{
			string message = SPResource.GetString("WebHookParameterValueTooLong", "resourceData");
			throw new ArgumentException(message, "resourceData");
		}
	}

	private static void ValidateExpirationDateTimeValue(DateTime expirationDateTime)
	{
		DateTime dateTime = expirationDateTime.ToUniversalTime();
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime2 = utcNow;
		DateTime dateTime3 = utcNow.AddDays(180.0).AddMinutes(90.0);
		if (dateTime < dateTime2)
		{
			string message = SPResource.GetString("WebHookExpirationDateTimeTooEarly", "expirationDateTime");
			throw new ArgumentOutOfRangeException("expirationDateTime", message);
		}
		if (dateTime > dateTime3)
		{
			string message2 = SPResource.GetString("WebHookExpirationDateTimeTooLate", "expirationDateTime");
			throw new ArgumentOutOfRangeException("expirationDateTime", message2);
		}
	}

	private static void ValidateNotificationUrlValue(string notificationUrl)
	{
		if (notificationUrl != null)
		{
			if (notificationUrl.Length == 0)
			{
				string message = SPResource.GetString("WebHookParameterValueEmpty", "notificationUrl");
				throw new ArgumentException(message, "notificationUrl");
			}
			if (notificationUrl.Length > 1024)
			{
				string message2 = SPResource.GetString("WebHookParameterValueTooLong", "notificationUrl");
				throw new ArgumentException(message2, "notificationUrl");
			}
		}
	}
}
