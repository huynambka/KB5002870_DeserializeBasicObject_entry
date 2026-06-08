using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

public class O365VideoDataProvider : EmbeddableDataProvider
{
	private static readonly Guid supportMultiGeoVideoSKillSwitch = new Guid("987F8CC9-851D-4E4F-AB07-B2DF3B8F3460");

	private static readonly string ChannelIDKey = "chid";

	private static readonly string VideoIDKey = "vid";

	private static readonly string WidthKey = "width";

	private static readonly string HeightKey = "height";

	private static readonly string AutoPlayKey = "autoPlay";

	private static readonly string ShowInfoKey = "showInfo";

	private static readonly string VideoListName = "/pVid";

	private static readonly int EmbedCodeDefalutWidth = 640;

	private static readonly int EmbedCodeDefalutHeight = 360;

	private static readonly string EmbedCodeDefalutAutoPlay = "false";

	private static readonly string EmbedCodeDefalutShowInfo = "true";

	private static readonly string IframeFormat = "<iframe width='{0}' height='{1}' src='{2}' allowfullscreen></iframe>";

	private static readonly string VideoEmbedHostPage = "VideoEmbedHost.aspx";

	private NameValueCollection queryParams;

	private static ConcurrentDictionary<Guid, List<string>> schemeMap = new ConcurrentDictionary<Guid, List<string>>();

	private static object providerLock = new object();

	private int EmbedCodeWidth
	{
		get
		{
			string paramValueFromURL = GetParamValueFromURL(WidthKey);
			if (!string.IsNullOrEmpty(paramValueFromURL))
			{
				return int.Parse(paramValueFromURL);
			}
			return EmbedCodeDefalutWidth;
		}
	}

	private int EmbedCodeHeight
	{
		get
		{
			string paramValueFromURL = GetParamValueFromURL(HeightKey);
			if (!string.IsNullOrEmpty(paramValueFromURL))
			{
				return int.Parse(paramValueFromURL);
			}
			return EmbedCodeDefalutHeight;
		}
	}

	private string EmbedCodeAutoPlay
	{
		get
		{
			string paramValueFromURL = GetParamValueFromURL(AutoPlayKey);
			if (!string.IsNullOrEmpty(paramValueFromURL))
			{
				return paramValueFromURL;
			}
			return EmbedCodeDefalutAutoPlay;
		}
	}

	private string EmbedCodeShowInfo
	{
		get
		{
			string paramValueFromURL = GetParamValueFromURL(ShowInfoKey);
			if (!string.IsNullOrEmpty(paramValueFromURL))
			{
				return paramValueFromURL;
			}
			return EmbedCodeDefalutShowInfo;
		}
	}

	private static List<string> Schemes
	{
		get
		{
			Guid currentSiteSubscriptionId = TenantInfoHelper.CurrentSiteSubscriptionId;
			if (!schemeMap.TryGetValue(currentSiteSubscriptionId, out var value))
			{
				List<string> list = new List<string>();
				list.Add("(https|http)://" + EmbeddableDataProvider.GenerateOrRegexByList(TenantInfoHelper.RootSiteHostNameList) + "/portals/hub/_layouts/15/PointPublishing.aspx*(chid=*vid=|vid=*chid=)*");
				schemeMap.TryAdd(currentSiteSubscriptionId, list);
				return list;
			}
			return value;
		}
	}

	public O365VideoDataProvider(string url)
		: base(url)
	{
		Uri uri = new Uri(base.url);
		queryParams = HttpUtility.ParseQueryString(uri.Query);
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
				val = new SPReliabilityMonitor("SPEmbedService.GetEmbedDataForSPO365Video", TaggingUtilities.ReserveTag(24171990u), TaggingUtilities.ReserveTag(24171991u), TaggingUtilities.ReserveTag(24171992u), (Enum)(object)(SPComponentId)35, (Enum)(object)(SPFeatureId)96, (Enum)(object)(SPOperationId)906, (SPLogType)0, (Dictionary<string, object>)null);
			}
			if (SPKillSwitch.IsActivated(supportMultiGeoVideoSKillSwitch, "03/07/2018", "SOX_EmbedService: support multiGeo O365Video Url") || TenantInfoHelper.IsCurrentGeoLocation(url))
			{
				SPUserEngagement.WriteLog("SharePointSameGeoO365VideoURL", (Dictionary<string, object>)null);
				sPEmbedData = GetSameGeoEmbedData();
			}
			else
			{
				SPUserEngagement.WriteLog("SharePointCrossGeoO365VideoURL", (Dictionary<string, object>)null);
				sPEmbedData = GetCrossGeoEmbedData();
			}
			if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
			{
				if (sPEmbedData.IsEmpty())
				{
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(24171993u), "Got empty spEmbedData although we found O365Video item.", (Dictionary<string, object>)null);
					ULS.SendTraceTag(24171994u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Got empty O365Video item | UserInputUrl: {1}", new object[1] { url });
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
				ULS.SendTraceTag(24171995u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "UnauthorizedAccessException when trying to get meta data of O365Video, error : {0} | UserInputUrl: {1}", new object[2] { ex, url });
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(24171996u), "User input UnauthorizedAccess O365Video item Url.", (Dictionary<string, object>)null);
			}
		}
		catch (FileNotFoundException ex2)
		{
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
				ULS.SendTraceTag(24171997u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "FileNotFoundException when trying to get meta data of O365Video, error : {0} | UserInputUrl: {1}", new object[2] { ex2, url });
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(24171998u), "Failed to find O365Video item.", (Dictionary<string, object>)null);
			}
		}
		catch (Exception ex3)
		{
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
				ULS.SendTraceTag(20533650u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception when trying to get meta data of O365Video, error : {0} | UserInputUrl: {1}", new object[2] { ex3, url });
			}
			else
			{
				ULS.SendTraceTag(24154329u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception when trying to get meta data of O365Video, error : {0}", new object[1] { ex3 });
			}
			if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(24171999u), ex3, (Dictionary<string, object>)null);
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

	private SPEmbedData GetCrossGeoEmbedData()
	{
		SPEmbedData sPEmbedData = new SPEmbedData();
		O365VideoItemJSONPayload o365VideoByGuid = CrossGeoHelper.GetO365VideoByGuid(EmbeddableDataProvider.GetHostUrl(url), GetParamValueFromURL(ChannelIDKey), GetParamValueFromURL(VideoIDKey));
		sPEmbedData.EmbedMetadata.Title = ((!string.IsNullOrEmpty(o365VideoByGuid.Title)) ? o365VideoByGuid.Title : o365VideoByGuid.FileName);
		sPEmbedData.EmbedMetadata.Description = o365VideoByGuid.Description;
		sPEmbedData.EmbedMetadata.Thumbnail = o365VideoByGuid.ThumbnailUrl;
		sPEmbedData.EmbedMetadata.DatePublishedAt = o365VideoByGuid.CreatedDate;
		sPEmbedData.Html = o365VideoByGuid.DefaultEmbedCode;
		return sPEmbedData;
	}

	private SPEmbedData GetSameGeoEmbedData()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPSite val = new SPSite(new Guid(GetParamValueFromURL(ChannelIDKey)));
		try
		{
			SPEmbedData sPEmbedData = new SPEmbedData();
			SPList list = val.RootWeb.GetList(val.Url + VideoListName);
			SPDocumentLibrary val2 = (SPDocumentLibrary)(object)((list is SPDocumentLibrary) ? list : null);
			SPListItem itemByUniqueId = ((SPList)val2).GetItemByUniqueId(new Guid(GetParamValueFromURL(VideoIDKey)));
			if (itemByUniqueId.DoesUserHavePermissions(SPContext.Current.Web.CurrentUser, (SPBasePermissions)1))
			{
				sPEmbedData.EmbedMetadata.Title = (((SPItem)itemByUniqueId)["Title"] as string) ?? string.Empty;
				sPEmbedData.EmbedMetadata.Description = (((SPItem)itemByUniqueId)["Description"] as string) ?? string.Empty;
				sPEmbedData.EmbedMetadata.Thumbnail = GetUrlFieldValue(itemByUniqueId, SPBuiltInFieldId.AlternateThumbnailUrl);
				sPEmbedData.EmbedMetadata.CreatorName = (itemByUniqueId[SPBuiltInFieldId.Author] as string) ?? string.Empty;
				object obj = itemByUniqueId[SPBuiltInFieldId.Created];
				sPEmbedData.EmbedMetadata.DatePublishedAt = ((obj != null) ? ((DateTime)obj).ToString("o") : string.Empty);
				sPEmbedData.Html = GenerateEmbedCode(itemByUniqueId);
			}
			return sPEmbedData;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private string GenerateEmbedCode(SPListItem item)
	{
		return string.Format(CultureInfo.InvariantCulture, IframeFormat, new object[3]
		{
			EmbedCodeWidth,
			EmbedCodeHeight,
			GetEmbedCodeSrc(item)
		});
	}

	private string GetEmbedCodeSrc(SPListItem item)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add(ChannelIDKey, GetParamValueFromURL(ChannelIDKey));
		dictionary.Add(VideoIDKey, GetParamValueFromURL(VideoIDKey));
		dictionary.Add(WidthKey, EmbedCodeWidth.ToString(CultureInfo.InvariantCulture));
		dictionary.Add(HeightKey, EmbedCodeHeight.ToString(CultureInfo.InvariantCulture));
		dictionary.Add(AutoPlayKey, EmbedCodeAutoPlay);
		dictionary.Add(ShowInfoKey, EmbedCodeShowInfo);
		Dictionary<string, string> source = dictionary;
		string text = string.Join("&", source.Select((KeyValuePair<string, string> kvp) => SPHttpUtility.UrlKeyValueEncode(kvp.Key, kvp.Value)));
		string hubSiteUrlOnSiteSubscription = SPPointPublishingHelper.GetHubSiteUrlOnSiteSubscription(item.Web.Site.SiteSubscription);
		string text2 = SPUrlUtility.CombineUrl(hubSiteUrlOnSiteSubscription, SPUtility.LAYOUTS_LATESTVERSION);
		string text3 = SPUrlUtility.CombineUrl(text2, VideoEmbedHostPage);
		string text4 = string.Format(CultureInfo.InvariantCulture, "{0}?{1}", new object[2] { text3, text });
		return SPHttpUtility.HtmlUrlAttributeEncode(text4);
	}

	private string GetParamValueFromURL(string paramKey)
	{
		return queryParams.Get(paramKey);
	}

	private string GetUrlFieldValue(SPListItem item, Guid urlFieldId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		string empty = string.Empty;
		string text = (item[urlFieldId] as string) ?? string.Empty;
		if (!string.IsNullOrEmpty(text))
		{
			SPFieldUrlValue val = new SPFieldUrlValue(text);
			empty = val.Url;
		}
		return empty;
	}
}
