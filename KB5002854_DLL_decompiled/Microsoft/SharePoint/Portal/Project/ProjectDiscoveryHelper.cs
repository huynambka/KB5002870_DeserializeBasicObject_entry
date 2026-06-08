using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.Project;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProjectDiscoveryHelper : IDisposable
{
	[Flags]
	private enum QueryType
	{
		None = 0,
		Keywords = 1,
		FollowedItems = 2,
		FillIn = 4,
		Site = 8
	}

	private const int MinResults = 10;

	private const int MaxSites = 10;

	private const int QueryRowLimit = 50;

	private const string ObjectModelClientType = "ObjectModel1";

	private const string GraphEnabledName = "GraphEnabled";

	private const string QLogClicks = "QLogClicks";

	private const string SharedByTidbit = "1048";

	private const string NotExternalVideoBlogQuery = "((NOT contentclass:ExternalLink) AND (NOT ContentTypeId:0x010100F3754F12A9B6490D9622A01FE9D8F012*) AND (NOT ContentTypeId:0x010100DA3A7E6E3DB34DFF8FDEDE1F4EBAF95D*))";

	private const string ExclusionQuery = "((NOT contentclass:ExternalLink) AND (NOT ContentTypeId:0x010100F3754F12A9B6490D9622A01FE9D8F012*) AND (NOT ContentTypeId:0x010100DA3A7E6E3DB34DFF8FDEDE1F4EBAF95D*)) AND (NOT(sitetemplateid:21 OR webtemplate:SPSPERS OR webtemplate:APP))";

	private const string NotMysitesApps = "(NOT(sitetemplateid:21 OR webtemplate:SPSPERS OR webtemplate:APP))";

	private const string viewedAction = "\"Action\":1001,";

	private const string viewedTidbitAction = "\"Action\":1036,";

	private const string modifiedAction = "\"Action\":1003,";

	private const string modifiedTidbitAction = "\"Action\":1039,";

	private const string SortedByEdgeTimeRankingModel = "0c77ded8-c3ef-466d-929d-905670ea1d72";

	private const string MySite = "sitetemplateid:21";

	private const string MySiteWebTemplate = "webtemplate:SPSPERS";

	private const string AppTemplate = "webtemplate:APP";

	private const string QueryTemplateForSites = "((webID:{0} OR webID:{{{0}}}) AND (siteID:{1} OR siteID:{{{1}}}))";

	private const string StoryContentTypeId = "0x010100DA3A7E6E3DB34DFF8FDEDE1F4EBAF95D";

	private const string VideoContentTypeId = "0x010100F3754F12A9B6490D9622A01FE9D8F012";

	private const string SitesPageNavigation = "SP.DebugLogger.Write(&quot;SitesPage_Navigation&quot;,SP.DebugLogger.LoggingLevel.Interesting,&quot;&quot;);";

	private const string DisposeMonitorsFunc = "MyRecs.DisposeMonitors();";

	private static string CacheFolderName = "Social";

	private static string DescriptionResourceString = "$Resources:spscore,ProjectDiscovery_WebPart_{0}_Description;";

	private static string TitleResourceString = "$Resources:spscore,ProjectDiscovery_WebPart_{0}_{1}_Title;";

	private static string RecommendationCacheKey = "MySiteRecommendationsCache";

	private static string ProfileExpertiseTagsString = "SPS-Responsibility";

	private static string ProfileInterestTagsString = "SPS-Interests";

	private static string RecommendedForManagedProperty = "recommendedfor:";

	private static string CategoryUrlArgument = "Category";

	private static string[] _categoryStrings = new string[2] { "Document", "Site" };

	private static int MaximumQueryLength = 2048;

	private static int MaximumKeywordLength = 20;

	private UserProfileManager _userProfileManager;

	private UserProfile _userProfile;

	private bool _personalSiteNotAvailable;

	private SPSite _personalSite;

	private SPWeb _personalWeb;

	private Uri _personalSiteUri;

	private SPFolder _propertyStorageFolder;

	private static string[] _selectProperties = new string[19]
	{
		"Rank", "Title", "Author", "Size", "Path", "Description", "Write", "PictureURL", "PictureThumbnailURL", "HitHighlightedSummary",
		"HitHighlightedProperties", "ContentClass", "IsDocument", "MetaDataAuthor", "FileExtension", "ContentTypeId", "SiteLogo", "recommendedfor", "ViewsRecentUniqueUsers"
	};

	internal static string[] SortTemplates = new string[16]
	{
		"viewsRecent", null, null, null, "viewsRecent", "viewsRecent", "viewsRecent", "viewsRecent", "recommendedForRankingModel", null,
		"recommendedForRankingModel", null, "viewsRecent", null, null, null
	};

	internal static string[] QueryTemplates = new string[16]
	{
		"modifiedBy:\"{mb}\" AND ({tc})", "modifiedBy:\"{mb}\" AND ({tc}) XRANK(cb={cb}) ({kw})", "({rf} OR modifiedBy:\"{mb}\") AND ({tc}) XRANK(cb={cb}) ({r2})", "({rf} OR modifiedBy:\"{mb}\") AND ({tc}) XRANK(cb={cb}) ({kw})", "viewsRecent>{vr} AND ({tc})", "({kw}) AND viewsRecent>{vr} AND ({tc})", "viewsRecent>{vr} AND ({tc})", "({kw}) AND viewsRecent>{vr} AND ({tc})", "(followRecommendedFor:{fr}* OR followRecommendedFor:00000000-0000-0000-0000-000000000000*) AND ({tc})", "(followRecommendedFor:{fr}* OR followRecommendedFor:00000000-0000-0000-0000-000000000000*) AND ({tc}) XRANK(cb={cb}) ({kw})",
		"(followRecommendedFor:{fr}* OR followRecommendedFor:00000000-0000-0000-0000-000000000000*) AND ({tc})", "(followRecommendedFor:{fr}* OR followRecommendedFor:00000000-0000-0000-0000-000000000000*) AND ({tc}) XRANK(cb={cb}) ({kw})", "modifiedBy:\"{mb}\" AND ({tc})", "modifiedBy:\"{mb}\" AND ({tc}) XRANK(cb={cb}) ({kw})", "({rf} OR modifiedBy:\"{mb}\") AND ({tc}) XRANK(cb={cb}) modifiedBy:\"{mb}\"", "({rf} OR modifiedBy:\"{mb}\") AND ({tc}) XRANK(cb={cb}) ({kw})"
	};

	private bool disposed;

	internal static string[] CategoryFilterStrings = new string[2] { "isDocument:1 AND NOT fileExtension:aspx", "contentclass:STS_Web OR contentclass:STS_Site" };

	public static ReadOnlyCollection<string> CategoryStrings => new ReadOnlyCollection<string>(_categoryStrings);

	public static Uri EditInterestsUri
	{
		get
		{
			if (CurrentWeb == null)
			{
				return null;
			}
			string text = CurrentWeb.Url.ToString();
			return new Uri(text + "/" + SPUtility.ContextLayoutsFolder + "/EditProfile.aspx?Interests=1");
		}
	}

	public static Uri EditExpertiseTagsUri
	{
		get
		{
			if (CurrentWeb == null)
			{
				return null;
			}
			string text = CurrentWeb.Url.ToString();
			return new Uri(text + "/" + SPUtility.ContextLayoutsFolder + "/EditProfile.aspx?Keywords=1");
		}
	}

	private static SPWeb CurrentWeb
	{
		get
		{
			if (SPContext.Current == null)
			{
				ULS.SendTraceTag(786637u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose, "null SPContext");
				return null;
			}
			return SPContext.Current.Web;
		}
	}

	private static SPSite CurrentSite
	{
		get
		{
			if (SPContext.Current == null)
			{
				ULS.SendTraceTag(1716565u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose, "null SPContext");
				return null;
			}
			return SPContext.Current.Site;
		}
	}

	private SPSite PersonalSite
	{
		get
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected O, but got Unknown
			if (_personalSite != null)
			{
				return _personalSite;
			}
			if (_personalSiteNotAvailable)
			{
				return null;
			}
			if (_personalSiteUri != null)
			{
				if (SPContext.Current != null && SPContext.Current.Site != null && _personalSiteUri.ToString().Equals(SPContext.Current.Site.Url, StringComparison.OrdinalIgnoreCase))
				{
					return SPContext.Current.Site;
				}
				try
				{
					_personalSite = new SPSite(_personalSiteUri.ToString());
				}
				catch (FileNotFoundException ex)
				{
					if (!ex.Message.StartsWith("The Web application at", StringComparison.CurrentCulture) || !ex.Message.Contains("could not be found"))
					{
						ULS.SendTraceTag(1864543u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, string.Concat("PersonalSite - error fetching from URL ", _personalSiteUri, " ", ex.ToString()));
					}
				}
				if (_personalSite != null)
				{
					return _personalSite;
				}
			}
			if (CurrentUserProfile == null)
			{
				_personalSiteNotAvailable = true;
				return null;
			}
			_personalSite = CurrentUserProfile.PersonalSite;
			if (_personalSite == null)
			{
				_personalSiteNotAvailable = true;
			}
			return _personalSite;
		}
	}

	private SPWeb PersonalWeb
	{
		get
		{
			if (_personalWeb != null)
			{
				return _personalWeb;
			}
			SPSite personalSite = PersonalSite;
			if (personalSite == null)
			{
				return null;
			}
			_personalWeb = personalSite.RootWeb;
			return _personalWeb;
		}
	}

	private SPFolder PropertyStorageFolder
	{
		get
		{
			if (_propertyStorageFolder != null)
			{
				return _propertyStorageFolder;
			}
			SPWeb personalWeb = PersonalWeb;
			if (personalWeb == null)
			{
				ULS.SendTraceTag(1716566u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "PropertyStorageFolder: failed to fetch personal site");
				return null;
			}
			SPFolder folder = personalWeb.GetFolder(CacheFolderName);
			if (!folder.Exists)
			{
				ULS.SendTraceTag(1892624u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "PropertyStorageFolder: failed to fetch users folder");
				return null;
			}
			_propertyStorageFolder = folder;
			return folder;
		}
	}

	private UserProfileManager UserProfileManager
	{
		get
		{
			if (_userProfileManager != null)
			{
				return _userProfileManager;
			}
			SPServiceContext val = null;
			if (HttpContext.Current == null)
			{
				if (CurrentSite == null)
				{
					return null;
				}
				val = SPServiceContext.GetContext(CurrentSite);
			}
			else
			{
				val = SPServiceContext.GetContext(HttpContext.Current);
			}
			try
			{
				_userProfileManager = new UserProfileManager(val);
			}
			catch (UserProfileApplicationNotAvailableException ex)
			{
				ULS.SendTraceTag(374942u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose, "GetUserProfileManager - exception from UserProfileManager constructor: " + ex.ToString());
				return null;
			}
			return _userProfileManager;
		}
	}

	private UserProfile CurrentUserProfile
	{
		get
		{
			if (_userProfile != null)
			{
				return _userProfile;
			}
			string currentUserName = UserProfileGlobal.GetCurrentUserName();
			UserProfileManager userProfileManager = UserProfileManager;
			if (userProfileManager == null)
			{
				return null;
			}
			if (!userProfileManager.UserExists(currentUserName))
			{
				ULS.SendTraceTag(374943u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose, "GetCurrentUserProfile - profile does not exist for user: " + currentUserName);
				return null;
			}
			_userProfile = userProfileManager.GetUserProfile(currentUserName);
			return _userProfile;
		}
	}

	public ProjectDiscoveryHelper()
	{
	}

	public ProjectDiscoveryHelper(Uri personalSiteUri)
	{
		if (personalSiteUri != null && string.IsNullOrWhiteSpace(personalSiteUri.ToString()))
		{
			personalSiteUri = null;
		}
		_personalSiteUri = personalSiteUri;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		if (disposing)
		{
			if (_personalSite != null)
			{
				_personalSite.Dispose();
			}
			_personalSite = null;
		}
		disposed = true;
	}

	public static Uri GetAllRecommendationsUri(string categoryName)
	{
		if (CurrentWeb == null)
		{
			return null;
		}
		string text = CurrentWeb.Url.ToString();
		return new Uri(text + "/" + SPUtility.ContextLayoutsFolder + "/AllRecommendations.aspx?Category=" + categoryName);
	}

	internal void ClearCachedBlobForCurrentUser(ProjectDiscoveryCategory category)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		CheckFormDigestAndThrowOnFailure();
		if (!ClearStoredPropertyForCurrentUser(RecommendationCacheKey + "_" + category))
		{
			throw new SPException("ClearCachedBlobForCurrentUser: unable to store cache blob");
		}
	}

	private bool ClearStoredPropertyForCurrentUser(string key)
	{
		SPFolder propertyStorageFolder = PropertyStorageFolder;
		if (propertyStorageFolder == null)
		{
			return false;
		}
		Hashtable properties = propertyStorageFolder.Properties;
		if (properties == null)
		{
			ULS.SendTraceTag(1892625u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "ClearStoredPropertyForCurrentUser: failed to fetch users folder property bag, unable to store property");
			return false;
		}
		if (properties.ContainsKey(key))
		{
			properties.Remove(key);
		}
		bool flag = false;
		if (!CurrentWeb.Url.ToString().Equals(propertyStorageFolder.ParentWeb.Url.ToString()) && !propertyStorageFolder.ParentWeb.AllowUnsafeUpdates)
		{
			propertyStorageFolder.ParentWeb.AllowUnsafeUpdates = true;
			flag = true;
		}
		try
		{
			propertyStorageFolder.Update();
			propertyStorageFolder.ParentWeb.Update();
		}
		finally
		{
			if (flag)
			{
				propertyStorageFolder.ParentWeb.AllowUnsafeUpdates = false;
			}
		}
		return true;
	}

	internal void SaveCachedBlobForCurrentUser(CacheBlob cacheBlob, ProjectDiscoveryCategory category)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		CheckFormDigestAndThrowOnFailure();
		if (cacheBlob == null)
		{
			ULS.SendTraceTag(1652117u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "SaveCachedBlobForCurrentUser: null cache blob");
			throw new SPException("SaveCachedBlobForCurrentUser: null cache blob");
		}
		cacheBlob.DateCached = DateTime.UtcNow;
		string stringForCacheBlob = GetStringForCacheBlob(cacheBlob);
		if (string.IsNullOrEmpty(stringForCacheBlob))
		{
			ULS.SendTraceTag(1652118u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "SaveCachedBlobForCurrentUser: unable to reserialize cache blob");
			throw new SPException("SaveCachedBlobForCurrentUser: unable to reserialize cache blob");
		}
		SaveStoredPropertyForCurrentUser(RecommendationCacheKey + "_" + category, stringForCacheBlob);
	}

	private void SaveStoredPropertyForCurrentUser(string key, string serializedSettings)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		SPFolder propertyStorageFolder = PropertyStorageFolder;
		if (propertyStorageFolder == null)
		{
			throw new SPException("SaveStoredPropertyForCurrentUser: failed to fetch property storage folder");
		}
		Hashtable properties = propertyStorageFolder.Properties;
		if (properties == null)
		{
			ULS.SendTraceTag(2426509u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "SaveStoredPropertyForCurrentUser: failed to fetch users folder property bag, unable to store property");
			throw new SPException("SaveStoredPropertyForCurrentUser: property bag on folder is null");
		}
		if (properties.ContainsKey(key))
		{
			properties[key] = serializedSettings;
		}
		else
		{
			properties.Add(key, serializedSettings);
		}
		bool flag = false;
		if (!CurrentWeb.Url.ToString().Equals(propertyStorageFolder.ParentWeb.Url.ToString()) && !propertyStorageFolder.ParentWeb.AllowUnsafeUpdates)
		{
			propertyStorageFolder.ParentWeb.AllowUnsafeUpdates = true;
			flag = true;
		}
		try
		{
			propertyStorageFolder.Update();
			propertyStorageFolder.ParentWeb.Update();
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendExceptionTag(2462614u, ULSCat.msoulscat_SPS_ProjectDiscovery, ex);
		}
		finally
		{
			if (flag)
			{
				propertyStorageFolder.ParentWeb.AllowUnsafeUpdates = false;
			}
		}
	}

	internal static ResultTableCollection DoSearchQueryWithFillin(string queryText, string fillInQueryText, string sortBy, string fillInSortBy)
	{
		ResultTableCollection val = DoSearchQuery(queryText, sortBy);
		ULSCat msoulscat_SPS_ProjectDiscovery = ULSCat.msoulscat_SPS_ProjectDiscovery;
		ULSTraceLevel level = ULSTraceLevel.VerboseEx;
		int num = CountResults(val);
		ULS.SendTraceTag(2404873u, msoulscat_SPS_ProjectDiscovery, level, "DoSearchQueryWithFillin: main query returned no results");
		if (num == 0 && !string.IsNullOrEmpty(fillInQueryText))
		{
			val = DoSearchQuery(fillInQueryText, fillInSortBy);
			if (val != null && ULS.ShouldTrace(msoulscat_SPS_ProjectDiscovery, level))
			{
				num = CountResults(val);
			}
		}
		ULS.SendTraceTag(2404874u, msoulscat_SPS_ProjectDiscovery, level, "DoSearchQueryWithFillin: relevant results count {0}", num);
		return val;
	}

	internal static ResultTableCollection DoSearchQuery(string queryText, string sortBy, bool sitesV2 = false)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		KeywordQuery val = new KeywordQuery(SPContext.Current.Web);
		((Query)val).QueryText = queryText;
		((Query)val).ClientType = "ObjectModel1";
		QueryProperties queryProperties = ((Query)val).QueryProperties;
		ResultTableCollection value = null;
		queryProperties.BypassResultTypes = true;
		queryProperties.EnableInterleaving = false;
		val.SelectProperties.Clear();
		string[] selectProperties = _selectProperties;
		foreach (string value2 in selectProperties)
		{
			val.SelectProperties.Add(value2);
		}
		if (sitesV2)
		{
			val.SelectProperties.Add("WebId");
			val.SelectProperties.Add("SiteId");
			queryProperties.TrimDuplicates = false;
		}
		queryProperties.SourceId = new Guid("8413CD39-2156-4E00-B54D-11EFD9ABDB89");
		if (!string.IsNullOrEmpty(sortBy))
		{
			if (sortBy.Equals("recommendedForRankingModel", StringComparison.OrdinalIgnoreCase))
			{
				((Query)val).RankingModelId = "9E09F192-E036-422F-AD3B-534574E8F894";
			}
			else
			{
				val.SortList.Add(sortBy, (SortDirection)1);
			}
		}
		string text = "defaultQueryGroup";
		Dictionary<string, ResultTableCollection> dictionary = null;
		try
		{
			SearchExecutor val2 = new SearchExecutor();
			dictionary = val2.ExecuteQueries_Client(new string[1] { text }, (Query[])(object)new KeywordQuery[1] { val }, false);
			dictionary.TryGetValue(text, out value);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1880930u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "DoSearchQuery: error - " + ex.ToString());
		}
		return value;
	}

	private static List<Tuple<string, string>> GetSitesAndTidbits()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		ResultTableCollection value = null;
		KeywordQuery val = new KeywordQuery(SPContext.Current.Web);
		((Query)val).QueryText = "((NOT contentclass:ExternalLink) AND (NOT ContentTypeId:0x010100F3754F12A9B6490D9622A01FE9D8F012*) AND (NOT ContentTypeId:0x010100DA3A7E6E3DB34DFF8FDEDE1F4EBAF95D*)) AND (NOT(sitetemplateid:21 OR webtemplate:SPSPERS OR webtemplate:APP))";
		((Query)val).ClientType = "ObjectModel1";
		((Query)val).RankingModelId = "9E09F192-E036-422F-AD3B-534574E8F894";
		((Query)val).RowLimit = 50;
		val.SelectProperties.Clear();
		QueryProperties queryProperties = ((Query)val).QueryProperties;
		queryProperties.BypassResultTypes = true;
		queryProperties.SourceId = new Guid("8413CD39-2156-4E00-B54D-11EFD9ABDB89");
		SetQueryPropertyValue(val, "TitleBasedSummaries", "true");
		SetQueryPropertyValue(val, "GraphQuery", GetGraphQuery());
		SetQueryPropertyValue(val, "GraphRankingModel", GetGraphRankingModel());
		string[] selectProperties = _selectProperties;
		foreach (string value2 in selectProperties)
		{
			val.SelectProperties.Add(value2);
		}
		val.SelectProperties.Add("WebId");
		val.SelectProperties.Add("SiteId");
		val.SelectProperties.Add("ServerRedirectedURL");
		string text = "defaultQueryGroup";
		Dictionary<string, ResultTableCollection> dictionary = null;
		try
		{
			SearchExecutor val2 = new SearchExecutor();
			dictionary = val2.ExecuteQueries_Client(new string[1] { text }, (Query[])(object)new KeywordQuery[1] { val }, false);
			if (!dictionary.TryGetValue(text, out value))
			{
				return null;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16791239u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "GetSitesAndTidbits: error - " + ex.ToString());
			return null;
		}
		return CollectTidbitsForSites(value);
	}

	private static int CountResults(ResultTableCollection result)
	{
		int num = 0;
		if (result != null)
		{
			foreach (ResultTable item in result.Filter("TableType", KnownTableTypes.RelevantResults))
			{
				num = checked(num + item.TotalRows);
			}
		}
		return num;
	}

	private static string CreateWebsiteId(string webId, string siteId)
	{
		webId = new Guid(webId).ToString("D");
		siteId = new Guid(siteId).ToString("D");
		return webId + " " + siteId;
	}

	private static string[] SplitWebsiteId(string websiteId)
	{
		return websiteId.Split(' ');
	}

	private static string GetTidbit(string title, string edges, string path)
	{
		try
		{
			int num = edges.IndexOf("\"Action\":1001,");
			int num2 = edges.IndexOf("\"Action\":1036,");
			int num3 = edges.IndexOf("\"Action\":1003,");
			int num4 = edges.IndexOf("\"Action\":1039,");
			if (num == -1)
			{
				num = int.MaxValue;
			}
			if (num2 == -1)
			{
				num2 = int.MaxValue;
			}
			if (num3 == -1)
			{
				num3 = int.MaxValue;
			}
			if (num4 == -1)
			{
				num4 = int.MaxValue;
			}
			int num5 = Math.Min(num4, num3);
			if (num5 != int.MaxValue && num5 < num && num5 < num2)
			{
				return string.Format(CultureInfo.InvariantCulture, "<a onclick='{3}{4}{5}' href='{0}'>{1}</a> {2}", HttpEncodingUtility.HtmlAttributeEncode(path), SPHttpUtility.HtmlEncode(title), SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "SitesPageTidbit_Modified", new object[0])), "SP.QoS.WriteUserEngagement(&quot;Sites_TidbitClicked_Modified&quot;);", "MyRecs.DisposeMonitors();", "SP.DebugLogger.Write(&quot;SitesPage_Navigation&quot;,SP.DebugLogger.LoggingLevel.Interesting,&quot;&quot;);");
			}
			if (num != int.MaxValue && num < num2)
			{
				return string.Format(CultureInfo.InvariantCulture, "<a onclick='{3}{4}{5}' href='{0}'>{1}</a> {2}", HttpEncodingUtility.HtmlAttributeEncode(path), SPHttpUtility.HtmlEncode(title), SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "SitesPageTidbit_Viewed", new object[0])), "SP.QoS.WriteUserEngagement(&quot;Sites_TidbitClicked_Viewed&quot;);", "MyRecs.DisposeMonitors();", "SP.DebugLogger.Write(&quot;SitesPage_Navigation&quot;,SP.DebugLogger.LoggingLevel.Interesting,&quot;&quot;);");
			}
			if (num2 != int.MaxValue)
			{
				string[] array = edges.Split(new string[1] { "\"ActorCount\\\":\\\"" }, StringSplitOptions.None);
				string text = array[1].Split(new string[1] { "\\\"}\"" }, StringSplitOptions.None)[0];
				string text2 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "SitesPageTidbit_ViewedColleagues", new object[0]), new object[1] { text });
				return string.Format(CultureInfo.InvariantCulture, "<a onclick='{3}{4}{5}' href='{0}'>{1}</a> {2}", HttpEncodingUtility.HtmlAttributeEncode(path), SPHttpUtility.HtmlEncode(title), SPHttpUtility.HtmlEncode(text2), "SP.QoS.WriteUserEngagement(&quot;Sites_TidbitClicked_ViewedColleagues&quot;);", "MyRecs.DisposeMonitors();", "SP.DebugLogger.Write(&quot;SitesPage_Navigation&quot;,SP.DebugLogger.LoggingLevel.Interesting,&quot;&quot;);");
			}
			return string.Format(CultureInfo.InvariantCulture, "<a onclick='{3}{4}{5}' href='{0}'>{1}</a> {2}", HttpEncodingUtility.HtmlAttributeEncode(path), SPHttpUtility.HtmlEncode(title), SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "SitesPageTidbit_PopularDocument", new object[0])), "SP.QoS.WriteUserEngagement(&quot;Sites_TidbitClicked_Popular&quot;);", "MyRecs.DisposeMonitors();", "SP.DebugLogger.Write(&quot;SitesPage_Navigation&quot;,SP.DebugLogger.LoggingLevel.Interesting,&quot;&quot;);");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16873029u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "error in GetTidbit " + title + " " + edges + "  " + path + " " + ex.ToString());
		}
		return SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "SitesPageTidbit_Organization", new object[0]));
	}

	private static void SetQueryPropertyValue(KeywordQuery query, string key, string value)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		KeywordQueryPropertiesType_Client keywordQueryProperties_Client = query.KeywordQueryProperties_Client;
		QueryPropertyValue val = new QueryPropertyValue();
		val.StrVal = value;
		val.QueryPropertyValueTypeIndex = 1;
		keywordQueryProperties_Client.SetQueryPropertyValue(key, val);
	}

	private static string JavaScriptSerialize<T>(T value)
	{
		string result = "";
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		try
		{
			result = javaScriptSerializer.Serialize(value);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(877724u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "error serializing " + typeof(T).ToString() + ": " + ex.ToString());
		}
		catch (InvalidOperationException ex2)
		{
			ULS.SendTraceTag(877725u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "error deserializing " + typeof(T).ToString() + ": " + ex2.ToString());
		}
		return result;
	}

	private static T JavaScriptDeserialize<T>(string valueSerialized)
	{
		T result = default(T);
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		try
		{
			result = javaScriptSerializer.Deserialize<T>(valueSerialized);
			return result;
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(786641u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose, "error deserializing " + typeof(T).ToString() + ": " + ex.ToString());
		}
		catch (InvalidOperationException ex2)
		{
			ULS.SendTraceTag(786642u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "error deserializing " + typeof(T).ToString() + ": " + ex2.ToString());
		}
		catch (MissingMethodException ex3)
		{
			ULS.SendTraceTag(1709337u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "error deserializing " + typeof(T).ToString() + ": " + ex3.ToString());
		}
		return result;
	}

	private static string GetStringForCacheBlob(CacheBlob cacheBlob)
	{
		return SPHttpUtility.HtmlEncode(JavaScriptSerialize(cacheBlob));
	}

	private static CacheBlob GetCacheBlobForString(string cacheBlobString)
	{
		return JavaScriptDeserialize<CacheBlob>(SPHttpUtility.HtmlDecode(cacheBlobString));
	}

	private static void CheckFormDigestAndThrowOnFailure()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentWeb == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "CheckFormDigestAndThrowOnFailure: current web null", new object[0]));
		}
		if (!CurrentWeb.ValidateFormDigest())
		{
			ULS.SendTraceTag(1652119u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "CheckFormDigestAndThrowOnFailure: canary check failed");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
		}
	}

	private KeywordQuery GetQuery(string queryText, string sortBy, bool trimDuplicates)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		KeywordQuery val = new KeywordQuery(SPContext.Current.Web);
		((Query)val).QueryText = queryText;
		((Query)val).ClientType = "ObjectModel1";
		QueryProperties queryProperties = ((Query)val).QueryProperties;
		queryProperties.BypassResultTypes = true;
		queryProperties.EnableInterleaving = false;
		val.SelectProperties.Clear();
		string[] selectProperties = _selectProperties;
		foreach (string value in selectProperties)
		{
			val.SelectProperties.Add(value);
		}
		val.SelectProperties.Add("WebId");
		val.SelectProperties.Add("SiteId");
		queryProperties.TrimDuplicates = trimDuplicates;
		queryProperties.SourceId = new Guid("8413CD39-2156-4E00-B54D-11EFD9ABDB89");
		if (!string.IsNullOrEmpty(sortBy))
		{
			if (sortBy.Equals("recommendedForRankingModel", StringComparison.OrdinalIgnoreCase))
			{
				((Query)val).RankingModelId = "9E09F192-E036-422F-AD3B-534574E8F894";
			}
			else
			{
				val.SortList.Add(sortBy, (SortDirection)1);
			}
		}
		return val;
	}

	internal CacheBlob FetchCachedBlobForCurrentUser(ProjectDiscoveryCategory category, bool forceRefresh)
	{
		CacheBlob cacheBlob = null;
		string text = null;
		ULS.SendTraceTag(2373345u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.VerboseEx, "FetchCachedBlobForCurrentUser: category {0}, forceRefresh {1}", category, forceRefresh);
		if (!forceRefresh)
		{
			text = FetchStoredPropertyForCurrentUser(RecommendationCacheKey + "_" + category);
		}
		if (!string.IsNullOrEmpty(text))
		{
			cacheBlob = GetCacheBlobForString(text);
			if (cacheBlob != null && cacheBlob.DateCached < DateTime.UtcNow.AddDays(-7.0))
			{
				ULS.SendTraceTag(2373346u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.VerboseEx, "FetchCachedBlobForCurrentUser: blob expired");
				cacheBlob = null;
			}
			else if (cacheBlob != null)
			{
				ULS.SendTraceTag(2373347u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.VerboseEx, "FetchCachedBlobForCurrentUser: blob is fresh");
			}
		}
		if (cacheBlob == null)
		{
			cacheBlob = new CacheBlob();
			cacheBlob.DateCached = new DateTime(0L, DateTimeKind.Utc);
			cacheBlob.QueryInfo = GetQueryInfoForCurrentUser(category);
			cacheBlob.Query = GetQueryForQueryInfo(cacheBlob.QueryInfo, isFillIn: false, out var sortBy);
			cacheBlob.FillInQuery = GetQueryForQueryInfo(cacheBlob.QueryInfo, isFillIn: true, out var sortBy2);
			ULS.SendTraceTag(16819603u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.VerboseEx, "FetchCachedBlobForCurrentUser: query {0}, fillin {1}, sortBy: {2}", cacheBlob.Query, cacheBlob.FillInQuery, sortBy);
			cacheBlob.SortBy = sortBy;
			cacheBlob.FillInSortBy = sortBy2;
			ResultTableCollection val = DoSearchQueryWithFillin(cacheBlob.Query, cacheBlob.FillInQuery, cacheBlob.SortBy, cacheBlob.FillInSortBy);
			if (val != null)
			{
				cacheBlob.Result = JsonUtility.SerializeToJson(val);
				SaveCachedBlobForCurrentUser(cacheBlob, category);
			}
		}
		return cacheBlob;
	}

	internal CacheBlob FetchCachedBlobForCurrentUserV2(ProjectDiscoveryCategory category, bool forceRefresh)
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		CacheBlob cacheBlob = null;
		ResultTableCollection value = null;
		forceRefresh = true;
		cacheBlob = new CacheBlob();
		cacheBlob.DateCached = new DateTime(0L, DateTimeKind.Utc);
		cacheBlob.QueryInfo = GetQueryInfoForCurrentUser(category);
		cacheBlob.SortBy = string.Empty;
		List<Tuple<string, string>> sitesAndTidbits = GetSitesAndTidbits();
		if (sitesAndTidbits != null && sitesAndTidbits.Count != 0)
		{
			cacheBlob.Query = BuildQueryForSites(sitesAndTidbits);
		}
		ResultTableCollection value2 = null;
		cacheBlob.FillInQuery = string.Format(CultureInfo.InvariantCulture, "({0}) AND NOT(sitetemplate:POINTPUBLISHINGTOPIC OR sitetemplate:POINTPUBLISHINGPERSONAL OR webtemplate:POINTPUBLISHINGHUB) AND {1}", new object[2]
		{
			CategoryFilterStrings[1],
			"(NOT(sitetemplateid:21 OR webtemplate:SPSPERS OR webtemplate:APP))"
		});
		cacheBlob.FillInSortBy = "QLogClicks";
		ULS.SendTraceTag(17142531u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.VerboseEx, "FetchCachedBlobForCurrentUser: query {0}, fillin {1}", cacheBlob.Query, cacheBlob.FillInQuery);
		if (cacheBlob.Query == null)
		{
			cacheBlob.Query = "null";
			value2 = DoSearchQuery(cacheBlob.FillInQuery, cacheBlob.FillInSortBy, sitesV2: true);
		}
		else
		{
			string text = "defaultQueryGroup";
			string text2 = "fillinQueryGroup";
			Dictionary<string, ResultTableCollection> dictionary = null;
			try
			{
				SearchExecutor val = new SearchExecutor();
				dictionary = val.ExecuteQueries_Client(new string[2] { text, text2 }, (Query[])(object)new KeywordQuery[2]
				{
					GetQuery(cacheBlob.Query, cacheBlob.SortBy, trimDuplicates: false),
					GetQuery(cacheBlob.FillInQuery, cacheBlob.FillInSortBy, trimDuplicates: true)
				}, false);
				dictionary.TryGetValue(text, out value);
				dictionary.TryGetValue(text2, out value2);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17117904u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Unexpected, "FetchCachedBlobForCurrentUserV2: error - " + ex.ToString());
				return cacheBlob;
			}
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(17142532u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose, "Number of WebID returned for Recommended Sites: " + CountResults(value));
		}
		value = ReorderAndMerge(value, value2, sitesAndTidbits);
		if (value != null)
		{
			cacheBlob.Result = JsonUtility.SerializeToJson(value);
		}
		return cacheBlob;
	}

	internal CacheBlob FetchCachedBlobForRecentSites(ProjectDiscoveryCategory category)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		CacheBlob cacheBlob = new CacheBlob();
		cacheBlob.DateCached = new DateTime(0L, DateTimeKind.Utc);
		cacheBlob.QueryInfo = GetQueryInfoForCurrentUser(category);
		KeywordQuery val = new KeywordQuery(SPContext.Current.Web);
		((Query)val).QueryText = "((NOT contentclass:ExternalLink) AND (NOT ContentTypeId:0x010100F3754F12A9B6490D9622A01FE9D8F012*) AND (NOT ContentTypeId:0x010100DA3A7E6E3DB34DFF8FDEDE1F4EBAF95D*)) AND (NOT(sitetemplateid:21 OR webtemplate:SPSPERS OR webtemplate:APP))";
		((Query)val).ClientType = "ObjectModel1";
		((Query)val).RankingModelId = "0c77ded8-c3ef-466d-929d-905670ea1d72";
		((Query)val).RowLimit = 50;
		val.SelectProperties.Clear();
		QueryProperties queryProperties = ((Query)val).QueryProperties;
		queryProperties.BypassResultTypes = true;
		queryProperties.SourceId = new Guid("8413CD39-2156-4E00-B54D-11EFD9ABDB89");
		SetQueryPropertyValue(val, "GraphQuery", $"actor(me,OR(action:{1001},action:{1003}))");
		SetQueryPropertyValue(val, "GraphRankingModel", "{\"features\":[{\"function\":\"EdgeTime\"}]}");
		string[] selectProperties = _selectProperties;
		foreach (string value in selectProperties)
		{
			val.SelectProperties.Add(value);
		}
		val.SelectProperties.Add("WebId");
		val.SelectProperties.Add("SiteId");
		val.SelectProperties.Add("ServerRedirectedURL");
		string text = "defaultQueryGroup";
		Dictionary<string, ResultTableCollection> dictionary = null;
		ResultTableCollection value2 = null;
		try
		{
			SearchExecutor val2 = new SearchExecutor();
			dictionary = val2.ExecuteQueries_Client(new string[1] { text }, (Query[])(object)new KeywordQuery[1] { val }, false);
			if (!dictionary.TryGetValue(text, out value2))
			{
				return cacheBlob;
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(17142533u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose, "Number of WebID returned for Recent Sites: " + CountResults(value2));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16819607u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "GetRecentSites: error - " + ex.ToString());
			return cacheBlob;
		}
		List<Tuple<string, string>> list = CollectTidbitsForSites(value2);
		if (list.Count == 0)
		{
			return cacheBlob;
		}
		cacheBlob.Query = BuildQueryForSites(list);
		ResultTableCollection primaryResults = DoSearchQuery(cacheBlob.Query, string.Empty, sitesV2: true);
		ResultTableCollection val3 = ReorderAndMerge(primaryResults, null, list);
		if (val3 != null)
		{
			cacheBlob.Result = JsonUtility.SerializeToJson(val3);
		}
		return cacheBlob;
	}

	internal static bool IsSitesPageV2()
	{
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexSitesPageV2))
		{
			return false;
		}
		if (IsGraphEnabled())
		{
			return true;
		}
		return false;
	}

	private static List<Tuple<string, string>> CollectTidbitsForSites(ResultTableCollection result)
	{
		List<Tuple<string, string>> list = new List<Tuple<string, string>>();
		if (result != null)
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (ResultTable item in result.Filter("TableType", KnownTableTypes.RelevantResults))
			{
				foreach (DataRow resultRow in item.ResultRows)
				{
					string text = resultRow["WebId"] as string;
					string text2 = resultRow["SiteId"] as string;
					if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(text2))
					{
						continue;
					}
					string text3 = CreateWebsiteId(text, text2);
					if (hashSet.Add(text3))
					{
						string text4 = resultRow["ServerRedirectedURL"] as string;
						if (string.IsNullOrEmpty(text4))
						{
							text4 = resultRow["Path"] as string;
						}
						if (resultRow.Table.Columns.Contains("Edges"))
						{
							list.Add(new Tuple<string, string>(text3, GetTidbit(resultRow["Title"] as string, resultRow["Edges"] as string, text4)));
						}
						if (list.Count >= 10)
						{
							break;
						}
					}
				}
			}
		}
		return list;
	}

	private string BuildQueryForSites(List<Tuple<string, string>> tidbits)
	{
		StringBuilder stringBuilder = new StringBuilder("(");
		int num = 0;
		foreach (Tuple<string, string> tidbit in tidbits)
		{
			string item = tidbit.Item1;
			string[] array = SplitWebsiteId(item);
			if (stringBuilder.Length != 1)
			{
				stringBuilder.Append(" OR ");
			}
			stringBuilder.AppendFormat("((webID:{0} OR webID:{{{0}}}) AND (siteID:{1} OR siteID:{{{1}}}))", array[0], array[1]);
			num = checked(num + 1);
			if (num >= 10)
			{
				break;
			}
		}
		ULS.SendTraceTag(17142534u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose, "Number of WebID requested: " + num);
		stringBuilder.Append(") AND (" + CategoryFilterStrings[1] + ") AND (NOT sitetemplateid:21)");
		return stringBuilder.ToString();
	}

	private ResultTableCollection ReorderAndMerge(ResultTableCollection primaryResults, ResultTableCollection fillinResults, List<Tuple<string, string>> tidbits)
	{
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Expected O, but got Unknown
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Expected O, but got Unknown
		if (primaryResults == null && fillinResults == null)
		{
			return null;
		}
		DataTable dataTable = new DataTable();
		ResultTableCollection val = ((primaryResults != null) ? primaryResults : fillinResults);
		using (IEnumerator<ResultTable> enumerator = val.Filter("TableType", KnownTableTypes.RelevantResults).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				ResultTable current = enumerator.Current;
				dataTable = current.Table.Clone();
			}
		}
		dataTable.Columns.Add("Tidbit", typeof(string));
		Dictionary<string, DataRow> dictionary = new Dictionary<string, DataRow>(StringComparer.OrdinalIgnoreCase);
		checked
		{
			if (primaryResults != null)
			{
				foreach (ResultTable item2 in primaryResults.Filter("TableType", KnownTableTypes.RelevantResults))
				{
					foreach (DataRow resultRow in item2.ResultRows)
					{
						string webId = resultRow["WebID"] as string;
						string siteId = resultRow["SiteID"] as string;
						string key = CreateWebsiteId(webId, siteId);
						if (!dictionary.ContainsKey(key))
						{
							dictionary.Add(key, resultRow);
						}
					}
				}
				foreach (Tuple<string, string> tidbit in tidbits)
				{
					string item = tidbit.Item1;
					if (dictionary.ContainsKey(item))
					{
						dataTable.ImportRow(dictionary[item]);
						dataTable.Rows[dataTable.Rows.Count - 1]["Tidbit"] = tidbit.Item2;
					}
				}
			}
			if (fillinResults != null)
			{
				foreach (ResultTable item3 in fillinResults.Filter("TableType", KnownTableTypes.RelevantResults))
				{
					foreach (DataRow resultRow2 in item3.ResultRows)
					{
						string webId2 = resultRow2["WebID"] as string;
						string siteId2 = resultRow2["SiteID"] as string;
						string key2 = CreateWebsiteId(webId2, siteId2);
						if (!dictionary.ContainsKey(key2))
						{
							dataTable.ImportRow(resultRow2);
							dataTable.Rows[dataTable.Rows.Count - 1]["Tidbit"] = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "SitesPageTidbit_Organization", new object[0]));
						}
					}
				}
			}
			ResultTableCollection val2 = new ResultTableCollection();
			val2.Add(new ResultTable(dataTable, KnownTableTypes.RelevantResults, dataTable.Rows.Count, dataTable.Rows.Count, true, 0));
			return val2;
		}
	}

	private static bool IsTenantOptedOutOfGraph()
	{
		bool flag = false;
		if (SPContext.Current.SiteSubscription != null)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPContext.Current.SiteSubscription);
			if (!settings.TryGetProperty("GraphEnabled", ref flag))
			{
				flag = true;
			}
		}
		return !flag;
	}

	private static bool IsGraphEnabled()
	{
		try
		{
			if (SPContext.Current == null || SPContext.Current.SiteSubscription == null)
			{
				ULS.SendTraceTag(16791243u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "SPContext.Current OR SPContext.Current.SiteSubscription is null");
				return false;
			}
			if (!ServerApplication.IsSPO)
			{
				return false;
			}
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GraphQueryEnabled))
			{
				return false;
			}
			if (IsTenantOptedOutOfGraph())
			{
				return false;
			}
			UserProfile userProfile = null;
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
			userProfile = profileLoader.GetUserProfile();
			if (userProfile != null)
			{
				ProfileValueCollectionBase profileValueCollection = userProfile.GetProfileValueCollection("OfficeGraphEnabled");
				if (profileValueCollection != null && profileValueCollection.Count > 0 && profileValueCollection[0] != null)
				{
					return (bool)profileValueCollection[0];
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16791244u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "IsGraphEnabled: error - " + ex.ToString());
		}
		return false;
	}

	private string FetchStoredPropertyForCurrentUser(string key)
	{
		SPFolder propertyStorageFolder = PropertyStorageFolder;
		if (propertyStorageFolder == null)
		{
			return null;
		}
		Hashtable properties = propertyStorageFolder.Properties;
		if (properties == null)
		{
			ULS.SendTraceTag(1892627u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "FetchStoredPropertyForCurrentUser: failed to fetch users folder property bag");
			return null;
		}
		if (properties.ContainsKey(key))
		{
			return properties[key] as string;
		}
		return null;
	}

	private static string AdjustKeyword(string keyword)
	{
		if (keyword == null)
		{
			return keyword;
		}
		char[] separator = new char[13]
		{
			'(', ')', '-', '+', '=', '{', '}', '"', '"', ':',
			'<', '>', '＂'
		};
		string[] value = keyword.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		string text = string.Join(" ", value).Trim();
		if (text.Contains(" "))
		{
			text = '"' + text + '"';
		}
		if (text.Length > MaximumKeywordLength)
		{
			return null;
		}
		return text;
	}

	private static string AppendKeyword(string keyword, string keywords, int usedCharacters)
	{
		string result = keywords;
		if (keywords.Length > 1)
		{
			keywords += " OR ";
		}
		keywords += keyword;
		if (checked(keywords.Length + usedCharacters) >= MaximumQueryLength)
		{
			return result;
		}
		return keywords;
	}

	private string[] GetAcceptedTagsForCurrentUser(int remainingTagsCount, string kind, ref bool tagsExist)
	{
		UserProfile currentUserProfile = CurrentUserProfile;
		UserProfileValueCollection userProfileValueCollection = null;
		List<string> list = new List<string>();
		if (currentUserProfile == null)
		{
			return list.ToArray();
		}
		try
		{
			userProfileValueCollection = currentUserProfile[kind];
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(374945u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose, "GetAcceptedTagsForCurrentUser - exception from column fetch: " + ex.ToString());
		}
		if (userProfileValueCollection == null)
		{
			return list.ToArray();
		}
		foreach (string item in userProfileValueCollection)
		{
			tagsExist = true;
			if (remainingTagsCount != 0)
			{
				string text = AdjustKeyword(item);
				if (!string.IsNullOrWhiteSpace(text))
				{
					remainingTagsCount = checked(remainingTagsCount - 1);
					list.Add(text);
				}
				continue;
			}
			break;
		}
		return list.ToArray();
	}

	private string[] GetSuggestedTagsForCurrentUser(int remainingTagsCount, ref bool tagsExist)
	{
		UserProfile currentUserProfile = CurrentUserProfile;
		SuggestionManager suggestionManager = null;
		if (currentUserProfile == null)
		{
			return new string[0];
		}
		try
		{
			suggestionManager = currentUserProfile.Suggestions;
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(374947u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose, "GetSuggestedTagsForCurrentUser - exception fetching userProfile.Suggestions: " + ex.ToString());
			return new string[0];
		}
		if (suggestionManager == null)
		{
			ULS.SendTraceTag(374976u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "GetSuggestedTagsForCurrentUser - user profile has no suggestion manager");
			return new string[0];
		}
		Suggestion[] suggestions = suggestionManager.GetSuggestions(SuggestionType.Keyword, SuggestionStatus.Suggested);
		List<string> list = new List<string>();
		Suggestion[] array = suggestions;
		foreach (Suggestion suggestion in array)
		{
			tagsExist = true;
			if (remainingTagsCount == 0)
			{
				break;
			}
			string text = AdjustKeyword(suggestion.Value);
			if (!string.IsNullOrWhiteSpace(text))
			{
				list.Add(text);
				remainingTagsCount = checked(remainingTagsCount - 1);
			}
		}
		return list.ToArray();
	}

	internal bool StopFollowing(Uri uri)
	{
		if (uri == null || string.IsNullOrWhiteSpace(uri.ToString()))
		{
			ULS.SendTraceTag(1652120u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "StopFollowing: invalid url");
			return false;
		}
		ULS.SendTraceTag(2373378u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.VerboseEx, "StopFollowing: {0}", uri);
		UserProfile currentUserProfile = CurrentUserProfile;
		if (currentUserProfile == null)
		{
			ULS.SendTraceTag(1652121u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "StopFollowing: failed to find user profile");
			return false;
		}
		CheckFormDigestAndThrowOnFailure();
		FollowedContent followedContent = new FollowedContent(currentUserProfile);
		try
		{
			followedContent.StopFollowing(uri);
		}
		catch (FollowedContentException ex)
		{
			if (((SPException)ex).ErrorCode != 4)
			{
				ULS.SendTraceTag(2214094u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "StopFollowing: caught " + ((object)ex).ToString());
				return false;
			}
		}
		return true;
	}

	internal bool Follow(Uri uri)
	{
		if (uri == null || string.IsNullOrWhiteSpace(uri.ToString()))
		{
			ULS.SendTraceTag(1652123u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "Follow: invalid url");
			return false;
		}
		ULS.SendTraceTag(2373379u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.VerboseEx, "Follow: {0}", uri);
		UserProfile currentUserProfile = CurrentUserProfile;
		if (currentUserProfile == null)
		{
			ULS.SendTraceTag(1652124u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "Follow: failed to find user profile");
			return false;
		}
		CheckFormDigestAndThrowOnFailure();
		FollowedContent followedContent = new FollowedContent(currentUserProfile);
		FollowedItemData data = new FollowedItemData(new Dictionary<string, object>());
		try
		{
			followedContent.Follow(uri, data);
		}
		catch (FollowedContentException ex)
		{
			if (((SPException)ex).ErrorCode != 3)
			{
				ULS.SendTraceTag(2214095u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Medium, "Follow: caught " + ((object)ex).ToString());
				return false;
			}
		}
		return true;
	}

	private string[] GetFollowedUrlsForCurrentUser()
	{
		UserProfile currentUserProfile = CurrentUserProfile;
		if (currentUserProfile == null)
		{
			return new string[0];
		}
		if (PersonalSite == null)
		{
			return new string[0];
		}
		FollowedContent followedContent = new FollowedContent(currentUserProfile);
		FollowedItem[] array = new FollowedItem[0];
		try
		{
			array = followedContent.GetItems(FollowedContentQueryOptions.All, -1);
		}
		catch (SocialDataStoreException ex)
		{
			ULS.SendTraceTag(1070881u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose, "GetItems threw " + ((object)ex).ToString());
			return new string[0];
		}
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			string absoluteUri = array[i].Url.AbsoluteUri;
			array2[i] = absoluteUri;
			if (string.IsNullOrWhiteSpace(array2[i]))
			{
				ULS.SendTraceTag(877726u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose, "null followedItem location");
			}
		}
		return array2;
	}

	private ProjectDiscoveryQueryInfo GetQueryInfoForCurrentUser(ProjectDiscoveryCategory category)
	{
		string[] array = new string[0];
		string[] array2 = array;
		string[] array3 = array;
		int num = 6;
		string[] followedUrlsForCurrentUser = GetFollowedUrlsForCurrentUser();
		bool tagsExist = false;
		array2 = GetAcceptedTagsForCurrentUser(num, ProfileInterestTagsString, ref tagsExist);
		checked
		{
			array3 = GetSuggestedTagsForCurrentUser(num - array2.Length, ref tagsExist);
			array = GetAcceptedTagsForCurrentUser(num - array2.Length - array3.Length, ProfileExpertiseTagsString, ref tagsExist);
			bool queryInfoExists = tagsExist || followedUrlsForCurrentUser.Length > 0;
			ULS.SendTraceTag(2373380u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.VerboseEx, "GetQueryInfoForCurrentUser: tagsExist {0}, interests [{1}], suggested [{2}], expertise [{3}], followedUrls {4}", tagsExist, string.Join(" - ", array2), string.Join(" - ", array3), string.Join(" - ", array), followedUrlsForCurrentUser.Length);
			ProjectDiscoveryQueryInfo projectDiscoveryQueryInfo = new ProjectDiscoveryQueryInfo();
			projectDiscoveryQueryInfo.Category = category;
			projectDiscoveryQueryInfo.QueryInfoExists = queryInfoExists;
			projectDiscoveryQueryInfo.ExpertiseTags = array;
			projectDiscoveryQueryInfo.InterestTags = array2;
			projectDiscoveryQueryInfo.SuggestedTags = array3;
			projectDiscoveryQueryInfo.FollowedUrls = followedUrlsForCurrentUser;
			return projectDiscoveryQueryInfo;
		}
	}

	private static QueryType GetQueryTypeForQueryInfo(ProjectDiscoveryQueryInfo queryInfo, bool isFillIn)
	{
		QueryType queryType = QueryType.None;
		if (queryInfo.Category == ProjectDiscoveryCategory.Site)
		{
			queryType |= QueryType.Site;
		}
		if (queryInfo.ExpertiseTags.Length > 0 || queryInfo.SuggestedTags.Length > 0 || queryInfo.InterestTags.Length > 0)
		{
			queryType |= QueryType.Keywords;
		}
		if (queryInfo.FollowedUrls.Length > 0)
		{
			queryType |= QueryType.FollowedItems;
		}
		if (isFillIn)
		{
			queryType |= QueryType.FillIn;
		}
		return queryType;
	}

	private string GetQueryForQueryInfo(ProjectDiscoveryQueryInfo queryInfo, bool isFillIn, out string sortBy)
	{
		string newValue = "500";
		string newValue2 = "3";
		string newValue3 = CurrentUserProfile.DisplayName.ToString();
		string newValue4 = CurrentUserProfile.ID.ToString();
		string newValue5 = CategoryFilterStrings[(int)queryInfo.Category];
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		QueryType queryTypeForQueryInfo = GetQueryTypeForQueryInfo(queryInfo, isFillIn);
		string text5 = QueryTemplates[(int)queryTypeForQueryInfo];
		sortBy = SortTemplates[(int)queryTypeForQueryInfo];
		if (string.IsNullOrEmpty(text5))
		{
			sortBy = null;
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(text5);
		stringBuilder.Replace("{tc}", newValue5);
		stringBuilder.Replace("{vr}", newValue2);
		stringBuilder.Replace("{mb}", newValue3);
		stringBuilder.Replace("{fr}", newValue4);
		stringBuilder.Replace("{cb}", newValue);
		checked
		{
			int num = stringBuilder.ToString().Count((char c) => c == '{') * 4;
			int num2 = stringBuilder.Length - num;
			List<string> list = new List<string>(queryInfo.ExpertiseTags);
			list.AddRange(queryInfo.InterestTags);
			list.AddRange(queryInfo.SuggestedTags);
			if (text5.Contains("{rf}"))
			{
				bool flag = text5.Contains("{r2}");
				string[] followedUrls = queryInfo.FollowedUrls;
				foreach (string text6 in followedUrls)
				{
					text = AppendKeyword(RecommendedForManagedProperty + "\"" + text6 + "\"", text, num2 + text2.Length);
					if (flag)
					{
						text2 = AppendKeyword(RecommendedForManagedProperty + "\"" + text6 + "\"", text2, num2 + text.Length);
					}
				}
				num2 += text.Length;
				num2 += text2.Length;
			}
			if (text5.Contains("{kw}"))
			{
				bool flag2 = text5.Contains("{k2}");
				foreach (string item in list)
				{
					text3 = AppendKeyword(item, text3, num2 + text4.Length);
					if (flag2)
					{
						text4 = AppendKeyword(item, text4, num2 + text3.Length);
					}
				}
				num2 += text3.Length;
				num2 += text4.Length;
			}
			stringBuilder.Replace("{rf}", text);
			stringBuilder.Replace("{r2}", text2);
			stringBuilder.Replace("{kw}", text3);
			stringBuilder.Replace("{k2}", text4);
			string text7 = " XRANK(cb={cb}) ()";
			text7 = text7.Replace("{cb}", newValue);
			stringBuilder.Replace(text7, "");
			return stringBuilder.ToString();
		}
	}

	internal static string GetCategoryStringFromPage(Page page)
	{
		if (page != null && page.Request != null)
		{
			string category = page.Request.Params.Get(CategoryUrlArgument);
			return VerifyCategoryString(category);
		}
		return null;
	}

	internal static string VerifyCategoryString(string category)
	{
		string result = CategoryStrings[1];
		if (string.IsNullOrEmpty(category))
		{
			return result;
		}
		for (int i = 0; i < _categoryStrings.Length; i = checked(i + 1))
		{
			if (category.Equals(_categoryStrings[i], StringComparison.CurrentCultureIgnoreCase))
			{
				return _categoryStrings[i];
			}
		}
		return result;
	}

	internal static string GetDescriptionResourceForMode(ProjectDisplayMode mode)
	{
		return string.Format(CultureInfo.InvariantCulture, DescriptionResourceString, new object[1] { mode.ToString() });
	}

	internal static string GetTitleResourceForModeAndCategory(ProjectDisplayMode mode, string categoryName)
	{
		return string.Format(CultureInfo.InvariantCulture, TitleResourceString, new object[2]
		{
			mode.ToString(),
			categoryName
		});
	}

	internal static string GetDescriptionForMode(ProjectDisplayMode mode)
	{
		string descriptionResourceForMode = GetDescriptionResourceForMode(mode);
		return SPUtility.GetLocalizedString(descriptionResourceForMode, (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
	}

	internal static string GetTitleForModeAndCategory(ProjectDisplayMode mode, string categoryName)
	{
		string titleResourceForModeAndCategory = GetTitleResourceForModeAndCategory(mode, categoryName);
		return SPUtility.GetLocalizedString(titleResourceForModeAndCategory, (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
	}

	internal static ProjectDiscoveryCategory GetCategoryFromString(string input)
	{
		ProjectDiscoveryCategory result = ProjectDiscoveryCategory.Site;
		if (string.IsNullOrEmpty(input))
		{
			return result;
		}
		for (int i = 0; i < _categoryStrings.Length; i = checked(i + 1))
		{
			if (input.Equals(_categoryStrings[i], StringComparison.CurrentCultureIgnoreCase))
			{
				return (ProjectDiscoveryCategory)i;
			}
		}
		return result;
	}

	private static string GetGraphQuery()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"and(actor(me,action:{1021}),actor(me,or(action:{1021},action:{1036},action:{1037},action:{1039},action:{1052}");
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebExternalContent))
		{
			stringBuilder.Append(string.Format(",action:{0}", "1048"));
		}
		stringBuilder.Append(")))");
		return stringBuilder.ToString();
	}

	private static string GetGraphRankingModel()
	{
		return $"action:{1021},weight:1,edgeFunc:weight,mergeFunc:max";
	}
}
