using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

public class SharePointEventPageDataProvider : EmbeddableDataProvider
{
	private const string ListIdParamKey = "ListGuid";

	private const string ItemIdParamKey = "ItemId";

	private const string TitleFieldName = "Title";

	private const string DescriptionFieldName = "Description";

	private const string ThumbnailFieldName = "BannerUrl";

	private static readonly Guid fixEventFailToPreviewKillSwitch = new Guid("FA9F2D63-70DB-4669-9C75-44D8AD10A3D5");

	public SharePointEventPageDataProvider(string url)
		: base(url)
	{
	}

	public static bool ShouldHandleUrl(string urlDecoded)
	{
		try
		{
			Uri uri = new Uri(urlDecoded);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
			return string.Equals(uri.Host, TenantInfoHelper.CurrentGeoRootSiteHostName, StringComparison.OrdinalIgnoreCase) && uri.AbsolutePath.EndsWith("/_layouts/15/Event.aspx", StringComparison.OrdinalIgnoreCase) && nameValueCollection.AllKeys.Contains("ListGuid") && nameValueCollection.AllKeys.Contains("ItemId");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23368467u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "urlDecoded format error, details {0}", new object[1] { ex });
			return false;
		}
	}

	public override SPEmbedData GetEmbedData()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
		SPSecurity.CatchAccessDeniedException = false;
		SPReliabilityMonitor val = null;
		try
		{
			if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
			{
				val = new SPReliabilityMonitor("SPEmbedService.GetEmbedDataForEventPage", TaggingUtilities.ReserveTag(24172038u), TaggingUtilities.ReserveTag(24172039u), TaggingUtilities.ReserveTag(24172040u), (SPLogType)0, (Dictionary<string, object>)null);
			}
			SPSite val2 = new SPSite(url);
			try
			{
				SPWeb val3 = val2.OpenWeb();
				try
				{
					SPListItem eventListItem = GetEventListItem(val3);
					SPEmbedData sPEmbedData = new SPEmbedData();
					if (!EmbeddableDataProvider.IsImproveICEKillSwitchActivated())
					{
						sPEmbedData.EmbedMetadata.Title = (eventListItem.GetValue("Title", false) as string) ?? string.Empty;
						sPEmbedData.EmbedMetadata.Description = ((SPItem)eventListItem).Fields.GetField("Description").GetFieldValueAsText(eventListItem.GetValue("Description", false));
						SPFieldUrlValue val4 = new SPFieldUrlValue(eventListItem.GetValue("BannerUrl", false) as string);
						if (!string.IsNullOrEmpty(val4.Url))
						{
							string leftPart = new Uri(val4.Url).GetLeftPart(UriPartial.Path);
							SPFile fileByUrl = val3.GetFileByUrl(leftPart);
							sPEmbedData.EmbedMetadata.Thumbnail = EmbeddableDataProvider.GenerateThumbnailURL(SPContext.Current.Web.Site.Url, fileByUrl.Web.Site.ID, fileByUrl.Web.ID, fileByUrl.UniqueId);
							if (!SPKillSwitch.IsActivated(fixEventFailToPreviewKillSwitch, "22/11/2017", "SOX_EmbedService_FixFailedToPreviewEventPageBug"))
							{
								sPEmbedData.EmbedMetadata.UniqueId = fileByUrl.UniqueId.ToString();
							}
						}
						else
						{
							sPEmbedData.EmbedMetadata.Thumbnail = string.Empty;
						}
						sPEmbedData.EmbedMetadata.CreatorName = (eventListItem.GetValue(SPBuiltInFieldId.Author, false) as string) ?? string.Empty;
						object value = eventListItem.GetValue(SPBuiltInFieldId.Created, false);
						sPEmbedData.EmbedMetadata.DatePublishedAt = ((value != null) ? ((DateTime)value).ToString("o") : string.Empty);
						sPEmbedData.EmbedMetadata.WebId = eventListItem.Web.ID.ToString();
						sPEmbedData.EmbedMetadata.SiteId = eventListItem.Web.Site.ID.ToString();
						sPEmbedData.EmbedMetadata.ListId = eventListItem.ParentList.ID.ToString();
						if (!SPKillSwitch.IsActivated(fixEventFailToPreviewKillSwitch, "22/11/2017", "SOX_EmbedService_FixFailedToPreviewEventPageBug"))
						{
							if (string.IsNullOrEmpty(sPEmbedData.EmbedMetadata.UniqueId))
							{
								sPEmbedData.EmbedMetadata.UniqueId = eventListItem.UniqueId.ToString();
							}
						}
						else
						{
							sPEmbedData.EmbedMetadata.UniqueId = eventListItem.File.UniqueId.ToString();
						}
					}
					else
					{
						sPEmbedData.EmbedMetadata.Title = (((SPItem)eventListItem)["Title"] as string) ?? string.Empty;
						sPEmbedData.EmbedMetadata.Description = ((SPItem)eventListItem).Fields.GetField("Description").GetFieldValueAsText(((SPItem)eventListItem)["Description"]);
						SPFieldUrlValue val5 = new SPFieldUrlValue(((SPItem)eventListItem)["BannerUrl"] as string);
						if (!string.IsNullOrEmpty(val5.Url))
						{
							string leftPart2 = new Uri(val5.Url).GetLeftPart(UriPartial.Path);
							SPFile fileByUrl2 = val3.GetFileByUrl(leftPart2);
							sPEmbedData.EmbedMetadata.Thumbnail = EmbeddableDataProvider.GenerateThumbnailURL(SPContext.Current.Web.Site.Url, fileByUrl2.Web.Site.ID, fileByUrl2.Web.ID, fileByUrl2.UniqueId);
						}
						else
						{
							sPEmbedData.EmbedMetadata.Thumbnail = string.Empty;
						}
						sPEmbedData.EmbedMetadata.CreatorName = (eventListItem[SPBuiltInFieldId.Author] as string) ?? string.Empty;
						object obj = eventListItem[SPBuiltInFieldId.Created];
						sPEmbedData.EmbedMetadata.DatePublishedAt = ((obj != null) ? ((DateTime)obj).ToString("o") : string.Empty);
					}
					if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
					{
						if (sPEmbedData.IsEmpty())
						{
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(24172041u), "Got empty spEmbedData although we found Event item.", (Dictionary<string, object>)null);
							ULS.SendTraceTag(24172042u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Got empty Event item | UserInputUrl: {1}", new object[1] { url });
						}
						else
						{
							((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
						}
					}
					return sPEmbedData;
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
		catch (UnauthorizedAccessException ex)
		{
			SPEmbedData sPEmbedData2 = new SPEmbedData();
			sPEmbedData2.ResponseCode = SPEmbedDataResponseCode.SharePointPageNoPermission;
			if (!EmbeddableDataProvider.IsImproveICEKillSwitchActivated())
			{
				sPEmbedData2.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "EmbeddableService_SharePointPageNoPermission", new object[0]);
			}
			else
			{
				sPEmbedData2.ErrorMessage = ex.Message;
			}
			if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
			{
				ULS.SendTraceTag(24172043u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "UnauthorizedAccessException when trying to get meta of SharePoint event page, error : {0} | UserInputUrl: {1}", new object[2] { ex, url });
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(24172044u), "User input UnauthorizedAccess Event item Url.", (Dictionary<string, object>)null);
			}
			return sPEmbedData2;
		}
		catch (FileNotFoundException ex2)
		{
			SPEmbedData sPEmbedData3 = new SPEmbedData();
			sPEmbedData3.ResponseCode = SPEmbedDataResponseCode.FailedGetProviderResult;
			if (!EmbeddableDataProvider.IsImproveICEKillSwitchActivated())
			{
				sPEmbedData3.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "FileNotFound", new object[0]);
			}
			else
			{
				sPEmbedData3.ErrorMessage = ex2.Message;
			}
			if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
			{
				ULS.SendTraceTag(24172045u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "FileNotFoundException when trying to get meta of SharePoint event page, error : {0} | UserInputUrl: {1}", new object[2] { ex2, url });
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(24172046u), "Failed to find Event item.", (Dictionary<string, object>)null);
			}
			return sPEmbedData3;
		}
		catch (Exception ex3)
		{
			if (!EmbeddableDataProvider.IsAddUrlLogKillSwitchActivated())
			{
				ULS.SendTraceTag(22390346u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception when trying to get meta of SharePoint event page, error : {0} | UserInputUrl: {1}", new object[2] { ex3, url });
			}
			else
			{
				ULS.SendTraceTag(24154333u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception when trying to get meta of SharePoint event page, error : {0}", new object[1] { ex3 });
			}
			SPEmbedData sPEmbedData4 = new SPEmbedData();
			sPEmbedData4.ResponseCode = SPEmbedDataResponseCode.FailedGetProviderResult;
			if (!EmbeddableDataProvider.IsImproveICEKillSwitchActivated())
			{
				sPEmbedData4.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "AppDeploymentFailedForReason_InternalError", new object[0]);
			}
			else
			{
				sPEmbedData4.ErrorMessage = ex3.Message;
			}
			if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(24172047u), "Unexpected exception", (Dictionary<string, object>)null);
			}
			return sPEmbedData4;
		}
		finally
		{
			SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
			if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
			{
				((SPReliabilityMonitorBase)val).Dispose();
			}
		}
	}

	internal SPListItem GetEventListItem(SPWeb web)
	{
		Uri uri = new Uri(url);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
		Guid guid = Guid.Parse(nameValueCollection.Get("ListGuid"));
		int num = int.Parse(nameValueCollection.Get("ItemId"));
		return web.Lists[guid].GetItemById(num);
	}
}
