using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal class Utility
{
	internal delegate void EnsureWebDelegate();

	internal class ConfigSettings
	{
		private static bool __configSettingsInitialized;

		private static int __maxZoneParts = 50;

		private static int __maxUserCodeParts = -1;

		private static int __propertySizeLimit = -1;

		private static string __datasheetControlGuid = "65BCBEE4-7728-41a0-97BE-14E1CAE36AAE";

		private static bool __enableViewStateMac = true;

		private static Exception cacheException;

		internal static int MaxZoneParts
		{
			get
			{
				InitConfigSettings();
				return __maxZoneParts;
			}
		}

		internal static int MaxUserCodeParts
		{
			get
			{
				InitConfigSettings();
				return __maxUserCodeParts;
			}
		}

		internal static int PropertySizeLimit
		{
			get
			{
				InitConfigSettings();
				return __propertySizeLimit;
			}
		}

		internal static string DatasheetControlGuid
		{
			get
			{
				InitConfigSettings();
				return __datasheetControlGuid;
			}
		}

		internal static bool EnableViewStateMac
		{
			get
			{
				InitConfigSettings();
				return __enableViewStateMac;
			}
		}

		internal static void InitializeConfigSettingFromDictionary(IDictionary dictionary, string key, ref int i)
		{
			try
			{
				InitializeFromDictionary(dictionary, key, ref i);
			}
			catch
			{
				LogAndThrowMalformedConfigSetting(key);
			}
		}

		internal static void InitializeConfigSettingFromDictionary(IDictionary dictionary, string key, ref string s)
		{
			try
			{
				InitializeFromDictionary(dictionary, key, ref s);
			}
			catch
			{
				LogAndThrowMalformedConfigSetting(key);
			}
		}

		internal static void InitializeConfigSettingFromDictionary(IDictionary dictionary, string key, ref bool b)
		{
			try
			{
				InitializeFromDictionary(dictionary, key, ref b);
			}
			catch
			{
				LogAndThrowMalformedConfigSetting(key);
			}
		}

		internal static void LogAndThrowMalformedConfigSetting(string attribute)
		{
			ULSEvent.eventULS6633.Send(WebPartPageResource.GetString("BadConfigAttribute", attribute));
			cacheException = new WebPartPageUserException(SPResource.GetString("SafeModeFailedInitialize"));
			throw cacheException;
		}

		internal static void InitConfigSettings()
		{
			if (cacheException != null)
			{
				throw cacheException;
			}
			if (__configSettingsInitialized)
			{
				return;
			}
			IDictionary dictionary = (IDictionary)ConfigurationManager.GetSection("SharePoint/WebPartLimits");
			if (dictionary != null)
			{
				InitializeConfigSettingFromDictionary(dictionary, "MaxZoneParts", ref __maxZoneParts);
				InitializeConfigSettingFromDictionary(dictionary, "MaxUserCodeParts", ref __maxUserCodeParts);
				InitializeConfigSettingFromDictionary(dictionary, "PropertySize", ref __propertySizeLimit);
				if (__propertySizeLimit < 0)
				{
					__propertySizeLimit = 0;
				}
			}
			dictionary = (IDictionary)ConfigurationManager.GetSection("SharePoint/WebPartControls");
			if (dictionary != null)
			{
				InitializeConfigSettingFromDictionary(dictionary, "DatasheetControlGuid", ref __datasheetControlGuid);
			}
			__configSettingsInitialized = true;
		}

		internal static bool LoadEnableViewStateMacFromConfig(XmlNode pagesNode)
		{
			if (pagesNode != null && pagesNode.Attributes != null)
			{
				XmlAttribute xmlAttribute = pagesNode.Attributes["enableViewStateMac"];
				if (xmlAttribute != null)
				{
					return SetEnableViewStateMacSettings(xmlAttribute.Value);
				}
			}
			return false;
		}

		internal static XmlNode GetPagesNodeFromConfig(string configFilePath, bool suspendImpersonation)
		{
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					xmlDocument.Load(configFilePath);
				}
			}
			catch (Exception)
			{
				throw;
			}
			return xmlDocument.SelectSingleNode("configuration/system.web/pages");
		}

		internal static bool SetEnableViewStateMacSettings(string enableViewStateMac)
		{
			if (string.Compare(enableViewStateMac, "false", ignoreCase: false, CultureInfo.InvariantCulture) == 0)
			{
				__enableViewStateMac = false;
			}
			return true;
		}
	}

	private const string m_toolPaneMaximizedFieldName = "MSOTlPn_Maximized";

	private const int _changeInToolPaneWidthWhenMaximized = 120;

	internal const string m_toolPaneWidenAttribute = "ms-tlpnwiden";

	private const string HttpBrowserIE = "IE";

	private const string HttpBrowserIEEdgeMode = "InternetExplorer";

	private const string HttpBrowserIEMobile = "IEMobile";

	private const string HttpBrowserOpera = "Opera";

	private const string HttpBrowserNetscape = "Netscape";

	private const string HttpBrowserFirefox = "Firefox";

	private const string HttpBrowserChrome = "Chrome";

	private const string HttpBrowserSafari = "Safari";

	private const string HttpBrowserMozilla = "Mozilla";

	private const string HttpBrowserAppleMACSafari = "AppleMAC-Safari";

	private static Uri baseUri;

	private static Uri baseUri2;

	private static string baseAuthority;

	internal static string IsThreadCultureSet;

	internal static string IsThreadCultureBeingSet;

	private static string VtiBinDir;

	private static string WPResourcesDir;

	private static string _WPResourcesDir;

	private static string[] numarray;

	private static Regex safariVersionPattern;

	private static Regex mozillaVersionPattern;

	internal static int ENGBLCID;

	private static readonly object s_browserScriptLinkObject;

	internal static readonly Guid registerBrowserScriptKillswitch;

	private static readonly Guid CheckEdgeKillswitch;

	internal static string ToolPaneMaximizedHiddenField => "MSOTlPn_Maximized";

	internal static string ToolpaneWidenAttribute => "ms-tlpnwiden";

	internal static int ChangeInToolPaneWidthWhenMaximized => 120;

	internal static byte[] SerializeObjectToByteArray(SPSerializationBinderBase binder, object state)
	{
		ULS.SendTraceTag(3981538u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Serialize to Byte array");
		IFormatter formatter = new SPObjectStateFormatter();
		formatter.Binder = binder;
		MemoryStream memoryStream = new MemoryStream(1024);
		try
		{
			formatter.Serialize(memoryStream, state);
			byte[] buffer = memoryStream.GetBuffer();
			byte[] array = new byte[(int)memoryStream.Length];
			Buffer.BlockCopy(buffer, 0, array, 0, array.Length);
			return array;
		}
		finally
		{
			memoryStream?.Close();
		}
	}

	internal static byte[] SerializeArrayList(SPSerializationBinderBase binder, ArrayList list)
	{
		if (list == null || list.Count == 0)
		{
			return null;
		}
		object[] state = list.ToArray();
		return SerializeObjectToByteArray(binder, state);
	}

	internal static object DeserializeByteArrayToObject(SPSerializationBinderBase binder, byte[] bytes)
	{
		if (bytes == null || bytes.Length == 0)
		{
			return null;
		}
		IFormatter formatter = new SPObjectStateFormatter();
		formatter.Binder = binder;
		return formatter.Deserialize(new MemoryStream(bytes));
	}

	internal static string StorageKeyToID(Guid storageKey)
	{
		if (!(Guid.Empty == storageKey))
		{
			return "g_" + storageKey.ToString().Replace('-', '_');
		}
		return string.Empty;
	}

	internal static string CanonicalizeFullOrRelativeUrl(string fullOrRelativeUrl, bool includeQueryString, out bool isFullUrl)
	{
		return CanonicalizeFullOrRelativeUrlCore(fullOrRelativeUrl, includeQueryString, out isFullUrl);
	}

	internal static string CanonicalizeFullOrRelativeUrl(string fullOrRelativeUrl, bool includeQueryString)
	{
		bool isFullUrl;
		return CanonicalizeFullOrRelativeUrlCore(fullOrRelativeUrl, includeQueryString, out isFullUrl);
	}

	internal static SPResourcePath CanonicalizeFullOrRelativeUrl(SPResourcePath fullOrRelativeUrl, bool includeQueryString)
	{
		if (fullOrRelativeUrl == null)
		{
			throw new ArgumentNullException("fullOrRelativeUrl");
		}
		string path = CanonicalizeFullOrRelativeUrl(fullOrRelativeUrl.DecodedUrl, includeQueryString);
		return SPResourcePath.FromDecodedUrlUnsafe(path);
	}

	private static string CanonicalizeFullOrRelativeUrlCore(string fullOrRelativeUrl, bool includeQueryString, out bool isFullUrl)
	{
		string text = null;
		isFullUrl = false;
		if (fullOrRelativeUrl == null)
		{
			throw new ArgumentNullException();
		}
		if (fullOrRelativeUrl.Length == 0)
		{
			return fullOrRelativeUrl;
		}
		Uri uri = new Uri(baseUri, fullOrRelativeUrl);
		string leftPart = uri.GetLeftPart(UriPartial.Authority);
		if (string.Compare(baseAuthority, leftPart, StringComparison.OrdinalIgnoreCase) == 0)
		{
			Uri uri2 = new Uri(baseUri2, fullOrRelativeUrl);
			if (string.Compare(baseAuthority, uri2.GetLeftPart(UriPartial.Authority), StringComparison.OrdinalIgnoreCase) != 0)
			{
				if (!includeQueryString)
				{
					uri = new Uri(string.Concat(baseUri, uri.AbsolutePath.Substring(1)));
				}
				int num = 0;
				char c = fullOrRelativeUrl[0];
				if ('.' == c)
				{
					try
					{
						StringBuilder stringBuilder = new StringBuilder(fullOrRelativeUrl.Length + ".|/.|/.|/".Length * 2);
						stringBuilder.Append(".|/.|/.|/");
						stringBuilder.Append(fullOrRelativeUrl);
						int num2 = 3;
						int num3 = 0;
						for (int i = 0; i < 29; i++)
						{
							Uri uri3 = new Uri(baseUri, stringBuilder.ToString());
							string text2 = uri3.ToString();
							int length = text2.Length;
							for (int j = 9; j < length; j += 3)
							{
								if (j + 2 < length && '.' == text2[j] && '|' == text2[j + 1] && '/' == text2[j + 2])
								{
									num3++;
									continue;
								}
								c = text2[j];
								break;
							}
							if (num3 > 0)
							{
								break;
							}
							stringBuilder.Insert(0, ".|/.|/.|/");
							num2 += 3;
						}
						num = num2 - num3;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1953198437u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Exception thrown while cannonicalizing a relative url.", ex.Message);
					}
				}
				text = uri.ToString().Substring(('/' == c || '\\' == c) ? 8 : 9);
				if (num > 0)
				{
					StringBuilder stringBuilder2 = new StringBuilder(text.Length + num * 3);
					while (num-- > 0)
					{
						stringBuilder2.Append("../");
					}
					stringBuilder2.Append(text);
					text = stringBuilder2.ToString();
				}
			}
			else
			{
				isFullUrl = true;
			}
		}
		else
		{
			isFullUrl = true;
		}
		if (isFullUrl)
		{
			if (!includeQueryString)
			{
				uri = new Uri(leftPart + uri.AbsolutePath);
			}
			text = uri.ToString();
		}
		if (text.Length > 1 && text.EndsWith("/"))
		{
			text = text.Substring(0, text.Length - 1);
		}
		return text;
	}

	internal static void SplitUrl(string fullOrRelativeUri, out string dirName, out string leafName)
	{
		if (fullOrRelativeUri == null)
		{
			dirName = string.Empty;
			leafName = string.Empty;
			return;
		}
		if (fullOrRelativeUri.Length > 0 && '/' == fullOrRelativeUri[0])
		{
			fullOrRelativeUri = fullOrRelativeUri.Substring(1);
		}
		int num = fullOrRelativeUri.LastIndexOf('/');
		if (-1 == num)
		{
			dirName = string.Empty;
			if (fullOrRelativeUri.Length > 0)
			{
				leafName = (('/' == fullOrRelativeUri[0]) ? fullOrRelativeUri.Substring(1) : fullOrRelativeUri);
			}
			else
			{
				leafName = string.Empty;
			}
		}
		else
		{
			dirName = fullOrRelativeUri.Substring(0, num);
			leafName = fullOrRelativeUri.Substring(num + 1);
		}
	}

	internal static void SplitUrl(SPResourcePath fullOrRelativeUri, out SPResourcePath dirName, out SPResourcePath leafName)
	{
		if (fullOrRelativeUri == null)
		{
			dirName = SPResourcePath.EmptyPath;
			leafName = SPResourcePath.EmptyPath;
		}
		else
		{
			SplitUrl(fullOrRelativeUri.DecodedUrl, out var dirName2, out var leafName2);
			dirName = SPResourcePath.FromDecodedUrl(dirName2);
			leafName = SPResourcePath.FromDecodedUrl(leafName2);
		}
	}

	internal static void SplitUrl(Uri fullUrl, out string dirName, out string leafName)
	{
		string fullOrRelativeUri = CanonicalizeFullOrRelativeUrl(fullUrl.AbsolutePath, includeQueryString: false);
		SplitUrl(fullOrRelativeUri, out dirName, out leafName);
	}

	internal static string ConvertServerLinksToRelative(string fullUrl, SPWeb web)
	{
		if (fullUrl == null)
		{
			throw new ArgumentNullException("fullUrl");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		string text = null;
		if (fullUrl.Length > 0)
		{
			try
			{
				SplitAtQueryString(fullUrl, out var url, out var queryString);
				Uri.TryCreate(url, UriKind.RelativeOrAbsolute, out var result);
				if (null != result)
				{
					if (result.IsAbsoluteUri)
					{
						string text2 = null;
						string scheme = result.Scheme;
						if (!string.IsNullOrEmpty(scheme) && scheme.StartsWith("http", StringComparison.OrdinalIgnoreCase))
						{
							text2 = web.GetServerRelativeUrlFromUrl(result.ToString(), includeQueryString: true, canonicalizeUrl: false);
							if (!string.IsNullOrEmpty(text2) && '/' == text2[0])
							{
								text = text2;
							}
						}
					}
					else
					{
						text = CanonicalizeFullOrRelativeUrl(url, includeQueryString: true);
					}
					if (null != text && null != queryString)
					{
						text += queryString;
					}
				}
			}
			catch
			{
			}
		}
		if (text != null && -1 != text.IndexOf(':'))
		{
			text = null;
		}
		return text;
	}

	internal static void SplitAtQueryString(string fullOrRelativeUrl, out string url, out string queryString)
	{
		if (fullOrRelativeUrl == null)
		{
			throw new ArgumentNullException("fullOrRelativeUrl");
		}
		queryString = null;
		int num = fullOrRelativeUrl.IndexOf('?');
		if (num > -1)
		{
			queryString = fullOrRelativeUrl.Substring(num);
			url = fullOrRelativeUrl.Substring(0, num);
		}
		else
		{
			url = fullOrRelativeUrl;
		}
	}

	internal static void SetMemberString(ref string destination, string source)
	{
		if (source != null && source.Length > 0)
		{
			destination = source;
		}
		else
		{
			destination = null;
		}
	}

	internal static string GetMemberString(string value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		return value;
	}

	internal static bool IsHttpGetRequest()
	{
		bool result = false;
		HttpContext current = HttpContext.Current;
		try
		{
			if (current != null && current.Request != null)
			{
				result = current.Request.HttpMethod == "GET";
			}
		}
		catch
		{
		}
		return result;
	}

	static Utility()
	{
		IsThreadCultureSet = "IsThreadCultureSet";
		IsThreadCultureBeingSet = "IsThreadCultureBeingSet";
		VtiBinDir = "/_vti_bin/";
		WPResourcesDir = "/wpresources/";
		_WPResourcesDir = "/_wpresources/";
		numarray = new string[21]
		{
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20"
		};
		safariVersionPattern = new Regex("AppleWebKit/(\\d+(?:\\.\\d+)?)");
		mozillaVersionPattern = new Regex("(\\d+(?:\\.\\d+)?)");
		ENGBLCID = 2057;
		s_browserScriptLinkObject = new object();
		registerBrowserScriptKillswitch = new Guid("ff28cca4-0f8c-4b2d-b664-79d817c40e0d");
		CheckEdgeKillswitch = new Guid("C7BA4E94-9E04-48EF-8125-FB3C3E247E10");
		baseUri = new Uri("http://x");
		baseUri2 = new Uri("http://y");
		baseAuthority = baseUri.GetLeftPart(UriPartial.Authority);
	}

	internal static Uri StripQueryString(Uri fullUrl)
	{
		return new Uri(fullUrl.GetLeftPart(UriPartial.Authority) + fullUrl.AbsolutePath);
	}

	internal static bool IsVtiBinRequest()
	{
		bool result = false;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
			result = absolutePath.ToLower(CultureInfo.InvariantCulture).IndexOf(VtiBinDir) >= 0;
		}
		return result;
	}

	internal static bool IsWebServiceRequest()
	{
		bool result = false;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
			result = absolutePath.ToLower(CultureInfo.InvariantCulture).EndsWith("/_vti_bin/webpartpages.asmx");
		}
		return result;
	}

	internal static bool IsLayoutsRequest()
	{
		bool result = false;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
			result = absolutePath.ToLower(CultureInfo.InvariantCulture).IndexOf("/_layouts/") >= 0;
		}
		return result;
	}

	internal static bool IsWebPartClassResourcesRequest()
	{
		bool result = false;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			string text = SPAlternateUrl.ContextUri.AbsolutePath.ToLower(CultureInfo.InvariantCulture);
			result = text.IndexOf(WPResourcesDir) >= 0 || text.IndexOf(_WPResourcesDir) >= 0;
		}
		return result;
	}

	internal static string GetWebUrlFromVtiBinUrl(string vtiBinUrl)
	{
		string text = vtiBinUrl.ToLower(CultureInfo.InvariantCulture);
		int num = text.IndexOf(VtiBinDir);
		if (num == 0)
		{
			return "";
		}
		return text.Substring(0, num);
	}

	internal static SPViewFlags ConvertToSPViewFlags(string viewflag)
	{
		if (string.IsNullOrEmpty(viewflag))
		{
			return SPViewFlags.Unknown;
		}
		return (SPViewFlags)Convert.ToInt32(viewflag, CultureInfo.InvariantCulture);
	}

	internal static string ConvertFromSPViewFlags(SPViewFlags viewflags)
	{
		if (SPViewFlags.Unknown == viewflags)
		{
			return string.Empty;
		}
		return ((int)viewflags).ToString(CultureInfo.InvariantCulture);
	}

	internal static bool ContainsTokens(string input)
	{
		if (input == null)
		{
			return false;
		}
		int num = input.IndexOf("_");
		if (num == -1)
		{
			return false;
		}
		int num2 = input.IndexOf("_", num + 1);
		if (num2 == -1)
		{
			return false;
		}
		while (num2 != -1)
		{
			switch (input.Substring(num + 1, num2 - num - 1))
			{
			case "WPID":
			case "WPQ":
			case "WPR":
			case "WPSRR":
			case "LogonUser":
			case "WebLocaleId":
				return true;
			}
			num = num2;
			num2 = input.IndexOf("_", num + 1);
		}
		return false;
	}

	internal static bool BrowserIsNetscape(HttpBrowserCapabilities browser)
	{
		return browser.Browser == "Netscape";
	}

	internal static bool BrowserIsIE(HttpBrowserCapabilities browser)
	{
		if (!PlatformIsMac(browser))
		{
			if (!(browser.Browser == "IE") && !(browser.Browser == "IEMobile"))
			{
				return browser.Browser == "InternetExplorer";
			}
			return true;
		}
		return false;
	}

	internal static bool BrowserIsEdge(HttpBrowserCapabilities browser)
	{
		if (HttpContext.Current != null && HttpContext.Current.Request != null)
		{
			string userAgent = HttpContext.Current.Request.UserAgent;
			if (!string.IsNullOrEmpty(userAgent) && userAgent.Contains(" Edge/"))
			{
				if (browser.Platform != "WinNT")
				{
					ULS.SendTraceTag(23700993u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Is Edge Browser with userAgent string: {0}. Browser.Platform: {1}.", userAgent, browser.Platform);
				}
				return browser.Platform == "WinNT";
			}
		}
		return false;
	}

	internal static bool BrowserIsIPad9(HttpBrowserCapabilities browser)
	{
		if (!SPKillSwitch.IsActivated(CheckEdgeKillswitch, "03/22/2018", "Check IPAD") && HttpContext.Current != null && HttpContext.Current.Request != null)
		{
			string userAgent = HttpContext.Current.Request.UserAgent;
			if (!string.IsNullOrEmpty(userAgent) && userAgent.Contains("iPad; CPU OS 9_"))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool PlatformIsMac(HttpBrowserCapabilities browser)
	{
		return browser.Platform == "MacPPC";
	}

	internal static bool BrowserIsIE60OrAbove(HttpBrowserCapabilities browser)
	{
		if (BrowserIsIE(browser))
		{
			return browser.MajorVersion >= 6;
		}
		return false;
	}

	internal static bool BrowserIsIE50OrAbove(HttpBrowserCapabilities browser)
	{
		if (BrowserIsIE(browser))
		{
			return browser.MajorVersion >= 5;
		}
		return false;
	}

	internal static bool BrowserIsFF20OrAbove(HttpBrowserCapabilities browser)
	{
		if (BrowserIsFF(browser))
		{
			return browser.MajorVersion >= 2;
		}
		return false;
	}

	internal static bool BrowserIsFF(HttpBrowserCapabilities browser)
	{
		return browser.Browser.ToUpperInvariant() == "FIREFOX";
	}

	internal static bool BrowserIsIE50(HttpBrowserCapabilities browser)
	{
		if (BrowserIsIE(browser) && browser.MajorVersion == 5)
		{
			return browser.MinorVersion < 0.5;
		}
		return false;
	}

	internal static bool BrowserIsIE55OrAbove(HttpBrowserCapabilities browser)
	{
		if (BrowserIsIE(browser))
		{
			return (double)browser.MajorVersion + browser.MinorVersion >= 5.5;
		}
		return false;
	}

	internal static bool BrowserIsChrome17OrAbove(HttpBrowserCapabilities browser)
	{
		if (BrowserIsChrome(browser))
		{
			return browser.MajorVersion >= 17;
		}
		return false;
	}

	internal static bool BrowserIsChrome(HttpBrowserCapabilities browser)
	{
		return browser.Browser.ToUpperInvariant() == "CHROME";
	}

	internal static bool BrowserIsSafari(HttpBrowserCapabilities browser)
	{
		return browser.Browser.ToUpperInvariant() == "SAFARI";
	}

	internal static string IntToString(int i)
	{
		if (i < numarray.Length)
		{
			return numarray[i];
		}
		return i.ToString();
	}

	internal static string FakeHTMLEllipsis(string str, int length)
	{
		if (str == null || str.Length <= length)
		{
			return str;
		}
		return str.Substring(0, length - 1) + "...";
	}

	internal static SPWeb CurrentWeb()
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			throw new InvalidOperationException();
		}
		return SPControl.GetContextWeb(current);
	}

	internal static void SetThreadCulture()
	{
		SPWeb sPWeb = CurrentWeb();
		if (sPWeb != null)
		{
			SetThreadCulture(sPWeb);
		}
	}

	internal static void SetWebPageType(SPWeb web, string setupPath)
	{
		if (setupPath.EndsWith("\\DocumentTemplates\\wkpstd.aspx", StringComparison.OrdinalIgnoreCase))
		{
			web.FileType = SPTemplateFileType.WikiPage;
		}
	}

	internal static void SetIsGhosted(SPWeb web, bool isGHosted)
	{
		web.IsGhosted = isGHosted;
	}

	internal static void SetThreadCulture(SPWeb spWeb)
	{
		SetThreadCulture(spWeb, force: false);
	}

	internal static void SetThreadCulture(SPWeb spWeb, bool force)
	{
		if (spWeb == null)
		{
			return;
		}
		HttpContext current = HttpContext.Current;
		object obj = SPThreadContext.Get(IsThreadCultureBeingSet);
		if (obj != null || (!force && current != null && current.Items[IsThreadCultureSet] != null))
		{
			return;
		}
		try
		{
			SPThreadContext.Set(IsThreadCultureBeingSet, "true");
			CultureInfo cultureInfo = spWeb.Locale;
			SPUser currentUser = spWeb.CurrentUser;
			if (currentUser != null)
			{
				SPRegionalSettings regionalSettings = currentUser.RegionalSettings;
				if (regionalSettings != null && regionalSettings.LocaleId != (uint)cultureInfo.LCID)
				{
					cultureInfo = new CultureInfo((int)regionalSettings.LocaleId, useUserOverride: false);
				}
			}
			uint uiCultureLcid;
			if (spWeb.IsMultilingual && !string.IsNullOrEmpty(spWeb.AlternateUICultures))
			{
				if (current != null && Microsoft.SharePoint.Client.Utility.IsClientQuery(current) && current.Request.Headers["X-UseWebLanguage"] == "true")
				{
					uiCultureLcid = spWeb.Language;
				}
				else
				{
					ComputeUICultureForMUIWebs(spWeb.AlternateUICultures, spWeb.Language, out uiCultureLcid);
				}
			}
			else
			{
				uiCultureLcid = spWeb.Language;
			}
			CultureInfo uiCulture = new CultureInfo((int)uiCultureLcid, useUserOverride: false);
			SetThreadCulture(cultureInfo, uiCulture, force);
			spWeb.SetRequestLCID(uiCultureLcid);
		}
		finally
		{
			SPThreadContext.Set(IsThreadCultureBeingSet, null);
		}
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	private static bool TryGetPreferredUILanguagesAndCompatibilityLevelFromContext(out SPLanguageCollection userPreferredUILanguages, out int compatibilityLevel)
	{
		bool result = false;
		userPreferredUILanguages = null;
		compatibilityLevel = 0;
		if (HttpContext.Current != null)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			if (contextWeb != null)
			{
				if (contextWeb.CurrentUser != null)
				{
					userPreferredUILanguages = contextWeb.CurrentUser.LanguageSettings.PreferredDisplayLanguages;
				}
				else
				{
					HttpContext current = HttpContext.Current;
					userPreferredUILanguages = SPLanguageSettings.GetPreferredDisplayLanguages(SPUtility.GetClientLanguagesOverride(current), null, SPUtility.GetClientLanguages(current));
				}
				compatibilityLevel = contextWeb.Site.CompatibilityLevel;
				result = true;
			}
		}
		else if (SPThreadContext.Get(SPConstants.ThreadContextCompatibilityLevel) != null)
		{
			SPLanguageCollection clientLanguagesOverride = SPUtility.CreateLanguageCollectionFromBcp47String(SPThreadContext.Get(SPConstants.ThreadContextUserOverrideLanguages) as string);
			SPLanguageCollection userMUILanguages = SPUtility.CreateLanguageCollectionFromBcp47String(SPThreadContext.Get(SPConstants.ThreadContextUserPreferredUILanguages) as string);
			SPLanguageCollection clientLanguages = SPUtility.CreateLanguageCollectionFromBcp47String(SPThreadContext.Get(SPConstants.ThreadContextUserAcceptLanguages) as string);
			userPreferredUILanguages = SPLanguageSettings.GetPreferredDisplayLanguages(clientLanguagesOverride, userMUILanguages, clientLanguages);
			compatibilityLevel = (int)SPThreadContext.Get(SPConstants.ThreadContextCompatibilityLevel);
			result = true;
		}
		return result;
	}

	internal static bool IsUICultureForMUIWebENGB(SPWeb web)
	{
		if (web.IsMultilingual && !string.IsNullOrEmpty(web.AlternateUICultures))
		{
			if (!TryGetPreferredUILanguagesAndCompatibilityLevelFromContext(out var userPreferredUILanguages, out var compatibilityLevel) || compatibilityLevel < 15)
			{
				return false;
			}
			if (userPreferredUILanguages.Count > 0)
			{
				return userPreferredUILanguages[0].LCID == ENGBLCID;
			}
		}
		return false;
	}

	internal static bool GetUICultureForMUIWeb(SPWeb web, out int lcid)
	{
		lcid = 0;
		if (web.IsMultilingual && !string.IsNullOrEmpty(web.AlternateUICultures))
		{
			if (!TryGetPreferredUILanguagesAndCompatibilityLevelFromContext(out var userPreferredUILanguages, out var compatibilityLevel) || compatibilityLevel < 15)
			{
				return false;
			}
			if (userPreferredUILanguages.Count > 0 && userPreferredUILanguages[0].LCID > 0)
			{
				lcid = userPreferredUILanguages[0].LCID;
				return true;
			}
		}
		return false;
	}

	internal static void ComputeUICultureForMUIWebs(string strMUILanguages, uint WebLanguage, out uint uiCultureLcid)
	{
		uiCultureLcid = WebLanguage;
		if (!TryGetPreferredUILanguagesAndCompatibilityLevelFromContext(out var userPreferredUILanguages, out var compatibilityLevel))
		{
			return;
		}
		if (userPreferredUILanguages == null)
		{
			userPreferredUILanguages = new SPLanguageCollection(new SPLanguage[1]
			{
				new SPLanguage((int)WebLanguage, "")
			});
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (SPLanguage globalInstalledLanguage in SPLanguageSettings.GetGlobalInstalledLanguages(compatibilityLevel))
		{
			hashSet.Add(globalInstalledLanguage.LCID);
		}
		List<string> list = new List<string>();
		using (SPRequestAny sPRequestAny = SPFarm.RequestAny)
		{
			string pbstrLanguageTag = null;
			sPRequestAny.Request.GetLanguageTag(WebLanguage, out pbstrLanguageTag);
			list.Add(pbstrLanguageTag);
			string[] array = strMUILanguages.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				int num = Convert.ToInt32(array[i], CultureInfo.InvariantCulture);
				if (hashSet.Contains(num))
				{
					sPRequestAny.Request.GetLanguageTag((uint)num, out pbstrLanguageTag);
					list.Add(pbstrLanguageTag);
				}
			}
		}
		List<string> list2 = new List<string>();
		foreach (SPLanguage item in userPreferredUILanguages)
		{
			list2.Add(item.LanguageTag);
		}
		if (SPLanguageSettings.TryDetermineLanguage(list.ToArray(), list2.ToArray(), out var language) && SPLanguageSettings.TryParseLanguageTag(language, out var language2))
		{
			uiCultureLcid = (uint)language2.LCID;
		}
	}

	internal static void SetThreadCulture(CultureInfo culture, CultureInfo uiCulture)
	{
		SetThreadCulture(culture, uiCulture, force: false);
	}

	[SecurityPermission(SecurityAction.Assert, ControlThread = true)]
	internal static void SetThreadCulture(CultureInfo culture, CultureInfo uiCulture, bool force)
	{
		HttpContext current = HttpContext.Current;
		if (force || current == null || current.Items[IsThreadCultureSet] == null)
		{
			if (!Thread.CurrentThread.CurrentCulture.Equals(culture))
			{
				Thread.CurrentThread.CurrentCulture = culture;
			}
			if (!Thread.CurrentThread.CurrentUICulture.Equals(uiCulture))
			{
				Thread.CurrentThread.CurrentUICulture = uiCulture;
			}
			if (current != null)
			{
				current.Items[IsThreadCultureSet] = true;
			}
		}
	}

	internal static string MakeLayoutsRootServerRelative(string relativePath)
	{
		return "/" + SPUtility.ContextLayoutsFolder + "/" + relativePath;
	}

	internal static string MakeLayoutsServerRelative(string relativePath)
	{
		try
		{
			SPWeb sPWeb = CurrentWeb();
			return sPWeb.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(sPWeb) + "/" + relativePath);
		}
		catch
		{
			return null;
		}
	}

	internal static string MakeLayoutsLangRootServerRelative(string relativePath)
	{
		try
		{
			SPWeb sPWeb = CurrentWeb();
			string text = IntToString((int)sPWeb.Language);
			return "/" + SPUtility.GetLayoutsFolder(sPWeb) + "/" + text + "/" + relativePath;
		}
		catch
		{
			return null;
		}
	}

	internal static string MakeHelpLangRootServerRelative(string relativePath)
	{
		try
		{
			SPWeb sPWeb = CurrentWeb();
			string text = IntToString((int)sPWeb.Language);
			return "/_vti_bin/help/" + text + "/sts/html/" + relativePath;
		}
		catch
		{
			return null;
		}
	}

	internal static string GetPlaceHolderDesignTimeHtml(Control control)
	{
		return "<div class=\"UserGeneric\">" + control.GetType().FullName + "</div>";
	}

	internal static PathPattern CheckPath(string path, PathPattern validPattern)
	{
		Uri uri = null;
		if ((PathPattern.RelativeURL & validPattern) != PathPattern.None && !SPUtilityInternal.StsCompareStrings(path, "http://") && !SPUtilityInternal.StsCompareStrings(path, "https://"))
		{
			try
			{
				uri = new Uri(baseUri, path);
				if (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
				{
					return PathPattern.RelativeURL;
				}
			}
			catch
			{
				return PathPattern.None;
			}
		}
		if (((PathPattern.File | PathPattern.Folder | PathPattern.URL) & validPattern) != PathPattern.None)
		{
			try
			{
				if (uri == null)
				{
					uri = new Uri(path);
				}
				if (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
				{
					return validPattern & PathPattern.URL;
				}
				if (uri.IsFile)
				{
					if (Path.GetFileName(path).Length == 0)
					{
						return validPattern & PathPattern.Folder;
					}
					return validPattern & (PathPattern.File | PathPattern.Folder);
				}
			}
			catch
			{
			}
		}
		return PathPattern.None;
	}

	internal static bool CheckForCustomToolpane(Page page)
	{
		bool result = false;
		if (page is WebPartPage)
		{
			result = SPUtility.CheckForCustomToolpane(SPAlternateUrl.ContextUri.OriginalString);
		}
		return result;
	}

	internal static bool IsToolPaneMaximized(Page page)
	{
		bool result = false;
		if (SPRequestParameterUtility.GetValue<string>(page.Request, "MSOTlPn_Maximized", SPRequestParameterSource.Form) != null)
		{
			try
			{
				result = SPRequestParameterUtility.GetValue<bool>(page.Request, "MSOTlPn_Maximized", SPRequestParameterSource.Form);
			}
			catch (FormatException ex)
			{
				ULS.ShipAssertTag(963803443u, ULSCat.msoulscat_WSS_WebParts, false, ex.Message);
			}
		}
		return result;
	}

	internal static bool IsBidiWeb()
	{
		bool result = false;
		SPWeb sPWeb = CurrentWeb();
		if (sPWeb != null)
		{
			result = IsBidiLocale(sPWeb.Language);
		}
		return result;
	}

	internal static bool IsBidiLocale(uint lcid)
	{
		bool flag = false;
		return 1025 == lcid || 1037 == lcid;
	}

	internal static bool CurrentLocaleIsBidi()
	{
		return IsBidiLocale((uint)CultureInfo.CurrentUICulture.LCID);
	}

	internal static string BidiConcat(string s1, string s2)
	{
		if (CurrentLocaleIsBidi())
		{
			return s2 + s1;
		}
		return s1 + s2;
	}

	private static string GetValueFromDictionary(IDictionary dictionary, string key)
	{
		string result = null;
		if (dictionary != null)
		{
			result = (string)dictionary[key];
		}
		return result;
	}

	internal static void InitializeFromDictionary(IDictionary dictionary, string key, ref int i)
	{
		string valueFromDictionary = GetValueFromDictionary(dictionary, key);
		if (valueFromDictionary != null)
		{
			i = int.Parse(valueFromDictionary);
		}
	}

	internal static void InitializeFromDictionary(IDictionary dictionary, string key, ref bool b)
	{
		string valueFromDictionary = GetValueFromDictionary(dictionary, key);
		if (valueFromDictionary != null)
		{
			b = bool.Parse(valueFromDictionary);
		}
	}

	internal static void InitializeFromDictionary(IDictionary dictionary, string key, ref string s)
	{
		string valueFromDictionary = GetValueFromDictionary(dictionary, key);
		if (valueFromDictionary != null)
		{
			s = valueFromDictionary;
		}
	}

	internal static BrowserType GetBrowserType(HttpContext httpContext)
	{
		if (httpContext == null)
		{
			return BrowserType.None;
		}
		if (IsWebServiceRequest())
		{
			return BrowserType.Type1;
		}
		HttpBrowserCapabilities browser = httpContext.Request.Browser;
		switch (browser.Browser)
		{
		case "IE":
		case "IEMobile":
		case "InternetExplorer":
			if (browser.MajorVersion < 5)
			{
				return BrowserType.Type3;
			}
			if (browser.MajorVersion == 5)
			{
				return (!(browser.MinorVersion >= 0.5)) ? BrowserType.Type2 : BrowserType.Type1;
			}
			return BrowserType.Type1;
		case "Opera":
			return (browser.MajorVersion >= 5) ? BrowserType.Type2 : BrowserType.Type3;
		case "Netscape":
			return (browser.MajorVersion >= 5) ? BrowserType.Type2 : BrowserType.Type3;
		case "Firefox":
			return (browser.MajorVersion >= 1) ? BrowserType.Type2 : BrowserType.Type3;
		case "Chrome":
			return BrowserType.Type2;
		case "Safari":
			return (browser.MajorVersion >= 5) ? BrowserType.Type2 : BrowserType.Type3;
		case "Mozilla":
			if (httpContext.Request.UserAgent.Contains("Trident"))
			{
				return BrowserType.Type1;
			}
			if (httpContext.Request.UserAgent.Contains("WebKit"))
			{
				return (GetSafariVersion(httpContext.Request.UserAgent) >= 120.0) ? BrowserType.Type2 : BrowserType.Type3;
			}
			if (string.Compare(browser.Id, "mozillafirefox", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				return (browser.MajorVersion >= 1) ? BrowserType.Type2 : BrowserType.Type3;
			}
			return (GetTwoDigitVersion(browser.Version) >= 1.4) ? BrowserType.Type2 : BrowserType.Type3;
		case "AppleMAC-Safari":
			return (GetSafariVersion(httpContext.Request.UserAgent) >= 120.0) ? BrowserType.Type2 : BrowserType.Type3;
		default:
			return BrowserType.Type3;
		}
	}

	internal static int GetBrowserTier(HttpContext ctx)
	{
		if (ctx == null)
		{
			return 3;
		}
		if (IsWebServiceRequest())
		{
			return 1;
		}
		HttpBrowserCapabilities browser = ctx.Request.Browser;
		switch (browser.Browser)
		{
		case "IE":
		case "IEMobile":
		case "InternetExplorer":
			if (browser.MajorVersion >= 7)
			{
				return 1;
			}
			if (browser.MajorVersion >= 6)
			{
				return 2;
			}
			return 3;
		case "Firefox":
			if (browser.MajorVersion >= 3)
			{
				return 1;
			}
			if (browser.MajorVersion >= 2)
			{
				return 2;
			}
			return 3;
		case "Chrome":
			return 1;
		case "Safari":
			if (browser.MajorVersion < 5)
			{
				return 3;
			}
			return 1;
		case "AppleMAC-Safari":
			if (browser.MajorVersion >= 5)
			{
				return 2;
			}
			return 3;
		default:
			return 3;
		}
	}

	internal static string GetPointerCursor(HttpContext httpContext)
	{
		return "pointer";
	}

	internal static double GetSafariVersion(string userAgent)
	{
		double result = 0.0;
		Match match = safariVersionPattern.Match(userAgent);
		if (match.Success)
		{
			string value = match.Groups[1].Value;
			try
			{
				result = double.Parse(value, CultureInfo.InvariantCulture);
			}
			catch (OverflowException)
			{
			}
		}
		return result;
	}

	private static double GetTwoDigitVersion(string browserVersion)
	{
		double result = 0.0;
		Match match = mozillaVersionPattern.Match(browserVersion);
		if (match.Success)
		{
			string value = match.Groups[1].Value;
			try
			{
				result = double.Parse(value, CultureInfo.InvariantCulture);
			}
			catch (OverflowException)
			{
			}
		}
		return result;
	}

	internal static string PossibleDateToString(object objVariant)
	{
		if (objVariant is DateTime dateTime)
		{
			return dateTime.ToString("G", DateTimeFormatInfo.InvariantInfo);
		}
		return Convert.ToString(objVariant, CultureInfo.InvariantCulture);
	}

	internal static string RegisterBrowserScriptFile(Control ctrl, Page page)
	{
		return RegisterBrowserScriptFile(ctrl, page, forceRegister: true);
	}

	internal static string RegisterBrowserScriptFile(Control ctrl, Page page, bool forceRegister)
	{
		HttpContext current;
		if (!SPKillSwitch.IsActivated(registerBrowserScriptKillswitch, "3/10/2017", "SPPPLAT_3101941"))
		{
			current = HttpContext.Current;
			if (current == null)
			{
				return null;
			}
			if (current.Items["BrowserScriptLink"] != null)
			{
				return null;
			}
			if (!forceRegister && current.Items["BrowserScriptRegister"] != null)
			{
				return null;
			}
		}
		else
		{
			if (HttpContext.Current.Items["BrowserScriptLink"] != null)
			{
				return null;
			}
			if (!forceRegister && HttpContext.Current.Items["BrowserScriptRegister"] != null)
			{
				return null;
			}
			current = HttpContext.Current;
			if (current == null)
			{
				return null;
			}
		}
		SPWeb contextWeb = SPControl.GetContextWeb(current);
		BrowserType browserType = GetBrowserType(current);
		string text = null;
		text = ((browserType == BrowserType.Type1 || GetBrowserTier(current) <= 2) ? "ie55up.js" : ((!BrowserIsIE(page.Request.Browser) || browserType == BrowserType.Type3) ? "non_ie.js" : "ie50up.js"));
		if (!ScriptLink.IsCoreRegistered() && !ScriptLink.IsCoreRegisteredDeferred(isDeferred: true))
		{
			ScriptLink.Register(ctrl, page, "init.js", SPUtility.ContextCompatibilityLevel < 15);
		}
		if (forceRegister)
		{
			if (contextWeb != null && contextWeb.Site.CompatibilityLevel < 15)
			{
				ScriptLink.Register(ctrl, page, "msstring.js", localizable: true);
			}
			ScriptLink.Register(ctrl, page, text, SPUtility.ContextCompatibilityLevel < 15);
			HttpContext.Current.Items["BrowserScriptLink"] = s_browserScriptLinkObject;
		}
		else
		{
			if (contextWeb != null && contextWeb.Site.CompatibilityLevel < 15)
			{
				ScriptLink.RegisterOnDemand(page, "msstring.js", localizable: true);
			}
			ScriptLink.RegisterOnDemand(ctrl, page, "browserScript", text, SPUtility.ContextCompatibilityLevel < 15);
			if (contextWeb != null && contextWeb.Site.CompatibilityLevel < 15)
			{
				ScriptLink.RegisterDemandDependency(ctrl, page, "browserScript", "msstring.js");
			}
			HttpContext.Current.Items["BrowserScriptRegister"] = s_browserScriptLinkObject;
		}
		return text;
	}

	internal static string GenerateAttachEventScript(string element, string type, string handler)
	{
		HttpContext current = HttpContext.Current;
		if (BrowserIsIE(current.Request.Browser))
		{
			return element + ".attachEvent('" + type + "'," + handler + ");";
		}
		return element + ".addEventListener('" + type.Substring(2) + "'," + handler + ",false);";
	}

	internal static string BuildSODEnsureScriptFuncCommand(string key, string type, string script)
	{
		return string.Format(CultureInfo.InvariantCulture, "EnsureScriptFunc('{0}', '{1}', function() {{ {2} }});", new object[3] { key, type, script });
	}

	internal static void SetAcceptHeaderVars(SPWeb web, HttpContext Context, EnsureWebDelegate delEnsureWeb)
	{
		string text = null;
		string text2 = null;
		HttpCookie httpCookie = Context.Request.Cookies["Microsoft.Sharepoint.AcceptHeaders"];
		text = ((httpCookie != null) ? httpCookie.Value : Context.Request.ServerVariables["HTTP_ACCEPT"]);
		delEnsureWeb();
		text2 = web.Request.HandleCookieOrAcceptTypes(web.Url, text, web.Site.CompatibilityLevel, httpCookie != null);
		if (text2 == null)
		{
			return;
		}
		HttpCookie httpCookie2 = new HttpCookie("Microsoft.Sharepoint.AcceptHeaders");
		httpCookie2.Value = text2;
		httpCookie2.Expires = DateTime.Now.Add(new TimeSpan(365, 0, 0, 0));
		httpCookie2.HttpOnly = true;
		if (!SPFarm.CheckFlag((ServerDebugFlags)114))
		{
			Uri contextUri = SPAlternateUrl.ContextUri;
			if (contextUri != null && string.Equals(Uri.UriSchemeHttps, contextUri.Scheme, StringComparison.OrdinalIgnoreCase))
			{
				httpCookie2.Secure = true;
			}
		}
		if (httpCookie == null)
		{
			Context.Response.Cookies.Add(httpCookie2);
		}
		else
		{
			Context.Response.Cookies.Set(httpCookie2);
		}
	}

	internal static string SerializeObjectToString(SPSerializationBinderBase binder, object state)
	{
		byte[] array = null;
		string result = null;
		if (state != null)
		{
			array = SerializeObjectToByteArray(binder, state);
			result = Convert.ToBase64String(array);
		}
		return result;
	}

	internal static object DeserializeStringToObject(SPSerializationBinderBase binder, string aString)
	{
		byte[] array = null;
		object result = null;
		if (!string.IsNullOrEmpty(aString))
		{
			array = Convert.FromBase64String(aString);
			result = DeserializeByteArrayToObject(binder, array);
		}
		return result;
	}

	internal static Guid IDToStorageKey(string ID)
	{
		Guid result = Guid.Empty;
		try
		{
			if (ID != null && 38 == ID.Length)
			{
				result = new Guid(ID.Substring(2).Replace('_', '-'));
			}
		}
		catch
		{
		}
		return result;
	}

	internal static string ReplaceClassResourcePathTokens(string originalString, string assembly, string typeName)
	{
		string result = originalString;
		if (!string.IsNullOrEmpty(originalString) && (originalString.StartsWith(ReplacementTokens.MakeTokenString("WPR")) || originalString.StartsWith(ReplacementTokens.MakeTokenString("WPSRR"))) && !string.IsNullOrEmpty(assembly) && !string.IsNullOrEmpty(typeName))
		{
			try
			{
				SPWeb sPWeb = CurrentWeb();
				if (sPWeb != null)
				{
					TypeCacheEntry typeCacheEntry = null;
					typeCacheEntry = sPWeb.TypeCache.GetTypeCacheEntry(sPWeb, assembly, typeName);
					if (typeCacheEntry != null)
					{
						string webRelativeClassResourcePath = typeCacheEntry.WebRelativeClassResourcePath;
						result = ReplaceClassResourcePathTokensCore(originalString, webRelativeClassResourcePath, sPWeb);
					}
				}
			}
			catch
			{
				result = MakeLayoutsRootServerRelative("images/webpart.gif");
			}
		}
		return result;
	}

	internal static string ReplaceClassResourcePathTokensCore(string orginalString, string webRelativeClassResourcePath, SPWeb spWeb)
	{
		string result = orginalString;
		if (orginalString.StartsWith(ReplacementTokens.MakeTokenString("WPR")))
		{
			string newValue = spWeb.Url + "/" + webRelativeClassResourcePath;
			result = orginalString.Replace(ReplacementTokens.MakeTokenString("WPR"), newValue);
		}
		else if (orginalString.StartsWith(ReplacementTokens.MakeTokenString("WPSRR")))
		{
			string serverRelativeUrlFromUrl = spWeb.GetServerRelativeUrlFromUrl(webRelativeClassResourcePath);
			result = orginalString.Replace(ReplacementTokens.MakeTokenString("WPSRR"), serverRelativeUrlFromUrl);
		}
		return result;
	}

	internal static int CommaIndexInTypeName(string typeName)
	{
		int num = typeName.LastIndexOf(',');
		if (num < 0)
		{
			return -1;
		}
		int num2 = typeName.LastIndexOf(']');
		if (num2 > num)
		{
			return -1;
		}
		return typeName.IndexOf(',', num2 + 1);
	}

	internal static Type GetTypeFromAssembly(string typeName, bool throwOnError, bool ignoreCase)
	{
		return GetTypeFromAssembly(typeName, throwOnError, ignoreCase, safeLoad: false);
	}

	internal static Type GetTypeFromAssembly(string typeName, bool throwOnError, bool ignoreCase, bool safeLoad)
	{
		if (!string.IsNullOrEmpty(typeName))
		{
			int num = CommaIndexInTypeName(typeName);
			if (-1 != num)
			{
				Type result = null;
				Assembly assembly = null;
				try
				{
					if (safeLoad)
					{
						AppDomain.CurrentDomain.ReflectionOnlyAssemblyResolve += ResolveReflectionOnlyAssembly;
						assembly = Assembly.ReflectionOnlyLoad(typeName.Substring(num + 1));
					}
					else
					{
						assembly = Assembly.Load(typeName.Substring(num + 1));
					}
				}
				catch
				{
					if (throwOnError)
					{
						throw;
					}
				}
				if (null != assembly)
				{
					result = assembly.GetType(typeName.Substring(0, num), throwOnError, ignoreCase);
				}
				if (safeLoad)
				{
					AppDomain.CurrentDomain.ReflectionOnlyAssemblyResolve -= ResolveReflectionOnlyAssembly;
				}
				return result;
			}
			for (int i = 0; i < typeName.Length; i++)
			{
				switch (typeName[i])
				{
				case '<':
				case '>':
				case '[':
				case ']':
					if (throwOnError)
					{
						throw new ArgumentException(typeName);
					}
					return null;
				}
			}
		}
		return Type.GetType(typeName, throwOnError, ignoreCase);
	}

	private static Assembly ResolveReflectionOnlyAssembly(object sender, ResolveEventArgs args)
	{
		return Assembly.ReflectionOnlyLoad(args.Name);
	}

	internal static void WriteWebPartFileProperty(XmlWriter xmlWriter, string propName, string propValue)
	{
		if (propValue != null)
		{
			xmlWriter.WriteStartElement("property", "http://schemas.microsoft.com/WebPart/v3");
			xmlWriter.WriteAttributeString("name", propName);
			xmlWriter.WriteString(propValue);
			xmlWriter.WriteEndElement();
		}
	}
}
