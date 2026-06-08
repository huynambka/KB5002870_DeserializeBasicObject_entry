using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.ReliabilityMonitoring;

namespace Microsoft.SharePoint.Publishing;

internal class CacheManagerFactory
{
	private delegate bool FlightCode();

	private const string ContextHttpKey = "_PUB_OCPR_Context";

	private const string GlobalHttpKey = "_PUB_OCPR_Global";

	private const string IsCacheManagerLoggedKey = "_PUB_OC_CM_LOGGED";

	private static bool IsObjectCacheForceGlobalForHighTrafficEnabled
	{
		get
		{
			if (SPContext.IsCurrentContextInitialized)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ObjectCacheForceGlobalForHighTraffic);
			}
			return false;
		}
	}

	private static bool IsPageCacheable
	{
		get
		{
			bool flag = false;
			if (CommonUtilities.CurrentUri != null && CommonUtilities.CurrentUri.LocalPath != null)
			{
				string text = CommonUtilities.CurrentUri.LocalPath.ToLowerInvariant();
				flag = text.Equals("/pages/default.aspx");
				uint startTag = TaggingUtilities.ReserveTag(36558094u);
				uint successTag = TaggingUtilities.ReserveTag(36558095u);
				uint unexpectedFailureTag = TaggingUtilities.ReserveTag(36558096u);
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CacheManagerFactory.IsPageCacheAble", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
				if (flag)
				{
					ULS.SendTraceTag(36558097u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "isPageCacheAble = true");
					sPReliabilityMonitor.UnexpectedFailure(new InvalidOperationException("isPageCacheAble = true"));
				}
				else
				{
					sPReliabilityMonitor.Success();
					ULS.SendTraceTag(36558098u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "isPageCacheAble = false");
				}
			}
			return flag;
		}
	}

	internal static void LogCacheManagerUsage()
	{
		if (HttpContext.Current != null && !HttpContext.Current.Items.Contains("_PUB_OC_CM_LOGGED"))
		{
			ULS.SendTraceTag(6685076u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "CacheManager requested and used.");
			HttpContext.Current.Items["_PUB_OC_CM_LOGGED"] = true;
		}
	}

	internal static bool ObjectCachePerRequestEnabled()
	{
		bool flag = false;
		try
		{
			flag = (SPContext.IsCurrentContextInitialized ? FlightEnabled("_PUB_OCPR_Context", delegate
			{
				bool flag2 = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ObjectCachePerRequest);
				if (flag2 && SPContext.Current.Web == null)
				{
					ULS.SendTraceWithCallStackTag(7999695u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "SPWeb object not set on SPContext");
				}
				return flag2;
			}) : FlightEnabled("_PUB_OCPR_Global", () => VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ObjectCachePerRequestGlobal)));
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(6369792u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Error reading ObjectCachePerRequest mode. {0}", ex.ToString());
		}
		if (flag && IsGlobalObjectCacheForced())
		{
			flag = false;
		}
		return flag;
	}

	private static bool IsGlobalObjectCacheForced()
	{
		if (IsObjectCacheForceGlobalForHighTrafficEnabled)
		{
			return IsPageCacheable;
		}
		return false;
	}

	private static bool FlightEnabled(string httpContextKey, FlightCode flightCode)
	{
		bool result = false;
		if (HttpContext.Current != null && HttpContext.Current.Items.Contains(httpContextKey) && bool.TryParse(HttpContext.Current.Items[httpContextKey] as string, out result))
		{
			return result;
		}
		result = flightCode();
		ULS.SendTraceTag(6369793u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ObjectCachePerRequest Global:{0}, Enabled:{1}", !SPContext.IsCurrentContextInitialized, result);
		if (result)
		{
			SPUserEngagement.WriteLog("ObjectCachePerRequestFlightEnabled", (Dictionary<string, object>)null);
		}
		if (HttpContext.Current != null)
		{
			HttpContext.Current.Items[httpContextKey] = result.ToString();
		}
		return result;
	}

	internal static ICacheManager GetManagerNoRefresh(SPSite site)
	{
		return GetManager(site, useContextSite: false, allowContextSiteOptimization: true, refreshIfNoContext: false);
	}

	public static ICacheManager GetManagerForContextSite()
	{
		return GetManager(null, useContextSite: true);
	}

	internal static IMobileCache GetMobileCacheForContextUri(bool inVaryByCustom = false)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		IMobileCache result = null;
		if (SPAlternateUrl.ContextUri != null)
		{
			string text = SPAlternateUrl.ContextUri.ToString();
			SPSite val = new SPSite(text);
			try
			{
				ICacheManager manager;
				if (inVaryByCustom)
				{
					using (new CacheManagerUtils.PrivateContextSite(val, disposeSites: true, allowSPContext: true))
					{
						manager = GetManager(val, useContextSite: false, allowContextSiteOptimization: false, refreshIfNoContext: false);
					}
				}
				else
				{
					manager = GetManager(val, useContextSite: false, allowContextSiteOptimization: false);
				}
				if (manager != null)
				{
					result = manager.MobileCache;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return result;
	}

	public static ICacheManager GetManager(SPSite site, bool useContextSite = false, bool allowContextSiteOptimization = true, bool refreshIfNoContext = true)
	{
		LogCacheManagerUsage();
		if (ObjectCachePerRequestEnabled())
		{
			return CacheManagerByRequest.GetManager(site);
		}
		return CacheManager.GetManager(site, useContextSite, allowContextSiteOptimization, refreshIfNoContext);
	}

	public static ICacheManager TryGetManager(SPSite site)
	{
		LogCacheManagerUsage();
		if (ObjectCachePerRequestEnabled())
		{
			return CacheManagerByRequest.GetManager(site);
		}
		return CacheManager.TryGetManager(site);
	}
}
