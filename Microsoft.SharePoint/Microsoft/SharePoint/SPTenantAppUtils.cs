using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020021BE RID: 8638
	internal static class SPTenantAppUtils
	{
		// Token: 0x170064EF RID: 25839
		// (get) Token: 0x0601536F RID: 86895 RVA: 0x00829262 File Offset: 0x00827462
		private static SPVolatileCache<string, SPTenantAppUtils.TenantAppEtagRecord> TenantAppEtags
		{
			get
			{
				if (SPTenantAppUtils._tenantAppEtags == null)
				{
					SPTenantAppUtils._tenantAppEtags = new SPVolatileCache<string, SPTenantAppUtils.TenantAppEtagRecord>();
				}
				return SPTenantAppUtils._tenantAppEtags;
			}
		}

		// Token: 0x06015370 RID: 86896 RVA: 0x0082927C File Offset: 0x0082747C
		private static SPTenantAppUtils.TenantAppEtagRecord GetRecord(Guid tenantId)
		{
			string text = tenantId.ToString("D");
			if (!SPTenantAppUtils.TenantAppEtags.ContainsKey(text))
			{
				SPTenantAppUtils.TenantAppEtagRecord tenantAppEtagRecord = new SPTenantAppUtils.TenantAppEtagRecord();
				tenantAppEtagRecord.TenantId = tenantId;
				tenantAppEtagRecord.LastChecked = DateTime.MinValue;
				tenantAppEtagRecord.Etag = "none";
				SPTenantAppUtils.TenantAppEtags.FindAndAddValue(text, tenantAppEtagRecord);
			}
			if (!SPTenantAppUtils.TenantAppEtags.ContainsKey(text))
			{
				ULS.SendTraceTag(1435138U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TenantAppEtag requested but we were unable to create a key in the cache.  Key: {0}", new object[] { text });
				return null;
			}
			return SPTenantAppUtils.TenantAppEtags[text];
		}

		// Token: 0x06015371 RID: 86897 RVA: 0x00829310 File Offset: 0x00827510
		private static SPTenantAppUtils.TenantAppEtagRecord GetEtagRecord(SPWeb web)
		{
			Guid guid = Guid.Empty;
			if (web.Site.SiteSubscription != null)
			{
				guid = web.Site.SiteSubscription.Id.Id;
			}
			else
			{
				ULS.SendTraceTag(1435139U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "TenantAppEtag record requested but there is no sitesubscription or tenantId for site {0} so we will use the WebApp Id for the cache.", new object[] { web.Site.ID.ToString() });
				guid = web.Site.WebApplication.Id;
			}
			return SPTenantAppUtils.GetRecord(guid);
		}

		// Token: 0x06015372 RID: 86898 RVA: 0x0082939C File Offset: 0x0082759C
		internal static void SetTenantAppEtag(SPWeb web, uint hash)
		{
			SPTenantAppUtils.TenantAppEtagRecord etagRecord = SPTenantAppUtils.GetEtagRecord(web);
			if (etagRecord != null)
			{
				etagRecord.Etag = hash.ToString(CultureInfo.InvariantCulture);
				etagRecord.LastChecked = DateTime.Now;
			}
		}

		// Token: 0x06015373 RID: 86899 RVA: 0x008293D0 File Offset: 0x008275D0
		internal static void InvalidateTenantAppEtag(SPWeb web)
		{
			SPTenantAppUtils.TenantAppEtagRecord etagRecord = SPTenantAppUtils.GetEtagRecord(web);
			if (etagRecord != null)
			{
				etagRecord.LastChecked = DateTime.MinValue;
			}
		}

		// Token: 0x06015374 RID: 86900 RVA: 0x008293F4 File Offset: 0x008275F4
		internal static string GetTenantAppEtag(SPWeb web)
		{
			if (!SPAppAdministrationSecurityContext.UserHasTenantAppAccess(web))
			{
				return "none";
			}
			SPTenantAppUtils.TenantAppEtagRecord etagRecord = SPTenantAppUtils.GetEtagRecord(web);
			if (etagRecord == null)
			{
				return "none";
			}
			int num = ((SPWebService.ContentService != null) ? SPWebService.ContentService.CorporateCuratedGalleryAppQueryInterval : 1800);
			if (etagRecord.LastChecked.AddSeconds((double)num) < DateTime.Now)
			{
				SPTenantAppUtils.RefreshEtag(etagRecord.TenantId, web);
			}
			return etagRecord.Etag;
		}

		// Token: 0x06015375 RID: 86901 RVA: 0x008296B4 File Offset: 0x008278B4
		private static void RefreshEtag(Guid tenantId, SPWeb web)
		{
			uint hash = 0U;
			SPTenantAppUtils.TenantAppEtagRecord rec = SPTenantAppUtils.TenantAppEtags[tenantId.ToString("D")];
			if (rec == null)
			{
				ULS.SendTraceTag(1435140U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Trying to get tenant app etag record for id: {0} in site: {1} failed unexpectedly.  The record should be there but is not.", new object[]
				{
					tenantId.ToString("D"),
					web.Site.ID.ToString()
				});
			}
			ULS.SendTraceTag(1435141U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Elevating priveledges to calculate tenant app etag for corp gallery site from site: {0}.", new object[] { web.Site.ID.ToString() });
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(web);
				if (settings == null)
				{
					ULS.SendTraceTag(1435142U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "No corporate gallery site found for site {0}.  So, the tenant etag cannot be generated.", new object[] { web.Site.ID.ToString() });
					return;
				}
				Guid? guid = null;
				try
				{
					guid = new Guid?(settings.HostSiteId);
				}
				catch (SPException)
				{
					ULS.SendTraceTag(1435143U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The corporate currated gallery is not enabled in this site: {0} in sitecollection: {1} .", new object[]
					{
						web.ID,
						web.Site.ID
					});
					rec.LastChecked = DateTime.Now;
					rec.Etag = "none";
					return;
				}
				if (guid != null && !(guid == Guid.Empty))
				{
					try
					{
						using (SPSite spsite = new SPSite(guid.Value))
						{
							SqlSession sqlSession = spsite.ContentDatabase.SqlSession;
							string connectionString = sqlSession.ConnectionString;
							ULS.SendTraceTag(1435145U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Opening corporate gallery content database with connection string: {0}.", new object[] { connectionString });
							hash = SprocWrappers.GetTenantAppEtagInfo(sqlSession, spsite, true);
							spsite.Close();
						}
					}
					catch (FileNotFoundException)
					{
						rec.LastChecked = DateTime.Now;
						rec.Etag = "none";
						return;
					}
					return;
				}
				ULS.SendTraceTag(1435144U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The corporate currated gallery is not enabled in this site: {0} in sitecollection: {1} .", new object[]
				{
					web.ID,
					web.Site.ID
				});
				rec.LastChecked = DateTime.Now;
				rec.Etag = "none";
			});
			ULS.SendTraceTag(1435146U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Returning etag: {0} for tenant or web app {1}.", new object[]
			{
				hash.ToString(CultureInfo.InvariantCulture),
				tenantId
			});
			rec.Etag = hash.ToString(CultureInfo.InvariantCulture);
			rec.LastChecked = DateTime.Now;
		}

		// Token: 0x06015376 RID: 86902 RVA: 0x00829804 File Offset: 0x00827A04
		internal static string ReplaceAppTokensAndFixLaunchUrl(string url, SPWeb web, SPAppInstance appInstance)
		{
			if (web.IsAppWeb && appInstance != null)
			{
				using (SPSecurity.CreateAppPrincipalSuppressionScope())
				{
					using (SPSite spsite = new SPSite(web.Site.ID, web.Site.Zone))
					{
						using (SPWeb spweb = spsite.OpenWeb(web.ParentWebId))
						{
							return SPTenantAppUtils.ReplaceAppTokensAndFixLaunchUrlCore(url, spweb, appInstance);
						}
					}
				}
			}
			return SPTenantAppUtils.ReplaceAppTokensAndFixLaunchUrlCore(url, web, appInstance);
		}

		// Token: 0x06015377 RID: 86903 RVA: 0x008298A8 File Offset: 0x00827AA8
		private static string ReplaceAppTokensAndFixLaunchUrlCore(string url, SPWeb web, SPAppInstance appInstance)
		{
			bool flag = web.IsAppWeb && appInstance != null;
			string text = (flag ? web.NonHostHeaderUrl : web.Url);
			url = url.Replace("{HostUrl}", SPHttpUtility.UrlKeyValueEncode(text));
			url = url.Replace("{HostTitle}", SPHttpUtility.UrlKeyValueEncode(web.Title));
			string text2;
			if (string.IsNullOrEmpty(web.SiteLogoUrl))
			{
				text2 = text + "/" + SPUtility.GetLayoutsFolder(web) + "/images/siteicon.png";
			}
			else if (web.SiteLogoUrl.StartsWith("/", StringComparison.Ordinal))
			{
				if (flag)
				{
					text2 = web.Site.MakeNonAppHostHeaderUrl(web.SiteLogoUrl);
				}
				else
				{
					text2 = web.Site.ServerUrl + web.SiteLogoUrl;
				}
			}
			else
			{
				text2 = web.SiteLogoUrl;
			}
			url = url.Replace("{HostLogoUrl}", SPHttpUtility.UrlKeyValueEncode(text2));
			url = url.Replace("{Language}", SPHttpUtility.UrlKeyValueEncode(SPTenantAppUtils.GetLanguageTokenValue()));
			string text3 = null;
			string text4 = null;
			if (appInstance != null)
			{
				SPAppRuntimeMetadataCollection.GetUrlTokens(web, appInstance.Id, out text3, out text4);
			}
			if (text3 != null)
			{
				url = url.Replace("{AppWebUrl}", SPHttpUtility.UrlKeyValueEncode(text3));
				url = url.Replace("~appWebUrl", text3);
			}
			if (text4 != null)
			{
				url = url.Replace("{RemoteAppUrl}", SPHttpUtility.UrlKeyValueEncode(text4));
				url = url.Replace("~remoteAppUrl", text4);
			}
			if (url.Contains("{StandardTokens}"))
			{
				string text5 = "SPHostUrl=" + SPHttpUtility.UrlKeyValueEncode(text);
				text5 = text5 + "&SPLanguage=" + SPHttpUtility.UrlKeyValueEncode(SPTenantAppUtils.GetLanguageTokenValue());
				text5 = text5 + "&SPClientTag=" + SPHttpUtility.UrlKeyValueEncode((int)web.ClientTag);
				text5 = text5 + "&SPProductNumber=" + SPHttpUtility.UrlKeyValueEncode(SPVersion.FullBuildVersion);
				if (text3 != null)
				{
					text5 = text5 + "&SPAppWebUrl=" + SPHttpUtility.UrlKeyValueEncode(text3);
				}
				url = url.Replace("{StandardTokens}", text5);
			}
			if (text3 != null && url.StartsWith(text3, StringComparison.OrdinalIgnoreCase) && SPTenantAppUtils.ShouldUseAuthenticateAspx(web))
			{
				url = SPTenantAppUtils.CreateAuthenticateAppWebUrl(url, text3, web);
			}
			return url;
		}

		// Token: 0x06015378 RID: 86904 RVA: 0x00829AB5 File Offset: 0x00827CB5
		internal static string GetLanguageTokenValue()
		{
			return Thread.CurrentThread.CurrentUICulture.Name;
		}

		// Token: 0x06015379 RID: 86905 RVA: 0x00829AC8 File Offset: 0x00827CC8
		internal static string ResolveAppLaunchUrl(string launchUrl, string remoteAppUrl, string appWebUrl)
		{
			return SPAppUtils.ResolveAppLaunchUrl(launchUrl, remoteAppUrl, appWebUrl);
		}

		// Token: 0x0601537A RID: 86906 RVA: 0x00829ADF File Offset: 0x00827CDF
		internal static bool ShouldUseAuthenticateAspx(SPWeb web)
		{
			return SPUtilityInternal.IsUserAuthenticated && web.Site.IISAllowsAnonymous && web.AnonymousState != SPWeb.WebAnonymousState.Disabled;
		}

		// Token: 0x0601537B RID: 86907 RVA: 0x00829B04 File Offset: 0x00827D04
		internal static string CreateAuthenticateAppWebUrl(string launchUrl, string appWebUrl, SPWeb web)
		{
			StringBuilder stringBuilder = new StringBuilder(appWebUrl);
			stringBuilder.Append("/");
			stringBuilder.Append(SPUtility.GetLayoutsFolder(web.Site.CompatibilityLevel));
			stringBuilder.Append("/authenticate.aspx?Source=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(launchUrl));
			return stringBuilder.ToString();
		}

		// Token: 0x0601537C RID: 86908 RVA: 0x00829B5C File Offset: 0x00827D5C
		internal static void EnsureAppTokenRequestAllowed(SPWeb web, string appPrincipalId)
		{
			bool flag = SPTenantAppUtils.MatchesExecutingAppPrincipal(appPrincipalId);
			if (!web.IsAppWeb && SPAppRequestContext.Current != null && !flag)
			{
				ULS.SendTraceTag(2146759U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "App with appPrincipalId: {0} tried to access appredirect.aspx or appinfo.aspx in site: {1} with client_id: {2}.  This is not allowed.", new object[]
				{
					(SPAppRequestContext.Current == null) ? "noapp" : SPAppRequestContext.Current.AppIdentifier,
					web.ID.ToString(),
					appPrincipalId
				});
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
		}

		// Token: 0x0601537D RID: 86909 RVA: 0x00829BEC File Offset: 0x00827DEC
		internal static bool MatchesExecutingAppPrincipal(string appPrincipalId)
		{
			if (appPrincipalId == null)
			{
				return false;
			}
			string text = SPAppPrincipalInfo.NormalizeAppIdentifier(SPServiceContext.Current, appPrincipalId);
			return SPAppRequestContext.Current != null && string.Equals(SPAppRequestContext.Current.AppIdentifier, text);
		}

		// Token: 0x0601537E RID: 86910 RVA: 0x00829C26 File Offset: 0x00827E26
		internal static bool IsAppLaunchUrlPrefixValid(string url)
		{
			return url.StartsWith("http:", StringComparison.OrdinalIgnoreCase) || url.StartsWith("https:", StringComparison.OrdinalIgnoreCase) || url.StartsWith("~appWebUrl", StringComparison.Ordinal) || url.StartsWith("~remoteAppUrl", StringComparison.Ordinal);
		}

		// Token: 0x0601537F RID: 86911 RVA: 0x00829C60 File Offset: 0x00827E60
		internal static string GetFullAppVersion(uint majorVersion, uint minorVersion, uint buildVersion, uint revisionVersion)
		{
			return string.Concat(new string[]
			{
				majorVersion.ToString(CultureInfo.InvariantCulture),
				".",
				minorVersion.ToString(CultureInfo.InvariantCulture),
				".",
				buildVersion.ToString(CultureInfo.InvariantCulture),
				".",
				revisionVersion.ToString(CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x06015380 RID: 86912 RVA: 0x00829CD0 File Offset: 0x00827ED0
		internal static string GetAppLaunchHref(SPAppInstance instance, SPWeb web)
		{
			return SPAppUtils.GetTarget(instance, web);
		}

		// Token: 0x06015381 RID: 86913 RVA: 0x00829CE8 File Offset: 0x00827EE8
		internal static string GetAppRedirect(SPWeb web, string appPrincipalId, string launchUrl, bool isTenantScopedApp)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPHttpUtility.HtmlEncode(SPUtility.GetWebLayoutsFolder(web)));
			stringBuilder.Append("appredirect.aspx?client_id=");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(SPHttpUtility.UrlKeyValueEncode(appPrincipalId)));
			stringBuilder.Append("&redirect_uri=");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(SPHttpUtility.UrlKeyValueEncode(launchUrl)));
			if (isTenantScopedApp)
			{
				stringBuilder.Append("&tsapp=1");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06015382 RID: 86914 RVA: 0x00829D60 File Offset: 0x00827F60
		internal static void LogAppInstanceInfo(SPAppInstance instance, ULSTraceLevel traceLevel)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_AppManagement, traceLevel))
			{
				uint num = 2172428U;
				ULSCatBase msoulscat_WSS_AppManagement = ULSCat.msoulscat_WSS_AppManagement;
				string text = "AppInstanceInfo: \nTitle: {0}\nId: {1}\nLaunchUrl: {2}\nSiteId: {3}\nWebId: {4}\nStatus: {5}\nRemoteAppUrl: {6}\nAppWebUrl: {7}\nAppWebFullUrl: {8}\nInError: {9}\nAppPrincipalId: {10}\nCreationTimeUtc: {11}\nLastJobOperation: {12}\nWasLastJobCancelled: {13}\nIconUrlRelative: {14}\nCreatorId: {15}\nFingerPrint: {16}\nProductId: {17}\nVersion: {18}\nAssetId: {19}\nContentMarket: {20}\nIsUpdateAvailable: {21}\nSourceState: {22}\nIsDownloadInvalidated: {23}\nSourceInfoId: {24}\nIconFallbackUrlAbsolute: {25}";
				object[] array = new object[26];
				array[0] = ((instance.Title == null) ? "null" : instance.Title);
				array[1] = instance.Id;
				array[2] = ((instance.LaunchUrl == null) ? "null" : instance.LaunchUrl.ToString());
				array[3] = instance.SiteId;
				array[4] = instance.WebId;
				array[5] = instance.Status;
				array[6] = ((instance.RemoteAppUrl == null) ? "null" : instance.RemoteAppUrl.ToString());
				array[7] = ((instance.AppWebRelativeUrl == null) ? "null" : instance.AppWebRelativeUrl.ToString());
				array[8] = ((instance.AppWebFullUrl == null) ? "null" : instance.AppWebFullUrl.ToString());
				array[9] = instance.InError;
				array[10] = ((instance.AppPrincipalId == null) ? "null" : instance.AppPrincipalId);
				array[11] = instance.UtcCreationTime;
				array[12] = instance.LastJobOperation;
				array[13] = instance.WasLastJobCancelled;
				array[14] = ((instance.IconUrlRelative == null) ? "null" : instance.IconUrlRelative.ToString());
				array[15] = instance.CreatorId;
				array[16] = ((instance.App.GetFingerprint() == null) ? "null" : BitConverter.ToString(instance.App.GetFingerprint()));
				object[] array2 = array;
				int num2 = 17;
				Guid productId = instance.App.ProductId;
				array2[num2] = instance.App.ProductId.ToString();
				array[18] = ((instance.App.Version == null) ? "null" : instance.App.Version.ToString());
				array[19] = ((instance.App.AssetId == null) ? "null" : instance.App.AssetId.ToString());
				array[20] = ((instance.App.ContentMarket == null) ? "null" : instance.App.ContentMarket);
				array[21] = instance.App.IsUpdateAvailable;
				array[22] = instance.App.SourceState;
				array[23] = instance.App.IsDownloadInvalidated;
				array[24] = instance.App.SourceInfoId;
				array[25] = ((instance.App.IconFallbackUrlAbsolute == null) ? "null" : instance.App.IconFallbackUrlAbsolute);
				ULS.SendTraceTag(num, msoulscat_WSS_AppManagement, traceLevel, text, array);
			}
		}

		// Token: 0x0400DC5E RID: 56414
		private static SPVolatileCache<string, SPTenantAppUtils.TenantAppEtagRecord> _tenantAppEtags;

		// Token: 0x020021BF RID: 8639
		private class TenantAppEtagRecord
		{
			// Token: 0x0400DC5F RID: 56415
			public Guid TenantId;

			// Token: 0x0400DC60 RID: 56416
			public DateTime LastChecked;

			// Token: 0x0400DC61 RID: 56417
			public string Etag;
		}
	}
}
