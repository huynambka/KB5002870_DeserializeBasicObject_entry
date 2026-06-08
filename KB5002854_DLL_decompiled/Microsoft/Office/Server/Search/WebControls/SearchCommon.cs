using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Principal;
using System.Web;
using System.Web.Caching;
using System.Web.UI;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

internal sealed class SearchCommon
{
	internal const string m_csContentClassSPSSearchQuery = "urn:content-class:SPSSearchQuery";

	internal const string m_csContentClassSPSNewsListing = "urn:content-class:SPSListing:News";

	internal const string m_csContentClassSPSPeople = "urn:content-class:SPSPeople";

	internal const string m_csContentClassSPSCategory = "urn:content-classes:SPSCategory";

	internal const string m_csContentClassSPSListing = "urn:content-classes:SPSListing";

	internal const string m_csContentClassSPSListingPerson = "urn:content-classes:SPSPersonListing";

	internal const string m_csContentClassSPSListingText = "urn:content-classes:SPSTextListing";

	internal const string m_csContentClassSPSListingSite = "urn:content-classes:SPSSiteListing";

	internal const string m_csContentClassSPSListingSR = "urn:content-classes:SPSSiteRegistry";

	internal const string m_csContentClassSTSSite = "STS_Web";

	internal const string m_csContentClassSTSSiteCollection = "STS_Site";

	internal const string m_csContentClassSTSV1Team = "STS_V1_Team";

	internal const string m_csContentClassSTSV2Team = "STS_V2_Team";

	internal const string m_csContentClassSTSEvents = "STS_List_Events";

	internal const string m_csContentClassSTSTasks = "STS_List_Tasks";

	internal const string m_csContentClassSTSSurvey = "STS_List_Survey";

	internal const string m_csContentClassSTSXMLForm = "STS_List_XMLForm";

	internal const string m_csContentClassSTSAnnouncements = "STS_List_Announcements";

	internal const string m_csContentClassSTSPictureLibrary = "STS_List_PictureLibrary";

	internal const string m_csContentClassSTSDocLibrary = "STS_List_DocumentLibrary";

	internal const string m_csContentClassSTSDocLibraryItems = "STS_ListItem_DocumentLibrary";

	internal const string m_csContentClassSTSPictureItem = "STS_ListItem_PictureLibrary";

	internal const string m_csContentClassSTSDiscussions = "STS_List_DiscussionBoard";

	internal const string m_csContentClassSTSContacts = "STS_List_Contacts";

	internal const string m_csContentClassSTSListBase = "STS_List";

	internal const string m_csContentClassSTSListing = "STS_List";

	internal const string m_csContentClassSTSListingLinks = "STS_List_Links";

	internal const string m_csContentCLassSTSListItem = "STS_ListItem";

	internal const string SearchboxQueryToken = "{searchboxquery}";

	internal const string SearchboxQueryTokenRegex = "\\{searchboxquery\\}|\\[searchboxquery\\]";

	internal const string SearchCenterUrlToken = "{searchcenterurl}";

	internal const string SearchCenterUrlTokenRegex = "\\{searchcenterurl\\}";

	internal const string DefaultPagesListNameToken = "{defaultpageslistname}";

	internal const string DefaultPagesListNameTokenRegex = "\\{defaultpageslistname\\}";

	internal const string ContextUrlToken = "{contexturl}";

	internal const string ContextUrlTokenRegex = "\\{contexturl\\}";

	internal const string m_csQIKeyword = "k";

	internal const string m_csQIRankingModelID = "rm";

	internal const string QIQueryLanguageID = "ql";

	internal const string QIHasSort = "hs";

	internal const string QIExpandSubstrate = "e";

	internal const string m_csQIAppendedQuery = "a";

	internal const string m_csQIScopes = "s";

	internal const string m_csQIContextualScope = "cs";

	internal const string m_csQIRealScopeName = "rs";

	internal const string m_csQIWhereAndCondition = "w";

	internal const string m_csQIContextualScopeUrl = "u";

	internal const string m_csQIStartAt = "start";

	internal const string m_csQIView = "v";

	internal const string m_csSrhdcConsumerGroupName = "Default";

	internal const string m_csSrhdcConsumerGroup = "CG_";

	internal const string QISuggestedQuery = "sq";

	internal const string m_csSrhdcObj = "OSSSRHDC_";

	internal const string m_csPriWebPart = "SRPRWP";

	internal const string m_csQSSite = "site";

	internal const string m_csQSAuthor = "author";

	internal const string m_csQSItem = "item";

	internal const string m_csRelevance = "relevance";

	internal const string m_csDate = "date";

	internal const string m_csName = "name";

	internal const string m_csDateTimeType = "System.DateTime";

	internal const string m_csStringType = "System.String";

	internal const string m_MainPeopleRankingModelID = "D9BFB1A1-9036-4627-83B2-BBD9983AC8A1";

	internal const string m_MainPeopleSocialDistanceRankingModelID = "4790B250-E2AF-4E4A-8136-600739EE3163";

	internal const string m_NameRankingModelID = "0BBA4D7D-4F2C-4086-975A-8F9D2B6C6D53";

	internal const string m_NameSocialDistanceRankingModelID = "5DF7BA10-55D6-4da1-B55F-896F7BCB486B";

	internal const string m_ExpertiseRankingModelID = "C8BDD081-7379-4c71-AAC8-61B6AA6E25A6";

	internal const string m_ExpertiseSocialDistanceRankingModelID = "02B657FE-924F-4b2b-BB91-4A12BAF9929A";

	internal const string m_csEnhancedFeatureScopeKey = "SRCH_ENH_FTR_SCOPE";

	internal const string m_csEnhancedFeatureUrlKey = "SRCH_ENH_FTR_URL";

	internal const string m_csEnhancedFeatureUrlWebKey = "SRCH_ENH_FTR_URL_WEB";

	internal const string m_csEnhancedFeatureUrlSiteKey = "SRCH_ENH_FTR_URL_SITE";

	internal const string m_csSiteDropDownModeKey = "SRCH_SITE_DROPDOWN_MODE";

	internal const string m_csSharedSearchBoxSettings = "SRCH_SB_SET";

	internal const string m_csSharedSearchBoxSettingsWeb = "SRCH_SB_SET_WEB";

	internal const string m_csSharedSearchBoxSettingsSite = "SRCH_SB_SET_SITE";

	internal const string m_csSearchVerticalsSettingsWeb = "SRCH_VERT_SET_WEB";

	internal const string m_strItemIconsListCacheKey = "SEARCHCACHE_KEY_ITEMIconsList";

	internal const int m_currentVersion = 4;

	internal static string m_csDefaultIconImg = "generaldocument.gif";

	internal static string FolderIconImg = "folder.gif";

	internal static string ImageIconImg = "imageresult_16x16.png";

	internal static string HtmlIconImg = "html16.png";

	internal static readonly Guid TWSTreatGuestUserAsAnonymous = new Guid("281530E8-7A56-49F0-851E-97601E156CA8");

	internal static string[] m_csQIScopesArr = new string[5] { "s1", "s2", "s3", "s4", "s5" };

	internal static string[] m_csQIContextualScopeUrlArr = new string[5] { "u1", "u2", "u3", "u4", "u5" };

	internal static string[] m_csQIStartAtArr = new string[5] { "start1", "start2", "start3", "start4", "start5" };

	internal static string[] m_csQIViewArr = new string[5] { "v1", "v2", "v3", "v4", "v5" };

	internal static string[] m_csQIContextualScopeArr = new string[5] { "cs1", "cs2", "cs3", "cs4", "cs5" };

	internal static string[] m_csQIRankingModelIDArr = new string[5] { "rm1", "rm2", "rm3", "rm4", "rm5" };

	internal static string[] QIQueryLanguageIDArr = new string[5] { "ql1", "ql2", "ql3", "ql4", "ql5" };

	internal static string[] QIHasSortArr = new string[5] { "hs1", "hs2", "hs3", "hs4", "hs5" };

	internal static char[] MultiValuePropDilimitors = new char[1] { ';' };

	internal static string m_strIconsUrlPath = "/" + WebPartPlatform.Current.SharedImagePathRelativeToSite;

	internal static bool IsUserAnonymous
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current != null && current.User != null && current.User.Identity is WindowsIdentity)
			{
				WindowsIdentity windowsIdentity = (WindowsIdentity)current.User.Identity;
				return windowsIdentity.IsAnonymous;
			}
			if (current != null && current.User != null && current.User.Identity is IClaimsIdentity)
			{
				return !current.User.Identity.IsAuthenticated;
			}
			return false;
		}
	}

	internal static bool IsUserAnonymousOrGuest
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current != null && current.User != null && current.User.Identity is WindowsIdentity)
			{
				WindowsIdentity windowsIdentity = (WindowsIdentity)current.User.Identity;
				return windowsIdentity.IsAnonymous;
			}
			if (current != null && current.User != null && current.User.Identity is IClaimsIdentity)
			{
				IIdentity identity = current.User.Identity;
				IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
				if (!((IIdentity)val).IsAuthenticated)
				{
					return true;
				}
				if (!SPKillSwitch.IsActivated(TWSTreatGuestUserAsAnonymous, "2017-10-23", "TWSTreatGuestUserAsAnonymous") && SearchAdminUtils.IsSpo() && !SearchAdminUtils.IsRegularIntranetUser(val))
				{
					return true;
				}
			}
			return false;
		}
	}

	internal static UserProfile CurrentUserProfile
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			string text = "SearchCommon::CurrentUserProfile";
			SPMonitoredScope val = new SPMonitoredScope(text);
			try
			{
				if (IsUserAnonymous)
				{
					SPContext current = SPContext.Current;
					if (current != null)
					{
						SPWeb web = current.Web;
						if (web != null && web.AllowAnonymousAccess)
						{
							ULS.SendTraceTag(1684943481u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Anonymous user with anonymous access turned on.");
							return null;
						}
					}
				}
				ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
				if (profileLoader == null)
				{
					ULS.SendTraceTag(1684943482u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ProfileLoader.GetProfileLoader() is null");
					return null;
				}
				UserProfile userProfile = profileLoader.GetUserProfile();
				if (userProfile == null)
				{
					ULS.SendTraceTag(1684943664u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "User profile is null");
				}
				return userProfile;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684943665u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Getting profile for current user failed. Exception: {0}", ex.GetType());
				return null;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	internal static bool ShouldHideColleaguesFeature => (SPPersistedObject)(object)GetUserProfileApplicationProxy(null) == (SPPersistedObject)null;

	internal static bool IsBrowserIE(HttpBrowserCapabilities brc)
	{
		return brc.Type.IndexOf("IE") >= 0;
	}

	internal static string GetItemIconUrl(Cache cache, string strContentclass, string strFileName, bool isDocument, int iPixelSize, out string strIconDescription)
	{
		try
		{
			string text = null;
			text = "Srch_";
			string text2 = "_FileExtension";
			string text3 = text + "Default" + text2;
			int num = 0;
			Hashtable cachedIconNamesHashTable = GetCachedIconNamesHashTable(cache);
			strIconDescription = WebPartPlatform.Current.GetLocResourceString(LocStringId.QueryBase_ImageIconAlternateText_Label);
			if (cachedIconNamesHashTable == null || cachedIconNamesHashTable.Count < 0)
			{
				return string.Empty;
			}
			string text4 = null;
			string text5 = null;
			if (!string.IsNullOrEmpty(strContentclass))
			{
				switch (strContentclass)
				{
				default:
					text4 = strContentclass.Replace(':', '-').Replace("#", "-") + iPixelSize + ".gif";
					break;
				case "STS_List_Contacts":
					text4 = "itcontct.png";
					break;
				case "urn:content-class:SPSPeople":
					text4 = "imnhdr.gif";
					break;
				case "urn:content-classes:SPSCategory":
					text4 = "cat.gif";
					break;
				case "urn:content-classes:SPSListing":
				case "urn:content-classes:SPSPersonListing":
				case "urn:content-classes:SPSTextListing":
				case "urn:content-classes:SPSSiteListing":
					text4 = strContentclass.Replace(':', '-').Replace("#", "-") + iPixelSize + ".gif";
					break;
				case "STS_V1_Team":
				case "STS_V2_Team":
				case "STS_Site":
				case "STS_Web":
					text4 = "siteicon_16x16.png";
					break;
				case "STS_List_Announcements":
					text4 = "itann.png";
					break;
				case "STS_ListItem_PictureLibrary":
					text4 = ImageIconImg;
					break;
				case "STS_List_DiscussionBoard":
					text4 = "itdisc.png";
					break;
				case "STS_List_DocumentLibrary":
					text4 = "itdl.png";
					break;
				case "STS_List_Events":
					text4 = "itevent.png";
					break;
				case "STS_List_Links":
					text4 = "itlink.png";
					break;
				case "STS_List_PictureLibrary":
					text4 = "itil.png";
					break;
				case "STS_List_Tasks":
					text4 = "ittask.png";
					break;
				case "STS_List_Survey":
					text4 = "itsurvey.png";
					break;
				case "STS_List_XMLForm":
					text4 = "itgen.png";
					break;
				case "urn:content-class:SPSSearchQuery":
					text4 = "searchqry.gif";
					break;
				case "urn:content-class:SPSListing:News":
					text4 = "newslisting.gif";
					break;
				}
			}
			if (text4 != null && text4.Length > 0)
			{
				if (cachedIconNamesHashTable.Contains(text4))
				{
					text3 = text + strContentclass + text2;
					strIconDescription = StringResourceManager.GetStringByStringId(text3);
					if (string.IsNullOrEmpty(strIconDescription))
					{
						if (strContentclass.IndexOf("STS_List") == 0)
						{
							text3 = text + "STS_List" + text2;
							strIconDescription = StringResourceManager.GetStringByStringId(text3);
						}
						else
						{
							text3 = text + "Default" + text2;
							strIconDescription = StringResourceManager.GetStringByStringId(text3);
						}
					}
					return m_strIconsUrlPath + text4;
				}
				if ("STS_ListItem_DocumentLibrary" != strContentclass)
				{
					if (strContentclass.IndexOf("STS_ListItem") == 0 && !isDocument)
					{
						text4 = "STS_ListItem".Replace(':', '-').Replace("#", "-") + iPixelSize + ".gif";
						text3 = text + strContentclass + text2;
						strIconDescription = StringResourceManager.GetStringByStringId(text3);
						if (strContentclass.IndexOf("STS_List_PictureLibrary") == 0)
						{
							text4 = ImageIconImg;
						}
						if (string.IsNullOrEmpty(strIconDescription))
						{
							text3 = text + "STS_ListItem" + text2;
							strIconDescription = StringResourceManager.GetStringByStringId(text3);
						}
						if (cachedIconNamesHashTable.Contains(text4))
						{
							return m_strIconsUrlPath + text4;
						}
					}
					else if (strContentclass.IndexOf("STS_List") == 0 && !isDocument)
					{
						text4 = "itgen.png";
						text3 = text + "STS_List" + text2;
						strIconDescription = StringResourceManager.GetStringByStringId(text3);
						return m_strIconsUrlPath + text4;
					}
				}
			}
			if (!string.IsNullOrEmpty(strFileName))
			{
				if (strFileName != null && (strFileName.EndsWith("/") || strFileName.EndsWith("\\")))
				{
					return m_strIconsUrlPath + m_csDefaultIconImg;
				}
				text5 = strFileName.Replace("\\", "/");
				int num2 = 0;
				int num3 = text5.Length - 1;
				if (num3 - num2 <= 1)
				{
					return m_strIconsUrlPath + m_csDefaultIconImg;
				}
				num = text5.LastIndexOf('?');
				if (num > 0)
				{
					num3 = num - 1;
				}
				if (text5[num3] == '/')
				{
					text3 = text + "Folder" + text2;
					strIconDescription = StringResourceManager.GetStringByStringId(text3);
					return m_strIconsUrlPath + FolderIconImg;
				}
				int num4 = text5.IndexOf("://", num2, num3 - num2 + 1);
				if (num4 >= 0)
				{
					num2 = num4 + 3;
					int num5 = text5.IndexOf("/", num2, num3 - num2 + 1);
					if (num5 < 0)
					{
						if (strFileName.IndexOf("http://") == 0 || strFileName.IndexOf("http:s//") == 0)
						{
							text3 = text + "WebPage" + text2;
							strIconDescription = StringResourceManager.GetStringByStringId(text3);
							return m_strIconsUrlPath + HtmlIconImg;
						}
						return m_strIconsUrlPath + m_csDefaultIconImg;
					}
					num2 = num5;
				}
				int num6 = text5.LastIndexOf("/", num3, num3 - num2 + 1);
				if (num6 >= 0)
				{
					num2 = num6 + 1;
				}
				int num7 = text5.LastIndexOf('.', num3, num3 - num2 + 1);
				if (-1 == num7)
				{
					if (strFileName.IndexOf("http://") == 0 || strFileName.IndexOf("https://") == 0)
					{
						text3 = text + "WebPage" + text2;
						strIconDescription = StringResourceManager.GetStringByStringId(text3);
						return m_strIconsUrlPath + HtmlIconImg;
					}
					return m_strIconsUrlPath + FolderIconImg;
				}
				num2 = num7 + 1;
				int num8 = text5.LastIndexOf('#', num3, num3 - num2 + 1);
				if (num8 > 0)
				{
					num3 = num8 - 1;
				}
				text5 = text5.Substring(num2, num3 - num2 + 1);
			}
			bool flag = string.IsNullOrEmpty(text5);
			if (!flag && (string.Equals(text5, "htm", StringComparison.OrdinalIgnoreCase) || string.Equals(text5, "html", StringComparison.OrdinalIgnoreCase) || string.Equals(text5, "asp", StringComparison.OrdinalIgnoreCase) || string.Equals(text5, "aspx", StringComparison.OrdinalIgnoreCase)))
			{
				if ("STS_ListItem_DocumentLibrary" == strContentclass && num > 0)
				{
					text3 = text + "STS_ListItem" + text2;
					strIconDescription = StringResourceManager.GetStringByStringId(text3);
					return m_strIconsUrlPath + "sts_listitem16.gif";
				}
				text3 = text + "WebPage" + text2;
				strIconDescription = StringResourceManager.GetStringByStringId(text3);
				return m_strIconsUrlPath + HtmlIconImg;
			}
			if (!flag && (string.Equals(text5, "bmp", StringComparison.OrdinalIgnoreCase) || string.Equals(text5, "psd", StringComparison.OrdinalIgnoreCase) || string.Equals(text5, "gif", StringComparison.OrdinalIgnoreCase) || string.Equals(text5, "jpe", StringComparison.OrdinalIgnoreCase) || string.Equals(text5, "jpeg", StringComparison.OrdinalIgnoreCase) || string.Equals(text5, "jpg", StringComparison.OrdinalIgnoreCase) || string.Equals(text5, "png", StringComparison.OrdinalIgnoreCase) || string.Equals(text5, "tif", StringComparison.OrdinalIgnoreCase) || string.Equals(text5, "tiff", StringComparison.OrdinalIgnoreCase) || string.Equals(text5, "jfjf", StringComparison.OrdinalIgnoreCase)))
			{
				text3 = text + "Image" + text2;
				strIconDescription = StringResourceManager.GetStringByStringId(text3);
				return m_strIconsUrlPath + ImageIconImg;
			}
			if (!flag)
			{
				if (cachedIconNamesHashTable.Contains(text5))
				{
					text3 = text + text5.ToLowerInvariant() + text2;
					strIconDescription = StringResourceManager.GetStringByStringId(text3);
					return m_strIconsUrlPath + cachedIconNamesHashTable[text5];
				}
				return m_strIconsUrlPath + m_csDefaultIconImg;
			}
			text3 = text + "Folder" + text2;
			strIconDescription = StringResourceManager.GetStringByStringId(text3);
			return m_strIconsUrlPath + FolderIconImg;
		}
		catch (Exception)
		{
			strIconDescription = StringResourceManager.GetStringByStringId("Srch_Default_FileExtension");
			return m_strIconsUrlPath + m_csDefaultIconImg;
		}
	}

	public static Hashtable GetCachedIconNamesHashTable(Cache currentCache)
	{
		Hashtable cachedIconNamesHashTableInternal = GetCachedIconNamesHashTableInternal(currentCache);
		if (cachedIconNamesHashTableInternal == null)
		{
			LoadIconNamesInCache(currentCache);
		}
		return GetCachedIconNamesHashTableInternal(currentCache);
	}

	internal static Hashtable GetCachedIconNamesHashTableInternal(Cache currentCache)
	{
		if (currentCache == null)
		{
			return null;
		}
		return currentCache["SEARCHCACHE_KEY_ITEMIconsList"] as Hashtable;
	}

	public static void LoadIconNamesInCache(Cache currentCache)
	{
		Hashtable cachedIconNamesHashTableInternal = GetCachedIconNamesHashTableInternal(currentCache);
		if (cachedIconNamesHashTableInternal != null)
		{
			return;
		}
		cachedIconNamesHashTableInternal = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
		string text = HttpContext.Current.Server.MapPath(m_strIconsUrlPath);
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(text);
			FileInfo[] files = directoryInfo.GetFiles();
			foreach (FileInfo fileInfo in files)
			{
				if (!cachedIconNamesHashTableInternal.Contains(fileInfo.Name))
				{
					cachedIconNamesHashTableInternal.Add(fileInfo.Name, fileInfo.FullName);
				}
			}
			string text2 = SPUtility.GetVersionedGenericSetupPath("template\\xml", SPUtility.ContextCompatibilityLevel) + "\\docicon.xml";
			string s;
			using (StreamReader streamReader = new StreamReader(text2))
			{
				s = streamReader.ReadToEnd();
			}
			using (XmlReader xmlReader = XmlReader.Create(new StringReader(s)))
			{
				bool flag = false;
				while (xmlReader.Read())
				{
					if (xmlReader.LocalName == "ByExtension")
					{
						flag = true;
					}
					else if (xmlReader.LocalName == "Mapping")
					{
						string text3 = null;
						string text4 = null;
						if (xmlReader.MoveToAttribute("Key"))
						{
							text3 = xmlReader.Value;
						}
						if (xmlReader.MoveToAttribute("Value"))
						{
							text4 = xmlReader.Value;
						}
						if (text4 != null && text3 != null && flag)
						{
							cachedIconNamesHashTableInternal.Add(text3, text4);
						}
					}
				}
			}
			string[] filenames = new string[2] { text, text2 };
			currentCache.Insert("SEARCHCACHE_KEY_ITEMIconsList", cachedIconNamesHashTableInternal, new CacheDependency(filenames));
		}
		catch (Exception)
		{
		}
	}

	internal static SPTimeZone GetCurrentTimeZone()
	{
		if (HttpContext.Current != null)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			if (contextWeb != null)
			{
				SPUser currentUser = contextWeb.CurrentUser;
				if (currentUser != null && currentUser.RegionalSettings != null && currentUser.RegionalSettings.TimeZone != null)
				{
					return currentUser.RegionalSettings.TimeZone;
				}
				if (contextWeb.RegionalSettings != null)
				{
					return contextWeb.RegionalSettings.TimeZone;
				}
			}
		}
		return null;
	}

	internal static CultureInfo GetDisplayCulture(SPWeb spWeb, SPUser spuser)
	{
		if (spuser != null && spuser.RegionalSettings != null)
		{
			return new CultureInfo((int)spuser.RegionalSettings.LocaleId);
		}
		if (spWeb != null)
		{
			return spWeb.Locale;
		}
		return CultureInfo.CurrentCulture;
	}

	internal static string GetScopeNameByScopeID(int scopeID)
	{
		return GetScopeNameByScopeID(Guid.Empty, scopeID);
	}

	internal static string GetScopeNameByScopeID(Guid siteGuid, int scopeID)
	{
		ScopeCache current = ScopeCache.Current;
		if (current != null)
		{
			ScopeInformation scope;
			if (siteGuid == Guid.Empty)
			{
				if (current.TryGetSharedScope(scopeID, out scope) && scope != null)
				{
					return scope.Name;
				}
			}
			else if (current.TryGetScope(siteGuid, scopeID, out scope) && scope != null)
			{
				return scope.Name;
			}
		}
		return string.Empty;
	}

	internal static UserProfileApplicationProxy GetUserProfileApplicationProxy(UserProfile up)
	{
		try
		{
			UserProfileApplicationProxy userProfileApplicationProxy = null;
			if (up != null)
			{
				UserProfileManager userProfileManager = up.UserProfileManager;
				if (userProfileManager != null)
				{
					ULS.SendTraceTag(1719154791u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Fetching UserProfileApplicationProxy from UserProfile object passed in...");
					userProfileApplicationProxy = userProfileManager.UserProfileApplicationProxy;
				}
			}
			if ((SPPersistedObject)(object)userProfileApplicationProxy == (SPPersistedObject)null && SPServiceContext.Current != (SPServiceContext)null)
			{
				ULS.SendTraceTag(1719154792u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Fetching UserProfileApplicationProxy from current service context...");
				userProfileApplicationProxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
			}
			if ((SPPersistedObject)(object)userProfileApplicationProxy != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1719154793u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Found UserProfileApplicationProxy.");
			}
			return userProfileApplicationProxy;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1719154794u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Error fetching UserProfileApplicationProxy: {0}", ex);
			return null;
		}
	}

	internal static void AppendHitsToXmlDocument(XmlDocument xmlDoc, XmlElement xmlResults, ResultTable result, bool addImageIcon, ResultTableCollection resultCollection, CultureInfo siteCulture, string strImageIconUrl, DateTime dtLastNotificationTime, bool bAlerts, Page thisPage)
	{
		AppendHitsToXmlDocument(xmlDoc, xmlResults, result, addImageIcon, resultCollection, siteCulture, strImageIconUrl, dtLastNotificationTime, bAlerts, thisPage, isRssQuery: false);
	}

	internal static void AppendHitsToXmlDocument(XmlDocument xmlDoc, XmlElement xmlResults, ResultTable result, bool addImageIcon, ResultTableCollection resultCollection, CultureInfo siteCulture, string strImageIconUrl, DateTime dtLastNotificationTime, bool bAlerts, Page thisPage, bool isRssQuery)
	{
		int num = 0;
		int num2 = 0;
		XmlElement xmlElement = null;
		XmlElement xmlElement2 = null;
		if (bAlerts)
		{
			xmlElement = xmlDoc.CreateElement("NewResults");
			xmlElement2 = xmlDoc.CreateElement("ChangedResults");
		}
		if (result == null)
		{
			return;
		}
		int num3 = 0;
		while (result.Read())
		{
			num3++;
			XmlElement xmlElement3 = xmlDoc.CreateElement("Result");
			XmlElement xmlElement4 = xmlDoc.CreateElement("id");
			xmlElement4.InnerText = Convert.ToString(num3);
			xmlElement3.AppendChild(xmlElement4);
			string strFileName = string.Empty;
			string strContentclass = string.Empty;
			bool isDocument = false;
			string text = null;
			string text2 = null;
			XmlElement xmlElement5 = null;
			for (int i = 0; i < result.FieldCount; i++)
			{
				string text3 = result.GetName(i).ToLower();
				if (text3 == "path")
				{
					text3 = "url";
				}
				if (bAlerts && text3 == "discoveredtime")
				{
					continue;
				}
				XmlElement xmlElement6 = xmlDoc.CreateElement(text3);
				string text4 = string.Empty;
				Type fieldType = result.GetFieldType(i);
				if (!result.IsDBNull(i))
				{
					if (fieldType == typeof(DateTime))
					{
						DateTime dateTimeUtc = result.GetDateTimeUtc(i);
						if (dateTimeUtc != DateTime.MinValue)
						{
							if (isRssQuery)
							{
								text4 = dateTimeUtc.ToString("r", DateTimeFormatInfo.InvariantInfo);
							}
							else if (HttpContext.Current != null)
							{
								SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
								text4 = SPUtility.FormatDate(contextWeb, dateTimeUtc, (SPDateFormat)1);
							}
							else
							{
								text4 = result.GetDateTime(i).ToString("d", siteCulture);
							}
						}
					}
					else if (fieldType == typeof(long))
					{
						text4 = result.GetInt64(i).ToString(siteCulture);
					}
					else if (fieldType == typeof(double))
					{
						text4 = result.GetDouble(i).ToString(siteCulture);
					}
					else if (fieldType == typeof(string))
					{
						text4 = Microsoft.SharePoint.Portal.WebControls.SearchCommon.MakeValidXml(result.GetString(i));
					}
					else if (fieldType == typeof(bool))
					{
						text4 = result.GetBoolean(i).ToString(siteCulture);
					}
					else if (fieldType == typeof(string[]))
					{
						string[] value = (string[])result.GetValue(i);
						text4 = Microsoft.SharePoint.Portal.WebControls.SearchCommon.MakeValidXml(string.Join(";", value));
					}
					else
					{
						object value2 = result.GetValue(i);
						text4 = Convert.ToString(value2, siteCulture);
					}
				}
				switch (text3)
				{
				case "hithighlightedproperties":
				case "hithighlightedsummary":
				{
					if (resultCollection.QueryTerms.Length > 10)
					{
						for (int k = 10; k < resultCollection.QueryTerms.Length; k++)
						{
							text4 = text4.Replace("<c" + k + ">", "<c9>");
							text4 = text4.Replace("</c" + k + ">", "</c9>");
						}
					}
					XmlDocumentFragment xmlDocumentFragment = xmlDoc.CreateDocumentFragment();
					xmlDocumentFragment.InnerXml = text4;
					xmlElement6.AppendChild(xmlDocumentFragment);
					break;
				}
				case "popularsocialtags":
				{
					if (string.IsNullOrEmpty(text4))
					{
						break;
					}
					string[] separator = new string[1] { ";#" };
					int num4 = 0;
					string[] array = text4.Split(separator, StringSplitOptions.RemoveEmptyEntries);
					string[] array2 = array;
					foreach (string text5 in array2)
					{
						if (string.IsNullOrEmpty(text5))
						{
							continue;
						}
						int num5 = 0;
						num5 = text5.LastIndexOf('|');
						if (num5 > 0)
						{
							string name = "popularsocialtag" + num4;
							XmlElement xmlElement7 = xmlDoc.CreateElement(name);
							try
							{
								string innerText = text5.Substring(num5 + 1);
								xmlElement7.InnerText = innerText;
								xmlElement3.AppendChild(xmlElement7);
								num4++;
							}
							catch (ArgumentOutOfRangeException)
							{
							}
						}
					}
					break;
				}
				default:
					xmlElement6.InnerText = text4;
					break;
				}
				xmlElement3.AppendChild(xmlElement6);
				if (string.Equals("url", text3, StringComparison.OrdinalIgnoreCase))
				{
					XmlElement xmlElement8 = xmlDoc.CreateElement("urlEncoded");
					xmlElement8.InnerText = SPHttpUtility.UrlKeyValueEncode(text4);
					xmlElement3.AppendChild(xmlElement8);
					strFileName = result.GetString(i);
					xmlElement5 = xmlElement6;
					xmlElement5.InnerText = xmlElement5.InnerText.Trim();
				}
				else if (string.Equals("contentclass", text3, StringComparison.OrdinalIgnoreCase))
				{
					strContentclass = result.GetString(i);
				}
				else if (string.Equals("isdocument", text3, StringComparison.OrdinalIgnoreCase))
				{
					isDocument = result.GetBoolean(i);
				}
				else if (string.Equals("sitename", text3, StringComparison.OrdinalIgnoreCase))
				{
					text = text4.Trim();
				}
				else if (string.Equals("contenttypeid", text3, StringComparison.OrdinalIgnoreCase))
				{
					text2 = text4.Trim();
				}
			}
			if (addImageIcon && thisPage != null)
			{
				XmlElement xmlElement9 = xmlDoc.CreateElement("imageurl");
				xmlElement9.InnerText = GetItemIconUrl(thisPage.Cache, strContentclass, strFileName, isDocument, 16, out var strIconDescription);
				xmlElement9.SetAttribute("imageurldescription", strIconDescription);
				xmlElement3.AppendChild(xmlElement9);
			}
			if (bAlerts)
			{
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && xmlElement5 != null && !string.IsNullOrEmpty(xmlElement5.InnerText) && (text2.StartsWith("0x01FD4FB0210AB50249908EAA47E6BD3CFE8B", StringComparison.OrdinalIgnoreCase) || text2.StartsWith("0x01FD59A0DF25F1E14AB882D2C87D4874CF84", StringComparison.OrdinalIgnoreCase)))
				{
					xmlElement5.InnerText = text + "/newsfeed.aspx?ThreadID=" + SPHttpUtility.UrlKeyValueEncode(xmlElement5.InnerText);
				}
				if (Convert.ToDateTime(result["DiscoveredTime"]) > dtLastNotificationTime)
				{
					num++;
					xmlElement.AppendChild(xmlElement3);
				}
				else
				{
					num2++;
					xmlElement2.AppendChild(xmlElement3);
				}
			}
			else
			{
				xmlResults.AppendChild(xmlElement3);
			}
		}
		if (bAlerts)
		{
			if (num > 0)
			{
				xmlResults.AppendChild(xmlElement);
			}
			if (num2 > 0)
			{
				xmlResults.AppendChild(xmlElement2);
			}
		}
	}

	internal static RankingModel GetCurrentRankingModel(Page page, QueryId queryId)
	{
		RankingModel result = RankingModel.MainPeople;
		KeywordQueryReader instance = KeywordQueryReader.GetInstance(page, queryId);
		SearchFeaturesUtility.ConfirmNotNull(instance, "queryReader");
		string rankingModelID = instance.RankingModelID;
		if (string.Compare(rankingModelID, "0BBA4D7D-4F2C-4086-975A-8F9D2B6C6D53", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(rankingModelID, "5DF7BA10-55D6-4da1-B55F-896F7BCB486B", StringComparison.OrdinalIgnoreCase) == 0)
		{
			result = RankingModel.Name;
		}
		else if (string.Compare(rankingModelID, "C8BDD081-7379-4c71-AAC8-61B6AA6E25A6", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(rankingModelID, "02B657FE-924F-4b2b-BB91-4A12BAF9929A", StringComparison.OrdinalIgnoreCase) == 0)
		{
			result = RankingModel.Expertise;
		}
		return result;
	}

	internal static PeopleSortBy GetCurrentPeopleSortBy(Page page, QueryId queryId)
	{
		string name = "GroupBySD";
		KeywordQueryReader instance = KeywordQueryReader.GetInstance(page, queryId);
		SearchFeaturesUtility.ConfirmNotNull(instance, "queryReader");
		if (!ShouldHideColleaguesFeature)
		{
			if ("4790B250-E2AF-4E4A-8136-600739EE3163".Equals(instance.RankingModelID, StringComparison.OrdinalIgnoreCase) || "5DF7BA10-55D6-4da1-B55F-896F7BCB486B".Equals(instance.RankingModelID, StringComparison.OrdinalIgnoreCase) || "02B657FE-924F-4b2b-BB91-4A12BAF9929A".Equals(instance.RankingModelID, StringComparison.OrdinalIgnoreCase))
			{
				return PeopleSortBy.SocialDistance;
			}
			if (page.Request.QueryString[name] != null && page.Request.QueryString[name] == "1")
			{
				return PeopleSortBy.SocialDistance;
			}
		}
		if (string.Compare(instance.DefaultSort, "name", StringComparison.Ordinal) == 0)
		{
			return PeopleSortBy.Name;
		}
		return PeopleSortBy.Relevance;
	}

	internal static int GetSiteCollectionLanguage(SPSite siteCollection)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SearchCommon::GetSiteCollectionLanguage");
		try
		{
			if (HttpContext.Current == null || HttpContext.Current.Cache == null || siteCollection == null)
			{
				return -1;
			}
			string key = "SiteCollectionLanguage_" + siteCollection.ID.ToString();
			Cache cache = HttpContext.Current.Cache;
			int? num = cache[key] as int?;
			if (num.HasValue)
			{
				return num ?? (-1);
			}
			int languageFromRootWeb = -1;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				SPWeb rootWeb = siteCollection.RootWeb;
				if (rootWeb != null)
				{
					languageFromRootWeb = (int)rootWeb.Language;
				}
			});
			cache.Insert(key, languageFromRootWeb);
			return languageFromRootWeb;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static object GetCurrentSiteCollectionProperty(string key)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SearchCommon::GetCurrentSiteCollectionProperty");
		try
		{
			PortalWebSiteMapNode val2 = null;
			try
			{
				PortalSiteMapProvider webSiteMapProvider = PortalSiteMapProvider.WebSiteMapProvider;
				if (webSiteMapProvider != null)
				{
					PortalSiteMapNode tryGetRootNode = webSiteMapProvider.TryGetRootNode;
					val2 = (PortalWebSiteMapNode)(object)((tryGetRootNode is PortalWebSiteMapNode) ? tryGetRootNode : null);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1731213166u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception in SearchCommon::GetCurrentSiteCollectionProperty: {0}", ex.GetType());
			}
			if (val2 != null)
			{
				ULS.SendTraceTag(2211848u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Verbose, "GetCurrentSiteCollectionProperty::Found object cache.");
				return val2.GetProperty((object)key);
			}
			if (HttpContext.Current != null && SPContext.Current != null && SPContext.Current.Site != null)
			{
				CodeToRunElevated val3 = null;
				SPSite site = SPContext.Current.Site;
				string text = site.ID.ToString() + "_SiteSettings";
				Hashtable settings = HttpContext.Current.Cache[text] as Hashtable;
				if (settings == null)
				{
					ULS.SendTraceTag(2211849u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Verbose, "GetCurrentSiteCollectionProperty::Did not find site settings cache with cache key '{0}'", text);
					settings = new Hashtable();
					if (val3 == null)
					{
						val3 = (CodeToRunElevated)delegate
						{
							//IL_000b: Unknown result type (might be due to invalid IL or missing references)
							//IL_0011: Expected O, but got Unknown
							SPSite val4 = new SPSite(site.ID);
							try
							{
								SPWeb rootWeb = val4.RootWeb;
								if (rootWeb != null)
								{
									Hashtable allProperties = rootWeb.AllProperties;
									if (allProperties != null)
									{
										if (allProperties.ContainsKey("SRCH_SB_SET_SITE"))
										{
											settings.Add("SRCH_SB_SET_SITE", allProperties["SRCH_SB_SET_SITE"]);
										}
										if (allProperties.ContainsKey("SRCH_ENH_FTR_URL_SITE"))
										{
											settings.Add("SRCH_ENH_FTR_URL_SITE", allProperties["SRCH_ENH_FTR_URL_SITE"]);
										}
										if (allProperties.ContainsKey("SRCH_ENH_FTR_URL"))
										{
											settings.Add("SRCH_ENH_FTR_URL", allProperties["SRCH_ENH_FTR_URL"]);
										}
									}
								}
							}
							finally
							{
								((IDisposable)val4)?.Dispose();
							}
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val3);
					HttpContext.Current.Cache.Add(text, settings, null, DateTime.Now.AddMinutes(30.0), Cache.NoSlidingExpiration, CacheItemPriority.NotRemovable, null);
				}
				else
				{
					ULS.SendTraceTag(2211850u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Verbose, "GetCurrentSiteCollectionProperty::Found site settings cache with cache key '{0}'", text);
				}
				if (settings.ContainsKey(key))
				{
					return settings[key];
				}
			}
			return null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static object GetCurrentSiteProperty(string key)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SearchCommon::GetCurrentSiteProperty");
		try
		{
			PortalWebSiteMapNode val2 = null;
			try
			{
				PortalSiteMapProvider webSiteMapProvider = PortalSiteMapProvider.WebSiteMapProvider;
				if (webSiteMapProvider != null)
				{
					SiteMapNode tryGetCurrentNode = webSiteMapProvider.TryGetCurrentNode;
					val2 = (PortalWebSiteMapNode)(object)((tryGetCurrentNode is PortalWebSiteMapNode) ? tryGetCurrentNode : null);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1922393u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception in SearchCommon::GetCurrentSiteProperty: {0}", ex.GetType());
			}
			if (val2 != null)
			{
				ULS.SendTraceTag(2211851u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Verbose, "GetCurrentSiteProperty::Found object cache.");
				return val2.GetProperty((object)key);
			}
			if (HttpContext.Current != null && SPContext.Current != null && SPContext.Current.Web != null)
			{
				SPWeb web = SPContext.Current.Web;
				string text = web.ID.ToString() + "_WebSettings";
				Hashtable hashtable = HttpContext.Current.Cache[text] as Hashtable;
				if (hashtable == null)
				{
					ULS.SendTraceTag(2211852u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Verbose, "GetCurrentSiteProperty::Did not find web settings cache with cache key '{0}'", text);
					hashtable = new Hashtable();
					Hashtable allProperties = web.AllProperties;
					if (allProperties != null)
					{
						if (allProperties.ContainsKey("SRCH_SB_SET_WEB"))
						{
							hashtable.Add("SRCH_SB_SET_WEB", allProperties["SRCH_SB_SET_WEB"]);
						}
						if (allProperties.ContainsKey("SRCH_ENH_FTR_URL_WEB"))
						{
							hashtable.Add("SRCH_ENH_FTR_URL_WEB", allProperties["SRCH_ENH_FTR_URL_WEB"]);
						}
						if (allProperties.ContainsKey("Variation Group Id"))
						{
							hashtable.Add("Variation Group Id", allProperties["Variation Group Id"]);
						}
					}
					HttpContext.Current.Cache.Add(text, hashtable, null, DateTime.Now.AddMinutes(30.0), Cache.NoSlidingExpiration, CacheItemPriority.NotRemovable, null);
				}
				else
				{
					ULS.SendTraceTag(2211853u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Verbose, "GetCurrentSiteProperty::Found web settings cache with cache key '{0}'", text);
				}
				if (hashtable.ContainsKey(key))
				{
					return hashtable[key];
				}
			}
			return null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static string GetSearchDropDownDisplayGroupName(SPSite siteColection)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SearchCommon::GetSearchDropDownDisplayGroupName");
		try
		{
			int siteCollectionLanguage = GetSiteCollectionLanguage(siteColection);
			if (siteCollectionLanguage != -1)
			{
				return StringResourceManager.GetStringWithCultureInfo(LocStringId.ScopeDisplayGroup_SearchDropdown_Name, new CultureInfo(siteCollectionLanguage));
			}
			return StringResourceManager.GetString(LocStringId.ScopeDisplayGroup_SearchDropdown_Name);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static string GetSearchCenterUrl()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Expected O, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SearchCommon.GetSearchCenterUrl");
		try
		{
			string text = null;
			if (string.IsNullOrEmpty(text))
			{
				try
				{
					text = GetCurrentSiteProperty("SRCH_ENH_FTR_URL_WEB") as string;
					ULS.SendTraceTag(1922396u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Verbose, "Search center url at web level is: {0}", "<PII url>");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1922398u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Unexpected, "Fetching web properties failed: {0}", ex.GetType());
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				try
				{
					text = GetCurrentSiteCollectionProperty("SRCH_ENH_FTR_URL_SITE") as string;
					ULS.SendTraceTag(1922397u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Verbose, "Search center url at site level is: {0}", "<PII url>");
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(2169057u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Unexpected, "Fetching site properties failed: {0}", ex2.GetType());
				}
			}
			if (string.IsNullOrEmpty(text) && SPServiceContext.Current != (SPServiceContext)null && SPSiteSubscriptionIdentifier.Default != (SPSiteSubscriptionIdentifier)null && !SPSiteSubscriptionIdentifier.Default.Equals(SPServiceContext.Current.SiteSubscriptionId))
			{
				SPMonitoredScope val2 = new SPMonitoredScope("SearchCommon.GetSearchCenterUrl: tenant level");
				try
				{
					text = GetSPSiteSubscriptionSetting("SRCH_ENH_FTR_URL") as string;
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(2169058u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Unexpected, "Fetching tenant properties failed: {0}", ex3.GetType());
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				ULS.SendTraceTag(1922399u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Verbose, "Search center url at tenant level is: {0}", "<PII url>");
			}
			if (string.IsNullOrEmpty(text))
			{
				SPMonitoredScope val3 = new SPMonitoredScope("SearchCommon.GetSearchCenterUrl: service level");
				try
				{
					SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
					if ((SPPersistedObject)(object)searchServiceApplicationProxy != (SPPersistedObject)null)
					{
						SearchServiceApplicationInfo cachedSearchServiceApplicationInfo = searchServiceApplicationProxy.GetCachedSearchServiceApplicationInfo();
						if (cachedSearchServiceApplicationInfo != null)
						{
							text = cachedSearchServiceApplicationInfo.SearchCenterUrl;
						}
					}
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(1922400u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Unexpected, "Fetching app info failed: {0}", ex4.GetType());
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
				ULS.SendTraceTag(1922401u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Verbose, "Search center url at service level is: {0}", "<PII url>");
			}
			if (string.IsNullOrEmpty(text))
			{
				try
				{
					text = GetCurrentSiteCollectionProperty("SRCH_ENH_FTR_URL") as string;
					ULS.SendTraceTag(1922402u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Verbose, "Search center url at O14 site level is: {0}", "<PII url>");
				}
				catch (Exception ex5)
				{
					ULS.SendTraceTag(2169059u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Unexpected, "Fetching site properties failed: {0}", ex5.GetType());
				}
			}
			return text;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static SharedSearchBoxSettingsExtended GetSharedSearchBoxSettings()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SearchCommon.GetSharedSearchBoxSettings");
		try
		{
			try
			{
				SharedSearchBoxSettingsExtended sharedSearchBoxSettingsExtended = SharedSearchBoxSettingsExtended.Deserialize(GetCurrentSiteProperty("SRCH_SB_SET_WEB") as string);
				if (sharedSearchBoxSettingsExtended != null && !sharedSearchBoxSettingsExtended.Inherit)
				{
					ULS.SendTraceTag(1922403u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Verbose, "Found shared search box settings at the web level.");
					return sharedSearchBoxSettingsExtended;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2170880u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Unexpected, "Fetching web properties failed: {0}", ex.GetType());
			}
			try
			{
				SharedSearchBoxSettingsExtended sharedSearchBoxSettingsExtended = SharedSearchBoxSettingsExtended.Deserialize(GetCurrentSiteCollectionProperty("SRCH_SB_SET_SITE") as string);
				if (sharedSearchBoxSettingsExtended != null && !sharedSearchBoxSettingsExtended.Inherit)
				{
					ULS.SendTraceTag(1922432u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Verbose, "Found shared search box settings at the site level.");
					return sharedSearchBoxSettingsExtended;
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(2170881u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Unexpected, "Fetching site properties failed: {0}", ex2.GetType());
			}
			ULS.SendTraceTag(1922437u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Verbose, "Using default shared search box settings.");
			SharedSearchBoxSettingsExtended sharedSearchBoxSettingsExtended2 = new SharedSearchBoxSettingsExtended();
			sharedSearchBoxSettingsExtended2.FurtherSharedSearchBoxSettingsCheckNeeded = true;
			return sharedSearchBoxSettingsExtended2;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static object GetSPSiteSubscriptionSetting(string key)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SearchCommon::GetSPSiteSubscriptionSetting");
		try
		{
			if (SPServiceContext.Current != (SPServiceContext)null && SPServiceContext.Current.SiteSubscriptionId != (SPSiteSubscriptionIdentifier)null)
			{
				string text = ((object)SPServiceContext.Current.SiteSubscriptionId).ToString() + "_Settings";
				Hashtable hashtable = HttpContext.Current.Cache[text] as Hashtable;
				if (hashtable == null)
				{
					ULS.SendTraceTag(2211854u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.High, "GetSPSiteSubscriptionSetting::Did not find SPSiteSubscriptionSettings cache with key '{0}'", text);
					hashtable = new Hashtable();
					SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
					if (settings != null)
					{
						string value = null;
						settings.TryGetProperty("SRCH_ENH_FTR_URL", ref value);
						hashtable.Add("SRCH_ENH_FTR_URL", value);
						string str = null;
						if (settings.TryGetProperty("SRCH_SB_SET", ref str))
						{
							SharedSearchBoxSettings value2 = SharedSearchBoxSettings.Deserialize(str);
							hashtable.Add("SRCH_SB_SET", value2);
						}
					}
					HttpContext.Current.Cache.Add(text, hashtable, null, DateTime.Now.AddMinutes(30.0), Cache.NoSlidingExpiration, CacheItemPriority.NotRemovable, null);
				}
				else
				{
					ULS.SendTraceTag(2211855u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.High, "GetSPSiteSubscriptionSetting::Found SPSiteSubscriptionSettings cache with key '{0}'", text);
				}
				if (hashtable.ContainsKey(key))
				{
					return hashtable[key];
				}
			}
			return null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static SearchServiceApplicationInfo GetSearchServiceApplicationInfo()
	{
		SPServiceContext current = SPServiceContext.Current;
		if (current == (SPServiceContext)null)
		{
			return null;
		}
		SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(current);
		if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
		{
			return null;
		}
		return searchServiceApplicationProxy.GetCachedSearchServiceApplicationInfo();
	}

	public static string ResolveResource(string resource)
	{
		string text = resource;
		if (resource.StartsWith("$Resource", StringComparison.OrdinalIgnoreCase))
		{
			string[] array = resource.Split(',');
			string text2 = ((array != null && array.Length > 1) ? array[1] : resource);
			text = StringResourceManager.GetStringByStringId(text2.Split(';')[0]);
		}
		return text ?? resource;
	}

	public static string GetUserAdvancedLanguageSettingsUrl()
	{
		SPWeb web = SPContext.Current.Web;
		SPUserSettingsProvider userSettingsProvider = web.Site.WebApplication.UserSettingsProvider;
		string strUrl = ((userSettingsProvider == null || !userSettingsProvider.IsValid()) ? SPUtility.ConcatUrls(web.ServerRelativeUrl, SPUtility.ConcatUrls(SPUtility.ContextLayoutsFolder, "regionalsetng.aspx?type=user&Source=" + SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.ToString()))) : UserProfileGlobal.GetEditProfileUrl(SPServiceContext.Current, SPAlternateUrl.ContextUri.ToString(), "LanguageAndRegion"));
		return UrlUtility.SafeAppendQueryStringParameter(strUrl, "ShowAdvLang", "1");
	}
}
