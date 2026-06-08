using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.SoapServer;

public class SharePointPageDataProvider : EmbeddableDataProvider
{
	private static readonly string ClassicPageThumbnailUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/siteIcon.png";

	private static readonly string IframeFormat = "<iframe width='100%' height='70%' src='{0}' allowfullscreen></iframe>";

	private static ConcurrentDictionary<Guid, List<string>> schemesMap = new ConcurrentDictionary<Guid, List<string>>();

	private static object providerLock = new object();

	private static List<string> Schemes
	{
		get
		{
			Guid currentSiteSubscriptionId = TenantInfoHelper.CurrentSiteSubscriptionId;
			if (!schemesMap.TryGetValue(currentSiteSubscriptionId, out var value))
			{
				List<string> list = new List<string>();
				list.Add("(https|http)://" + EmbeddableDataProvider.GenerateOrRegexByList(TenantInfoHelper.RootSiteHostNameList) + "($|/*)");
				if (TenantInfoHelper.MySiteHostNameList.Count >= 1)
				{
					list.Add("(https|http)://" + EmbeddableDataProvider.GenerateOrRegexByList(TenantInfoHelper.MySiteHostNameList) + "($|/*)");
				}
				schemesMap.TryAdd(currentSiteSubscriptionId, list);
				schemesMap.TryGetValue(currentSiteSubscriptionId, out value);
			}
			return value;
		}
	}

	public static bool ShouldHandleUrl(string urlDecoded)
	{
		foreach (string scheme in Schemes)
		{
			string pattern = "^" + scheme.Replace(".", "\\.").Replace("*", ".*");
			if (Regex.IsMatch(urlDecoded, pattern, RegexOptions.IgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public SharePointPageDataProvider(string url)
		: base(ConvertToRegularSharePointPageURL(url))
	{
	}

	public override SPEmbedData GetEmbedData()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		SPEmbedData sPEmbedData = null;
		bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
		SPSecurity.CatchAccessDeniedException = false;
		SPReliabilityMonitor val = null;
		try
		{
			if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
			{
				val = new SPReliabilityMonitor("SPEmbedService.GetEmbedDataForSPPage", TaggingUtilities.ReserveTag(24172048u), TaggingUtilities.ReserveTag(24172049u), TaggingUtilities.ReserveTag(24172050u), (Enum)(object)(SPComponentId)35, (Enum)(object)(SPFeatureId)96, (Enum)(object)(SPOperationId)907, (SPLogType)0, (Dictionary<string, object>)null);
			}
			if (TenantInfoHelper.IsCurrentGeoLocation(url))
			{
				SPUserEngagement.WriteLog("SharePointSameGeoPage", (Dictionary<string, object>)null);
				sPEmbedData = GetSameGeoEmbedData();
			}
			else
			{
				SPUserEngagement.WriteLog("SharePointCrossGeoPage", (Dictionary<string, object>)null);
				sPEmbedData = GetCrossGeoEmbedData();
			}
			if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
			{
				if (sPEmbedData.IsEmpty())
				{
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(24172051u), "Got empty spEmbedData although we found Page item.", (Dictionary<string, object>)null);
					ULS.SendTraceTag(24172052u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Got empty Page item | UserInputUrl: {1}", new object[1] { url });
				}
				else
				{
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				}
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			sPEmbedData = new SPEmbedData();
			sPEmbedData.ResponseCode = SPEmbedDataResponseCode.SharePointPageNoPermission;
			if (!EmbeddableDataProvider.IsImproveICEKillSwitchActivated())
			{
				sPEmbedData.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "EmbeddableService_SharePointPageNoPermission", new object[0]);
			}
			else
			{
				sPEmbedData.ErrorMessage = ex.Message;
			}
			if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
			{
				ULS.SendTraceTag(24172053u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "UnauthorizedAccessException when trying to get preview of SharePoint page, error : {0} | UserInputUrl: {1}", new object[2] { ex, url });
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(24172054u), "User input UnauthorizedAccess page item Url.", (Dictionary<string, object>)null);
			}
		}
		catch (FileNotFoundException ex2)
		{
			sPEmbedData = new SPEmbedData();
			sPEmbedData.ResponseCode = SPEmbedDataResponseCode.FailedGetProviderResult;
			if (!EmbeddableDataProvider.IsImproveICEKillSwitchActivated())
			{
				sPEmbedData.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "FileNotFound", new object[0]);
			}
			else
			{
				sPEmbedData.ErrorMessage = ex2.Message;
			}
			if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
			{
				ULS.SendTraceTag(24172055u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "FileNotFoundException when trying to get preview of SharePoint page, error : {0} | UserInputUrl: {1}", new object[2] { ex2, url });
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(24172056u), "Failed to find Page item.", (Dictionary<string, object>)null);
			}
		}
		catch (Exception ex3)
		{
			sPEmbedData = new SPEmbedData();
			sPEmbedData.ResponseCode = SPEmbedDataResponseCode.FailedGetProviderResult;
			if (!EmbeddableDataProvider.IsImproveICEKillSwitchActivated())
			{
				sPEmbedData.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "AppDeploymentFailedForReason_InternalError", new object[0]);
			}
			else
			{
				sPEmbedData.ErrorMessage = ex3.Message;
			}
			if (!EmbeddableDataProvider.IsAddUrlLogKillSwitchActivated())
			{
				ULS.SendTraceTag(20492315u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception when trying to get preview of SharePoint page, error : {0} | UserInputUrl: {1}", new object[2] { ex3, url });
			}
			else
			{
				ULS.SendTraceTag(24154334u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception when trying to get preview of SharePoint page, error : {0}", new object[1] { ex3 });
			}
			if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(24172057u), ex3, (Dictionary<string, object>)null);
			}
		}
		finally
		{
			SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
			if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
			{
				((SPReliabilityMonitorBase)val).Dispose();
			}
		}
		return sPEmbedData;
	}

	internal SPEmbedData GetSPEmbedDataFromItem(SPListItem item, SPUser user)
	{
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		SPEmbedData sPEmbedData = new SPEmbedData();
		if (EmbeddableDataProvider.IsImproveICEKillSwitchActivated())
		{
			SPContentTypeId contentTypeId = item.ContentTypeId;
			if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(SitePagesFeatureReceiver.SitePageContentTypeId))
			{
				sPEmbedData.EmbedMetadata.Title = (((SPItem)item)["Title"] as string) ?? string.Empty;
				sPEmbedData.EmbedMetadata.Description = (((SPItem)item)["Description"] as string) ?? string.Empty;
				sPEmbedData.EmbedMetadata.Thumbnail = EmbeddableDataProvider.GenerateThumbnailURL(EmbeddableDataProvider.CurrentWebUrl, item.Web.Site.ID, item.Web.ID, item.File.UniqueId);
			}
			else
			{
				SPContentTypeId contentTypeId2 = item.ContentTypeId;
				if (!((SPContentTypeId)(ref contentTypeId2)).IsChildOf(SPBuiltInContentTypeId.WikiDocument))
				{
					SPContentTypeId contentTypeId3 = item.ContentTypeId;
					if (!((SPContentTypeId)(ref contentTypeId3)).IsChildOf(SPBuiltInContentTypeId.WebPartPage))
					{
						throw new NotSupportedException(SPResource.GetString(CultureInfo.CurrentUICulture, "EmbeddableService_SharePointPageTypeNotSupported", new object[0]));
					}
				}
				sPEmbedData.EmbedMetadata.Title = item.DisplayName;
				sPEmbedData.EmbedMetadata.Description = string.Empty;
				sPEmbedData.EmbedMetadata.Thumbnail = ClassicPageThumbnailUrl;
			}
			sPEmbedData.EmbedMetadata.CreatorName = (item[SPBuiltInFieldId.Author] as string) ?? string.Empty;
			object obj = item[SPBuiltInFieldId.Created];
			sPEmbedData.EmbedMetadata.DatePublishedAt = ((obj != null) ? ((DateTime)obj).ToString("o") : string.Empty);
			goto IL_0390;
		}
		SPContentTypeId contentTypeId4 = item.ContentTypeId;
		if (((SPContentTypeId)(ref contentTypeId4)).IsChildOf(SitePagesFeatureReceiver.SitePageContentTypeId))
		{
			sPEmbedData.EmbedMetadata.Title = (item.GetValue("Title", false) as string) ?? string.Empty;
			sPEmbedData.EmbedMetadata.Description = (item.GetValue("Description", false) as string) ?? string.Empty;
			sPEmbedData.EmbedMetadata.Thumbnail = EmbeddableDataProvider.GenerateThumbnailURL(EmbeddableDataProvider.CurrentWebUrl, item.Web.Site.ID, item.Web.ID, item.File.UniqueId);
		}
		else
		{
			SPContentTypeId contentTypeId5 = item.ContentTypeId;
			if (!((SPContentTypeId)(ref contentTypeId5)).IsChildOf(SPBuiltInContentTypeId.WikiDocument))
			{
				SPContentTypeId contentTypeId6 = item.ContentTypeId;
				if (!((SPContentTypeId)(ref contentTypeId6)).IsChildOf(SPBuiltInContentTypeId.WebPartPage))
				{
					string text = (item.GetValue("Title", false) as string) ?? string.Empty;
					if (string.IsNullOrEmpty(text))
					{
						text = (item.GetValue("Name", false) as string) ?? string.Empty;
					}
					sPEmbedData.EmbedMetadata.Title = text;
					sPEmbedData.EmbedMetadata.Description = (item.GetValue("Description", false) as string) ?? string.Empty;
					sPEmbedData.EmbedMetadata.Thumbnail = EmbeddableDataProvider.GenerateThumbnailURL(EmbeddableDataProvider.CurrentWebUrl, item.Web.Site.ID, item.Web.ID, item.File.UniqueId);
					goto IL_0335;
				}
			}
			sPEmbedData.EmbedMetadata.Title = item.DisplayName;
			sPEmbedData.EmbedMetadata.Description = string.Empty;
			sPEmbedData.EmbedMetadata.Thumbnail = ClassicPageThumbnailUrl;
		}
		goto IL_0335;
		IL_0335:
		sPEmbedData.EmbedMetadata.CreatorName = (item.GetValue(SPBuiltInFieldId.Author, false) as string) ?? string.Empty;
		object value = item.GetValue(SPBuiltInFieldId.Created, false);
		sPEmbedData.EmbedMetadata.DatePublishedAt = ((value != null) ? ((DateTime)value).ToString("o") : string.Empty);
		goto IL_0390;
		IL_0390:
		return sPEmbedData;
	}

	internal SPListItem GetItemFromWeb(SPWeb web, string url)
	{
		SPFile fileFromWeb = GetFileFromWeb(web, url);
		if (fileFromWeb == null || !fileFromWeb.Exists)
		{
			throw new FileNotFoundException(SPResource.GetString("FileNotFound", new object[0]));
		}
		return fileFromWeb.Item;
	}

	internal SPFile GetFileFromWeb(SPWeb web, string url)
	{
		string text = url;
		if (string.Equals(web.Url, url, StringComparison.OrdinalIgnoreCase))
		{
			string welcomePage = web.RootFolder.WelcomePage;
			if (!string.IsNullOrEmpty(welcomePage))
			{
				text = welcomePage;
			}
		}
		return web.GetFileByUrl(text);
	}

	private SPEmbedData GetCrossGeoEmbedData()
	{
		SPEmbedData sPEmbedData = new SPEmbedData();
		RemoteSPFileJSONPayload sPFileJsonDataByUrl = CrossGeoHelper.GetSPFileJsonDataByUrl(url);
		sPEmbedData.EmbedMetadata.Title = ((!string.IsNullOrEmpty(sPFileJsonDataByUrl.Title)) ? sPFileJsonDataByUrl.Title : sPFileJsonDataByUrl.Name);
		sPEmbedData.EmbedMetadata.Description = sPFileJsonDataByUrl.Description;
		try
		{
			sPEmbedData.EmbedMetadata.Thumbnail = EmbeddableDataProvider.GenerateThumbnailURL(base.HostUrl, Guid.Parse(sPFileJsonDataByUrl.SiteId), Guid.Parse(sPFileJsonDataByUrl.WebId), Guid.Parse(sPFileJsonDataByUrl.UniqueId));
			if (!EmbeddableDataProvider.IsImproveICEKillSwitchActivated())
			{
				sPEmbedData.EmbedMetadata.WebId = sPFileJsonDataByUrl.WebId;
				sPEmbedData.EmbedMetadata.SiteId = sPFileJsonDataByUrl.SiteId;
				sPEmbedData.EmbedMetadata.ListId = sPFileJsonDataByUrl.ListId;
				sPEmbedData.EmbedMetadata.UniqueId = sPFileJsonDataByUrl.UniqueId;
				sPEmbedData.Html = string.Format(CultureInfo.InvariantCulture, IframeFormat, new object[1] { url });
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23368468u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SiteID or WebId or UniqueId isn't valid Guid. error : {0}", new object[1] { ex });
		}
		return sPEmbedData;
	}

	private SPEmbedData GetSameGeoEmbedData()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPSite val = new SPSite(url);
		try
		{
			SPWeb val2 = val.OpenWeb();
			try
			{
				SPListItem itemFromWeb = GetItemFromWeb(val2, url);
				SPEmbedData sPEmbedData;
				if (EmbeddableDataProvider.IsImproveICEKillSwitchActivated())
				{
					sPEmbedData = GetSPEmbedDataFromItem(itemFromWeb, SPContext.Current.Web.CurrentUser);
				}
				else
				{
					SPFile fileFromWeb = GetFileFromWeb(val2, url);
					if (itemFromWeb != null)
					{
						sPEmbedData = GetSPEmbedDataFromItem(itemFromWeb, SPContext.Current.Web.CurrentUser);
						sPEmbedData.EmbedMetadata.ListId = itemFromWeb.ParentList.ID.ToString();
					}
					else
					{
						sPEmbedData = new SPEmbedData();
						sPEmbedData.EmbedMetadata.Title = (string.IsNullOrEmpty(fileFromWeb.Title) ? fileFromWeb.Name : fileFromWeb.Title);
						sPEmbedData.EmbedMetadata.Thumbnail = EmbeddableDataProvider.GenerateThumbnailURL(EmbeddableDataProvider.CurrentWebUrl, fileFromWeb.Web.Site.ID, fileFromWeb.Web.ID, fileFromWeb.UniqueId);
					}
					sPEmbedData.EmbedMetadata.WebId = fileFromWeb.Web.ID.ToString();
					sPEmbedData.EmbedMetadata.SiteId = fileFromWeb.Web.Site.ID.ToString();
					sPEmbedData.EmbedMetadata.UniqueId = fileFromWeb.UniqueId.ToString();
					sPEmbedData.Html = string.Format(CultureInfo.InvariantCulture, IframeFormat, new object[1] { url });
				}
				return sPEmbedData;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static string ConvertToRegularSharePointPageURL(string url)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		string text = DeltaPage.ConvertMDSURLtoRegularURL(url);
		if ((int)SPFile.GetFileUrlType(text) != 4)
		{
			text = new Uri(text).GetLeftPart(UriPartial.Path);
		}
		return text.TrimEnd('/');
	}
}
