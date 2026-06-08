using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.lib.OM.Analytics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal static class SsaProxyWrapperLookup
{
	internal static IContentSignalStoreClient GetSignalApiForWebApplication(Guid webApplicationId)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		SsaProxyResolveMethod ssaProxyResolveMethod = SsaProxyResolveMethod.None;
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			IAnalyticsServiceApplication val = null;
			try
			{
				val = (IAnalyticsServiceApplication)(object)UsageDataUtils.GetSsaProxyForWebApplication(webApplicationId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6345751u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "FileUsageDataToSignalStore.GetSignalApiForWebApplication: Caught exception using GetSsaProxyForWebApplication, using fallback: {0}}", ex);
			}
			if (val != null)
			{
				ssaProxyResolveMethod = SsaProxyResolveMethod.WebApplicationId;
				return (IContentSignalStoreClient)new ContentSignalStoreClient(val);
			}
			ULS.SendTraceTag(6345752u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "Failed to retrieve ssaProxy using webApplicationId only for webApplicationId {0}", webApplicationId);
			SPSite aSiteForWebApplication = GetASiteForWebApplication(webApplicationId);
			if (aSiteForWebApplication != null)
			{
				SPServiceContext context = SPServiceContext.GetContext(aSiteForWebApplication);
				if (context != (SPServiceContext)null)
				{
					ssaProxyResolveMethod = SsaProxyResolveMethod.SiteId;
					return (IContentSignalStoreClient)new ContentSignalStoreClient((IAnalyticsServiceApplication)(object)GetProxyFromContext(context));
				}
				throw new ArgumentException("Could not look up context for webApplicationId " + webApplicationId);
			}
			throw new ArgumentException("Could not retrieve ssaProxy for webApplicationId " + webApplicationId);
		}
		finally
		{
			ULS.SendTraceTag(6345753u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "FileUsageDataToSignalStore.GetSignalApiForWebApplication: method used: {0}, used {1} seconds", ssaProxyResolveMethod, stopwatch.Elapsed.TotalSeconds);
		}
	}

	private static SPSite GetASiteForWebApplication(Guid webApplicationId)
	{
		SPWebApplication val = ((SPPersistedObjectCollection<SPWebApplication>)(object)SPWebService.ContentService.WebApplications)[webApplicationId];
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			if (((SPPersistedObject)val).Id == webApplicationId)
			{
				if (((IEnumerable<SPSite>)val.Sites).Any())
				{
					return val.Sites[0];
				}
				throw new ArgumentException("No sites found for webApplication with Id " + webApplicationId);
			}
			throw new ArgumentException("SPWebApplication.Id and webApplicationId did not match");
		}
		throw new ArgumentException("Could not retrieve SPWebAapplication for webApplicationId " + webApplicationId);
	}

	private static SearchServiceApplicationProxy GetProxyFromContext(SPServiceContext context)
	{
		SPServiceApplicationProxy defaultProxy = context.GetDefaultProxy(typeof(SearchServiceApplicationProxy));
		SearchServiceApplicationProxy val = (SearchServiceApplicationProxy)(object)((defaultProxy is SearchServiceApplicationProxy) ? defaultProxy : null);
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			return val;
		}
		throw new ArgumentException("Could not retrieve proxy for site");
	}
}
