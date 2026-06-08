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

namespace Microsoft.SharePoint.Help;

internal class HelpContextManager
{
	private static string ORedirKeepInProtocolParam = "kip=1";

	private static string _productHelpLibraryUrl;

	internal static bool OnlineHelpIsDefault => SPWebService.AdministrationService.OnlineHelpEnabled;

	internal static string ContextWebHelpUrl
	{
		get
		{
			try
			{
				string text = (string)HttpContext.Current.Items["CurrentHelpLibrary"];
				if (string.IsNullOrEmpty(text))
				{
					using SPSite sPSite = GetHelpSessionSite();
					text = GetWebHelpUrl(sPSite.RootWeb);
				}
				return text;
			}
			catch
			{
				return ProductHelpLibraryUrl;
			}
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

	internal static string ProductHelpLibraryUrl
	{
		get
		{
			if (string.IsNullOrEmpty(_productHelpLibraryUrl))
			{
				using SPSite sPSite = HelpCollectionManager.GetHelpSiteCollection();
				if (sPSite != null)
				{
					SPWeb rootWeb = sPSite.RootWeb;
					string localizedString = SPUtility.GetLocalizedString("$Resources:core,lists_Folder;", "core", rootWeb.Language);
					string localizedString2 = SPUtility.GetLocalizedString("$Resources:core,HelpProductHelpLibraryFolder;", "core", rootWeb.Language);
					_productHelpLibraryUrl = rootWeb.Url + "/" + localizedString + "/" + localizedString2;
				}
			}
			return _productHelpLibraryUrl;
		}
	}

	internal static void SetHelpSessionWeb()
	{
		if (HttpContext.Current.Items.Contains("HelpRequestingWeb"))
		{
			HttpContext.Current.Items.Remove("HelpRequestingWeb");
		}
		HttpContext.Current.Items.Add("HelpRequestingWeb", SPContext.Current.Web.Url);
	}

	internal static SPWeb GetHelpSessionWeb(SPSite currSite)
	{
		if (currSite == null)
		{
			throw new ArgumentNullException("currSite");
		}
		SPWeb sPWeb;
		try
		{
			string fullOrRelativeUrl = (string)HttpContext.Current.Items["HelpRequestingWeb"];
			fullOrRelativeUrl = currSite.RootWeb.GetServerRelativeUrlFromUrl(fullOrRelativeUrl);
			sPWeb = currSite.OpenWeb(fullOrRelativeUrl, requireExactUrl: false);
			if (sPWeb == null)
			{
				sPWeb = currSite.RootWeb;
			}
		}
		catch
		{
			sPWeb = currSite.RootWeb;
		}
		return sPWeb;
	}

	internal static SPSite GetHelpSessionSite()
	{
		SPSite result = null;
		string text = (string)HttpContext.Current.Items["HelpRequestingWeb"];
		if (!string.IsNullOrEmpty(text))
		{
			result = new SPSite(SPFarm.Local, new Uri(text), contextSite: true);
		}
		return result;
	}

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
			ULS.SendTraceTag(1630629688u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", ex.ToString());
			throw;
		}
		finally
		{
			web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	internal static void SetWebHelpUrl(SPWeb web, string helpLibraryUrl)
	{
		SetWebProperty(web, "HelpLibraryUrl", helpLibraryUrl);
	}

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
				text = ProductHelpLibraryUrl;
			}
			catch (UnauthorizedAccessException)
			{
				text = ProductHelpLibraryUrl;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = ProductHelpLibraryUrl;
		}
		return text;
	}

	internal static void DeleteSiteHelpUrl(SPWeb web)
	{
		if (web.Properties.ContainsKey("HelpLibraryUrl"))
		{
			web.Properties["HelpLibraryUrl"] = string.Empty;
			web.Properties.Update();
		}
	}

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
		string propertyValue = string.Join(";#", enabledHelpCollections);
		SetWebProperty(site.RootWeb, "EnabledHelpCollections", propertyValue);
	}

	internal static string[] GetSiteEnabledHelpCollections(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		string[] result = null;
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb.Properties.ContainsKey("EnabledHelpCollections"))
		{
			string text = rootWeb.Properties["EnabledHelpCollections"];
			string[] separator = new string[1] { ";#" };
			result = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		}
		return result;
	}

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
		string propertyValue = string.Join(";#", disabledHelpCollections);
		SetWebProperty(site.RootWeb, "DisabledHelpCollections", propertyValue);
	}

	internal static string[] GetSiteDisabledHelpCollections(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		string[] result = null;
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb.Properties.ContainsKey("DisabledHelpCollections"))
		{
			string text = rootWeb.Properties["DisabledHelpCollections"];
			string[] separator = new string[1] { ";#" };
			result = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		}
		return result;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static void SetAdminHelpPreferences(SPWeb adminWeb)
	{
		List<string> list = new List<string>();
		list.Add("WSSCentralAdmin");
		string value = string.Join(";#", list.ToArray());
		if (adminWeb.Properties.ContainsKey("EnabledHelpCollections"))
		{
			adminWeb.Properties.Remove("EnabledHelpCollections");
		}
		adminWeb.Properties.Add("EnabledHelpCollections", value);
		adminWeb.Properties.Update();
	}

	internal static string ReplaceTokensInOnlineUrl(string inputUrl, string lcid, string contextKey, string products, string queryText, string version = "19")
	{
		if (string.IsNullOrEmpty(inputUrl))
		{
			throw new ArgumentNullException("inputUrl");
		}
		string text = SPHttpUtility.UrlPathDecode(inputUrl, allowHashParameter: true);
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
		return SPHttpUtility.UrlPathEncode(text, allowHashParameter: true);
	}

	internal static bool IsValidHelpLibraryUrl(Uri helpLibraryUrl)
	{
		bool result = false;
		if (!Uri.IsWellFormedUriString(helpLibraryUrl.AbsoluteUri, UriKind.Absolute))
		{
			return false;
		}
		try
		{
			using SPSite sPSite = new SPSite(SPFarm.Local, helpLibraryUrl, contextSite: true);
			if (sPSite == null)
			{
				return false;
			}
			using SPWeb sPWeb = sPSite.OpenWeb(helpLibraryUrl.AbsoluteUri);
			SPList list = sPWeb.GetList(helpLibraryUrl.AbsoluteUri);
			if (list == null)
			{
				return false;
			}
			SPContentTypeId contentTypeId = new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F");
			if (list.ContentTypes.ContainsDescendantOf(contentTypeId))
			{
				result = true;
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
		return result;
	}

	internal static uint GetOverriddenHelpLocale(uint inputLcid)
	{
		HashSet<string> hashSet = new HashSet<string>();
		string text = null;
		uint result = inputLcid;
		try
		{
			text = inputLcid.ToString(CultureInfo.InvariantCulture);
			hashSet.Add(text);
			while (true)
			{
				string text2 = null;
				SPHelpHcLocaleOverride sPHelpHcLocaleOverride = new SPHelpHcLocaleOverride(text);
				if (sPHelpHcLocaleOverride.DetermineLcidOverride())
				{
					text2 = sPHelpHcLocaleOverride.OverrideLocaleNumId;
				}
				if (string.IsNullOrEmpty(text2) || hashSet.Contains(text2))
				{
					break;
				}
				text = text2;
				hashSet.Add(text);
			}
			if (uint.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
			{
				result = result2;
			}
		}
		catch
		{
			result = inputLcid;
		}
		return result;
	}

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
				stringBuilder.Append(ORedirKeepInProtocolParam);
			}
			else if (num + 1 < url.Length)
			{
				stringBuilder.Append("&");
			}
			stringBuilder.Append(ORedirKeepInProtocolParam);
			return stringBuilder.ToString();
		}
		return url;
	}

	internal static bool IsProductHelpAsset(SPAssetKey key)
	{
		if (key == null)
		{
			return false;
		}
		using SPSite sPSite = HelpCollectionManager.GetHelpSiteCollection();
		if (sPSite == null || !sPSite.SiteId.Equals(key.SiteId))
		{
			return false;
		}
		SPWeb rootWeb = sPSite.RootWeb;
		SPList helpLibrary = HelpCollectionManager.GetHelpLibrary(rootWeb);
		SPList sPList = null;
		try
		{
			SPListItem listItem = rootWeb.GetListItem(key.HelpAssetUrl);
			if (listItem != null)
			{
				sPList = listItem.ParentList;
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
		return sPList?.ID.Equals(helpLibrary.ID) ?? false;
	}

	internal static bool IsCurrentSiteCatalogAsset(SPAssetKey key)
	{
		if (key == null)
		{
			return false;
		}
		SPSite site = SPContext.Current.Site;
		_ = key.SiteId;
		if (!key.SiteId.Equals(site.SiteId))
		{
			return false;
		}
		using SPWeb sPWeb = site.OpenWeb(key.HelpAssetUrl);
		if (sPWeb == null)
		{
			return false;
		}
		SPList sPList = null;
		try
		{
			SPListItem listItem = sPWeb.GetListItem(key.HelpAssetUrl);
			if (listItem != null)
			{
				sPList = listItem.ParentList;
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
		return sPList != null && sPList.BaseType == SPBaseType.DocumentLibrary && ((SPDocumentLibrary)sPList).IsCatalog;
	}
}
