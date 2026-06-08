using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Caching;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Search;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class SearchCommon
{
	internal struct ScopeContent
	{
		internal string Name;

		internal object[] CatalogScopes;

		internal object[] SAScopes;

		internal string CategoryScope;
	}

	internal struct SearchScopeDescriptor
	{
		internal string strScopeName;

		internal string strScopeID;

		internal bool bDefaultSelected;

		internal bool bIsDefault;

		internal bool bExcludedFromScopes;

		internal int indexOfCheckBox;

		internal ScopeContent[] rgScopeContents;
	}

	internal enum enumDateClassification
	{
		Today,
		Yesterday,
		BeforeYesterday,
		NonDate
	}

	internal const string m_csTripoliPropertyNameCmdLocale = "SQL Content Query Locale String";

	internal const string m_csTripoliPropertyNameMaxRows = "Maximum Rows";

	internal const string m_csContextSensitiveScopeValue = "$$$csScope$$$";

	internal const string m_csAdvGoBCCSScriptName = "SPSOASCCS";

	internal const string m_csHiddenAdvancedID = "SPSHASOO";

	internal const string m_csHiddenScopesID = "HSS";

	internal const string m_csWhoFiredEventHiddenCtrlName = "SPSSBWFEHC";

	internal const string m_csAdditionalScopeHiddenCtrlName = "SPSSBASHC";

	internal const string m_csContextSensitiveScopeRealNameHidden = "SPSCSSRNHC";

	internal const string m_csSpecialAdditionalScopeDropDownValue = " SPECIALSCOPE_ ";

	internal const string m_csClientTimeZoneHiddenCtrlName = "SPSSearchClientTimeZone";

	internal const string m_csSearchBoxKeyDownScriptName = "OSBKDCS";

	internal const string m_csSearchBoxEnterScriptName = "OSBEK";

	internal const string m_csScriptNameGoIcon = "SPSSearchGoIcon";

	internal const string m_csSearchClientScriptName = "SPS_SEARCH_CLIENT_SCRIPTS";

	internal const string m_csMSSPSKeywordScopeFrom = "MSSPSKeywordScopeFrom";

	internal const string m_csFromAllCatalogMacro = "%__FromAllCatalogs__%";

	internal const string m_csSiteName = "SiteName";

	internal const string m_csSearchScopes = "SearchScopes";

	internal const string m_csDefaultScopes = "DefaultScopes";

	internal const string m_csKeywordID = "SBoxId";

	internal const string m_csDropDownScopeID = "SSDDLId";

	internal const string m_csScopeIDs = "SSCheckBoxIds";

	internal const string m_csScopeIDsSelected = "SScopeIdsSelected";

	internal const string m_csPropertyIDs = "SBpropertyIds";

	internal const string m_csDateIDs = "SBdateIds";

	internal const string m_csByTypeId = "SBByType";

	internal const string m_csRelevance = "relevance";

	internal const string m_csDate = "date";

	internal const string m_csWhereAndHiddenValueID = "SBWhereANDCBV";

	internal const string m_csDefaultWhereAndHiddenID = "SBDWhereANDH";

	internal const string m_csUrlEqualSign = "=";

	internal const string m_csUrlComaSign = ",";

	internal const string m_csUrlAndSign = "&";

	internal const string m_csQISearchResultRedirect = "sr";

	internal const string m_csQISiteName = "sn";

	internal const string m_csQIKeyword = "k";

	internal const string m_csQIAppendedQuery = "a";

	internal const string m_csQIScopes = "s";

	internal const string m_csQIContextualScope = "cs";

	internal const string m_csQIRealScopeName = "rs";

	internal const string m_csQIWhereAndCondition = "w";

	internal const string m_csQIWhereAndConditionDescription = "wd";

	internal const string m_csQIAdvProperty = "pt";

	internal const string m_csQIAdvDate = "d";

	internal const string m_csQIAdvType = "tp";

	internal const string m_csQIDocumentsBy = "db";

	internal const string m_csQIWhereAndConditionOverrideScopes = "wo";

	internal const string m_csQIPageV1Folder = "pf";

	internal const string m_csQIContextSensitiveType = "ct";

	internal const string m_csQIContextualScopeUrl = "u";

	internal const string m_csQIStartAt = "start";

	internal const string m_csQIView = "v";

	internal const string m_csQIRootFolder = "RootFolder";

	internal const string m_csQICLUrl = "u";

	internal const string m_csQICLMinDate = "min";

	internal const string m_csQICLMaxDate = "max";

	internal const string m_csQICLCatalog = "cl";

	internal const string m_csQICLContentSource = "cs";

	internal const string m_csQICLStatusType = "st";

	internal const string m_csQICLStatusMessage = "sm";

	internal const string m_csQISTFilterType = "ft";

	internal const string m_csQISTAddedBestBets = "a";

	internal const string m_csGroupByListCacheKey = "SPSCACHE_KEY_GROUPBYLIST";

	internal const string m_csGroupByNoneKeyCacheKey = "SPSCACHE_KEY_GROUPBYNONE";

	internal const string m_csPropertyCacheKey = "SPSCACHE_KEY_PROPERTYARRAY";

	internal const string m_csPropertyTypeCacheKey = "SPSCACHE_KEY_PROPERTYCACHEARRAY";

	internal const string m_csSearchScopeWithCatalogsCacheKey = "SPSCACHE_KEY_SEARCHSCOPE_CATALOG";

	internal const string m_csSearchScopeWithoutCatalogsCacheKey = "SPSCACHE_KEY_SEARCHSCOPE_NOCATLOG";

	internal const string m_csDescSortBy = " DESC";

	internal const string m_csResultControlID = "SRCHRES";

	internal const string m_csSearchBoxScopesDropDownID = "SBScopesDDL";

	internal const string m_csListingRealUrlParam = "&TargetUrl=";

	internal const string m_csAdvancedDropDownTDReplace = "<TDReplace></TDReplace>";

	internal const string m_csResultListViewTypeHiddenID = "mvth";

	internal const string m_csSrhdcConsumerGroupName = "Default";

	internal const string m_csSrhdcCoreReults = "Core_Search_Results";

	internal const string m_csPriWebPart = "SRPRWP";

	internal const string m_csQSSite = "site";

	internal const string m_csQSAuthor = "author";

	internal const string m_csQSItem = "item";

	internal const string m_csEnhancedFeatureScopeKey = "SRCH_ENH_FTR_SCOPE";

	internal const string m_csEnhancedFeatureUrlKey = "SRCH_ENH_FTR_URL";

	internal const string m_csSiteDropDownModeKey = "SRCH_SITE_DROPDOWN_MODE";

	internal const string m_csSiteSearchResultPageURLKey = "SRCH_TRAGET_RESULTS_PAGE";

	internal const string m_csCookieNameTempate = "_COOKIE_";

	internal const int m_ciNoContextSensitiveScope = 0;

	internal const int m_ciCatContextSensitiveScope = 1;

	internal const int m_ciFolderContextSensitiveScope = 2;

	internal const int m_ciPersonalContextSensitiveScope = 3;

	internal const int m_ciSitesDirectoryContextSensitiveScope = 4;

	internal const string m_csSimpleListViewType = "slv";

	internal const string m_csViewBySitesViewType = "vbs";

	internal const string m_csviewByAuthorsViewType = "vba";

	internal const string m_csRecentDocsViewType = "vrd";

	internal const string m_csCategoryViewType = "vbc";

	internal const string m_csviewByRankViewType = "vbr";

	internal const string m_csSizeURI = "DAV:getcontentlength";

	internal const string m_csSTSListTemplateURI = "urn:schemas-microsoft-com:office:office#ows_ListTemplate";

	internal const string m_csSiteNameURI = "urn:schemas.microsoft.com:fulltextqueryinfo:sitename";

	internal const string m_csSTSSiteNameURI = "urn:schemas-microsoft-com:office:office#ows_SiteName";

	internal const string m_csCategoryURI = "urn:schemas-microsoft-com:publishing:Category";

	internal const string m_csCategoriesURI = "urn:schemas-microsoft-com:publishing:Categories";

	internal const string m_csIsCollectionURI = "DAV:iscollection";

	internal const string m_csPictureUrlURI = "urn:schemas.microsoft.com:fulltextqueryinfo:PictureURL";

	internal const string m_csSTSImageWidthURI = "urn:schemas-microsoft-com:office:office#ows_ImageWidth";

	internal const string m_csSTSImageHeightURI = "urn:schemas-microsoft-com:office:office#ows_ImageHeight";

	internal const int m_ciMaxThumbnailSize = 160;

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

	internal const string m_csContentClassSTSEvents = "STS_List_Events";

	internal const string m_csContentClassSTSTasks = "STS_List_Tasks";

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

	internal const string m_csURIMimeType = "DAV:getcontenttype";

	internal const string m_csURIContentclass = "DAV:contentclass";

	internal const string m_csURIIDPath = "urn:schemas-microsoft-com:sharepoint:portal:IDPath";

	internal const string m_csURIObjectID = "urn:schemas-microsoft-com:sharepoint:portal:objectid";

	internal const string m_csURIOfficeAuthor = "urn:schemas-microsoft-com:office:office#Author";

	internal const string m_csURIFTQISiteName = "urn:schemas.microsoft.com:fulltextqueryinfo:sitename";

	internal const string m_csURIFTQIDisplayTitle = "urn:schemas.microsoft.com:fulltextqueryinfo:displaytitle";

	internal const string m_csURIFTQIDescription = "urn:schemas.microsoft.com:fulltextqueryinfo:description";

	internal const string m_csURICategoryPath = "urn:schemas-microsoft-com:sharepoint:portal:area:Path";

	internal const string m_csURICategoryUrl = "urn:schemas-microsoft-com:sharepoint:portal:area:CategoryUrlNavigation";

	internal const string m_csURICategoryTitle = "urn:schemas-microsoft-com:publishing:CategoryTitle";

	internal const string m_csURIIsDocument = "urn:schemas.microsoft.com:sharepoint:portal:isdocument";

	internal const string AssociatedPortalUrlKey = "SPS:AssociatedPortal";

	internal const string AssociatedPortalUrlLastModifiedKey = "SPS:AssociatedPortalLastModified";

	internal const string SRProvisionedBehaviorKey = "SPS:SiteRegistry_Provisioned_DefaultBehavior";

	internal const string SRLinkedBehaviorKey = "SPS:SiteRegistry_Linked_DefaultBehavior";

	internal const string m_csSiteRegistryNotIndexCatalogName = "@__NotIndexThisSite__";

	internal const string m_csListItemValuePending = "%Pending";

	internal const string m_csListItemValueDefault = "$$$default$$$";

	internal const string m_csListItemValueInvalid = "%Invalid";

	internal const string m_csListItemValueNoIndex = "%NoIndex";

	internal const string m_csCatalogScopeDisplaySeperator = ":";

	internal const string m_csCatalogScopeSeperator = "__%__";

	internal const string m_csHtmlID_EmptyColumn = "EmptyColumn";

	internal const string m_csHtmlID_GroupIconColumn = "GroupIconColumn";

	internal const string m_csHtmlID_ItemIconColumn = "IconColumn";

	internal const string m_csHtmlID_ECBColumn = "ECBColumn";

	internal const string m_csDefaultIconImg = "html16.gif";

	internal const string m_csDefaultFileIconImg = "unknow16.gif";

	internal const ushort MaxKeyWordsInputWidth = 1000;

	internal const ushort MaxStringPropertyInput = 300;

	internal const ushort MaxURLPropertyInput = 1000;

	internal const ushort MaxAppendedQueryLength = 500;

	internal const ushort MaxKeyWordsInput = 200;

	internal const int MaxKeyWordsAllowed = 300;

	internal const int MaxPropertySearchInput = 100;

	internal const int MaxDateInput = 2;

	internal const int MaxPropertiesInDropDown = 100;

	internal const int m_nMaxProperty = 3;

	internal const int PropertyCachingMinutes = 10;

	internal const int SearchScopeCachingMinutes = 5;

	internal const char m_csSeptE = '=';

	internal const char m_csSeptC = ',';

	internal const char m_csSeptS = ';';

	internal const string cstrSubscriptionHiddenAnchor = "SUBSCRIPTIONANCHOR";

	internal const string cstrPinSearchHiddenAnchor = "PINSEARCHANCHOR";

	private static string[] SearchByTypeFixedPropertyUris = new string[8] { "urn:schemas.microsoft.com:fulltextqueryinfo:contents,", "urn:schemas.microsoft.com:fulltextqueryinfo:displaytitle,\r\nurn:schemas-microsoft-com:office:office#Description,\r\nurn:schemas-microsoft-com:sharepoint:portal:area:ContactName,\r\nurn:schemas-microsoft-com:sharepoint:portal:area:ContactEmail,\r\nurn:schemas-microsoft-com:sharepoint:portal:area:AppearanceDate,\r\nurn:schemas-microsoft-com:sharepoint:portal:area:ExpirationDate,\r\nDAV:href,\r\nDAV:creationdate,\r\nurn:schemas-microsoft-com:office:office#Author,\r\nDAV:getlastmodified,\r\nurn:schemas-microsoft-com:office:office#LastAuthor,", "urn:schemas.microsoft.com:fulltextqueryinfo:displaytitle,\r\nurn:schemas-microsoft-com:office:office#Description,\r\nurn:schemas-microsoft-com:sharepoint:portal:area:GroupTitle,\r\nurn:schemas-microsoft-com:sharepoint:portal:area:LargeIconUrl,\r\nDAV:href,\r\nDAV:creationdate,\r\nurn:schemas-microsoft-com:office:office#Author,\r\nDAV:getlastmodified,\r\nurn:schemas-microsoft-com:office:office#LastAuthor,", "DAV:displayname,\r\nurn:schemas.microsoft.com:fulltextqueryinfo:displaytitle,\r\nurn:schemas-microsoft-com:office:office#Description,\r\nurn:schemas-microsoft-com:office:office#ows_Keywords,\r\nDAV:href,\r\nurn:schemas-microsoft-com:office:office#ows_ImageWidth,\r\nurn:schemas-microsoft-com:office:office#ows_ImageHeight,\r\nDAV:getcontentlength,\r\nDAV:creationdate,\r\nurn:schemas-microsoft-com:office:office#Author,\r\nDAV:getlastmodified,\r\nurn:schemas-microsoft-com:office:office#LastAuthor,", "urn:schemas.microsoft.com:fulltextqueryinfo:displaytitle,\r\nDAV:href,\r\nurn:schemas-microsoft-com:office:office#ows_ListTemplate,\r\nurn:schemas-microsoft-com:office:office#Description,", "urn:schemas.microsoft.com:fulltextqueryinfo:displaytitle,\r\nDAV:href,\r\nurn:schemas-microsoft-com:office:office#ows_ListTemplate,\r\nurn:schemas-microsoft-com:office:office#Description,", "urn:schemas.microsoft.com:fulltextqueryinfo:displaytitle,\r\nDAV:href,\r\nurn:schemas-microsoft-com:office:office#ows_ListTemplate,\r\nurn:schemas-microsoft-com:office:office#Description,", "urn:schemas-microsoft-com:office:office#Author,\r\nurn:schemas-microsoft-com:office:office#Description,\r\nurn:schemas-microsoft-com:office:office#LastAuthor,\r\nDAV:getlastmodified,\r\nDAV:getcontentlength,\r\nurn:schemas.microsoft.com:fulltextqueryinfo:displaytitle,\r\nDAV:href," };

	internal static string[] m_csQIScopesArr = new string[5] { "s1", "s2", "s3", "s4", "s5" };

	internal static string[] m_csQIContextualScopeUrlArr = new string[5] { "u1", "u2", "u3", "u4", "u5" };

	internal static string[] m_csQIStartAtArr = new string[5] { "start1", "start2", "start3", "start4", "start5" };

	internal static string[] m_csQIViewArr = new string[5] { "v1", "v2", "v3", "v4", "v5" };

	internal static string[] m_csQIContextualScopeArr = new string[5] { "cs1", "cs2", "cs3", "cs4", "cs5" };

	internal static string[] m_csQIRealScopeNameArr = new string[5] { "rs1", "rs2", "rs3", "rs4", "rs5" };

	internal static char[] m_csSpecialTermDelims = new char[1] { ';' };

	internal static char[] m_csdelimsST = new char[1] { ';' };

	internal static DateTime DateTimeIgnore = new DateTime(1900, 1, 1);

	private static Hashtable m_htIconsList;

	private static string m_strItemIconsListCacheKey = "SPSCACHE_KEY_ITEMIconsList";

	internal static string m_strIconsUrlPath = "/_layouts/images/";

	internal static string m_csHtmlTransImage => "<img alt=\"\" src='" + EncodeTrustedAttributeValueUrl(ResourceFilePath.GetResourceFileUrl((ResourceFileContext)3, "trans.gif")) + "'></img>";

	internal static string m_csHtmlNotSelectedRow => "\r\n                        <tr><td class=\"ms-viewicon\">\r\n                                " + m_csHtmlTransImage + "</td>\r\n                            <td class=\"ms-viewbutton\">\r\n                            <a id=\"_ID_\" \r\n                                accesskey=\"_AK_\" \r\n                                title=\"_TITLE_\" \r\n                                href=\"_HREF_\">\r\n                            _TEXT_\r\n                        </a>\r\n                        </td>\r\n                        </tr>";

	internal static string m_csHtmlDisabledRow => "\r\n                        <tr><td class=\"ms-viewicon\">\r\n                                " + m_csHtmlTransImage + "</td>\r\n                            <td class=\"ms-viewbutton\" disabled=true><a class=\"\">\r\n                            _TEXT_\r\n                        </a>\r\n                        </td>\r\n                        </tr>";

	internal static string m_csHtmlSelectedRow => m_csHtmlNotSelectedRow.Replace("ms-viewicon", "ms-viewiconsel").Replace("ms-viewbutton", "ms-viewbuttonsel");

	internal static string m_csHtmlSelectedRowWithOrderImg => m_csHtmlSelectedRow.Replace("</a>", "</a>_SORTORDERIMG_");

	internal static string m_csHtmlActionsLink => "\r\n                        <tr><td class=\"ms-pvtbicon\">\r\n                                " + m_csHtmlTransImage + "</td>\r\n                            <td class=\"ms-pvtbbutton\">\r\n                            <a id=\"_ID_\" \r\n                                accesskey=\"_AK_\" \r\n                                title=\"_TITLE_\" \r\n                                href=\"_HREF_\">\r\n                            _TEXT_\r\n                        </a>\r\n                        </td>\r\n                        </tr>";

	internal static void PutPriorotyWebPartTypeInCache()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		string absoluteUri = SPAlternateUrl.ContextUri.AbsoluteUri;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		try
		{
			SPSite val = new SPSite(absoluteUri);
			if (val == null)
			{
				return;
			}
			SPWeb val2 = val.OpenWeb();
			if (val2 == null)
			{
				return;
			}
			SPLimitedWebPartManager limitedWebPartManager = val2.GetLimitedWebPartManager(absoluteUri, PersonalizationScope.Shared);
			SPLimitedWebPartCollection webParts = limitedWebPartManager.WebParts;
			foreach (WebPart item in (ReadOnlyCollectionBase)(object)webParts)
			{
				string text = "Microsoft.SharePoint.Portal.WebControls.";
				string text2 = "Microsoft.Office.Server.Search.WebControls.";
				string text3 = item.GetType().ToString().Trim();
				if (text2 + "SearchSummaryWebPart" == text3)
				{
					flag2 = true;
				}
				else if (text2 + "CoreResultsWebPart" == text3)
				{
					flag = true;
				}
				else if (text2 + "SearchStatsWebPart" == text3)
				{
					flag3 = true;
				}
				else if (text2 + "SearchPagingWebPart" == text3)
				{
					flag4 = true;
				}
				else if (text + "SearchRefinementsWebPart" == text3)
				{
					flag5 = true;
				}
				else if (text2 + "HighConfidenceWebPart" == text3)
				{
					flag6 = true;
				}
			}
			if (flag)
			{
				HttpContext.Current.Items.Add("SRPRWP", WebPartId.CoreResultsWebPart);
			}
			else if (flag6)
			{
				HttpContext.Current.Items.Add("SRPRWP", WebPartId.HighConfidenceWebPart);
			}
			else if (flag2)
			{
				HttpContext.Current.Items.Add("SRPRWP", WebPartId.SearchSummaryWebPart);
			}
			else if (flag3)
			{
				HttpContext.Current.Items.Add("SRPRWP", WebPartId.StatsWebPart);
			}
			else if (flag4)
			{
				HttpContext.Current.Items.Add("SRPRWP", WebPartId.StatsWebPart);
			}
			else if (flag5)
			{
				HttpContext.Current.Items.Add("SRPRWP", WebPartId.SearchRefinementWebPart);
			}
		}
		catch
		{
		}
	}

	internal static string EncodeForUICustomizableStringArray(string str)
	{
		return str.Replace("%", "%25").Replace(",", "%2c").Replace(";", "%3b");
	}

	internal static string DecodeForUICustomizableStringArray(string str)
	{
		return str.Replace("%2c", ",").Replace("%3b", ";").Replace("%25", "%");
	}

	internal static string EncodeTrustedAttributeValueUrl(string strUrl)
	{
		return HttpEncodingUtility.HtmlAttributeEncode(strUrl);
	}

	internal static string EncodeAttributeValueUrlInSearch(string strUrl, bool bCheckUri)
	{
		return SPHttpUtility.HtmlUrlAttributeEncode(strUrl);
	}

	internal static void ValidateResultListID(string str)
	{
		Match match = Regex.Match(str, "[a-zA-Z_][a-zA-Z0-9_]*", RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
		if (match.Success && match.Length == str.Length && str.Length <= 200)
		{
			return;
		}
		throw new ArgumentException(StringResourceManager.GetString(LocStringId.Exception_ResultUtils_cs0));
	}

	internal static ArrayList SplitDecodeStringToArray(string str)
	{
		string[] array = str.Split(',', ';');
		ArrayList arrayList = new ArrayList();
		string[] array2 = array;
		foreach (string text in array2)
		{
			string text2 = text.Trim();
			if (!string.IsNullOrEmpty(text2))
			{
				arrayList.Add(DecodeForUICustomizableStringArray(text2));
			}
		}
		return arrayList;
	}

	private static Hashtable SplitUrlParamString(string str, bool bUrlDecode)
	{
		string[] array = str.Split('&');
		Hashtable hashtable = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
		for (int i = 0; i < array.Length; i++)
		{
			int num = array[i].IndexOf("=");
			if (!((num > 0) & (num < array[i].Length - 1)))
			{
				continue;
			}
			string text = array[i].Substring(0, num);
			if (!string.IsNullOrEmpty(text) && !hashtable.Contains(text))
			{
				string text2 = array[i].Substring(num + 1);
				if (bUrlDecode)
				{
					hashtable.Add(text, HttpContext.Current.Server.UrlDecode(text2));
				}
				else
				{
					hashtable.Add(text, text2);
				}
			}
		}
		return hashtable;
	}

	internal static Hashtable SplitUrlParamString(string str)
	{
		return SplitUrlParamString(str, bUrlDecode: false);
	}

	internal static Hashtable SplitDecodeUrlParamString(string str)
	{
		return SplitUrlParamString(str, bUrlDecode: true);
	}

	internal static string PackArrayToString(ArrayList al)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < al.Count; i++)
		{
			stringBuilder.Append(EncodeForUICustomizableStringArray(al[i].ToString()));
			stringBuilder.Append(",");
		}
		return stringBuilder.ToString();
	}

	internal static string PackOneUrlQueryString(string parName, string parValue)
	{
		if (!string.IsNullOrEmpty(parValue))
		{
			return parName + "=" + HttpUtility.UrlEncode(parValue) + "&";
		}
		return string.Empty;
	}

	internal static string PackOneUrlQueryStringValue(string parValue)
	{
		if (!string.IsNullOrEmpty(parValue))
		{
			return HttpUtility.UrlEncode(parValue);
		}
		return string.Empty;
	}

	internal static string EncodeForHtmlStringArray(string str)
	{
		return str.Replace("%", "%25").Replace(",", "%2c").Replace(";", "%3b")
			.Replace("=", "%3d");
	}

	internal static string DecodeForHtmlStringArray(string str)
	{
		return str.Replace("%3d", "=").Replace("%2c", ",").Replace("%3b", ";")
			.Replace("%25", "%");
	}

	internal static string MakeValidXml(string xmlText)
	{
		char[] array = xmlText.ToCharArray();
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			char c = array[i];
			if (c != '\n' && c != '\r' && c != '\t' && (c < ' ' || c > '\ud7ff') && (c < '\ue000' || c > '\ufffd'))
			{
				array[i] = ' ';
			}
		}
		return new string(array);
	}

	internal static string HashString(string str)
	{
		return str.GetHashCode().ToString("X", CultureInfo.CurrentCulture);
	}

	internal static string ConvertScopeNameToUniqueID(string str)
	{
		return "S_" + (uint)str[0] + HashString(str);
	}

	internal static SearchScopeDescriptor[] GetScopeCatalogs(string strSiteName, string strSearchScopes, string strDefaultScopes, bool bNeedQPCatalogScopes, QueryUIError qe, Cache currentCache)
	{
		SearchScopeDescriptor[] array = null;
		ScopeCache current = ScopeCache.Current;
		List<ScopeInformation> list = new List<ScopeInformation>();
		foreach (ScopeInformation sharedScope in current.GetSharedScopes())
		{
			if (sharedScope.IsReady)
			{
				list.Add(sharedScope);
			}
		}
		int count = list.Count;
		if (count > 0)
		{
			array = new SearchScopeDescriptor[count];
			for (int i = 0; i < count; i++)
			{
				ScopeInformation scopeInformation = list[i];
				array[i].strScopeName = scopeInformation.Name;
				array[i].strScopeID = Convert.ToString(scopeInformation.ID, CultureInfo.InvariantCulture);
				array[i].bDefaultSelected = true;
				if (scopeInformation.ID == 1)
				{
					array[i].bIsDefault = true;
				}
				else
				{
					array[i].bIsDefault = false;
				}
			}
		}
		return array;
	}

	internal static string GetScopeDisplayName(ScopeInformation scope)
	{
		if (scope == null)
		{
			return string.Empty;
		}
		if (scope.ID == 0)
		{
			return GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.PeopleSearch_Scope);
		}
		if (scope.ID == 1)
		{
			return GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.Search_DatabaseManage_AllSites);
		}
		return scope.Name;
	}

	internal static SortedList GetProperties()
	{
		return null;
	}

	private static BitArray[] GetSearchByTypeMasks()
	{
		Cache cache = HttpContext.Current.Cache;
		BitArray[] array = (BitArray[])cache[GetPerSiteString("SPSCACHE_KEY_PROPERTYCACHEARRAY")];
		if (array == null)
		{
			SortedList properties = GetProperties();
			if (properties != null)
			{
				array = new BitArray[properties.Count];
				int num = 8;
				for (int i = 0; i < properties.Count; i++)
				{
					array[i] = new BitArray(num, defaultValue: false);
				}
				string value = "urn:schemas-microsoft-com:sharepoint:portal:profile:";
				int index = 0;
				for (int i = 0; i < properties.Count; i++)
				{
					string text = properties.GetByIndex(i).ToString().Substring(1);
					for (int j = 0; j < num; j++)
					{
						if (SearchByTypeFixedPropertyUris[j].IndexOf(text + ",") >= 0)
						{
							array[i].Set(j, value: true);
						}
					}
					if (text.IndexOf(value) == 0)
					{
						array[i].Set(index, value: true);
					}
				}
				CacheDependency dependencies = new CacheDependency(null, new string[1] { GetPerSiteString("SPSCACHE_KEY_PROPERTYARRAY") });
				cache.Insert(GetPerSiteString("SPSCACHE_KEY_PROPERTYCACHEARRAY"), array, dependencies, DateTime.Now.AddMinutes(10.0), TimeSpan.Zero);
			}
		}
		return array;
	}

	private static SortedList TrimPropertyToLimit(SortedList sl)
	{
		for (int num = sl.Count - 1; num >= 100; num--)
		{
			sl.RemoveAt(num);
		}
		return sl;
	}

	internal static SortedList GetProperties(SearchByType type)
	{
		SortedList properties = GetProperties();
		if (properties == null || SearchByType.MaxValue == type)
		{
			return properties;
		}
		BitArray[] searchByTypeMasks = GetSearchByTypeMasks();
		if (searchByTypeMasks == null)
		{
			return TrimPropertyToLimit(properties);
		}
		SortedList sortedList = new SortedList();
		int num = Math.Min(properties.Count, searchByTypeMasks.Length);
		for (int i = 0; i < num; i++)
		{
			if (searchByTypeMasks[i].Get((int)type))
			{
				string value = properties.GetByIndex(i).ToString();
				sortedList.Add(properties.GetKey(i), value);
			}
		}
		return TrimPropertyToLimit(sortedList);
	}

	private static string GetPerSiteString(string key)
	{
		return key + "_" + PortalApplication.GetContext().SiteId;
	}

	internal static string MakePartSpecificID(string strListID, string strID)
	{
		return strListID + strID;
	}

	internal static string GetLocResourceString(LocStringId lsid)
	{
		return StringResourceManager.GetString(lsid);
	}

	internal static string GetLocResourceString(Microsoft.Office.Server.Search.LocStringId lsid)
	{
		return Microsoft.Office.Server.Search.StringResourceManager.GetString(lsid);
	}

	internal static bool IsBrowserIE(HttpBrowserCapabilities brc)
	{
		if (brc.Type.IndexOf("IE") < 0 && brc.Type.IndexOf("InternetExplorer", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return brc.Type.IndexOf("Firefox", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	internal static bool IsIE5Plus(HttpBrowserCapabilities brc)
	{
		if ((brc.Type.IndexOf("IE") >= 0 || brc.Type.IndexOf("InternetExplorer", StringComparison.OrdinalIgnoreCase) >= 0) && brc.MajorVersion >= 5 && brc.Win32)
		{
			return true;
		}
		if (brc.Type.IndexOf("Firefox", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return false;
	}

	internal static bool IsIE55Plus(HttpBrowserCapabilities brc)
	{
		if ((brc.Type.IndexOf("IE") >= 0 || brc.Type.IndexOf("InternetExplorer", StringComparison.OrdinalIgnoreCase) >= 0) && brc.Win32 && (brc.MajorVersion >= 6 || (brc.MajorVersion >= 5 && brc.MinorVersion >= 0.5)))
		{
			return true;
		}
		if (brc.Type.IndexOf("Firefox", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return false;
	}

	internal static bool IsIEBelow7(HttpBrowserCapabilities brc)
	{
		if (brc.Type.IndexOf("IE") >= 0)
		{
			return brc.MajorVersion < 7;
		}
		return false;
	}

	internal static bool IsFirefox(HttpBrowserCapabilities brc)
	{
		if (brc.Type.IndexOf("Firefox", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return false;
	}

	internal static bool IsSafari(HttpBrowserCapabilities brc)
	{
		if (brc.Browser.IndexOf("Safari", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return false;
	}

	internal static bool IsChrome(HttpBrowserCapabilities brc)
	{
		if (brc.Browser.IndexOf("Chrome", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return false;
	}

	internal static bool IsBrowserNS7Plus(HttpBrowserCapabilities brc)
	{
		if (!IsBrowserIE(brc))
		{
			return BrowserInfo.NeedsExtraEncoding();
		}
		return false;
	}

	internal static bool ShouldShowAdvancedSearchControl(Page page)
	{
		if (StringSupport.StringCompareInvariantCulture(page.Request.HttpMethod, "GET", ignoreCase: false) == 0)
		{
			if (page.Request.QueryString["pt"] == null && page.Request.QueryString["d"] == null)
			{
				return page.Request.QueryString["tp"] != null;
			}
			return true;
		}
		return page.Request.Form["SPSHASOO"] == "On";
	}

	internal static string GetItemIconUrl(Cache cache, DataRow dr, string strContentclass, string strFileName, int iPixelSize, out string strIconDescription)
	{
		strIconDescription = GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.QueryBase_ImageIconAlternateText_Label);
		string locResourceString = GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.QueryBase_ImageIconAlternateTextExtensionType_Label);
		string text = null;
		string text2 = null;
		LoadIconNamesIf(cache);
		if (m_htIconsList.Count < 0)
		{
			return string.Empty;
		}
		string text3 = null;
		string text4 = null;
		if (!string.IsNullOrEmpty(strContentclass))
		{
			switch (strContentclass)
			{
			default:
				text4 = strContentclass.Replace(':', '-').Replace("#", "-") + iPixelSize + ".gif";
				text = locResourceString.Replace("%1", (strContentclass == "STS_Web") ? GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.QueryBase_SearchQuerySummaryOnlySTSWebType_Text) : GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.QueryBase_ImageIconAlternateTextDocumentType_Label));
				break;
			case "urn:content-class:SPSPeople":
				text4 = "imnhdr.gif";
				text = locResourceString.Replace("%1", GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.QueryBase_SearchQuerySummaryOnlyPersonType_Text));
				break;
			case "urn:content-classes:SPSCategory":
				text4 = "cat.gif";
				text = locResourceString.Replace("%1", GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.QueryBase_SearchQuerySummaryOnlyCategoryType_Text));
				break;
			case "urn:content-classes:SPSListing":
			case "urn:content-classes:SPSPersonListing":
			case "urn:content-classes:SPSTextListing":
			case "urn:content-classes:SPSSiteListing":
				text4 = strContentclass.Replace(':', '-').Replace("#", "-") + iPixelSize + ".gif";
				text = locResourceString.Replace("%1", GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.QueryBase_SearchQuerySummaryOnlyListingType_Text));
				break;
			case "STS_V1_Team":
			case "STS_V2_Team":
				text4 = "stspeopl.gif";
				text = locResourceString.Replace("%1", GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.QueryBase_SearchQuerySummaryOnlySTSItemsType_Text));
				break;
			case "urn:content-class:SPSSearchQuery":
				text4 = "searchqry.gif";
				text = locResourceString.Replace("%1", GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.QueryBase_SearchQuerySummaryOnlySearchQueryType_Text));
				break;
			case "urn:content-class:SPSListing:News":
				text4 = "newslisting.gif";
				text = locResourceString.Replace("%1", GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.QueryBase_SearchQuerySummaryOnlyNewsType_Text));
				break;
			}
		}
		else if (dr != null && dr.Table.Columns.Contains("DAV:iscollection"))
		{
			object obj = dr["DAV:iscollection"];
			if (obj != null && DBNull.Value != obj)
			{
				bool flag;
				if (obj is bool)
				{
					flag = (bool)obj;
				}
				else
				{
					try
					{
						flag = Convert.ToInt32(obj.ToString(), NumberFormatInfo.CurrentInfo) > 0;
					}
					catch
					{
						flag = false;
					}
				}
				if (flag)
				{
					text4 = "urn-content-classes-folder16.gif";
					text = locResourceString.Replace("%1", GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.QueryBase_ImageIconAlternateTextFolderType_Label));
				}
			}
		}
		if (text != null && text.Length > 0)
		{
			strIconDescription = text;
		}
		if (text4 != null && text4.Length > 0)
		{
			if (m_htIconsList.Contains(text4))
			{
				return m_strIconsUrlPath + text4;
			}
			if ("STS_ListItem_DocumentLibrary" != strContentclass)
			{
				if (strContentclass.IndexOf("STS_ListItem") == 0)
				{
					bool flag2 = false;
					if (dr != null && dr.Table.Columns.Contains("urn:schemas.microsoft.com:sharepoint:portal:isdocument"))
					{
						object obj3 = dr["urn:schemas.microsoft.com:sharepoint:portal:isdocument"];
						if (obj3 != null && DBNull.Value != obj3)
						{
							if (obj3 is bool)
							{
								flag2 = (bool)obj3;
							}
							else
							{
								try
								{
									flag2 = Convert.ToInt32(obj3.ToString(), CultureInfo.InvariantCulture) > 0;
								}
								catch
								{
									flag2 = false;
								}
							}
						}
					}
					if (!flag2)
					{
						text4 = "STS_ListItem".Replace(':', '-').Replace("#", "-") + iPixelSize + ".gif";
						text = locResourceString.Replace("%1", GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.QueryBase_SearchQuerySummaryOnlySTSItemsType_Text));
						if (m_htIconsList.Contains(text4))
						{
							return m_strIconsUrlPath + text4;
						}
					}
				}
				else if (strContentclass.IndexOf("STS_List") == 0)
				{
					text4 = "STS_List".Replace(':', '-').Replace("#", "-") + iPixelSize + ".gif";
					text = locResourceString.Replace("%1", GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.QueryBase_SearchQuerySummaryOnlyListingType_Text));
					if (m_htIconsList.Contains(text4))
					{
						return m_strIconsUrlPath + text4;
					}
				}
			}
		}
		bool flag3 = false;
		if (!string.IsNullOrEmpty(strFileName))
		{
			if (strFileName.Length > "file://".Length && StringSupport.StringCompareInvariantCulture(strFileName.Substring(0, "file://".Length).Replace("\\", "/"), "file://", ignoreCase: true) == 0)
			{
				flag3 = true;
			}
			if (strFileName != null && (strFileName.EndsWith("/") || strFileName.EndsWith("\\")))
			{
				if (flag3)
				{
					return m_strIconsUrlPath + "unknow16.gif";
				}
				return m_strIconsUrlPath + "html16.gif";
			}
			string text5 = strFileName.Replace("\\", "/");
			int num = 0;
			int num2 = text5.Length - 1;
			int num3 = text5.LastIndexOf('?');
			if (num3 > 0)
			{
				num2 = num3 - 1;
			}
			int num4 = text5.LastIndexOf('#', num2, num2 - num + 1);
			if (num4 > 0)
			{
				num2 = num4 - 1;
			}
			if (num2 <= num)
			{
				if (!flag3)
				{
					return m_strIconsUrlPath + "html16.gif";
				}
				return m_strIconsUrlPath + "unknow16.gif";
			}
			if (text5[num2] == '/')
			{
				return m_strIconsUrlPath + "html16.gif";
			}
			int num5 = text5.IndexOf("://", num, num2 - num + 1);
			if (num5 >= 0)
			{
				num = num5 + 3;
				int num6 = text5.IndexOf("/", num, num2 - num + 1);
				if (num6 < 0)
				{
					if (!flag3)
					{
						return m_strIconsUrlPath + "html16.gif";
					}
					return m_strIconsUrlPath + "unknow16.gif";
				}
				num = num6;
			}
			int num7 = text5.LastIndexOf("/", num2, num2 - num + 1);
			if (num7 >= 0)
			{
				num = num7 + 1;
			}
			int num8 = text5.LastIndexOf('.', num2, num2 - num + 1);
			if (-1 == num8)
			{
				if (!flag3)
				{
					return m_strIconsUrlPath + "html16.gif";
				}
				return m_strIconsUrlPath + "unknow16.gif";
			}
			num = num8 + 1;
			text5 = text5.Substring(num, num2 - num + 1);
			text3 = text5 + iPixelSize + ".gif";
			text2 = GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.QueryBase_ImageIconAlternateTextExtensionFileExt_Label).Replace("%1", text5);
		}
		if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
		{
			strIconDescription = text2;
		}
		if (text3 != null && text3.Length > 0)
		{
			if (m_htIconsList.Contains(text3))
			{
				return m_strIconsUrlPath + text3;
			}
			return m_strIconsUrlPath + "unknow16.gif";
		}
		if (flag3)
		{
			return m_strIconsUrlPath + "unknow16.gif";
		}
		return m_strIconsUrlPath + "html16.gif";
	}

	internal static string GetItemIconUrl(Cache cache, DataRow dr, string strContentclass, string strFileName, int iPixelSize)
	{
		string strIconDescription;
		return GetItemIconUrl(cache, dr, strContentclass, strFileName, iPixelSize, out strIconDescription);
	}

	protected static void LoadIconNamesIf(Cache currentCache)
	{
		m_htIconsList = (Hashtable)currentCache[m_strItemIconsListCacheKey];
		if (m_htIconsList != null)
		{
			return;
		}
		m_htIconsList = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
		string text = HttpContext.Current.Server.MapPath(m_strIconsUrlPath);
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(text);
			FileInfo[] files = directoryInfo.GetFiles();
			foreach (FileInfo fileInfo in files)
			{
				if (!m_htIconsList.Contains(fileInfo.Name))
				{
					m_htIconsList.Add(fileInfo.Name, fileInfo.FullName);
				}
			}
			currentCache.Insert(m_strItemIconsListCacheKey, m_htIconsList, new CacheDependency(text));
		}
		catch (Exception)
		{
		}
	}

	internal static string FormatIntegerObject(object nIntToFormat)
	{
		NumberFormatInfo numberFormatInfo = (NumberFormatInfo)CultureInfo.CurrentUICulture.GetFormat(typeof(NumberFormatInfo));
		numberFormatInfo.NumberDecimalDigits = 0;
		if (nIntToFormat.GetType().Equals(typeof(long)))
		{
			return ((long)nIntToFormat).ToString("N", numberFormatInfo);
		}
		if (nIntToFormat.GetType().Equals(typeof(int)))
		{
			return ((int)nIntToFormat).ToString("N", numberFormatInfo);
		}
		if (nIntToFormat.GetType().Equals(typeof(short)))
		{
			return ((short)nIntToFormat).ToString("N", numberFormatInfo);
		}
		return nIntToFormat.ToString();
	}

	internal static string FormatUTCTimeToTodayYesterday(SiteInfo si, DateTime dtUTCValue)
	{
		return FormatUTCTimeToTodayYesterday(si, dtUTCValue, string.Empty);
	}

	internal static string FormatSiteTimeToTodayYesterday(SiteInfo si, DateTime dtSiteValue)
	{
		return FormatSiteTimeToTodayYesterday(si, dtSiteValue, string.Empty);
	}

	internal static string FormatUTCTimeToTodayYesterday(SiteInfo si, DateTime dtUTCValue, string strFormat)
	{
		if (dtUTCValue.Year <= DateTimeIgnore.Year)
		{
			return string.Empty;
		}
		return FormatSiteTimeToTodayYesterday(si, ToSiteDate(si, dtUTCValue), strFormat);
	}

	internal static string FormatSiteTimeToTodayYesterday(SiteInfo si, DateTime dtSiteValue, string strFormat)
	{
		if (dtSiteValue.Year <= DateTimeIgnore.Year)
		{
			return string.Empty;
		}
		return GetSiteDateClassification(si, dtSiteValue) switch
		{
			enumDateClassification.NonDate => string.Empty, 
			enumDateClassification.Today => StringResourceManager.GetString(LocStringId.QueryBase_GroupByDateToday_Label), 
			enumDateClassification.Yesterday => StringResourceManager.GetString(LocStringId.QueryBase_GroupByDateYesterday_Label), 
			_ => GetDateString(dtSiteValue, si, strFormat), 
		};
	}

	internal static DateTime ToSiteDate(SiteInfo si, DateTime dtUTCValue)
	{
		if (si != null)
		{
			return si.ToSiteTime(dtUTCValue);
		}
		return dtUTCValue.ToLocalTime();
	}

	internal static enumDateClassification GetUTCDateClassification(SiteInfo si, DateTime dtUTCValue)
	{
		if (dtUTCValue.Year <= DateTimeIgnore.Year)
		{
			return enumDateClassification.NonDate;
		}
		return GetSiteDateClassification(si, ToSiteDate(si, dtUTCValue));
	}

	internal static enumDateClassification GetSiteDateClassification(SiteInfo si, DateTime dtSiteValue)
	{
		if (dtSiteValue.Year <= DateTimeIgnore.Year)
		{
			return enumDateClassification.NonDate;
		}
		if (si != null)
		{
			if (dtSiteValue.Date == si.SiteNow.Date)
			{
				return enumDateClassification.Today;
			}
			if (dtSiteValue.Date == si.SiteNow.AddDays(-1.0).Date)
			{
				return enumDateClassification.Yesterday;
			}
		}
		else
		{
			DateTime today = DateTime.Today;
			DateTime dateTime = today.AddDays(-1.0);
			DateTime dateTime2 = today.AddDays(1.0);
			if (dtSiteValue >= today && dtSiteValue < dateTime2)
			{
				return enumDateClassification.Today;
			}
			if (dtSiteValue >= dateTime && dtSiteValue < today)
			{
				return enumDateClassification.Yesterday;
			}
		}
		return enumDateClassification.BeforeYesterday;
	}

	internal static string GetDateString(DateTime dtSiteValue, SiteInfo si, string strFormat)
	{
		if (dtSiteValue == DateTime.MinValue)
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(strFormat))
		{
			if (si != null)
			{
				return si.FormatShortDateAndTimeFromSiteTime(dtSiteValue);
			}
			return dtSiteValue.ToShortDateString();
		}
		if (strFormat == "d")
		{
			if (si != null)
			{
				return si.FormatShortDateFromSiteTime(dtSiteValue);
			}
			return dtSiteValue.ToShortDateString();
		}
		return dtSiteValue.ToString(strFormat, DateTimeFormatInfo.CurrentInfo);
	}

	internal static string FormatUTCTimeToTodayYesterdayLong(SiteInfo si, DateTime dtUTCValue)
	{
		enumDateClassification uTCDateClassification = GetUTCDateClassification(si, dtUTCValue);
		if (uTCDateClassification == enumDateClassification.NonDate)
		{
			return string.Empty;
		}
		DateTime dateTime = ToSiteDate(si, dtUTCValue);
		DateTime dateTime2 = ToSiteDate(si, DateTime.Now);
		DateTime dateTime3 = ToSiteDate(si, DateTime.Now.AddDays(-1.0));
		string text;
		string oldValue;
		string oldValue2;
		if (si == null)
		{
			text = dateTime.ToString(CultureInfo.CurrentUICulture.DateTimeFormat);
			oldValue = dateTime2.ToShortDateString();
			oldValue2 = dateTime3.ToShortDateString();
		}
		else
		{
			text = si.FormatShortDateAndTimeFromSiteTime(dateTime);
			oldValue = si.FormatShortDateAndTimeFromSiteTime(dateTime2);
			oldValue2 = si.FormatShortDateAndTimeFromSiteTime(dateTime3);
		}
		switch (uTCDateClassification)
		{
		case enumDateClassification.Today:
			text = text.Replace(oldValue, GetLocResourceString(LocStringId.QueryBase_GroupByDateToday_Label));
			break;
		case enumDateClassification.Yesterday:
			text = text.Replace(oldValue2, GetLocResourceString(LocStringId.QueryBase_GroupByDateYesterday_Label));
			break;
		}
		return text;
	}

	internal static string FormatFileSize(long iSize)
	{
		string text = string.Empty;
		long num = iSize / 1024;
		long num2 = num / 1024;
		if (num2 > 0)
		{
			string locResourceString = GetLocResourceString(LocStringId.QueryBase_SizeMegaBytes_Label);
			if (locResourceString != null)
			{
				text += locResourceString.Replace("%1", num2.ToString(NumberFormatInfo.CurrentInfo));
			}
		}
		else if (num > 0)
		{
			string locResourceString = GetLocResourceString(LocStringId.QueryBase_SizeKiloBytes_Label);
			if (locResourceString != null)
			{
				text += locResourceString.Replace("%1", num.ToString(NumberFormatInfo.CurrentInfo));
			}
		}
		else if (iSize > 0)
		{
			string locResourceString = GetLocResourceString(LocStringId.QueryBase_SizeBytes_Label);
			text += locResourceString.Replace("%1", iSize.ToString(NumberFormatInfo.CurrentInfo));
		}
		else
		{
			text = string.Empty;
		}
		return text;
	}

	internal static string TrimOneBoundaryQuote(string strInput)
	{
		if (string.IsNullOrEmpty(strInput))
		{
			return string.Empty;
		}
		if (strInput.StartsWith("\"") && strInput.EndsWith("\"") && strInput.Length > 2)
		{
			strInput = strInput.Substring(1, strInput.Length - 2);
		}
		return strInput;
	}

	internal static string TrimAndChopStringBySize(string strLongString, int iMaxSize)
	{
		if (strLongString == null)
		{
			return string.Empty;
		}
		string text = strLongString.Trim();
		int length = text.Length;
		if (iMaxSize < length)
		{
			if (iMaxSize > 3)
			{
				return text.Substring(0, iMaxSize - 3) + "...";
			}
			return text.Substring(0, iMaxSize);
		}
		return text;
	}

	internal static string AbsoluteRankQueryClause(string query)
	{
		return " (" + query + " RANK BY COERCION(absolute, 1000))";
	}

	internal static string GetCookie(Page page, string key)
	{
		return page.Request.Cookies[key]?.Value;
	}

	internal static object GetDataRowPropertyValue(DataRow dr, string strUri)
	{
		if (dr == null)
		{
			return null;
		}
		object obj = null;
		DataColumnCollection columns = dr.Table.Columns;
		if (columns.Contains(strUri))
		{
			obj = dr[strUri];
		}
		if (obj == null || DBNull.Value == obj)
		{
			return null;
		}
		return obj;
	}

	internal static bool ViewStateBindForDropDownList(DropDownList ddl, Page page)
	{
		if (ddl != null && page.Request.Form[ddl.UniqueID] != null)
		{
			string text = page.Request.Form[ddl.UniqueID];
			for (int i = 0; i < ddl.Items.Count; i++)
			{
				if (text == ddl.Items[i].Value)
				{
					ddl.SelectedIndex = i;
					return true;
				}
			}
		}
		return false;
	}

	internal static string FormatCategoryPath(string strCatPath)
	{
		if (strCatPath == null || strCatPath.Length <= 0)
		{
			return "";
		}
		return strCatPath.Substring(1).Replace(":", " " + StringResourceManager.GetString(LocStringId.MultiPage_BreadcrumbSeparatorText) + " ");
	}

	internal static ToolBarDropDownList CreateToolBarDropDownListForSiteRegistry(SortedList slCatalogScopes, string strSelectedValue)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ToolBarDropDownList val = new ToolBarDropDownList();
		ListItem listItem = new ListItem(GetLocResourceString(LocStringId.SiteRegistry_Default_Text), "$$$default$$$");
		listItem.Selected = strSelectedValue == "$$$default$$$";
		((ListControl)(object)val).Items.Add(listItem);
		listItem = new ListItem(GetLocResourceString(LocStringId.SiteRegistry_Pending_Text), "%Pending");
		listItem.Selected = strSelectedValue == "%Pending";
		((ListControl)(object)val).Items.Add(listItem);
		listItem = new ListItem(GetLocResourceString(LocStringId.SiteRegistry_NoIndex_Text), "%NoIndex");
		listItem.Selected = strSelectedValue == "%NoIndex";
		((ListControl)(object)val).Items.Add(listItem);
		if (slCatalogScopes == null)
		{
			return val;
		}
		for (int i = 0; i < slCatalogScopes.Count; i++)
		{
			string text = slCatalogScopes.GetKey(i).ToString();
			ArrayList arrayList = (ArrayList)slCatalogScopes.GetByIndex(i);
			for (int j = 0; j < arrayList.Count; j++)
			{
				string text2 = arrayList[j].ToString();
				string text3 = text + "__%__" + text2;
				string text4 = GetLocResourceString(LocStringId.SiteRegistry_IndexAt_Text).Replace("%1", text2).Replace("%2", text);
				listItem = new ListItem(text4, text3);
				listItem.Selected = strSelectedValue == text3;
				((ListControl)(object)val).Items.Add(listItem);
			}
		}
		return val;
	}

	internal static string TranslateSRSettings(string strSettings)
	{
		if (string.IsNullOrEmpty(strSettings) || "$$$default$$$" == strSettings)
		{
			return GetLocResourceString(LocStringId.SiteRegistryStats_DefaultAction_Text);
		}
		if ("%Pending" == strSettings)
		{
			return GetLocResourceString(LocStringId.SiteRegistry_Pending_Text);
		}
		if ("%NoIndex" == strSettings)
		{
			return GetLocResourceString(LocStringId.SiteRegistry_NoIndex_Text);
		}
		int num = strSettings.IndexOf("__%__");
		if (num < 0)
		{
			return GetLocResourceString(LocStringId.SiteRegistryStats_InvalidSetting_Text);
		}
		string newValue = strSettings.Substring(0, num);
		string newValue2 = strSettings.Substring(num + "__%__".Length);
		return GetLocResourceString(LocStringId.SiteRegistry_IndexAt_Text).Replace("%1", newValue2).Replace("%2", newValue);
	}

	internal static bool IsContentClassListing(string strContentClass)
	{
		if (!("urn:content-classes:SPSListing" == strContentClass) && !("urn:content-class:SPSListing:News" == strContentClass) && !("urn:content-classes:SPSPersonListing" == strContentClass) && !("urn:content-classes:SPSTextListing" == strContentClass))
		{
			return "urn:content-classes:SPSSiteListing" == strContentClass;
		}
		return true;
	}

	internal static string EncodeForFileNameEtc(string strHref)
	{
		if (strHref == null)
		{
			return string.Empty;
		}
		if (strHref.IndexOf("http://") != 0 && strHref.IndexOf("https://") != 0)
		{
			return strHref.Replace("%", "%25").Replace("+", "%2B");
		}
		return strHref;
	}

	internal static SearchByType TranslateToSearchByType(string strType)
	{
		try
		{
			return (SearchByType)Enum.Parse(typeof(SearchByType), strType, ignoreCase: true);
		}
		catch
		{
			return SearchByType.MaxValue;
		}
	}

	internal static bool IsLayoutsRequest()
	{
		bool flag = false;
		string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
		return absolutePath.ToLower(CultureInfo.CurrentUICulture).IndexOf("/_layouts/") >= 0;
	}
}
