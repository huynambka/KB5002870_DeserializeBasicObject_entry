using System;
using System.IO;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode;

internal static class SPUserCodeWarmUp
{
	internal static void DoWarmUp()
	{
		try
		{
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6898633u), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUserCodeWarmUp.DoWarmUp"))
			{
				string text = TryFindWarmUpPageUrl();
				if (!string.IsNullOrEmpty(text))
				{
					TryPingWarmUpSite(text);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6553887u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Unknown exception caught when trying to do warmup. Exception will be ignored. Exception: {0}.", ex.ToString());
		}
	}

	private static void TryPingWarmUpSite(string warmUpUrl)
	{
		using SPSite sPSite = TryGetWarmUpSite(warmUpUrl);
		if (sPSite != null)
		{
			SPWeb rootWeb = sPSite.RootWeb;
			TryWarmUpRootWeb(rootWeb, warmUpUrl);
		}
	}

	private static void TryWarmUpRootWeb(SPWeb web, string warmUpUrl)
	{
		try
		{
			ULS.SendTraceTag(6553889u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Attempting to warmUp RootWeb. WarmUp URL is {0}.", warmUpUrl);
			_ = web.Title;
			ULS.SendTraceTag(6553890u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Attempting to warmUp SPLimitedWebPartManager. WarmUp URL is {0}.", warmUpUrl);
			web.GetLimitedWebPartManager(warmUpUrl, PersonalizationScope.Shared);
			ULS.SendTraceTag(6553891u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Successfully warmed up RootWeb. WarmUp URL is {0}.", warmUpUrl);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6553920u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp for RootWeb failed. WarmUp URL is {0}. Exception will be ignored. Exception: {1}.", warmUpUrl, ex.ToString());
		}
	}

	private static SPSite TryGetWarmUpSite(string warmUpUrl)
	{
		SPSite sPSite = null;
		ULS.SendTraceTag(6553921u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Attempting to get SPSite from warmUp page URL {0}.", warmUpUrl);
		try
		{
			sPSite = new SPSite(warmUpUrl);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(6553922u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp SPSite for {0} could not be found because of FileNotFoundException. The SPSite does not exist. Exception: {1}", warmUpUrl, ex.ToString());
		}
		catch (DirectoryNotFoundException ex2)
		{
			ULS.SendTraceTag(6553923u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp SPSite for {0} could not be found because of DirectoryNotFoundException. The SPSite does not exist. Exception: {1}", warmUpUrl, ex2.ToString());
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(6553924u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp SPSite for {0} could not be found. Exception will be ignored. Exception: {1}", warmUpUrl, ex3.ToString());
		}
		if (sPSite == null)
		{
			ULS.SendTraceTag(6553925u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp SPSite for {0} could not be found.", warmUpUrl);
		}
		else
		{
			ULS.SendTraceTag(6553926u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp SPSite for {0} was found.", warmUpUrl);
		}
		return sPSite;
	}

	private static string TryFindWarmUpPageUrl()
	{
		string text = null;
		try
		{
			SPWebService contentService = SPWebService.ContentService;
			if (null == contentService)
			{
				ULS.SendTraceTag(6553927u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPWebService.ContentService is null. Cannot find the warmUp page URL. This may be due to the farm not being up or not joined to the farm.");
				return null;
			}
			SPWebApplicationCollection webApplications = contentService.WebApplications;
			if (webApplications == null || webApplications.Count == 0)
			{
				ULS.SendTraceTag(6553928u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPWebService.ContentService.WebApplications or null or there are no SPWebApplications. Cannot find the warmUp page URL. This may occur if the server is joined to the farm, but there are no SPWebApplications created yet.");
				return null;
			}
			foreach (SPWebApplication item in webApplications)
			{
				text = item.PingWarmupPage;
				if (!string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(6553929u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp page URL of {0} found for SPWebApplication: Name: {1} Id: {2}", text, item.Name, item.Id);
					break;
				}
				ULS.SendTraceTag(6553930u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "No warmUp page URL found for SPWebApplication: Name: {0} Id: {1}", item.Name, item.Id);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6553931u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Exception caught when trying to find the warmpup page URL. Exception will be ignored. Exception: {0}", ex.ToString());
			text = null;
		}
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(6553932u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp page URL found: {0}.", text);
		}
		else
		{
			ULS.SendTraceTag(6553933u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "WarmUp page URL not found.");
		}
		return text;
	}
}
