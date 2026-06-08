using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Json;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using System.Windows.Media.Imaging;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing;

internal static class CommonUtilities
{
	internal delegate void ElevatedSiteAndWebProcessor(SPSite siteElev, SPWeb webElev, bool isNewUserToken);

	internal delegate void ElevatedSiteProcessor(SPSite siteElev);

	internal delegate void PublishedFileProcessor(SPListItem item, SPFile file, SPFileVersion publishedVersion);

	internal delegate bool IsItemOnHoldDelegate(SPListItem item);

	internal delegate object SPListItemActionDelegate(SPListItem item, object additionalData);

	internal const string IsPublishingCatalogPropertyKey = "IsPublishingCatalog";

	internal const string PublishingCatalogSettingsPropertyKey = "PublishingCatalogSettings";

	internal const string WebRelativeUrlPrefix = "~site/";

	internal const string SiteRelativeUrlPrefix = "~sitecollection/";

	internal const string WebLanguageUrlToken = "~language";

	internal const uint MaxUrlPathLength = 2047u;

	internal const int MaxFileNameLength = 128;

	internal const int MaxSubWebsWithSameBaseName = 100;

	internal const string RouteQueryKey = "route";

	internal const string RouteQueryValue = "1";

	internal const string UrlPathSeparatorString = "/";

	private const string DefaultEmailContentType = "text/plain";

	internal const string HtmlEmailContentType = "text/html";

	internal const string ListHasIPRFieldsProperty = "ecm_ListFieldsReadyForIPR";

	internal const char DefaultCharToReplaceInvalidChar = '-';

	internal const string GUIDREGEX = "([a-z0-9]{8}[-][a-z0-9]{4}[-][a-z0-9]{4}[-][a-z0-9]{4}[-][a-z0-9]{12})";

	internal const string ImageRenditionGUIDREGEX = "([a-z0-9]{8}[-][a-z0-9]{4}[-][a-z0-9]{4}[-][a-z0-9]{4}[-][a-z0-9]{12}).+rend";

	internal static string UsageEventUrlHttpContextKey = "UsageEventUrl";

	internal static string UsageEventSiteHttpContextKey = "UsageEventSite";

	internal static string UsageEventWebHttpContextKey = "UsageEventWeb";

	internal static string NewlyCreatedChannelsKey = "NewlyCreatedChannels";

	internal static string NewlyDeletedChannelsKey = "NewlyDeletedChannels";

	internal static string SiteMasterUrlPrefix = "https://sitemaster-";

	internal static readonly Guid MdsFeatureId = new Guid("87294C72-F260-42f3-A41B-981A2FFCE37A");

	internal static readonly SPBasePermissions DesignerRequiredRightsMask = (SPBasePermissions)2035745;

	private static readonly Regex IsLayoutsUrlRegex = new Regex("(^|/)_layouts/", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Guid ResourcePathKillSwitch = new Guid("26AD1F81-E90E-43F9-8192-59FA0DD26E68");

	private static readonly Guid LogAllUserNameValueKillSwitch = new Guid("9C95CC01-F3AF-4310-84B7-CCC41136117B");

	private static IsItemOnHoldDelegate commonOnHoldCallback;

	internal static char objectDelimiter = ';';

	internal static char objectPropertyDelimiter = ',';

	internal static IsItemOnHoldDelegate IsItemOnHoldCallback
	{
		get
		{
			return commonOnHoldCallback;
		}
		set
		{
			commonOnHoldCallback = value;
		}
	}

	internal static bool IsAccessibilityModeEnabled
	{
		get
		{
			HttpCookie httpCookie = HttpContext.Current.Request.Cookies["WSS_AccessibilityFeature"];
			if (httpCookie != null)
			{
				return httpCookie.Value == "true";
			}
			return false;
		}
	}

	public static Uri CurrentUri => CommonUtility.CurrentUri;

	internal static bool IsLayoutsUrl(string url)
	{
		return IsLayoutsUrlRegex.IsMatch(url);
	}

	internal static bool IsValidWelcomePageUrl(string pageUrl)
	{
		if (string.IsNullOrEmpty(pageUrl))
		{
			return false;
		}
		if (Uri.TryCreate(pageUrl, UriKind.Absolute, out var _))
		{
			return !pageUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	internal static void EnableMds(SPWeb web)
	{
		if (web.Features[MdsFeatureId] == null)
		{
			web.Features.Add(MdsFeatureId);
		}
	}

	internal static void DisableMds(SPWeb web)
	{
		if (web.Features[MdsFeatureId] != null)
		{
			web.Features.Remove(MdsFeatureId);
		}
	}

	public static bool IsMdsEnabled(SPWeb web)
	{
		return web.Features[MdsFeatureId] != null;
	}

	internal static void ConfirmNotNull(object value, string parameterName)
	{
		if (value == null)
		{
			throw new ArgumentNullException(parameterName);
		}
	}

	internal static void ConfirmNotNullOrEmpty(string value, string parameterName)
	{
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentNullException(parameterName);
		}
	}

	internal static void ConfirmNotNullOrEmpty(SPResourcePath value, string parameterName)
	{
		if (SPResourcePath.IsNullOrEmpty(value))
		{
			throw new ArgumentNullException(parameterName);
		}
	}

	internal static void ConfirmNotNullOrEmptyString(string value, string parameterName)
	{
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentException(Resources.GetString("ErrorEmptyStringValue"), parameterName);
		}
	}

	internal static void ConfirmNotCentralAdminWebApp(SPWeb web)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		ConfirmNotNull(web, "web");
		if (web.Site.WebApplication is SPAdministrationWebApplication)
		{
			ULS.SendTraceTag(913799481u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "CommonUtilities.ConfirmNotCentralAdminWebApp(): Failed trying to activate publishing sites/features on CentralAdmin Web App. WebUrl: '{0}' ", web.Url);
			throw new SPException(Resources.GetFormattedString("ErrorPublishingFeaturesDisallowedInCentralAdminWebApplication", web.Url));
		}
	}

	internal static void ConfirmNotAppWeb(SPWeb web)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		ConfirmNotNull(web, "web");
		if (web.IsAppWeb)
		{
			ULS.SendTraceTag(2204433u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "CommonUtilities.ConfirmNotAppWeb(): Failed trying to activate publishing sites/features on Application. WebUrl: '{0}' ", web.Url);
			throw new SPException(Resources.GetFormattedString("ErrorPublishingFeaturesDisallowedInAppWeb", web.Url));
		}
	}

	internal static XmlNode FindChildXmlNodeByName(XmlNode parentNode, string nodeName)
	{
		XmlNode xmlNode = parentNode.FirstChild;
		XmlNode xmlNode2 = null;
		while (xmlNode != null && xmlNode2 == null)
		{
			if (string.Compare(xmlNode.LocalName, nodeName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				xmlNode2 = xmlNode;
			}
			xmlNode = xmlNode.NextSibling;
		}
		return xmlNode2;
	}

	internal static bool GetBooleanProperty(Hashtable properties, string propertyName, bool defaultValue)
	{
		if (!properties.ContainsKey(propertyName))
		{
			return defaultValue;
		}
		bool flag = defaultValue;
		try
		{
			return Convert.ToBoolean(properties[propertyName], CultureInfo.InvariantCulture);
		}
		catch (InvalidCastException)
		{
			return defaultValue;
		}
	}

	internal static int GetIntProperty(Hashtable properties, string propName, int defaultValue)
	{
		if (!properties.ContainsKey(propName))
		{
			return defaultValue;
		}
		int num = defaultValue;
		try
		{
			return Convert.ToInt32(properties[propName], CultureInfo.InvariantCulture);
		}
		catch (InvalidCastException)
		{
			return defaultValue;
		}
	}

	internal static long GetLongProperty(Hashtable properties, string propName, long defaultValue)
	{
		if (!properties.ContainsKey(propName))
		{
			return defaultValue;
		}
		long num = defaultValue;
		try
		{
			return Convert.ToInt64(properties[propName], CultureInfo.InvariantCulture);
		}
		catch (InvalidCastException)
		{
			return defaultValue;
		}
	}

	internal static string GetStringProperty(Hashtable properties, string propName, string defaultValue)
	{
		if (!properties.ContainsKey(propName))
		{
			return defaultValue;
		}
		return properties[propName].ToString();
	}

	internal static Guid GetGuidProperty(Hashtable properties, string propName, Guid defaultValue)
	{
		if (!properties.ContainsKey(propName))
		{
			return defaultValue;
		}
		string text = properties[propName].ToString();
		if (string.IsNullOrEmpty(text))
		{
			return defaultValue;
		}
		Guid guid = defaultValue;
		try
		{
			return new Guid(text);
		}
		catch (FormatException)
		{
			return defaultValue;
		}
	}

	internal static bool GetBoolIprProperty(SPList list, string propName)
	{
		return GetBoolIprPropertyCore(list, propName) == true;
	}

	internal static bool? GetBoolIprPropertyCore(SPList list, string propName)
	{
		bool? result = null;
		if (list != null && list.RootFolder != null && list.RootFolder.Properties != null)
		{
			Hashtable properties = list.RootFolder.Properties;
			object obj = properties[propName];
			if (obj != null)
			{
				result = obj.ToString().Equals(bool.TrueString, StringComparison.OrdinalIgnoreCase);
			}
		}
		return result;
	}

	internal static DateTime GetDateTimeProperty(SPListItem item, string propertyName, DateTime defaultValue)
	{
		DateTime result = defaultValue;
		object obj = item.Properties[propertyName];
		if (obj != null)
		{
			result = (DateTime.TryParse(obj.ToString(), out result) ? result : defaultValue);
		}
		return result;
	}

	internal static int GetIntProperty(SPListItem item, string propertyName, int defaultValue)
	{
		int result = defaultValue;
		object obj = item.Properties[propertyName];
		if (obj != null)
		{
			result = (int.TryParse(obj.ToString(), out result) ? result : defaultValue);
		}
		return result;
	}

	internal static void SetIntProperty(SPListItem item, string propertyName, int value)
	{
		object obj = item.Properties[propertyName];
		if (!item.Properties.ContainsKey(propertyName) || obj == null || !int.TryParse(obj.ToString(), out var result) || result != value)
		{
			item.Properties[propertyName] = value;
		}
	}

	internal static void SetBooleanProperty(Hashtable properties, string propName, bool newValue)
	{
		properties[propName] = newValue.ToString();
	}

	internal static void SetIntProperty(Hashtable properties, string propName, int newValue)
	{
		properties[propName] = newValue;
	}

	internal static void SetLongProperty(Hashtable properties, string propName, long newValue)
	{
		properties[propName] = newValue.ToString(CultureInfo.InvariantCulture);
	}

	internal static void SetStringProperty(Hashtable properties, string propName, string newValue)
	{
		properties[propName] = newValue;
	}

	internal static void SetGuidProperty(Hashtable properties, string propName, Guid newValue)
	{
		properties[propName] = newValue.ToString();
	}

	internal static SPDocumentLibrary GetDocLibByUrl(SPWeb web, string webRelativeUrl)
	{
		//IL_001d: Expected O, but got Unknown
		SPList val = null;
		string text = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, webRelativeUrl);
		try
		{
			val = web.GetList(text);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(913799521u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "CommonUtilities.GetDocLibByUrl(): Retrieving specified doclib threw exception: {0}", ((object)ex2).ToString());
		}
		catch (ArgumentException ex3)
		{
			ULS.SendTraceTag(1920039022u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "CommonUtilities.GetDocLibByUrl(): Retrieving doclib {0} threw argument exception: {1}", webRelativeUrl, ex3.ToString());
		}
		catch (FileNotFoundException ex4)
		{
			ULS.SendTraceTag(2183939u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "CommonUtilities.GetDocLibByUrl(): Retrieving doclib {0} threw exception: {1}", webRelativeUrl, ex4.ToString());
		}
		return (SPDocumentLibrary)(object)((val is SPDocumentLibrary) ? val : null);
	}

	internal static bool GetFileNameWithOutExtension(string fileNameWithExtension, IEnumerable<string> validExtensions, out string fileNameWithoutExtension)
	{
		fileNameWithoutExtension = fileNameWithExtension;
		int num = fileNameWithExtension.LastIndexOf(".", StringComparison.Ordinal);
		if (num >= 0)
		{
			string strA = fileNameWithExtension.Substring(num, checked(fileNameWithExtension.Length - num));
			foreach (string validExtension in validExtensions)
			{
				if (string.Compare(strA, validExtension, StringComparison.OrdinalIgnoreCase) == 0)
				{
					fileNameWithoutExtension = fileNameWithExtension.Substring(0, num);
					return true;
				}
			}
		}
		return false;
	}

	internal static bool GetFileNameWithOutExtension(string fileNameWithExtension, string validExtension, out string fileNameWithoutExtension)
	{
		return GetFileNameWithOutExtension(fileNameWithExtension, new string[1] { validExtension }, out fileNameWithoutExtension);
	}

	internal static string GetFileNameWithOutExtension(string fileNameWithExtension)
	{
		if (string.IsNullOrEmpty(fileNameWithExtension))
		{
			return fileNameWithExtension;
		}
		int num = fileNameWithExtension.LastIndexOf('.');
		if (num >= 0)
		{
			return fileNameWithExtension.Substring(0, num);
		}
		return fileNameWithExtension;
	}

	internal static string ConvertToAbsoluteUrl(string siteCollectionRelativeUrl, SPSite site, bool unescape = true)
	{
		string text = null;
		string url = site.Url;
		url = EnsureEndsWithPathSeparator(url);
		Uri baseUri = new Uri(url);
		Uri uri = new Uri(baseUri, siteCollectionRelativeUrl);
		if (uri.IsAbsoluteUri)
		{
			text = uri.AbsoluteUri;
			if (unescape)
			{
				text = Uri.UnescapeDataString(text);
			}
		}
		return text;
	}

	internal static string ConvertToAbsoluteUrl(string siteCollectionRelativeUrl, string siteUrl)
	{
		string result = null;
		siteUrl = EnsureEndsWithPathSeparator(siteUrl);
		Uri baseUri = new Uri(siteUrl);
		Uri uri = new Uri(baseUri, siteCollectionRelativeUrl);
		if (uri.IsAbsoluteUri)
		{
			result = uri.AbsoluteUri;
			result = Uri.UnescapeDataString(result);
		}
		return result;
	}

	internal static string EnsureEndsWithPathSeparator(string url)
	{
		ConfirmNotNull(url, "url");
		if (url.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			return url;
		}
		return url + "/";
	}

	internal static string ConcatFileSystemPaths(string firstPart, string secondPart)
	{
		return ConcatUrlsOrFileSystemPaths(firstPart, secondPart, Path.DirectorySeparatorChar.ToString());
	}

	internal static string ConcatUrls(params string[] parts)
	{
		if (parts == null || parts.Length == 0)
		{
			return string.Empty;
		}
		string text = parts[0];
		for (int i = 1; i < parts.Length; i = checked(i + 1))
		{
			text = ConcatUrlsOrFileSystemPaths(text, parts[i], "/");
		}
		return text;
	}

	internal static string ConcatUrls(string firstPart, string secondPart)
	{
		return ConcatUrlsOrFileSystemPaths(firstPart, secondPart, "/");
	}

	private static string ConcatUrlsOrFileSystemPaths(string firstPart, string secondPart, string separatorString)
	{
		if (firstPart.EndsWith(separatorString, StringComparison.OrdinalIgnoreCase))
		{
			if (secondPart.StartsWith(separatorString, StringComparison.OrdinalIgnoreCase))
			{
				firstPart = firstPart.TrimEnd(separatorString.ToCharArray());
			}
			return firstPart + secondPart;
		}
		if (secondPart.StartsWith(separatorString, StringComparison.OrdinalIgnoreCase))
		{
			return firstPart + secondPart;
		}
		return firstPart + separatorString + secondPart;
	}

	internal static string GetSiteRelativeUrlByTrimmingSiteToken(string url)
	{
		string text = ConcatUrls("~sitecollection/", string.Empty);
		if (url != null && url.StartsWith(text, StringComparison.OrdinalIgnoreCase))
		{
			url = url.Substring(text.Length);
		}
		return url;
	}

	internal static bool AreRelativeUrlsEqual(string firstPart, string secondPart)
	{
		if (!firstPart.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			firstPart = "/" + firstPart;
		}
		if (!secondPart.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			secondPart = "/" + secondPart;
		}
		return firstPart.ToUpperInvariant() == secondPart.ToUpperInvariant();
	}

	internal static string ReplaceFileNameInUrl(string oldUrl, string newFileName)
	{
		if (!oldUrl.Contains("/"))
		{
			return newFileName;
		}
		return ConcatUrls(oldUrl.Substring(0, checked(oldUrl.LastIndexOf('/') + 1)), newFileName);
	}

	internal static string RemoveListNameFromItemUrl(string itemUrl)
	{
		string result = itemUrl;
		if (itemUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1422164u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "RemoveListNameFromItemUrl called with a server-relative URL {0}", itemUrl);
			itemUrl = itemUrl.Substring(1);
		}
		if (itemUrl.Contains("/"))
		{
			result = itemUrl.Substring(itemUrl.IndexOf('/'));
		}
		else
		{
			ULS.SendTraceTag(1422165u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "RemoveListNameFromItemUrl: can't find separator for list on url {0}", itemUrl);
		}
		return result;
	}

	internal static string GetUrlLink(string siteUrl, string urlAltText)
	{
		return string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\" alt=\"{1}\">{2}</a>", new object[3]
		{
			SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(siteUrl)),
			HttpEncodingUtility.HtmlAttributeEncode(urlAltText),
			SPHttpUtility.HtmlEncode(siteUrl)
		});
	}

	internal static string GetUrlDisplayLink(string siteUrl, string displayText)
	{
		return string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">{1}</a>", new object[2]
		{
			SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(siteUrl)),
			SPHttpUtility.HtmlEncode(displayText)
		});
	}

	[PoundPercentUnsafe(Message = "Use GetUniqueFileName(SPWeb, SPResourcePath, string, string, bool, bool) instead", ID = "21EEBA2C-E56D-475F-A7A6-DC5D17E3D18D")]
	internal static string GetUniqueFileName(SPWeb parentWeb, string targetFolderUrl, string baseNameNoExtension, string extension, bool removeInvalidUrlChars)
	{
		return GetUniqueFileName(parentWeb, SPResourcePath.FromLegacyUrl(targetFolderUrl), baseNameNoExtension, extension, removeInvalidUrlChars, allowPoundPercent: false).DecodedUrl;
	}

	internal static SPResourcePath GetUniqueFileName(SPWeb parentWeb, SPResourcePath targetFolderPath, string baseNameNoExtension, string extension, bool removeInvalidUrlChars, bool allowPoundPercent)
	{
		if (baseNameNoExtension.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
		{
			baseNameNoExtension = baseNameNoExtension.Remove(checked(baseNameNoExtension.Length - extension.Length));
		}
		if (removeInvalidUrlChars)
		{
			baseNameNoExtension = ConvertToValidUrlFileName(baseNameNoExtension, '-', allowPoundPercent);
		}
		if (baseNameNoExtension.Length > PublishingPage.MaximumPageNameLength)
		{
			baseNameNoExtension = baseNameNoExtension.Substring(0, PublishingPage.MaximumPageNameLength);
		}
		SPResourcePath val = SPResourcePath.FromLegacyUrl(baseNameNoExtension + extension);
		while (DoesFileExistInDocLibFolder(parentWeb, val, targetFolderPath))
		{
			if (baseNameNoExtension.Length > PublishingPage.MaximumPageNameTokenLength)
			{
				baseNameNoExtension = baseNameNoExtension.Substring(0, PublishingPage.MaximumPageNameTokenLength);
			}
			DateTime dateTime = GetContextRegionalSettings(parentWeb).TimeZone.UTCToLocalTime(DateTime.UtcNow);
			val = SPResourcePath.FromLegacyUrl(baseNameNoExtension + dateTime.ToString("MMdd-", CultureInfo.InvariantCulture) + (dateTime.Ticks % 9999).ToString(CultureInfo.InvariantCulture) + extension);
		}
		return val;
	}

	internal static string GetFolderNameForUser(SPUser user)
	{
		string text = null;
		string domainName = null;
		string userName = null;
		string windowsUsername = GetWindowsUsername(user);
		SplitDomainUserNames(windowsUsername, out domainName, out userName);
		if (!string.IsNullOrEmpty(userName))
		{
			text = (string.IsNullOrEmpty(domainName) ? userName : (domainName + "_" + userName));
		}
		text = text?.Replace('.', '_');
		if (text == null || text.Length > 128 || !SPUrlUtility.IsLegalFileName(text, false, false))
		{
			text = ((SPMember)user).ID.ToString("D", CultureInfo.InvariantCulture);
		}
		return text;
	}

	private static string GetWindowsUsername(SPUser user)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		string result = null;
		string loginName = ((SPPrincipal)user).LoginName;
		if (SPClaimProviderManager.IsEncodedClaim(loginName))
		{
			SPClaim val = SPClaimProviderManager.Local.DecodeClaim(loginName);
			SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(val.OriginalIssuer);
			result = (((int)issuerType != 119) ? val.Value : EnsureWindowsLegacyAndClaimsEquivalence(loginName));
		}
		else
		{
			int num = loginName.IndexOf('\\');
			if (num >= 0)
			{
				result = loginName;
			}
			num = loginName.IndexOf('@');
			checked
			{
				if (num >= 0)
				{
					result = loginName.Substring(num + 1) + "\\" + loginName.Substring(0, num);
				}
				num = loginName.IndexOf(':');
				if (num >= 0)
				{
					result = loginName.Substring(0, num) + "\\" + loginName.Substring(num + 1);
				}
			}
		}
		return result;
	}

	private static string EnsureWindowsLegacyAndClaimsEquivalence(string accountName)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		if (SPClaimProviderManager.IsEncodedClaim(accountName))
		{
			SPClaim val = SPClaimProviderManager.Local.DecodeClaim(accountName);
			SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(val.OriginalIssuer);
			if ((int)issuerType == 119)
			{
				try
				{
					NTAccount nTAccountFromClaim = SPActiveDirectoryClaimProvider.GetNTAccountFromClaim(val);
					if (nTAccountFromClaim != null)
					{
						return nTAccountFromClaim.Value;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2367708u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "CommonUtilities.EnsureWindowsLegacyAndClaimsEquivalence: Could not get NTAccount for Windows Claim (Account: {0}, Exception: {1})", accountName, ex);
					if (IsFatalException(ex))
					{
						throw;
					}
				}
			}
		}
		return accountName;
	}

	[PoundPercentUnsafe(Message = "Use DoesFileExistInDocLibFolder(SPWeb, SPResourcePath, SPResourcePath) instead", ID = "D5CD8D09-62FC-44A0-8034-C6F0F1E9EA4C")]
	internal static bool DoesFileExistInDocLibFolder(SPWeb parentWeb, string fileName, string folderUrl)
	{
		return DoesFileExistInDocLibFolder(parentWeb, SPResourcePath.FromLegacyUrl(fileName), SPResourcePath.FromLegacyUrl(folderUrl));
	}

	internal static bool DoesFileExistInDocLibFolder(SPWeb parentWeb, SPResourcePath fileName, SPResourcePath folderPath)
	{
		try
		{
			SPFile file;
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/15/2016", "CommonUtilitiesResourcePath"))
			{
				SPResourcePath val = SPUrlUtility.CombineUrl(folderPath, fileName);
				file = parentWeb.GetFile(val);
			}
			else
			{
				string text = ConcatUrls(SPResourcePath.ToDecodedUrl(folderPath), SPResourcePath.ToDecodedUrl(fileName));
				file = parentWeb.GetFile(text);
			}
			return file.Exists;
		}
		catch (SPException)
		{
		}
		catch (FileNotFoundException)
		{
		}
		catch (ArgumentException)
		{
		}
		return false;
	}

	[PoundPercentUnsafe(Message = "SPFile GetFileFromUrl(SPResourcePath, SPSite) instead", ID = "5b6bc016-2f89-472c-b3f4-478eb50123c2")]
	internal static SPFile GetFileFromUrl(string url, SPSite site)
	{
		return GetFileFromUrl(SPResourcePath.FromLegacyUrl(url), site);
	}

	internal static SPFile GetFileFromUrl(SPResourcePath url, SPSite site)
	{
		SPWeb val = site.OpenWeb();
		SPFile fileFromUrl;
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/15/2016", "CommonUtilitiesResourcePath"))
		{
			SPResourcePath url2 = SPResourcePath.FromDecodedUrl(ConvertToAbsoluteUrl(url.DecodedUrl, site));
			fileFromUrl = GetFileFromUrl(url2, val);
		}
		else
		{
			string url3 = ConvertToAbsoluteUrl(url.DecodedUrl, site);
			fileFromUrl = GetFileFromUrl(url3, val);
		}
		if (fileFromUrl == null && val != null)
		{
			val.Close();
		}
		return fileFromUrl;
	}

	[PoundPercentUnsafe(Message = "SPFile GetFileFromUrl(SPResourcePath url, SPWeb web) instead", ID = "5b6bc016-2f89-472c-b3f4-478eb50123c2")]
	internal static SPFile GetFileFromUrl(string url, SPWeb web)
	{
		return GetFileFromUrl(SPResourcePath.FromLegacyUrl(url), web);
	}

	internal static SPFile GetFileFromUrl(SPResourcePath url, SPWeb web)
	{
		//IL_0052: Expected O, but got Unknown
		ConfirmNotNullOrEmpty(url, "url");
		ConfirmNotNull(web, "web");
		SPFile val = null;
		try
		{
			object obj = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/15/2016", "CommonUtilitiesResourcePath")) ? web.GetFileOrFolderObject(url.DecodedUrl) : web.GetFileOrFolderObject(url));
			return (SPFile)((obj is SPFile) ? obj : null);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(20284129u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "GetFileFromUrl: SPException when attempting get file Url {0} {1} {2}", url, ((Exception)(object)ex2).Message, ((Exception)(object)ex2).StackTrace);
			throw;
		}
		catch (FileNotFoundException ex3)
		{
			ULS.SendTraceTag(20284130u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "GetFileFromUrl: FileNotFoundException when attempting get file Url {0} {1} {2}", url, ex3.Message, ex3.StackTrace);
			throw;
		}
		catch (ArgumentException ex4)
		{
			ULS.SendTraceTag(20284131u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "GetFileFromUrl: ArgumentException when attempting get file Url {0} {1} {2}", url, ex4.Message, ex4.StackTrace);
			throw;
		}
		catch (PathTooLongException ex5)
		{
			ULS.SendTraceTag(20284160u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "GetFileFromUrl: PathTooLongException when attempting get file Url {0} {1} {2}", url, ex5.Message, ex5.StackTrace);
			throw;
		}
	}

	[PoundPercentUnsafe(Message = "Use TryGetFileFromUrl(SPResourcePath, SPWeb) instead", ID = "0AE2BB42-276D-43D3-AC83-A51C54B04C26")]
	internal static SPFile TryGetFileFromUrl(string url, SPWeb web)
	{
		return TryGetFileFromUrl(SPResourcePath.FromLegacyUrl(url), web);
	}

	internal static SPFile TryGetFileFromUrl(SPResourcePath url, SPWeb web)
	{
		//IL_004c: Expected O, but got Unknown
		if (SPResourcePath.IsNullOrEmpty(url) || web == null)
		{
			return null;
		}
		SPFile val = null;
		try
		{
			val = GetFileFromUrl(url, web);
			if (!val.Exists)
			{
				ULS.SendTraceTag(930036074u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetFileFromUrl: File did not exist when attempting get file Url {0} ", url);
				val = null;
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(930036075u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetFileFromUrl: SPException when attempting get file Url {0} {1} {2}", url, ((Exception)(object)ex2).Message, ((Exception)(object)ex2).StackTrace);
		}
		catch (FileNotFoundException ex3)
		{
			ULS.SendTraceTag(930036076u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetFileFromUrl: FileNotFoundException when attempting get file Url {0} {1} {2}", url, ex3.Message, ex3.StackTrace);
		}
		catch (ArgumentException ex4)
		{
			ULS.SendTraceTag(930036077u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetFileFromUrl: ArgumentException when attempting get file Url {0} {1} {2}", url, ex4.Message, ex4.StackTrace);
		}
		catch (PathTooLongException ex5)
		{
			ULS.SendTraceTag(930036078u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetFileFromUrl: PathTooLongException when attempting get file Url {0} {1} {2}", url, ex5.Message, ex5.StackTrace);
		}
		return val;
	}

	[PoundPercentUnsafe(Message = "Use SPListItem TryGetItemFromUrl(SPWeb, SPResourcePath, string[]) instead", ID = "a0de6361-99ed-49c5-a3c6-3d7761bdfda9")]
	internal static SPListItem TryGetItemFromUrl(SPWeb web, string serverRelUrl, string[] fields)
	{
		return TryGetItemFromUrl(web, SPResourcePath.FromLegacyUrl(serverRelUrl), fields);
	}

	internal static SPListItem TryGetItemFromUrl(SPWeb web, SPResourcePath path, string[] fields)
	{
		//IL_0085: Expected O, but got Unknown
		ConfirmNotNullOrEmpty(path, "path");
		ConfirmNotNull(web, "web");
		SPListItem result = null;
		try
		{
			result = ((fields != null && fields.Length > 0) ? ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/15/2016", "CommonUtilitiesResourcePath")) ? web.GetListItemFields(path.DecodedUrl, fields) : web.GetListItemFields(path, fields)) : ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/15/2016", "CommonUtilitiesResourcePath")) ? web.GetListItem(path.DecodedUrl) : web.GetListItem(path)));
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(20506083u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetItemFromUrl: SPException when attempting get item Url {0} {1} {2}", path, ((Exception)(object)ex2).Message, ((Exception)(object)ex2).StackTrace);
		}
		catch (FileNotFoundException ex3)
		{
			ULS.SendTraceTag(20506112u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetItemFromUrl: FileNotFoundException when attempting get item Url {0} {1} {2}", path, ex3.Message, ex3.StackTrace);
		}
		catch (ArgumentException ex4)
		{
			ULS.SendTraceTag(20506113u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetItemFromUrl: ArgumentException when attempting get item Url {0} {1} {2}", path, ex4.Message, ex4.StackTrace);
		}
		catch (PathTooLongException ex5)
		{
			ULS.SendTraceTag(20506114u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetItemFromUrl: PathTooLongException when attempting get item Url {0}: {1} {2}", path, ex5.Message, ex5.StackTrace);
		}
		return result;
	}

	[PoundPercentUnsafe(Message = "This method does not support %#, and there is no alternate implementation provided at this time.", ID = "E4C8699F-395C-41A5-9EEC-478108ADD6C8")]
	internal static ObjectSerializer GetObjectSerializerFromUrlSwallowExceptions(string url, SPWeb web)
	{
		//IL_0061: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
		ObjectSerializer result = null;
		object obj = null;
		if (string.IsNullOrEmpty(url) || web == null)
		{
			return null;
		}
		try
		{
			obj = web.GetObject(url);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(913799531u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "GetObjectSerializerFromUrlSwallowEx: ArgumentException when attempting get object from Url {0} {1} {2}", url, ex.Message, ex.StackTrace);
			return null;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(913799532u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "GetObjectSerializerFromUrlSwallowEx: SPException when attempting get object from Url {0} {1} {2}", url, ((Exception)(object)ex3).Message, ((Exception)(object)ex3).StackTrace);
			return null;
		}
		if (obj.GetType().Name.Equals(typeof(SPFile).Name))
		{
			SPFile val = (SPFile)obj;
			if (val != null)
			{
				result = ObjectSerializer.GetObjectSerializer(val);
			}
		}
		else if (obj.GetType().Name.Equals(typeof(SPListItem).Name))
		{
			SPListItem val2 = (SPListItem)obj;
			if (val2 != null)
			{
				result = ObjectSerializer.GetObjectSerializer(val2);
			}
		}
		else if (obj.GetType().Name.Equals(typeof(SPFolder).Name))
		{
			SPFolder val3 = (SPFolder)obj;
			if (val3 != null && val3.Exists)
			{
				result = ObjectSerializer.GetObjectSerializer(val3);
			}
		}
		return result;
	}

	internal static bool TryGetListByUrl(SPWeb web, string listUrlName, out SPList list)
	{
		//IL_009d: Expected O, but got Unknown
		ConfirmNotNull(web, "web");
		ConfirmNotNullOrEmptyString(listUrlName, "listUrlName");
		bool result = false;
		try
		{
			list = Store.GetListByUrl(web, listUrlName);
			if (list != null)
			{
				result = true;
			}
			else
			{
				ULS.SendTraceTag(1702130744u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "TryGetListByUrl: Received null instead of exception or a valid list object when trying to get list with url '{0}' from web {1}", listUrlName, web.Url);
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(930036079u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetListByUrl: ArgumentException when attempting get list from Url {0} {1} {2}", listUrlName, ex.Message, ex.StackTrace);
			list = null;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(930036080u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetListByUrl: SPException when attempting get list from Url {0} {1} {2}", listUrlName, ((Exception)(object)ex3).Message, ((Exception)(object)ex3).StackTrace);
			list = null;
		}
		catch (FileNotFoundException ex4)
		{
			ULS.SendTraceTag(930036081u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetListByUrl: FileNotFoundException when attempting get list from Url {0} {1} {2}", listUrlName, ex4.Message, ex4.StackTrace);
			list = null;
		}
		return result;
	}

	[PoundPercentUnsafe(Message = "Use TryGetListByServerRelativeUrl(SPWeb, SPResourcePath, out SPList) instead.", ID = "15009C5D-3537-44AB-9219-E4573AFF9952")]
	internal static bool TryGetListByServerRelativeUrl(SPWeb web, string serverRelativeUrl, out SPList list)
	{
		return TryGetListByServerRelativeUrl(web, SPResourcePath.FromLegacyUrl(serverRelativeUrl), out list);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "9ce3745c-a049-4e2f-86ca-14ed4cfedc03" })]
	internal static bool TryGetListByServerRelativeUrl(SPWeb web, SPResourcePath serverRelativeUrl, out SPList list)
	{
		//IL_007f: Expected O, but got Unknown
		list = null;
		if (web == null || SPResourcePath.IsNullOrEmpty(serverRelativeUrl))
		{
			return false;
		}
		try
		{
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/15/2016", "CommonUtilitiesResourcePath"))
			{
				list = web.GetList(serverRelativeUrl);
			}
			else
			{
				list = web.GetList(serverRelativeUrl.DecodedUrl);
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(73887u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetListByServerRelativeUrl: ArgumentException when attempting get list from Url {0} {1} {2}", serverRelativeUrl, ex.Message, ex.StackTrace);
			list = null;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(73888u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetListByServerRelativeUrl: SPException when attempting get list from Url {0} {1} {2}", serverRelativeUrl, ((Exception)(object)ex3).Message, ((Exception)(object)ex3).StackTrace);
			list = null;
		}
		catch (FileNotFoundException ex4)
		{
			ULS.SendTraceTag(73889u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetListByServerRelativeUrl: FileNotFoundException when attempting get list from Url {0} {1} {2}", serverRelativeUrl, ex4.Message, ex4.StackTrace);
			list = null;
		}
		return list != null;
	}

	internal static bool TryGetListByInternalID(SPWeb web, Guid listID, out SPList list)
	{
		return TryGetListByID(web, listID, attemptCleanup: true, out list);
	}

	internal static bool TryGetListByID(SPWeb web, Guid listID, bool attemptCleanup, out SPList list)
	{
		//IL_0084: Expected O, but got Unknown
		ConfirmNotNull(web, "web");
		ConfirmNotNull(listID, "listID");
		bool result = false;
		try
		{
			list = GetListByID(web, listID, attemptCleanup);
			result = list != null;
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(947156021u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetListByInternalID: ArgumentException when attempting get list from Url {0} {1} {2}", listID.ToString(), ex.Message, ex.StackTrace);
			list = null;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(947156022u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetListByInternalID: SPException when attempting get list from Url {0} {1} {2}", listID.ToString(), ((Exception)(object)ex3).Message, ((Exception)(object)ex3).StackTrace);
			list = null;
		}
		catch (FileNotFoundException ex4)
		{
			ULS.SendTraceTag(947156023u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TryGetListByInternalID: FileNotFoundException when attempting get list from Url {0} {1} {2}", listID.ToString(), ex4.Message, ex4.StackTrace);
			list = null;
		}
		return result;
	}

	internal static string GetUrlKeyValue(string url, string keyName)
	{
		int num = 0;
		int num2 = 0;
		if (url == null)
		{
			return null;
		}
		int num3 = url.IndexOf("&" + keyName + "=", StringComparison.OrdinalIgnoreCase);
		if (num3 < 0)
		{
			num3 = url.IndexOf("?" + keyName + "=", StringComparison.OrdinalIgnoreCase);
		}
		if (num3 < 0)
		{
			return null;
		}
		checked
		{
			num2 = url.IndexOf("&", num3 + 1, StringComparison.OrdinalIgnoreCase);
			if (num2 < 0)
			{
				num2 = url.Length;
			}
			num = num3 + keyName.Length + 2;
			return url.Substring(num, num2 - num);
		}
	}

	internal static string GetStringProperty(SPItem item, string propertyName)
	{
		string text = item[propertyName] as string;
		if (text == null)
		{
			text = "";
		}
		return text;
	}

	internal static string GetUrlFieldValue(SPListItem item, Guid fieldId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		string result = string.Empty;
		string textFieldValue = GetTextFieldValue(item, fieldId);
		if (!string.IsNullOrEmpty(textFieldValue))
		{
			SPFieldUrlValue val = new SPFieldUrlValue(textFieldValue);
			if (val != null)
			{
				result = val.Url;
			}
		}
		return result;
	}

	internal static string GetUrlFieldDescriptionValue(SPListItem item, Guid fieldId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		string result = string.Empty;
		string textFieldValue = GetTextFieldValue(item, fieldId);
		if (!string.IsNullOrEmpty(textFieldValue))
		{
			SPFieldUrlValue val = new SPFieldUrlValue(textFieldValue);
			if (val != null)
			{
				result = val.Description;
			}
		}
		return result;
	}

	internal static void SetUrlFieldValue(SPListItem item, Guid fieldId, string value)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		if (!string.IsNullOrEmpty(value))
		{
			item[fieldId] = (object)new SPFieldUrlValue(SPHttpUtility.UrlPathEncode(SPHttpUtility.UrlPathDecode(value, true), true));
		}
		else
		{
			item[fieldId] = null;
		}
	}

	internal static string GetUrlProperty(SPItem item, string propertyName)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		string result = string.Empty;
		string stringProperty = GetStringProperty(item, propertyName);
		if (!string.IsNullOrEmpty(stringProperty))
		{
			SPFieldUrlValue val = new SPFieldUrlValue(stringProperty);
			if (val != null)
			{
				result = val.Url;
			}
		}
		return result;
	}

	internal static void RunWithElevatedSite(SPSite siteNonElev, bool allowUnsafeUpdates, ElevatedSiteProcessor callWithElevatedSite)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected O, but got Unknown
			if (siteNonElev.UserToken != SPUserToken.SystemAccount)
			{
				SPSite val = new SPSite(siteNonElev.ID, siteNonElev.Zone, SPUserToken.SystemAccount);
				try
				{
					val.AllowUnsafeUpdates = allowUnsafeUpdates;
					callWithElevatedSite(val);
					return;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			bool allowUnsafeUpdates2 = false;
			try
			{
				allowUnsafeUpdates2 = siteNonElev.AllowUnsafeUpdates;
				siteNonElev.AllowUnsafeUpdates = allowUnsafeUpdates;
				callWithElevatedSite(siteNonElev);
			}
			finally
			{
				siteNonElev.AllowUnsafeUpdates = allowUnsafeUpdates2;
			}
		});
	}

	internal static void RunElevatedIfNecessary(SPSite siteNonElev, SPWeb webNonElev, Action<bool> callElevated)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (webNonElev == null)
		{
			throw new ArgumentNullException("webNonElev");
		}
		if (webNonElev.CurrentUser == null || webNonElev.CurrentUser.UserToken != SPUserToken.SystemAccount || siteNonElev.HasAppPrincipalContext)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					callElevated(obj: true);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		else
		{
			callElevated(obj: false);
		}
	}

	internal static void RunWithElevatedSiteAndWebEx(SPSite siteNonElev, SPWeb webNonElev, bool allowUnsafeUpdates, bool isImpersonationStateCheckBypassed, ElevatedSiteAndWebProcessor callWithElevatedSiteAndWeb)
	{
		RunElevatedIfNecessary(siteNonElev, webNonElev, delegate(bool elevated)
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			if (elevated)
			{
				SPSite val = new SPSite(siteNonElev.ID, siteNonElev.Zone, SPUserToken.SystemAccount);
				try
				{
					_ = isImpersonationStateCheckBypassed;
					val.AllowUnsafeUpdates = allowUnsafeUpdates;
					SPWeb val2 = val.OpenWeb(webNonElev.ID);
					try
					{
						val2.AllowUnsafeUpdates = allowUnsafeUpdates;
						callWithElevatedSiteAndWeb(val, val2, isNewUserToken: true);
						return;
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			if (allowUnsafeUpdates)
			{
				CmsSecurityUtilities.RunWithAllowUnsafeUpdates(webNonElev, delegate
				{
					callWithElevatedSiteAndWeb(siteNonElev, webNonElev, isNewUserToken: false);
				});
			}
			else
			{
				callWithElevatedSiteAndWeb(siteNonElev, webNonElev, isNewUserToken: false);
			}
		});
	}

	[PoundPercentUnsafe(Message = "Use GetPublishedFile(SPWeb, ULSCat, SPResourcePath, out SPFile, out SPListItem) instead", ID = "F007EE11-CE71-423D-99C7-1B73F1BF8FC9")]
	internal static void GetPublishedFile(SPWeb web, ULSCat ulsCategory, string fileUrl, out SPFile file, out SPListItem item)
	{
		GetPublishedFile(web, ulsCategory, SPResourcePath.FromLegacyUrl(fileUrl), out file, out item);
	}

	internal static void GetPublishedFile(SPWeb web, ULSCat ulsCategory, SPResourcePath fileUrl, out SPFile file, out SPListItem item)
	{
		item = null;
		file = GetCurrentFileVersionFromUrl(fileUrl, web);
		if (file != null)
		{
			item = file.Item;
			file = GetPublishedFileVersion(web, file);
		}
		else
		{
			ULS.SendTraceTag(2434819u, ulsCategory, ULSTraceLevel.High, "GetPublishedFile : Unable to get file for URL {0} .  Requested object is not an SPListItem.", fileUrl);
		}
	}

	private static SPFile GetPublishedFileVersion(SPWeb web, SPFile file)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		SPFile val = null;
		SPResourcePath serverRelativePath = file.ServerRelativePath;
		if ((int)file.Level != 1)
		{
			ICacheManager manager = CacheManagerFactory.GetManager(web.Site);
			SPSite val2 = null;
			try
			{
				val2 = manager.ObjectFactory.SuperReaderSite;
				SPWeb val3 = val2.OpenWeb(web.ID);
				try
				{
					val = GetCurrentFileVersionFromUrl(serverRelativePath, val3);
					if (val == null)
					{
						ULS.SendTraceTag(2434820u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "GetPublishedFile : Unable to get published version of file for URL {0}. The file may not have a published version", serverRelativePath);
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				if (val2 != null)
				{
					CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val2);
				}
			}
		}
		else
		{
			val = file;
		}
		return val;
	}

	private static SPFile GetCurrentFileVersionFromUrl(SPResourcePath url, SPWeb web)
	{
		//IL_005e: Expected O, but got Unknown
		ConfirmNotNullOrEmpty(url, "url");
		ConfirmNotNull(web, "web");
		SPFile result = null;
		SPListItem val = null;
		try
		{
			object obj = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/15/2016", "CommonUtilitiesResourcePath")) ? web.GetListItem(url.DecodedUrl) : web.GetListItem(url));
			val = (SPListItem)((obj is SPListItem) ? obj : null);
			if (val != null)
			{
				result = val.File;
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2434821u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "GetCurrentFileVersionFromUrl: SPException when attempting get file Url {0} {1} {2}", url, ((Exception)(object)ex2).Message, ((Exception)(object)ex2).StackTrace);
			throw;
		}
		catch (FileNotFoundException ex3)
		{
			ULS.SendTraceTag(2434822u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "GetCurrentFileVersionFromUrl: FileNotFoundException when attempting get file Url {0} {1} {2}", url, ex3.Message, ex3.StackTrace);
			throw;
		}
		catch (ArgumentException ex4)
		{
			ULS.SendTraceTag(2434823u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "GetCurrentFileVersionFromUrl: ArgumentException when attempting get file Url {0} {1} {2}", url, ex4.Message, ex4.StackTrace);
			throw;
		}
		catch (PathTooLongException ex5)
		{
			ULS.SendTraceTag(2434824u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "GetCurrentFileVersionFromUrl: PathTooLongException when attempting get file Url {0} {1} {2}", url, ex5.Message, ex5.StackTrace);
			throw;
		}
		return result;
	}

	internal static SPUserToken GetAnonymousUserToken(SPSite site)
	{
		string userName = string.Empty;
		SPUserToken userToken = null;
		userName = new SecurityIdentifier(WellKnownSidType.AnonymousSid, null).Translate(typeof(NTAccount)).Value;
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(site.RootWeb, delegate
		{
			try
			{
				userToken = site.RootWeb.EnsureUser(userName).UserToken;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(812255u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "CommonUtilities.GetAnonymousUserToken(): Could get the 'Anonymous' for non-claims. Exception thrown was: '{0}' ", ex.ToString());
				if (site.WebApplication.UseClaimsAuthentication)
				{
					SPClaim val = SPAllUserClaimProvider.CreateAuthenticatedUserClaim(false);
					userName = SPClaimProviderManager.Local.EncodeClaim(val);
					userToken = site.RootWeb.EnsureUser(userName).UserToken;
				}
			}
		});
		return userToken;
	}

	internal static SPUserToken GetAllAuthenticatedUsersUserToken(SPSite site)
	{
		string userName = string.Empty;
		SPUserToken userToken = null;
		userName = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null).Translate(typeof(NTAccount)).Value;
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(site.RootWeb, delegate
		{
			try
			{
				if (!SPKillSwitch.IsActivated(LogAllUserNameValueKillSwitch, "12/11/2017", "Log the value we get for the WellKnownSidType.AuthenticatedUserSid sid."))
				{
					SPUser val = site.RootWeb.EnsureUser(userName);
					userToken = val.UserToken;
					ULS.SendTraceTag(34203283u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "CommonUtilities.GetUserNameForAllAuthenticatedUsers(): Got SPUserToken. Name: '{0}'.", ((SPPrincipal)val).LoginName);
				}
				else
				{
					userToken = site.RootWeb.EnsureUser(userName).UserToken;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1735143984u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "CommonUtilities.GetUserNameForAllAuthenticatedUsers(): Could not get the 'All Authenticated Users' for non-claims. Exception thrown was: '{0}' ", ex.ToString());
				if (site.WebApplication.UseClaimsAuthentication)
				{
					SPClaim val2 = null;
					val2 = SPAllUserClaimProvider.CreateAuthenticatedUserClaim(true);
					userName = SPClaimProviderManager.Local.EncodeClaim(val2);
					userToken = site.RootWeb.EnsureUser(userName).UserToken;
				}
			}
		});
		return userToken;
	}

	public static SPField TryGetField(SPFieldCollection fields, Guid fieldId)
	{
		SPField val = null;
		try
		{
			return fields[fieldId];
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	internal static SPList GetListByInternalID(SPWeb web, Guid listID)
	{
		return GetListByID(web, listID, attemptCleanup: true);
	}

	internal static SPList GetListByID(SPWeb web, Guid listID, bool attemptCleanup)
	{
		//IL_0030: Expected O, but got Unknown
		if (attemptCleanup)
		{
			try
			{
				if (listID != Guid.Empty)
				{
					return web.Lists[listID];
				}
			}
			catch (ArgumentException)
			{
				PublishingWeb.CleanupInternalIDs(PublishingWeb.GetPublishingWeb(web));
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				if (-2130575322 == ex3.ErrorCode)
				{
					PublishingWeb.CleanupInternalIDs(PublishingWeb.GetPublishingWeb(web));
				}
			}
		}
		return web.Lists[listID];
	}

	internal unsafe static SPContentType GetContentType(SPWeb web, SPContentTypeId contentTypeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		SPContentType val = web.AvailableContentTypes[contentTypeId];
		if (val == null)
		{
			throw new SPException(Resources.GetFormattedString("ContentTypeNotFoundInWeb", ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString(), web.Url));
		}
		return val;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "908a6938-65c3-4370-bed2-5f90bb628660" })]
	internal static string GetSiteCollectionRelativeUrlForPage(PublishingPage page)
	{
		string text = UrlUtility.EnsureTrailingSlash(GetSiteRelativeUrlForWeb(page.PublishingWeb.Web.ServerRelativeUrl, page.PublishingWeb.Web.Site)) + page.Url;
		return HttpUrlBuilder.CreateRelativeUrlFromPath(HttpUrlRelativity.SiteRelative, text.TrimStart('/')).ToString();
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "aa4e2cd5-d31e-4609-b30a-789930308cbb" })]
	internal static string GetSiteRelativeUrlForWeb(string webServerRelativeUrl, SPSite site)
	{
		return GetSiteRelativeUrlForWeb(webServerRelativeUrl, site.ServerRelativeUrl);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "aa4e2cd5-d31e-4609-b30a-789930308cbb" })]
	internal static string GetSiteRelativeUrlForWeb(string webServerRelativeUrl)
	{
		return GetSiteRelativeUrlForWeb(webServerRelativeUrl, SPContext.Current.Site.ServerRelativeUrl);
	}

	private static string GetSiteRelativeUrlForWeb(string webServerRelativeUrl, string siteServerRelativeUrl)
	{
		string text = webServerRelativeUrl.Substring(siteServerRelativeUrl.Length);
		if (!text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			text = "/" + text;
		}
		return text;
	}

	internal static string GetSiteRelativeUrlFromFullUrl(string fullUrl)
	{
		if (string.IsNullOrEmpty(fullUrl))
		{
			return fullUrl;
		}
		Uri uri = new Uri(fullUrl);
		return HttpUtility.UrlDecode(uri.AbsolutePath);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "aa4e2cd5-d31e-4609-b30a-789930308cbb" })]
	internal static string GetServerUrlForSite(SPSite site)
	{
		string oldValue = EnsureEndsWithPathSeparator(site.ServerRelativeUrl);
		string text = EnsureEndsWithPathSeparator(site.Url);
		return text.Replace(oldValue, "/");
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "908a6938-65c3-4370-bed2-5f90bb628660" })]
	internal static string GetWebRelativeUrlForFile(string fileUrl, SPWeb web)
	{
		ConfirmNotNull(fileUrl, "fileUrl");
		ConfirmNotNull(web, "web");
		string text = fileUrl;
		string text2 = ConcatUrls(web.ServerRelativeUrl, string.Empty);
		if (text.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(text2.Length);
		}
		else
		{
			ULS.SendTraceTag(1880259u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "CommonUtilities.GetWebRelativeUrlForFile(): Making the file url web relative has failed. The specified file is not under the specified web. File Url: '{0}', Web Url: '{1}'.", fileUrl, text2);
		}
		return text;
	}

	internal static string ReplaceFirst(string s, string oldValue, string newValue, StringComparison stringComparsion)
	{
		ConfirmNotNullOrEmpty(oldValue, "oldValue");
		string result = s;
		if (newValue == null)
		{
			newValue = string.Empty;
		}
		if (!string.IsNullOrEmpty(s))
		{
			int num = s.IndexOf(oldValue, stringComparsion);
			if (0 <= num && num < s.Length)
			{
				string text = string.Empty;
				if (num > 0)
				{
					text = s.Substring(0, num);
				}
				string text2 = string.Empty;
				int num2 = checked(num + oldValue.Length);
				if (num2 < s.Length)
				{
					text2 = s.Substring(num2);
				}
				result = text + newValue + text2;
			}
		}
		return result;
	}

	internal static bool GetBoolProperty(object o, bool defaultVal)
	{
		if (o == null)
		{
			return defaultVal;
		}
		return (bool)o;
	}

	internal static string GetTextFieldValue(SPListItem item, Guid fieldId)
	{
		string text = string.Empty;
		try
		{
			text = item[fieldId] as string;
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(2151826u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CommonUtilities.GetTextFieldValue(): Failed to get field with id = '{0}' due to exception '{1}'.", fieldId, ex);
		}
		if (text == null)
		{
			text = string.Empty;
		}
		return text;
	}

	internal static void SetTextFieldValue(SPListItem item, Guid fieldId, string value)
	{
		if (value == null)
		{
			value = string.Empty;
		}
		item[fieldId] = value;
	}

	internal static int GetIntFieldValue(SPListItem item, Guid fieldId, int defaultValue)
	{
		object obj = item[fieldId];
		if (obj == null)
		{
			return defaultValue;
		}
		return Convert.ToInt32(obj, CultureInfo.InvariantCulture);
	}

	internal static void SetIntFieldValue(SPListItem item, Guid fieldId, int value)
	{
		item[fieldId] = value;
	}

	internal static void SetBoolFieldValue(SPListItem item, Guid fieldId, bool value)
	{
		item[fieldId] = value;
	}

	internal static XmlNode GetAttributeNode(XmlNode schemaelt, string attribute, string attrvalue)
	{
		foreach (XmlNode childNode in schemaelt.ChildNodes)
		{
			XmlAttribute xmlAttribute = childNode.Attributes[attribute];
			if (xmlAttribute != null && xmlAttribute.Value == attrvalue)
			{
				return childNode;
			}
		}
		return null;
	}

	internal static SPUser GetUserFieldValue(SPListItem item, Guid fieldId)
	{
		string textFieldValue = GetTextFieldValue(item, fieldId);
		return LookUpUser(item.ParentList.ParentWeb, textFieldValue);
	}

	internal static string GetUserFieldLookupValue(SPListItem item, Guid fieldId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		string textFieldValue = GetTextFieldValue(item, fieldId);
		if (string.IsNullOrEmpty(textFieldValue))
		{
			return string.Empty;
		}
		SPFieldLookupValue val = new SPFieldLookupValue(textFieldValue);
		return val.LookupValue;
	}

	internal static string GetUserNameFromNTUserName(string windowsUserName, SPWebApplication webApp)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_011b: Expected O, but got Unknown
		ConfirmNotNullOrEmptyString(windowsUserName, "ntUserName");
		string result = string.Empty;
		int num = 0;
		SPMonitoredScope val = new SPMonitoredScope("GetUserNameFromNTUserName", 50u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(num) });
		try
		{
			if (webApp.UseClaimsAuthentication)
			{
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				if (!((SPPersistedObject)(object)local != (SPPersistedObject)null))
				{
					ULS.SendTraceTag(2151829u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "CommonUtilities.GetUserNameFromNTUserName(): Unable to obtain claims user name for : '{0}' since the SPClaimProviderManager.Local is null and the web application is claims enabled.", windowsUserName);
					throw new InvalidOperationException();
				}
				if (!SPClaimProviderManager.IsEncodedClaim(windowsUserName))
				{
					SPClaim val2 = local.ConvertIdentifierToClaim(windowsUserName, (SPIdentifierTypes)1);
					if (val2 != null)
					{
						result = val2.ToEncodedString();
					}
					else
					{
						ULS.SendTraceTag(2151827u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CommonUtilities.GetUserNameFromNTUserName(): The SPClaim for ntUserName '{0}'  is null", windowsUserName);
					}
				}
				else
				{
					ULS.SendTraceTag(2151828u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CommonUtilities.GetUserNameFromNTUserName(): The ntUserName '{0}'  is already claims encoded ", windowsUserName);
					result = windowsUserName;
				}
			}
			else
			{
				ULS.SendTraceTag(2151830u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CommonUtilities.GetUserNameFromNTUserName(): The web application is not claims enabled hence using the given user name.", windowsUserName);
				result = windowsUserName;
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2151831u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "CommonUtilities.GetUserNameFromNTUserName(): Unable to obtain claims user name for : '{0}'. Exception thrown was: '{1}' ", windowsUserName, ex2);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	internal static SPUser LookUpUser(SPWeb web, string userLookupValue)
	{
		//IL_0026: Expected O, but got Unknown
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPUser result = null;
		if (!string.IsNullOrEmpty(userLookupValue))
		{
			try
			{
				SPFieldLookupValue val = new SPFieldLookupValue(userLookupValue);
				result = web.AllUsers.GetByID(val.LookupId);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				if (ex2.ErrorCode != -2146232832)
				{
					throw;
				}
				result = null;
			}
		}
		return result;
	}

	internal static void SplitDomainUserNames(string domainUserName, out string domainName, out string userName)
	{
		userName = string.Empty;
		domainName = string.Empty;
		if (!string.IsNullOrEmpty(domainUserName))
		{
			string[] array = domainUserName.Split("\\".ToCharArray(), 2, StringSplitOptions.None);
			if (array.Length == 1)
			{
				userName = array[0];
			}
			else if (array.Length == 2)
			{
				domainName = array[0];
				userName = array[1];
			}
		}
	}

	internal static T DeserializeObjectFromXml<T>(string serializedXml) where T : class
	{
		StringReader stringReader = null;
		XmlTextReader xmlTextReader = null;
		T val = null;
		try
		{
			stringReader = new StringReader(serializedXml);
			xmlTextReader = new XmlTextReader(stringReader);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
			return (T)xmlSerializer.Deserialize(xmlTextReader);
		}
		finally
		{
			xmlTextReader?.Close();
			stringReader?.Close();
		}
	}

	internal static T DeserializeObjectFromXmlStream<T>(MemoryStream serializedXml) where T : class
	{
		ConfirmNotNull(serializedXml, "serializedXml");
		XmlTextReader xmlTextReader = null;
		T val = null;
		try
		{
			xmlTextReader = new XmlTextReader(serializedXml);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
			return (T)xmlSerializer.Deserialize(xmlTextReader);
		}
		finally
		{
			xmlTextReader?.Close();
		}
	}

	internal static void SerializeObjectToXmlStream<T>(T t, XmlTextWriter xmlWriter) where T : class
	{
		ConfirmNotNull(xmlWriter, "xmlWriter");
		xmlWriter.WriteStartDocument();
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
		xmlSerializer.Serialize(xmlWriter, t);
		xmlWriter.WriteEndDocument();
	}

	internal static string SerializeObjectToXml<T>(T t) where T : class
	{
		StringWriter stringWriter = null;
		XmlTextWriter xmlTextWriter = null;
		try
		{
			stringWriter = new StringWriter(new StringBuilder(), CultureInfo.InvariantCulture);
			xmlTextWriter = new XmlTextWriter(stringWriter);
			xmlTextWriter.WriteStartDocument();
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
			xmlSerializer.Serialize(xmlTextWriter, t);
			xmlTextWriter.WriteEndDocument();
			return stringWriter.GetStringBuilder().ToString();
		}
		finally
		{
			xmlTextWriter?.Close();
			stringWriter?.Close();
		}
	}

	internal static T GetFromUserProfileStorage<T>(string key) where T : class
	{
		return GetFromUserProfileStorage<T>(key, useCurrentWeb: false);
	}

	internal static T GetFromUserProfileStorage<T>(string key, bool useCurrentWeb) where T : class
	{
		SPWeb val = null;
		if (useCurrentWeb)
		{
			val = SPControl.GetContextWeb(HttpContext.Current);
		}
		else
		{
			SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
			val = contextSite.RootWeb;
		}
		SPList siteUserInfoList = val.SiteUserInfoList;
		SPUser currentUser = val.CurrentUser;
		SPListItem itemById = siteUserInfoList.GetItemById(((SPMember)currentUser).ID);
		Hashtable properties = itemById.Properties;
		return properties[key] as T;
	}

	internal static void SaveToUserProfileStorage<T>(string key, T data) where T : class
	{
		SaveToUserProfileStorage(key, data, useCurrentWeb: false);
	}

	internal static void SaveToUserProfileStorage<T>(string key, T data, bool useCurrentWeb) where T : class
	{
		SPWeb val = null;
		if (useCurrentWeb)
		{
			val = SPControl.GetContextWeb(HttpContext.Current);
		}
		else
		{
			SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
			val = contextSite.RootWeb;
		}
		bool allowUnsafeUpdates = false;
		try
		{
			allowUnsafeUpdates = val.AllowUnsafeUpdates;
			val.AllowUnsafeUpdates = true;
			SPList siteUserInfoList = val.SiteUserInfoList;
			SPUser currentUser = val.CurrentUser;
			SPListItem itemById = siteUserInfoList.GetItemById(((SPMember)currentUser).ID);
			Hashtable properties = itemById.Properties;
			properties.Remove(key);
			properties.Add(key, data);
			((SPItem)itemById).Update();
		}
		finally
		{
			if (val != null)
			{
				val.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
	}

	internal static void InitializeDatePickerControl(SPContext context, DateTimeControl datePicker, bool dateOnly, bool isRequiredField, bool useAsEndDate, bool useTimeZoneAdjustment)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (datePicker == null)
		{
			throw new ArgumentNullException("datePicker");
		}
		SPRegionalSettings regionalSettings = context.RegionalSettings;
		datePicker.Calendar = (SPCalendarType)regionalSettings.CalendarType;
		datePicker.DateOnly = dateOnly;
		checked
		{
			datePicker.FirstDayOfWeek = (int)regionalSettings.FirstDayOfWeek;
			datePicker.FirstWeekOfYear = regionalSettings.FirstWeekOfYear;
			datePicker.HijriAdjustment = regionalSettings.AdjustHijriDays;
			if (!dateOnly)
			{
				datePicker.HoursMode24 = regionalSettings.Time24;
			}
			datePicker.IsRequiredField = isRequiredField;
			datePicker.LocaleId = (int)regionalSettings.LocaleId;
			if (useAsEndDate)
			{
				datePicker.MinDate = regionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);
			}
			datePicker.ShowWeekNumber = regionalSettings.ShowWeeks;
			datePicker.TimeZoneID = regionalSettings.TimeZone.ID;
			datePicker.UseTimeZoneAdjustment = useTimeZoneAdjustment;
			SetDatePickerFrameUrl(context.Web, datePicker);
		}
	}

	internal static void SetDatePickerFrameUrl(SPWeb web, DateTimeControl datePicker)
	{
		if (web != null && web.ServerRelativeUrl != "/" && !datePicker.DatePickerFrameUrl.StartsWith(web.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
		{
			datePicker.DatePickerFrameUrl = web.ServerRelativeUrl + datePicker.DatePickerFrameUrl;
		}
	}

	internal static Collection<SPExportObject> ConvertToSPExportObjectCollection(string exportObjectsAsString)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		Collection<SPExportObject> collection = new Collection<SPExportObject>();
		if (!string.IsNullOrEmpty(exportObjectsAsString))
		{
			string[] array = exportObjectsAsString.Split(objectDelimiter);
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!string.IsNullOrEmpty(text))
				{
					string[] array3 = text.Split(objectPropertyDelimiter);
					SPExportObject val = new SPExportObject();
					((SPDeploymentObject)val).Id = new Guid(array3[0]);
					((SPDeploymentObject)val).Type = (SPDeploymentObjectType)Convert.ToInt32(array3[1], CultureInfo.InvariantCulture);
					val.Url = array3[2];
					val.ExcludeChildren = Convert.ToBoolean(array3[3], CultureInfo.InvariantCulture);
					if (val.ExcludeChildren)
					{
						val.IncludeDescendants = (SPIncludeDescendants)1;
					}
					else
					{
						val.IncludeDescendants = (SPIncludeDescendants)2;
					}
					collection.Add(val);
				}
			}
		}
		return collection;
	}

	internal static string ConvertSPExportObjectCollectionToString(Collection<SPExportObject> exportObjects)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected I4, but got Unknown
		StringBuilder stringBuilder = new StringBuilder(checked(exportObjects.Count * 256));
		foreach (SPExportObject exportObject in exportObjects)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(objectDelimiter);
			}
			stringBuilder.Append(((SPDeploymentObject)exportObject).Id);
			stringBuilder.Append(objectPropertyDelimiter);
			stringBuilder.Append(((int)((SPDeploymentObject)exportObject).Type).ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(objectPropertyDelimiter);
			stringBuilder.Append(exportObject.Url);
			stringBuilder.Append(objectPropertyDelimiter);
			stringBuilder.Append(exportObject.ExcludeChildren ? "true" : "false");
		}
		return stringBuilder.ToString();
	}

	internal static void ValidateEmailAddresses(string emailAddresses)
	{
		ConfirmNotNullOrEmpty(emailAddresses, "emailAddresses");
		try
		{
			char[] separator = " ,;".ToCharArray();
			emailAddresses = emailAddresses.Trim();
			string[] array = emailAddresses.Split(separator);
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text.Trim().Length != 0)
				{
					new MailAddress(text);
				}
			}
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(947288184u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "CommonUtilities.ValidateEmailAddresses(): Specified email addresses string is invalid. Exception thrown was: '{0}' ", ex.ToString());
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(913275509u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "CommonUtilities.ValidateEmailAddresses(): Specified email addresses string is invalid. Exception thrown was: '{0}' ", ex2.ToString());
			throw;
		}
	}

	internal static bool IsLinkUrlValid(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return false;
		}
		bool result = false;
		string text = url;
		try
		{
			text = ValidateLinkUrl(url);
			result = true;
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(946305380u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CommonUtilities.IsLinkUrlValid(): The URL validation for [{0}] failed with the following message: {1}", text, ex.ToString());
		}
		return result;
	}

	internal static string ValidateLinkUrl(string url)
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		if ((long)url.Length > 2047L)
		{
			throw new ArgumentException(Resources.GetFormattedString("ErrorInvalidTextPropertyLength", 2047u));
		}
		if (url.StartsWith("\\\\", StringComparison.Ordinal) || url.StartsWith("//", StringComparison.Ordinal))
		{
			url = "file:" + url;
		}
		if (url.StartsWith("file:", StringComparison.Ordinal))
		{
			url = url.Replace("\\", "/");
		}
		if (!SPUrlUtility.IsProtocolAllowed(url, false) && !url.StartsWith("/", StringComparison.Ordinal) && !url.StartsWith("#", StringComparison.Ordinal))
		{
			throw new ArgumentException(Resources.GetString("ErrorInvalidLinkUrl"));
		}
		Uri uri = null;
		try
		{
			uri = new Uri(url, UriKind.RelativeOrAbsolute);
			if (uri == null)
			{
				ULS.SendTraceTag(946759783u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ValidateLinkUrl successfully constructed Uri");
			}
		}
		catch (UriFormatException)
		{
			throw new ArgumentException(Resources.GetString("ErrorInvalidLinkUrl"));
		}
		if (uri.IsAbsoluteUri && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
		{
			SPSite val = null;
			try
			{
				val = new SPSite(url);
				SPContext current = SPContext.Current;
				if (current != null && val.ID == current.Site.ID)
				{
					Uri uri2 = new Uri(url, UriKind.Absolute);
					url = uri2.PathAndQuery;
				}
			}
			catch (FileNotFoundException)
			{
			}
			catch (UriFormatException)
			{
			}
			finally
			{
				if (val != null)
				{
					val.Close();
				}
			}
		}
		return url;
	}

	internal static long GetDirectorySize(string directoryPath)
	{
		long num = 0L;
		DirectoryInfo directoryInfo = new DirectoryInfo(directoryPath);
		FileInfo[] files = directoryInfo.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			num = checked(num + fileInfo.Length);
		}
		return num;
	}

	internal static void SendFileNotFoundResponse(Page page)
	{
		page.Response.StatusCode = 404;
		page.Response.Clear();
		page.Response.Flush();
		HttpContext.Current.ApplicationInstance.CompleteRequest();
	}

	internal static bool SendEmail(SPWeb web, string recipientAddresses, string subject, string emailBody, string contentType)
	{
		return SendEmail(web, recipientAddresses, string.Empty, subject, emailBody, contentType);
	}

	internal static bool SendEmail(SPWeb web, string recipientAddresses, string carbonCopyAddresses, string subject, string emailBody, string contentType)
	{
		bool flag = false;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor($"CommonUtilities.SendEmail[Web:{web.Name} Recipients:{recipientAddresses} ContentType:{contentType}]", TaggingUtilities.ReserveTag(9245201u), TaggingUtilities.ReserveTag(9245202u), TaggingUtilities.ReserveTag(9245203u), (SPLogType)0))
		{
			try
			{
				StringDictionary stringDictionary = new StringDictionary();
				stringDictionary.Add("to", recipientAddresses);
				stringDictionary.Add("cc", carbonCopyAddresses);
				stringDictionary.Add("content-type", contentType);
				stringDictionary.Add("subject", subject);
				if (string.Equals(contentType, "text/html", StringComparison.OrdinalIgnoreCase) && IsWebRtlLanguage(web))
				{
					emailBody = WrapStringInDirTag(emailBody, "rtl", null);
				}
				if (string.Equals(contentType, "text/html", StringComparison.OrdinalIgnoreCase))
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<div style=\"font-family: ");
					stringBuilder.Append(SPResource.GetString(CultureInfo.InvariantCulture, "SharingEmailBodyFontFamily", new object[0]).Replace('"', '\''));
					stringBuilder.Append(";\">");
					stringBuilder.Append(emailBody);
					stringBuilder.Append("</div>");
					emailBody = stringBuilder.ToString();
				}
				flag = SPUtility.SendEmail(web, stringDictionary, emailBody);
			}
			finally
			{
				if (!flag)
				{
					string text = $"CommonUtilities.SendEmail() Failed. EmailSubject:'{subject}', EmailBody:'{emailBody}', ContentType:'{contentType}' ";
					ULS.SendTraceTag(913275510u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, text);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9245204u), text);
				}
				else
				{
					sPReliabilityMonitor.Success();
				}
			}
		}
		return flag;
	}

	internal static bool IsWebRtlLanguage(SPWeb web)
	{
		return web.RegionalSettings.IsUIRightToLeft;
	}

	internal static string WrapStringInCorrectDirTag(SPWeb web, string s)
	{
		if (IsWebRtlLanguage(web))
		{
			return WrapStringInLtrTag(s);
		}
		return s;
	}

	internal static string WrapStringInLtrTag(string s)
	{
		return WrapStringInDirTag(s, "ltr", "right");
	}

	internal static string WrapStringInDirTag(string s, string tag, string alignment)
	{
		StringBuilder stringBuilder = new StringBuilder(checked(s.Length + 25));
		stringBuilder.Append("<DIV dir=");
		stringBuilder.Append(tag);
		if (!string.IsNullOrEmpty(alignment))
		{
			stringBuilder.Append(" align=");
			stringBuilder.Append(alignment);
		}
		stringBuilder.Append(">");
		stringBuilder.Append(s);
		stringBuilder.Append("</DIV>");
		return stringBuilder.ToString();
	}

	internal static void EnsureAuthentication(HttpContext context)
	{
		SPWeb val = null;
		if (context != null)
		{
			val = SPControl.GetContextWeb(context);
		}
		SPUtility.EnsureAuthentication(val);
	}

	internal static decimal GetFullVersionFromUIVersion(string uiVersion)
	{
		return decimal.Parse(uiVersion, NumberStyles.Number, CultureInfo.InvariantCulture);
	}

	internal static decimal GetMajorVersionFromUIVersion(string uiVersion)
	{
		decimal fullVersionFromUIVersion = GetFullVersionFromUIVersion(uiVersion);
		return decimal.Floor(fullVersionFromUIVersion);
	}

	internal static ScheduledItemVersion GetLatestMajorVersionScheduledItem(ScheduledItem scheduledItem, SPWeb parentWeb)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Invalid comparison between Unknown and I4
		SPListItemVersion val = null;
		SPFileVersion val2 = null;
		PublishingPage publishingPage = scheduledItem as PublishingPage;
		bool flag = publishingPage != null;
		try
		{
			if (scheduledItem.ListItem == null)
			{
				return null;
			}
			if (!scheduledItem.ListItem.File.Exists)
			{
				return null;
			}
			if ((int)scheduledItem.ListItem.File.Level == 1)
			{
				if (flag)
				{
					return new PublishingPageVersion(publishingPage);
				}
				return new ScheduledItemVersion(scheduledItem);
			}
			SPListItemVersionCollection versions = scheduledItem.ListItem.Versions;
			foreach (SPListItemVersion item in (SPBaseCollection)versions)
			{
				SPListItemVersion val3 = item;
				if ((int)val3.Level == 1 && (val == null || val3.VersionId > val.VersionId))
				{
					val = val3;
				}
			}
			SPFileVersionCollection versions2 = scheduledItem.ListItem.File.Versions;
			foreach (SPFileVersion item2 in (SPBaseCollection)versions2)
			{
				SPFileVersion val4 = item2;
				if ((int)val4.Level == 1 && val4.IsCurrentVersion)
				{
					val2 = val4;
					break;
				}
			}
		}
		catch (SPException)
		{
			val = null;
			val2 = null;
		}
		catch (ArgumentException)
		{
			val = null;
			val2 = null;
		}
		if (val != null && val2 != null)
		{
			if (flag)
			{
				return new PublishingPageVersion(val, val2, parentWeb);
			}
			return new ScheduledItemVersion(val, parentWeb);
		}
		return null;
	}

	internal static bool IsMajorVersion(string uiVersion)
	{
		decimal fullVersionFromUIVersion = GetFullVersionFromUIVersion(uiVersion);
		decimal majorVersionFromUIVersion = GetMajorVersionFromUIVersion(uiVersion);
		return decimal.Compare(fullVersionFromUIVersion, majorVersionFromUIVersion) == 0;
	}

	[PoundPercentUnsafe(Message = "Use MakeServerRelativePath(SPSite, SPResourcePath) or MakeServerRelativePathForContextSite(SPResourcePath) instead", ID = "2BE36DA2-D0DE-4623-B335-3BB7E1F5B9CF")]
	internal static string MakeServerRelativeUrl(string url)
	{
		string serverRelativeUrl = SPContext.GetContext(HttpContext.Current).Site.ServerRelativeUrl;
		return concatenateUrls(serverRelativeUrl, url);
	}

	[PoundPercentUnsafe(Message = "Use IsPathInSite(SPSite, SPResourcePath) instead", ID = "D4427508-2DD3-488B-AEFA-C5CC130A6D17")]
	internal static bool IsUrlInSite(string url, SPSite site)
	{
		ConfirmNotNullOrEmptyString(url, "url");
		ConfirmNotNull(site, "site");
		bool result = false;
		try
		{
			object obj = site.RootWeb.GetObject(url);
			if (obj != null)
			{
				result = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(929460065u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "CommonUtilities.IsUrlInSite(): Specified Url '{0}' was not in the Site-collection at '{1}'. Exception: '{2}'", url, site.Url, ex.ToString());
		}
		return result;
	}

	private static string concatenateUrls(string urlA, string urlB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(urlA);
		if (string.Compare("/", urlB, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return stringBuilder.ToString();
		}
		if (urlA.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			if (urlB.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder.Append(urlB.Substring(1));
			}
			else
			{
				stringBuilder.Append(urlB);
			}
		}
		else if (urlB.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			stringBuilder.Append(urlB);
		}
		else
		{
			stringBuilder.Append("/");
			stringBuilder.Append(urlB);
		}
		return stringBuilder.ToString();
	}

	internal static string PrependContextLayoutsFolderWithoutStartSlash(string url)
	{
		return ConcatUrls(SPUtility.ContextLayoutsFolder, url);
	}

	internal static string PrependContextLayoutsFolderWithStartSlash(string url)
	{
		return EnsureUrlStartsWithSlash(PrependContextLayoutsFolderWithoutStartSlash(url));
	}

	internal static string EnsureUrlStartsWithSlash(string beforeUrl)
	{
		if (string.IsNullOrEmpty(beforeUrl))
		{
			return "/";
		}
		if (!beforeUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			return "/" + beforeUrl;
		}
		return beforeUrl;
	}

	internal static string EnsureUrlStartsAndEndsWithSlash(string beforeUrl)
	{
		return EnsureEndsWithPathSeparator(EnsureUrlStartsWithSlash(beforeUrl));
	}

	internal static string GetServerRelativeUrlForListItem(SPListItem listItem)
	{
		return EnsureEndsWithPathSeparator(listItem.Web.ServerRelativeUrl) + listItem.Url;
	}

	internal static SPResourcePath GetServerRelativePathForListItem(SPListItem listItem)
	{
		ConfirmNotNull(listItem, "listItem");
		return SPUrlUtility.CombineUrl(listItem.Web.ServerRelativePath, listItem.Path);
	}

	internal static string GetUniqueControlId(string baseName)
	{
		int num = 0;
		object obj = HttpContext.Current.Items["GetUniqueControlId"];
		if (obj != null)
		{
			num = checked((int)obj + 1);
		}
		HttpContext.Current.Items["GetUniqueControlId"] = num;
		string text = baseName;
		if (string.IsNullOrEmpty(text))
		{
			text = "GetUniqueControlId";
		}
		return text + num.ToString(CultureInfo.InvariantCulture);
	}

	internal static string GetUniqueSubWebUrl(SPWeb parentWeb, string defaultUrl)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (parentWeb.Webs[defaultUrl] == null)
			{
				ULS.SendTraceTag(947288185u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "CommonUtilities.GetUniqueSubWebUrl(): Default Url '{0}' did not exist in web '{1}' so using that.", defaultUrl, parentWeb.ServerRelativeUrl);
				return defaultUrl;
			}
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(947288186u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "CommonUtilities.GetUniqueSubWebUrl(): Default Url '{0}' did not exist in web '{1}' so using that.", defaultUrl, parentWeb.ServerRelativeUrl);
			return defaultUrl;
		}
		string text = defaultUrl;
		Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
		foreach (SPWeb item in (SPBaseCollection)parentWeb.Webs)
		{
			SPWeb val = item;
			ULS.SendTraceTag(947288368u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "CommonUtilities.GetUniqueSubWebUrl(): Existing subweb url '{0}' found.", val.Name);
			hashtable.Add(val.Name, val.Name);
		}
		int num = 1;
		while (hashtable.ContainsKey(text) && (num = checked(num + 1)) < 100)
		{
			ULS.SendTraceTag(947288369u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "CommonUtilities.GetUniqueSubWebUrl(): Failed to generate a unique subweb url in web '{0}' with default url '{1}'", parentWeb.ServerRelativeUrl, defaultUrl);
			text = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
			{
				defaultUrl.ToString(CultureInfo.InvariantCulture),
				num.ToString(CultureInfo.InvariantCulture)
			});
		}
		if (hashtable.ContainsKey(text))
		{
			ULS.SendTraceTag(947288370u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "CommonUtilities.GetUniqueSubWebUrl(): Subweb url '{0}' already exists, trying again.", text);
			throw new SPException(Resources.GetFormattedString("ErrorFailedToGenerateUniqueWebUrl", parentWeb.ServerRelativeUrl, defaultUrl));
		}
		ULS.SendTraceTag(947288371u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "CommonUtilities.GetUniqueSubWebUrl(): Unique subweb url generated: '{0}'.", text);
		return text;
	}

	internal static bool IsOnHold(SPListItem item)
	{
		ConfirmNotNull(item, "item");
		int holdAndRecordStatus = getHoldAndRecordStatus(item);
		return ((ulong)holdAndRecordStatus & 0x1000uL) != 0;
	}

	internal static bool IsDeleteBlocked(SPListItem item)
	{
		ConfirmNotNull(item, "item");
		int holdAndRecordStatus = getHoldAndRecordStatus(item);
		return ((ulong)holdAndRecordStatus & 0x100uL) != 0;
	}

	internal static bool IsRecord(SPListItem item)
	{
		ConfirmNotNull(item, "item");
		int holdAndRecordStatus = getHoldAndRecordStatus(item);
		return ((ulong)holdAndRecordStatus & 0x10uL) != 0;
	}

	internal static bool IsLocked(SPListItem item)
	{
		ConfirmNotNull(item, "item");
		int holdAndRecordStatus = getHoldAndRecordStatus(item);
		return ((ulong)holdAndRecordStatus & 1uL) != 0;
	}

	internal static void GetHoldAndRecordInfo(SPListItem item, out bool isRecord, out bool isOnHold, out bool isLocked, out bool isBlockedDelete)
	{
		isRecord = false;
		isOnHold = false;
		isBlockedDelete = false;
		isLocked = false;
		int holdAndRecordStatus = GetHoldAndRecordStatus(item, parentListCheck: false);
		if (holdAndRecordStatus != 0)
		{
			isRecord = ((ulong)holdAndRecordStatus & 0x10uL) != 0;
			isOnHold = ((ulong)holdAndRecordStatus & 0x1000uL) != 0;
			isBlockedDelete = ((ulong)holdAndRecordStatus & 0x100uL) != 0;
			isLocked = ((ulong)holdAndRecordStatus & 1uL) != 0;
		}
	}

	internal static bool IsHoldEnabled(SPList list)
	{
		return IsHoldOrRecordsEnabled(list);
	}

	internal static bool IsHoldOrRecordsEnabled(SPList list)
	{
		if (list == null || list.Fields == null)
		{
			throw new ArgumentNullException("list");
		}
		return list.Fields.TryGetFieldByStaticName("_vti_ItemHoldRecordStatus") != null;
	}

	internal static int getHoldAndRecordStatus(SPListItem item)
	{
		return GetHoldAndRecordStatus(item, parentListCheck: true);
	}

	internal static int GetHoldAndRecordStatus(SPListItem item, bool parentListCheck)
	{
		int result = 0;
		if (!parentListCheck || GetBoolIprProperty(item.ParentList, "ecm_ListFieldsReadyForIPR") || IsHoldEnabled(item.ParentList))
		{
			try
			{
				if (((SPItem)item).Fields.Contains(FieldId.HoldRecordStatus))
				{
					object obj = item[FieldId.HoldRecordStatus];
					if (obj != null && !int.TryParse(obj.ToString(), out result))
					{
						result = 0;
					}
				}
			}
			catch (ArgumentException)
			{
				result = 0;
			}
		}
		return result;
	}

	internal static void AddEventHandler(SPEventReceiverDefinitionCollection sperdcol, string name, string assemblyName, string className, SPEventReceiverType type, int sequenceNumber, SPEventReceiverSynchronization synchronization)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected I4, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected I4, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (sperdcol == null)
		{
			throw new ArgumentNullException("sperdcol");
		}
		if (string.IsNullOrEmpty(assemblyName))
		{
			throw new ArgumentNullException("Valid assembly name required");
		}
		ULS.SendTraceTag(1835625522u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "Ensuring event receiver with name={0} and type={1}.", name, (int)type);
		SPEventReceiverDefinition val = GetEventHandler(sperdcol, name, type);
		bool flag = val == null;
		if (flag)
		{
			ULS.SendTraceTag(1835625523u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Adding event receiver with name={0} and type={1}.", name, (int)type);
			val = sperdcol.Add();
			val.Name = name;
			val.Type = type;
		}
		bool flag2 = flag;
		if (flag2 || val.SequenceNumber != sequenceNumber)
		{
			val.SequenceNumber = sequenceNumber;
			flag2 = true;
		}
		if (flag2 || val.Assembly != assemblyName)
		{
			val.Assembly = assemblyName;
			flag2 = true;
		}
		if (flag2 || val.Class != className)
		{
			val.Class = className;
			flag2 = true;
		}
		if (flag2 || val.Synchronization != synchronization)
		{
			val.Synchronization = synchronization;
		}
		if (flag2)
		{
			val.Update();
		}
	}

	internal static bool TryGetHostHeaderUrl(SPSite site, SPUrlZone urlZone, out string url)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (site.HostHeaderIsSiteName)
		{
			try
			{
				foreach (SPSiteUrl url2 in site.GetUrls())
				{
					if (((object)url2.Zone).Equals((object)urlZone))
					{
						if (HttpUrlBuilder.TryCreate(url2.Url, out var builder, out var parseException))
						{
							url = builder.ToString(HttpUrlEncoding.Lax);
							return true;
						}
						ULS.SendTraceTag(2478606u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Failed to created UrlBuilder for zone '{0}': '{1}'", urlZone, parseException);
					}
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(2478607u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Failed retrieving Site Urls for zone '{0}': '{1}'", urlZone, ex);
			}
			catch (InvalidOperationException ex2)
			{
				ULS.SendTraceTag(2478608u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Failed retrieving Site Urls for zone '{0}': '{1}'", urlZone, ex2);
			}
		}
		url = string.Empty;
		return false;
	}

	internal static SPEventReceiverDefinition GetEventHandler(SPEventReceiverDefinitionCollection sperdcol, string name, SPEventReceiverType type)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (sperdcol == null)
		{
			throw new ArgumentNullException("sperdcol");
		}
		for (int i = 0; i < ((SPBaseCollection)sperdcol).Count; i = checked(i + 1))
		{
			SPEventReceiverDefinition val = sperdcol[i];
			if (val.Type == type && val.Name == name)
			{
				return val;
			}
		}
		return null;
	}

	internal static void RemoveEventHandler(SPEventReceiverDefinitionCollection sperdcol, string name, SPEventReceiverType type)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (sperdcol == null)
		{
			throw new ArgumentNullException("sperdcol");
		}
		checked
		{
			for (int num = ((SPBaseCollection)sperdcol).Count - 1; num >= 0; num--)
			{
				SPEventReceiverDefinition val = sperdcol[num];
				if (val.Name == name && val.Type == type)
				{
					val.Delete();
				}
			}
		}
	}

	internal static void DeleteList(SPList list)
	{
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(list, delegate(SPListItem item)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Invalid comparison between Unknown and I4
			SPFile file = item.File;
			if (file != null && (int)file.CheckOutType != 2)
			{
				file.UndoCheckOut();
			}
		}, (SPListItem item, Exception e) => true);
		list.Delete();
	}

	internal static void DeleteFolder(SPFolder folder)
	{
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessFilesInFolder(folder, fRecursive: false, delegate(SPFile file)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Invalid comparison between Unknown and I4
			if (file != null && (int)file.CheckOutType != 2)
			{
				file.UndoCheckOut();
			}
		}, (SPFile file, Exception e) => true);
		folder.Delete();
	}

	internal static void DeleteFile(SPFile file)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		if (file != null && file.Exists)
		{
			if ((int)file.CheckOutType != 2)
			{
				file.UndoCheckOut();
			}
			file.Delete();
		}
	}

	internal static void DeleteListItem(SPListItem item)
	{
		if (item != null)
		{
			ULS.SendTraceTag(1975907u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Console: Current page being deleted: {0}", CurrentUri.AbsoluteUri);
			if (ConsoleUtilities.ContextualSite.WebApplication.RecycleBinEnabled)
			{
				item.Recycle();
				ULS.SendTraceTag(1975936u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Recycled current page: {0}", CurrentUri.AbsoluteUri);
			}
			else
			{
				ULS.SendTraceTag(1975937u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Deleted current page: {0}", CurrentUri.AbsoluteUri);
				((SPItem)item).Delete();
			}
		}
	}

	internal static ICachedList GetCachedList(SPWeb web, Guid listId)
	{
		ICachedList cachedList = null;
		if (web == null || Guid.Empty == listId)
		{
			ULS.SendTraceTag(1698195063u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Unable to get a cached list because : 'web is null OR listId is null or empty'");
			return null;
		}
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		ICachedObjectFactory objectFactory = managerForContextSite.ObjectFactory;
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(web);
		ICachedArea cachedArea = objectFactory.CreateObject(publishingWeb);
		cachedList = cachedArea.GetChildListByGuid(listId);
		if (cachedList == null)
		{
			ULS.SendTraceTag(1698195064u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Unable to get a cached list with id '{0}' from web '{1}'", listId, web.ServerRelativeUrl);
		}
		return cachedList;
	}

	internal static bool IsSspAvailable()
	{
		return SPServiceContext.Current != (SPServiceContext)null;
	}

	internal static bool IsTaxonomyField(SPField field)
	{
		if (field != null)
		{
			if (!field.TypeAsString.Equals("TaxonomyFieldType", StringComparison.OrdinalIgnoreCase))
			{
				return field.TypeAsString.Equals("TaxonomyFieldTypeMulti", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	internal static string MakeClickableHtmlLink(SPWeb web, string url)
	{
		string s = MakeClickableHtmlLink(url, url);
		return WrapStringInCorrectDirTag(web, s);
	}

	internal static string MakeClickableHtmlLink(string url, string linkText)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<a href=\"");
		stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(url)));
		stringBuilder.Append("\" >");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(linkText));
		stringBuilder.Append("</a>");
		return stringBuilder.ToString();
	}

	internal static SPContentType FindContentTypeOnList(SPContentTypeCollection listContentTypes, SPContentTypeId siteContentTypeId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId val = listContentTypes.BestMatch(siteContentTypeId);
		if (val == siteContentTypeId || ((SPContentTypeId)(ref val)).IsChildOf(siteContentTypeId))
		{
			return listContentTypes[val];
		}
		return null;
	}

	internal static bool DoesFieldExists(SPFieldCollection fields, Guid fieldId)
	{
		bool result = true;
		try
		{
			_ = fields[fieldId];
		}
		catch (ArgumentException)
		{
			result = false;
		}
		return result;
	}

	internal static SPBasePermissions GetRightsRequiredForDraftVisibility(DraftVisibilityType draftVersionVisibility)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected I4, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		SPBasePermissions result = (SPBasePermissions)long.MaxValue;
		switch ((int)draftVersionVisibility)
		{
		case 2:
			result = (SPBasePermissions)16;
			break;
		case 1:
			result = (SPBasePermissions)4;
			break;
		case 0:
			result = (SPBasePermissions)1;
			break;
		}
		return result;
	}

	internal static uint ConvertToValidSQMValue(double value, int numberOfBits)
	{
		if (numberOfBits > 32 || numberOfBits < 1)
		{
			throw new ArgumentOutOfRangeException("numberOfBits");
		}
		checked
		{
			uint num = (uint)(Math.Pow(2.0, numberOfBits) - 1.0);
			if (value > (double)num)
			{
				return num;
			}
			if (value < 0.0)
			{
				return 0u;
			}
			return (uint)Math.Round(value);
		}
	}

	internal static string GetCheckoutUserName(SPFile file)
	{
		bool userStillExists;
		return GetCheckoutUserName(file, out userStillExists);
	}

	internal static string GetCheckoutUserName(SPFile file, out bool userStillExists)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		userStillExists = true;
		string result = string.Empty;
		if (file != null && (int)file.CheckOutType != 2)
		{
			try
			{
				if (file.CheckedOutByUser != null)
				{
					result = ((SPPrincipal)file.CheckedOutByUser).Name.ToString(CultureInfo.CurrentUICulture);
				}
			}
			catch (SPException)
			{
				userStillExists = false;
				try
				{
					object obj = file.Properties["vti_sourcecontrolcheckedoutby"];
					if (obj != null)
					{
						result = obj.ToString();
					}
				}
				catch (ArgumentException)
				{
					return null;
				}
			}
			return result;
		}
		return null;
	}

	internal static uint GetCurrentUserOrWebCollationLCID(SPWeb currentWeb)
	{
		ConfirmNotNull(currentWeb, "currentWeb");
		SPUser currentUser = currentWeb.CurrentUser;
		uint num = 0u;
		if (currentUser != null && currentUser.RegionalSettings != null)
		{
			return currentUser.RegionalSettings.CollationLCID;
		}
		return currentWeb.RegionalSettings.CollationLCID;
	}

	internal static SPWebTemplate GetWebTemplate(SPSite site, uint lcid, string webTemplateName)
	{
		SPWebTemplateCollection webTemplates = site.GetWebTemplates(lcid);
		SPWebTemplateCollection customWebTemplates = site.GetCustomWebTemplates(lcid);
		SPWebTemplate result = null;
		try
		{
			result = webTemplates[webTemplateName];
		}
		catch (ArgumentException)
		{
			try
			{
				result = customWebTemplates[webTemplateName];
			}
			catch (ArgumentException)
			{
			}
		}
		return result;
	}

	internal static void EnableSiteFeature(SPSite site, Guid featureId)
	{
		ConfirmNotNull(site, "site");
		if (site.Features[featureId] == null)
		{
			ULS.SendTraceTag(947288372u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Activating feature: {0}", featureId);
			site.Features.Add(featureId);
		}
		else
		{
			ULS.SendTraceTag(947288373u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Feature '{0}' has already been activated on the site", featureId);
		}
	}

	internal static void EnableWebFeature(SPWeb web, Guid featureId)
	{
		ConfirmNotNull(web, "web");
		if (web.Features[featureId] == null)
		{
			ULS.SendTraceTag(947288374u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Activating feature: {0}", featureId);
			web.Features.Add(featureId);
		}
		else
		{
			ULS.SendTraceTag(947288375u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Feature '{0}' has already been activated on the web", featureId);
		}
	}

	internal static string GetDefaultMasterPagePreviewImageUrl(SPSite site)
	{
		return CommonUtility.ExpandUrlTokens("~sitecollection/_catalogs/masterpage/~language/Preview Images/DefaultMasterPage.png", site.RootWeb.ServerRelativeUrl, site.RootWeb.ServerRelativeUrl, new CultureInfo(Convert.ToInt32(site.RootWeb.Language)).Name);
	}

	internal static string GetDefaultPageLayoutPreviewImageUrl(SPSite site)
	{
		return CommonUtility.ExpandUrlTokens("~sitecollection/_catalogs/masterpage/~language/Preview Images/DefaultPageLayout.png", site.RootWeb.ServerRelativeUrl, site.RootWeb.ServerRelativeUrl, new CultureInfo(Convert.ToInt32(site.RootWeb.Language)).Name);
	}

	internal static string ToJson<t>(this t data)
	{
		return data.ToJson(null);
	}

	internal static string ToJson<t>(this t data, string name)
	{
		string result = string.Empty;
		if (data != null)
		{
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				if (!string.IsNullOrEmpty(name))
				{
					byte[] bytes = Encoding.UTF8.GetBytes("var " + name + " = ");
					memoryStream.Write(bytes, 0, bytes.Length);
				}
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(t));
				dataContractJsonSerializer.WriteObject(memoryStream, data);
				if (!string.IsNullOrEmpty(name))
				{
					byte[] bytes2 = Encoding.UTF8.GetBytes(";");
					memoryStream.Write(bytes2, 0, bytes2.Length);
				}
				result = Encoding.UTF8.GetString(memoryStream.ToArray());
			}
			finally
			{
				memoryStream.Close();
				memoryStream.Dispose();
			}
		}
		return result;
	}

	internal static void OutputJson<t>(this t data, Page page, string name)
	{
		if (data != null)
		{
			SPPageContentManager.RegisterClientScriptBlock(page, typeof(t), name, data.ToJson(name));
		}
	}

	internal static bool UIVersionsAreCompatible(int webVersion, string componentVersionStr)
	{
		if (string.IsNullOrEmpty(componentVersionStr))
		{
			return true;
		}
		if (webVersion == -1)
		{
			return true;
		}
		string pattern = "\\s+";
		Regex regex = new Regex(pattern);
		string text = regex.Replace(componentVersionStr, "");
		string[] array = text.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string value in array2)
		{
			int num = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			if (num == webVersion)
			{
				return true;
			}
		}
		return false;
	}

	[PoundPercentUnsafe(Message = "Use SPListItem GetListItemFromWeb(SPWeb, SPResourcePath) instead", ID = "ea7af7e1-e54e-4e16-997a-17aa178d67e8")]
	internal static SPListItem GetListItemFromWeb(SPWeb web, string itemUrl)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return web.GetListItem(SPUrlUtility.CombineUrl(web.ServerRelativeUrl, itemUrl));
	}

	internal static SPListItem GetListItemFromWeb(SPWeb web, SPResourcePath path)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (path == (SPResourcePath)null)
		{
			throw new ArgumentException("path");
		}
		return web.GetListItem(SPUrlUtility.CombineUrl(web.ServerRelativePath, path));
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "ea7af7e1-e54e-4e16-997a-17aa178d67e8" })]
	public static void BypassLocks(SPListItem item, BypassLockedItemDelegateMethod callWithLockingBypassed)
	{
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		ConfirmNotNull(item, "item");
		ConfirmNotNull(callWithLockingBypassed, "callWithLockingBypassed");
		using (EventReceiverUtility.GetDisabledEventFiringScope())
		{
			if ((int)item.FileSystemObjectType == 0 && IsLocked(item) && item.File != null && (int)item.File.CheckOutType != 2 && ((SPMember)item.File.CheckedOutByUser).ID == 1073741823)
			{
				if (((SPMember)item.Web.CurrentUser).ID != 1073741823)
				{
					throw new UnauthorizedAccessException();
				}
				SPResourcePath path = item.Path;
				string url = item.Web.Site.Url;
				item.File.UndoCheckOut();
				item = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/15/2016", "CommonUtilitiesResourcePath")) ? GetListItemFromWeb(item.Web, path.DecodedUrl) : GetListItemFromWeb(item.Web, path));
				try
				{
					callWithLockingBypassed(item);
					return;
				}
				finally
				{
					try
					{
						item.File.CheckOut();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1701601590u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "BypassLocks : Failed to CheckOut item : {0}. Exception Message : {1}, Stack Trace : {2}", item.File.Url, ex.Message, ex.StackTrace);
						SPSite val = new SPSite(url);
						try
						{
							SPWeb val2 = val.OpenWeb();
							try
							{
								item = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/15/2016", "CommonUtilitiesResourcePath")) ? GetListItemFromWeb(item.Web, path.DecodedUrl) : GetListItemFromWeb(item.Web, path));
								item.File.CheckOut();
							}
							finally
							{
								((IDisposable)val2)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
					}
				}
			}
			callWithLockingBypassed(item);
		}
	}

	internal static bool IsLayoutsPage(string layoutsPageUrl)
	{
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(SPContext.Current.Web);
		PageLayout[] availablePageLayouts = publishingWeb.GetAvailablePageLayouts();
		layoutsPageUrl = GetServerRelativeUrlFromFullUrl(layoutsPageUrl);
		PageLayout[] array = availablePageLayouts;
		foreach (PageLayout pageLayout in array)
		{
			if (string.Compare(layoutsPageUrl, pageLayout.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsAbsoluteUrl(string strUrl)
	{
		bool result = true;
		int num = strUrl.IndexOf("//", StringComparison.Ordinal);
		if (num < 0 || num == checked(strUrl.Length - 2))
		{
			result = false;
		}
		return result;
	}

	internal static string GetServerRelativeUrlFromFullUrl(string strUrl)
	{
		checked
		{
			if (!string.IsNullOrEmpty(strUrl))
			{
				if (!IsAbsoluteUrl(strUrl))
				{
					throw new ArgumentNullException("strUrl");
				}
				int num = strUrl.IndexOf("//", StringComparison.Ordinal);
				int num2 = strUrl.IndexOf('/', num + 2);
				string text;
				if (num2 < 0)
				{
					text = "/";
				}
				else
				{
					text = strUrl.Substring(num2);
					if (text.Length > 1 && text[text.Length - 1] == '/')
					{
						text = text.Substring(0, text.Length - 1);
					}
				}
				return text;
			}
			return strUrl;
		}
	}

	internal static SPRegionalSettings GetContextRegionalSettings(SPWeb contextWeb)
	{
		if (contextWeb.CurrentUser != null && contextWeb.CurrentUser.RegionalSettings != null)
		{
			return contextWeb.CurrentUser.RegionalSettings;
		}
		return contextWeb.RegionalSettings;
	}

	internal static bool GetBooleanValueFromField(SPListItem item, Guid fieldId)
	{
		bool result = false;
		object fieldValueIfContains = GetFieldValueIfContains(item, fieldId);
		if (fieldValueIfContains != null)
		{
			result = (bool)fieldValueIfContains;
		}
		return result;
	}

	internal static Unit GetVideoDimensionInPixels(SPListItem item, Guid fieldId)
	{
		int num = 0;
		object fieldValueIfContains = GetFieldValueIfContains(item, fieldId);
		if (fieldValueIfContains != null)
		{
			num = (int)fieldValueIfContains;
		}
		return new Unit(num, UnitType.Pixel);
	}

	internal static string GetDefaultMediaSourceUrl(SPListItem videoSetItem)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (videoSetItem != null)
		{
			SPContentTypeId contentTypeId = videoSetItem.ContentTypeId;
			if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(MediaConstants.VideoSetContentTypeId))
			{
				string urlValueFromFieldIfContains = GetUrlValueFromFieldIfContains(videoSetItem, FieldId.VideoSetUserOverrideEncoding);
				if (string.IsNullOrEmpty(urlValueFromFieldIfContains))
				{
					urlValueFromFieldIfContains = GetUrlValueFromFieldIfContains(videoSetItem, FieldId.VideoSetDefaultEncoding);
				}
				if (string.IsNullOrEmpty(urlValueFromFieldIfContains))
				{
					urlValueFromFieldIfContains = GetUrlValueFromFieldIfContains(videoSetItem, FieldId.VideoSetExternalLink);
				}
				return urlValueFromFieldIfContains;
			}
		}
		return string.Empty;
	}

	internal static string GetUrlValueFromFieldIfContains(SPListItem item, Guid fieldId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		string result = null;
		object fieldValueIfContains = GetFieldValueIfContains(item, fieldId);
		if (fieldValueIfContains != null)
		{
			SPFieldUrlValue val = new SPFieldUrlValue(fieldValueIfContains.ToString());
			result = val.Url;
		}
		return result;
	}

	internal static object GetFieldValueIfContains(SPListItem item, Guid fieldId)
	{
		object result = null;
		if (item != null && fieldId != Guid.Empty && ((SPItem)item).Fields.Contains(fieldId))
		{
			result = item[fieldId];
		}
		return result;
	}

	internal static void ActivateFeature(SPFeatureCollection features, Guid featureId, string project)
	{
		ULS.SendTraceTag(104007u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding Required {0} Features. Guid '{1}'", project, featureId.ToString());
		if (features[featureId] == null)
		{
			features.Add(featureId);
			ULS.SendTraceTag(104008u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Added Required {0} Features. Guid '{1}'", project, featureId.ToString());
		}
		else
		{
			ULS.SendTraceTag(104009u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Skipped Adding Required {0} Features. Guid '{1}' since it already exists", project, featureId.ToString());
		}
	}

	internal static void DeactivateFeature(SPFeatureCollection features, Guid featureId, string project)
	{
		ULS.SendTraceTag(2371935u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Deactivating feature {0} Features. Guid '{1}'", project, featureId.ToString());
		if (features[featureId] != null)
		{
			features.Remove(featureId);
			ULS.SendTraceTag(2371936u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Deactivated feature {0} Features. Guid '{1}'", project, featureId.ToString());
		}
		else
		{
			ULS.SendTraceTag(2371937u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Skipped deactivating {0} Features. Guid '{1}' since it already deactivated", project, featureId.ToString());
		}
	}

	internal static object RunActionOnListItemFromUrl(string source, object additionalData, SPListItemActionDelegate itemDelegate)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected O, but got Unknown
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		ConfirmNotNull(source, "source");
		if (SPUrlUtility.IsUrlRelative(source) && SPContext.Current != null && SPContext.Current.Site != null)
		{
			source = SPUtility.GetFullUrl(SPContext.Current.Site, source);
		}
		object result = null;
		SPSite val = null;
		SPWeb val2 = null;
		SPListItem val3 = null;
		SuppressAccessDeniedRedirectInScope val4 = new SuppressAccessDeniedRedirectInScope();
		try
		{
			SPMonitoredScope val5 = new SPMonitoredScope("CommonUtilities: RunActionOnListItemFromUrl - trying to get the item", 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
			try
			{
				try
				{
					val = new SPSite(source);
					val2 = val.OpenWeb();
					if (val2 == null)
					{
						throw new FileNotFoundException();
					}
					Uri uri = new Uri(source);
					string text = default(string);
					if (SPUtility.DetermineRedirectUrl(uri.LocalPath, (SPRedirectFlags)0, HttpContext.Current, string.Empty, ref text))
					{
						object obj = val2.GetObject(source);
						if (obj != null)
						{
							val3 = (SPListItem)((obj is SPListItem) ? obj : null);
							if (val3 == null)
							{
								SPFile val6 = (SPFile)((obj is SPFile) ? obj : null);
								if (val6 != null && !string.IsNullOrEmpty(uri.Query))
								{
									NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
									if (nameValueCollection != null && nameValueCollection.Count >= 2 && Guid.TryParse(nameValueCollection["List"], out var result2) && int.TryParse(nameValueCollection["ID"], out var result3))
									{
										SPList val7 = val2.Lists[result2];
										val3 = val7.GetItemById(result3);
									}
								}
							}
						}
					}
				}
				catch (UriFormatException ex)
				{
					ULS.SendExceptionTag(82522u, ULSCat.msoulscat_CMS_Publishing, ex, "CommonUtilities: RunActionOnListItemFromUrl failed due to {0}. Stacktrace: {1}.", ex.Message, ex.StackTrace);
				}
				catch (FileNotFoundException ex2)
				{
					ULS.SendExceptionTag(82523u, ULSCat.msoulscat_CMS_Publishing, ex2, "CommonUtilities: RunActionOnListItemFromUrl failed due to {0}. Stacktrace: {1}.", ex2.Message, ex2.StackTrace);
				}
				catch (ArgumentException ex3)
				{
					ULS.SendExceptionTag(82524u, ULSCat.msoulscat_CMS_Publishing, ex3, "CommonUtilities: RunActionOnListItemFromUrl failed due to {0}. Stacktrace: {1}.", ex3.Message, ex3.StackTrace);
				}
				catch (UnauthorizedAccessException ex4)
				{
					ULS.SendExceptionTag(82525u, ULSCat.msoulscat_CMS_Publishing, ex4, "CommonUtilities: RunActionOnListItemFromUrl failed due to {0}. Stacktrace: {1}.", ex4.Message, ex4.StackTrace);
				}
				finally
				{
					if (itemDelegate != null)
					{
						SPMonitoredScope val8 = new SPMonitoredScope("CommonUtilities: RunActionOnListItemFromUrl - running delegate on the item", 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
						try
						{
							result = itemDelegate(val3, additionalData);
						}
						finally
						{
							((IDisposable)val8)?.Dispose();
						}
					}
					if (val2 != null)
					{
						val2.Close();
					}
					if (val != null)
					{
						val.Close();
					}
				}
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val4)?.Dispose();
		}
		return result;
	}

	internal static bool IsFatalException(Exception ex)
	{
		if (!(ex is AccessViolationException) && !(ex is AppDomainUnloadedException) && !(ex is OutOfMemoryException) && !(ex is StackOverflowException) && !(ex is SecurityException) && !(ex is SEHException) && !(ex is ThreadAbortException) && !(ex is BadImageFormatException))
		{
			return ex is MissingMethodException;
		}
		return true;
	}

	internal static void SetDefaultContentType(SPList list, SPContentTypeId contentTypeId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(832347u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "SetDefaultContentType: Start: set content type having id '{0}' as the default content type on list '{1}' in web '{2}'.", contentTypeId, list.Title, list.ParentWeb.ServerRelativeUrl);
		SPFolder rootFolder = list.RootFolder;
		SetDefaultContentType(rootFolder, contentTypeId);
		ULS.SendTraceTag(832350u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "SetDefaultContentType: End: set content type having id '{0}' as the default content type on list '{1}' in web '{2}'.", contentTypeId, list.Title, list.ParentWeb.ServerRelativeUrl);
	}

	internal static void SetDefaultContentType(SPFolder folder, SPContentTypeId contentTypeId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		IList<SPContentType> contentTypeOrder = folder.ContentTypeOrder;
		SPContentType val = null;
		int i;
		for (i = 0; i < contentTypeOrder.Count; i = checked(i + 1))
		{
			val = contentTypeOrder[i];
			SPContentTypeId id = val.Id;
			if (((SPContentTypeId)(ref id)).IsChildOf(contentTypeId))
			{
				break;
			}
		}
		if (val != null && i < contentTypeOrder.Count)
		{
			if (i == 0)
			{
				ULS.SendTraceTag(832348u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "SetDefaultContentType: content type having id '{0}' is already the default one in folder '{1}'.", contentTypeId, folder.ServerRelativePath);
			}
			else
			{
				contentTypeOrder.RemoveAt(i);
				contentTypeOrder.Insert(0, val);
				folder.UniqueContentTypeOrder = contentTypeOrder;
				folder.Update();
			}
		}
		else
		{
			ULS.SendTraceTag(832349u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "SetDefaultContentType: content type having id '{0}' is not found in folder '{1}'.", contentTypeId, folder.ServerRelativePath);
		}
	}

	internal static void RemoveContentTypeFromMasterPageGalleryNewMenu(SPList masterPageList, SPContentTypeId contentTypeId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(550292u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Start: remove content type having id '{0}' from ContentTypeOrder of the master page gallery.", contentTypeId);
		SPFolder rootFolder = masterPageList.RootFolder;
		IList<SPContentType> contentTypeOrder = rootFolder.ContentTypeOrder;
		for (int i = 0; i < contentTypeOrder.Count; i = checked(i + 1))
		{
			SPContentType val = contentTypeOrder[i];
			SPContentTypeId id = val.Id;
			if (((SPContentTypeId)(ref id)).IsChildOf(contentTypeId))
			{
				ULS.SendTraceTag(550293u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Found content type having id '{0}'.", contentTypeId);
				contentTypeOrder.RemoveAt(i);
				rootFolder.UniqueContentTypeOrder = contentTypeOrder;
				rootFolder.Update();
				break;
			}
		}
		ULS.SendTraceTag(550294u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "End: remove content type having id '{0}' from ContentTypeOrder of the master page gallery.", contentTypeId);
	}

	internal static string ToQueryString(NameValueCollection nvc, bool appendToExistingQueryString)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
		{
			appendToExistingQueryString ? "&" : "?",
			string.Join("&", Array.ConvertAll(nvc.AllKeys, (string key) => string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2]
			{
				HttpUtility.UrlEncode(key),
				SPHttpUtility.UrlKeyValueEncode(nvc[key])
			})))
		});
	}

	internal static bool IsUrlContainsQueryString(string url)
	{
		return url.IndexOf("?", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	internal static List<SPDocumentLibrary> GetActionableDocumentLibraries(SPWeb web, bool requireAddListItemsPermissions)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between I4 and Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between I4 and Unknown
		using (new SuppressAccessDeniedRedirectInScope())
		{
			List<SPDocumentLibrary> list = new List<SPDocumentLibrary>();
			foreach (SPList item in (SPBaseCollection)web.Lists)
			{
				SPList val = item;
				try
				{
					SPDocumentLibrary val2 = (SPDocumentLibrary)(object)((val is SPDocumentLibrary) ? val : null);
					if (val2 != null && !((SPList)val2).Hidden && 1 == (int)((SPList)val2).BaseType && 119 != (int)((SPList)val2).BaseTemplate && !val2.IsCatalog && (!requireAddListItemsPermissions || (requireAddListItemsPermissions && val.DoesUserHavePermissions((SPBasePermissions)2, false))))
					{
						list.Add(val2);
					}
				}
				catch (UnauthorizedAccessException)
				{
				}
				catch (SPException)
				{
				}
			}
			return list;
		}
	}

	internal static int GetBestDefaultAssetLibraryIndex(SPWeb web, List<SPDocumentLibrary> lists, List<string> suggestedBrowserLocations)
	{
		var source = lists.Select((SPDocumentLibrary list, int index) => new
		{
			List = list,
			Index = index
		});
		int result = -1;
		var enumerable = source.Where(l => ((SPList)l.List).IsSiteAssetsLibrary);
		if (enumerable.Count() == 1)
		{
			return enumerable.FirstOrDefault().Index;
		}
		if (suggestedBrowserLocations != null && suggestedBrowserLocations.Count > 0)
		{
			return result;
		}
		if (enumerable.Count() > 1)
		{
			source = enumerable;
			result = source.FirstOrDefault().Index;
		}
		string[] array = new string[3]
		{
			SPUtility.GetLocalizedString("$Resources:cmscore,ListNameImages;", "cmscore", web.Language),
			SPUtility.GetLocalizedString("$Resources:cmscore,ListNameRootImages;", "cmscore", web.Language),
			SPUtility.GetLocalizedString("$Resources:core,webpageassetList;", "core", web.Language)
		};
		foreach (string name in array)
		{
			if (!string.IsNullOrEmpty(name))
			{
				enumerable = source.Where(l => ((SPList)l.List).Title.Equals(name));
				if (enumerable.Count() >= 1)
				{
					return enumerable.FirstOrDefault().Index;
				}
			}
		}
		return result;
	}

	internal static void LoadXmlString(XmlDocument xmldoc, string strXml)
	{
		if (xmldoc == null)
		{
			throw new ArgumentNullException("xmldoc");
		}
		using StringReader input = new StringReader(strXml);
		using XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmldoc.Load(xmlTextReader);
	}

	internal static Guid GetSubscriptionIdForSite(SPSite site)
	{
		Guid guid = Guid.Empty;
		if (site.SiteSubscription != null)
		{
			guid = site.SiteSubscription.Id.Id;
		}
		if (guid == Guid.Empty)
		{
			return SPServiceApplicationUtilities.DefaultPartitionId;
		}
		return guid;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static Guid GetSubscriptionIdForSite(TaxonomySession taxonomySession)
	{
		SPSiteSubscriptionIdentifier siteSubscriptionId = taxonomySession.Context.ServiceContext.SiteSubscriptionId;
		if (siteSubscriptionId.Id == Guid.Empty)
		{
			return SPServiceApplicationUtilities.DefaultPartitionId;
		}
		return siteSubscriptionId.Id;
	}

	[PoundPercentUnsafe("Use ConvertToValidUrlFileName(leafName, char, bool).", "75269bfc-ff6d-45f4-a977-1041d471c7d6")]
	internal static string ConvertToValidUrlFileName(string leafName)
	{
		return ConvertToValidUrlFileName(leafName, '-');
	}

	internal static string ConvertToValidUrlFileName(string leafName, char charToReplaceInvalidChar)
	{
		return ConvertToValidUrlFileName(leafName, charToReplaceInvalidChar, allowPoundPercent: false);
	}

	internal static string ConvertToValidUrlFileName(string leafName, char charToReplaceInvalidChar, bool allowPoundPercent)
	{
		if (string.IsNullOrEmpty(leafName))
		{
			throw new ArgumentNullException("leafName");
		}
		if (SPUrlUtility.IsLegalFileName(leafName, false, allowPoundPercent))
		{
			return leafName;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (charToReplaceInvalidChar != 0 && !SPUrlUtility.IsLegalCharInLeafName(charToReplaceInvalidChar, allowPoundPercent))
		{
			ULS.SendTraceTag(1585699u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ConvertToValidUrlFileName: Ignoring replacement character {0} since it is illegal", charToReplaceInvalidChar);
			charToReplaceInvalidChar = '\0';
		}
		bool flag = charToReplaceInvalidChar != '\0';
		string text = leafName.Trim().Trim('.');
		char c = '\0';
		bool flag2 = false;
		char[] array = text.ToCharArray();
		foreach (char c2 in array)
		{
			if (!SPUrlUtility.IsLegalCharInLeafName(c2, allowPoundPercent) || (c2 == '.' && c == '.'))
			{
				flag2 = true;
				continue;
			}
			if (flag2 && flag)
			{
				stringBuilder.Append(charToReplaceInvalidChar);
				flag2 = false;
			}
			stringBuilder.Append(c2);
			c = c2;
		}
		return stringBuilder.ToString();
	}

	internal static Control FindControlByWalking(Control namingContainer, string id)
	{
		Control control = null;
		ULS.ShipAssertTag(1639518u, ULSCat.msoulscat_CMS_Publishing, namingContainer != null, "The namingContainer parameter cannot be null");
		ULS.ShipAssertTag(1639519u, ULSCat.msoulscat_CMS_Publishing, !string.IsNullOrEmpty(id), "The id parameter cannot be null or empty");
		control = namingContainer.FindControl(id);
		if (control != null)
		{
			return control;
		}
		return FindControlByWalkingInner(namingContainer.Page, id);
	}

	internal static Control FindControlByWalkingInner(Control rootControl, string id)
	{
		if (string.Compare(rootControl.ID, id, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return rootControl;
		}
		foreach (Control control2 in rootControl.Controls)
		{
			Control control = FindControlByWalkingInner(control2, id);
			if (control != null)
			{
				return control;
			}
		}
		return null;
	}

	internal static string GetRegionContentAsDesignTimeHtmlIfSingleRegionDesigner(string baseDesignTimeHtml, DesignerRegionCollection regions)
	{
		string result = baseDesignTimeHtml;
		if (regions != null && regions.Count == 1 && regions[0] is EditableDesignerRegion editableDesignerRegion && !string.IsNullOrWhiteSpace(editableDesignerRegion.Content))
		{
			result = editableDesignerRegion.Content;
		}
		return result;
	}

	internal static string GetRealCurrentAbsoluteUriOrEmptyString()
	{
		string result = string.Empty;
		if (CurrentUri != null && CurrentUri.AbsoluteUri != null)
		{
			result = CurrentUri.AbsoluteUri;
		}
		return result;
	}

	internal static bool IsWexVideoPortalBlobCache404WithMultiplePortsOnAAMZoneEnabled()
	{
		return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexVideoPortalBlobCache404WithMultiplePortsOnAAMZone);
	}

	internal static bool IsGlobalSnapshotFeatureEnabled(ExpFeatureId featureId)
	{
		bool result = false;
		VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
		if (globalSnapshot != null)
		{
			IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
			if (expFeature != null)
			{
				result = expFeature.Enabled;
			}
		}
		return result;
	}

	internal static void AddOrUpdateProperty(SPWeb web, string propertyName, string targetValue)
	{
		SPPropertyBag properties = web.Properties;
		if (((StringDictionary)(object)properties).ContainsKey(propertyName))
		{
			string text = ((StringDictionary)(object)properties)[propertyName];
			string output = string.Format(CultureInfo.InvariantCulture, "Changing value for [propertyName={0}], [currentValue={1}], [targetValue={2}]", new object[3] { propertyName, text, targetValue });
			ULS.SendTraceTag(4777306u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, output);
			((StringDictionary)(object)properties)[propertyName] = ((targetValue == null) ? string.Empty : targetValue);
		}
		else
		{
			string output2 = string.Format(CultureInfo.InvariantCulture, "Adding value for [propertyName={0}] to [targetValue={1}]", new object[2] { propertyName, targetValue });
			ULS.SendTraceTag(4777307u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, output2);
			((StringDictionary)(object)properties).Add(propertyName, (targetValue == null) ? string.Empty : targetValue);
		}
		properties.Update();
	}

	internal static void AddOrUpdateProperty(SPList list, string propertyName, string targetValue)
	{
		if (list != null && list.RootFolder != null && list.RootFolder.Properties != null)
		{
			Hashtable properties = list.RootFolder.Properties;
			properties[propertyName] = targetValue;
		}
	}

	internal static string GetStringProperty(SPWeb web, string propertyName)
	{
		SPPropertyBag properties = web.Properties;
		if (((StringDictionary)(object)properties).ContainsKey(propertyName))
		{
			return ((StringDictionary)(object)properties)[propertyName];
		}
		return string.Empty;
	}

	internal static string GetStringProperty(SPList list, string propertyName)
	{
		string result = string.Empty;
		if (list != null && list.RootFolder != null && list.RootFolder.Properties != null)
		{
			result = GetStringProperty(list.RootFolder.Properties, propertyName, string.Empty);
		}
		return result;
	}

	internal static int GetIntegerProperty(SPWeb web, string propertyName)
	{
		SPPropertyBag properties = web.Properties;
		string empty = string.Empty;
		int result = 0;
		if (((StringDictionary)(object)properties).ContainsKey(propertyName))
		{
			empty = ((StringDictionary)(object)properties)[propertyName];
			ValidateString("currentValue", empty);
			if (int.TryParse(empty, out result))
			{
				return result;
			}
			string output = string.Format(CultureInfo.InvariantCulture, "GetIntegerProperty: The string value [{0}] can not be parsed.", new object[1] { empty });
			ULS.SendTraceTag(4777308u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, output);
		}
		return result;
	}

	internal static void ValidateNotNull(string name, object value)
	{
		if (value == null)
		{
			ArgumentNullException ex = new ArgumentNullException(name);
			ULS.SendExceptionTag(4777309u, ULSCat.msoulscat_CMS_Publishing, ex);
			throw ex;
		}
	}

	internal static void ValidateString(string name, string value)
	{
		ValidateNotNull(name, value);
		if (value.Trim().Length == 0)
		{
			ArgumentException ex = new ArgumentException(name);
			ULS.SendExceptionTag(4777310u, ULSCat.msoulscat_CMS_Publishing, ex);
			throw ex;
		}
	}

	internal static T ParseEnum<T>(string value, T defaultValue)
	{
		if (Enum.IsDefined(typeof(T), value))
		{
			return (T)Enum.Parse(typeof(T), value);
		}
		if (int.TryParse(value, out var result) && Enum.IsDefined(typeof(T), result))
		{
			return (T)Enum.ToObject(typeof(T), result);
		}
		string output = string.Format(CultureInfo.InvariantCulture, "ParseEnum: The string value [{0}] can not be parsed.", new object[1] { value });
		ULS.SendTraceTag(4777311u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, output);
		return defaultValue;
	}

	internal static TaxonomyField GetVideoCategoryField(SPList channelList)
	{
		TaxonomyField taxonomyField = null;
		if (channelList.Fields.Contains(FieldId.VideoCategory))
		{
			taxonomyField = channelList.Fields[FieldId.VideoCategory] as TaxonomyField;
		}
		if (taxonomyField == null)
		{
			throw new ArgumentException("The specified list must have a VideoCategory field.");
		}
		return taxonomyField;
	}

	internal static void BindVideoCategoryForChannel(SPList channelList, Guid termStoreId, Guid termSetId)
	{
		TaxonomyField videoCategoryField = GetVideoCategoryField(channelList);
		videoCategoryField.SspId = termStoreId;
		videoCategoryField.TermSetId = termSetId;
		((SPField)videoCategoryField).Update();
	}

	internal static Guid GetTermSetIdForVideoCategory(SPList channelList)
	{
		TaxonomyField videoCategoryField = GetVideoCategoryField(channelList);
		return videoCategoryField.TermSetId;
	}

	internal static Guid GetTermStoreIdForVideoCategory(SPList channelList)
	{
		TaxonomyField videoCategoryField = GetVideoCategoryField(channelList);
		return videoCategoryField.SspId;
	}

	internal static void RemoveAllPermissions(SPSecurableObject obj)
	{
		obj.BreakRoleInheritance(false, true);
		SPRoleAssignmentCollection roleAssignments = obj.RoleAssignments;
		checked
		{
			for (int num = ((SPBaseCollection)roleAssignments).Count - 1; num >= 0; num--)
			{
				roleAssignments.Remove(num);
			}
		}
	}

	internal static void GrantPermission(SPSecurableObject obj, SPRoleDefinition roleDefinition, SPPrincipal principal)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ConfirmNotNull(obj, "obj");
		ConfirmNotNull(roleDefinition, "roleDefinition");
		ConfirmNotNull(principal, "principal");
		SPRoleAssignment val = new SPRoleAssignment(principal);
		if (!val.RoleDefinitionBindings.Contains(roleDefinition))
		{
			val.RoleDefinitionBindings.Add(roleDefinition);
			obj.RoleAssignments.Add(val);
		}
	}

	internal static void RemovePermission(SPSecurableObject obj, SPRoleDefinition roleDefinition, SPPrincipal principal)
	{
		ConfirmNotNull(obj, "obj");
		ConfirmNotNull(roleDefinition, "roleDefinition");
		ConfirmNotNull(principal, "principal");
		SPRoleAssignment assignmentByPrincipal = obj.RoleAssignments.GetAssignmentByPrincipal(principal);
		if (assignmentByPrincipal.RoleDefinitionBindings.Contains(roleDefinition))
		{
			assignmentByPrincipal.RoleDefinitionBindings.Remove(roleDefinition);
			assignmentByPrincipal.Update();
		}
	}

	internal static bool DoesPrincipalExistInUserCollection(SPPrincipal principal, SPUserCollection users)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		ConfirmNotNull(principal, "principal");
		ConfirmNotNull(users, "users");
		bool result = false;
		SPUser val = (SPUser)(object)((principal is SPUser) ? principal : null);
		if (val != null)
		{
			foreach (SPUser item in (SPBaseCollection)users)
			{
				SPUser val2 = item;
				if (val2.SystemUserKey == val.SystemUserKey)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	internal static void SetMemoryPressureLow()
	{
		try
		{
			typeof(BitmapImage).Assembly.GetType("MS.Internal.MemoryPressure").GetField("_totalMemory", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, -4611686018427387904L);
			LogMemoryPressure();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18441157u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "Failed to set MS.Internal.MemoryPressure _totalMemory field. The error was {0}", ex.Message);
		}
	}

	internal static void LogMemoryPressure()
	{
		try
		{
			object value = typeof(BitmapImage).Assembly.GetType("MS.Internal.MemoryPressure").GetField("_totalMemory", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
			ULS.SendTraceTag(18441158u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "MS.Internal.MemoryPressure _totalMemory field value is currently: {0}", ((long)value).ToString());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18441159u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "Failed to get MS.Internal.MemoryPressure _totalMemory field. The error was {0}", ex.Message);
		}
	}

	internal static bool BaseETagsMatch(string incomingETag, string currentETag)
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(incomingETag) && !string.IsNullOrEmpty(currentETag))
		{
			Regex regex = new Regex("([a-z0-9]{8}[-][a-z0-9]{4}[-][a-z0-9]{4}[-][a-z0-9]{4}[-][a-z0-9]{12})", RegexOptions.IgnoreCase);
			Match match = regex.Match(incomingETag);
			Match match2 = regex.Match(currentETag);
			if (match != null && match2 != null && !string.IsNullOrEmpty(match.Value) && !string.IsNullOrEmpty(match2.Value) && match.Value.StartsWith(match2.Value))
			{
				flag = true;
			}
			ULS.SendTraceTag(18482715u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "[INFO] Incoming request with etag ('{0}') begins with the GUID of current one ('{1}'): {2}", incomingETag, currentETag, flag);
		}
		else
		{
			ULS.SendTraceTag(18482716u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "[INFO] One or both of the eTags being tested are null so returning.");
		}
		return flag;
	}

	internal static bool IsImageRenditionETag(string etag)
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(etag))
		{
			Regex regex = new Regex("([a-z0-9]{8}[-][a-z0-9]{4}[-][a-z0-9]{4}[-][a-z0-9]{4}[-][a-z0-9]{12}).+rend", RegexOptions.IgnoreCase);
			Match match = regex.Match(etag);
			if (match != null && match.Success)
			{
				flag = true;
			}
			ULS.SendTraceTag(18482717u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "[INFO] ETag ('{0}') appears to be an image rendition ETag: {1}.", etag, flag);
		}
		else
		{
			ULS.SendTraceTag(18482718u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "[INFO] ETag being tested appears to be null so returning.");
		}
		return flag;
	}

	internal static SPGroup AddSPGroup(SPWeb web, SPUser owner, SPGroup groupOwner, string locGroupResourceName, string locGroupResourceDesc, bool addOwnerToGroup, bool setGroupOwnerToItself)
	{
		ConfirmNotNull(web, "web");
		SPGroup val = null;
		ULS.SendTraceTag(6140307u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding security group. Name='{0}'", locGroupResourceName);
		val = GetGroup(web, locGroupResourceName);
		if (val == null)
		{
			ULS.SendTraceTag(6140308u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Group does not exist. Creating group for web: {0}", web.Url);
			string text = NormalizeSharePointGroupName(locGroupResourceName, web.Title);
			SPGroupCollection siteGroups = web.SiteGroups;
			SPUser val2 = (addOwnerToGroup ? owner : null);
			SPMember val3 = (SPMember)((groupOwner != null) ? ((object)groupOwner) : ((object)owner));
			siteGroups.Add(text, val3, val2, locGroupResourceDesc);
			val = web.SiteGroups[text];
			UpdateGroupDescInUserInfoList(web, val, locGroupResourceDesc, locGroupResourceDesc);
		}
		if (setGroupOwnerToItself && val.Owner.ID != ((SPMember)val).ID)
		{
			val.Owner = (SPMember)(object)val;
			val.Update();
		}
		return val;
	}

	internal static void AddSPRole(SPWeb web, string locRoleResourceName, string locRoleResourceDesc)
	{
		AddSPRole(web, locRoleResourceName, locRoleResourceDesc, (SPRoleType)0, (SPBasePermissions)0);
	}

	internal static void AddSPRole(SPWeb web, string locRoleResourceName, string locRoleResourceDesc, SPRoleType baseRole, SPBasePermissions permissionsMask)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Invalid comparison between Unknown and I8
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		ConfirmNotNull(web, "web");
		ULS.SendTraceTag(6140309u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding security role. Name='{0}'", locRoleResourceName);
		SPRoleDefinition sPRoleDefinition = GetSPRoleDefinition(web, locRoleResourceName);
		if (sPRoleDefinition == null)
		{
			ULS.SendTraceTag(6140310u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Role does not exist. Creating role for web: {0}", web.Url);
			sPRoleDefinition = new SPRoleDefinition();
			sPRoleDefinition.Name = locRoleResourceName;
			sPRoleDefinition.Description = locRoleResourceDesc;
			if ((int)baseRole != 0)
			{
				SPRoleDefinition byType = web.RoleDefinitions.GetByType(baseRole);
				sPRoleDefinition.BasePermissions = byType.BasePermissions;
			}
			if ((long)permissionsMask != 0)
			{
				sPRoleDefinition.BasePermissions |= permissionsMask;
			}
			web.RoleDefinitions.Add(sPRoleDefinition);
		}
	}

	internal static void GrantPermissionsToGroup(SPWeb web, SPGroup group, SPRoleDefinition roleDefinition)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		ConfirmNotNull(web, "web");
		ConfirmNotNull(group, "group");
		ConfirmNotNull(roleDefinition, "roleDefinition");
		ULS.SendTraceTag(6140311u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Granting permissions to group. Name='{0}'", ((SPPrincipal)group).Name);
		SPRoleDefinitionBindingCollection val = new SPRoleDefinitionBindingCollection();
		val.Add(roleDefinition);
		SPRoleAssignment val2 = new SPRoleAssignment((SPPrincipal)(object)group);
		val2.ImportRoleDefinitionBindings(val);
		((SPSecurableObject)web).RoleAssignments.AddToCurrentScopeOnly(val2);
	}

	internal static SPRoleDefinition GetSPRoleDefinition(SPWeb web, string roleName)
	{
		ConfirmNotNull(web, "web");
		SPRoleDefinition result = null;
		int count = ((SPBaseCollection)web.RoleDefinitions).Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			SPRoleDefinition val = web.RoleDefinitions[i];
			if (string.Compare(val.Name, roleName, ignoreCase: true, web.UICulture) == 0)
			{
				result = val;
				break;
			}
		}
		return result;
	}

	internal static List<SPRoleDefinition> GetSPRoleDefinitionCollectionFromGroup(SPWeb web, SPGroup group)
	{
		ConfirmNotNull(web, "web");
		ConfirmNotNull(group, "group");
		List<SPRoleDefinition> list = new List<SPRoleDefinition>();
		SPRoleDefinition val = null;
		if (group != null)
		{
			SPRoleAssignment assignmentByPrincipal = ((SPSecurableObject)web).RoleAssignments.GetAssignmentByPrincipal((SPPrincipal)(object)group);
			if (assignmentByPrincipal != null)
			{
				for (int i = 0; i < ((SPBaseCollection)assignmentByPrincipal.RoleDefinitionBindings).Count; i = checked(i + 1))
				{
					val = assignmentByPrincipal.RoleDefinitionBindings[i];
					if (val != null)
					{
						list.Add(val);
					}
				}
			}
		}
		return list;
	}

	internal static void AddAllUsersToGroup(SPSite site, SPGroup group, bool isEveryone)
	{
		//IL_00aa: Expected O, but got Unknown
		//IL_011f: Expected O, but got Unknown
		ConfirmNotNull(site, "site");
		ConfirmNotNull(site.RootWeb, "site.RootWeb");
		ConfirmNotNull(site.WebApplication, "site.WebApplication");
		ConfirmNotNull(group, "group");
		SPWeb rootWeb = site.RootWeb;
		SPUser val = null;
		if (site.WebApplication.UseClaimsAuthentication)
		{
			try
			{
				if (isEveryone)
				{
					string versionedString = SPResource.GetVersionedString15(site, site.RootWeb.UICulture, "AllUsersAuthenticatedClaimValue", new object[0]);
					val = EnsureClaimUser(site, includeShareByEmailGuestUsers: true, versionedString);
				}
				else
				{
					string displayName = SPResource.GetString(site.RootWeb.UICulture, "AllUsersExceptExternalClaimValue", new object[0]);
					val = EnsureClaimUser(site, includeShareByEmailGuestUsers: false, displayName);
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(6140312u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Monitorable, "Unable to add AllAuthenticatedUsersSid as an SPUser. This is normal in a non-Claims-Auth case. Exception: '{0}'", ((object)ex2).ToString());
			}
		}
		else
		{
			try
			{
				string value = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null).Translate(typeof(NTAccount)).Value;
				SPResource.GetVersionedString15(site, site.RootWeb.UICulture, "AllUsersAuthenticatedClaimValue", new object[0]);
				val = rootWeb.EnsureUser(value);
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				ULS.SendTraceTag(6140313u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Monitorable, "Unable to add Windows-Auth-AllAuthenticatedUsers as an SPUser. This is normal in a non-Windows-Auth case. Exception: '{0}'", ((object)ex4).ToString());
			}
		}
		if (val != null)
		{
			group.AddUser(val);
		}
	}

	private static SPUser EnsureClaimUser(SPSite site, bool includeShareByEmailGuestUsers, string displayName)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		ConfirmNotNull(site, "site");
		ConfirmNotNull(site.RootWeb, "site.RootWeb");
		SPWeb rootWeb = site.RootWeb;
		Uri uri = new Uri(site.Url);
		SPClaimProviderOperationOptions val = (SPClaimProviderOperationOptions)0;
		string[] array = null;
		SPUser result = null;
		SPAllUsersClaimArguments val2 = new SPAllUsersClaimArguments(uri, true, includeShareByEmailGuestUsers);
		SPClaim val3 = SPClaimProviderOperations.CreateClaim(uri, val, array, (SPClaimArguments)(object)val2);
		if (val3 != null)
		{
			ULS.SendTraceTag(6140314u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Found a claim for includeShareByEmailGuestUsers = '{0}'.  Ensuring that the corresponding user has the correct display name.", includeShareByEmailGuestUsers);
			string text = SPClaimProviderManager.Local.EncodeClaim(val3);
			result = rootWeb.EnsureUser(text);
		}
		else
		{
			ULS.SendTraceTag(6140315u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Did not find a claim for includeShareByEmailGuestUsers = '{0}'.  No corresponding user to create or modify.", includeShareByEmailGuestUsers);
		}
		return result;
	}

	internal static SPGroup GetGroup(SPWeb web, string locGroupResourceName)
	{
		ConfirmNotNull(web, "web");
		locGroupResourceName = NormalizeSharePointGroupName(locGroupResourceName, web.Title);
		return GetSPGroup(web, locGroupResourceName);
	}

	private static SPGroup GetSPGroup(SPWeb web, string groupName)
	{
		ConfirmNotNull(web, "web");
		SPGroup result = null;
		int count = ((SPBaseCollection)web.SiteGroups).Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			SPGroup val = web.SiteGroups[i];
			if (string.Compare(((SPPrincipal)val).Name, groupName, ignoreCase: true, web.Locale) == 0)
			{
				result = val;
				break;
			}
		}
		return result;
	}

	private static void UpdateGroupDescInUserInfoList(SPWeb web, SPGroup group, string groupDesc, string groupDescRichText)
	{
		ConfirmNotNull(web, "web");
		ConfirmNotNull(group, "group");
		SPFieldMultiLineText val = null;
		try
		{
			SPField val2 = web.SiteUserInfoList.Fields[SPBuiltInFieldId.Notes];
			val = (SPFieldMultiLineText)(object)((val2 is SPFieldMultiLineText) ? val2 : null);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(6140316u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "CommonUtilities.UpdateGroupDescInUserInfoList: Notes field does not exist on the user info list for web: {0}", web.Url);
		}
		if (val != null)
		{
			string empty = string.Empty;
			empty = ((!val.RichText) ? groupDesc : groupDescRichText);
			SPListItem itemByIdSelectedFields = web.SiteUserInfoList.GetItemByIdSelectedFields(((SPMember)group).ID, new string[0]);
			((SPItem)itemByIdSelectedFields)[((SPField)val).InternalName] = empty;
			((SPItem)itemByIdSelectedFields).Update();
		}
	}

	internal static string NormalizeSharePointGroupName(string name, string webTitle)
	{
		name = name.Trim();
		checked
		{
			int num = name.Length - 255;
			if (num > 0)
			{
				name = name.Replace(webTitle, webTitle.Substring(0, webTitle.Length - num));
				if (name.Length > 255)
				{
					name = name.Substring(0, 255);
				}
			}
			char[] array = name.ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				if ("/\\[]:|<>+=;,?*'\"@".IndexOf(array[i]) >= 0)
				{
					array[i] = '_';
				}
			}
			return new string(array);
		}
	}

	internal static bool UserHasRights(ulong mask, SPBasePermissions requiredPermissions)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return (SPBasePermissions)(mask & requiredPermissions) == requiredPermissions;
	}

	internal static bool GetBooleanValueFromField(SPItem item, string propertyName)
	{
		bool result = false;
		object obj = item[propertyName];
		if (obj != null)
		{
			bool.TryParse(obj.ToString(), out result);
		}
		return result;
	}

	internal static bool IsSiteMaster(string url)
	{
		bool result = false;
		if (url != null)
		{
			result = url.StartsWith(SiteMasterUrlPrefix, StringComparison.OrdinalIgnoreCase);
		}
		return result;
	}

	internal static SPListItem DeleteAllSPListItemsButReturnLastByID(SPListItemCollection items)
	{
		ConfirmNotNull(items, "items");
		SPListItem result = null;
		checked
		{
			if (((SPBaseCollection)items).Count > 0)
			{
				result = items[0];
				ULS.SendTraceTag(17588755u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "[INFO] Total items in the Portal Site Item collection is {0}.", ((SPBaseCollection)items).Count);
				for (int num = ((SPBaseCollection)items).Count - 1; num >= 1; num--)
				{
					try
					{
						((SPItem)items[num]).Delete();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(17588756u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "[ERROR] Exception while deleting SPListItem {0}: {1}.", ((SPItem)items[num]).ID, ex);
					}
				}
			}
			return result;
		}
	}

	internal static bool EnsureAssociatedGroups(SPWeb web)
	{
		bool flag = EnsureAssociatedVisitorGroup(web);
		bool flag2 = EnsureAssociatedMemberGroup(web);
		bool result = EnsureAssociatedOwnerGroup(web);
		if (flag && flag2)
		{
			return result;
		}
		return false;
	}

	internal static bool EnsureAssociatedVisitorGroup(SPWeb web)
	{
		return EnsureAssociatedGroup(web, "Visitors");
	}

	internal static bool EnsureAssociatedMemberGroup(SPWeb web)
	{
		return EnsureAssociatedGroup(web, "Members");
	}

	internal static bool EnsureAssociatedOwnerGroup(SPWeb web)
	{
		return EnsureAssociatedGroup(web, "Owners");
	}

	private static bool EnsureAssociatedGroup(SPWeb web, string associatedGroupName)
	{
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ConfirmNotNull(web, "web");
		ConfirmNotNull(associatedGroupName, "associatedGroupName");
		bool flag = true;
		bool skipWork = false;
		bool skipCreatedGroupUpdate = false;
		SPGroup associatedGroup = null;
		string localizedGroupName = string.Empty;
		CultureInfo cultureInfo = new CultureInfo(checked((int)web.Language));
		string text = web.AllProperties["vti_createdassociategroups"] as string;
		StringBuilder sb = new StringBuilder((text == null) ? "" : text);
		switch (associatedGroupName)
		{
		case "Visitors":
			associatedGroup = web.AssociatedVisitorGroup;
			localizedGroupName = SPResource.GetString(cultureInfo, "DefaultVisitorGroupName", new object[1] { web.Title });
			break;
		case "Members":
			associatedGroup = web.AssociatedMemberGroup;
			localizedGroupName = SPResource.GetString(cultureInfo, "DefaultMemberGroupName", new object[1] { web.Title });
			break;
		case "Owners":
			associatedGroup = web.AssociatedOwnerGroup;
			localizedGroupName = SPResource.GetString(cultureInfo, "DefaultOwnerGroupName", new object[1] { web.Title });
			break;
		default:
			ULS.SendTraceTag(17883938u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "[ERROR] We don't handle associated group {0}.", localizedGroupName);
			skipWork = true;
			break;
		}
		if (associatedGroup == null && !skipWork)
		{
			ULS.SendTraceTag(17883939u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "[INFO] Couldn't find associated group {0}; trying to repair.", localizedGroupName);
			GetDefaultAssociatedGroupsByName(web, out var defaultAssociatedVisitorGroup, out var defaultAssociatedMemberGroup, out var defaultAssociatedOwnerGroup);
			if (defaultAssociatedVisitorGroup == null && defaultAssociatedMemberGroup == null && defaultAssociatedOwnerGroup == null)
			{
				CreateDefaultAssociatedGroups(web);
				skipCreatedGroupUpdate = true;
			}
			flag = false;
			associatedGroup = web.Groups[localizedGroupName];
			if (associatedGroup != null)
			{
				ULS.SendTraceTag(17883968u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "[INFO] Found associated group {0} by name; trying to repair.", localizedGroupName);
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						try
						{
							switch (associatedGroupName)
							{
							case "Visitors":
								web.AssociatedVisitorGroup = associatedGroup;
								break;
							case "Members":
								web.AssociatedMemberGroup = associatedGroup;
								break;
							case "Owners":
								web.AssociatedOwnerGroup = associatedGroup;
								break;
							default:
								ULS.SendTraceTag(17883969u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "[ERROR] We can't assign group {0} to a web AssociatedGroup.", localizedGroupName);
								skipWork = true;
								break;
							}
							if (!skipWork)
							{
								if (!skipCreatedGroupUpdate)
								{
									if (sb.Length > 0)
									{
										sb.Append(';');
									}
									sb.Append(((SPMember)associatedGroup).ID.ToString(CultureInfo.InvariantCulture));
									web.AllProperties["vti_createdassociategroups"] = sb.ToString();
								}
								web.Update();
								ULS.SendTraceTag(17883970u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "[INFO] Fixed group {0}!.", localizedGroupName);
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(17883971u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "[ERROR] Failed to fix group {0}. Error:{1}.", localizedGroupName, ex);
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			else
			{
				ULS.SendTraceTag(17952913u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "[ERROR] Failed to fix group {0}; could not be regenerated.", localizedGroupName);
			}
		}
		ULS.SendTraceTag(17883972u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "[INFO] Found associated group {0} on first try: {1}.", localizedGroupName, flag);
		return flag;
	}

	internal static bool DefaultAssociatedGroupsExist(SPWeb web)
	{
		ConfirmNotNull(web, "web");
		bool result = true;
		SPGroup associatedOwnerGroup = web.AssociatedOwnerGroup;
		SPGroup associatedMemberGroup = web.AssociatedMemberGroup;
		SPGroup associatedVisitorGroup = web.AssociatedVisitorGroup;
		if (associatedOwnerGroup == null || associatedMemberGroup == null || associatedVisitorGroup == null)
		{
			ULS.SendTraceTag(17952914u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "An SPSite built in group was null for web: {0}, site: {1}, sitesubscription: {2}. Owners: {3} Members: {4} Visitors: {5}", web.ID, web.Site.ID, GetSubscriptionIdForSite(web.Site), (associatedOwnerGroup == null) ? "Null" : "Present", (associatedMemberGroup == null) ? "Null" : "Present", (associatedVisitorGroup == null) ? "Null" : "Present");
			result = false;
		}
		return result;
	}

	internal static bool CreateDefaultAssociatedGroups(SPWeb web)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ConfirmNotNull(web, "web");
		bool result = false;
		if (!DefaultAssociatedGroupsExist(web))
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					try
					{
						web.CreateDefaultAssociatedGroups((string)null, (string)null, web.Title);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(17952915u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "[ERROR] Failure during reprovisioning of default groups for web: {0}, site: {1}, sitesubscription: {2}. Error: {3}.", web.ID, web.Site.ID, GetSubscriptionIdForSite(web.Site), ex);
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			result = DefaultAssociatedGroupsExist(web);
		}
		return result;
	}

	internal static void GetDefaultAssociatedGroupsByName(SPWeb web, out SPGroup defaultAssociatedVisitorGroup, out SPGroup defaultAssociatedMemberGroup, out SPGroup defaultAssociatedOwnerGroup)
	{
		ConfirmNotNull(web, "web");
		CultureInfo cultureInfo = new CultureInfo(checked((int)web.Language));
		string groupName = SPResource.GetString(cultureInfo, "DefaultVisitorGroupName", new object[1] { web.Title });
		string groupName2 = SPResource.GetString(cultureInfo, "DefaultMemberGroupName", new object[1] { web.Title });
		string groupName3 = SPResource.GetString(cultureInfo, "DefaultOwnerGroupName", new object[1] { web.Title });
		defaultAssociatedVisitorGroup = TryGetSPGroupByName(web, groupName);
		defaultAssociatedMemberGroup = TryGetSPGroupByName(web, groupName2);
		defaultAssociatedOwnerGroup = TryGetSPGroupByName(web, groupName3);
	}

	internal static SPGroup TryGetSPGroupByName(SPWeb web, string groupName)
	{
		//IL_0012: Expected O, but got Unknown
		SPGroup result = null;
		try
		{
			result = web.Groups[groupName];
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (!((Exception)(object)ex2).Message.Equals(SPResource.GetString("CannotFindGroup", new object[0])))
			{
				throw;
			}
		}
		return result;
	}
}
