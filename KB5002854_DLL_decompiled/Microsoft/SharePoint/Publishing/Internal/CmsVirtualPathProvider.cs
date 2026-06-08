using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Mobile;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class CmsVirtualPathProvider : VirtualPathProvider
{
	public override string CombineVirtualPaths(string basePath, string relativePath)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		checked
		{
			string text;
			if (relativePath.IndexOf("~TemplatePageUrl", StringComparison.Ordinal) != -1)
			{
				using (HostingEnvironment.Impersonate(HttpContext.Current.Request.LogonUserIdentity.Token))
				{
					text = TemplateRedirectionPage.ComputeRedirectionVirtualPath(null);
				}
			}
			else
			{
				SPMonitoredScope val = new SPMonitoredScope("PublishingMobile: Resolve the default or non-default channel custom master url token.", 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(0) });
				try
				{
					text = null;
					try
					{
						if (relativePath.IndexOf("~masterurl/custom.master", StringComparison.Ordinal) != -1)
						{
							if (Microsoft.SharePoint.Publishing.Mobile.Utilities.IsPublishingMobileFeatureEnabled(SPContext.Current.Site) && IsPublishingPage(basePath))
							{
								Dictionary<string, CachedMappingTargetMasterPage> masterPageMapping = CacheManagerFactory.GetManagerForContextSite().MobileCache.GetMasterPageMapping(TemplateRedirectionPage.CurrentContext.Web);
								if (masterPageMapping != null)
								{
									text = Microsoft.SharePoint.Publishing.Mobile.Utilities.GetServerRelativeUrlForMasterPageMappingsFile(SPContext.Current.Web);
								}
							}
						}
						else if (IsCustomMasterUrlForMappingToken(relativePath))
						{
							if (!int.TryParse(relativePath.Substring("~CustomMasterUrlForMapping".Length), out var result))
							{
								ULS.SendTraceTag(1857157u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Unexpected virtual path format. Cannot determine number from virtual path: '{0}'.", relativePath);
								result = 0;
							}
							if (result > 0)
							{
								Dictionary<string, CachedMappingTargetMasterPage> masterPageMapping2 = CacheManagerFactory.GetManagerForContextSite().MobileCache.GetMasterPageMapping(TemplateRedirectionPage.CurrentContext.Web);
								if (masterPageMapping2 != null)
								{
									Dictionary<string, CachedMappingTargetMasterPage>.ValueCollection values = masterPageMapping2.Values;
									IEnumerable<CachedMappingTargetMasterPage> source = values.Where((CachedMappingTargetMasterPage mapping) => !string.IsNullOrEmpty(mapping.MasterPageUrl));
									if (source.Count() > result - 1)
									{
										text = source.ElementAt(result - 1).MasterPageUrl;
										SPUserEngagement.WriteLog("DeviceChannels_CMSVirtualPathProvider", (Dictionary<string, object>)null);
									}
								}
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1857158u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Unexpected error when trying to resolve virtual path '{0}' for basePath '{1}' in request '{2}': '{3}' at {4}", relativePath, basePath, CommonUtilities.GetRealCurrentAbsoluteUriOrEmptyString(), ex.Message, ex.StackTrace);
					}
					if (text == null)
					{
						if (IsCustomMasterUrlForMappingToken(relativePath))
						{
							relativePath = "~masterurl/custom.master";
						}
						text = GetDefaultVirtualPathResolution(basePath, relativePath);
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			return text;
		}
	}

	private static bool IsCustomMasterUrlForMappingToken(string relativePath)
	{
		return relativePath.StartsWith("~CustomMasterUrlForMapping", StringComparison.Ordinal);
	}

	private string GetDefaultVirtualPathResolution(string basePath, string relativePath)
	{
		return base.Previous.CombineVirtualPaths(basePath, relativePath);
	}

	public override string GetCacheKey(string virtualPath)
	{
		return base.Previous.GetCacheKey(virtualPath);
	}

	private static bool IsPublishingPage(string basePath)
	{
		SPWeb web = SPContext.Current.Web;
		SPList list = SPContext.Current.List;
		SPListItem listItem = SPContext.Current.ListItem;
		if (web == null || list == null || listItem == null)
		{
			return false;
		}
		if (PublishingWeb.IsPublishingWeb(web) && PublishingWeb.GetPublishingWeb(web).PagesListId.Equals(list.ID))
		{
			return string.CompareOrdinal(basePath, CommonUtilities.ConcatUrls(web.ServerRelativeUrl, listItem.Url)) == 0;
		}
		return false;
	}
}
