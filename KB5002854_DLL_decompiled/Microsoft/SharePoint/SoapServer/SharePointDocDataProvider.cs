using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

public class SharePointDocDataProvider : EmbeddableDataProvider
{
	private static readonly string searchRelativeUrlFormat = "/_api/search/query?querytext=%27(Path:%22{0}%22)%27";

	private static Regex oneDriveUrlReg = new Regex("^(https|http)://.*/onedrive\\.aspx.*id=.*", RegexOptions.IgnoreCase);

	private static Regex lightBoxUrlReg = new Regex("^(https|http)://.*/AllItems\\.aspx.*id=.*", RegexOptions.IgnoreCase);

	private static Regex customUrlReg = new Regex("^(https|http)://.*/Custom\\.aspx.*id=.*", RegexOptions.IgnoreCase);

	private static readonly string IframeFormat = "<iframe width='100%' height='70%' src='{0}' allowfullscreen></iframe>";

	private static ConcurrentDictionary<Guid, List<string>> schemesMap = new ConcurrentDictionary<Guid, List<string>>();

	private static object providerLock = new object();

	private string RecognizableDocUrl
	{
		get
		{
			if (oneDriveUrlReg.IsMatch(url) || lightBoxUrlReg.IsMatch(url) || customUrlReg.IsMatch(url))
			{
				Uri uri = new Uri(url);
				string text = HttpUtility.ParseQueryString(uri.Query).Get("id");
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(20743960u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Url is onedirive.aspx or AllItems, but fail to parse id query params");
					return string.Empty;
				}
				Uri uri2 = new Uri(text, UriKind.RelativeOrAbsolute);
				if (uri2.IsAbsoluteUri)
				{
					return uri2.ToString();
				}
				UriBuilder uriBuilder = new UriBuilder(base.HostUrl);
				uriBuilder.Path = VirtualPathUtility.ToAbsolute(text);
				return uriBuilder.Uri.ToString();
			}
			return url;
		}
	}

	private static List<string> Schemes
	{
		get
		{
			Guid currentSiteSubscriptionId = TenantInfoHelper.CurrentSiteSubscriptionId;
			if (!schemesMap.TryGetValue(currentSiteSubscriptionId, out var value))
			{
				List<string> list = new List<string>();
				list.Add("(https|http)://" + EmbeddableDataProvider.GenerateOrRegexByList(TenantInfoHelper.RootSiteHostNameList) + "/*/AllItems.aspx*id=*");
				list.Add("(https|http)://" + EmbeddableDataProvider.GenerateOrRegexByList(TenantInfoHelper.RootSiteHostNameList) + "/*/Custom.aspx*id=*");
				AddSharePointDocSchemesList(EmbeddableDataProvider.GenerateOrRegexByList(TenantInfoHelper.RootSiteHostNameList), list);
				if (TenantInfoHelper.MySiteHostNameList.Count >= 1)
				{
					AddSharePointDocSchemesList(EmbeddableDataProvider.GenerateOrRegexByList(TenantInfoHelper.MySiteHostNameList), list);
					list.Add("(https|http)://" + EmbeddableDataProvider.GenerateOrRegexByList(TenantInfoHelper.MySiteHostNameList) + "/*/onedrive.aspx*id=*");
				}
				schemesMap.TryAdd(currentSiteSubscriptionId, list);
				schemesMap.TryGetValue(currentSiteSubscriptionId, out value);
			}
			return value;
		}
	}

	public SharePointDocDataProvider(string url)
		: base(url)
	{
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

	private static void AddSharePointDocSchemes(string hostName, EmbedProvider embedProvider)
	{
		AddSharePointDocSchemesList(hostName, embedProvider.Schemes);
	}

	private static void AddSharePointDocSchemesList(string hostName, List<string> embedProvider)
	{
		embedProvider.Add("(https|http)://" + hostName + "/*/WopiFrame.aspx*sourcedoc=*");
		if (!EmbeddableDataProvider.IsImproveICEKillSwitchActivated())
		{
			embedProvider.Add("(https|http)://" + hostName + "/*/doc.aspx*sourcedoc=*");
		}
		embedProvider.Add("(https|http)://" + hostName + "/*/guestaccess.aspx*docid=*");
		if (!EmbeddableDataProvider.IsImproveICEKillSwitchActivated())
		{
			embedProvider.Add("(https|http)://" + hostName + "/*.(doc|docx|ppt|pptx|xls|xlsx|pdf)$");
			embedProvider.Add("(https|http)://" + hostName + "/*.(doc|docx|ppt|pptx|xls|xlsx|pdf)*d=*");
		}
		else
		{
			embedProvider.Add("(https|http)://" + hostName + "/*.(doc|docx|ppt|pptx|xls|xlsx)$");
			embedProvider.Add("(https|http)://" + hostName + "/*.(doc|docx|ppt|pptx|xls|xlsx)*d=*");
		}
	}

	public override SPEmbedData GetEmbedData()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		SPEmbedData sPEmbedData = null;
		bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
		SPSecurity.CatchAccessDeniedException = false;
		string recognizableDocUrl = RecognizableDocUrl;
		SPReliabilityMonitor val = null;
		try
		{
			if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
			{
				val = new SPReliabilityMonitor("SPEmbedService.GetEmbedDataForSPDoc", TaggingUtilities.ReserveTag(24172000u), TaggingUtilities.ReserveTag(24172001u), TaggingUtilities.ReserveTag(24172002u), (Enum)(object)(SPComponentId)35, (Enum)(object)(SPFeatureId)96, (Enum)(object)(SPOperationId)904, (SPLogType)0, (Dictionary<string, object>)null);
			}
			if (TenantInfoHelper.IsCurrentGeoLocation(url))
			{
				SPUserEngagement.WriteLog("SharePointSameGeoDoc", (Dictionary<string, object>)null);
				sPEmbedData = GetSameGeoEmbedData(recognizableDocUrl);
			}
			else
			{
				SPUserEngagement.WriteLog("SharePointCrossGeoDoc", (Dictionary<string, object>)null);
				sPEmbedData = GetCrossGeoEmbedData(recognizableDocUrl);
			}
			if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
			{
				if (sPEmbedData.IsEmpty())
				{
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(24172003u), "Got empty spEmbedData although we found spdoc item.", (Dictionary<string, object>)null);
					ULS.SendTraceTag(24172032u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Got empty spdoc item | UserInputUrl: {1} | RecognizableDocUrl : {2}", new object[2] { url, recognizableDocUrl });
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
				ULS.SendTraceTag(24172033u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "UnauthorizedAccessException when trying to get meta of SharePoint doc, error : {0} | UserInputUrl: {1} | RecognizableDocUrl : {2}", new object[3] { ex, url, recognizableDocUrl });
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(24172034u), "User input UnauthorizedAccess spdoc item Url.", (Dictionary<string, object>)null);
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
				ULS.SendTraceTag(24172035u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "FileNotFoundException when trying to get meta of SharePoint doc, error : {0} | UserInputUrl: {1} | RecognizableDocUrl : {2}", new object[3] { ex2, url, recognizableDocUrl });
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(24172036u), "Failed to find spdoc item.", (Dictionary<string, object>)null);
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
				ULS.SendTraceTag(20743959u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception when trying to get meta of SharePoint doc, error : {0} | UserInputUrl: {1} | RecognizableDocUrl : {2}", new object[3] { ex3, url, recognizableDocUrl });
			}
			else
			{
				ULS.SendTraceTag(24154332u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception when trying to get meta of SharePoint doc, error : {0}", new object[1] { ex3 });
			}
			if (!EmbeddableDataProvider.IsAddQosForDataProviderKillSwitchActivated())
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(24172037u), ex3, (Dictionary<string, object>)null);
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

	private bool TryGetTitleAndDescBySearch(string docUrl, out string title, out string description)
	{
		title = null;
		description = null;
		try
		{
			string format = SPUrlUtility.CombineUrl(base.HostUrl, searchRelativeUrlFormat);
			HttpWebRequest httpWebRequest = WebRequest.CreateHttp(string.Format(format, docUrl));
			httpWebRequest.Accept = "application/json;odata=verbose";
			httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
			httpWebRequest.Headers.Add("client-request-id", ULS.CorrelationGetVisibleID().ToString());
			httpWebRequest.Headers.Add("return-client-request-id", "true");
			httpWebRequest.Credentials = (ICredentials)SPOAuth2BearerCredentials.Create();
			using HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse;
			string contentType = httpWebResponse.ContentType;
			if (contentType.StartsWith("application/json", StringComparison.InvariantCultureIgnoreCase))
			{
				string contentString = string.Empty;
				using (Stream stream = httpWebResponse.GetResponseStream())
				{
					using StreamReader streamReader = new StreamReader(stream);
					contentString = streamReader.ReadToEnd();
				}
				List<Dictionary<string, string>> list = ParseSearchJsonResult(contentString);
				if (list == null || list.Count == 0)
				{
					ULS.SendTraceTag(20743961u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "search failed, result list is null or count is 0");
					return false;
				}
				if (list.Count > 1)
				{
					ULS.SendTraceTag(20743962u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "search result is more than 1 item, it may be something wrong with the search service.");
				}
				Dictionary<string, string> dictionary = list[0];
				dictionary.TryGetValue("Title", out title);
				dictionary.TryGetValue("HitHighlightedSummary", out description);
				if (string.IsNullOrEmpty(description))
				{
					dictionary.TryGetValue("Description", out description);
				}
				else
				{
					description = SPHttpUtility.HtmlDecode(description.Replace("<ddd/>", "…"));
				}
				return true;
			}
			ULS.SendTraceTag(20743963u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ContentType of SharePoint search API is {0}, instead of application/json", new object[1] { contentType });
			return false;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20743964u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception when getting title and description by calling search, error : {0}", new object[1] { ex.Message });
		}
		return false;
	}

	private List<Dictionary<string, string>> ParseSearchJsonResult(string contentString)
	{
		List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		Dictionary<string, object> dictionary = null;
		try
		{
			dictionary = javaScriptSerializer.Deserialize(contentString, typeof(Dictionary<string, object>)) as Dictionary<string, object>;
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(20743965u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "parse search response ArgumentException : {0}", new object[1] { ex.Message });
			return list;
		}
		catch (InvalidOperationException ex2)
		{
			ULS.SendTraceTag(20743966u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "parse search response InvalidOperationException : {0}", new object[1] { ex2.Message });
			return list;
		}
		if (dictionary == null)
		{
			return list;
		}
		if (!(((Dictionary<string, object>)dictionary["d"])["query"] is Dictionary<string, object> dictionary2))
		{
			return list;
		}
		if (!(((Dictionary<string, object>)((Dictionary<string, object>)dictionary2["PrimaryQueryResult"])["RelevantResults"])["Table"] is Dictionary<string, object> dictionary3))
		{
			return list;
		}
		if (!(((Dictionary<string, object>)dictionary3["Rows"])["results"] is ArrayList arrayList))
		{
			return list;
		}
		foreach (Dictionary<string, object> item in arrayList)
		{
			if (item == null || !(((Dictionary<string, object>)item["Cells"])["results"] is ArrayList arrayList2))
			{
				continue;
			}
			Dictionary<string, string> dictionary5 = new Dictionary<string, string>();
			foreach (Dictionary<string, object> item2 in arrayList2)
			{
				if (item2 != null && item2.ContainsKey("Key") && item2.ContainsKey("Value") && item2["Key"] != null && item2["Value"] != null)
				{
					dictionary5.Add(item2["Key"].ToString(), item2["Value"].ToString());
				}
			}
			list.Add(dictionary5);
		}
		return list;
	}

	private SPEmbedData GetSameGeoEmbedData(string recognizableDocUrl)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPEmbedData sPEmbedData = new SPEmbedData();
		SPSite val = new SPSite(recognizableDocUrl);
		try
		{
			SPWeb val2 = val.OpenWeb();
			try
			{
				SPFile fileByUrl = val2.GetFileByUrl(recognizableDocUrl);
				if (fileByUrl == null || !fileByUrl.Exists)
				{
					throw new FileNotFoundException(SPResource.GetString("FileNotFound", new object[0]));
				}
				SPListItem item = fileByUrl.Item;
				sPEmbedData.EmbedMetadata.Thumbnail = EmbeddableDataProvider.GenerateThumbnailURL(SPContext.Current.Web.Site.Url, val.ID, val2.ID, fileByUrl.UniqueId);
				string docUrl = SPUrlUtility.CombineUrl(base.HostUrl, fileByUrl.ServerRelativeUrl);
				string title = null;
				string description = null;
				bool flag = TryGetTitleAndDescBySearch(docUrl, out title, out description);
				if (!EmbeddableDataProvider.IsImproveICEKillSwitchActivated())
				{
					sPEmbedData.EmbedMetadata.Title = ((flag && !string.IsNullOrEmpty(title)) ? title : ((item.GetValue("Name", false) as string) ?? string.Empty));
					sPEmbedData.EmbedMetadata.CreatorName = (item.GetValue(SPBuiltInFieldId.Author, false) as string) ?? string.Empty;
					object value = item.GetValue(SPBuiltInFieldId.Created, false);
					sPEmbedData.EmbedMetadata.DatePublishedAt = ((value != null) ? ((DateTime)value).ToString("o") : string.Empty);
					sPEmbedData.EmbedMetadata.WebId = fileByUrl.Web.ID.ToString();
					sPEmbedData.EmbedMetadata.SiteId = fileByUrl.Web.Site.ID.ToString();
					sPEmbedData.EmbedMetadata.ListId = item.ParentList.ID.ToString();
					sPEmbedData.EmbedMetadata.UniqueId = fileByUrl.UniqueId.ToString();
				}
				else
				{
					sPEmbedData.EmbedMetadata.Title = ((flag && !string.IsNullOrEmpty(title)) ? title : ((((SPItem)item)["Name"] as string) ?? string.Empty));
					sPEmbedData.EmbedMetadata.CreatorName = (item[SPBuiltInFieldId.Author] as string) ?? string.Empty;
					object obj = item[SPBuiltInFieldId.Created];
					sPEmbedData.EmbedMetadata.DatePublishedAt = ((obj != null) ? ((DateTime)obj).ToString("o") : string.Empty);
				}
				sPEmbedData.EmbedMetadata.Description = ((flag && !string.IsNullOrEmpty(description)) ? description : string.Empty);
				sPEmbedData.Html = ((!string.IsNullOrEmpty(item.ServerRedirectedEmbedUrl)) ? string.Format(CultureInfo.InvariantCulture, IframeFormat, new object[1] { item.ServerRedirectedEmbedUrl }) : string.Empty);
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

	private SPEmbedData GetCrossGeoEmbedData(string recognizableDocUrl)
	{
		SPEmbedData sPEmbedData = new SPEmbedData();
		RemoteSPFileJSONPayload sPFileJsonDataByUrl = CrossGeoHelper.GetSPFileJsonDataByUrl(recognizableDocUrl);
		string docUrl = SPUrlUtility.CombineUrl(base.HostUrl, sPFileJsonDataByUrl.ServerRelativeUrl);
		string title = null;
		string description = null;
		bool flag = TryGetTitleAndDescBySearch(docUrl, out title, out description);
		sPEmbedData.EmbedMetadata.Title = ((flag && !string.IsNullOrEmpty(title)) ? title : ((!string.IsNullOrEmpty(sPFileJsonDataByUrl.Title)) ? sPFileJsonDataByUrl.Title : sPFileJsonDataByUrl.Name));
		sPEmbedData.EmbedMetadata.Description = ((flag && !string.IsNullOrEmpty(description)) ? description : sPFileJsonDataByUrl.Description);
		try
		{
			sPEmbedData.EmbedMetadata.Thumbnail = EmbeddableDataProvider.GenerateThumbnailURL(base.HostUrl, Guid.Parse(sPFileJsonDataByUrl.SiteId), Guid.Parse(sPFileJsonDataByUrl.WebId), Guid.Parse(sPFileJsonDataByUrl.UniqueId));
			if (!EmbeddableDataProvider.IsImproveICEKillSwitchActivated())
			{
				sPEmbedData.EmbedMetadata.WebId = sPFileJsonDataByUrl.WebId;
				sPEmbedData.EmbedMetadata.SiteId = sPFileJsonDataByUrl.SiteId;
				sPEmbedData.EmbedMetadata.ListId = sPFileJsonDataByUrl.ListId;
				sPEmbedData.EmbedMetadata.UniqueId = sPFileJsonDataByUrl.UniqueId;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23368466u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SiteID or WebId or UniqueId isn't valid Guid. error : {0}", new object[1] { ex });
		}
		sPEmbedData.Html = ((!string.IsNullOrEmpty(sPFileJsonDataByUrl.ServerRedirectedEmbedUrl)) ? string.Format(CultureInfo.InvariantCulture, IframeFormat, new object[1] { sPFileJsonDataByUrl.ServerRedirectedEmbedUrl }) : string.Empty);
		return sPEmbedData;
	}
}
