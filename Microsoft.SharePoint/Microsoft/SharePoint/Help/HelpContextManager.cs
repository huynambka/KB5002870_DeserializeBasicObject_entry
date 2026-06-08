using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Help
{
	// Token: 0x02001AE9 RID: 6889
	internal class HelpContextManager
	{
		// Token: 0x17005408 RID: 21512
		// (get) Token: 0x0601125F RID: 70239 RVA: 0x006A5FB5 File Offset: 0x006A41B5
		internal static bool OnlineHelpIsDefault
		{
			get
			{
				return SPWebService.AdministrationService.OnlineHelpEnabled;
			}
		}

		// Token: 0x17005409 RID: 21513
		// (get) Token: 0x06011260 RID: 70240 RVA: 0x006A5FC4 File Offset: 0x006A41C4
		// (set) Token: 0x06011261 RID: 70241 RVA: 0x006A603C File Offset: 0x006A423C
		internal static string ContextWebHelpUrl
		{
			get
			{
				string text2;
				try
				{
					string text = (string)HttpContext.Current.Items["CurrentHelpLibrary"];
					if (string.IsNullOrEmpty(text))
					{
						using (SPSite helpSessionSite = HelpContextManager.GetHelpSessionSite())
						{
							text = HelpContextManager.GetWebHelpUrl(helpSessionSite.RootWeb);
						}
					}
					text2 = text;
				}
				catch
				{
					text2 = HelpContextManager.ProductHelpLibraryUrl;
				}
				return text2;
			}
			set
			{
				if (SPUtility.IsAbsoluteUrl(value))
				{
					if (HttpContext.Current.Items.Contains("CurrentHelpLibrary"))
					{
						HttpContext.Current.Items.Remove("CurrentHelpLibrary");
					}
					HttpContext.Current.Items["CurrentHelpLibrary"] = value;
				}
			}
		}

		// Token: 0x06011262 RID: 70242 RVA: 0x006A6090 File Offset: 0x006A4290
		internal static void SetHelpSessionWeb()
		{
			if (HttpContext.Current.Items.Contains("HelpRequestingWeb"))
			{
				HttpContext.Current.Items.Remove("HelpRequestingWeb");
			}
			HttpContext.Current.Items.Add("HelpRequestingWeb", SPContext.Current.Web.Url);
		}

		// Token: 0x06011263 RID: 70243 RVA: 0x006A60EC File Offset: 0x006A42EC
		internal static SPWeb GetHelpSessionWeb(SPSite currSite)
		{
			if (currSite == null)
			{
				throw new ArgumentNullException("currSite");
			}
			SPWeb spweb;
			try
			{
				string text = (string)HttpContext.Current.Items["HelpRequestingWeb"];
				text = currSite.RootWeb.GetServerRelativeUrlFromUrl(text);
				spweb = currSite.OpenWeb(text, false);
				if (spweb == null)
				{
					spweb = currSite.RootWeb;
				}
			}
			catch
			{
				spweb = currSite.RootWeb;
			}
			return spweb;
		}

		// Token: 0x06011264 RID: 70244 RVA: 0x006A6160 File Offset: 0x006A4360
		internal static SPSite GetHelpSessionSite()
		{
			SPSite spsite = null;
			string text = (string)HttpContext.Current.Items["HelpRequestingWeb"];
			if (!string.IsNullOrEmpty(text))
			{
				spsite = new SPSite(SPFarm.Local, new Uri(text), true);
			}
			return spsite;
		}

		// Token: 0x1700540A RID: 21514
		// (get) Token: 0x06011265 RID: 70245 RVA: 0x006A61A4 File Offset: 0x006A43A4
		internal static string ProductHelpLibraryUrl
		{
			get
			{
				if (string.IsNullOrEmpty(HelpContextManager._productHelpLibraryUrl))
				{
					using (SPSite helpSiteCollection = HelpCollectionManager.GetHelpSiteCollection())
					{
						if (helpSiteCollection != null)
						{
							SPWeb rootWeb = helpSiteCollection.RootWeb;
							string localizedString = SPUtility.GetLocalizedString("$Resources:core,lists_Folder;", "core", rootWeb.Language);
							string localizedString2 = SPUtility.GetLocalizedString("$Resources:core,HelpProductHelpLibraryFolder;", "core", rootWeb.Language);
							HelpContextManager._productHelpLibraryUrl = string.Concat(new string[] { rootWeb.Url, "/", localizedString, "/", localizedString2 });
						}
					}
				}
				return HelpContextManager._productHelpLibraryUrl;
			}
		}

		// Token: 0x06011266 RID: 70246 RVA: 0x006A6258 File Offset: 0x006A4458
		private static void SetWebProperty(SPWeb web, string propertyName, string propertyValue)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
			web.AllowUnsafeUpdates = true;
			try
			{
				if (web.Properties.ContainsKey(propertyName))
				{
					web.Properties.Remove(propertyName);
				}
				web.Properties.Add(propertyName, propertyValue);
				web.Properties.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1630629688U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { ex.ToString() });
				throw;
			}
			finally
			{
				web.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}

		// Token: 0x06011267 RID: 70247 RVA: 0x006A6308 File Offset: 0x006A4508
		internal static void SetWebHelpUrl(SPWeb web, string helpLibraryUrl)
		{
			HelpContextManager.SetWebProperty(web, "HelpLibraryUrl", helpLibraryUrl);
		}

		// Token: 0x06011268 RID: 70248 RVA: 0x006A6318 File Offset: 0x006A4518
		internal static string GetWebHelpUrl(SPWeb web)
		{
			string text = string.Empty;
			if (web.Properties.ContainsKey("HelpLibraryUrl"))
			{
				try
				{
					string text2 = web.Properties["HelpLibraryUrl"];
					if (!string.IsNullOrEmpty(text2))
					{
						Uri fullUrlFromUrl = web.GetFullUrlFromUrl(text2);
						if (fullUrlFromUrl != null)
						{
							text = fullUrlFromUrl.AbsoluteUri;
						}
					}
				}
				catch (ArgumentException)
				{
					text = HelpContextManager.ProductHelpLibraryUrl;
				}
				catch (UnauthorizedAccessException)
				{
					text = HelpContextManager.ProductHelpLibraryUrl;
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = HelpContextManager.ProductHelpLibraryUrl;
			}
			return text;
		}

		// Token: 0x06011269 RID: 70249 RVA: 0x006A63B0 File Offset: 0x006A45B0
		internal static void DeleteSiteHelpUrl(SPWeb web)
		{
			if (web.Properties.ContainsKey("HelpLibraryUrl"))
			{
				web.Properties["HelpLibraryUrl"] = string.Empty;
				web.Properties.Update();
			}
		}

		// Token: 0x0601126A RID: 70250 RVA: 0x006A63E4 File Offset: 0x006A45E4
		internal static void SetSiteEnabledHelpCollections(SPSite site, string[] enabledHelpCollections)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			if (enabledHelpCollections == null)
			{
				throw new ArgumentNullException("enabledHelpCollections");
			}
			string text = string.Join(";#", enabledHelpCollections);
			HelpContextManager.SetWebProperty(site.RootWeb, "EnabledHelpCollections", text);
		}

		// Token: 0x0601126B RID: 70251 RVA: 0x006A642C File Offset: 0x006A462C
		internal static string[] GetSiteEnabledHelpCollections(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			string[] array = null;
			SPWeb rootWeb = site.RootWeb;
			if (rootWeb.Properties.ContainsKey("EnabledHelpCollections"))
			{
				string text = rootWeb.Properties["EnabledHelpCollections"];
				string[] array2 = new string[] { ";#" };
				array = text.Split(array2, StringSplitOptions.RemoveEmptyEntries);
			}
			return array;
		}

		// Token: 0x0601126C RID: 70252 RVA: 0x006A6494 File Offset: 0x006A4694
		internal static void SetSiteDisabledHelpCollections(SPSite site, string[] disabledHelpCollections)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			if (disabledHelpCollections == null)
			{
				throw new ArgumentNullException("disabledHelpCollections");
			}
			string text = string.Join(";#", disabledHelpCollections);
			HelpContextManager.SetWebProperty(site.RootWeb, "DisabledHelpCollections", text);
		}

		// Token: 0x0601126D RID: 70253 RVA: 0x006A64DC File Offset: 0x006A46DC
		internal static string[] GetSiteDisabledHelpCollections(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			string[] array = null;
			SPWeb rootWeb = site.RootWeb;
			if (rootWeb.Properties.ContainsKey("DisabledHelpCollections"))
			{
				string text = rootWeb.Properties["DisabledHelpCollections"];
				string[] array2 = new string[] { ";#" };
				array = text.Split(array2, StringSplitOptions.RemoveEmptyEntries);
			}
			return array;
		}

		// Token: 0x0601126E RID: 70254 RVA: 0x006A6544 File Offset: 0x006A4744
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		internal static void SetAdminHelpPreferences(SPWeb adminWeb)
		{
			string text = string.Join(";#", new List<string> { "WSSCentralAdmin" }.ToArray());
			if (adminWeb.Properties.ContainsKey("EnabledHelpCollections"))
			{
				adminWeb.Properties.Remove("EnabledHelpCollections");
			}
			adminWeb.Properties.Add("EnabledHelpCollections", text);
			adminWeb.Properties.Update();
		}

		// Token: 0x0601126F RID: 70255 RVA: 0x006A65B4 File Offset: 0x006A47B4
		internal static string ReplaceTokensInOnlineUrl(string inputUrl, string lcid, string contextKey, string products, string queryText, string version = "19")
		{
			if (string.IsNullOrEmpty(inputUrl))
			{
				throw new ArgumentNullException("inputUrl");
			}
			string text = SPHttpUtility.UrlPathDecode(inputUrl, true);
			if (!string.IsNullOrEmpty(lcid))
			{
				text = text.Replace("{LCID}", SPHttpUtility.UrlKeyValueEncode(lcid));
			}
			if (!string.IsNullOrEmpty(contextKey))
			{
				contextKey = contextKey.TrimEnd(",".ToCharArray());
				text = text.Replace("{CONTEXTKEY}", SPHttpUtility.UrlKeyValueEncode(contextKey));
			}
			if (!string.IsNullOrEmpty(products))
			{
				products = products.TrimEnd(",".ToCharArray());
				text = text.Replace("{PRODUCTS}", SPHttpUtility.UrlKeyValueEncode(products));
			}
			if (!string.IsNullOrEmpty(queryText))
			{
				text = text.Replace("{QUERYTEXT}", SPHttpUtility.UrlKeyValueEncode(queryText));
			}
			if (!string.IsNullOrEmpty(version))
			{
				text = text.Replace("{VERSION}", SPHttpUtility.UrlKeyValueEncode(version));
			}
			return SPHttpUtility.UrlPathEncode(text, true);
		}

		// Token: 0x06011270 RID: 70256 RVA: 0x006A6690 File Offset: 0x006A4890
		internal static bool IsValidHelpLibraryUrl(Uri helpLibraryUrl)
		{
			bool flag = false;
			if (!Uri.IsWellFormedUriString(helpLibraryUrl.AbsoluteUri, UriKind.Absolute))
			{
				return false;
			}
			try
			{
				using (SPSite spsite = new SPSite(SPFarm.Local, helpLibraryUrl, true))
				{
					if (spsite == null)
					{
						return false;
					}
					using (SPWeb spweb = spsite.OpenWeb(helpLibraryUrl.AbsoluteUri))
					{
						SPList list = spweb.GetList(helpLibraryUrl.AbsoluteUri);
						if (list == null)
						{
							return false;
						}
						SPContentTypeId spcontentTypeId = new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F");
						if (list.ContentTypes.ContainsDescendantOf(spcontentTypeId))
						{
							flag = true;
						}
					}
				}
			}
			catch (SPException)
			{
				return false;
			}
			catch (FileNotFoundException)
			{
				return false;
			}
			catch (DirectoryNotFoundException)
			{
				return false;
			}
			return flag;
		}

		// Token: 0x06011271 RID: 70257 RVA: 0x006A6774 File Offset: 0x006A4974
		internal static uint GetOverriddenHelpLocale(uint inputLcid)
		{
			HashSet<string> hashSet = new HashSet<string>();
			uint num = inputLcid;
			try
			{
				string text = inputLcid.ToString(CultureInfo.InvariantCulture);
				hashSet.Add(text);
				for (;;)
				{
					string text2 = null;
					SPHelpHcLocaleOverride sphelpHcLocaleOverride = new SPHelpHcLocaleOverride(text);
					if (sphelpHcLocaleOverride.DetermineLcidOverride())
					{
						text2 = sphelpHcLocaleOverride.OverrideLocaleNumId;
					}
					if (string.IsNullOrEmpty(text2) || hashSet.Contains(text2))
					{
						break;
					}
					text = text2;
					hashSet.Add(text);
				}
				uint num2;
				if (uint.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2))
				{
					num = num2;
				}
			}
			catch
			{
				num = inputLcid;
			}
			return num;
		}

		// Token: 0x06011272 RID: 70258 RVA: 0x006A6804 File Offset: 0x006A4A04
		internal static string EnsureHttpsUrl(string url)
		{
			if (url.StartsWith(Uri.UriSchemeHttp + ":", StringComparison.OrdinalIgnoreCase))
			{
				url = url.Remove(0, 4);
				url = url.Insert(0, Uri.UriSchemeHttps);
			}
			if (url.IndexOf(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) != -1)
			{
				StringBuilder stringBuilder = new StringBuilder(url);
				int num = url.IndexOf('?');
				if (num == -1)
				{
					stringBuilder.Append("?");
					stringBuilder.Append(HelpContextManager.ORedirKeepInProtocolParam);
				}
				else if (num + 1 < url.Length)
				{
					stringBuilder.Append("&");
				}
				stringBuilder.Append(HelpContextManager.ORedirKeepInProtocolParam);
				return stringBuilder.ToString();
			}
			return url;
		}

		// Token: 0x06011273 RID: 70259 RVA: 0x006A68AC File Offset: 0x006A4AAC
		internal static bool IsProductHelpAsset(SPAssetKey key)
		{
			if (key == null)
			{
				return false;
			}
			bool flag;
			using (SPSite helpSiteCollection = HelpCollectionManager.GetHelpSiteCollection())
			{
				if (helpSiteCollection == null || !helpSiteCollection.SiteId.Equals(key.SiteId))
				{
					flag = false;
				}
				else
				{
					SPWeb rootWeb = helpSiteCollection.RootWeb;
					SPList helpLibrary = HelpCollectionManager.GetHelpLibrary(rootWeb);
					SPList splist = null;
					try
					{
						SPListItem listItem = rootWeb.GetListItem(key.HelpAssetUrl);
						if (listItem != null)
						{
							splist = listItem.ParentList;
						}
					}
					catch (ArgumentNullException)
					{
						return false;
					}
					catch (DirectoryNotFoundException)
					{
						return false;
					}
					catch (FileNotFoundException)
					{
						return false;
					}
					flag = splist != null && splist.ID.Equals(helpLibrary.ID);
				}
			}
			return flag;
		}

		// Token: 0x06011274 RID: 70260 RVA: 0x006A6980 File Offset: 0x006A4B80
		internal static bool IsCurrentSiteCatalogAsset(SPAssetKey key)
		{
			if (key == null)
			{
				return false;
			}
			SPSite site = SPContext.Current.Site;
			Guid siteId = key.SiteId;
			if (!key.SiteId.Equals(site.SiteId))
			{
				return false;
			}
			bool flag;
			using (SPWeb spweb = site.OpenWeb(key.HelpAssetUrl))
			{
				if (spweb == null)
				{
					flag = false;
				}
				else
				{
					SPList splist = null;
					try
					{
						SPListItem listItem = spweb.GetListItem(key.HelpAssetUrl);
						if (listItem != null)
						{
							splist = listItem.ParentList;
						}
					}
					catch (ArgumentNullException)
					{
						return false;
					}
					catch (DirectoryNotFoundException)
					{
						return false;
					}
					catch (FileNotFoundException)
					{
						return false;
					}
					flag = splist != null && splist.BaseType == SPBaseType.DocumentLibrary && ((SPDocumentLibrary)splist).IsCatalog;
				}
			}
			return flag;
		}

		// Token: 0x0400B65E RID: 46686
		private static string ORedirKeepInProtocolParam = "kip=1";

		// Token: 0x0400B65F RID: 46687
		private static string _productHelpLibraryUrl;
	}
}
