using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Publishing.Internal;

internal static class CacheManagerUtils
{
	public class PrivateContextSite : IDisposable
	{
		private const string PrivateSiteContextKey = "CacheManager_PrivateContextSite";

		private const string PrivateWebContextKey = "CacheManager_PrivateContextWeb";

		private const string CoexistPrivateSiteSPContextContextKey = "CacheManager_Coexist_PSSPC";

		private bool disposeSuperSites;

		public PrivateContextSite(SPSite site, bool disposeSites, bool allowSPContext = false)
		{
			disposeSuperSites = disposeSites;
			BeginPrivateSiteContext(site, allowSPContext);
		}

		public PrivateContextSite(SPSite site, Guid webId, bool disposeSites, bool allowSPContext = false)
		{
			disposeSuperSites = disposeSites;
			BeginPrivateSiteContext(site, webId, allowSPContext);
		}

		public void Dispose()
		{
			EndPrivateSiteContext(disposeSuperSites);
		}

		public static SPSite GetPrivateContextSite()
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Expected O, but got Unknown
			HttpContext current = HttpContext.Current;
			if (current != null && current.Items != null && current.Items.Contains("CacheManager_PrivateContextSite"))
			{
				SPSite val = (SPSite)current.Items["CacheManager_PrivateContextSite"];
				if (val != null)
				{
					return val;
				}
			}
			return null;
		}

		public static bool HasPrivateSiteContext()
		{
			bool result = false;
			HttpContext current = HttpContext.Current;
			if (current != null && current.Items != null && current.Items.Contains("CacheManager_PrivateContextSite"))
			{
				result = true;
			}
			return result;
		}

		public static SPWeb GetPrivateContextWeb()
		{
			SPWeb result = null;
			HttpContext current = HttpContext.Current;
			if (current != null && current.Items != null && current.Items.Contains("CacheManager_PrivateContextWeb"))
			{
				object obj = current.Items["CacheManager_PrivateContextWeb"];
				result = (SPWeb)((obj is SPWeb) ? obj : null);
			}
			return result;
		}

		public static bool GetPrivateContextAllowSPContext()
		{
			bool result = false;
			HttpContext current = HttpContext.Current;
			if (current != null && current.Items != null && current.Items.Contains("CacheManager_Coexist_PSSPC"))
			{
				result = (bool)current.Items["CacheManager_Coexist_PSSPC"];
			}
			return result;
		}

		private static void BeginPrivateSiteContext(SPSite site, Guid webId, bool allowSPContext = false)
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				throw new InvalidOperationException(Resources.GetString("CacheManagerHttpContextIsNull"));
			}
			if (current.Items.Contains("CacheManager_PrivateContextSite"))
			{
				throw new InvalidOperationException(Resources.GetString("CacheManagerNestedBeginPrivateSiteContext"));
			}
			ULS.SendTraceTag(6369794u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "BeginPrivateSiteContext : Params  SiteId = {0}, WebId = {1}, allowSPContext = {2}.", site.ID, webId, allowSPContext);
			current.Items["CacheManager_PrivateContextSite"] = site;
			current.Items["CacheManager_PrivateContextWeb"] = ((webId == Guid.Empty) ? null : site.OpenWeb(webId));
			current.Items["CacheManager_Coexist_PSSPC"] = allowSPContext;
		}

		private static void BeginPrivateSiteContext(SPSite site, bool allowSPContext = false)
		{
			BeginPrivateSiteContext(site, Guid.Empty, allowSPContext);
		}

		private static void EndPrivateSiteContext(bool disposeSuperSites)
		{
			HttpContext current = HttpContext.Current;
			if (!current.Items.Contains("CacheManager_PrivateContextSite"))
			{
				throw new InvalidOperationException(Resources.GetString("CacheManagerUnmatchedEndPrivateSiteContext"));
			}
			ULS.SendTraceTag(6369795u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "EndPrivateSiteContext : Params  disposeSuperSites = {0}.", disposeSuperSites);
			bool privateContextAllowSPContext = GetPrivateContextAllowSPContext();
			SPWeb privateContextWeb = GetPrivateContextWeb();
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ObjectCachePerRequestGlobal))
			{
				SPSite privateContextSite = GetPrivateContextSite();
				if (privateContextSite != null && CacheManagerByRequest.GetManager(privateContextSite, createIfNoneExist: false) is CacheManagerByRequest cacheManagerByRequest)
				{
					cacheManagerByRequest.Dispose();
				}
			}
			current.Items.Remove("CacheManager_PrivateContextSite");
			current.Items.Remove("CacheManager_PrivateContextWeb");
			current.Items.Remove("CacheManager_Coexist_PSSPC");
			if (!privateContextAllowSPContext && current.Items["DefaultSPContext"] != null)
			{
				throw new InvalidOperationException(Resources.GetString("CacheManagerInvalidSPContextUsage"));
			}
			if (disposeSuperSites)
			{
				string[] array = new string[2] { "SuperReaderSite", "SuperUserSite" };
				foreach (string superSiteType in array)
				{
					SuperSites.DisposeAll(current, superSiteType);
				}
				if (privateContextWeb != null)
				{
					privateContextWeb.Close();
				}
			}
		}
	}

	internal static class MasterPageGalleryCacheKeys
	{
		public const string MasterPageGalleryUrl = "masterPageGalleryUrl";

		public const string PageLayoutUrlList = "pageLayoutUrlList";
	}

	internal const int DefaultObjectCacheSizeInMB = 25;

	internal const int MaxObjectCacheSizeInMB = 2048;

	private static long maxCacheSize = 26214400L;

	public static SPSite CurrentSite
	{
		get
		{
			SPSite privateContextSite = PrivateContextSite.GetPrivateContextSite();
			if (privateContextSite != null)
			{
				return privateContextSite;
			}
			SPContext current = SPContext.Current;
			if (current != null)
			{
				return current.Site;
			}
			return null;
		}
	}

	public static SPContext SPContext
	{
		get
		{
			if (PrivateContextSite.HasPrivateSiteContext() && !PrivateContextSite.GetPrivateContextAllowSPContext())
			{
				throw new InvalidOperationException(Resources.GetString("CacheManagerInvalidSPContextUsage"));
			}
			return SPContext.Current;
		}
	}

	internal static long MaxCacheSize
	{
		get
		{
			return maxCacheSize;
		}
		set
		{
			maxCacheSize = value;
		}
	}

	public static Dictionary<Guid, SPBasePermissions> EffectivePermissionsCacheForCurrentUser(SPWeb contextWeb)
	{
		if (HttpContext.Current == null)
		{
			return new Dictionary<Guid, SPBasePermissions>();
		}
		string text = "anon";
		if (contextWeb != null && contextWeb.CurrentUser != null)
		{
			text = ((SPMember)contextWeb.CurrentUser).ID.ToString(CultureInfo.InvariantCulture);
		}
		string key = "PermissionsCache" + text;
		if (!HttpContext.Current.Items.Contains(key))
		{
			HttpContext.Current.Items[key] = new Dictionary<Guid, SPBasePermissions>();
		}
		return HttpContext.Current.Items[key] as Dictionary<Guid, SPBasePermissions>;
	}
}
