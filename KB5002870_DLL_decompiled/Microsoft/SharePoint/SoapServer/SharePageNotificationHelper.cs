using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.Utilities;
using OneDrive.Activity.Events;
using OneDrive.Activity.Objects;

namespace Microsoft.SharePoint.SoapServer;

public class SharePageNotificationHelper
{
	private static readonly Guid UseSharepointItemKillSwitch = new Guid("e416375f-14fa-4576-a90a-e66b106530e2");

	private static readonly Guid AddCustomTitleDescriptionKillSwitch = new Guid("29f9d358-6b48-4dd2-9d10-458f2a90729a");

	public static void SendPagePreviewToNotification(SPWeb web, SPListItem listItem, string mailMessage, List<string> emailAddresses)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("SharePageByEmail.SendPushNotification", TaggingUtilities.ReserveTag(21767309u), TaggingUtilities.ReserveTag(21767310u), TaggingUtilities.ReserveTag(21767311u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
			ShareActivityEvent shareActivityEventInternal = SPSharingEmailHelper.GetShareActivityEventInternal(web, listItem, string.Empty, false);
			SPSharingEmailDataProvider val2 = new SPSharingEmailDataProvider(web, web.CurrentUser, (List<SPUser>)null, emailAddresses, (List<string>)null, (List<string>)null, listItem, mailMessage, currentUICulture, string.Empty, string.Empty, (string)null);
			val2.ConfigShareEventForSendingEmail(shareActivityEventInternal);
			string text = (listItem[SPBuiltInFieldId.EncodedAbsUrl] as string) ?? string.Empty;
			SharePointPageDataProvider sharePointPageDataProvider = new SharePointPageDataProvider(text);
			SPEmbedMetadata embedMetadata = sharePointPageDataProvider.GetEmbedData().EmbedMetadata;
			if (!SPKillSwitch.IsActivated(UseSharepointItemKillSwitch, "3/2/2017", "SOX_RichSharing_UseSharepointItem"))
			{
				ActivityObject obj = ((ActivityEvent)shareActivityEventInternal).Object;
				SharepointItem val3 = (SharepointItem)(object)((obj is SharepointItem) ? obj : null);
				if (val3 != null)
				{
					UriBuilder uriBuilder = new UriBuilder(text);
					NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder.Query);
					nameValueCollection["from"] = PagesEntrySource.SendByEmail.ToString();
					uriBuilder.Query = nameValueCollection.ToString();
					string url = uriBuilder.ToString();
					((ActivityObject)val3).ItemType = (StorageItemType)7;
					val3.ThumbnailUrl = embedMetadata.Thumbnail;
					val3.Title = embedMetadata.Title;
					val3.Description = embedMetadata.Description;
					((ActivityObject)val3).Url = url;
				}
			}
			else
			{
				ActivityObject val4 = ((ActivityEvent)shareActivityEventInternal).Object;
				val4.CustomProperties["PageThumbnail"] = embedMetadata.Thumbnail;
				val4.CustomProperties["PageTitle"] = embedMetadata.Title;
				val4.CustomProperties["PageDescription"] = embedMetadata.Description;
				val4.CustomProperties["PageUrl"] = text;
				val4.CustomProperties["Type"] = "ShareSinglePage";
			}
			NotificationManager.SendPushNotification((ActivityEvent)(object)shareActivityEventInternal, val2.Recipients, web, currentUICulture, (SPServiceContext)null, (List<string>)null, (List<string>)null);
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (Exception ex)
		{
			((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(21767312u), ex.Message, (Dictionary<string, object>)null);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static void SendPageToNotification(string url, string mailMessage, List<string> emailAddresses, string customTitle = null, string customDescription = null, bool isSiteBeingshared = false)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("SharePageNotificationHelper.SendPageToNotification", TaggingUtilities.ReserveTag(22598848u), TaggingUtilities.ReserveTag(22598849u), TaggingUtilities.ReserveTag(22598850u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			SPSite val2 = new SPSite(url);
			try
			{
				SPWeb val3 = val2.OpenWeb();
				try
				{
					CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
					SPListItem val4 = null;
					if (SharePointEventPageDataProvider.ShouldHandleUrl(url))
					{
						SharePointEventPageDataProvider sharePointEventPageDataProvider = new SharePointEventPageDataProvider(url);
						val4 = sharePointEventPageDataProvider.GetEventListItem(val3);
					}
					else
					{
						if (!SharePointPageDataProvider.ShouldHandleUrl(url))
						{
							throw new ArgumentException(SPResource.GetString("InvalidUrl", new object[1] { url }));
						}
						SharePointPageDataProvider sharePointPageDataProvider = new SharePointPageDataProvider(url);
						val4 = sharePointPageDataProvider.GetItemFromWeb(val3, url);
					}
					SPEmbedService sPEmbedService = new SPEmbedService();
					SPEmbedMetadata embedMetadata = sPEmbedService.GetEmbedableCodeInternal(url).EmbedMetadata;
					ShareActivityEvent shareActivityEventInternal = SPSharingEmailHelper.GetShareActivityEventInternal(val3, val4, string.Empty, false);
					SPSharingEmailDataProvider val5 = new SPSharingEmailDataProvider(val3, val3.CurrentUser, (List<SPUser>)null, emailAddresses, (List<string>)null, (List<string>)null, val4, mailMessage, currentUICulture, string.Empty, string.Empty, (string)null);
					val5.ConfigShareEventForSendingEmail(shareActivityEventInternal);
					shareActivityEventInternal.TargetType = (TargetObjectType)1;
					if (ShareNewsDigestHelper.IsNewsDigestPage(val4))
					{
						ShareNewsDigestHelper.ConfigureShareEventForNewsDigest(val4, embedMetadata, shareActivityEventInternal);
					}
					else
					{
						if (string.IsNullOrEmpty(mailMessage))
						{
							if (!SPKillSwitch.IsActivated(AddCustomTitleDescriptionKillSwitch, "6/6/2017", "WEX_OverrideListItemTitle"))
							{
								((ActivityEvent)shareActivityEventInternal).CommentText = (isSiteBeingshared ? SPResource.GetString(currentUICulture, "RichSharing_DefaultSiteSharingMessage", new object[1] { ((SPPrincipal)val3.CurrentUser).Name }) : SPResource.GetString(currentUICulture, "RichSharing_DefaultPageSharingMessage", new object[1] { ((SPPrincipal)val3.CurrentUser).Name }));
							}
							else
							{
								((ActivityEvent)shareActivityEventInternal).CommentText = SPResource.GetString(currentUICulture, "RichSharing_DefaultPageSharingMessage", new object[1] { ((SPPrincipal)val3.CurrentUser).Name });
							}
						}
						if (!SPKillSwitch.IsActivated(UseSharepointItemKillSwitch, "3/2/2017", "SOX_RichSharing_UseSharepointItem"))
						{
							UriBuilder uriBuilder = new UriBuilder(url);
							NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder.Query);
							nameValueCollection["from"] = PagesEntrySource.SendByEmail.ToString();
							uriBuilder.Query = nameValueCollection.ToString();
							string url2 = uriBuilder.ToString();
							ActivityObject obj = ((ActivityEvent)shareActivityEventInternal).Object;
							SharepointItem val6 = (SharepointItem)(object)((obj is SharepointItem) ? obj : null);
							((ActivityObject)val6).ItemType = (StorageItemType)7;
							val6.ThumbnailUrl = embedMetadata.Thumbnail;
							if (!SPKillSwitch.IsActivated(AddCustomTitleDescriptionKillSwitch, "6/6/2017", "WEX_OverrideListItemTitle"))
							{
								val6.Title = customTitle ?? embedMetadata.Title;
								val6.Description = customDescription ?? embedMetadata.Description;
								((ActivityObject)val6).Name = customTitle ?? embedMetadata.Title;
							}
							else
							{
								val6.Title = embedMetadata.Title;
								val6.Description = embedMetadata.Description;
							}
							((ActivityObject)val6).Url = url2;
						}
						else
						{
							ActivityObject val7 = ((ActivityEvent)shareActivityEventInternal).Object;
							val7.CustomProperties["PageThumbnail"] = embedMetadata.Thumbnail;
							val7.CustomProperties["PageTitle"] = embedMetadata.Title;
							val7.CustomProperties["PageDescription"] = embedMetadata.Description;
							val7.CustomProperties["PageUrl"] = url;
							val7.CustomProperties["Type"] = "ShareSinglePage";
						}
					}
					NotificationManager.SendPushNotification((ActivityEvent)(object)shareActivityEventInternal, val5.Recipients, val3, currentUICulture, (SPServiceContext)null, (List<string>)null, (List<string>)null);
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(22598851u), ex.Message, (Dictionary<string, object>)null);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
