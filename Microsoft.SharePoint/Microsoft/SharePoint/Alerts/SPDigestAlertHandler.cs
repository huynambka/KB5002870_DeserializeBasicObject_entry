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

namespace Microsoft.SharePoint.Alerts
{
	// Token: 0x02000D2C RID: 3372
	internal sealed class SPDigestAlertHandler : IAlertNotifyHandler
	{
		// Token: 0x06008FB3 RID: 36787 RVA: 0x003E5810 File Offset: 0x003E3A10
		public bool OnNotification(SPAlertHandlerParams alertHandlerParams)
		{
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SendDigestShoulderTapToMicroservice", TaggingUtilities.ReserveTag(22672388U), TaggingUtilities.ReserveTag(22672389U), TaggingUtilities.ReserveTag(22672390U), SPLogType.Engagement, null))
			{
				try
				{
					SPAlert a = alertHandlerParams.a;
					if (a == null)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22672391U), "Digest Notification OnNotification: SPAlert object from SPAlertHandlerParams object is null", null);
						flag = false;
					}
					else if (a.AlertFrequency != SPAlertFrequency.Daily)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22672392U), "Digest Notification OnNotification: Digest only supports Daily Alert Subscriptions", null);
						flag = false;
					}
					else
					{
						string text = SPDigestAlertHandler.SendShoulderTapToMicroservice(alertHandlerParams, a);
						if (text != null)
						{
							spreliabilityMonitor.Success(null);
							ULS.SendTraceTag(22672394U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Digest Notification SPDigestAlertHandler OnNotification was successful for AlertId={0}", new object[] { a.ID });
							flag = true;
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22672395U), string.Format(CultureInfo.InvariantCulture, "Digest Notification SPDigestAlertHandler OnNotification failed for AlertId={0}", new object[] { a.ID }), null);
							flag = false;
						}
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23094280U), "Digest Notification SPDigestAlertHandler OnNotification failed" + ex, null);
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06008FB4 RID: 36788 RVA: 0x003E5968 File Offset: 0x003E3B68
		internal static string SendShoulderTapToMicroservice(SPAlertHandlerParams alertHandlerParams, SPAlert spAlert)
		{
			string text = string.Empty;
			try
			{
				using (SPSite spsite = new SPSite(alertHandlerParams.siteId))
				{
					using (SPWeb spweb = spsite.OpenWeb(alertHandlerParams.webId))
					{
						SPUser userById = spweb.GetUserById(spAlert.UserId);
						if (userById == null)
						{
							ULS.SendTraceTag(23094281U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Digest Notification OnNotification: SPUser object from SPAlertHandlerParams object is null");
						}
						else
						{
							ULS.SendTraceTag(22672396U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Digest Notification: Successfully got SPUser for AlertId={0}", new object[] { spAlert.ID });
							SPServiceContext context = SPServiceContext.GetContext(spsite);
							if (context != null)
							{
								SharepointAlert sharepointAlert = SPDigestAlertHandler.CreateAlertFromSPAlertHandlerParams(alertHandlerParams, spAlert);
								SharePointIdentity recipientIdentity = SPDigestAlertHandler.GetRecipientIdentity(userById, context);
								CultureInfo cultureInfo = SPDigestAlertHandler.GetCultureInfo(sharepointAlert);
								DigestActivityEvent digestActivityEvent = SPDigestAlertHandler.GetDigestActivityEvent(recipientIdentity, sharepointAlert);
								List<ActivityIdentity> list = new List<ActivityIdentity> { recipientIdentity };
								text = NotificationManager.SendPushNotification(digestActivityEvent, list, spweb, cultureInfo, context, null, null);
							}
							else
							{
								ULS.SendTraceTag(23094282U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Digest Notification OnNotification: SPServiceContext is null for SiteId={0}", new object[] { spsite.ID });
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22672397U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, ex + "Digest Notification: Error instantiating the SPServiceContext, SPSite, SPWeb or SPUser from SPAlertHandlerParams SiteId={0} WebId={1}", new object[] { alertHandlerParams.siteId, alertHandlerParams.webId });
			}
			return text;
		}

		// Token: 0x06008FB5 RID: 36789 RVA: 0x003E5B34 File Offset: 0x003E3D34
		internal static SharepointAlert CreateAlertFromSPAlertHandlerParams(SPAlertHandlerParams alertHandlerParams, SPAlert spAlert)
		{
			return new SharepointAlert
			{
				AlertTime = SPDigestAlertHandler.GetEventTimeFromSPAlertHandlerParams(spAlert, null),
				EventType = SPDigestAlertHandler.GetAlertActivityTypeFromSPAlert(spAlert),
				AlertId = spAlert.ID,
				ItemId = SPDigestAlertHandler.GetItemId(spAlert),
				ListId = SPDigestAlertHandler.GetListId(spAlert),
				Scope = SPDigestAlertHandler.GetAlertScopeFromSPAlertType(spAlert.AlertType),
				WebUrl = alertHandlerParams.webUrl,
				Lcid = alertHandlerParams.lcid,
				Frequency = AlertFrequency.Daily,
				ItemType = StorageItemType.Alert
			};
		}

		// Token: 0x06008FB6 RID: 36790 RVA: 0x003E5BC8 File Offset: 0x003E3DC8
		internal static int GetItemId(SPAlert spAlert)
		{
			int itemID;
			try
			{
				itemID = spAlert.ItemID;
			}
			catch (Exception)
			{
				itemID = SPDigestAlertHandler.defaultItemId;
			}
			return itemID;
		}

		// Token: 0x06008FB7 RID: 36791 RVA: 0x003E5BF8 File Offset: 0x003E3DF8
		internal static Guid GetListId(SPAlert spAlert)
		{
			Guid listID;
			try
			{
				listID = spAlert.ListID;
			}
			catch (Exception)
			{
				listID = SPDigestAlertHandler.defaultListId;
			}
			return listID;
		}

		// Token: 0x06008FB8 RID: 36792 RVA: 0x003E5C28 File Offset: 0x003E3E28
		internal static CultureInfo GetCultureInfo(SharepointAlert alert)
		{
			CultureInfo cultureInfo;
			try
			{
				cultureInfo = new CultureInfo(alert.Lcid);
			}
			catch (CultureNotFoundException)
			{
				ULS.SendTraceTag(22672398U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Digest Notification: User or Web does not have a valid Lcid; Defaulting CultureInfo to {0}", new object[] { SPDigestAlertHandler.defaultLcid });
				cultureInfo = new CultureInfo(SPDigestAlertHandler.defaultLcid);
			}
			return cultureInfo;
		}

		// Token: 0x06008FB9 RID: 36793 RVA: 0x003E5C90 File Offset: 0x003E3E90
		internal static SharePointIdentity GetRecipientIdentity(SPUser spUser, SPServiceContext serviceContext)
		{
			string text = SPUtility.EnsureDecodedUserLoginName(spUser.LoginName);
			string microserviceSharePointTenantId = MicroServiceUtilities.GetMicroserviceSharePointTenantId("notify", serviceContext);
			return new SharePointIdentity
			{
				Email = (spUser.Email ?? string.Empty),
				FriendlyName = spUser.Name,
				UserType = UserType.Member,
				IsAnonymous = false,
				ObjectId = string.Empty,
				TenantId = microserviceSharePointTenantId,
				TenantUrl = string.Empty,
				UserPrincipalName = text
			};
		}

		// Token: 0x06008FBA RID: 36794 RVA: 0x003E5D14 File Offset: 0x003E3F14
		internal static AlertActivityType GetAlertActivityTypeFromSPAlert(SPAlert spAlert)
		{
			SPEventType eventType = spAlert.EventType;
			AlertActivityType alertActivityType;
			switch (eventType)
			{
			case SPEventType.All:
				alertActivityType = AlertActivityType.All;
				goto IL_0047;
			case (SPEventType)0:
			case (SPEventType)3:
				break;
			case SPEventType.Add:
				alertActivityType = AlertActivityType.Create;
				goto IL_0047;
			case SPEventType.Modify:
				alertActivityType = AlertActivityType.Edit;
				goto IL_0047;
			case SPEventType.Delete:
				alertActivityType = AlertActivityType.Delete;
				goto IL_0047;
			default:
				if (eventType == SPEventType.Discussion)
				{
					alertActivityType = AlertActivityType.Comment;
					goto IL_0047;
				}
				break;
			}
			alertActivityType = AlertActivityType.Edit;
			IL_0047:
			ULS.SendTraceTag(22672399U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPDigestAlertHandler alert activity type retrieved from SPAlert is '{0}'.", new object[] { alertActivityType });
			return alertActivityType;
		}

		// Token: 0x06008FBB RID: 36795 RVA: 0x003E5D90 File Offset: 0x003E3F90
		internal static AlertScope GetAlertScopeFromSPAlertType(SPAlertType alertType)
		{
			AlertScope alertScope;
			if (Enum.TryParse<AlertScope>(alertType.ToString(), out alertScope))
			{
				ULS.SendTraceTag(22672400U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPDigestAlertHandler alert scope retrieved from SPAlert is '{0}'.", new object[] { alertScope });
				return alertScope;
			}
			return AlertScope.List;
		}

		// Token: 0x06008FBC RID: 36796 RVA: 0x003E5DDC File Offset: 0x003E3FDC
		internal static DateTime GetEventTimeFromSPAlertHandlerParams(SPAlert spAlert, DateTime? defaultDateTime = null)
		{
			DateTime dateTime = defaultDateTime ?? DateTime.UtcNow;
			DateTime alertTime = spAlert.AlertTime;
			ULS.SendTraceTag(22672401U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPDigestAlertHandler alert time retrieved from SPAlert is '{0}'.", new object[] { alertTime });
			return alertTime;
		}

		// Token: 0x06008FBD RID: 36797 RVA: 0x003E5E34 File Offset: 0x003E4034
		internal static void InsertMicroserviceDigestAlertTemplate(SPWebService wssService)
		{
			if (!(wssService != null))
			{
				ULS.SendTraceTag(22672404U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPWebService object is NULL.");
				return;
			}
			SPAlertTemplateCollection spalertTemplateCollection = new SPAlertTemplateCollection(wssService);
			SPAlertTemplate spalertTemplate = spalertTemplateCollection.GetValue<SPAlertTemplate>(SPDigestAlertHandler.templateName);
			if (null == spalertTemplate)
			{
				ULS.SendTraceTag(22672402U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Creating Microservice Digest alert template '{0}'.", new object[] { SPDigestAlertHandler.templateName });
				spalertTemplate = spalertTemplateCollection.Add();
				spalertTemplate.Name = SPDigestAlertHandler.templateName;
				spalertTemplate.Xml = SPDigestAlertHandler.templateXml;
				spalertTemplate.Update();
				return;
			}
			ULS.SendTraceTag(22672403U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Microservice Digest alert template '{0}' already exists.", new object[] { SPDigestAlertHandler.templateName });
		}

		// Token: 0x06008FBE RID: 36798 RVA: 0x003E5EF0 File Offset: 0x003E40F0
		private static DigestActivityEvent GetDigestActivityEvent(SharePointIdentity recipient, SharepointAlert alert)
		{
			return new DigestActivityEvent
			{
				Actor = recipient,
				Object = alert,
				Timestamp = DateTime.UtcNow,
				ActivityId = Guid.NewGuid().ToString()
			};
		}

		// Token: 0x0400504E RID: 20558
		private static readonly int defaultLcid = 1033;

		// Token: 0x0400504F RID: 20559
		private static readonly int defaultItemId = -1;

		// Token: 0x04005050 RID: 20560
		private static readonly Guid defaultListId = Guid.Empty;

		// Token: 0x04005051 RID: 20561
		private static string templateName = "MicroService.DigestAlertTemplate";

		// Token: 0x04005052 RID: 20562
		internal static string templateXml = string.Concat(new string[]
		{
			"\r\n                <AlertTemplate Type=\"Custom\" Name=\"",
			SPDigestAlertHandler.templateName,
			"\" AlwaysNotify=\"True\" DefaultTitle=\"SystemDigestNotification\">\r\n                    <EventTypes IsVisible=\"False\"/>\r\n                    <DeliveryChannels VisibleChannels=\"0x1\" SelectedChannel=\"0x1\"/>\r\n                    <Frequency IsVisible=\"true\" ShowImmediate=\"false\" ShowDaily=\"true\" ShowWeekly=\"false\" ShowTime=\"false\" DefaultFrequency=\"Daily\"/>\r\n                    <Filters IsVisible=\"false\"/>\r\n                    <Properties>\r\n                        <NotificationHandlerAssembly>",
			typeof(SPDigestAlertHandler).Assembly.FullName,
			"</NotificationHandlerAssembly>\r\n                        <NotificationHandlerClassName>",
			typeof(SPDigestAlertHandler).FullName,
			"</NotificationHandlerClassName> \r\n                        <NotificationHandlerProperties></NotificationHandlerProperties>\r\n                    </Properties>\r\n                </AlertTemplate>"
		});
	}
}
