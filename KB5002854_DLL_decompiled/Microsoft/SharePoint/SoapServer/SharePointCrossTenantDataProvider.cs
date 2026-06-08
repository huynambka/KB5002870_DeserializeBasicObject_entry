using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.SoapServer;

public class SharePointCrossTenantDataProvider : EmbeddableDataProvider
{
	private static object providerLock = new object();

	private static List<string> schemes = null;

	private static List<string> Schemes
	{
		get
		{
			if (schemes != null)
			{
				return schemes;
			}
			lock (providerLock)
			{
				List<string> list = new List<string>();
				list.Add("https?://*.sharepoint.com($|/*)");
				schemes = list;
				return schemes;
			}
		}
	}

	public SharePointCrossTenantDataProvider(string url)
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

	public override SPEmbedData GetEmbedData()
	{
		if (string.Equals(new Uri(SPContext.Current.Web.Url).Host, new Uri(url).Host, StringComparison.OrdinalIgnoreCase))
		{
			if (!EmbeddableDataProvider.IsAddUrlLogKillSwitchActivated())
			{
				ULS.SendTraceTag(20812899u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "The url passed to SharePointCrossTenantDataProvider is not a cross tenant URL. | UserInputUrl: {0}", new object[1] { url });
			}
			else
			{
				ULS.SendTraceTag(24154330u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "The url passed to SharePointCrossTenantDataProvider is not a cross tenant URL.");
			}
		}
		else if (!EmbeddableDataProvider.IsAddUrlLogKillSwitchActivated())
		{
			ULS.SendTraceTag(20812928u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Get into the SharePoint cross tenant data provider. Currently we don't support cross tenant URL. Will return FailedGetProviderResult as ResponseCode. | UserInputUrl: {0}", new object[1] { url });
		}
		else
		{
			ULS.SendTraceTag(24154331u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Get into the SharePoint cross tenant data provider. Currently we don't support cross tenant URL. Will return FailedGetProviderResult as ResponseCode.");
		}
		SPEmbedData sPEmbedData = new SPEmbedData();
		sPEmbedData.ResponseCode = SPEmbedDataResponseCode.FailedGetProviderResult;
		sPEmbedData.ErrorMessage = SPResource.GetString("FileNotFound", new object[0]);
		return sPEmbedData;
	}
}
