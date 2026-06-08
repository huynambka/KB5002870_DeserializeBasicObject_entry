using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.Utilities;
using OneDrive.Activity;
using OneDrive.Activity.Alerts;
using OneDrive.Activity.Events;
using OneDrive.Activity.Identity;
using OneDrive.Activity.Objects;

namespace Microsoft.SharePoint.Alerts;

internal sealed class SPDigestAlertHandler : IAlertNotifyHandler
{
	private static readonly int defaultLcid = 1033;

	private static readonly int defaultItemId = -1;

	private static readonly Guid defaultListId = Guid.Empty;

	private static string templateName = "MicroService.DigestAlertTemplate";

	internal static string templateXml = "\r\n                <AlertTemplate Type=\"Custom\" Name=\"" + templateName + "\" AlwaysNotify=\"True\" DefaultTitle=\"SystemDigestNotification\">\r\n                    <EventTypes IsVisible=\"False\"/>\r\n                    <DeliveryChannels VisibleChannels=\"0x1\" SelectedChannel=\"0x1\"/>\r\n                    <Frequency IsVisible=\"true\" ShowImmediate=\"false\" ShowDaily=\"true\" ShowWeekly=\"false\" ShowTime=\"false\" DefaultFrequency=\"Daily\"/>\r\n                    <Filters IsVisible=\"false\"/>\r\n                    <Properties>\r\n                        <NotificationHandlerAssembly>" + typeof(SPDigestAlertHandler).Assembly.FullName + "</NotificationHandlerAssembly>\r\n                        <NotificationHandlerClassName>" + typeof(SPDigestAlertHandler).FullName + "</NotificationHandlerClassName> \r\n                        <NotificationHandlerProperties></NotificationHandlerProperties>\r\n                    </Properties>\r\n                </AlertTemplate>";

	public bool OnNotification(SPAlertHandlerParams alertHandlerParams)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SendDigestShoulderTapToMicroservice", TaggingUtilities.ReserveTag(22672388u), TaggingUtilities.ReserveTag(22672389u), TaggingUtilities.ReserveTag(22672390u));
		try
		{
			SPAlert a = alertHandlerParams.a;
			if (a == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22672391u), "Digest Notification OnNotification: SPAlert object from SPAlertHandlerParams object is null");
				return false;
			}
			if (a.AlertFrequency != SPAlertFrequency.Daily)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22672392u), "Digest Notification OnNotification: Digest only supports Daily Alert Subscriptions");
				return false;
			}
			string text = SendShoulderTapToMicroservice(alertHandlerParams, a);
			if (text != null)
			{
				sPReliabilityMonitor.Success();
				ULS.SendTraceTag(22672394u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Digest Notification SPDigestAlertHandler OnNotification was successful for AlertId={0}", a.ID);
				return true;
			}
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22672395u), string.Format(CultureInfo.InvariantCulture, "Digest Notification SPDigestAlertHandler OnNotification failed for AlertId={0}", new object[1] { a.ID }));
			return false;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23094280u), "Digest Notification SPDigestAlertHandler OnNotification failed" + ex);
			return false;
		}
	}

	internal static string SendShoulderTapToMicroservice(SPAlertHandlerParams alertHandlerParams, SPAlert spAlert)
	{
		string result = string.Empty;
		try
		{
			using SPSite sPSite = new SPSite(alertHandlerParams.siteId);
			using SPWeb sPWeb = sPSite.OpenWeb(alertHandlerParams.webId);
			SPUser userById = sPWeb.GetUserById(spAlert.UserId);
			if (userById == null)
			{
				ULS.SendTraceTag(23094281u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Digest Notification OnNotification: SPUser object from SPAlertHandlerParams object is null");
			}
			else
			{
				ULS.SendTraceTag(22672396u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Digest Notification: Successfully got SPUser for AlertId={0}", spAlert.ID);
				SPServiceContext context = SPServiceContext.GetContext(sPSite);
				if (context != null)
				{
					SharepointAlert alert = CreateAlertFromSPAlertHandlerParams(alertHandlerParams, spAlert);
					SharePointIdentity recipientIdentity = GetRecipientIdentity(userById, context);
					CultureInfo cultureInfo = GetCultureInfo(alert);
					DigestActivityEvent digestActivityEvent = GetDigestActivityEvent(recipientIdentity, alert);
					List<ActivityIdentity> list = new List<ActivityIdentity>();
					list.Add((ActivityIdentity)(object)recipientIdentity);
					List<ActivityIdentity> recipients = list;
					result = NotificationManager.SendPushNotification((ActivityEvent)(object)digestActivityEvent, recipients, sPWeb, cultureInfo, context);
				}
				else
				{
					ULS.SendTraceTag(23094282u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Digest Notification OnNotification: SPServiceContext is null for SiteId={0}", sPSite.ID);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22672397u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Concat(ex, "Digest Notification: Error instantiating the SPServiceContext, SPSite, SPWeb or SPUser from SPAlertHandlerParams SiteId={0} WebId={1}"), alertHandlerParams.siteId, alertHandlerParams.webId);
		}
		return result;
	}

	internal static SharepointAlert CreateAlertFromSPAlertHandlerParams(SPAlertHandlerParams alertHandlerParams, SPAlert spAlert)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		SharepointAlert val = new SharepointAlert();
		val.AlertTime = GetEventTimeFromSPAlertHandlerParams(spAlert);
		val.EventType = GetAlertActivityTypeFromSPAlert(spAlert);
		val.AlertId = spAlert.ID;
		val.ItemId = GetItemId(spAlert);
		val.ListId = GetListId(spAlert);
		val.Scope = GetAlertScopeFromSPAlertType(spAlert.AlertType);
		val.WebUrl = alertHandlerParams.webUrl;
		val.Lcid = alertHandlerParams.lcid;
		val.Frequency = (AlertFrequency)1;
		((ActivityObject)val).ItemType = (StorageItemType)8;
		return val;
	}

	internal static int GetItemId(SPAlert spAlert)
	{
		try
		{
			return spAlert.ItemID;
		}
		catch (Exception)
		{
			return defaultItemId;
		}
	}

	internal static Guid GetListId(SPAlert spAlert)
	{
		try
		{
			return spAlert.ListID;
		}
		catch (Exception)
		{
			return defaultListId;
		}
	}

	internal static CultureInfo GetCultureInfo(SharepointAlert alert)
	{
		try
		{
			return new CultureInfo(alert.Lcid);
		}
		catch (CultureNotFoundException)
		{
			ULS.SendTraceTag(22672398u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Digest Notification: User or Web does not have a valid Lcid; Defaulting CultureInfo to {0}", defaultLcid);
			return new CultureInfo(defaultLcid);
		}
	}

	internal static SharePointIdentity GetRecipientIdentity(SPUser spUser, SPServiceContext serviceContext)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		string userPrincipalName = SPUtility.EnsureDecodedUserLoginName(spUser.LoginName);
		string microserviceSharePointTenantId = MicroServiceUtilities.GetMicroserviceSharePointTenantId("notify", serviceContext);
		SharePointIdentity val = new SharePointIdentity();
		((AzureAdActivityIdentityBase)val).Email = spUser.Email ?? string.Empty;
		((ActivityIdentity)val).FriendlyName = spUser.Name;
		((AzureAdUserActivityIdentity)val).UserType = (UserType)0;
		val.IsAnonymous = false;
		((AzureAdActivityIdentityBase)val).ObjectId = string.Empty;
		((AzureAdActivityIdentityBase)val).TenantId = microserviceSharePointTenantId;
		((AzureAdActivityIdentityBase)val).TenantUrl = string.Empty;
		((AzureAdUserActivityIdentity)val).UserPrincipalName = userPrincipalName;
		return val;
	}

	internal static AlertActivityType GetAlertActivityTypeFromSPAlert(SPAlert spAlert)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		AlertActivityType val = (AlertActivityType)(spAlert.EventType switch
		{
			SPEventType.Modify => 2, 
			SPEventType.Add => 1, 
			SPEventType.Delete => 3, 
			SPEventType.All => -1, 
			SPEventType.Discussion => 4, 
			_ => 2, 
		});
		ULS.SendTraceTag(22672399u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPDigestAlertHandler alert activity type retrieved from SPAlert is '{0}'.", val);
		return val;
	}

	internal static AlertScope GetAlertScopeFromSPAlertType(SPAlertType alertType)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (Enum.TryParse<AlertScope>(alertType.ToString(), out AlertScope result))
		{
			ULS.SendTraceTag(22672400u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPDigestAlertHandler alert scope retrieved from SPAlert is '{0}'.", result);
			return result;
		}
		return (AlertScope)0;
	}

	internal static DateTime GetEventTimeFromSPAlertHandlerParams(SPAlert spAlert, DateTime? defaultDateTime = null)
	{
		DateTime dateTime = defaultDateTime ?? DateTime.UtcNow;
		dateTime = spAlert.AlertTime;
		ULS.SendTraceTag(22672401u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPDigestAlertHandler alert time retrieved from SPAlert is '{0}'.", dateTime);
		return dateTime;
	}

	internal static void InsertMicroserviceDigestAlertTemplate(SPWebService wssService)
	{
		if (wssService != null)
		{
			SPAlertTemplateCollection sPAlertTemplateCollection = new SPAlertTemplateCollection(wssService);
			SPAlertTemplate value = sPAlertTemplateCollection.GetValue<SPAlertTemplate>(templateName);
			if (null == value)
			{
				ULS.SendTraceTag(22672402u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Creating Microservice Digest alert template '{0}'.", templateName);
				value = sPAlertTemplateCollection.Add();
				value.Name = templateName;
				value.Xml = templateXml;
				value.Update();
			}
			else
			{
				ULS.SendTraceTag(22672403u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Microservice Digest alert template '{0}' already exists.", templateName);
			}
		}
		else
		{
			ULS.SendTraceTag(22672404u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPWebService object is NULL.");
		}
	}

	private static DigestActivityEvent GetDigestActivityEvent(SharePointIdentity recipient, SharepointAlert alert)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DigestActivityEvent val = new DigestActivityEvent();
		((ActivityEvent)val).Actor = (ActivityIdentity)(object)recipient;
		((ActivityEvent)val).Object = (ActivityObject)(object)alert;
		((ActivityEvent)val).Timestamp = DateTime.UtcNow;
		((ActivityEvent)val).ActivityId = Guid.NewGuid().ToString();
		return val;
	}
}
