using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

public abstract class EmbeddableDataProvider
{
	private const string fileGuidParamKey = "guidFile";

	private const string siteGuidParamKey = "guidSite";

	private const string webGuidParamKey = "guidWeb";

	private static readonly Guid addUserInputUrlIntoULSKillSwitch = new Guid("1371BE57-304F-44B7-A831-E8D18C5957FB");

	private static readonly Guid addQosForEachDataProviderKillSwitch = new Guid("9A5B0AFC-A092-4808-8821-3ED1ECA275FA");

	private static readonly Guid improveICEKillSwitch = new Guid("22F78968-4C5B-4010-A3EE-2885F5F8CA59");

	private static readonly string thumbnailPath = "/" + SPUtility.ContextLayoutsFolder + "/getpreview.ashx";

	protected string url;

	private string hostUrl = "";

	internal static string CurrentWebUrl => SPContext.Current.Web.Site.Url;

	protected string HostUrl
	{
		get
		{
			if (string.IsNullOrEmpty(hostUrl))
			{
				hostUrl = GetHostUrl(url);
			}
			return hostUrl;
		}
	}

	protected static string GenerateOrRegexByList(List<string> strList)
	{
		if (strList == null)
		{
			ULS.SendTraceTag(23368465u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Null argument");
			return string.Empty;
		}
		return string.Format(CultureInfo.InvariantCulture, "({0})", new object[1] { string.Join("|", strList) });
	}

	internal static string GenerateThumbnailURL(string siteCollectionURL, Guid siteID, Guid webID, Guid fileID)
	{
		if (string.IsNullOrEmpty(siteCollectionURL))
		{
			return string.Empty;
		}
		UriBuilder uriBuilder = new UriBuilder(SPUrlUtility.CombineUrl(siteCollectionURL, thumbnailPath));
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection["guidFile"] = fileID.ToString();
		nameValueCollection["guidWeb"] = webID.ToString();
		nameValueCollection["guidSite"] = siteID.ToString();
		uriBuilder.Query = SPUtility.BuildQueryString(nameValueCollection);
		return uriBuilder.ToString();
	}

	internal static string GetHostUrl(string url)
	{
		Uri uri = new Uri(url);
		return uri.Scheme + Uri.SchemeDelimiter + uri.Host;
	}

	internal static bool IsAddUrlLogKillSwitchActivated()
	{
		return SPKillSwitch.IsActivated(addUserInputUrlIntoULSKillSwitch, "08/07/2017", "SOX_EmbedService_AddUserInputtedUrlIntoULSlog");
	}

	internal static bool IsAddQosForDataProviderKillSwitchActivated()
	{
		return SPKillSwitch.IsActivated(addQosForEachDataProviderKillSwitch, "08/09/2017", "SOX_EmbedService_AddQosForEachDataProvider");
	}

	internal static bool IsImproveICEKillSwitchActivated()
	{
		return SPKillSwitch.IsActivated(improveICEKillSwitch, "08/30/2017", "SOX_EmbedService_ImproveICEKillSwitch");
	}

	public EmbeddableDataProvider(string url)
	{
		this.url = url;
	}

	public abstract SPEmbedData GetEmbedData();
}
