using System;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

public static class SearchProvisionUtils
{
	private struct Node
	{
		public readonly string Url;

		public readonly string TitleResourceKey;

		public Node(LocStringId titleResource, string url)
		{
			Url = url;
			TitleResourceKey = titleResource.ToString();
		}
	}

	internal static class QueryExpressions
	{
		private const string ContentTypeIdManagedPropertyName = "ContentTypeId";

		private const string FileExtensionManagedPropertyName = "SecondaryFileExtension";

		private const string WebTemplatePropertyName = "WebTemplate";

		private const string MicroBlogTypePropertyName = "MicroBlogType";

		internal static string VideoQueryTransform => string.Format(CultureInfo.InvariantCulture, "{0} {1} {2} {3}", "{searchTerms?}", "{?path:{Scope}}", "{?owstaxIdMetadataAllTagsInfo:{Tag}}", GetCombinedVideoExpression());

		internal static string ConversationsQueryTransform => string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
		{
			"{searchTerms?}",
			GetCombinedConversationsExpression()
		});

		private static string GetVideoFileExpression()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("(");
			string[] video = SearchAdminUtils.FileExtensions.Video;
			foreach (string text in video)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}={1}", new object[2]
				{
					"SecondaryFileExtension",
					text.ToLowerInvariant()
				});
				if (!text.Equals(SearchAdminUtils.FileExtensions.Video[SearchAdminUtils.FileExtensions.Video.Length - 1], StringComparison.OrdinalIgnoreCase))
				{
					stringBuilder.Append(" OR ");
				}
			}
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		private static string GetCombinedVideoExpression()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("(");
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}*", new object[2] { "ContentTypeId", "0x0120D520A808" }));
			stringBuilder.Append(" OR ");
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}*", new object[2] { "ContentTypeId", "0x010100F3754F12A9B6490D9622A01FE9D8F012" }));
			stringBuilder.Append(" OR ");
			stringBuilder.Append(GetVideoFileExpression());
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		private static string GetCombinedConversationsExpression()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("(");
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { "MicroBlogType", 2 }));
			stringBuilder.Append(" OR ");
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { "MicroBlogType", 4 }));
			stringBuilder.Append(" OR ");
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}*", new object[2]
			{
				"ContentTypeId",
				SearchAdminUtils.ContentTypeIds.Discussion
			}));
			stringBuilder.Append(" OR ");
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}*", new object[2]
			{
				"ContentTypeId",
				SearchAdminUtils.ContentTypeIds.Reply
			}));
			stringBuilder.Append(" OR ");
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2] { "WebTemplate", "COMMUNITY" }));
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}
	}

	public const string SearchNavTermSetGroupName = "Search";

	public const int SearchRootId = 1040;

	public const string SearchNavProviderName = "SPNavigationProvider";

	internal const string SearchTerms = "{searchTerms?}";

	internal const string OptionalPath = "{?path:{Scope}}";

	internal const string OptionalAllTagsInfo = "{?owstaxIdMetadataAllTagsInfo:{Tag}}";

	internal const string OptionalContentTypeId = "{?ContentTypeId:{ContentTypeId}}";

	internal const string PeopleScope = "People:{User}";

	internal const string RecommendedforScope = "recommendedfor:{RecsURL}";

	internal const string KeywordQueryIdentifier = "(size=-1 {?OR {ListItem.Keyphrases}}) AND (NOT path:{ListItem.QuotedUrl})";

	internal const string KeywordQueryContentRestriction = "(ContentTypeId:0x01* AND NOT ContentTypeId:0x0120*)";

	internal const string OptionalContentRestriction = "(IsDocument:\"True\" OR contentclass:\"STS_ListItem\")";

	internal const string PictureContentTypeIdentifier = "(ContentTypeId:0x0101009148F5A04DDD49cbA7127AADA5FB792B00AADE34325A8B49cdA8BB4DB53328F214* OR ContentTypeId:0x010102*)";

	internal const string ArticlesContentTypeIdentifier = "ContentTypeId:0x010100C568DB52D9D0A14D9B2FDCC96666E9F2007948130EC3DB064584E219954237AF39*";

	internal const string DocumentsTypeIdentifier = "(FileExtension:doc OR FileExtension:docx OR FileExtension:xls OR FileExtension:xlsx OR FileExtension:ppt OR FileExtension:pptx OR FileExtension:pdf)";

	internal const string WikiContentTypeIdentifier = "(ContentTypeId:0x010100C568DB52D9D0A14D9B2FDCC96666E9F2007948130EC3DB064584E219954237AF39004C1F8B46085B4d22B1CDC3DE08CFFB9C* OR ContentTypeId:0x010108*)";

	private const string SearchCenterNavTermCustPropName = "SearchCenterNavTermId";

	private const string SearchCenterNavTermCustPropValue_AllResults = "AllResults";

	private const string SearchCenterNavTermCustPropValue_People = "People";

	private const string SearchCenterNavTermCustPropValue_Video = "Video";

	private const string SearchCenterNavTermCustPropValue_ReportAndData = "ReportAndData";

	private const string CustomSortOrderSeparator = ":";

	public static Guid GlobalSearchNavTermSetGUID_GenericSiteNavigation = new Guid("5ED9F9DA-F87C-4f97-BED8-587D5651DC83");

	public static Guid GlobalSearchNavTermSetGUID_MySiteNavigation = new Guid("55347571-36C0-4bec-A309-259C306813FF");

	public static Guid GlobalSearchNavTermSetGUID_CommunitySiteNavigation = new Guid("93556E24-926E-4279-9885-C3C015A05C31");

	internal static Guid GlobalSearchPeopleTermSetGUID_JobTitle = new Guid("386095D1-C68D-4C6D-B587-48DDAF1AECC9");

	internal static Guid GlobalSearchPeopleTermSetGUID_Department = new Guid("8ED8C9EA-7052-4C1D-A4D7-B9C10BFFEA6F");

	internal static Guid GlobalSearchPeopleTermSetGUID_Location = new Guid("B49F64B3-4722-4336-9A5C-56C326B344D4");

	internal static SiteMapNode SearchRootNode
	{
		get
		{
			SiteMapProvider siteMapProvider = null;
			try
			{
				siteMapProvider = SiteMap.Providers["SPNavigationProvider"];
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1979465u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "SearchRootNode: Failed getting nav provider {0}-{1}", ex.GetType(), ex.StackTrace);
			}
			return siteMapProvider?.FindSiteMapNodeFromKey(Convert.ToString(1040));
		}
	}

	internal static string ResolvePagesListName(SPWeb web)
	{
		string text = null;
		try
		{
			text = PageUtility.GetPagesListName(web);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(2377295u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, ex.ToString());
		}
		if (string.IsNullOrEmpty(text))
		{
			text = SPUtility.GetLocalizedString("$Resources:osrvcore,List_Pages_UrlName;", (string)null, web.Language);
			if (string.IsNullOrEmpty(text))
			{
				text = PageUtility.DefaultPagesListName;
			}
		}
		return text;
	}

	internal static void ProvisionSearchCenterOOBNavNodes(SPWeb web)
	{
		Node[] childrenData = new Node[3]
		{
			new Node(LocStringId.Nav_All_Results, SPUrlUtility.CombineUrl(ResolvePagesListName(web), "results.aspx")),
			new Node(LocStringId.Nav_People, SPUrlUtility.CombineUrl(ResolvePagesListName(web), "peopleresults.aspx")),
			new Node(LocStringId.Nav_Conversations, SPUrlUtility.CombineUrl(ResolvePagesListName(web), "conversationresults.aspx"))
		};
		ProvisionSearchCenterNodesInternal(web, childrenData);
	}

	internal static void ProvisionSearchCenterVideoNavNode(SPWeb web)
	{
		Node[] childrenData = new Node[1]
		{
			new Node(LocStringId.Nav_Videos, SPUrlUtility.CombineUrl(ResolvePagesListName(web), "videoresults.aspx"))
		};
		ProvisionSearchCenterNodesInternal(web, childrenData);
	}

	internal static void ProvisionSearchCenterReportAndDataNavNode(SPWeb web)
	{
		Node[] childrenData = new Node[1]
		{
			new Node(LocStringId.Nav_ReportAndData, SPUrlUtility.CombineUrl(ResolvePagesListName(web), "reportsanddataresults.aspx"))
		};
		ProvisionSearchCenterNodesInternal(web, childrenData);
	}

	private static void ProvisionSearchCenterNodesInternal(SPWeb web, Node[] childrenData)
	{
		ULS.SendTraceTag(1979466u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ENTER {0}: SPWeb='{1}'.", "ProvisionSearchCenterNavNodesInternal", "<PII web.Url>");
		if (web != null)
		{
			SPNavigation navigation = web.Navigation;
			if (web.Navigation != null)
			{
				for (int i = 0; i < childrenData.Length; i++)
				{
					Node node = childrenData[i];
					ProvisionNode(web, navigation, node.TitleResourceKey, node.Url);
				}
				web.Update();
			}
			else
			{
				ULS.SendTraceTag(1979467u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Could not access web navigation OM");
			}
		}
		else
		{
			ULS.SendTraceTag(1979468u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Could not access current SPWeb object");
		}
		ULS.SendTraceTag(1979469u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "EXIT {0}: SPWeb='{1}'.", "ProvisionSearchCenterNavNodesInternal", "<PII web.Url>");
	}

	private static void ProvisionNode(SPWeb web, SPNavigation navigation, string titleResourceKey, string url)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		ULS.SendTraceTag(1979470u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ENTER {0}: SPWeb='{1}'.", "ProvisionNode", "<PII web.Url>");
		string stringByStringIdWithCultureInfo = StringResourceManager.GetStringByStringIdWithCultureInfo(titleResourceKey, web.UICulture);
		if (!string.IsNullOrEmpty(stringByStringIdWithCultureInfo))
		{
			ULS.SendTraceTag(1979471u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Creating node {0} with url {1}", "<PII title>", "<PII url>");
			try
			{
				SPNavigationNode val = new SPNavigationNode(stringByStringIdWithCultureInfo, $"$Resources:Microsoft.Office.Server.Search,{titleResourceKey};", url);
				if (val != null)
				{
					navigation.AddToSearchNav(val);
					val.Update();
				}
				ULS.SendTraceTag(1979472u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Finished creating node {0} with url {1}", "<PII title>", "<PII url>");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1979473u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed to provision node {0} with url {1}. Exception: {2}-{3}", "<PII title>", "<PII url>", ex.GetType(), ex.StackTrace);
			}
		}
		else
		{
			ULS.SendTraceTag(1979474u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Invalid title key for node with url {0}", "<PII url>");
		}
		ULS.SendTraceTag(1979475u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "EXIT {0}: SPWeb='{1}'.", "ProvisionNode", "<PII web.Url>");
	}
}
