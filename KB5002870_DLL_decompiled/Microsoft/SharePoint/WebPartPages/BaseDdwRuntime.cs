using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal abstract class BaseDdwRuntime
{
	private static class RatingsDataManager
	{
		private const string ImageStripUrl_Name = "Ratings_ImageStripUrl";

		private const string ImageStripRtlUrl_Name = "Ratings_ImageStripRtlUrl";

		private const string NewRatingIconUrl_Name = "Ratings_NewRatingIconUrl";

		private const string EmptyIconUrl_Name = "Ratings_EmptyIconUrl";

		private const string FeatureActivated_Name = "Ratings_FeatureActivated";

		private const string ImageStripUrl_Value = "Ratings.png";

		private const string ImageStripRtlUrl_Value = "Ratingsrtl.png";

		private const string NewRatingIconUrl_Value = "RatingsNew.png";

		private const string EmptyIconUrl_Value = "RatingsEmpty.png";

		private const string FeatureActivated_False_Value = "false";

		private const string rwIdKeyPrefix = "rwid_";

		private const string fragKeyPrefix = "frag_";

		private static Dictionary<string, string> cache = new Dictionary<string, string>();

		private static readonly Guid averageRatingFieldId = new Guid("5a14d1ab-1513-48c7-97b3-657a5ba6c742");

		public static XPathNodeIterator GetRatingsData(string itemId, BaseXsltDataWebPart wp)
		{
			string ratingsDataXmlString = GetRatingsDataXmlString(itemId, wp);
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(ratingsDataXmlString));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			XPathDocument xPathDocument = new XPathDocument(xmlTextReader);
			return xPathDocument.CreateNavigator().Select("/*");
		}

		private static string GetRatingsDataXmlString(string itemId, BaseXsltDataWebPart wp)
		{
			string siteID = GetSiteID();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<RatingsData>");
			if (itemId != "-1")
			{
				stringBuilder.Append(BuildFragmentForRatingsControlObject(itemId, siteID, wp));
			}
			else
			{
				stringBuilder.Append(GetFragmentForRatingsCommonDataObject(siteID));
			}
			stringBuilder.Append("</RatingsData>");
			return stringBuilder.ToString();
		}

		private static string GetFragmentForRatingsCommonDataObject(string siteId)
		{
			if (string.IsNullOrEmpty(siteId))
			{
				return null;
			}
			string fragKey = GetFragKey(siteId);
			if (!cache.ContainsKey(fragKey))
			{
				cache[fragKey] = BuildFragmentForRatingsCommonDataObject(siteId);
			}
			string text = cache[fragKey];
			return text + BuildIsUserAnonymousFragment();
		}

		private static string BuildFragmentForRatingsCommonDataObject(string siteId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<SessionID>");
			stringBuilder.Append(GetSessionID());
			stringBuilder.Append("</SessionID>");
			stringBuilder.Append("<WebID>");
			stringBuilder.Append(GetWebID());
			stringBuilder.Append("</WebID>");
			stringBuilder.Append("<SiteID>");
			stringBuilder.Append(GetSiteID());
			stringBuilder.Append("</SiteID>");
			stringBuilder.Append("<NewRatingIconUrl_EcmaScriptEncoded>");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(GetRootWebProperty("Ratings_NewRatingIconUrl", siteId)));
			stringBuilder.Append("</NewRatingIconUrl_EcmaScriptEncoded>");
			stringBuilder.Append("<EmptyRatingIconUrl_EcmaScriptEncoded>");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(GetRootWebProperty("Ratings_EmptyIconUrl", siteId)));
			stringBuilder.Append("</EmptyRatingIconUrl_EcmaScriptEncoded>");
			stringBuilder.Append("<CurrentBuildVersion>");
			stringBuilder.Append(Microsoft.SharePoint.Upgrade.SPUtility.CurrentBuildVersion.ToString());
			stringBuilder.Append("</CurrentBuildVersion>");
			stringBuilder.Append(BuildFeatureActivatedFragment(siteId));
			return stringBuilder.ToString();
		}

		private static string BuildFragmentForRatingsControlObject(string itemId, string siteId, BaseXsltDataWebPart wp)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<RatingImageStripUrl>");
			if (!Thread.CurrentThread.CurrentUICulture.TextInfo.IsRightToLeft)
			{
				stringBuilder.Append(GetRootWebProperty("Ratings_ImageStripUrl", siteId));
			}
			else
			{
				stringBuilder.Append(GetRootWebProperty("Ratings_ImageStripRtlUrl", siteId));
			}
			stringBuilder.Append("</RatingImageStripUrl>");
			stringBuilder.Append(BuildFeatureActivatedFragment(siteId));
			stringBuilder.Append(BuildIsUserAnonymousFragment());
			int id = Convert.ToInt32(itemId, 10);
			if (wp is XsltListViewWebPart { _dataNavigator: SPListNavigator dataNavigator })
			{
				SPListItem itemById = dataNavigator.ListItems.GetItemById(id);
				if (itemById != null)
				{
					SPContentType contentType = itemById.ContentType;
					if (contentType != null)
					{
						if (ContainsFieldById(averageRatingFieldId, contentType.Fields))
						{
							stringBuilder.Append("<ItemContentTypeContainsField>true</ItemContentTypeContainsField>");
						}
						else
						{
							stringBuilder.Append("<ItemContentTypeContainsField>false</ItemContentTypeContainsField>");
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		private static string BuildFeatureActivatedFragment(string siteId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<FeatureActivated>");
			stringBuilder.Append(GetRootWebProperty("Ratings_FeatureActivated", siteId));
			stringBuilder.Append("</FeatureActivated>");
			return stringBuilder.ToString();
		}

		private static string BuildIsUserAnonymousFragment()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<IsUserAnonymous>");
			if (SPContext.Current.Web.CurrentUser == null)
			{
				stringBuilder.Append("true");
			}
			else
			{
				stringBuilder.Append("false");
			}
			stringBuilder.Append("</IsUserAnonymous>");
			return stringBuilder.ToString();
		}

		private static bool ContainsFieldById(Guid id, SPFieldCollection fieldColl)
		{
			if (GetFieldById(id, fieldColl) == null)
			{
				return false;
			}
			return true;
		}

		private static SPField GetFieldById(Guid id, SPFieldCollection fieldColl)
		{
			if (fieldColl != null)
			{
				foreach (SPField item in fieldColl)
				{
					if (item.Id == id)
					{
						return item;
					}
				}
			}
			return null;
		}

		private static string GetRootWebProperty(string propertyName, string siteId)
		{
			string key = EnsureProperitesCached(siteId);
			cache.TryGetValue(key, out var value);
			string key2 = value + "_" + propertyName;
			cache.TryGetValue(key2, out var value2);
			if (string.IsNullOrEmpty(value2))
			{
				return GetRootWebPropertyFallback(propertyName);
			}
			return value2;
		}

		private static string EnsureProperitesCached(string siteId)
		{
			string rootWebKey = GetRootWebKey(siteId);
			if (!cache.ContainsKey(rootWebKey))
			{
				CacheRatingsProperties(rootWebKey);
			}
			return rootWebKey;
		}

		private static void CacheRatingsProperties(string rootWebIdKey)
		{
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				SPWeb rootWeb;
				SPPropertyBag rootWebProperties;
				try
				{
					rootWeb = SPContext.Current.Site.RootWeb;
					rootWebProperties = rootWeb.Properties;
				}
				catch (UnauthorizedAccessException)
				{
					rootWeb = null;
					rootWebProperties = null;
					try
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							using SPSite sPSite = new SPSite(SPContext.Current.Site.ID);
							rootWeb = sPSite.RootWeb;
							rootWebProperties = rootWeb.Properties;
						});
					}
					catch (Exception)
					{
						rootWeb = null;
						rootWebProperties = null;
					}
				}
				if (rootWeb != null && rootWebProperties != null)
				{
					string text = rootWeb.ID.ToString();
					string value = rootWebProperties["Ratings_ImageStripUrl"];
					string value2 = rootWebProperties["Ratings_ImageStripRtlUrl"];
					string value3 = rootWebProperties["Ratings_NewRatingIconUrl"];
					string value4 = rootWebProperties["Ratings_EmptyIconUrl"];
					string value5 = rootWebProperties["Ratings_FeatureActivated"];
					cache[rootWebIdKey] = text;
					cache[text + "_Ratings_ImageStripUrl"] = value;
					cache[text + "_Ratings_ImageStripRtlUrl"] = value2;
					cache[text + "_Ratings_NewRatingIconUrl"] = value3;
					cache[text + "_Ratings_EmptyIconUrl"] = value4;
					cache[text + "_Ratings_FeatureActivated"] = value5;
				}
			}
		}

		private static string GetRootWebPropertyFallback(string propertyName)
		{
			ULS.SendTraceTag(1718843696u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "RatingsDataManager: Unable to access root web properties; using default values for ratings properties", null);
			string text = "/" + Microsoft.SharePoint.Utilities.SPUtility.ContextLayoutsFolder + "/images/";
			return propertyName switch
			{
				"Ratings_ImageStripUrl" => text + "Ratings.png", 
				"Ratings_ImageStripRtlUrl" => text + "Ratingsrtl.png", 
				"Ratings_NewRatingIconUrl" => text + "RatingsNew.png", 
				"Ratings_EmptyIconUrl" => text + "RatingsEmpty.png", 
				"Ratings_FeatureActivated" => "false", 
				_ => string.Empty, 
			};
		}

		private static string GetFragKey(string siteId)
		{
			return "frag_" + siteId;
		}

		private static string GetRootWebKey(string siteId)
		{
			return "rwid_" + siteId;
		}

		private static string GetSessionID()
		{
			if (HttpContext.Current != null && HttpContext.Current.Session != null)
			{
				return HttpContext.Current.Session.SessionID;
			}
			return string.Empty;
		}

		private static string GetWebID()
		{
			if (SPContext.Current != null && SPContext.Current.Web != null)
			{
				return SPContext.Current.Web.ID.ToString();
			}
			return string.Empty;
		}

		private static string GetSiteID()
		{
			if (SPContext.Current != null && SPContext.Current.Site != null)
			{
				return SPContext.Current.Site.ID.ToString();
			}
			return string.Empty;
		}
	}

	public const string FormatDateTimeStr = "yyyy-MM-ddTHH:mm:ssZ";

	public const long FORMATDATE_SHOWDATE = 1L;

	public const long FORMATDATE_LONGDATE = 2L;

	public const long FORMATDATE_SHOWTIME = 4L;

	public const long FORMATDATE_LONGTIME = 8L;

	private const string filter = "Filter";

	internal const string view = "View";

	private const string formFieldDecoration = "urn:schemas-microsoft-com:office:office#";

	private const string sortField = "SortField";

	private const string sortDir = "SortDir";

	private const string listParameter = "ListParam";

	private const string searchString = "SearchString";

	private const string rootFolder = "RootFolder";

	private const string wpq = "WPQ";

	private const string freeForm = "FreeForm";

	private static readonly int groupSize = 7;

	private string[] nameStrings = new string[groupSize];

	private bool[] nameIsNulls = new bool[groupSize];

	internal BaseXsltDataWebPart wp;

	private static readonly string threadStampFormat = "yyyyMMddHHmmss";

	private static readonly string prevGif = "images/prev.gif";

	private static readonly string nextGif = "images/next.gif";

	private static readonly string sortGif = "images/sort.gif";

	private static readonly string descending = "Desc";

	private static readonly string ascending = "Asc";

	private static readonly string rSortGif = "images/rsort.gif";

	private static readonly string filterGif = "images/filter.gif";

	private static readonly string blankGif = "images/blank.gif";

	private uint internalCounter;

	private int nameChangedCounter;

	private bool rangeExceeded;

	internal static Hashtable cultureInfoTable = new Hashtable();

	private static string[] _defaultUrl;

	private string _mapStr;

	private static NameValueCollection[] _progIDMap;

	private static NameValueCollection[] _extensionMap;

	private static NameValueCollection[] _progIDCtrlMap;

	private static NameValueCollection[] _extensionCtrlMap;

	private static NameValueCollection[] _progIDTextMap;

	private static NameValueCollection[] _extensionTextMap;

	private static NameValueCollection[] _extensionAppMap;

	private static NameValueCollection[] _progIdAppMap;

	private NameValueCollection vars = new NameValueCollection();

	private bool _recordFirstGenConnect;

	private int? currentIndex;

	public static string ThreadStampFormat => threadStampFormat;

	public string GetGuid => default(Guid).ToString("D", CultureInfo.InvariantCulture);

	public string BlankGif => blankGif;

	public string FilterGif => filterGif;

	public string Ascending => ascending;

	public string Descending => descending;

	public string RSortGif => rSortGif;

	public string SortGif => sortGif;

	internal uint InternalCounter
	{
		get
		{
			return internalCounter;
		}
		set
		{
			internalCounter = value;
		}
	}

	internal int NameChangedCounter
	{
		get
		{
			return nameChangedCounter;
		}
		set
		{
			nameChangedCounter = value;
		}
	}

	internal bool RangeExceeded
	{
		get
		{
			return rangeExceeded;
		}
		set
		{
			rangeExceeded = value;
		}
	}

	public string Filter => "Filter";

	public string View => "View";

	public string FormFieldDecoration => "urn:schemas-microsoft-com:office:office#";

	public string SortField => "SortField";

	public string SortDir => "SortDir";

	public string ListParameter => "ListParam";

	public string SearchString => "SearchString";

	public string RootFolder => "RootFolder";

	public string WPQ => "WPQ";

	public string FreeForm => "FreeForm";

	public string DefaultUrl
	{
		get
		{
			int currentCompatibilityLevelIndex = CurrentCompatibilityLevelIndex;
			if (_defaultUrl[currentCompatibilityLevelIndex] == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (_defaultUrl[currentCompatibilityLevelIndex] == null)
					{
						InitializeMapIcon();
					}
				}
			}
			return _defaultUrl[currentCompatibilityLevelIndex];
		}
	}

	public string MapString
	{
		get
		{
			if (_mapStr == null)
			{
				try
				{
					using StreamReader streamReader = new StreamReader((wp == null) ? (Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("template\\xml", 15) + BaseXsltDataWebPart.mapToIconUrl) : wp.StrMapPath);
					_mapStr = streamReader.ReadToEnd();
				}
				catch (Exception)
				{
				}
			}
			return _mapStr;
		}
		set
		{
			_mapStr = value;
		}
	}

	public NameValueCollection ProgIDMap
	{
		get
		{
			int currentCompatibilityLevelIndex = CurrentCompatibilityLevelIndex;
			if (_progIDMap[currentCompatibilityLevelIndex] == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (_progIDMap[currentCompatibilityLevelIndex] == null)
					{
						InitializeMapIcon();
					}
				}
			}
			return _progIDMap[currentCompatibilityLevelIndex];
		}
	}

	public NameValueCollection HtmlProgMap => Microsoft.SharePoint.Utilities.SPUtility.HtmlProgMap;

	public NameValueCollection HandleUrlMap => Microsoft.SharePoint.Utilities.SPUtility.HandleUrlMap;

	public NameValueCollection ExtensionMap
	{
		get
		{
			int currentCompatibilityLevelIndex = CurrentCompatibilityLevelIndex;
			if (_extensionMap[currentCompatibilityLevelIndex] == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (_extensionMap[currentCompatibilityLevelIndex] == null)
					{
						InitializeMapIcon();
					}
				}
			}
			return _extensionMap[currentCompatibilityLevelIndex];
		}
	}

	public NameValueCollection ProgIDCtrlMap
	{
		get
		{
			int currentCompatibilityLevelIndex = CurrentCompatibilityLevelIndex;
			if (_progIDCtrlMap[currentCompatibilityLevelIndex] == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (_progIDCtrlMap[currentCompatibilityLevelIndex] == null)
					{
						InitializeMapIcon();
					}
				}
			}
			return _progIDCtrlMap[currentCompatibilityLevelIndex];
		}
	}

	public NameValueCollection ExtensionCtrlMap
	{
		get
		{
			int currentCompatibilityLevelIndex = CurrentCompatibilityLevelIndex;
			if (_extensionCtrlMap[currentCompatibilityLevelIndex] == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (_extensionCtrlMap[currentCompatibilityLevelIndex] == null)
					{
						InitializeMapIcon();
					}
				}
			}
			return _extensionCtrlMap[currentCompatibilityLevelIndex];
		}
	}

	public NameValueCollection ExtensionAppMap
	{
		get
		{
			int currentCompatibilityLevelIndex = CurrentCompatibilityLevelIndex;
			if (_extensionAppMap[currentCompatibilityLevelIndex] == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (_extensionAppMap[currentCompatibilityLevelIndex] == null)
					{
						InitializeMapIcon();
					}
				}
			}
			return _extensionAppMap[currentCompatibilityLevelIndex];
		}
	}

	public NameValueCollection ProgIdAppMap
	{
		get
		{
			int currentCompatibilityLevelIndex = CurrentCompatibilityLevelIndex;
			if (_progIdAppMap[currentCompatibilityLevelIndex] == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (_progIdAppMap[currentCompatibilityLevelIndex] == null)
					{
						InitializeMapIcon();
					}
				}
			}
			return _progIdAppMap[currentCompatibilityLevelIndex];
		}
	}

	public NameValueCollection ProgIDTextMap
	{
		get
		{
			int currentCompatibilityLevelIndex = CurrentCompatibilityLevelIndex;
			if (_progIDTextMap[currentCompatibilityLevelIndex] == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (_progIDTextMap[currentCompatibilityLevelIndex] == null)
					{
						InitializeMapIcon();
					}
				}
			}
			return _progIDTextMap[currentCompatibilityLevelIndex];
		}
	}

	public NameValueCollection ExtensionTextMap
	{
		get
		{
			int currentCompatibilityLevelIndex = CurrentCompatibilityLevelIndex;
			if (_extensionTextMap[currentCompatibilityLevelIndex] == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (_extensionTextMap[currentCompatibilityLevelIndex] == null)
					{
						InitializeMapIcon();
					}
				}
			}
			return _extensionTextMap[currentCompatibilityLevelIndex];
		}
	}

	public NameValueCollection Vars
	{
		get
		{
			return vars;
		}
		set
		{
			vars = value;
		}
	}

	public BaseXsltDataWebPart Wp
	{
		get
		{
			return wp;
		}
		set
		{
			wp = value;
		}
	}

	internal bool RecordFirstGenConnect
	{
		get
		{
			return _recordFirstGenConnect;
		}
		set
		{
			_recordFirstGenConnect = value;
		}
	}

	private int CurrentCompatibilityLevelIndex
	{
		get
		{
			if (!currentIndex.HasValue)
			{
				currentIndex = ((Microsoft.SharePoint.Utilities.SPUtility.ContextCompatibilityLevel == 15) ? 1 : 0);
			}
			return currentIndex.Value;
		}
	}

	public string GetProgID => string.Empty;

	public BaseDdwRuntime()
	{
		for (int i = 0; i < groupSize; i++)
		{
			nameIsNulls[i] = true;
		}
	}

	public static string GetStringBeforeSeparator(string inputString)
	{
		int num = inputString.IndexOf(";#");
		if (num == -1)
		{
			return string.Empty;
		}
		return inputString.Substring(0, num);
	}

	public string UrlBaseName(string targetUrl)
	{
		int num = targetUrl.LastIndexOf('/');
		int num2 = targetUrl.LastIndexOf('.');
		if (num < num2 - 1)
		{
			return targetUrl.Substring(num + 1, num2 - 1 - num);
		}
		return string.Empty;
	}

	public string GetFileExtension(string targetUrl)
	{
		int num = targetUrl.LastIndexOf('.');
		if (num >= 0)
		{
			return targetUrl.Substring(num + 1, targetUrl.Length - (num + 1));
		}
		return string.Empty;
	}

	public string ThreadStamp()
	{
		return DateTime.Now.ToString(ThreadStampFormat, CultureInfo.InvariantCulture);
	}

	public string UrlEncode(string stringToEncode)
	{
		return HttpUtility.UrlEncode(stringToEncode);
	}

	public string EcmaScriptEncode(string stringToEncode)
	{
		return SPHttpUtility.EcmaScriptStringLiteralEncode(stringToEncode);
	}

	public string HtmlDecode(string stringToDecode)
	{
		return SPHttpUtility.HtmlDecode(stringToDecode, decodeNbsp: true);
	}

	public string UrlDirName(string targetUrl)
	{
		try
		{
			int num = targetUrl.IndexOf('/');
			int num2 = targetUrl.LastIndexOf('/');
			if (num < num2)
			{
				return targetUrl.Substring(num, num2 - num);
			}
		}
		catch (Exception)
		{
		}
		return string.Empty;
	}

	public int Min(XPathNodeIterator nodeIter)
	{
		int num = int.MaxValue;
		int num2 = 0;
		while (nodeIter.MoveNext())
		{
			try
			{
				int num3 = int.Parse(nodeIter.Current.Value);
				if (num3 < num)
				{
					num = num3;
				}
				num2++;
			}
			catch (FormatException)
			{
			}
		}
		if (num2 > 0)
		{
			return num;
		}
		return int.MinValue;
	}

	public int Max(XPathNodeIterator nodeIter)
	{
		int num = int.MinValue;
		int num2 = 0;
		while (nodeIter.MoveNext())
		{
			try
			{
				int num3 = int.Parse(nodeIter.Current.Value);
				if (num3 > num)
				{
					num = num3;
				}
				num2++;
			}
			catch (FormatException)
			{
			}
		}
		if (num2 > 0)
		{
			return num;
		}
		return int.MaxValue;
	}

	public string EnsureAllowedProtocol(string urlToCheck)
	{
		if (urlToCheck != null && urlToCheck.Length > 0 && SPUrlUtility.IsProtocolAllowed(urlToCheck))
		{
			return urlToCheck;
		}
		return string.Empty;
	}

	public long DateTimeTick(string stringDate)
	{
		try
		{
			if (string.IsNullOrEmpty(stringDate))
			{
				return 0L;
			}
			return GetDateTime(stringDate).Ticks;
		}
		catch (FormatException)
		{
		}
		return 0L;
	}

	public string FormatDate(string stringDate, long lcid, long formatFlag)
	{
		if (string.IsNullOrEmpty(stringDate))
		{
			return string.Empty;
		}
		try
		{
			DateTime dateTime = GetDateTime(stringDate);
			string text = string.Empty;
			if (formatFlag <= 15 && formatFlag >= 1)
			{
				switch (formatFlag - 1)
				{
				case 0L:
					text = "d";
					break;
				case 2L:
					text = "D";
					break;
				case 12L:
					text = "G";
					break;
				case 4L:
					text = "g";
					break;
				case 14L:
					text = "F";
					break;
				case 6L:
					text = "f";
					break;
				case 11L:
					text = "T";
					break;
				case 3L:
					text = "t";
					break;
				}
			}
			if (text.Length != 0)
			{
				CultureInfo cultureInfo = (CultureInfo)cultureInfoTable[lcid];
				if (cultureInfo == null)
				{
					cultureInfo = new CultureInfo((int)lcid);
					cultureInfoTable[lcid] = cultureInfo;
				}
				return dateTime.ToString(text, cultureInfo);
			}
		}
		catch (Exception)
		{
			return string.Empty;
		}
		if (stringDate.Length < 12)
		{
			return string.Empty;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		num = Convert.ToInt16(stringDate.Substring(0, 4));
		num6 += 5;
		num2 = Convert.ToInt16(stringDate.Substring(num6, 2));
		num6 += 3;
		num3 = Convert.ToInt16(stringDate.Substring(num6, 2));
		num6 += 3;
		num4 = Convert.ToInt16(stringDate.Substring(num6, 2));
		num6 += 3;
		num5 = Convert.ToInt16(stringDate.Substring(num6, 2));
		string text2 = num2.ToString();
		text2 += "/";
		text2 += num3;
		text2 += "/";
		text2 += num;
		text2 += " ";
		if (num4 < 12)
		{
			if (num4 == 0)
			{
				num4 = 12;
			}
			text2 += num4;
			text2 += ":";
			if (num5 < 10)
			{
				text2 += "0";
			}
			text2 += num5;
			text2 += " ";
			return text2 + "AM";
		}
		if (num4 > 12)
		{
			num4 -= 12;
		}
		text2 += num4;
		text2 += ":";
		if (num5 < 10)
		{
			text2 += "0";
		}
		text2 += num5;
		text2 += " ";
		return text2 + "PM";
	}

	public string FormatDateTime(string stringDate, long lcid, string formatString)
	{
		try
		{
			DateTime dateTime = GetDateTime(stringDate);
			if (formatString.Length != 0)
			{
				CultureInfo cultureInfo = (CultureInfo)cultureInfoTable[lcid];
				if (cultureInfo == null)
				{
					cultureInfo = new CultureInfo((int)lcid);
					cultureInfoTable[lcid] = cultureInfo;
				}
				return dateTime.ToString(formatString, cultureInfo);
			}
			return string.Empty;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	public string FormatDateUsingCurrentContext(string stringDate)
	{
		try
		{
			return Microsoft.SharePoint.Utilities.SPUtility.FormatDate(SPContext.Current.Web, GetDateTime(stringDate), SPDateFormat.DateOnly);
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	public string FormatDateTimeUsingCurrentContext(string stringDate)
	{
		try
		{
			return Microsoft.SharePoint.Utilities.SPUtility.FormatDate(SPContext.Current.Web, GetDateTime(stringDate), SPDateFormat.DateTime);
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	public string Today()
	{
		return DateTime.Now.ToString("G", CultureInfo.InvariantCulture);
	}

	public string TodayIso()
	{
		return Microsoft.SharePoint.Utilities.SPUtility.CreateISO8601DateTimeFromSystemDateTime(DateTime.UtcNow);
	}

	public string GenDisplayName(string theValue)
	{
		try
		{
			DateTime dateTime = GetDateTime(theValue);
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			return dateTime.ToString("d", currentCulture);
		}
		catch (Exception)
		{
			return theValue;
		}
	}

	public string ConnEncode(string szData)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < szData.Length; i++)
		{
			switch (szData[i])
			{
			case '\'':
				stringBuilder.Append("&27");
				break;
			case ';':
				stringBuilder.Append("&3B");
				break;
			case '*':
				stringBuilder.Append("&2A");
				break;
			case '#':
				stringBuilder.Append("&23");
				break;
			case '\\':
				stringBuilder.Append("&5C");
				break;
			case '&':
				stringBuilder.Append("&26");
				break;
			default:
				stringBuilder.Append(szData[i]);
				break;
			}
		}
		return stringBuilder.ToString();
	}

	public bool IfNew(string createdTime)
	{
		try
		{
			DateTime dateTime = GetDateTime(createdTime).AddDays(2.0);
			return dateTime >= DateTime.Now;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public bool IfNewlyUpdated(string createdTime, string lastRefreshTime)
	{
		try
		{
			return GetDateTime(createdTime) > GetDateTime(lastRefreshTime);
		}
		catch (Exception)
		{
			return false;
		}
	}

	public string Counter()
	{
		InternalCounter++;
		return InternalCounter.ToString(CultureInfo.InvariantCulture);
	}

	public bool IfDebug()
	{
		return false;
	}

	public string AutoNewLine(string inputString)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < inputString.Length; i++)
		{
			switch (inputString[i])
			{
			case '<':
				stringBuilder.Append("&lt;");
				break;
			case '>':
				stringBuilder.Append("&gt;");
				break;
			case '&':
				stringBuilder.Append("&amp;");
				break;
			case '"':
				stringBuilder.Append("&quot;");
				break;
			case '\'':
				stringBuilder.Append("&#39;");
				break;
			case ' ':
				if (i > 0 && inputString[i - 1] == ' ')
				{
					stringBuilder.Append("&#160");
				}
				else
				{
					stringBuilder.Append(inputString[i]);
				}
				break;
			case '\u00a0':
				stringBuilder.Append("&#160");
				break;
			case '\n':
				stringBuilder.Append("<br/>");
				break;
			default:
				stringBuilder.Append(inputString[i]);
				break;
			}
		}
		return stringBuilder.ToString();
	}

	public string Limit(string inputText, int maxLength, string additionalText)
	{
		if (inputText.Length <= maxLength)
		{
			return inputText;
		}
		return inputText.Substring(0, maxLength) + additionalText;
	}

	public string NameChanged(string theName, long id)
	{
		if (nameStrings == null)
		{
			return string.Empty;
		}
		switch (id)
		{
		case -100L:
		{
			int num = NameChangedCounter;
			NameChangedCounter = 0;
			return num.ToString();
		}
		default:
			if (!RangeExceeded)
			{
				if (id == 0)
				{
					NameChangedCounter++;
				}
				if (id < 0 || id >= groupSize)
				{
					return string.Empty;
				}
				theName = GenDisplayName(theName);
				if (!nameIsNulls[id] && nameStrings[id] == theName)
				{
					return string.Empty;
				}
				string result = ((nameStrings[id] == null || nameStrings[id].Length == 0) ? " " : nameStrings[id]);
				nameStrings[id] = theName;
				nameIsNulls[id] = false;
				return result;
			}
			goto case -1L;
		case -1L:
			if (id == -1)
			{
				NameChangedCounter--;
			}
			RangeExceeded = true;
			return " ";
		}
	}

	private DateTime GetDateTime(string theDate)
	{
		try
		{
			return DateTime.Parse(theDate, CultureInfo.InvariantCulture).ToUniversalTime().ToLocalTime();
		}
		catch (FormatException)
		{
			return DateTime.Parse(theDate, Wp.Web.Locale).ToUniversalTime().ToLocalTime();
		}
	}

	public bool IsPrivilegedUser()
	{
		if (Wp.Web == null)
		{
			return false;
		}
		return Wp.IsPrivilegedUser;
	}

	public string PresenceEnabled()
	{
		if (Wp.Web == null)
		{
			return string.Empty;
		}
		return Wp.Web.EffectivePresenceEnabled.ToString();
	}

	public virtual string FieldFilterImageUrl(string fieldName)
	{
		if (fieldName == null || fieldName.Length == 0)
		{
			return Utility.MakeLayoutsRootServerRelative(FilterGif);
		}
		return Utility.MakeLayoutsRootServerRelative(BlankGif);
	}

	public string FieldSortImageUrl(string direction)
	{
		if (direction == Descending)
		{
			return Utility.MakeLayoutsRootServerRelative(SortGif);
		}
		return Utility.MakeLayoutsRootServerRelative(RSortGif);
	}

	public string PagingImageUrl(string direction)
	{
		if (direction == "Previous")
		{
			return Utility.MakeLayoutsRootServerRelative(prevGif);
		}
		return Utility.MakeLayoutsRootServerRelative(nextGif);
	}

	private void InitializeMapIcon()
	{
		try
		{
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(MapString));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			bool flag = true;
			int currentCompatibilityLevelIndex = CurrentCompatibilityLevelIndex;
			_defaultUrl[currentCompatibilityLevelIndex] = string.Empty;
			_progIDMap[currentCompatibilityLevelIndex] = new NameValueCollection();
			_extensionMap[currentCompatibilityLevelIndex] = new NameValueCollection();
			_progIDCtrlMap[currentCompatibilityLevelIndex] = new NameValueCollection();
			_progIdAppMap[currentCompatibilityLevelIndex] = new NameValueCollection();
			_extensionCtrlMap[currentCompatibilityLevelIndex] = new NameValueCollection();
			_extensionAppMap[currentCompatibilityLevelIndex] = new NameValueCollection();
			_progIDTextMap[currentCompatibilityLevelIndex] = new NameValueCollection();
			_extensionTextMap[currentCompatibilityLevelIndex] = new NameValueCollection();
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.LocalName == "ByProgID")
				{
					flag = true;
				}
				else if (xmlTextReader.LocalName == "ByExtension")
				{
					flag = false;
				}
				else
				{
					if (!(xmlTextReader.LocalName == "Mapping"))
					{
						continue;
					}
					string text = null;
					string text2 = null;
					string text3 = null;
					string value = null;
					string text4 = null;
					if (xmlTextReader.MoveToAttribute("Key"))
					{
						text = xmlTextReader.Value;
					}
					if (xmlTextReader.MoveToAttribute("Value"))
					{
						text2 = xmlTextReader.Value;
					}
					if (xmlTextReader.MoveToAttribute("OpenControl"))
					{
						text3 = xmlTextReader.Value;
					}
					if (xmlTextReader.MoveToAttribute("OpenApp"))
					{
						value = xmlTextReader.Value;
					}
					if (xmlTextReader.MoveToAttribute("EditText"))
					{
						text4 = xmlTextReader.Value;
					}
					if (_defaultUrl[currentCompatibilityLevelIndex].Length == 0 && text2 != null && text == null)
					{
						_defaultUrl[currentCompatibilityLevelIndex] = text2;
					}
					else
					{
						if (text2 == null || text == null)
						{
							continue;
						}
						if (flag)
						{
							ProgIDMap[text] = text2;
							if (text3 != null)
							{
								ProgIDCtrlMap[text] = text3;
							}
							if (text4 != null)
							{
								ProgIDTextMap[text] = text4;
							}
							if (!string.IsNullOrEmpty(value))
							{
								ProgIdAppMap[text] = value;
							}
							continue;
						}
						ExtensionMap[text] = text2;
						if (text3 != null)
						{
							ExtensionCtrlMap[text] = text3;
						}
						else
						{
							ExtensionCtrlMap[text] = "SharePoint.OpenDocuments";
						}
						if (text4 == null)
						{
							text4 = " ";
						}
						ExtensionTextMap[text] = text4;
						if (!string.IsNullOrEmpty(value))
						{
							ExtensionAppMap[text] = value;
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public string SetVar(string szName, string szValue)
	{
		Vars[szName] = szValue;
		return "";
	}

	public string GetVar(string szName)
	{
		if (Vars[szName] == null)
		{
			return "";
		}
		return Vars[szName];
	}

	public bool RecycleBinEnabled()
	{
		if (wp.Web == null)
		{
			return false;
		}
		return wp.Web.Site.WebApplication.RecycleBinEnabled;
	}

	public string AutoHyperLink(string szStr, bool preserveWhitespace)
	{
		return szStr;
	}

	public string FieldSortParameters(string szName)
	{
		return string.Empty;
	}

	public string FieldPrefix()
	{
		return FormFieldDecoration;
	}

	public string FilterLink()
	{
		return string.Empty;
	}

	public string ListProperty(string szPropName)
	{
		if (wp.SPList == null)
		{
			return string.Empty;
		}
		switch (szPropName.ToLower(CultureInfo.InvariantCulture))
		{
		case "title":
			return wp.SPList.Title;
		case "description":
			return wp.SPList.Description;
		case "direction":
			return wp.SPList.Direction;
		case "basetype":
			return Convert.ToInt32(wp.SPList.BaseType, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
		case "servertemplate":
			return Convert.ToInt32(wp.SPList.BaseTemplate, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
		case "defaultviewurl":
			return SPHttpUtility.UrlPathEncodeEx(wp.FormUrl["defaultviewurl"], allowHashParameter: true);
		case "url":
			return wp.ListRootFolder;
		case "rootfolderurl":
			return wp.ListRootFolder;
		case "version":
			return wp.SPList.Version.ToString(CultureInfo.InvariantCulture);
		case "name":
			return wp.SPList.InternalName;
		case "moderatedlist":
			if (wp.SPList.EnableModeration)
			{
				return "1";
			}
			return "0";
		case "attachmentsdisabled":
			if (wp.SPList.EnableAttachments)
			{
				return "0";
			}
			return "1";
		case "multiplemtgdatalist":
			if (wp.SPList.MultipleDataList)
			{
				return "1";
			}
			return "0";
		case "templateurl":
			if (wp.SPList is SPDocumentLibrary)
			{
				SPDocumentLibrary sPDocumentLibrary4 = (SPDocumentLibrary)wp.SPList;
				return wp.Web.Url + "/" + sPDocumentLibrary4.DocumentTemplateUrl;
			}
			return string.Empty;
		case "webimagewidth":
			if (wp.SPList is SPDocumentLibrary)
			{
				SPDocumentLibrary sPDocumentLibrary3 = (SPDocumentLibrary)wp.SPList;
				return sPDocumentLibrary3.WebImageWidth.ToString(CultureInfo.InvariantCulture);
			}
			return string.Empty;
		case "webimageheight":
			if (wp.SPList is SPDocumentLibrary)
			{
				SPDocumentLibrary sPDocumentLibrary2 = (SPDocumentLibrary)wp.SPList;
				return sPDocumentLibrary2.WebImageHeight.ToString(CultureInfo.InvariantCulture);
			}
			return string.Empty;
		case "thumbnailsize":
			if (wp.SPList is SPDocumentLibrary)
			{
				SPDocumentLibrary sPDocumentLibrary = (SPDocumentLibrary)wp.SPList;
				return sPDocumentLibrary.ThumbnailSize.ToString(CultureInfo.InvariantCulture);
			}
			return string.Empty;
		case "itemcount":
			return wp.SPList.ItemCount.ToString(CultureInfo.InvariantCulture);
		case "enablecontenttypes":
			if (!wp.SPList.ContentTypesEnabled)
			{
				return "0";
			}
			return "1";
		default:
			return string.Empty;
		}
	}

	public string MapToIcon(string szProgID, string szExt)
	{
		string text = MapToIconNoDefault(szProgID, szExt);
		if (text != null && text.Length != 0)
		{
			return text;
		}
		return DefaultUrl;
	}

	internal string MapToIconNoDefault(string szProgID, string szExt)
	{
		try
		{
			string text = ProgIDMap[szProgID];
			if (text != null && text.Length != 0)
			{
				return text;
			}
			text = ExtensionMap[szExt];
			if (text != null && text.Length != 0)
			{
				return text;
			}
		}
		catch (Exception)
		{
		}
		return string.Empty;
	}

	public string HtmlTransProgID(string szExt)
	{
		return Microsoft.SharePoint.Utilities.SPUtility.HtmlTransProgID(szExt);
	}

	public string HtmlTransHandleUrl(string szExt)
	{
		return Microsoft.SharePoint.Utilities.SPUtility.HtmlTransHandleUrl(szExt);
	}

	public string MapToApp(string szProgId, string szExt)
	{
		string text = ProgIdAppMap[szProgId];
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		text = ExtensionAppMap[szExt];
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return string.Empty;
	}

	public string MapToControl(string szProgID, string szExt)
	{
		try
		{
			string text = ProgIDCtrlMap[szProgID];
			if (text != null && text.Length != 0)
			{
				return text;
			}
			text = ExtensionCtrlMap[szExt];
			if (text != null && text.Length != 0)
			{
				return text;
			}
		}
		catch (Exception)
		{
		}
		return string.Empty;
	}

	public string MapToAll(string szProgID, string szExt)
	{
		try
		{
			string text = ProgIDTextMap[szProgID];
			if (text == null || text.Length == 0)
			{
				text = ExtensionTextMap[szExt];
			}
			if (text == null)
			{
				text = string.Empty;
			}
			return MapToIcon(szProgID, szExt) + "|" + text + "|" + MapToControl(szProgID, szExt) + "|" + MapToApp(szProgID, szExt);
		}
		catch (Exception)
		{
		}
		return DefaultUrl + "||";
	}

	public string SelectOptions(string szName)
	{
		return string.Empty;
	}

	public string FieldFilterOptions(string szName)
	{
		return string.Empty;
	}

	public string UserLookup(string UserName, string FieldName)
	{
		string text = UserName;
		if (FieldName == "EMail")
		{
			text = wp.UserEmails[UserName];
		}
		if (FieldName == "ID")
		{
			text = wp.UserIDs[UserName];
		}
		if (FieldName == "Login")
		{
			text = wp.UserLogins[UserName];
		}
		if (text != null)
		{
			return text;
		}
		return string.Empty;
	}

	public abstract string URLLookup(string ListName, string FieldAttributeName, string FieldPosition);

	public string GenFireServerEvent(string szEventStr)
	{
		if (wp.Page != null)
		{
			string postBackEventReference;
			if (wp is DataFormWebPart)
			{
				DataFormWebPart dataFormWebPart = wp as DataFormWebPart;
				int length = "__connect={".Length;
				if (dataFormWebPart != null && dataFormWebPart.AsyncRefresh && dataFormWebPart.PostBackObject != null && string.Compare(szEventStr, 0, "__connect={", 0, length, StringComparison.Ordinal) != 0)
				{
					postBackEventReference = wp.Page.ClientScript.GetPostBackEventReference(dataFormWebPart.PostBackObject, "%%ZZ");
					return postBackEventReference.Replace("%%ZZ", szEventStr);
				}
			}
			postBackEventReference = wp.Page.ClientScript.GetPostBackEventReference(wp, "%%ZZ");
			return postBackEventReference.Replace("%%ZZ", szEventStr);
		}
		return string.Empty;
	}

	public string GenFireServerEventEncode(string szEventStr)
	{
		if (wp.Page != null)
		{
			string postBackEventReference = wp.Page.ClientScript.GetPostBackEventReference(wp, "%%ZZ");
			postBackEventReference = postBackEventReference.Replace("'", "&apos;");
			return postBackEventReference.Replace("%%ZZ", szEventStr);
		}
		return string.Empty;
	}

	public string GenFireConnection(string szConnectStr, string szOtherPostback)
	{
		if (_recordFirstGenConnect)
		{
			wp.RecordConnectCommand(szConnectStr, save: false);
		}
		return GenFireServerEvent("__connect={" + szConnectStr + "};" + szOtherPostback);
	}

	public XPathNodeIterator GetRatingsData(string itemId)
	{
		try
		{
			return RatingsDataManager.GetRatingsData(itemId, Wp);
		}
		catch (Exception ex)
		{
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<error>" + ex.Message + "</error>"));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			XPathDocument xPathDocument = new XPathDocument(xmlTextReader);
			return xPathDocument.CreateNavigator().Select("/");
		}
	}

	public string GetCurrentBuildVersion()
	{
		return Microsoft.SharePoint.Upgrade.SPUtility.CurrentBuildVersion.ToString();
	}

	public bool AllowSilverlightPrompt()
	{
		if (SPContext.Current == null)
		{
			return true;
		}
		return SPContext.Current.Site.WebApplication.AllowSilverlightPrompt;
	}

	static BaseDdwRuntime()
	{
		string[] defaultUrl = new string[2];
		_defaultUrl = defaultUrl;
		NameValueCollection[] progIDMap = new NameValueCollection[2];
		_progIDMap = progIDMap;
		NameValueCollection[] extensionMap = new NameValueCollection[2];
		_extensionMap = extensionMap;
		NameValueCollection[] progIDCtrlMap = new NameValueCollection[2];
		_progIDCtrlMap = progIDCtrlMap;
		NameValueCollection[] extensionCtrlMap = new NameValueCollection[2];
		_extensionCtrlMap = extensionCtrlMap;
		NameValueCollection[] progIDTextMap = new NameValueCollection[2];
		_progIDTextMap = progIDTextMap;
		NameValueCollection[] extensionTextMap = new NameValueCollection[2];
		_extensionTextMap = extensionTextMap;
		NameValueCollection[] extensionAppMap = new NameValueCollection[2];
		_extensionAppMap = extensionAppMap;
		NameValueCollection[] progIdAppMap = new NameValueCollection[2];
		_progIdAppMap = progIdAppMap;
	}
}
