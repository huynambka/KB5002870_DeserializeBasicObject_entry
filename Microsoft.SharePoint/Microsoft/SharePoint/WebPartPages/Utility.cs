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
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F83 RID: 12163
	internal class Utility
	{
		// Token: 0x0601D76A RID: 120682 RVA: 0x00A2537C File Offset: 0x00A2357C
		internal static byte[] SerializeObjectToByteArray(SPSerializationBinderBase binder, object state)
		{
			ULS.SendTraceTag(3981538U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Serialize to Byte array");
			IFormatter formatter = new SPObjectStateFormatter();
			formatter.Binder = binder;
			MemoryStream memoryStream = new MemoryStream(1024);
			byte[] array;
			try
			{
				formatter.Serialize(memoryStream, state);
				byte[] buffer = memoryStream.GetBuffer();
				array = new byte[(int)memoryStream.Length];
				Buffer.BlockCopy(buffer, 0, array, 0, array.Length);
			}
			finally
			{
				if (memoryStream != null)
				{
					memoryStream.Close();
				}
			}
			return array;
		}

		// Token: 0x0601D76B RID: 120683 RVA: 0x00A253FC File Offset: 0x00A235FC
		internal static byte[] SerializeArrayList(SPSerializationBinderBase binder, ArrayList list)
		{
			if (list == null || list.Count == 0)
			{
				return null;
			}
			object[] array = list.ToArray();
			return Utility.SerializeObjectToByteArray(binder, array);
		}

		// Token: 0x0601D76C RID: 120684 RVA: 0x00A25424 File Offset: 0x00A23624
		internal static object DeserializeByteArrayToObject(SPSerializationBinderBase binder, byte[] bytes)
		{
			if (bytes == null || bytes.Length == 0)
			{
				return null;
			}
			return ((IFormatter)new SPObjectStateFormatter
			{
				Binder = binder
			}).Deserialize(new MemoryStream(bytes));
		}

		// Token: 0x0601D76D RID: 120685 RVA: 0x00A25456 File Offset: 0x00A23656
		internal static string StorageKeyToID(Guid storageKey)
		{
			if (!(Guid.Empty == storageKey))
			{
				return "g_" + storageKey.ToString().Replace('-', '_');
			}
			return string.Empty;
		}

		// Token: 0x0601D76E RID: 120686 RVA: 0x00A2548B File Offset: 0x00A2368B
		internal static string CanonicalizeFullOrRelativeUrl(string fullOrRelativeUrl, bool includeQueryString, out bool isFullUrl)
		{
			return Utility.CanonicalizeFullOrRelativeUrlCore(fullOrRelativeUrl, includeQueryString, out isFullUrl);
		}

		// Token: 0x0601D76F RID: 120687 RVA: 0x00A25498 File Offset: 0x00A23698
		internal static string CanonicalizeFullOrRelativeUrl(string fullOrRelativeUrl, bool includeQueryString)
		{
			bool flag;
			return Utility.CanonicalizeFullOrRelativeUrlCore(fullOrRelativeUrl, includeQueryString, out flag);
		}

		// Token: 0x0601D770 RID: 120688 RVA: 0x00A254B0 File Offset: 0x00A236B0
		internal static SPResourcePath CanonicalizeFullOrRelativeUrl(SPResourcePath fullOrRelativeUrl, bool includeQueryString)
		{
			if (fullOrRelativeUrl == null)
			{
				throw new ArgumentNullException("fullOrRelativeUrl");
			}
			string text = Utility.CanonicalizeFullOrRelativeUrl(fullOrRelativeUrl.DecodedUrl, includeQueryString);
			return SPResourcePath.FromDecodedUrlUnsafe(text, false);
		}

		// Token: 0x0601D771 RID: 120689 RVA: 0x00A254E8 File Offset: 0x00A236E8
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
			Uri uri = new Uri(Utility.baseUri, fullOrRelativeUrl);
			string leftPart = uri.GetLeftPart(UriPartial.Authority);
			if (string.Compare(Utility.baseAuthority, leftPart, StringComparison.OrdinalIgnoreCase) == 0)
			{
				Uri uri2 = new Uri(Utility.baseUri2, fullOrRelativeUrl);
				if (string.Compare(Utility.baseAuthority, uri2.GetLeftPart(UriPartial.Authority), StringComparison.OrdinalIgnoreCase) != 0)
				{
					if (!includeQueryString)
					{
						uri = new Uri(Utility.baseUri + uri.AbsolutePath.Substring(1));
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
								Uri uri3 = new Uri(Utility.baseUri, stringBuilder.ToString());
								string text2 = uri3.ToString();
								int length = text2.Length;
								for (int j = 9; j < length; j += 3)
								{
									if (j + 2 >= length || '.' != text2[j] || '|' != text2[j + 1] || '/' != text2[j + 2])
									{
										c = text2[j];
										break;
									}
									num3++;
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
							ULS.SendTraceTag(1953198437U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Exception thrown while cannonicalizing a relative url.", new object[] { ex.Message });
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

		// Token: 0x0601D772 RID: 120690 RVA: 0x00A25768 File Offset: 0x00A23968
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
			if (-1 != num)
			{
				dirName = fullOrRelativeUri.Substring(0, num);
				leafName = fullOrRelativeUri.Substring(num + 1);
				return;
			}
			dirName = string.Empty;
			if (fullOrRelativeUri.Length > 0)
			{
				leafName = (('/' == fullOrRelativeUri[0]) ? fullOrRelativeUri.Substring(1) : fullOrRelativeUri);
				return;
			}
			leafName = string.Empty;
		}

		// Token: 0x0601D773 RID: 120691 RVA: 0x00A257F8 File Offset: 0x00A239F8
		internal static void SplitUrl(SPResourcePath fullOrRelativeUri, out SPResourcePath dirName, out SPResourcePath leafName)
		{
			if (fullOrRelativeUri == null)
			{
				dirName = SPResourcePath.EmptyPath;
				leafName = SPResourcePath.EmptyPath;
				return;
			}
			string text;
			string text2;
			Utility.SplitUrl(fullOrRelativeUri.DecodedUrl, out text, out text2);
			dirName = SPResourcePath.FromDecodedUrl(text);
			leafName = SPResourcePath.FromDecodedUrl(text2);
		}

		// Token: 0x0601D774 RID: 120692 RVA: 0x00A2583C File Offset: 0x00A23A3C
		internal static void SplitUrl(Uri fullUrl, out string dirName, out string leafName)
		{
			string text = Utility.CanonicalizeFullOrRelativeUrl(fullUrl.AbsolutePath, false);
			Utility.SplitUrl(text, out dirName, out leafName);
		}

		// Token: 0x0601D775 RID: 120693 RVA: 0x00A25860 File Offset: 0x00A23A60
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
					string text2;
					string text3;
					Utility.SplitAtQueryString(fullUrl, out text2, out text3);
					Uri uri;
					Uri.TryCreate(text2, UriKind.RelativeOrAbsolute, out uri);
					if (null != uri)
					{
						if (uri.IsAbsoluteUri)
						{
							string scheme = uri.Scheme;
							if (!string.IsNullOrEmpty(scheme) && scheme.StartsWith("http", StringComparison.OrdinalIgnoreCase))
							{
								string serverRelativeUrlFromUrl = web.GetServerRelativeUrlFromUrl(uri.ToString(), true, false);
								if (!string.IsNullOrEmpty(serverRelativeUrlFromUrl) && '/' == serverRelativeUrlFromUrl[0])
								{
									text = serverRelativeUrlFromUrl;
								}
							}
						}
						else
						{
							text = Utility.CanonicalizeFullOrRelativeUrl(text2, true);
						}
						if ((null != text) & (null != text3))
						{
							text += text3;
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

		// Token: 0x0601D776 RID: 120694 RVA: 0x00A25950 File Offset: 0x00A23B50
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
				return;
			}
			url = fullOrRelativeUrl;
		}

		// Token: 0x0601D777 RID: 120695 RVA: 0x00A25992 File Offset: 0x00A23B92
		internal static void SetMemberString(ref string destination, string source)
		{
			if (source != null && source.Length > 0)
			{
				destination = source;
				return;
			}
			destination = null;
		}

		// Token: 0x0601D778 RID: 120696 RVA: 0x00A259A7 File Offset: 0x00A23BA7
		internal static string GetMemberString(string value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			return value;
		}

		// Token: 0x0601D779 RID: 120697 RVA: 0x00A259B4 File Offset: 0x00A23BB4
		internal static bool IsHttpGetRequest()
		{
			bool flag = false;
			HttpContext httpContext = HttpContext.Current;
			try
			{
				if (httpContext != null && httpContext.Request != null)
				{
					flag = httpContext.Request.HttpMethod == "GET";
				}
			}
			catch
			{
			}
			return flag;
		}

		// Token: 0x0601D77B RID: 120699 RVA: 0x00A25B7F File Offset: 0x00A23D7F
		internal static Uri StripQueryString(Uri fullUrl)
		{
			return new Uri(fullUrl.GetLeftPart(UriPartial.Authority) + fullUrl.AbsolutePath);
		}

		// Token: 0x0601D77C RID: 120700 RVA: 0x00A25B98 File Offset: 0x00A23D98
		internal static bool IsVtiBinRequest()
		{
			bool flag = false;
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
				flag = absolutePath.ToLower(CultureInfo.InvariantCulture).IndexOf(Utility.VtiBinDir) >= 0;
			}
			return flag;
		}

		// Token: 0x0601D77D RID: 120701 RVA: 0x00A25BD8 File Offset: 0x00A23DD8
		internal static bool IsWebServiceRequest()
		{
			bool flag = false;
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
				flag = absolutePath.ToLower(CultureInfo.InvariantCulture).EndsWith("/_vti_bin/webpartpages.asmx");
			}
			return flag;
		}

		// Token: 0x0601D77E RID: 120702 RVA: 0x00A25C14 File Offset: 0x00A23E14
		internal static bool IsLayoutsRequest()
		{
			bool flag = false;
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
				flag = absolutePath.ToLower(CultureInfo.InvariantCulture).IndexOf("/_layouts/") >= 0;
			}
			return flag;
		}

		// Token: 0x0601D77F RID: 120703 RVA: 0x00A25C54 File Offset: 0x00A23E54
		internal static bool IsWebPartClassResourcesRequest()
		{
			bool flag = false;
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				string text = SPAlternateUrl.ContextUri.AbsolutePath.ToLower(CultureInfo.InvariantCulture);
				flag = text.IndexOf(Utility.WPResourcesDir) >= 0 || text.IndexOf(Utility._WPResourcesDir) >= 0;
			}
			return flag;
		}

		// Token: 0x0601D780 RID: 120704 RVA: 0x00A25CA8 File Offset: 0x00A23EA8
		internal static string GetWebUrlFromVtiBinUrl(string vtiBinUrl)
		{
			string text = vtiBinUrl.ToLower(CultureInfo.InvariantCulture);
			int num = text.IndexOf(Utility.VtiBinDir);
			string text2;
			if (num == 0)
			{
				text2 = "";
			}
			else
			{
				text2 = text.Substring(0, num);
			}
			return text2;
		}

		// Token: 0x0601D781 RID: 120705 RVA: 0x00A25CE2 File Offset: 0x00A23EE2
		internal static SPViewFlags ConvertToSPViewFlags(string viewflag)
		{
			if (string.IsNullOrEmpty(viewflag))
			{
				return (SPViewFlags)((ulong)int.MinValue);
			}
			return (SPViewFlags)Convert.ToInt32(viewflag, CultureInfo.InvariantCulture);
		}

		// Token: 0x0601D782 RID: 120706 RVA: 0x00A25D00 File Offset: 0x00A23F00
		internal static string ConvertFromSPViewFlags(SPViewFlags viewflags)
		{
			if ((ulong)(-2147483648) == (ulong)viewflags)
			{
				return string.Empty;
			}
			return ((int)viewflags).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0601D783 RID: 120707 RVA: 0x00A25D2C File Offset: 0x00A23F2C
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
				string text = input.Substring(num + 1, num2 - num - 1);
				string text2;
				switch (text2 = text)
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

		// Token: 0x0601D784 RID: 120708 RVA: 0x00A25E2A File Offset: 0x00A2402A
		internal static bool BrowserIsNetscape(HttpBrowserCapabilities browser)
		{
			return browser.Browser == "Netscape";
		}

		// Token: 0x0601D785 RID: 120709 RVA: 0x00A25E3C File Offset: 0x00A2403C
		internal static bool BrowserIsIE(HttpBrowserCapabilities browser)
		{
			return !Utility.PlatformIsMac(browser) && (browser.Browser == "IE" || browser.Browser == "IEMobile" || browser.Browser == "InternetExplorer");
		}

		// Token: 0x0601D786 RID: 120710 RVA: 0x00A25E8C File Offset: 0x00A2408C
		internal static bool BrowserIsEdge(HttpBrowserCapabilities browser)
		{
			if (HttpContext.Current != null && HttpContext.Current.Request != null)
			{
				string userAgent = HttpContext.Current.Request.UserAgent;
				if (!string.IsNullOrEmpty(userAgent) && userAgent.Contains(" Edge/"))
				{
					if (browser.Platform != "WinNT")
					{
						ULS.SendTraceTag(23700993U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Is Edge Browser with userAgent string: {0}. Browser.Platform: {1}.", new object[] { userAgent, browser.Platform });
					}
					return browser.Platform == "WinNT";
				}
			}
			return false;
		}

		// Token: 0x0601D787 RID: 120711 RVA: 0x00A25F20 File Offset: 0x00A24120
		internal static bool BrowserIsIPad9(HttpBrowserCapabilities browser)
		{
			if (!SPKillSwitch.IsActivated(Utility.CheckEdgeKillswitch, "03/22/2018", "Check IPAD") && HttpContext.Current != null && HttpContext.Current.Request != null)
			{
				string userAgent = HttpContext.Current.Request.UserAgent;
				if (!string.IsNullOrEmpty(userAgent) && userAgent.Contains("iPad; CPU OS 9_"))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601D788 RID: 120712 RVA: 0x00A25F7E File Offset: 0x00A2417E
		internal static bool PlatformIsMac(HttpBrowserCapabilities browser)
		{
			return browser.Platform == "MacPPC";
		}

		// Token: 0x0601D789 RID: 120713 RVA: 0x00A25F90 File Offset: 0x00A24190
		internal static bool BrowserIsIE60OrAbove(HttpBrowserCapabilities browser)
		{
			return Utility.BrowserIsIE(browser) && browser.MajorVersion >= 6;
		}

		// Token: 0x0601D78A RID: 120714 RVA: 0x00A25FA8 File Offset: 0x00A241A8
		internal static bool BrowserIsIE50OrAbove(HttpBrowserCapabilities browser)
		{
			return Utility.BrowserIsIE(browser) && browser.MajorVersion >= 5;
		}

		// Token: 0x0601D78B RID: 120715 RVA: 0x00A25FC0 File Offset: 0x00A241C0
		internal static bool BrowserIsFF20OrAbove(HttpBrowserCapabilities browser)
		{
			return Utility.BrowserIsFF(browser) && browser.MajorVersion >= 2;
		}

		// Token: 0x0601D78C RID: 120716 RVA: 0x00A25FD8 File Offset: 0x00A241D8
		internal static bool BrowserIsFF(HttpBrowserCapabilities browser)
		{
			return browser.Browser.ToUpperInvariant() == "FIREFOX";
		}

		// Token: 0x0601D78D RID: 120717 RVA: 0x00A25FEF File Offset: 0x00A241EF
		internal static bool BrowserIsIE50(HttpBrowserCapabilities browser)
		{
			return Utility.BrowserIsIE(browser) && browser.MajorVersion == 5 && browser.MinorVersion < 0.5;
		}

		// Token: 0x0601D78E RID: 120718 RVA: 0x00A26015 File Offset: 0x00A24215
		internal static bool BrowserIsIE55OrAbove(HttpBrowserCapabilities browser)
		{
			return Utility.BrowserIsIE(browser) && (double)browser.MajorVersion + browser.MinorVersion >= 5.5;
		}

		// Token: 0x0601D78F RID: 120719 RVA: 0x00A2603D File Offset: 0x00A2423D
		internal static bool BrowserIsChrome17OrAbove(HttpBrowserCapabilities browser)
		{
			return Utility.BrowserIsChrome(browser) && browser.MajorVersion >= 17;
		}

		// Token: 0x0601D790 RID: 120720 RVA: 0x00A26056 File Offset: 0x00A24256
		internal static bool BrowserIsChrome(HttpBrowserCapabilities browser)
		{
			return browser.Browser.ToUpperInvariant() == "CHROME";
		}

		// Token: 0x0601D791 RID: 120721 RVA: 0x00A2606D File Offset: 0x00A2426D
		internal static bool BrowserIsSafari(HttpBrowserCapabilities browser)
		{
			return browser.Browser.ToUpperInvariant() == "SAFARI";
		}

		// Token: 0x0601D792 RID: 120722 RVA: 0x00A26084 File Offset: 0x00A24284
		internal static string IntToString(int i)
		{
			if (i < Utility.numarray.Length)
			{
				return Utility.numarray[i];
			}
			return i.ToString();
		}

		// Token: 0x0601D793 RID: 120723 RVA: 0x00A2609F File Offset: 0x00A2429F
		internal static string FakeHTMLEllipsis(string str, int length)
		{
			if (str == null || str.Length <= length)
			{
				return str;
			}
			return str.Substring(0, length - 1) + "...";
		}

		// Token: 0x0601D794 RID: 120724 RVA: 0x00A260C4 File Offset: 0x00A242C4
		internal static SPWeb CurrentWeb()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				throw new InvalidOperationException();
			}
			return SPControl.GetContextWeb(httpContext);
		}

		// Token: 0x0601D795 RID: 120725 RVA: 0x00A260E8 File Offset: 0x00A242E8
		internal static void SetThreadCulture()
		{
			SPWeb spweb = Utility.CurrentWeb();
			if (spweb != null)
			{
				Utility.SetThreadCulture(spweb);
			}
		}

		// Token: 0x0601D796 RID: 120726 RVA: 0x00A26104 File Offset: 0x00A24304
		internal static void SetWebPageType(SPWeb web, string setupPath)
		{
			if (setupPath.EndsWith("\\DocumentTemplates\\wkpstd.aspx", StringComparison.OrdinalIgnoreCase))
			{
				web.FileType = SPTemplateFileType.WikiPage;
			}
		}

		// Token: 0x0601D797 RID: 120727 RVA: 0x00A2611B File Offset: 0x00A2431B
		internal static void SetIsGhosted(SPWeb web, bool isGHosted)
		{
			web.IsGhosted = isGHosted;
		}

		// Token: 0x0601D798 RID: 120728 RVA: 0x00A26124 File Offset: 0x00A24324
		internal static void SetThreadCulture(SPWeb spWeb)
		{
			Utility.SetThreadCulture(spWeb, false);
		}

		// Token: 0x0601D799 RID: 120729 RVA: 0x00A26130 File Offset: 0x00A24330
		internal static void SetThreadCulture(SPWeb spWeb, bool force)
		{
			if (spWeb != null)
			{
				HttpContext httpContext = HttpContext.Current;
				if (SPThreadContext.Get(Utility.IsThreadCultureBeingSet) != null || (!force && httpContext != null && httpContext.Items[Utility.IsThreadCultureSet] != null))
				{
					return;
				}
				try
				{
					SPThreadContext.Set(Utility.IsThreadCultureBeingSet, "true");
					CultureInfo cultureInfo = spWeb.Locale;
					SPUser currentUser = spWeb.CurrentUser;
					if (currentUser != null)
					{
						SPRegionalSettings regionalSettings = currentUser.RegionalSettings;
						if (regionalSettings != null && regionalSettings.LocaleId != (uint)cultureInfo.LCID)
						{
							cultureInfo = new CultureInfo((int)regionalSettings.LocaleId, false);
						}
					}
					uint num;
					if (spWeb.IsMultilingual && !string.IsNullOrEmpty(spWeb.AlternateUICultures))
					{
						if (httpContext != null && Utility.IsClientQuery(httpContext) && httpContext.Request.Headers["X-UseWebLanguage"] == "true")
						{
							num = spWeb.Language;
						}
						else
						{
							Utility.ComputeUICultureForMUIWebs(spWeb.AlternateUICultures, spWeb.Language, out num);
						}
					}
					else
					{
						num = spWeb.Language;
					}
					CultureInfo cultureInfo2 = new CultureInfo((int)num, false);
					Utility.SetThreadCulture(cultureInfo, cultureInfo2, force);
					spWeb.SetRequestLCID(num);
				}
				finally
				{
					SPThreadContext.Set(Utility.IsThreadCultureBeingSet, null);
				}
			}
		}

		// Token: 0x0601D79A RID: 120730 RVA: 0x00A2625C File Offset: 0x00A2445C
		[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		private static bool TryGetPreferredUILanguagesAndCompatibilityLevelFromContext(out SPLanguageCollection userPreferredUILanguages, out int compatibilityLevel)
		{
			bool flag = false;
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
						HttpContext httpContext = HttpContext.Current;
						userPreferredUILanguages = SPLanguageSettings.GetPreferredDisplayLanguages(SPUtility.GetClientLanguagesOverride(httpContext), null, SPUtility.GetClientLanguages(httpContext), true);
					}
					compatibilityLevel = contextWeb.Site.CompatibilityLevel;
					flag = true;
				}
			}
			else if (SPThreadContext.Get(SPConstants.ThreadContextCompatibilityLevel) != null)
			{
				SPLanguageCollection splanguageCollection = SPUtility.CreateLanguageCollectionFromBcp47String(SPThreadContext.Get(SPConstants.ThreadContextUserOverrideLanguages) as string);
				SPLanguageCollection splanguageCollection2 = SPUtility.CreateLanguageCollectionFromBcp47String(SPThreadContext.Get(SPConstants.ThreadContextUserPreferredUILanguages) as string);
				SPLanguageCollection splanguageCollection3 = SPUtility.CreateLanguageCollectionFromBcp47String(SPThreadContext.Get(SPConstants.ThreadContextUserAcceptLanguages) as string);
				userPreferredUILanguages = SPLanguageSettings.GetPreferredDisplayLanguages(splanguageCollection, splanguageCollection2, splanguageCollection3, true);
				compatibilityLevel = (int)SPThreadContext.Get(SPConstants.ThreadContextCompatibilityLevel);
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601D79B RID: 120731 RVA: 0x00A26340 File Offset: 0x00A24540
		internal static bool IsUICultureForMUIWebENGB(SPWeb web)
		{
			if (web.IsMultilingual && !string.IsNullOrEmpty(web.AlternateUICultures))
			{
				SPLanguageCollection splanguageCollection;
				int num;
				if (!Utility.TryGetPreferredUILanguagesAndCompatibilityLevelFromContext(out splanguageCollection, out num) || num < 15)
				{
					return false;
				}
				if (splanguageCollection.Count > 0)
				{
					return splanguageCollection[0].LCID == Utility.ENGBLCID;
				}
			}
			return false;
		}

		// Token: 0x0601D79C RID: 120732 RVA: 0x00A26394 File Offset: 0x00A24594
		internal static bool GetUICultureForMUIWeb(SPWeb web, out int lcid)
		{
			lcid = 0;
			if (web.IsMultilingual && !string.IsNullOrEmpty(web.AlternateUICultures))
			{
				SPLanguageCollection splanguageCollection;
				int num;
				if (!Utility.TryGetPreferredUILanguagesAndCompatibilityLevelFromContext(out splanguageCollection, out num) || num < 15)
				{
					return false;
				}
				if (splanguageCollection.Count > 0 && splanguageCollection[0].LCID > 0)
				{
					lcid = splanguageCollection[0].LCID;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601D79D RID: 120733 RVA: 0x00A263F4 File Offset: 0x00A245F4
		internal static void ComputeUICultureForMUIWebs(string strMUILanguages, uint WebLanguage, out uint uiCultureLcid)
		{
			uiCultureLcid = WebLanguage;
			SPLanguageCollection splanguageCollection;
			int num;
			if (!Utility.TryGetPreferredUILanguagesAndCompatibilityLevelFromContext(out splanguageCollection, out num))
			{
				return;
			}
			if (splanguageCollection == null)
			{
				splanguageCollection = new SPLanguageCollection(new SPLanguage[]
				{
					new SPLanguage((int)WebLanguage, "", null)
				});
			}
			HashSet<int> hashSet = new HashSet<int>();
			foreach (object obj in SPLanguageSettings.GetGlobalInstalledLanguages(num))
			{
				SPLanguage splanguage = (SPLanguage)obj;
				hashSet.Add(splanguage.LCID);
			}
			List<string> list = new List<string>();
			using (SPRequestAny requestAny = SPFarm.RequestAny)
			{
				string text = null;
				requestAny.Request.GetLanguageTag(WebLanguage, out text);
				list.Add(text);
				string[] array = strMUILanguages.Split(new char[] { ';' });
				for (int i = 0; i < array.Length; i++)
				{
					int num2 = Convert.ToInt32(array[i], CultureInfo.InvariantCulture);
					if (hashSet.Contains(num2))
					{
						requestAny.Request.GetLanguageTag((uint)num2, out text);
						list.Add(text);
					}
				}
			}
			List<string> list2 = new List<string>();
			foreach (object obj2 in splanguageCollection)
			{
				SPLanguage splanguage2 = (SPLanguage)obj2;
				list2.Add(splanguage2.LanguageTag);
			}
			string text2;
			SPLanguage splanguage3;
			if (SPLanguageSettings.TryDetermineLanguage(list.ToArray(), list2.ToArray(), out text2) && SPLanguageSettings.TryParseLanguageTag(text2, out splanguage3))
			{
				uiCultureLcid = (uint)splanguage3.LCID;
			}
		}

		// Token: 0x0601D79E RID: 120734 RVA: 0x00A265B8 File Offset: 0x00A247B8
		internal static void SetThreadCulture(CultureInfo culture, CultureInfo uiCulture)
		{
			Utility.SetThreadCulture(culture, uiCulture, false);
		}

		// Token: 0x0601D79F RID: 120735 RVA: 0x00A265C4 File Offset: 0x00A247C4
		[SecurityPermission(SecurityAction.Assert, ControlThread = true)]
		internal static void SetThreadCulture(CultureInfo culture, CultureInfo uiCulture, bool force)
		{
			HttpContext httpContext = HttpContext.Current;
			if (!force && httpContext != null && httpContext.Items[Utility.IsThreadCultureSet] != null)
			{
				return;
			}
			if (!Thread.CurrentThread.CurrentCulture.Equals(culture))
			{
				Thread.CurrentThread.CurrentCulture = culture;
			}
			if (!Thread.CurrentThread.CurrentUICulture.Equals(uiCulture))
			{
				Thread.CurrentThread.CurrentUICulture = uiCulture;
			}
			if (httpContext != null)
			{
				httpContext.Items[Utility.IsThreadCultureSet] = true;
			}
		}

		// Token: 0x0601D7A0 RID: 120736 RVA: 0x00A26643 File Offset: 0x00A24843
		internal static string MakeLayoutsRootServerRelative(string relativePath)
		{
			return "/" + SPUtility.ContextLayoutsFolder + "/" + relativePath;
		}

		// Token: 0x0601D7A1 RID: 120737 RVA: 0x00A2665C File Offset: 0x00A2485C
		internal static string MakeLayoutsServerRelative(string relativePath)
		{
			string text;
			try
			{
				SPWeb spweb = Utility.CurrentWeb();
				text = spweb.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(spweb) + "/" + relativePath);
			}
			catch
			{
				text = null;
			}
			return text;
		}

		// Token: 0x0601D7A2 RID: 120738 RVA: 0x00A266A0 File Offset: 0x00A248A0
		internal static string MakeLayoutsLangRootServerRelative(string relativePath)
		{
			string text2;
			try
			{
				SPWeb spweb = Utility.CurrentWeb();
				string text = Utility.IntToString((int)spweb.Language);
				text2 = string.Concat(new string[]
				{
					"/",
					SPUtility.GetLayoutsFolder(spweb),
					"/",
					text,
					"/",
					relativePath
				});
			}
			catch
			{
				text2 = null;
			}
			return text2;
		}

		// Token: 0x0601D7A3 RID: 120739 RVA: 0x00A26710 File Offset: 0x00A24910
		internal static string MakeHelpLangRootServerRelative(string relativePath)
		{
			string text2;
			try
			{
				SPWeb spweb = Utility.CurrentWeb();
				string text = Utility.IntToString((int)spweb.Language);
				text2 = "/_vti_bin/help/" + text + "/sts/html/" + relativePath;
			}
			catch
			{
				text2 = null;
			}
			return text2;
		}

		// Token: 0x0601D7A4 RID: 120740 RVA: 0x00A2675C File Offset: 0x00A2495C
		internal static string GetPlaceHolderDesignTimeHtml(Control control)
		{
			return "<div class=\"UserGeneric\">" + control.GetType().FullName + "</div>";
		}

		// Token: 0x0601D7A5 RID: 120741 RVA: 0x00A26778 File Offset: 0x00A24978
		internal static PathPattern CheckPath(string path, PathPattern validPattern)
		{
			Uri uri = null;
			if ((PathPattern.RelativeURL & validPattern) != PathPattern.None && !SPUtilityInternal.StsCompareStrings(path, "http://") && !SPUtilityInternal.StsCompareStrings(path, "https://"))
			{
				try
				{
					uri = new Uri(Utility.baseUri, path);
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

		// Token: 0x0601D7A6 RID: 120742 RVA: 0x00A26868 File Offset: 0x00A24A68
		internal static bool CheckForCustomToolpane(Page page)
		{
			bool flag = false;
			WebPartPage webPartPage = page as WebPartPage;
			if (webPartPage != null)
			{
				flag = SPUtility.CheckForCustomToolpane(SPAlternateUrl.ContextUri.OriginalString);
			}
			return flag;
		}

		// Token: 0x170097BF RID: 38847
		// (get) Token: 0x0601D7A7 RID: 120743 RVA: 0x00A26892 File Offset: 0x00A24A92
		internal static string ToolPaneMaximizedHiddenField
		{
			get
			{
				return "MSOTlPn_Maximized";
			}
		}

		// Token: 0x0601D7A8 RID: 120744 RVA: 0x00A2689C File Offset: 0x00A24A9C
		internal static bool IsToolPaneMaximized(Page page)
		{
			bool flag = false;
			if (SPRequestParameterUtility.GetValue<string>(page.Request, "MSOTlPn_Maximized", SPRequestParameterSource.Form) != null)
			{
				try
				{
					flag = SPRequestParameterUtility.GetValue<bool>(page.Request, "MSOTlPn_Maximized", SPRequestParameterSource.Form);
				}
				catch (FormatException ex)
				{
					ULS.ShipAssertTag(963803443U, ULSCat.msoulscat_WSS_WebParts, false, ex.Message, new object[0]);
				}
			}
			return flag;
		}

		// Token: 0x170097C0 RID: 38848
		// (get) Token: 0x0601D7A9 RID: 120745 RVA: 0x00A26904 File Offset: 0x00A24B04
		internal static string ToolpaneWidenAttribute
		{
			get
			{
				return "ms-tlpnwiden";
			}
		}

		// Token: 0x170097C1 RID: 38849
		// (get) Token: 0x0601D7AA RID: 120746 RVA: 0x00A2690B File Offset: 0x00A24B0B
		internal static int ChangeInToolPaneWidthWhenMaximized
		{
			get
			{
				return 120;
			}
		}

		// Token: 0x0601D7AB RID: 120747 RVA: 0x00A26910 File Offset: 0x00A24B10
		internal static bool IsBidiWeb()
		{
			bool flag = false;
			SPWeb spweb = Utility.CurrentWeb();
			if (spweb != null)
			{
				flag = Utility.IsBidiLocale(spweb.Language);
			}
			return flag;
		}

		// Token: 0x0601D7AC RID: 120748 RVA: 0x00A26938 File Offset: 0x00A24B38
		internal static bool IsBidiLocale(uint lcid)
		{
			return 1025U == lcid || 1037U == lcid;
		}

		// Token: 0x0601D7AD RID: 120749 RVA: 0x00A2695C File Offset: 0x00A24B5C
		internal static bool CurrentLocaleIsBidi()
		{
			return Utility.IsBidiLocale((uint)CultureInfo.CurrentUICulture.LCID);
		}

		// Token: 0x0601D7AE RID: 120750 RVA: 0x00A2696D File Offset: 0x00A24B6D
		internal static string BidiConcat(string s1, string s2)
		{
			if (Utility.CurrentLocaleIsBidi())
			{
				return s2 + s1;
			}
			return s1 + s2;
		}

		// Token: 0x0601D7AF RID: 120751 RVA: 0x00A26988 File Offset: 0x00A24B88
		private static string GetValueFromDictionary(IDictionary dictionary, string key)
		{
			string text = null;
			if (dictionary != null)
			{
				text = (string)dictionary[key];
			}
			return text;
		}

		// Token: 0x0601D7B0 RID: 120752 RVA: 0x00A269A8 File Offset: 0x00A24BA8
		internal static void InitializeFromDictionary(IDictionary dictionary, string key, ref int i)
		{
			string valueFromDictionary = Utility.GetValueFromDictionary(dictionary, key);
			if (valueFromDictionary != null)
			{
				i = int.Parse(valueFromDictionary);
			}
		}

		// Token: 0x0601D7B1 RID: 120753 RVA: 0x00A269C8 File Offset: 0x00A24BC8
		internal static void InitializeFromDictionary(IDictionary dictionary, string key, ref bool b)
		{
			string valueFromDictionary = Utility.GetValueFromDictionary(dictionary, key);
			if (valueFromDictionary != null)
			{
				b = bool.Parse(valueFromDictionary);
			}
		}

		// Token: 0x0601D7B2 RID: 120754 RVA: 0x00A269E8 File Offset: 0x00A24BE8
		internal static void InitializeFromDictionary(IDictionary dictionary, string key, ref string s)
		{
			string valueFromDictionary = Utility.GetValueFromDictionary(dictionary, key);
			if (valueFromDictionary != null)
			{
				s = valueFromDictionary;
			}
		}

		// Token: 0x0601D7B3 RID: 120755 RVA: 0x00A26A04 File Offset: 0x00A24C04
		internal static BrowserType GetBrowserType(HttpContext httpContext)
		{
			if (httpContext == null)
			{
				return BrowserType.None;
			}
			if (Utility.IsWebServiceRequest())
			{
				return BrowserType.Type1;
			}
			HttpBrowserCapabilities browser = httpContext.Request.Browser;
			string browser2;
			switch (browser2 = browser.Browser)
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
					return (browser.MinorVersion >= 0.5) ? BrowserType.Type1 : BrowserType.Type2;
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
					return (Utility.GetSafariVersion(httpContext.Request.UserAgent) >= 120.0) ? BrowserType.Type2 : BrowserType.Type3;
				}
				if (string.Compare(browser.Id, "mozillafirefox", true, CultureInfo.InvariantCulture) == 0)
				{
					return (browser.MajorVersion >= 1) ? BrowserType.Type2 : BrowserType.Type3;
				}
				return (Utility.GetTwoDigitVersion(browser.Version) >= 1.4) ? BrowserType.Type2 : BrowserType.Type3;
			case "AppleMAC-Safari":
				return (Utility.GetSafariVersion(httpContext.Request.UserAgent) >= 120.0) ? BrowserType.Type2 : BrowserType.Type3;
			}
			return BrowserType.Type3;
		}

		// Token: 0x0601D7B4 RID: 120756 RVA: 0x00A26C64 File Offset: 0x00A24E64
		internal static int GetBrowserTier(HttpContext ctx)
		{
			if (ctx == null)
			{
				return 3;
			}
			if (Utility.IsWebServiceRequest())
			{
				return 1;
			}
			HttpBrowserCapabilities browser = ctx.Request.Browser;
			string browser2;
			switch (browser2 = browser.Browser)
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
			}
			return 3;
		}

		// Token: 0x0601D7B5 RID: 120757 RVA: 0x00A26D84 File Offset: 0x00A24F84
		internal static string GetPointerCursor(HttpContext httpContext)
		{
			return "pointer";
		}

		// Token: 0x0601D7B6 RID: 120758 RVA: 0x00A26D8C File Offset: 0x00A24F8C
		internal static double GetSafariVersion(string userAgent)
		{
			double num = 0.0;
			Match match = Utility.safariVersionPattern.Match(userAgent);
			if (match.Success)
			{
				string value = match.Groups[1].Value;
				try
				{
					num = double.Parse(value, CultureInfo.InvariantCulture);
				}
				catch (OverflowException)
				{
				}
			}
			return num;
		}

		// Token: 0x0601D7B7 RID: 120759 RVA: 0x00A26DEC File Offset: 0x00A24FEC
		private static double GetTwoDigitVersion(string browserVersion)
		{
			double num = 0.0;
			Match match = Utility.mozillaVersionPattern.Match(browserVersion);
			if (match.Success)
			{
				string value = match.Groups[1].Value;
				try
				{
					num = double.Parse(value, CultureInfo.InvariantCulture);
				}
				catch (OverflowException)
				{
				}
			}
			return num;
		}

		// Token: 0x0601D7B8 RID: 120760 RVA: 0x00A26E4C File Offset: 0x00A2504C
		internal static string PossibleDateToString(object objVariant)
		{
			if (objVariant is DateTime)
			{
				return ((DateTime)objVariant).ToString("G", DateTimeFormatInfo.InvariantInfo);
			}
			return Convert.ToString(objVariant, CultureInfo.InvariantCulture);
		}

		// Token: 0x0601D7B9 RID: 120761 RVA: 0x00A26E85 File Offset: 0x00A25085
		internal static string RegisterBrowserScriptFile(Control ctrl, Page page)
		{
			return Utility.RegisterBrowserScriptFile(ctrl, page, true);
		}

		// Token: 0x0601D7BA RID: 120762 RVA: 0x00A26E90 File Offset: 0x00A25090
		internal static string RegisterBrowserScriptFile(Control ctrl, Page page, bool forceRegister)
		{
			HttpContext httpContext;
			if (!SPKillSwitch.IsActivated(Utility.registerBrowserScriptKillswitch, "3/10/2017", "SPPPLAT_3101941"))
			{
				httpContext = HttpContext.Current;
				if (httpContext == null)
				{
					return null;
				}
				if (httpContext.Items["BrowserScriptLink"] != null)
				{
					return null;
				}
				if (!forceRegister && httpContext.Items["BrowserScriptRegister"] != null)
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
				httpContext = HttpContext.Current;
				if (httpContext == null)
				{
					return null;
				}
			}
			SPWeb contextWeb = SPControl.GetContextWeb(httpContext);
			BrowserType browserType = Utility.GetBrowserType(httpContext);
			string text;
			if (browserType == BrowserType.Type1 || Utility.GetBrowserTier(httpContext) <= 2)
			{
				text = "ie55up.js";
			}
			else if (Utility.BrowserIsIE(page.Request.Browser) && browserType != BrowserType.Type3)
			{
				text = "ie50up.js";
			}
			else
			{
				text = "non_ie.js";
			}
			if (!ScriptLink.IsCoreRegistered() && !ScriptLink.IsCoreRegisteredDeferred(true))
			{
				ScriptLink.Register(ctrl, page, "init.js", SPUtility.ContextCompatibilityLevel < 15);
			}
			if (forceRegister)
			{
				if (contextWeb != null && contextWeb.Site.CompatibilityLevel < 15)
				{
					ScriptLink.Register(ctrl, page, "msstring.js", true);
				}
				ScriptLink.Register(ctrl, page, text, SPUtility.ContextCompatibilityLevel < 15);
				HttpContext.Current.Items["BrowserScriptLink"] = Utility.s_browserScriptLinkObject;
			}
			else
			{
				if (contextWeb != null && contextWeb.Site.CompatibilityLevel < 15)
				{
					ScriptLink.RegisterOnDemand(page, "msstring.js", true);
				}
				ScriptLink.RegisterOnDemand(ctrl, page, "browserScript", text, SPUtility.ContextCompatibilityLevel < 15);
				if (contextWeb != null && contextWeb.Site.CompatibilityLevel < 15)
				{
					ScriptLink.RegisterDemandDependency(ctrl, page, "browserScript", "msstring.js");
				}
				HttpContext.Current.Items["BrowserScriptRegister"] = Utility.s_browserScriptLinkObject;
			}
			return text;
		}

		// Token: 0x0601D7BB RID: 120763 RVA: 0x00A27054 File Offset: 0x00A25254
		internal static string GenerateAttachEventScript(string element, string type, string handler)
		{
			HttpContext httpContext = HttpContext.Current;
			if (Utility.BrowserIsIE(httpContext.Request.Browser))
			{
				return string.Concat(new string[] { element, ".attachEvent('", type, "',", handler, ");" });
			}
			return string.Concat(new string[]
			{
				element,
				".addEventListener('",
				type.Substring(2),
				"',",
				handler,
				",false);"
			});
		}

		// Token: 0x0601D7BC RID: 120764 RVA: 0x00A270E4 File Offset: 0x00A252E4
		internal static string BuildSODEnsureScriptFuncCommand(string key, string type, string script)
		{
			return string.Format(CultureInfo.InvariantCulture, "EnsureScriptFunc('{0}', '{1}', function() {{ {2} }});", new object[] { key, type, script });
		}

		// Token: 0x0601D7BD RID: 120765 RVA: 0x00A27114 File Offset: 0x00A25314
		internal static void SetAcceptHeaderVars(SPWeb web, HttpContext Context, Utility.EnsureWebDelegate delEnsureWeb)
		{
			HttpCookie httpCookie = Context.Request.Cookies["Microsoft.Sharepoint.AcceptHeaders"];
			string text;
			if (httpCookie == null)
			{
				text = Context.Request.ServerVariables["HTTP_ACCEPT"];
			}
			else
			{
				text = httpCookie.Value;
			}
			delEnsureWeb();
			string text2 = web.Request.HandleCookieOrAcceptTypes(web.Url, text, web.Site.CompatibilityLevel, httpCookie != null);
			if (text2 != null)
			{
				HttpCookie httpCookie2 = new HttpCookie("Microsoft.Sharepoint.AcceptHeaders");
				httpCookie2.Value = text2;
				httpCookie2.Expires = DateTime.Now.Add(new TimeSpan(365, 0, 0, 0));
				if (httpCookie == null)
				{
					Context.Response.Cookies.Add(httpCookie2);
					return;
				}
				Context.Response.Cookies.Set(httpCookie2);
			}
		}

		// Token: 0x0601D7BE RID: 120766 RVA: 0x00A271E4 File Offset: 0x00A253E4
		internal static string SerializeObjectToString(SPSerializationBinderBase binder, object state)
		{
			string text = null;
			if (state != null)
			{
				byte[] array = Utility.SerializeObjectToByteArray(binder, state);
				text = Convert.ToBase64String(array);
			}
			return text;
		}

		// Token: 0x0601D7BF RID: 120767 RVA: 0x00A27208 File Offset: 0x00A25408
		internal static object DeserializeStringToObject(SPSerializationBinderBase binder, string aString)
		{
			object obj = null;
			if (!string.IsNullOrEmpty(aString))
			{
				byte[] array = Convert.FromBase64String(aString);
				obj = Utility.DeserializeByteArrayToObject(binder, array);
			}
			return obj;
		}

		// Token: 0x0601D7C0 RID: 120768 RVA: 0x00A27234 File Offset: 0x00A25434
		internal static Guid IDToStorageKey(string ID)
		{
			Guid guid = Guid.Empty;
			try
			{
				if (ID != null && 38 == ID.Length)
				{
					guid = new Guid(ID.Substring(2).Replace('_', '-'));
				}
			}
			catch
			{
			}
			return guid;
		}

		// Token: 0x0601D7C1 RID: 120769 RVA: 0x00A27280 File Offset: 0x00A25480
		internal static string ReplaceClassResourcePathTokens(string originalString, string assembly, string typeName)
		{
			string text = originalString;
			if (!string.IsNullOrEmpty(originalString) && (originalString.StartsWith(ReplacementTokens.MakeTokenString("WPR")) || originalString.StartsWith(ReplacementTokens.MakeTokenString("WPSRR"))) && !string.IsNullOrEmpty(assembly) && !string.IsNullOrEmpty(typeName))
			{
				try
				{
					SPWeb spweb = Utility.CurrentWeb();
					if (spweb != null)
					{
						TypeCacheEntry typeCacheEntry = spweb.TypeCache.GetTypeCacheEntry(spweb, assembly, typeName);
						if (typeCacheEntry != null)
						{
							string webRelativeClassResourcePath = typeCacheEntry.WebRelativeClassResourcePath;
							text = Utility.ReplaceClassResourcePathTokensCore(originalString, webRelativeClassResourcePath, spweb);
						}
					}
				}
				catch
				{
					text = Utility.MakeLayoutsRootServerRelative("images/webpart.gif");
				}
			}
			return text;
		}

		// Token: 0x0601D7C2 RID: 120770 RVA: 0x00A2731C File Offset: 0x00A2551C
		internal static string ReplaceClassResourcePathTokensCore(string orginalString, string webRelativeClassResourcePath, SPWeb spWeb)
		{
			string text = orginalString;
			if (orginalString.StartsWith(ReplacementTokens.MakeTokenString("WPR")))
			{
				string text2 = spWeb.Url + "/" + webRelativeClassResourcePath;
				text = orginalString.Replace(ReplacementTokens.MakeTokenString("WPR"), text2);
			}
			else if (orginalString.StartsWith(ReplacementTokens.MakeTokenString("WPSRR")))
			{
				string serverRelativeUrlFromUrl = spWeb.GetServerRelativeUrlFromUrl(webRelativeClassResourcePath);
				text = orginalString.Replace(ReplacementTokens.MakeTokenString("WPSRR"), serverRelativeUrlFromUrl);
			}
			return text;
		}

		// Token: 0x0601D7C3 RID: 120771 RVA: 0x00A27390 File Offset: 0x00A25590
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

		// Token: 0x0601D7C4 RID: 120772 RVA: 0x00A273C8 File Offset: 0x00A255C8
		internal static Type GetTypeFromAssembly(string typeName, bool throwOnError, bool ignoreCase)
		{
			return Utility.GetTypeFromAssembly(typeName, throwOnError, ignoreCase, false);
		}

		// Token: 0x0601D7C5 RID: 120773 RVA: 0x00A273D4 File Offset: 0x00A255D4
		internal static Type GetTypeFromAssembly(string typeName, bool throwOnError, bool ignoreCase, bool safeLoad)
		{
			if (!string.IsNullOrEmpty(typeName))
			{
				int num = Utility.CommaIndexInTypeName(typeName);
				if (-1 != num)
				{
					Type type = null;
					Assembly assembly = null;
					try
					{
						if (safeLoad)
						{
							AppDomain.CurrentDomain.ReflectionOnlyAssemblyResolve += Utility.ResolveReflectionOnlyAssembly;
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
						type = assembly.GetType(typeName.Substring(0, num), throwOnError, ignoreCase);
					}
					if (safeLoad)
					{
						AppDomain.CurrentDomain.ReflectionOnlyAssemblyResolve -= Utility.ResolveReflectionOnlyAssembly;
					}
					return type;
				}
				int i = 0;
				while (i < typeName.Length)
				{
					char c = typeName[i];
					char c2 = c;
					switch (c2)
					{
					case '<':
					case '>':
						goto IL_00D5;
					case '=':
						break;
					default:
						switch (c2)
						{
						case '[':
						case ']':
							goto IL_00D5;
						}
						break;
					}
					i++;
					continue;
					IL_00D5:
					if (throwOnError)
					{
						throw new ArgumentException(typeName);
					}
					return null;
				}
			}
			return Type.GetType(typeName, throwOnError, ignoreCase);
		}

		// Token: 0x0601D7C6 RID: 120774 RVA: 0x00A274F4 File Offset: 0x00A256F4
		private static Assembly ResolveReflectionOnlyAssembly(object sender, ResolveEventArgs args)
		{
			return Assembly.ReflectionOnlyLoad(args.Name);
		}

		// Token: 0x0601D7C7 RID: 120775 RVA: 0x00A27501 File Offset: 0x00A25701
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

		// Token: 0x04018B01 RID: 101121
		private const string m_toolPaneMaximizedFieldName = "MSOTlPn_Maximized";

		// Token: 0x04018B02 RID: 101122
		private const int _changeInToolPaneWidthWhenMaximized = 120;

		// Token: 0x04018B03 RID: 101123
		internal const string m_toolPaneWidenAttribute = "ms-tlpnwiden";

		// Token: 0x04018B04 RID: 101124
		private const string HttpBrowserIE = "IE";

		// Token: 0x04018B05 RID: 101125
		private const string HttpBrowserIEEdgeMode = "InternetExplorer";

		// Token: 0x04018B06 RID: 101126
		private const string HttpBrowserIEMobile = "IEMobile";

		// Token: 0x04018B07 RID: 101127
		private const string HttpBrowserOpera = "Opera";

		// Token: 0x04018B08 RID: 101128
		private const string HttpBrowserNetscape = "Netscape";

		// Token: 0x04018B09 RID: 101129
		private const string HttpBrowserFirefox = "Firefox";

		// Token: 0x04018B0A RID: 101130
		private const string HttpBrowserChrome = "Chrome";

		// Token: 0x04018B0B RID: 101131
		private const string HttpBrowserSafari = "Safari";

		// Token: 0x04018B0C RID: 101132
		private const string HttpBrowserMozilla = "Mozilla";

		// Token: 0x04018B0D RID: 101133
		private const string HttpBrowserAppleMACSafari = "AppleMAC-Safari";

		// Token: 0x04018B0E RID: 101134
		private static Uri baseUri = new Uri("http://x");

		// Token: 0x04018B0F RID: 101135
		private static Uri baseUri2 = new Uri("http://y");

		// Token: 0x04018B10 RID: 101136
		private static string baseAuthority = Utility.baseUri.GetLeftPart(UriPartial.Authority);

		// Token: 0x04018B11 RID: 101137
		internal static string IsThreadCultureSet = "IsThreadCultureSet";

		// Token: 0x04018B12 RID: 101138
		internal static string IsThreadCultureBeingSet = "IsThreadCultureBeingSet";

		// Token: 0x04018B13 RID: 101139
		private static string VtiBinDir = "/_vti_bin/";

		// Token: 0x04018B14 RID: 101140
		private static string WPResourcesDir = "/wpresources/";

		// Token: 0x04018B15 RID: 101141
		private static string _WPResourcesDir = "/_wpresources/";

		// Token: 0x04018B16 RID: 101142
		private static string[] numarray = new string[]
		{
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20"
		};

		// Token: 0x04018B17 RID: 101143
		private static Regex safariVersionPattern = new Regex("AppleWebKit/(\\d+(?:\\.\\d+)?)");

		// Token: 0x04018B18 RID: 101144
		private static Regex mozillaVersionPattern = new Regex("(\\d+(?:\\.\\d+)?)");

		// Token: 0x04018B19 RID: 101145
		internal static int ENGBLCID = 2057;

		// Token: 0x04018B1A RID: 101146
		private static readonly object s_browserScriptLinkObject = new object();

		// Token: 0x04018B1B RID: 101147
		internal static readonly Guid registerBrowserScriptKillswitch = new Guid("ff28cca4-0f8c-4b2d-b664-79d817c40e0d");

		// Token: 0x04018B1C RID: 101148
		private static readonly Guid CheckEdgeKillswitch = new Guid("C7BA4E94-9E04-48EF-8125-FB3C3E247E10");

		// Token: 0x02002F84 RID: 12164
		// (Invoke) Token: 0x0601D7CA RID: 120778
		internal delegate void EnsureWebDelegate();

		// Token: 0x02002F85 RID: 12165
		internal class ConfigSettings
		{
			// Token: 0x170097C2 RID: 38850
			// (get) Token: 0x0601D7CD RID: 120781 RVA: 0x00A27537 File Offset: 0x00A25737
			internal static int MaxZoneParts
			{
				get
				{
					Utility.ConfigSettings.InitConfigSettings();
					return Utility.ConfigSettings.__maxZoneParts;
				}
			}

			// Token: 0x170097C3 RID: 38851
			// (get) Token: 0x0601D7CE RID: 120782 RVA: 0x00A27543 File Offset: 0x00A25743
			internal static int MaxUserCodeParts
			{
				get
				{
					Utility.ConfigSettings.InitConfigSettings();
					return Utility.ConfigSettings.__maxUserCodeParts;
				}
			}

			// Token: 0x170097C4 RID: 38852
			// (get) Token: 0x0601D7CF RID: 120783 RVA: 0x00A2754F File Offset: 0x00A2574F
			internal static int PropertySizeLimit
			{
				get
				{
					Utility.ConfigSettings.InitConfigSettings();
					return Utility.ConfigSettings.__propertySizeLimit;
				}
			}

			// Token: 0x170097C5 RID: 38853
			// (get) Token: 0x0601D7D0 RID: 120784 RVA: 0x00A2755B File Offset: 0x00A2575B
			internal static string DatasheetControlGuid
			{
				get
				{
					Utility.ConfigSettings.InitConfigSettings();
					return Utility.ConfigSettings.__datasheetControlGuid;
				}
			}

			// Token: 0x170097C6 RID: 38854
			// (get) Token: 0x0601D7D1 RID: 120785 RVA: 0x00A27567 File Offset: 0x00A25767
			internal static bool EnableViewStateMac
			{
				get
				{
					Utility.ConfigSettings.InitConfigSettings();
					return Utility.ConfigSettings.__enableViewStateMac;
				}
			}

			// Token: 0x0601D7D2 RID: 120786 RVA: 0x00A27574 File Offset: 0x00A25774
			internal static void InitializeConfigSettingFromDictionary(IDictionary dictionary, string key, ref int i)
			{
				try
				{
					Utility.InitializeFromDictionary(dictionary, key, ref i);
				}
				catch
				{
					Utility.ConfigSettings.LogAndThrowMalformedConfigSetting(key);
				}
			}

			// Token: 0x0601D7D3 RID: 120787 RVA: 0x00A275A4 File Offset: 0x00A257A4
			internal static void InitializeConfigSettingFromDictionary(IDictionary dictionary, string key, ref string s)
			{
				try
				{
					Utility.InitializeFromDictionary(dictionary, key, ref s);
				}
				catch
				{
					Utility.ConfigSettings.LogAndThrowMalformedConfigSetting(key);
				}
			}

			// Token: 0x0601D7D4 RID: 120788 RVA: 0x00A275D4 File Offset: 0x00A257D4
			internal static void InitializeConfigSettingFromDictionary(IDictionary dictionary, string key, ref bool b)
			{
				try
				{
					Utility.InitializeFromDictionary(dictionary, key, ref b);
				}
				catch
				{
					Utility.ConfigSettings.LogAndThrowMalformedConfigSetting(key);
				}
			}

			// Token: 0x0601D7D5 RID: 120789 RVA: 0x00A27604 File Offset: 0x00A25804
			internal static void LogAndThrowMalformedConfigSetting(string attribute)
			{
				ULSEvent.eventULS6633.Send(WebPartPageResource.GetString("BadConfigAttribute", new object[] { attribute }));
				Utility.ConfigSettings.cacheException = new WebPartPageUserException(SPResource.GetString("SafeModeFailedInitialize", new object[0]));
				throw Utility.ConfigSettings.cacheException;
			}

			// Token: 0x0601D7D6 RID: 120790 RVA: 0x00A27650 File Offset: 0x00A25850
			internal static void InitConfigSettings()
			{
				if (Utility.ConfigSettings.cacheException != null)
				{
					throw Utility.ConfigSettings.cacheException;
				}
				if (!Utility.ConfigSettings.__configSettingsInitialized)
				{
					IDictionary dictionary = (IDictionary)ConfigurationManager.GetSection("SharePoint/WebPartLimits");
					if (dictionary != null)
					{
						Utility.ConfigSettings.InitializeConfigSettingFromDictionary(dictionary, "MaxZoneParts", ref Utility.ConfigSettings.__maxZoneParts);
						Utility.ConfigSettings.InitializeConfigSettingFromDictionary(dictionary, "MaxUserCodeParts", ref Utility.ConfigSettings.__maxUserCodeParts);
						Utility.ConfigSettings.InitializeConfigSettingFromDictionary(dictionary, "PropertySize", ref Utility.ConfigSettings.__propertySizeLimit);
						if (Utility.ConfigSettings.__propertySizeLimit < 0)
						{
							Utility.ConfigSettings.__propertySizeLimit = 0;
						}
					}
					dictionary = (IDictionary)ConfigurationManager.GetSection("SharePoint/WebPartControls");
					if (dictionary != null)
					{
						Utility.ConfigSettings.InitializeConfigSettingFromDictionary(dictionary, "DatasheetControlGuid", ref Utility.ConfigSettings.__datasheetControlGuid);
					}
					Utility.ConfigSettings.__configSettingsInitialized = true;
				}
			}

			// Token: 0x0601D7D7 RID: 120791 RVA: 0x00A276EC File Offset: 0x00A258EC
			internal static bool LoadEnableViewStateMacFromConfig(XmlNode pagesNode)
			{
				if (pagesNode != null && pagesNode.Attributes != null)
				{
					XmlAttribute xmlAttribute = pagesNode.Attributes["enableViewStateMac"];
					if (xmlAttribute != null)
					{
						return Utility.ConfigSettings.SetEnableViewStateMacSettings(xmlAttribute.Value);
					}
				}
				return false;
			}

			// Token: 0x0601D7D8 RID: 120792 RVA: 0x00A27728 File Offset: 0x00A25928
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

			// Token: 0x0601D7D9 RID: 120793 RVA: 0x00A27780 File Offset: 0x00A25980
			internal static bool SetEnableViewStateMacSettings(string enableViewStateMac)
			{
				if (string.Compare(enableViewStateMac, "false", false, CultureInfo.InvariantCulture) == 0)
				{
					Utility.ConfigSettings.__enableViewStateMac = false;
				}
				return true;
			}

			// Token: 0x04018B1D RID: 101149
			private static bool __configSettingsInitialized;

			// Token: 0x04018B1E RID: 101150
			private static int __maxZoneParts = 50;

			// Token: 0x04018B1F RID: 101151
			private static int __maxUserCodeParts = -1;

			// Token: 0x04018B20 RID: 101152
			private static int __propertySizeLimit = -1;

			// Token: 0x04018B21 RID: 101153
			private static string __datasheetControlGuid = "65BCBEE4-7728-41a0-97BE-14E1CAE36AAE";

			// Token: 0x04018B22 RID: 101154
			private static bool __enableViewStateMac = true;

			// Token: 0x04018B23 RID: 101155
			private static Exception cacheException;
		}
	}
}
