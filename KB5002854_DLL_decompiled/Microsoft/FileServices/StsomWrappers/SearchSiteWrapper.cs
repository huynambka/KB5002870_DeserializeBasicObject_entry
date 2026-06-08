using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices.StsomWrappers;

internal class SearchSiteWrapper : ISPSiteWrapper, IDisposable
{
	private static readonly Guid CheckSearchFieldSwapKillSwitch = Guid.Parse("7890ccb0-e64e-4a28-ba6a-c63cbbf23dfd");

	public IEnumerable<ISPWebWrapper> AllWebs
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public Guid GroupId { get; private set; }

	public string HostName { get; private set; }

	public Guid ID { get; private set; }

	public ISPWebWrapper RootWeb { get; private set; }

	public string Url { get; private set; }

	public string RedirectUrl { get; private set; }

	public string SiteSubscriptionName { get; private set; }

	public SearchSiteWrapper()
	{
		RootWeb = new SearchWebWrapper();
	}

	public SearchSiteWrapper(DataRow searchResult)
	{
		ID = SearchHelper.GetGuidValue(searchResult, "SiteId");
		Url = SearchHelper.GetUrlValue(searchResult, "SPSiteUrl");
		HostName = new Uri(Url).Host;
		bool flag = false;
		string urlValue = SearchHelper.GetUrlValue(searchResult, "Path", requiresEncode: true);
		if (Url != null && urlValue != null && Url.Equals(urlValue, StringComparison.OrdinalIgnoreCase))
		{
			flag = true;
			RootWeb = new SearchWebWrapper(searchResult);
		}
		else
		{
			RootWeb = new SearchWebWrapper();
		}
		if (!FeatureHelper.Instance.IsKilled(CheckSearchFieldSwapKillSwitch, "20171227", "CheckSearchFieldSwapKillSwitch"))
		{
			string stringValue = SearchHelper.GetStringValue(searchResult, "ContentClass");
			if (stringValue == null || flag != stringValue.Equals("STS_Site", StringComparison.OrdinalIgnoreCase))
			{
				SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(23966745u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ContentClass ({0}) does match URL based heuristics ({1}=[{2}!={3}])", stringValue ?? "<null>", flag, SPHttpUtility.Base64UrlEncode(Url), SPHttpUtility.Base64UrlEncode(urlValue));
			}
		}
	}

	public void Dispose()
	{
	}

	public ISPWebWrapper GetWeb()
	{
		throw new NotImplementedException();
	}

	public ISPWebWrapper GetWeb(Guid id)
	{
		throw new NotImplementedException();
	}
}
