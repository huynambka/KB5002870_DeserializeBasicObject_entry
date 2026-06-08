using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using Microsoft.Office.Server.Utilities;
using Microsoft.Search.Server;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("0d7c00b4-d0c1-4042-886c-58675aeb8594")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:DataResultBase")]
public abstract class DataResultBase : WebPartLoc
{
	internal const string m_csQTMapAccount = "mapAccount";

	internal const string m_csHrefTitleText = "HrefTitle";

	internal const string m_strObjURI = "urn:schemas-microsoft-com:sharepoint:portal:objectid";

	internal const string m_strAuthorObjURI = "";

	internal const string m_strHrefURI = "DAV:href";

	internal const string m_strDisplayNameURI = "DAV:displayname";

	internal const string m_strContentClassURI = "DAV:contentclass";

	internal const string m_strLastModifiedURI = "DAV:getlastmodified";

	internal const string m_strCreationTimeURI = "DAV:creationdate";

	internal const string m_strSqlCreationTimeURI = "CreationDate";

	internal const string m_strIsCollectionURI = "DAV:iscollection";

	internal const string m_strTitleURI = "urn:schemas.microsoft.com:fulltextqueryinfo:displaytitle";

	internal const string m_strAuthorURI = "urn:schemas-microsoft-com:office:office#Author";

	internal const string m_strDescriptionURI = "urn:schemas.microsoft.com:fulltextqueryinfo:description";

	internal const string m_strRankURI = "urn:schemas.microsoft.com:fulltextqueryinfo:rank";

	internal const string m_strSiteNameURI = "urn:schemas.microsoft.com:fulltextqueryinfo:sitename";

	internal const string m_strIsocumentURI = "urn:schemas.microsoft.com:sharepoint:portal:isdocument";

	internal const string m_strIsDocument = "isdocument";

	internal const string m_strProfileWorkPhoneURI = "urn:schemas-microsoft-com:sharepoint:portal:profile:WorkPhone";

	internal const string m_strProfileWorkEmailURI = "urn:schemas-microsoft-com:sharepoint:portal:profile:WorkEmail";

	internal const string m_strProfileSipAddressURI = "urn:schemas-microsoft-com:sharepoint:portal:profile:SipAddress";

	internal const string m_strProfileTitleURI = "urn:schemas-microsoft-com:sharepoint:portal:profile:Title";

	internal const string m_strProfileDepartmentURI = "urn:schemas-microsoft-com:sharepoint:portal:profile:Department";

	internal const string m_strProfileAboutMeURI = "urn:schemas-microsoft-com:sharepoint:portal:profile:AboutMe";

	internal const string m_strProfilePreferredNameURI = "urn:schemas-microsoft-com:sharepoint:portal:profile:PreferredName";

	internal const string m_strPortalObjectIDURI = "urn:schemas-microsoft-com:sharepoint:portal:objectid";

	internal const string m_strNone = "None";

	internal const string m_strUnknown = "Unknown";

	internal const string m_strResultLinkId = "_t";

	internal const int QrhUseDataStorage = 0;

	internal const int QrhUseDataSet = 1;

	internal const int QrhUseDataTable = 2;

	internal const int QrhUseDataRowArrayList = 3;

	public const int WssStylePagingControl = 0;

	public const int TextAdvancedPagingControl = 1;

	public const int DropDownAdvancedPagingControl = 2;

	public const int NoAdvancedPagingControl = 3;

	internal static string m_csLocExpandLinkLabel = SearchCommon.GetLocResourceString(LocStringId.QueryBase_GroupExpandLink_Label);

	internal static string m_csLocCollapseLinkLabel = SearchCommon.GetLocResourceString(LocStringId.QueryBase_GroupCollapseLink_Label);

	internal static string m_csLocSeeFullListLabel = SearchCommon.GetLocResourceString(LocStringId.QueryBase_SeeFullList_Label);

	internal static string m_csLocWhereIsVerb = SearchCommon.GetLocResourceString(LocStringId.QueryBase_SearchQuerySummaryWherePartEqual_Text);

	internal static string m_csLocSummaryWherePartText = SearchCommon.GetLocResourceString(LocStringId.QueryBase_SearchQuerySummaryWherePart_Text);

	internal static string m_csLocSummaryWherePartTextWithoutWhere = SearchCommon.GetLocResourceString(LocStringId.QueryBase_SearchQuerySummaryWherePartWithoutWhere_Text);

	internal static string m_csEncodedLocAddToContactLinksLabel = SPHttpUtility.HtmlEncode(SearchCommon.GetLocResourceString(LocStringId.QuickLinks_AddToContacts_Text));

	internal static string m_csEncodedLocAddToQuickLinksLabel = SPHttpUtility.HtmlEncode(SearchCommon.GetLocResourceString(LocStringId.QuickLinks_AddTo_Text));

	internal static string m_csEncodedLocMoreInfoLabel = SPHttpUtility.HtmlEncode(SearchCommon.GetLocResourceString(LocStringId.QueryBase_MoreInfoAction_Label));

	internal static string m_csLocDocumentGroupTypeTitle = SearchCommon.GetLocResourceString(LocStringId.QueryBase_DocumentGroupTypeTitle_Label);

	internal static string m_csLocPeopleGroupTitle = SearchCommon.GetLocResourceString(LocStringId.QueryBase_PeopleGroupTitle_Label);

	internal bool m_bExpandAll;

	internal bool m_bShowDetail;

	internal string m_strGroupByNoneKey;

	internal Control m_ctrlManagementToolBar;

	internal LiteralControl m_ctrlResultList;

	internal DataResultBase m_DataResultBase;

	internal SiteInfo m_si;

	internal string m_strCurrentSortBy = string.Empty;

	internal string m_strCurrentRowUrl;

	internal string m_strCurrentRowCrawledUrl;

	internal string m_strCurrentRowUrlForAttributeValueUrl;

	internal string m_strCurrentRowUrlForClientGet;

	internal string m_strCurrentRowUrlForClientPost;

	internal string m_strCurrentRowContentClass;

	internal string m_strWhoFiredEventHiddenCtrlName;

	internal string m_strWhoFiredEvent;

	internal string[] m_rgColumnURIs;

	internal string[] m_rgColumnDisplayNames;

	internal string[] m_rgColumnWidths;

	internal string m_strGroupExpandCollapse;

	internal string m_strSelectedGroupByCookieName;

	internal string m_strShowHideDetailCookieName;

	internal string m_strExpandCollapseAllCookieName;

	internal string m_strShowHideDetailCtrlName;

	internal string m_strScriptNameOnExpandCollapseAll;

	internal string m_strScriptNameOnShowHideDetailCheckBox;

	internal bool m_bRestartPaging;

	internal bool m_bSupportTrimMatchingItemsToStart;

	internal QueryUIError m_error;

	internal string m_strSortByListBoxCtrlName;

	internal string m_strSortByColumnTitleHiddenCtrlName;

	internal string m_strScriptNameOnChangeSortBy;

	internal string m_strScriptNameOnClickColumnTitle;

	internal string m_strGroupByListBoxCtrlName;

	internal string m_strGroupByHiddenCtrlName;

	internal string m_strScriptNameOnChangeGroupBy;

	internal string m_strGroupExpandCollapseHiddenCtrlName;

	internal string m_strExpandAllHiddenCtrlName;

	internal string m_strScriptNameOnToggleGroupMoreOrLess;

	internal string m_strCurrentGroupByKey;

	internal string m_strBrowsedPageInfoHiddenCtrlName;

	internal string m_strBrowsedPageInfo;

	internal string m_strScriptNameOnPageToNext;

	internal string m_strScriptNameOnPageToPrevious;

	internal string m_strScriptNameOnDirectPageToTextbox;

	internal string m_strScriptNameOnDirectPageToDropDown;

	internal string m_strShowHideDetailLabelName;

	internal string m_str2ndRowShowHideClass;

	internal string m_strShowHideDetailHiddenCtrlName;

	internal string m_strScriptNameActionsMenu;

	internal string m_strCurrentRowTrId;

	internal int m_nTotalGroupNumber;

	internal int m_curPageNumber;

	internal int m_startRowsOfCurrentPage;

	internal int m_endRowsOfCurrentPage;

	internal int m_startRowsForIssueQuery;

	internal bool m_bHasMoreResults;

	internal bool m_bNeedGroupBy;

	internal bool m_bcurSortbyDesc;

	internal bool IsFirefox;

	internal bool IsIE;

	internal bool IsIE5Plus;

	internal bool IsIE55Plus;

	internal bool IsNS7Plus;

	internal PropertyParser ppsr;

	internal DataStorage m_dataStorage;

	internal object m_objQueryHandle;

	internal object m_objQueryResults;

	internal object m_objQueryResultsTable;

	internal TimeSpan m_queryDuration;

	internal string OtherColumnStyleClassWhenNoSeparator = "class=\"ms-vb ms-srchAlignTop\"";

	internal string ImageColumnStyleOverride = string.Empty;

	private string[] m_rgSpacingStyle;

	private ArrayList m_rgGroupByKeys;

	private ArrayList m_rgSortByKeys;

	private bool[] m_bColumnDefaultSortByDesc;

	private Hashtable m_htGroupBy;

	private Hashtable m_htSortBy;

	private string m_strSecionSeparatorTemplate;

	protected bool OutOfContext;

	protected bool IsAdminContextOnly;

	private int _ReturnedDataType = 1;

	private int _RowHeight = -1;

	protected int _GroupColumns = 1;

	private bool _UseAlternatingColors;

	private string _AlternatingCssClass = "ms-alternating";

	private string _ResultListID = "SPSQRB";

	private int _MaxMatchingItemsNumber = 50;

	private bool _FixLayout = true;

	private bool _OnlyShowUpUnderPortalSite;

	private bool _ShouldFullCheckUrl = true;

	private bool _ShouldEncodeUrlBasePath;

	private int _MaxGroupPreviewNum = 1;

	private int _BufMinAllocSize = 100;

	private int _BufAllocForEachItem = 100;

	private bool _ShowRankForEachItem;

	internal bool ShouldReSortGroupBeforeRender;

	private bool _GetHrefOnClient;

	private bool _CaseSensitiveForGrouping;

	private bool _IncludeManagementControls = true;

	private bool _SupportSortBy = true;

	private bool _SupportPaging = true;

	private int _AdvancedPagingControlMode;

	private bool _SupportSearchSummary = true;

	private bool _SupportGroupBy = true;

	private bool _EnableGroupTypeInGroupbyTitle = true;

	private bool _SupportQueryTime = true;

	private bool _SupportShowHideDetail = true;

	private bool _SupportExpandCollapseAll;

	private string _LastColumnAlign = string.Empty;

	private string _GroupByList = string.Empty;

	private string _DefaultGroupBy = string.Empty;

	private string _GroupFooterAlignment = "left";

	private int _TopPadding = 3;

	private string _SortByList = string.Empty;

	private string _DefaultSortBy = string.Empty;

	private int _ColumnNumberForEachItem = 3;

	private int _TotalColumnNumber = -1;

	private string _FirstColumnStyleClassWhenNoSeparator = "ms-vb";

	private string _DataColumnURISchema = string.Empty;

	internal int m_nSchemaColums;

	private string _ColumnURIs = string.Empty;

	private string _ColumnDisplayNames = string.Empty;

	private string _ColumnWidths = string.Empty;

	private bool _SupportHtmlIDForEachColumn;

	private string _TextForNoResults = "";

	private string _TextForEmptyGroupTitle = SearchCommon.GetLocResourceString(LocStringId.QueryBase_EmptyGroupTitle_Text);

	private int _RowNumberForEachItem = 2;

	private bool _SupportGroupIcon;

	private bool _SupportActionsMenu;

	private bool _OpenNewWindowForMatchingItems;

	private int _SpacingStyleSheetID;

	private bool _DefaultShowDetail = true;

	private bool _DefaultExpandAll;

	private bool _EnableSmartGrouping;

	private bool _RenderRowSeparatorAfterTheGroupTitle;

	private bool _SupportRowSeparator = true;

	private bool _RenderActionMenuOnGroupTitle;

	private int _ColSpanNumberForGroupTitle = -1;

	private bool _EnableQueryLogging;

	private bool _EnableSQLCommandLogging;

	private bool _SupportItemIcon = true;

	private string _IconColumnWidth = "";

	private bool _IsItemIconClickable;

	private string m_ExpandGroupString = m_csLocExpandLinkLabel;

	private string m_CollapseGroupString = m_csLocCollapseLinkLabel;

	private StringBuilderCache m_StringBuilderBuffer = new StringBuilderCache();

	private static object m_mutexHugeStringBuilderBuffer = new object();

	private static ArrayList m_rgHugeStringBuilderBuffer;

	protected bool UseHugeStringBuilderBuffer;

	private int m_iPrivateCounter;

	internal int ReturnedDataType
	{
		get
		{
			return _ReturnedDataType;
		}
		set
		{
			_ReturnedDataType = value;
		}
	}

	internal int RowHeight
	{
		get
		{
			return _RowHeight;
		}
		set
		{
			_RowHeight = value;
		}
	}

	[Browsable(false)]
	public bool UseAlternatingColors
	{
		get
		{
			return _UseAlternatingColors;
		}
		set
		{
			_UseAlternatingColors = value;
		}
	}

	[Browsable(false)]
	public string AlternatingCssClass
	{
		get
		{
			return _AlternatingCssClass;
		}
		set
		{
			_AlternatingCssClass = value;
		}
	}

	[Browsable(false)]
	[DefaultValue("SPSQRB")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ResultListID
	{
		get
		{
			return _ResultListID;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				if (string.IsNullOrEmpty(((Control)(object)this).UniqueID))
				{
					_ResultListID = "SPSQRB";
				}
				else
				{
					_ResultListID = "S" + SearchCommon.HashString(((Control)(object)this).UniqueID);
				}
			}
			else
			{
				SearchCommon.ValidateResultListID(value);
				_ResultListID = value;
			}
		}
	}

	[DefaultValue(50)]
	[Resources("QueryResults_MaxItem_PropertyName", "Webpart__Custome_Property_Text", "QueryResults_MaxItem_PropertyDescription")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int MaxMatchingItemsNumber
	{
		get
		{
			return _MaxMatchingItemsNumber;
		}
		set
		{
			if (value > 0 && value < 1000)
			{
				_MaxMatchingItemsNumber = value;
			}
			else
			{
				_MaxMatchingItemsNumber = 1000;
			}
		}
	}

	[DefaultValue(true)]
	[Resources("QueryResults_FixLayout_PropertyName", "Webpart__Custome_Property_Text", "QueryResults_FixLayout_PropertyDescription")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool FixLayout
	{
		get
		{
			return _FixLayout;
		}
		set
		{
			_FixLayout = value;
		}
	}

	internal bool OnlyShowUpUnderPortalSite
	{
		get
		{
			return _OnlyShowUpUnderPortalSite;
		}
		set
		{
			_OnlyShowUpUnderPortalSite = value;
		}
	}

	internal bool ShouldFullCheckUrl
	{
		get
		{
			return _ShouldFullCheckUrl;
		}
		set
		{
			_ShouldFullCheckUrl = value;
		}
	}

	internal bool ShouldEncodeUrlBasePath
	{
		get
		{
			return _ShouldEncodeUrlBasePath;
		}
		set
		{
			_ShouldEncodeUrlBasePath = value;
		}
	}

	internal int MaxGroupsNumber => MaxMatchingItemsNumber;

	[Browsable(false)]
	[DefaultValue(1)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int MaxGroupPreviewNum
	{
		get
		{
			return _MaxGroupPreviewNum;
		}
		set
		{
			if (value >= 0)
			{
				_MaxGroupPreviewNum = value;
			}
			else
			{
				_MaxGroupPreviewNum = MaxMatchingItemsNumber;
			}
		}
	}

	internal int BufMinAllocSize
	{
		get
		{
			return _BufMinAllocSize;
		}
		set
		{
			if (value >= 0)
			{
				_BufMinAllocSize = value;
			}
		}
	}

	internal int BufAllocForEachItem
	{
		get
		{
			return _BufAllocForEachItem;
		}
		set
		{
			if (value >= 0)
			{
				_BufAllocForEachItem = value;
			}
		}
	}

	[Browsable(false)]
	[DefaultValue(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowRankForEachItem
	{
		get
		{
			return _ShowRankForEachItem;
		}
		set
		{
			_ShowRankForEachItem = value;
		}
	}

	internal bool GetHrefOnClient
	{
		get
		{
			return _GetHrefOnClient;
		}
		set
		{
			_GetHrefOnClient = value;
		}
	}

	internal bool CaseSensitiveForGrouping
	{
		get
		{
			return _CaseSensitiveForGrouping;
		}
		set
		{
			_CaseSensitiveForGrouping = value;
		}
	}

	internal bool IncludeManagementControls
	{
		get
		{
			return _IncludeManagementControls;
		}
		set
		{
			_IncludeManagementControls = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool SupportSortBy
	{
		get
		{
			return _SupportSortBy;
		}
		set
		{
			_SupportSortBy = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool SupportPaging
	{
		get
		{
			return _SupportPaging;
		}
		set
		{
			_SupportPaging = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(3)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int AdvancedPagingControlMode
	{
		get
		{
			return _AdvancedPagingControlMode;
		}
		set
		{
			if (value > 3)
			{
				_AdvancedPagingControlMode = 0;
			}
			else
			{
				_AdvancedPagingControlMode = value;
			}
		}
	}

	internal virtual bool SupportSearchSummary
	{
		get
		{
			return _SupportSearchSummary;
		}
		set
		{
			_SupportSearchSummary = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool SupportGroupBy
	{
		get
		{
			return _SupportGroupBy;
		}
		set
		{
			_SupportGroupBy = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	internal bool EnableGroupTypeInGroupbyTitle
	{
		get
		{
			return _EnableGroupTypeInGroupbyTitle;
		}
		set
		{
			_EnableGroupTypeInGroupbyTitle = value;
		}
	}

	internal virtual bool SupportQueryTime
	{
		get
		{
			return _SupportQueryTime;
		}
		set
		{
			_SupportQueryTime = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public virtual bool SupportShowHideDetail
	{
		get
		{
			return _SupportShowHideDetail;
		}
		set
		{
			_SupportShowHideDetail = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool SupportExpandCollapseAll
	{
		get
		{
			return _SupportExpandCollapseAll;
		}
		set
		{
			_SupportExpandCollapseAll = value;
		}
	}

	internal string LastColumnAlign
	{
		get
		{
			return _LastColumnAlign;
		}
		set
		{
			_LastColumnAlign = value;
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string GroupByList
	{
		get
		{
			return _GroupByList;
		}
		set
		{
			_GroupByList = value;
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string DefaultGroupBy
	{
		get
		{
			return _DefaultGroupBy;
		}
		set
		{
			_DefaultGroupBy = value;
		}
	}

	internal string GroupFooterAlignment
	{
		get
		{
			return _GroupFooterAlignment;
		}
		set
		{
			_GroupFooterAlignment = value;
		}
	}

	internal int TopPadding
	{
		get
		{
			return _TopPadding;
		}
		set
		{
			_TopPadding = value;
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string SortByList
	{
		get
		{
			return _SortByList;
		}
		set
		{
			_SortByList = value;
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string DefaultSortBy
	{
		get
		{
			return _DefaultSortBy;
		}
		set
		{
			_DefaultSortBy = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(3)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int ColumnNumberForEachItem
	{
		get
		{
			return _ColumnNumberForEachItem;
		}
		set
		{
			_ColumnNumberForEachItem = value;
		}
	}

	internal int TotalColumnNumber
	{
		get
		{
			if (-1 != _TotalColumnNumber)
			{
				return _TotalColumnNumber;
			}
			_TotalColumnNumber = 2 + ColumnNumberForEachItem;
			if (SupportGroupIcon)
			{
				_TotalColumnNumber++;
			}
			if (!SupportItemIcon)
			{
				_TotalColumnNumber--;
			}
			return _TotalColumnNumber;
		}
	}

	internal int ColSpanBeforeFirstColumn
	{
		get
		{
			int num = 1;
			if (SupportGroupIcon)
			{
				num++;
			}
			if (SupportItemIcon)
			{
				num++;
			}
			return num;
		}
	}

	internal string HtmlTableCellBeforeFirstColumn => "<TD colspan=" + ColSpanBeforeFirstColumn.ToString(NumberFormatInfo.CurrentInfo) + "></TD>";

	internal string FirstColumnStyleClassWhenNoSeparator
	{
		get
		{
			return _FirstColumnStyleClassWhenNoSeparator;
		}
		set
		{
			_FirstColumnStyleClassWhenNoSeparator = value;
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string DataColumnURISchema
	{
		get
		{
			return _DataColumnURISchema;
		}
		set
		{
			_DataColumnURISchema = value;
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ColumnURIs
	{
		get
		{
			return _ColumnURIs;
		}
		set
		{
			_ColumnURIs = value;
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ColumnDisplayNames
	{
		get
		{
			return _ColumnDisplayNames;
		}
		set
		{
			_ColumnDisplayNames = value;
		}
	}

	[DefaultValue("")]
	[Resources("QueryResults_ColumnWidths_PropertyName", "Webpart__Custome_Property_Text", "QueryResults_ColumnWidths_PropertyDescription")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ColumnWidths
	{
		get
		{
			return _ColumnWidths;
		}
		set
		{
			_ColumnWidths = value;
		}
	}

	internal bool SupportHtmlIDForEachColumn
	{
		get
		{
			return _SupportHtmlIDForEachColumn;
		}
		set
		{
			_SupportHtmlIDForEachColumn = value;
		}
	}

	[DefaultValue("")]
	[Resources("QueryResults_TextForNoResults_PropertyName", "Webpart__Custome_Property_Text", "QueryResults_TextForNoResults_PropertyDescription")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string TextForNoResults
	{
		get
		{
			return _TextForNoResults;
		}
		set
		{
			_TextForNoResults = value;
		}
	}

	internal LocStringId LocIdForNoResults
	{
		set
		{
			TextForNoResults = GetLocResourceString(value);
		}
	}

	internal string TextForEmptyGroupTitle
	{
		get
		{
			return _TextForEmptyGroupTitle;
		}
		set
		{
			_TextForEmptyGroupTitle = value;
		}
	}

	internal LocStringId LocIdForEmptyGroupTitle
	{
		set
		{
			TextForEmptyGroupTitle = GetLocResourceString(value);
		}
	}

	[Browsable(false)]
	[DefaultValue(2)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public virtual int RowNumberForEachItem
	{
		get
		{
			return _RowNumberForEachItem;
		}
		set
		{
			if (value > 0)
			{
				_RowNumberForEachItem = value;
			}
		}
	}

	internal bool SupportGroupIcon
	{
		get
		{
			return _SupportGroupIcon;
		}
		set
		{
			_SupportGroupIcon = value;
		}
	}

	internal bool SupportActionsMenu
	{
		get
		{
			return _SupportActionsMenu;
		}
		set
		{
			_SupportActionsMenu = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool OpenNewWindowForMatchingItems
	{
		get
		{
			return _OpenNewWindowForMatchingItems;
		}
		set
		{
			_OpenNewWindowForMatchingItems = value;
		}
	}

	internal int SpacingStyleSheetID
	{
		get
		{
			return _SpacingStyleSheetID;
		}
		set
		{
			if (value >= 0)
			{
				_SpacingStyleSheetID = value;
			}
		}
	}

	internal bool DefaultShowDetail
	{
		get
		{
			return _DefaultShowDetail;
		}
		set
		{
			_DefaultShowDetail = value;
		}
	}

	internal bool DefaultExpandAll
	{
		get
		{
			return _DefaultExpandAll;
		}
		set
		{
			_DefaultExpandAll = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool EnableSmartGrouping
	{
		get
		{
			return _EnableSmartGrouping;
		}
		set
		{
			_EnableSmartGrouping = value;
		}
	}

	internal bool RenderRowSeparatorAfterTheGroupTitle
	{
		get
		{
			return _RenderRowSeparatorAfterTheGroupTitle;
		}
		set
		{
			_RenderRowSeparatorAfterTheGroupTitle = value;
		}
	}

	internal virtual bool SupportRowSeparator
	{
		get
		{
			return _SupportRowSeparator;
		}
		set
		{
			_SupportRowSeparator = value;
		}
	}

	internal bool RenderActionMenuOnGroupTitle
	{
		get
		{
			return _RenderActionMenuOnGroupTitle;
		}
		set
		{
			_RenderActionMenuOnGroupTitle = value;
		}
	}

	internal int ColSpanNumberForGroupTitle
	{
		get
		{
			return _ColSpanNumberForGroupTitle;
		}
		set
		{
			_ColSpanNumberForGroupTitle = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool EnableQueryLogging
	{
		get
		{
			return _EnableQueryLogging;
		}
		set
		{
			_EnableQueryLogging = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool EnableSQLCommandLogging
	{
		get
		{
			return _EnableSQLCommandLogging;
		}
		set
		{
			_EnableSQLCommandLogging = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool SupportItemIcon
	{
		get
		{
			return _SupportItemIcon;
		}
		set
		{
			_SupportItemIcon = value;
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	internal virtual string IconColumnWidth
	{
		get
		{
			if (string.IsNullOrEmpty(_IconColumnWidth))
			{
				if (SupportRowSeparator)
				{
					return "23px";
				}
				return "17px";
			}
			return _IconColumnWidth;
		}
		set
		{
			_IconColumnWidth = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool IsItemIconClickable
	{
		get
		{
			return _IsItemIconClickable;
		}
		set
		{
			_IsItemIconClickable = value;
		}
	}

	[Browsable(false)]
	public string ExpandGroupString
	{
		get
		{
			return m_ExpandGroupString;
		}
		set
		{
			m_ExpandGroupString = value;
		}
	}

	[Browsable(false)]
	public string CollapseGroupString
	{
		get
		{
			return m_CollapseGroupString;
		}
		set
		{
			m_CollapseGroupString = value;
		}
	}

	private void ParseSortBy()
	{
		if (!SupportSortBy)
		{
			m_rgSortByKeys = null;
			m_htSortBy = new Hashtable();
			return;
		}
		string strCurrentSortBy = string.Empty;
		if (((Control)(object)this).Page.Request.Form[m_strSortByColumnTitleHiddenCtrlName] != null)
		{
			strCurrentSortBy = ((Control)(object)this).Page.Request.Form[m_strSortByColumnTitleHiddenCtrlName];
		}
		ppsr.ParseAndProcessSortBy(SortByList, ref _DefaultSortBy, out m_htSortBy, out m_rgSortByKeys);
		m_strCurrentSortBy = strCurrentSortBy;
		if (string.IsNullOrEmpty(m_strCurrentSortBy))
		{
			m_strCurrentSortBy = DefaultSortBy;
			if (string.IsNullOrEmpty(m_strCurrentSortBy) && m_rgSortByKeys.Count > 0 && m_htSortBy.Count > 0)
			{
				m_strCurrentSortBy = m_htSortBy[m_rgSortByKeys[0]].ToString();
			}
		}
		m_bcurSortbyDesc = m_strCurrentSortBy.IndexOf(" DESC") >= 0;
	}

	private Hashtable ParseAvailableGroupBy(out ArrayList strGroupByKeys)
	{
		if (!SupportGroupBy)
		{
			strGroupByKeys = null;
			return new Hashtable();
		}
		return ppsr.ParseAvailableGroupBy(GroupByList, ref _DefaultGroupBy, out strGroupByKeys);
	}

	internal string GetLocResourceString(LocStringId lsid)
	{
		return ppsr.GetLocResourceString(lsid);
	}

	internal virtual string RealizeResourceIDs(string strNeedReplace)
	{
		return ppsr.RealizeResourceIDs(strNeedReplace);
	}

	public DataResultBase()
	{
		ppsr = new PropertyParser();
		m_error = new QueryUIError();
		((WebPart)this).UseDefaultStyles = false;
	}

	internal string AppendTypeNameWebpart(string str)
	{
		return str + SearchCommon.HashString(((object)this).GetType().ToString());
	}

	internal string PrefixPartSpecificID(string str)
	{
		return SearchCommon.MakePartSpecificID(ResultListID, str);
	}

	internal string GenerateHtmlElementID(string strID)
	{
		return SearchCommon.MakePartSpecificID(ResultListID, strID);
	}

	private void ResetAllPageInfo()
	{
		m_curPageNumber = 0;
		m_strBrowsedPageInfo = "0";
		m_startRowsOfCurrentPage = 0;
		m_startRowsForIssueQuery = 0;
		m_endRowsOfCurrentPage = MaxMatchingItemsNumber - 1;
		m_strGroupExpandCollapse = new string(m_bExpandAll ? '1' : '0', MaxGroupsNumber);
	}

	protected StringBuilder AcquireStringBuilder(int size)
	{
		return m_StringBuilderBuffer.AcquireStringBuilder(size);
	}

	protected void ReleaseStringBuilder(StringBuilder sbReleased)
	{
		m_StringBuilderBuffer.ReleaseStringBuilder(sbReleased);
	}

	protected StringBuilder AcquireHugeStringBuilder(int size)
	{
		lock (m_mutexHugeStringBuilderBuffer)
		{
			if (m_rgHugeStringBuilderBuffer == null)
			{
				m_rgHugeStringBuilderBuffer = new ArrayList();
			}
			if (m_rgHugeStringBuilderBuffer.Count == 0)
			{
				return new StringBuilder(size);
			}
			StringBuilder stringBuilder = m_rgHugeStringBuilderBuffer[m_rgHugeStringBuilderBuffer.Count - 1] as StringBuilder;
			m_rgHugeStringBuilderBuffer.RemoveAt(m_rgHugeStringBuilderBuffer.Count - 1);
			stringBuilder.Length = 0;
			return stringBuilder;
		}
	}

	protected void ReleaseHugeStringBuilder(StringBuilder sbReleased)
	{
		lock (m_mutexHugeStringBuilderBuffer)
		{
			if (m_rgHugeStringBuilderBuffer == null)
			{
				m_rgHugeStringBuilderBuffer = new ArrayList();
			}
			m_rgHugeStringBuilderBuffer.Add(sbReleased);
		}
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		if (OutOfContext)
		{
			return;
		}
		DetermineTemplateMode();
		if (base.TemplateMode || (OnlyShowUpUnderPortalSite && !((WebPartLoc)this).UnderPortalSite) || m_error.IsFatal)
		{
			return;
		}
		InitSpacingHashTable();
		try
		{
			m_si = SiteInfo.GetSiteInfo();
		}
		catch
		{
			m_si = null;
		}
		IsIE = SearchCommon.IsBrowserIE(((Control)(object)this).Page.Request.Browser);
		IsIE5Plus = SearchCommon.IsIE5Plus(((Control)(object)this).Page.Request.Browser);
		IsIE55Plus = SearchCommon.IsIE55Plus(((Control)(object)this).Page.Request.Browser);
		IsNS7Plus = SearchCommon.IsBrowserNS7Plus(((Control)(object)this).Page.Request.Browser);
		IsFirefox = SearchCommon.IsFirefox(((Control)(object)this).Page.Request.Browser);
		try
		{
			m_strSecionSeparatorTemplate = "<tr><td></td><td colspan=\"_COLSPAN_\" height=\"_HEIGHT_\" class=\"__STYLECLASS__\" style=\"padding-bottom:0px;padding-top:0px\"><img alt=\"hr\" src=\"" + SearchCommon.EncodeTrustedAttributeValueUrl(SafeGetResourceFileUrl((ResourceFileContext)3, "blank.gif")) + "\" width=\"1\" height=\"_HEIGHT_\"></td><td></td></tr>";
			m_strSelectedGroupByCookieName = PrefixPartSpecificID(AppendTypeNameWebpart("spsSelectedGroupBy"));
			m_strShowHideDetailCookieName = PrefixPartSpecificID(AppendTypeNameWebpart("spsShowHideDetail"));
			m_strExpandCollapseAllCookieName = PrefixPartSpecificID(AppendTypeNameWebpart("spsExpandCollapseAll"));
			m_strSortByListBoxCtrlName = PrefixPartSpecificID("spssSBL");
			m_strGroupByListBoxCtrlName = PrefixPartSpecificID("spssGBL");
			m_strWhoFiredEventHiddenCtrlName = PrefixPartSpecificID("spssWFEH");
			if (((Control)(object)this).Page.Request.Form[m_strWhoFiredEventHiddenCtrlName] != null)
			{
				m_strWhoFiredEvent = ((Control)(object)this).Page.Request.Form[m_strWhoFiredEventHiddenCtrlName];
			}
			else
			{
				m_strWhoFiredEvent = "Init";
			}
			m_strBrowsedPageInfoHiddenCtrlName = PrefixPartSpecificID("spssBPIH");
			if (((Control)(object)this).Page.Request.Form[m_strBrowsedPageInfoHiddenCtrlName] != null)
			{
				m_strBrowsedPageInfo = ((Control)(object)this).Page.Request.Form[m_strBrowsedPageInfoHiddenCtrlName];
			}
			else
			{
				m_strBrowsedPageInfo = "None";
			}
			m_strShowHideDetailCtrlName = PrefixPartSpecificID("spssSHDC");
			m_strShowHideDetailHiddenCtrlName = PrefixPartSpecificID("spssSHDH");
			string cookie;
			if (((Control)(object)this).Page.Request.Form[m_strShowHideDetailCtrlName] != null)
			{
				m_bShowDetail = true;
			}
			else
			{
				cookie = SearchCommon.GetCookie(((Control)(object)this).Page, m_strShowHideDetailCookieName);
				if (!string.IsNullOrEmpty(cookie))
				{
					if (cookie.Equals("false", StringComparison.OrdinalIgnoreCase))
					{
						m_bShowDetail = false;
					}
					else
					{
						m_bShowDetail = true;
					}
				}
				else if ("true" == ((Control)(object)this).Page.Request.Form[m_strShowHideDetailHiddenCtrlName])
				{
					m_bShowDetail = true;
				}
				else if ("false" == ((Control)(object)this).Page.Request.Form[m_strShowHideDetailHiddenCtrlName])
				{
					m_bShowDetail = false;
				}
				else
				{
					m_bShowDetail = DefaultShowDetail;
				}
			}
			m_strShowHideDetailLabelName = PrefixPartSpecificID("spssSHDL");
			cookie = SearchCommon.GetCookie(((Control)(object)this).Page, m_strExpandCollapseAllCookieName);
			m_strExpandAllHiddenCtrlName = PrefixPartSpecificID("spssECAH");
			string text = ((Control)(object)this).Page.Request.Form[m_strExpandAllHiddenCtrlName];
			if (!string.IsNullOrEmpty(text) && text.Equals("true", StringComparison.OrdinalIgnoreCase))
			{
				m_bExpandAll = true;
			}
			else if (!string.IsNullOrEmpty(text) && text.Equals("false", StringComparison.OrdinalIgnoreCase))
			{
				m_bExpandAll = false;
			}
			else if (!string.IsNullOrEmpty(cookie) && cookie.Equals("false", StringComparison.OrdinalIgnoreCase))
			{
				m_bExpandAll = false;
			}
			else if (!string.IsNullOrEmpty(cookie) && cookie.Equals("true", StringComparison.OrdinalIgnoreCase))
			{
				m_bExpandAll = true;
			}
			else
			{
				m_bExpandAll = DefaultExpandAll;
			}
			m_strGroupExpandCollapseHiddenCtrlName = PrefixPartSpecificID("spssAGECH");
			m_strGroupExpandCollapse = ((Control)(object)this).Page.Request.Form[m_strGroupExpandCollapseHiddenCtrlName];
			if (m_strGroupExpandCollapse == null)
			{
				m_strGroupExpandCollapse = new string(m_bExpandAll ? '1' : '0', MaxGroupsNumber);
			}
			m_strScriptNameOnExpandCollapseAll = "OnExpandCollapseAll";
			m_strScriptNameOnChangeSortBy = "OnChangeSortBySelection";
			m_strScriptNameOnChangeGroupBy = "OnChangeGroupBySelection";
			m_strScriptNameOnShowHideDetailCheckBox = "OnshdCB";
			m_strScriptNameOnClickColumnTitle = "OnCCT";
			m_strScriptNameOnPageToNext = "OnPTN";
			m_strScriptNameOnPageToPrevious = "OnPTP";
			m_strScriptNameOnDirectPageToTextbox = "OnPTT";
			m_strScriptNameOnDirectPageToDropDown = "OnPTD";
			m_strScriptNameOnToggleGroupMoreOrLess = "SearchShowHideGroup";
			m_strScriptNameActionsMenu = PrefixPartSpecificID("Onecm");
			m_str2ndRowShowHideClass = PrefixPartSpecificID("shd");
			m_queryDuration = new TimeSpan(0, 0, 0);
			m_rgColumnURIs = ParseToStringArray(ColumnURIs);
			if (m_rgColumnURIs != null)
			{
				m_bColumnDefaultSortByDesc = new bool[m_rgColumnURIs.Length];
				for (int i = 0; i < m_rgColumnURIs.Length; i++)
				{
					int num = m_rgColumnURIs[i].ToUpper(CultureInfo.InvariantCulture).IndexOf(" DESC");
					if (num > 0)
					{
						m_rgColumnURIs[i] = m_rgColumnURIs[i].Substring(0, num);
						m_bColumnDefaultSortByDesc[i] = true;
					}
					else
					{
						m_bColumnDefaultSortByDesc[i] = false;
					}
				}
			}
			else
			{
				m_bColumnDefaultSortByDesc = null;
			}
			m_rgColumnWidths = ParseToStringArray(ColumnWidths);
			m_rgColumnDisplayNames = ParseToStringArray(ColumnDisplayNames);
			if (m_rgColumnDisplayNames != null)
			{
				for (int i = 0; i < m_rgColumnDisplayNames.Length; i++)
				{
					m_rgColumnDisplayNames[i] = RealizeResourceIDs(m_rgColumnDisplayNames[i]);
				}
			}
			m_strSortByColumnTitleHiddenCtrlName = PrefixPartSpecificID("spssSBCTH");
			m_strGroupByHiddenCtrlName = PrefixPartSpecificID("spssGBKH");
			ParseSortBy();
			m_htGroupBy = ParseAvailableGroupBy(out m_rgGroupByKeys);
			m_strGroupByNoneKey = ppsr.m_strGroupByNoneKey;
			m_strCurrentGroupByKey = GetCurrentGroupBy();
			if (m_htGroupBy.Count > 1 && m_htGroupBy.Contains(m_strCurrentGroupByKey))
			{
				HttpCookie httpCookie = new HttpCookie(m_strSelectedGroupByCookieName, m_htGroupBy[m_strCurrentGroupByKey].ToString());
				httpCookie.Expires = DateTime.Now.AddMonths(1);
				((Control)(object)this).Page.Response.Cookies.Add(httpCookie);
			}
		}
		catch (Exception ex)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex.ToString());
			m_objQueryHandle = null;
			return;
		}
		m_dataStorage = new DataStorage(MaxMatchingItemsNumber + 1);
		SetDataColumnSchema(DataColumnURISchema);
	}

	internal virtual void DetermineTemplateMode()
	{
	}

	protected override void OnLoad(object sender, EventArgs e)
	{
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		if (OutOfContext || base.TemplateMode || (OnlyShowUpUnderPortalSite && !((WebPartLoc)this).UnderPortalSite) || m_error.IsFatal)
		{
			return;
		}
		try
		{
			GenerateQuery();
		}
		catch (Exception ex)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Fatal, GetLocResourceString(LocStringId.QueryBase_ErrorExecutingQueryGeneralOleDBError_Text));
			m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex.ToString());
			m_objQueryHandle = null;
		}
	}

	internal void SetCurrentPageNumber(int pageNumber)
	{
		m_curPageNumber = pageNumber;
		m_startRowsOfCurrentPage = m_curPageNumber * MaxMatchingItemsNumber;
		m_endRowsOfCurrentPage = m_startRowsOfCurrentPage + MaxMatchingItemsNumber - 1;
		m_strBrowsedPageInfo = m_curPageNumber.ToString(NumberFormatInfo.CurrentInfo);
		m_startRowsForIssueQuery = (m_bSupportTrimMatchingItemsToStart ? m_startRowsOfCurrentPage : 0);
		m_strGroupExpandCollapse = new string(m_bExpandAll ? '1' : '0', MaxGroupsNumber);
	}

	internal virtual void RetrieveCurPageInfo(bool bGoClicked)
	{
		if (m_error.IsFatal)
		{
			return;
		}
		if (bGoClicked)
		{
			m_strWhoFiredEvent = "Go";
		}
		if (!m_bRestartPaging)
		{
			m_bRestartPaging = !((Control)(object)this).Page.IsPostBack;
		}
		if (m_bRestartPaging || m_strBrowsedPageInfo == null || "None" == m_strBrowsedPageInfo || "Init" == m_strWhoFiredEvent || "Go" == m_strWhoFiredEvent || "GoFromRedirect" == m_strWhoFiredEvent || "SortBy" == m_strWhoFiredEvent || ("GroupBy" == m_strWhoFiredEvent && MaxGroupsNumber < MaxMatchingItemsNumber) || "SeeFullListLink" == m_strWhoFiredEvent)
		{
			ResetAllPageInfo();
			return;
		}
		if ("GroupBy" == m_strWhoFiredEvent)
		{
			m_strGroupExpandCollapse = new string(m_bExpandAll ? '1' : '0', MaxGroupsNumber);
		}
		try
		{
			m_curPageNumber = (int)uint.Parse(m_strBrowsedPageInfo, NumberFormatInfo.CurrentInfo);
			if ("PageToPrevious" == m_strWhoFiredEvent || "PageToNext" == m_strWhoFiredEvent || "DirectPageTo" == m_strWhoFiredEvent)
			{
				m_strGroupExpandCollapse = new string(m_bExpandAll ? '1' : '0', MaxGroupsNumber);
				if ("PageToPrevious" == m_strWhoFiredEvent)
				{
					m_curPageNumber--;
				}
				else if ("PageToNext" == m_strWhoFiredEvent)
				{
					m_curPageNumber++;
				}
				else
				{
					string s = m_curPageNumber.ToString(NumberFormatInfo.CurrentInfo);
					if (((Control)(object)this).Page.Request.Form[PrefixPartSpecificID("spssAPNH")] != null)
					{
						s = ((Control)(object)this).Page.Request.Form[PrefixPartSpecificID("spssAPNH")];
					}
					uint num = uint.Parse(s, NumberFormatInfo.CurrentInfo);
					if (num != 0)
					{
						m_curPageNumber = (int)(num - 1);
					}
					else
					{
						m_curPageNumber = 0;
					}
				}
			}
			SetCurrentPageNumber(m_curPageNumber);
		}
		catch
		{
			ResetAllPageInfo();
		}
	}

	internal virtual void GenerateQuery()
	{
		if (!m_error.IsFatal)
		{
			RetrieveCurPageInfo(bGoClicked: false);
			DateTime now = DateTime.Now;
			m_objQueryHandle = IssueQuery(string.Empty, m_startRowsForIssueQuery, m_endRowsOfCurrentPage + 2);
			m_queryDuration += DateTime.Now - now;
		}
	}

	protected virtual object IssueQuery(string strQuery, int startRowIndex, int endRowIndex)
	{
		return null;
	}

	private string[] ParseToStringArray(string inputStr)
	{
		char[] separator = new char[2] { ';', ',' };
		if (string.IsNullOrEmpty(inputStr))
		{
			return null;
		}
		string[] array = inputStr.Trim().Split(separator);
		int i;
		for (i = 0; i < array.Length; i++)
		{
			array[i] = array[i].Trim();
		}
		if (string.IsNullOrEmpty(array[i - 1]))
		{
			string[] array2 = array;
			array = new string[i - 1];
			for (i = 0; i < array.Length; i++)
			{
				array[i] = array2[i];
			}
		}
		return array;
	}

	private string GetCurrentGroupBy()
	{
		object obj = ((Control)(object)this).Page.Request.Form[m_strGroupByListBoxCtrlName];
		object obj2 = ((Control)(object)this).Page.Request.Form[m_strGroupByHiddenCtrlName];
		string text = string.Empty;
		if (obj == null)
		{
			string strGroupByListBoxCtrlName = m_strGroupByListBoxCtrlName;
			strGroupByListBoxCtrlName = ((Control)(object)this).ClientID + "$" + strGroupByListBoxCtrlName;
			obj = ((Control)(object)this).Page.Request.Form[strGroupByListBoxCtrlName];
		}
		if (obj != null && !string.IsNullOrEmpty(obj.ToString()))
		{
			text = obj.ToString();
		}
		if (string.IsNullOrEmpty(text) && obj2 != null && !string.IsNullOrEmpty(obj2.ToString()))
		{
			text = obj2.ToString();
		}
		if (string.IsNullOrEmpty(text))
		{
			text = SearchCommon.GetCookie(((Control)(object)this).Page, m_strSelectedGroupByCookieName);
		}
		if (!string.IsNullOrEmpty(text))
		{
			IDictionaryEnumerator enumerator = m_htGroupBy.GetEnumerator();
			enumerator.Reset();
			while (enumerator.MoveNext())
			{
				if (enumerator.Value.ToString() == text)
				{
					return enumerator.Key.ToString();
				}
			}
		}
		if (!string.IsNullOrEmpty(DefaultGroupBy))
		{
			return DefaultGroupBy;
		}
		return m_strGroupByNoneKey;
	}

	internal void GetCurGroupByProp(out string displayName, out string columnURI)
	{
		displayName = m_strCurrentGroupByKey;
		if (m_htGroupBy.Contains(m_strCurrentGroupByKey))
		{
			columnURI = m_htGroupBy[m_strCurrentGroupByKey].ToString();
		}
		else
		{
			columnURI = string.Empty;
		}
	}

	internal string GetCurGroupByValue()
	{
		if (m_htGroupBy.Contains(m_strCurrentGroupByKey))
		{
			return m_htGroupBy[m_strCurrentGroupByKey].ToString();
		}
		return string.Empty;
	}

	internal virtual string SafeGetResourceFileUrl(ResourceFileContext rfcFile, string strFileName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return ResourceFilePath.GetResourceFileUrl(rfcFile, strFileName);
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	protected virtual void RenderOneColumnTitle(int iColumn, StringBuilder sbReturn)
	{
		if (m_rgColumnDisplayNames == null || iColumn >= m_rgColumnDisplayNames.Length)
		{
			return;
		}
		bool flag = false;
		string text = m_rgColumnURIs[iColumn];
		if (SupportSortBy && SortByList.IndexOf(text) >= 0 && iColumn < m_rgColumnURIs.Length)
		{
			flag = true;
		}
		if (flag)
		{
			sbReturn.Append("<a title=\"");
			sbReturn.Append(HttpEncodingUtility.HtmlAttributeEncode(GetLocResourceString(LocStringId.QueryBase_SearchResultColumnTitle_ToolTip)));
			sbReturn.Append("\" href=\"javascript:");
			sbReturn.Append(m_strScriptNameOnClickColumnTitle);
			sbReturn.Append("('");
			sbReturn.Append(ResultListID);
			sbReturn.Append("', '");
			sbReturn.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
			sbReturn.Append("', '");
			if (m_strCurrentSortBy.IndexOf(text) >= 0)
			{
				sbReturn.Append(m_bcurSortbyDesc ? "ASC" : "DESC");
			}
			else
			{
				sbReturn.Append(m_bColumnDefaultSortByDesc[iColumn] ? "DESC" : "ASC");
			}
			sbReturn.Append("')\">");
		}
		if (m_rgColumnDisplayNames.Length > iColumn)
		{
			sbReturn.Append(SPHttpUtility.HtmlEncode(m_rgColumnDisplayNames[iColumn]));
		}
		if (flag && m_strCurrentSortBy.IndexOf(text) >= 0)
		{
			sbReturn.Append(" <img border=\"0\" ");
			if (m_bcurSortbyDesc)
			{
				sbReturn.Append(" alt=\"Descending\" src=\"");
				sbReturn.Append(SearchCommon.EncodeTrustedAttributeValueUrl(SafeGetResourceFileUrl((ResourceFileContext)3, "sortup.gif")));
			}
			else
			{
				sbReturn.Append(" alt=\"Ascending\" src=\"");
				sbReturn.Append(SearchCommon.EncodeTrustedAttributeValueUrl(SafeGetResourceFileUrl((ResourceFileContext)3, "sortdown.gif")));
			}
			sbReturn.Append("\">");
		}
		if (flag)
		{
			sbReturn.Append("</a>");
		}
	}

	internal virtual string GenerateHtmlResultHeaderForItemIcon()
	{
		return null;
	}

	internal virtual void GenerateHtmlResultHeader(StringBuilder sbReturn)
	{
		if (m_rgColumnDisplayNames == null)
		{
			return;
		}
		sbReturn.Append("<tr id=\"");
		sbReturn.Append(GenerateHtmlElementID("_ch"));
		sbReturn.Append("\" height=\"4px\"><td colspan=");
		sbReturn.Append(TotalColumnNumber.ToString(NumberFormatInfo.CurrentInfo));
		sbReturn.Append("></td></tr>");
		sbReturn.Append("<tr valigh=\"top\"><th id=\"");
		sbReturn.Append("EmptyColumn");
		sbReturn.Append("\">");
		if (SupportGroupIcon)
		{
			sbReturn.Append("</th><th id=\"");
			sbReturn.Append("GroupIconColumn");
			sbReturn.Append("\">");
		}
		if (SupportItemIcon)
		{
			sbReturn.Append("</th><th id=\"");
			sbReturn.Append("IconColumn");
			sbReturn.Append("\"");
			sbReturn.Append(SupportRowSeparator ? " class=\"ms-vh2 ms-srchAlignTop\"" : string.Empty);
			sbReturn.Append(" valign=\"top\">");
			sbReturn.Append(GenerateHtmlResultHeaderForItemIcon());
		}
		for (int i = 0; i < ColumnNumberForEachItem; i++)
		{
			string empty = string.Empty;
			empty = ((i == 0 && SupportActionsMenu) ? "ECBColumn" : ((m_rgColumnURIs == null || m_rgColumnURIs[i] == null) ? ("COL_" + i.ToString(NumberFormatInfo.CurrentInfo)) : HttpEncodingUtility.HtmlAttributeEncode(m_rgColumnURIs[i])));
			sbReturn.Append("</th>\n<th id=\"");
			sbReturn.Append(empty);
			sbReturn.Append("\" Title=\"");
			sbReturn.Append(HttpEncodingUtility.HtmlAttributeEncode(m_rgColumnDisplayNames[i]));
			sbReturn.Append("\"");
			sbReturn.Append(" class=\"ms-vh2 ms-srchAlignTop\" style=\"padding-" + HttpEncodingUtility.HtmlAttributeEncode(SiteInfo.GetLeftAlignValue()) + ":");
			if (i == 0)
			{
				sbReturn.Append(GetSpacing(SpacingStyle.FirstColumnPaddingLeft));
			}
			else
			{
				sbReturn.Append(GetSpacing(SpacingStyle.NormalColumnPaddingLeft));
			}
			if (i == ColumnNumberForEachItem - 1 && !string.IsNullOrEmpty(LastColumnAlign))
			{
				sbReturn.Append("\" align=\"");
				sbReturn.Append(HttpEncodingUtility.HtmlAttributeEncode(LastColumnAlign));
				sbReturn.Append("\">");
			}
			else
			{
				sbReturn.Append("\" align=\"" + HttpEncodingUtility.HtmlAttributeEncode(SiteInfo.GetLeftAlignValue()) + "\">");
			}
			RenderOneColumnTitle(i, sbReturn);
		}
		sbReturn.Append("</th></tr>\n");
		if (!GetSpacing(SpacingStyle.VBelowHeaderControls).Equals("0px", StringComparison.OrdinalIgnoreCase))
		{
			sbReturn.Append("<tr id=\"");
			sbReturn.Append(GenerateHtmlElementID("_bch"));
			sbReturn.Append("\" height=\"");
			sbReturn.Append(GetSpacing(SpacingStyle.VBelowHeaderControls));
			sbReturn.Append("\"><td colspan=");
			sbReturn.Append(TotalColumnNumber.ToString(NumberFormatInfo.CurrentInfo));
			sbReturn.Append("></td></tr>");
		}
	}

	internal virtual string GenerateHtmlResultFooter()
	{
		return "<tr height=\"" + GetSpacing(SpacingStyle.PartPaddingBottom) + "\"><td></td></tr>";
	}

	internal virtual string GenerateHtmlGroupTitle(object oneDataRow, string strGroupByWhichColumnName, GroupKeyInfo gki, int iGroupIndex)
	{
		if (!m_bNeedGroupBy)
		{
			return string.Empty;
		}
		string text = "<SPAN class=\"ms-smallheader\" tabindex=\"0\" alt=\"";
		string text2 = string.Empty;
		if (EnableGroupTypeInGroupbyTitle)
		{
			text2 = m_strCurrentGroupByKey + ": ";
		}
		text2 = ((!string.IsNullOrEmpty(gki.strGroupKey)) ? (text2 + gki.strGroupKey) : (text2 + TextForEmptyGroupTitle));
		string text3 = text;
		return text3 + HttpEncodingUtility.HtmlAttributeEncode(text2) + "\">" + SPHttpUtility.HtmlEncode(text2) + "</SPAN>";
	}

	internal virtual string GenerateHtmlGroupTitleStatisticsSuffix(GroupRenderInfo gri, int iGroupIndex)
	{
		return string.Empty;
	}

	internal virtual void GenerateHtmlGroupFooter(GroupRenderInfo gri, bool bExpaned, StringBuilder sbReturn)
	{
		string text = gri.index.ToString(NumberFormatInfo.CurrentInfo);
		string value = string.Empty;
		string value2 = string.Empty;
		if (IsIE5Plus && gri.cTotalNumberOfItems > gri.cTotalPreviewedItems)
		{
			string text2 = GenerateHtmlElementID("_te_" + text);
			string text3 = ExpandGroupString.Replace("%1", (gri.cTotalNumberOfItems - gri.cTotalPreviewedItems).ToString(NumberFormatInfo.CurrentInfo)).Replace("%2", gri.gki.strGroupDescription);
			value = "<A id='" + text2 + "' style=\"" + (bExpaned ? "display:none" : string.Empty) + "\" href=\"javascript:" + m_strScriptNameOnToggleGroupMoreOrLess + "('" + text2 + "', '" + text + "',true)\">" + SPHttpUtility.HtmlEncode(text3) + "</A>";
			string text4 = GenerateHtmlElementID("_tc_" + text);
			string text5 = CollapseGroupString.Replace("%1", (gri.cTotalNumberOfItems - gri.cTotalPreviewedItems).ToString(NumberFormatInfo.CurrentInfo)).Replace("%2", gri.gki.strGroupDescription);
			value2 = "<A id='" + text4 + "' style=\"" + (bExpaned ? string.Empty : "display:none") + "\" href=\"javascript:" + m_strScriptNameOnToggleGroupMoreOrLess + "('" + text4 + "', '" + text + "',false)\">" + SPHttpUtility.HtmlEncode(text5) + "</A>";
		}
		if (!string.IsNullOrEmpty(value))
		{
			sbReturn.Append("<tr><td style=\"padding-bottom:");
			sbReturn.Append(GetSpacing(SpacingStyle.VBelowGroup));
			sbReturn.Append("\" colspan=");
			sbReturn.Append((ColSpanBeforeFirstColumn - 1).ToString(NumberFormatInfo.CurrentInfo));
			sbReturn.Append("></td>\r\n<td class=ms-pvtbicon></td>\r\n<td class=\"ms-pvtbbutton\" colspan=\"");
			sbReturn.Append((TotalColumnNumber - ColSpanBeforeFirstColumn + 1).ToString(NumberFormatInfo.CurrentInfo));
			sbReturn.Append("\">");
			if (IsIE5Plus)
			{
				sbReturn.Append(value);
				sbReturn.Append(value2);
			}
			sbReturn.Append("</td></tr>\n");
		}
		else if (_GroupColumns > 1)
		{
			sbReturn.Append("<tr height='7px'><td></td></tr>");
		}
	}

	internal string ConvertDateTimeToQuerySyntaxWithSingleQuote(DateTime dt)
	{
		StringBuilder stringBuilder = AcquireStringBuilder(32);
		stringBuilder.Append("'");
		stringBuilder.Append(dt.Year);
		stringBuilder.Append("-");
		stringBuilder.Append(dt.Month);
		stringBuilder.Append("-");
		stringBuilder.Append(dt.Day);
		stringBuilder.Append(" ");
		stringBuilder.Append(dt.Hour);
		stringBuilder.Append(":");
		stringBuilder.Append(dt.Minute);
		stringBuilder.Append(":");
		stringBuilder.Append(dt.Second);
		stringBuilder.Append("'");
		string result = stringBuilder.ToString();
		ReleaseStringBuilder(stringBuilder);
		return result;
	}

	internal GroupKeyInfo[] GetResultRowGroupKeyForDate(object oneDataRow, string strGroupByWhichColumnName)
	{
		GroupKeyInfo[] array = new GroupKeyInfo[1]
		{
			new GroupKeyInfo()
		};
		string text = "\"" + strGroupByWhichColumnName + "\"";
		if (!IsResultTableContainsColumn(strGroupByWhichColumnName))
		{
			return array;
		}
		DateTime dateTime = ((m_si == null) ? DateTime.Today : m_si.ToSiteTime(DateTime.Now).Date);
		object obj = GetDataRowColumnValue(oneDataRow, strGroupByWhichColumnName);
		DateTime dateTime2;
		try
		{
			dateTime2 = Convert.ToDateTime(GetDataRowColumnValue(oneDataRow, strGroupByWhichColumnName), DateTimeFormatInfo.CurrentInfo);
		}
		catch
		{
			dateTime2 = DateTime.Today;
			obj = null;
		}
		if (obj == null || DBNull.Value == obj || string.IsNullOrEmpty(obj.ToString()))
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupByDateOthers_Label);
			array[0].strGroupWhereMoreCondition = text + "='' OR " + text + ">=" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(1.0));
			array[0].strGroupDescription = GetLocResourceString(LocStringId.QueryBase_SearchQueryEmptyDate_Text);
			return array;
		}
		DateTime dateTime3 = ((m_si == null) ? dateTime2 : m_si.ToSiteTime(dateTime2));
		DateTime dateTime4 = new DateTime(2001, 10, 28);
		int num = dateTime.DayOfWeek - dateTime4.DayOfWeek;
		if (dateTime3 >= dateTime.AddDays(1.0) || dateTime3.Year <= SearchCommon.DateTimeIgnore.Year)
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupByDateOthers_Label);
			array[0].strGroupWhereMoreCondition = text + "='' OR " + text + ">=" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(1.0));
			array[0].strGroupDescription = GetLocResourceString(LocStringId.QueryBase_SearchQueryEmptyDate_Text);
		}
		else if (dateTime3 >= dateTime)
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupByDateToday_Label);
			array[0].strGroupWhereMoreCondition = text + "<" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(1.0)) + " AND " + text + ">=" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime);
		}
		else if (dateTime3.AddDays(1.0) >= dateTime)
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupByDateYesterday_Label);
			array[0].strGroupWhereMoreCondition = text + ">=" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(-1.0)) + " AND " + text + "<" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime);
		}
		else if (dateTime3.AddDays(6.0) >= dateTime && dateTime3.DayOfWeek < dateTime.DayOfWeek)
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupByDateThisWeek_Label);
			array[0].strGroupWhereMoreCondition = text + ">=" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(-num)) + " AND " + text + "<" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(-1.0));
		}
		else if (dateTime3.AddDays(7.0) >= dateTime || (dateTime3.AddDays(13.0) >= dateTime && dateTime3.DayOfWeek < dateTime.DayOfWeek))
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupByDateLastWeek_Label);
			array[0].strGroupWhereMoreCondition = text + ">=" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(-num - 7)) + " AND " + text + "<" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(-num));
		}
		else if (dateTime3.Month == dateTime.Month && dateTime3.Year == dateTime.Year)
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupByDateThisMonth_Label);
			array[0].strGroupWhereMoreCondition = text + ">=" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(-dateTime.Day)) + " AND " + text + "<" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(-num - 7));
		}
		else if (dateTime3.AddMonths(1).Month == dateTime.Month && dateTime3.AddMonths(1).Year == dateTime.Year)
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupByDateLastMonth_Label);
			array[0].strGroupWhereMoreCondition = text + ">=" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(-dateTime.Day).AddMonths(-1)) + " AND " + text + "<" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(-dateTime.Day));
		}
		else if (dateTime3.Year == dateTime.Year)
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupByDateThisYear_Label);
			array[0].strGroupWhereMoreCondition = text + ">=" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(-dateTime.DayOfYear)) + " AND " + text + "<" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(-dateTime.Day).AddMonths(-1));
		}
		else if (dateTime3.AddYears(1).Year == dateTime.Year)
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupByDateLastYear_Label);
			array[0].strGroupWhereMoreCondition = text + ">=" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(-dateTime.DayOfYear).AddYears(-1)) + " AND " + text + "<" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(-dateTime.DayOfYear));
		}
		else if (dateTime3.AddYears(10).Year > dateTime.Year)
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupByDateNYearsAgo_Label);
			array[0].strGroupWhereMoreCondition = text + ">=" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(-dateTime.DayOfYear).AddYears(-9)) + " AND " + text + "<" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(-dateTime.DayOfYear).AddYears(-1));
		}
		else
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupByDateLongAgo_Label);
			array[0].strGroupWhereMoreCondition = text + "<" + ConvertDateTimeToQuerySyntaxWithSingleQuote(dateTime.AddDays(-dateTime.DayOfYear).AddYears(-9));
		}
		array[0].strGroupDescription = GetLocResourceString(LocStringId.QueryBase_SearchQuerySummaryDate_Text);
		array[0].strGroupDescription = array[0].strGroupDescription.Replace("%1", array[0].strGroupKey);
		return array;
	}

	internal GroupKeyInfo[] GetResultRowGroupKeyForSize(object oneDataRow, string strGroupByWhichColumnName)
	{
		GroupKeyInfo[] array = new GroupKeyInfo[1]
		{
			new GroupKeyInfo()
		};
		string text = "\"" + strGroupByWhichColumnName + "\"";
		string csLocWhereIsVerb = m_csLocWhereIsVerb;
		array[0].strGroupWhereMoreCondition = null;
		object dataRowColumnValue;
		if (!IsResultTableContainsColumn(strGroupByWhichColumnName) || (dataRowColumnValue = GetDataRowColumnValue(oneDataRow, strGroupByWhichColumnName)) == null || DBNull.Value == dataRowColumnValue || string.IsNullOrEmpty(dataRowColumnValue.ToString()))
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupBySizeNoSize_Label);
			array[0].strGroupWhereMoreCondition = "(" + text + " is null)";
			array[0].strGroupDescription = m_csLocSummaryWherePartText.Replace("%1", m_strCurrentGroupByKey).Replace("%2", csLocWhereIsVerb).Replace("%3", array[0].strGroupKey);
			return array;
		}
		long num;
		try
		{
			num = Convert.ToInt64(dataRowColumnValue.ToString(), NumberFormatInfo.CurrentInfo);
		}
		catch
		{
			num = 0L;
			dataRowColumnValue = null;
		}
		if (num <= 0)
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupBySizeNotValid_Label);
			array[0].strGroupWhereMoreCondition = "(" + text + "<=0))";
		}
		else if (num < 32768)
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupBySizeTiny_Label);
			array[0].strGroupWhereMoreCondition = text + ">0 AND " + text + "<32768";
		}
		else if (num < 131072)
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupBySizeSmall_Label);
			array[0].strGroupWhereMoreCondition = text + "<131072 AND " + text + ">=32768";
		}
		else if (num < 1048576)
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupBySizeMedium_Label);
			array[0].strGroupWhereMoreCondition = text + ">=131072 AND " + text + "<1048576";
		}
		else
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupBySizeLarge_Label);
			array[0].strGroupWhereMoreCondition = text + ">=1048576";
		}
		array[0].strGroupDescription = m_csLocSummaryWherePartText.Replace("%1", m_strCurrentGroupByKey).Replace("%2", csLocWhereIsVerb).Replace("%3", array[0].strGroupKey);
		return array;
	}

	internal GroupKeyInfo[] GetResultRowGroupKeyForCategory(object oneDataRow, string strGroupByWhichColumnName)
	{
		GroupKeyInfo[] array = new GroupKeyInfo[1]
		{
			new GroupKeyInfo()
		};
		string text = "\"" + strGroupByWhichColumnName + "\"";
		array[0].strGroupWhereMoreCondition = null;
		if (!IsResultTableContainsColumn(strGroupByWhichColumnName))
		{
			return array;
		}
		object dataRowColumnValue = GetDataRowColumnValue(oneDataRow, strGroupByWhichColumnName);
		if (dataRowColumnValue == null || DBNull.Value == dataRowColumnValue || string.IsNullOrEmpty(dataRowColumnValue.ToString()))
		{
			array[0].strGroupKey = GetLocResourceString(LocStringId.QueryBase_GroupByCategoryNoCategory_Label);
			array[0].strGroupWhereMoreCondition = "(" + text + " is null)";
			array[0].strGroupDescription = GetLocResourceString(LocStringId.QueryBase_SearchQuerySummaryNoCategory_Text);
			return array;
		}
		throw new NotSupportedException();
	}

	internal virtual GroupKeyInfo[] GetResultRowGroupKey(object oneDataRow, string strGroupByWhichColumnName)
	{
		GroupKeyInfo[] array = new GroupKeyInfo[1]
		{
			new GroupKeyInfo()
		};
		string text = "\"" + strGroupByWhichColumnName + "\"";
		string csLocWhereIsVerb = m_csLocWhereIsVerb;
		if (!IsResultTableContainsColumn(strGroupByWhichColumnName))
		{
			return array;
		}
		object dataRowColumnValue = GetDataRowColumnValue(oneDataRow, strGroupByWhichColumnName);
		if (dataRowColumnValue == null || DBNull.Value == dataRowColumnValue || string.IsNullOrEmpty(dataRowColumnValue.ToString()))
		{
			return array;
		}
		array[0].strGroupKey = dataRowColumnValue.ToString();
		array[0].strGroupWhereMoreCondition = text + "='" + array[0].strGroupKey.Replace("'", "''") + "'";
		array[0].strGroupDescription = m_csLocSummaryWherePartText.Replace("%1", m_strCurrentGroupByKey).Replace("%2", csLocWhereIsVerb).Replace("%3", array[0].strGroupKey);
		return array;
	}

	internal virtual bool IsDescriptionToggleRow(int iRow)
	{
		return iRow > 0;
	}

	internal string GetActionsMenuControlIconIDForRow(int iIndexOfItemInDataSet)
	{
		return "M_" + PrefixPartSpecificID(iIndexOfItemInDataSet.ToString(NumberFormatInfo.CurrentInfo));
	}

	private bool RenderOneItem(object oneDataRow, StringBuilder sbResult, int iIndexOfItemInDataSet, int iIndexOfItemInGroup, string strStyleClass, int groupIndex)
	{
		int length = sbResult.Length;
		string text = GenerateHtmlElementID("_g" + groupIndex.ToString(NumberFormatInfo.CurrentInfo) + "_r" + iIndexOfItemInDataSet);
		m_strCurrentRowContentClass = (IsResultTableContainsColumn("DAV:contentclass") ? GetDataRowColumnValue(oneDataRow, "DAV:contentclass").ToString() : string.Empty);
		m_strCurrentRowUrl = GetItemUrl(oneDataRow);
		string strUrl = ((!ShouldEncodeUrlBasePath) ? m_strCurrentRowUrl : HttpEncodingUtility.UrlPathEncode(m_strCurrentRowUrl));
		if (ShouldFullCheckUrl)
		{
			m_strCurrentRowUrlForAttributeValueUrl = SearchCommon.EncodeAttributeValueUrlInSearch(strUrl, ShouldFullCheckUrl);
		}
		else
		{
			m_strCurrentRowUrlForAttributeValueUrl = SearchCommon.EncodeTrustedAttributeValueUrl(strUrl);
		}
		if (GetHrefOnClient)
		{
			m_strCurrentRowUrlForClientGet = GetItemUrlOnClient(iIndexOfItemInDataSet, iIndexOfItemInGroup);
			m_strCurrentRowUrlForClientPost = GetItemUrlOnClientPost(iIndexOfItemInDataSet, iIndexOfItemInGroup);
		}
		m_strCurrentRowTrId = text + "_1";
		string text2 = string.Empty;
		string value = string.Empty;
		if (!string.IsNullOrEmpty(strStyleClass))
		{
			text2 = " class=\"" + HttpEncodingUtility.HtmlAttributeEncode(strStyleClass) + "\"";
			value = ((!IsIE5Plus) ? text2 : (" class=\"" + HttpEncodingUtility.HtmlAttributeEncode(strStyleClass) + " " + m_str2ndRowShowHideClass + "\" "));
		}
		else if (IsIE5Plus)
		{
			value = " class=\"" + m_str2ndRowShowHideClass + "\" ";
		}
		sbResult.Append("<tr valign=bottom");
		sbResult.Append(text2);
		sbResult.Append(" id=");
		sbResult.Append(m_strCurrentRowTrId);
		if (RowHeight != -1)
		{
			sbResult.Append(string.Format(CultureInfo.InvariantCulture, " height={0}px ", new object[1] { RowHeight.ToString(CultureInfo.InvariantCulture) }));
		}
		sbResult.Append(" >");
		int length2 = sbResult.Length;
		GenerateHtmlOneRowForOneItem(oneDataRow, sbResult, 0, strStyleClass, iIndexOfItemInDataSet, iIndexOfItemInGroup);
		if (length2 == sbResult.Length)
		{
			sbResult.Length = length;
			return false;
		}
		sbResult.Append("</tr>\n");
		int i;
		for (i = 1; i < RowNumberForEachItem; i++)
		{
			length = sbResult.Length;
			m_strCurrentRowTrId = text + "_" + (i + 1).ToString(NumberFormatInfo.CurrentInfo);
			sbResult.Append("<tr ");
			if (IsDescriptionToggleRow(i))
			{
				sbResult.Append(value);
			}
			else
			{
				sbResult.Append(text2);
			}
			sbResult.Append(" id=\"");
			sbResult.Append(m_strCurrentRowTrId);
			sbResult.Append("\">");
			length2 = sbResult.Length;
			GenerateHtmlOneRowForOneItem(oneDataRow, sbResult, i, strStyleClass, iIndexOfItemInDataSet, iIndexOfItemInGroup);
			if (length2 == sbResult.Length)
			{
				sbResult.Length = length;
			}
			else
			{
				sbResult.Append("</tr>");
			}
		}
		if (_GroupColumns == 1)
		{
			m_strCurrentRowTrId = text + "_" + (i + 1).ToString(NumberFormatInfo.CurrentInfo);
			if (!GetSpacing(SpacingStyle.VBelowOneItem).Equals("0px", StringComparison.OrdinalIgnoreCase))
			{
				sbResult.Append("<tr height=\"");
				sbResult.Append(GetSpacing(SpacingStyle.VBelowOneItem));
				sbResult.Append("\" ");
				sbResult.Append(text2);
				sbResult.Append(" id=\"");
				sbResult.Append(m_strCurrentRowTrId);
				sbResult.Append("\"><td></td></tr>");
			}
		}
		return true;
	}

	private void SetSelectedIndexForDropDownList(DropDownList ddl, string strSelectedValue)
	{
		if (string.IsNullOrEmpty(strSelectedValue))
		{
			return;
		}
		for (int i = 0; i < ddl.Items.Count; i++)
		{
			if (strSelectedValue.IndexOf(ddl.Items[i].Value) >= 0 || ddl.Items[i].Value.IndexOf(strSelectedValue) >= 0)
			{
				ddl.SelectedIndex = i;
				break;
			}
		}
	}

	internal virtual Control CreateToolBarDropDownListForSortByControl()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		if (SupportSortBy && m_htSortBy != null && m_htSortBy.Count > 1)
		{
			ToolBarDropDownList val = new ToolBarDropDownList();
			val.Text = GetLocResourceString(LocStringId.QueryBase_SortByControlSide_Label);
			((Control)(object)val).ID = m_strSortByListBoxCtrlName;
			val.ToolTipText = val.Text;
			val.ClientOnChangeScript = m_strScriptNameOnChangeSortBy + "('" + ResultListID + "',this.id);";
			((BaseDataBoundControl)(object)val).DataSource = m_htSortBy;
			((ListControl)(object)val).DataTextField = "key";
			((ListControl)(object)val).DataValueField = "value";
			((Control)(object)val).DataBind();
			SetSelectedIndexForDropDownList((DropDownList)(object)val, m_strCurrentSortBy.Replace("\"", string.Empty));
			return (Control)(object)val;
		}
		return null;
	}

	internal virtual Control CreateToolBarDropDownListForGroupByControl()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		if (SupportGroupBy && m_htGroupBy != null && m_htGroupBy.Count > 1)
		{
			ToolBarDropDownList val = new ToolBarDropDownList();
			val.Text = GetLocResourceString(LocStringId.QueryBase_GroupByControlSide_Label);
			((Control)(object)val).ID = m_strGroupByListBoxCtrlName;
			val.ToolTipText = val.Text;
			((WebControl)(object)val).Attributes.Add("title", val.Text);
			val.ClientOnChangeScript = m_strScriptNameOnChangeGroupBy + "('" + ResultListID + "',this.id);";
			for (int i = 0; i < m_htGroupBy.Count; i++)
			{
				ListItem item = new ListItem(m_rgGroupByKeys[i].ToString(), m_htGroupBy[m_rgGroupByKeys[i]].ToString());
				((ListControl)(object)val).Items.Add(item);
			}
			SetSelectedIndexForDropDownList((DropDownList)(object)val, GetCurGroupByValue());
			return (Control)(object)val;
		}
		return null;
	}

	internal virtual Control CreateToolBarButtonForToggleDetailControl()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		if (SupportShowHideDetail && IsIE5Plus)
		{
			ToolBarButton val = new ToolBarButton();
			string text = SPHttpUtility.EcmaScriptStringLiteralEncode(SearchCommon.GetLocResourceString(LocStringId.QueryBase_HideDescriptions_Label));
			string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(SearchCommon.GetLocResourceString(LocStringId.QueryBase_ShowDescriptions_Label));
			val.ToolTipLocId = LocStringId.QueryBase_ShowHideDescriptions_ToolTip;
			if (m_bShowDetail)
			{
				val.TextLocId = LocStringId.QueryBase_HideDescriptions_Label;
			}
			else
			{
				val.TextLocId = LocStringId.QueryBase_ShowDescriptions_Label;
			}
			((Control)(object)val).ID = "shdLink";
			val.AccessKeyLocId = LocStringId.QueryBase_ToggleDescriptions_AccessKey;
			val.ClientOnClickScript = "javascript:Onshd('" + ResultListID + "', 'a',this.id, '" + text + "', '" + text2 + "');";
			val.NavigateUrl = "#";
			return (Control)(object)val;
		}
		return null;
	}

	internal virtual Control[] CreateToolBarButtonForExpandCollapseAllControls()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		if (SupportExpandCollapseAll && IsIE5Plus)
		{
			GenerateHtmlElementID("shdLink");
			Control[] array = new Control[2];
			ToolBarButton val = new ToolBarButton();
			ToolBarButton val2 = new ToolBarButton();
			array[1] = (Control)(object)val;
			array[0] = (Control)(object)val2;
			val2.TextLocId = LocStringId.QueryBase_ExpandAllGroups_Label;
			val2.ToolTipLocId = LocStringId.QueryBase_ExpandAllGroups_ToolTip;
			val2.AccessKeyLocId = LocStringId.QueryBase_ExpandAllGroups_AccessKey;
			val2.AllowScriptInUrl = true;
			val2.NavigateUrl = "javascript:" + m_strScriptNameOnExpandCollapseAll + "('" + ResultListID + "', '" + m_strExpandCollapseAllCookieName + "', true)";
			val.TextLocId = LocStringId.QueryBase_CollapseAllGroups_Label;
			val.ToolTipLocId = LocStringId.QueryBase_CollapseAllGroups_ToolTip;
			val.AccessKeyLocId = LocStringId.QueryBase_CollapseAllGroups_AccessKey;
			val.AllowScriptInUrl = true;
			val.NavigateUrl = "javascript:" + m_strScriptNameOnExpandCollapseAll + "('" + ResultListID + "', '" + m_strExpandCollapseAllCookieName + "', false)";
			return array;
		}
		return null;
	}

	internal virtual void RenderSearchSummary(StringBuilder sbReturn)
	{
	}

	internal virtual Control CreateToolBarButtonForSubscribeControl()
	{
		return null;
	}

	internal virtual string GenerateHtmlForItemIcon(object oneDataRow, int iIndexOfItemInDataSet, int iIndexOfItemInGroup, string strElemIDPrefix)
	{
		StringBuilder stringBuilder = AcquireStringBuilder(256);
		stringBuilder.Append(GenerateHtmlControlsBeforeIcon(oneDataRow, iIndexOfItemInGroup));
		string strDescription;
		string itemIconUrl = GetItemIconUrl(oneDataRow, m_strCurrentRowContentClass, m_strCurrentRowUrl, 16, out strDescription);
		string text = (IsResultTableContainsColumn("Email") ? GetDataRowColumnValue(oneDataRow, "Email").ToString() : "");
		text = (IsResultTableContainsColumn("urn:schemas-microsoft-com:sharepoint:portal:profile:WorkEmail") ? GetDataRowColumnValue(oneDataRow, "urn:schemas-microsoft-com:sharepoint:portal:profile:WorkEmail").ToString() : text);
		string text2 = (IsResultTableContainsColumn("SipAddress") ? GetDataRowColumnValue(oneDataRow, "SipAddress").ToString() : "");
		text2 = (IsResultTableContainsColumn("urn:schemas-microsoft-com:sharepoint:portal:profile:SipAddress") ? GetDataRowColumnValue(oneDataRow, "urn:schemas-microsoft-com:sharepoint:portal:profile:SipAddress").ToString() : text2);
		if (m_strCurrentRowContentClass == "urn:content-class:SPSPeople" && (text.Length > 0 || text2.Length > 0))
		{
			stringBuilder.Append("<SPAN>");
			AdminUIGlobal.RenderIMPawn(stringBuilder, ((Control)(object)this).ID + "_" + strElemIDPrefix, text, text2, true);
			stringBuilder.Append("</SPAN>");
		}
		else if (!string.IsNullOrEmpty(itemIconUrl))
		{
			RenderIcon(stringBuilder, itemIconUrl, strDescription, strElemIDPrefix, null, null);
		}
		string result = stringBuilder.ToString();
		ReleaseStringBuilder(stringBuilder);
		return result;
	}

	internal virtual void RenderIcon(StringBuilder sbHtmlItemIcon, string strItemIconImgUrl, string strItemIconDescription, string strElemIDPrefix, string strWidth, string strHeight)
	{
		if (IsItemIconClickable && !string.IsNullOrEmpty(m_strCurrentRowUrl))
		{
			sbHtmlItemIcon.Append("<a id=\"");
			sbHtmlItemIcon.Append(HttpEncodingUtility.HtmlAttributeEncode(strElemIDPrefix));
			sbHtmlItemIcon.Append("_i\" href=\"");
			sbHtmlItemIcon.Append(SearchCommon.EncodeAttributeValueUrlInSearch(m_strCurrentRowUrl, ShouldFullCheckUrl));
			sbHtmlItemIcon.Append("\"");
			sbHtmlItemIcon.Append(OpenNewWindowForMatchingItems ? " target=\"_blank\"" : string.Empty);
			sbHtmlItemIcon.Append(">");
		}
		sbHtmlItemIcon.Append("<img ");
		if (strItemIconDescription != null && strItemIconDescription.Length > 0)
		{
			sbHtmlItemIcon.Append(" alt=\"");
			sbHtmlItemIcon.Append(HttpEncodingUtility.HtmlAttributeEncode(strItemIconDescription));
			sbHtmlItemIcon.Append("\" ");
			sbHtmlItemIcon.Append(" title=\"");
			sbHtmlItemIcon.Append(HttpEncodingUtility.HtmlAttributeEncode(strItemIconDescription));
			sbHtmlItemIcon.Append("\" ");
		}
		if (strWidth != null && strWidth.Length > 0)
		{
			sbHtmlItemIcon.Append("Width=\"");
			sbHtmlItemIcon.Append(HttpEncodingUtility.HtmlAttributeEncode(strWidth));
			sbHtmlItemIcon.Append("\" ");
		}
		if (strHeight != null && strHeight.Length > 0)
		{
			sbHtmlItemIcon.Append("Height=\"");
			sbHtmlItemIcon.Append(HttpEncodingUtility.HtmlAttributeEncode(strHeight));
			sbHtmlItemIcon.Append("\" ");
		}
		sbHtmlItemIcon.Append(" border=\"0\" src=\"");
		sbHtmlItemIcon.Append(SearchCommon.EncodeTrustedAttributeValueUrl(strItemIconImgUrl));
		sbHtmlItemIcon.Append("\"/>");
		if (IsItemIconClickable && !string.IsNullOrEmpty(m_strCurrentRowUrl))
		{
			sbHtmlItemIcon.Append("</a>");
		}
	}

	protected virtual int GetTotalMatchingItemNum()
	{
		return 1000;
	}

	internal virtual string GenerateHtmlForPagingControl()
	{
		if (!SupportPaging || m_endRowsOfCurrentPage < 0)
		{
			return string.Empty;
		}
		bool isUICultureRTL = SiteInfo.IsUICultureRTL;
		StringBuilder stringBuilder = AcquireStringBuilder(256);
		if (m_endRowsOfCurrentPage >= 0)
		{
			stringBuilder.Append("<TABLE>\r\n                    <TR valign=\"middle\">\r\n                    ");
			string locResourceString = GetLocResourceString(LocStringId.QueryBase_PreviousPage_Label);
			string locResourceString2 = GetLocResourceString(LocStringId.QueryBase_NextPage_Label);
			string value = GenerateHtmlElementID("_pnext");
			string value2 = GenerateHtmlElementID("_pprev");
			string value3 = "<img alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(locResourceString) + "\" src=\"" + SearchCommon.EncodeTrustedAttributeValueUrl(SafeGetResourceFileUrl((ResourceFileContext)3, isUICultureRTL ? "pnexton.gif" : "pprevon.gif")) + "\" border=0></img>";
			string value4 = "<img alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(locResourceString) + "\" src=\"" + SearchCommon.EncodeTrustedAttributeValueUrl(SafeGetResourceFileUrl((ResourceFileContext)3, isUICultureRTL ? "pnextoff.gif" : "pprevoff.gif")) + "\" border=0></img>";
			string value5 = "<img alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(locResourceString2) + "\" src=\"" + SearchCommon.EncodeTrustedAttributeValueUrl(SafeGetResourceFileUrl((ResourceFileContext)3, isUICultureRTL ? "pprevon.gif" : "pnexton.gif")) + "\" border=0></img>";
			string value6 = "<img alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(locResourceString2) + "\" src=\"" + SearchCommon.EncodeTrustedAttributeValueUrl(SafeGetResourceFileUrl((ResourceFileContext)3, isUICultureRTL ? "pprevoff.gif" : "pnextoff.gif")) + "\" border=0></img>";
			if (m_curPageNumber > 0)
			{
				stringBuilder.Append("<TD class=\"ms-propertysheet\"><a title=\"");
				stringBuilder.Append(HttpEncodingUtility.HtmlAttributeEncode(locResourceString));
				stringBuilder.Append("\" id=\"");
				stringBuilder.Append(value2);
				stringBuilder.Append("_Img\" href=\"javascript:");
				stringBuilder.Append(m_strScriptNameOnPageToPrevious);
				stringBuilder.Append("('");
				stringBuilder.Append(ResultListID);
				stringBuilder.Append("')\">");
				stringBuilder.Append(value3);
				stringBuilder.Append("</a></TD>\n");
				stringBuilder.Append("<TD class=\"ms-propertysheet\"><a id=\"");
				stringBuilder.Append(value2);
				stringBuilder.Append("\" href=\"javascript:");
				stringBuilder.Append(m_strScriptNameOnPageToPrevious);
				stringBuilder.Append("('");
				stringBuilder.Append(ResultListID);
				stringBuilder.Append("')\">");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(locResourceString));
				stringBuilder.Append("</a></TD>\n");
			}
			else
			{
				stringBuilder.Append("<TD class=\"ms-vh-left\" id=\"");
				stringBuilder.Append(value2);
				stringBuilder.Append("_Img\">");
				stringBuilder.Append(value4);
				stringBuilder.Append("</TD>");
				stringBuilder.Append("<TD class=\"ms-vh-left\" id=\"");
				stringBuilder.Append(value2);
				stringBuilder.Append("\">");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(locResourceString));
				stringBuilder.Append("</TD>");
			}
			if (3 != AdvancedPagingControlMode)
			{
				stringBuilder.Append("<TD nowrap class=\"ms-propertysheet\">");
				stringBuilder.Append(GenerateHtmlForAdvancedPagingControl().Replace("<TDReplace></TDReplace>", "</TD><TD nowrap class=\"ms-propertysheet\">"));
				stringBuilder.Append("</TD>");
			}
			else
			{
				stringBuilder.Append("<TD width=\"16px\" />");
			}
			if (m_bHasMoreResults)
			{
				stringBuilder.Append("<TD class=\"ms-propertysheet\"><a id=\"");
				stringBuilder.Append(value);
				stringBuilder.Append("\" href=\"javascript:");
				stringBuilder.Append(m_strScriptNameOnPageToNext);
				stringBuilder.Append("('");
				stringBuilder.Append(ResultListID);
				stringBuilder.Append("')\">");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(locResourceString2));
				stringBuilder.Append("</a></TD>\n<TD class=\"ms-propertysheet\"><a title=\"");
				stringBuilder.Append(HttpEncodingUtility.HtmlAttributeEncode(locResourceString2));
				stringBuilder.Append(" \" id=\"");
				stringBuilder.Append(value);
				stringBuilder.Append("_Img\" href=\"javascript:");
				stringBuilder.Append(m_strScriptNameOnPageToNext);
				stringBuilder.Append("('");
				stringBuilder.Append(ResultListID);
				stringBuilder.Append("')\">");
				stringBuilder.Append(value5);
				stringBuilder.Append("</a></TD>\n");
			}
			else
			{
				stringBuilder.Append("<TD class=\"ms-vh-left\" id=\"");
				stringBuilder.Append(value);
				stringBuilder.Append("_Img\">");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(locResourceString2));
				stringBuilder.Append("</TD>\n<TD class=\"ms-vh-left\" id=\"");
				stringBuilder.Append(value);
				stringBuilder.Append("\">");
				stringBuilder.Append(value6);
				stringBuilder.Append("</TD>\n");
			}
			stringBuilder.Append("\r\n                    </TR></TABLE>");
		}
		string result = stringBuilder.ToString();
		ReleaseStringBuilder(stringBuilder);
		return result;
	}

	internal virtual Control CreateToolBarButtonForPagingPrevControl()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (!SupportPaging || m_endRowsOfCurrentPage < 0)
		{
			return null;
		}
		bool isUICultureRTL = SiteInfo.IsUICultureRTL;
		string locResourceString = GetLocResourceString(LocStringId.QueryBase_PreviousPage_Label);
		string iD = GenerateHtmlElementID("_pprev");
		ToolBarButton val = new ToolBarButton();
		val.Text = locResourceString;
		val.ImageAlignment = (ToolBarButtonImageAlignment)0;
		((Control)(object)val).ID = iD;
		val.ToolTipLocId = LocStringId.QueryBase_PeviousPage_Tooltip;
		if (m_curPageNumber > 0)
		{
			val.ImageUrl = SafeGetResourceFileUrl((ResourceFileContext)3, isUICultureRTL ? "pnexton.gif" : "pprevon.gif");
			val.AllowScriptInUrl = true;
			val.NavigateUrl = "javascript:" + m_strScriptNameOnPageToPrevious + "('" + ResultListID + "')";
		}
		else
		{
			val.ImageUrl = SafeGetResourceFileUrl((ResourceFileContext)3, isUICultureRTL ? "pnextoff.gif" : "pprevoff.gif");
			val.NavigateUrl = "#";
			val.Enabled = false;
		}
		return (Control)(object)val;
	}

	internal virtual Control CreateToolBarButtonForPagingNextControl()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (!SupportPaging || m_endRowsOfCurrentPage < 0)
		{
			return null;
		}
		bool isUICultureRTL = SiteInfo.IsUICultureRTL;
		string locResourceString = GetLocResourceString(LocStringId.QueryBase_NextPage_Label);
		string iD = GenerateHtmlElementID("_pnext");
		ToolBarButton val = new ToolBarButton();
		val.Text = locResourceString;
		((Control)(object)val).ID = iD;
		val.ImageAlignment = (ToolBarButtonImageAlignment)1;
		val.ToolTipLocId = LocStringId.QueryBase_NextPage_Tooltip;
		val.AccessKeyLocId = LocStringId.QueryBase_NextPage_AccessKey;
		if (m_bHasMoreResults)
		{
			val.ImageUrl = SafeGetResourceFileUrl((ResourceFileContext)3, isUICultureRTL ? "pprevon.gif" : "pnexton.gif");
			val.AllowScriptInUrl = true;
			val.NavigateUrl = "javascript:" + m_strScriptNameOnPageToNext + "('" + ResultListID + "')";
		}
		else
		{
			val.ImageUrl = SafeGetResourceFileUrl((ResourceFileContext)3, isUICultureRTL ? "pprevoff.gif" : "pnextoff.gif");
			val.NavigateUrl = "#";
			val.Enabled = false;
		}
		return (Control)(object)val;
	}

	internal virtual Control[] CreateToolBarButtonForPagingControls()
	{
		Control[] result = null;
		switch (AdvancedPagingControlMode)
		{
		case 3:
			result = new Control[2]
			{
				CreateToolBarButtonForPagingPrevControl(),
				CreateToolBarButtonForPagingNextControl()
			};
			break;
		case 1:
			result = new Control[1] { CreateToolbarControlForAdvancedPagingControl() };
			break;
		case 2:
			result = new Control[1] { CreateToolbarControlForAdvancedPagingControl() };
			break;
		case 0:
			result = new Control[1] { CreateWssStylePagingControls() };
			break;
		}
		return result;
	}

	private void AddPageByRange(ArrayList al, int iStep, int iStartPageNum, int iEndPageNumber, int iMaxCapacity, int iMaxHalfContinuous)
	{
		int num = iMaxCapacity - al.Count;
		if (num > 2)
		{
			while (num > 1 && ((iStep > 0 && iEndPageNumber - iStartPageNum > iStep * iMaxHalfContinuous) || (iStep < 0 && iEndPageNumber - iStartPageNum < iStep * iMaxHalfContinuous)))
			{
				int num2 = 0;
				while (num2 < iMaxHalfContinuous && Math.Abs(iStartPageNum - iEndPageNumber) >= Math.Abs(iStep))
				{
					al.Add(iStartPageNum);
					num2++;
					iStartPageNum += iStep;
					num--;
				}
				if (Math.Abs(iEndPageNumber - iStartPageNum) > Math.Abs(iStep * 2 * num))
				{
					iStep *= 2;
				}
				else if (Math.Abs(iStartPageNum - iEndPageNumber) < Math.Abs(iStep))
				{
					break;
				}
				if (iMaxHalfContinuous > num / 2)
				{
					iMaxHalfContinuous /= 2;
				}
				if (iMaxHalfContinuous <= 0)
				{
					iMaxHalfContinuous = 1;
				}
			}
			if ((iEndPageNumber - iStartPageNum) * iStep > 0)
			{
				al.Add(iStartPageNum);
			}
			while (Math.Abs(iStartPageNum - iEndPageNumber) > Math.Abs(iStep))
			{
				iStartPageNum += iStep;
				al.Add(iStartPageNum);
				iStep *= 2;
			}
			al.Add(iEndPageNumber);
		}
		else
		{
			switch (num)
			{
			case 2:
				al.Add(iStartPageNum);
				al.Add(iEndPageNumber);
				break;
			case 1:
				al.Add(iEndPageNumber);
				break;
			}
		}
	}

	private ArrayList GetPageNumbers(int iTotalPageNumber, int iCurrentPageNumber)
	{
		int iMaxHalfContinuous = 10;
		ArrayList arrayList = new ArrayList(50);
		if (iTotalPageNumber <= 50)
		{
			for (int i = 1; i <= iTotalPageNumber; i++)
			{
				arrayList.Add(i);
			}
		}
		else if (iCurrentPageNumber < 25)
		{
			for (int i = 1; i <= iCurrentPageNumber; i++)
			{
				arrayList.Add(i);
			}
			AddPageByRange(arrayList, 1, iCurrentPageNumber + 1, iTotalPageNumber, 50, iMaxHalfContinuous);
		}
		else if (iTotalPageNumber - iCurrentPageNumber < 25)
		{
			for (int i = iCurrentPageNumber; i <= iTotalPageNumber; i++)
			{
				arrayList.Add(i);
			}
			AddPageByRange(arrayList, -1, iCurrentPageNumber - 1, 1, 50, iMaxHalfContinuous);
		}
		else
		{
			AddPageByRange(arrayList, -1, iCurrentPageNumber, 1, 25, iMaxHalfContinuous);
			AddPageByRange(arrayList, 1, iCurrentPageNumber + 1, iTotalPageNumber, 50, iMaxHalfContinuous);
		}
		arrayList.Sort();
		return arrayList;
	}

	private string GenerateHtmlForAdvancedPagingControl()
	{
		string result = string.Empty;
		if (SupportPaging && 3 != AdvancedPagingControlMode && m_endRowsOfCurrentPage >= 0)
		{
			int totalMatchingItemNum = GetTotalMatchingItemNum();
			int iTotalPageNumber = (totalMatchingItemNum - 1) / MaxMatchingItemsNumber + 1;
			string text = GetLocResourceString(LocStringId.QueryBase_AdvPageGoto_Label).Replace("%2", iTotalPageNumber.ToString(NumberFormatInfo.CurrentInfo));
			string text2 = string.Empty;
			string text3 = GenerateHtmlElementID("advpg");
			if (1 == AdvancedPagingControlMode)
			{
				int num = (int)Math.Floor(Math.Log10(totalMatchingItemNum)) + 1;
				text2 = "<input id=\"" + text3 + "\" type=\"text\" value=\"" + (m_curPageNumber + 1).ToString(NumberFormatInfo.CurrentInfo) + "\" onkeydown=\"javascript:" + m_strScriptNameOnDirectPageToTextbox + "(this, event, '" + ResultListID + "', '" + (IsIE ? 1 : 0) + "')\" name=\"" + PrefixPartSpecificID("SPSDPT") + "\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(SearchCommon.GetLocResourceString(LocStringId.QueryBase_PagingControl_Title)) + "\" size=\"1\" maxlength=\"" + num.ToString(NumberFormatInfo.CurrentInfo) + "\" />";
			}
			else if (2 == AdvancedPagingControlMode)
			{
				StringBuilder stringBuilder = AcquireStringBuilder(128);
				stringBuilder.Append("<select id=\"");
				stringBuilder.Append(text3);
				stringBuilder.Append("\"");
				stringBuilder.Append(" name=\"");
				stringBuilder.Append(PrefixPartSpecificID("SPSDPT"));
				stringBuilder.Append("\" title=\"");
				stringBuilder.Append(HttpEncodingUtility.HtmlAttributeEncode(SearchCommon.GetLocResourceString(LocStringId.QueryBase_PagingControl_Title)));
				stringBuilder.Append("\" onchange=\"javascript:");
				stringBuilder.Append(m_strScriptNameOnDirectPageToDropDown);
				stringBuilder.Append("(this, '");
				stringBuilder.Append(ResultListID);
				stringBuilder.Append("')\" >\n");
				ArrayList pageNumbers = GetPageNumbers(iTotalPageNumber, m_curPageNumber + 1);
				for (int i = 0; i < pageNumbers.Count; i++)
				{
					stringBuilder.Append("<option value=\"");
					stringBuilder.Append(pageNumbers[i].ToString());
					stringBuilder.Append("\"");
					if (int.Parse(pageNumbers[i].ToString(), NumberFormatInfo.CurrentInfo) == m_curPageNumber + 1)
					{
						stringBuilder.Append(" selected ");
					}
					stringBuilder.Append(">");
					stringBuilder.Append(pageNumbers[i].ToString());
					stringBuilder.Append("</option>\n");
				}
				stringBuilder.Append("</select>\n");
				text2 = stringBuilder.ToString();
				ReleaseStringBuilder(stringBuilder);
			}
			result = text.Replace("%1", "<TDReplace></TDReplace>" + text2 + "<TDReplace></TDReplace>");
		}
		return result;
	}

	internal virtual Control CreateToolbarControlForAdvancedPagingControl()
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		if (SupportPaging && 3 != AdvancedPagingControlMode && m_endRowsOfCurrentPage >= 0)
		{
			int iTotalPageNumber = (GetTotalMatchingItemNum() - 1) / MaxMatchingItemsNumber + 1;
			string text = GetLocResourceString(LocStringId.QueryBase_AdvPageGoto_Label).Replace("%2", iTotalPageNumber.ToString(NumberFormatInfo.CurrentInfo));
			string value = HttpEncodingUtility.HtmlAttributeEncode(GetLocResourceString(LocStringId.QueryBase_PagingControl_Title));
			string iD = GenerateHtmlElementID("advpg");
			int num = text.IndexOf("%1");
			if (num < 0)
			{
				return null;
			}
			string text2 = ((num != 0) ? text.Substring(0, num) : string.Empty);
			string textRight = text.Substring(num + "%1".Length);
			if (1 == AdvancedPagingControlMode)
			{
				ToolBarTextBox val = new ToolBarTextBox();
				((Control)(object)val).ID = iD;
				((TextBox)(object)val).Text = (m_curPageNumber + 1).ToString(NumberFormatInfo.CurrentInfo);
				((WebControl)(object)val).Attributes.Add("title", value);
				val.ClientOnKeyDownScript = "javascript:" + m_strScriptNameOnDirectPageToTextbox + "(this, event, '" + ResultListID + "', '" + (IsIE ? 1 : 0) + "');";
				val.TextLeft = text2;
				val.TextRight = textRight;
				return (Control)(object)val;
			}
			if (2 == AdvancedPagingControlMode)
			{
				ToolBarDropDownList val2 = new ToolBarDropDownList();
				((Control)(object)val2).ID = iD;
				val2.Text = text2;
				((WebControl)(object)val2).Attributes.Add("title", value);
				val2.TextRight = textRight;
				val2.ClientOnChangeScript = "javascript:" + m_strScriptNameOnDirectPageToDropDown + "(this, '" + ResultListID + "');";
				ArrayList pageNumbers = GetPageNumbers(iTotalPageNumber, m_curPageNumber + 1);
				for (int i = 0; i < pageNumbers.Count; i++)
				{
					((ListControl)(object)val2).Items.Add(pageNumbers[i].ToString());
					if (int.Parse(pageNumbers[i].ToString(), NumberFormatInfo.CurrentInfo) == m_curPageNumber + 1)
					{
						((ListControl)(object)val2).SelectedIndex = i;
					}
				}
				return (Control)(object)val2;
			}
		}
		return null;
	}

	internal virtual Control CreateWssStylePagingControls()
	{
		if (!_SupportPaging || m_endRowsOfCurrentPage < 0)
		{
			return null;
		}
		bool isUIRightToLeft = SPContext.Current.Web.RegionalSettings.IsUIRightToLeft;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<td><table cellpadding=\"0\" cellspacing=\"0\" border=\"0\"><tr><td valign=\"center\">");
		CreateWssStylePagingImageHtml(stringBuilder, GenerateHtmlElementID("_pprev"), SPResource.GetString("multipagesPreviousPage", new object[0]), m_startRowsOfCurrentPage > 0, isUIRightToLeft ? "/_layouts/images/next.gif" : "/_layouts/images/prev.gif", "/_layouts/images/blank.gif", m_strScriptNameOnPageToPrevious);
		stringBuilder.Append("</td><td valign=\"center\" class=\"ms-listheaderlabel\" nowrap>");
		stringBuilder.Append("&nbsp;");
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, GetLocResourceString(LocStringId.QueryBase_WssStylePagingItemRange_Label), new object[2]
		{
			(m_startRowsOfCurrentPage + 1).ToString(Thread.CurrentThread.CurrentCulture.NumberFormat),
			(m_endRowsOfCurrentPage + 1).ToString(Thread.CurrentThread.CurrentCulture.NumberFormat)
		}));
		stringBuilder.Append("&nbsp;</td><td valign=\"center\">");
		CreateWssStylePagingImageHtml(stringBuilder, GenerateHtmlElementID("_pnext"), SPResource.GetString("multipagesNextPage", new object[0]), m_bHasMoreResults, isUIRightToLeft ? "/_layouts/images/prev.gif" : "/_layouts/images/next.gif", "/_layouts/images/blank.gif", m_strScriptNameOnPageToNext);
		stringBuilder.Append("</td></tr></table></td>");
		Literal literal = new Literal();
		literal.Text = SPHttpUtility.NoEncode(stringBuilder.ToString());
		return literal;
	}

	private void CreateWssStylePagingImageHtml(StringBuilder bldr, string id, string tooltip, bool enabled, string enabledImageFilename, string disabledImageFilename, string script)
	{
		string value = disabledImageFilename;
		if (enabled)
		{
			bldr.Append("<a href=\"#\" onclick=\"");
			bldr.Append(script);
			bldr.Append("('");
			bldr.Append(_ResultListID);
			bldr.Append("'); return false;\">");
			value = enabledImageFilename;
		}
		bldr.Append("<img id=\"");
		bldr.Append(id);
		bldr.Append("\" src=\"");
		bldr.Append(value);
		bldr.Append("\" border=\"0\" alt=\"");
		bldr.Append(SPEncode.HtmlEncode(tooltip));
		bldr.Append("\"/>");
		if (enabled)
		{
			bldr.Append("</a>");
		}
	}

	protected virtual void CreateActionMenusTemplates()
	{
		_ = SupportActionsMenu;
	}

	internal virtual void RegisterClientScriptHiddenControls()
	{
		string key = "SPS_SEARCH_GROUP_CONTROL_STYLE";
		if (!((Control)(object)this).Page.ClientScript.IsClientScriptBlockRegistered(key) && IsIE5Plus)
		{
			((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), key, "\r\n                    <STYLE>\r\n                        .groupShow{display:;}\r\n                        .groupHide{display:none;}\r\n                    </STYLE>\r\n                ");
		}
		if (!string.IsNullOrEmpty(m_str2ndRowShowHideClass) && !((Control)(object)this).Page.ClientScript.IsClientScriptBlockRegistered(m_str2ndRowShowHideClass) && IsIE5Plus)
		{
			((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), m_str2ndRowShowHideClass, "<style id=\"" + m_str2ndRowShowHideClass + "\">\n ." + m_str2ndRowShowHideClass + " { display: " + (m_bShowDetail ? "" : "none") + "; }\n</style>\n");
		}
		ScriptLink.Register(((Control)(object)this).Page, "search.js", false);
		((Control)(object)this).Page.ClientScript.RegisterHiddenField(m_strWhoFiredEventHiddenCtrlName, "Unknown");
		((Control)(object)this).Page.ClientScript.RegisterHiddenField(PrefixPartSpecificID("spssAPNH"), "0");
		((Control)(object)this).Page.ClientScript.RegisterHiddenField(m_strSortByColumnTitleHiddenCtrlName, m_strCurrentSortBy);
		((Control)(object)this).Page.ClientScript.RegisterHiddenField(m_strGroupByHiddenCtrlName, m_htGroupBy.Contains(m_strCurrentGroupByKey) ? m_htGroupBy[m_strCurrentGroupByKey].ToString() : "");
		((Control)(object)this).Page.ClientScript.RegisterHiddenField(m_strExpandAllHiddenCtrlName, m_bExpandAll.ToString().ToLower(CultureInfo.InvariantCulture));
		((Control)(object)this).Page.ClientScript.RegisterHiddenField(m_strShowHideDetailHiddenCtrlName, m_bShowDetail.ToString().ToLower(CultureInfo.InvariantCulture));
	}

	internal virtual string GetSearchClientScriptFile()
	{
		return string.Empty;
	}

	internal virtual void WriteClientScriptHiddenControls(StringBuilder sbReturn)
	{
		if (SupportPaging)
		{
			sbReturn.Append("<input type=\"hidden\" name=\"");
			sbReturn.Append(m_strBrowsedPageInfoHiddenCtrlName);
			sbReturn.Append("\" value=\"");
			sbReturn.Append(HttpEncodingUtility.HtmlAttributeEncode(m_strBrowsedPageInfo));
			sbReturn.Append("\" />");
		}
		if (m_nTotalGroupNumber > 0 && m_strGroupExpandCollapse != null && m_nTotalGroupNumber <= m_strGroupExpandCollapse.Length)
		{
			sbReturn.Append("<input type=\"hidden\" name=\"");
			sbReturn.Append(m_strGroupExpandCollapseHiddenCtrlName);
			sbReturn.Append("\" value=\"");
			sbReturn.Append(HttpEncodingUtility.HtmlAttributeEncode(m_strGroupExpandCollapse.Substring(0, m_nTotalGroupNumber)));
			sbReturn.Append("\" />");
		}
	}

	internal string GetUniqueIdInThisInstance()
	{
		m_iPrivateCounter++;
		return "__" + m_iPrivateCounter.ToString(NumberFormatInfo.CurrentInfo);
	}

	internal virtual string GenerateMenuButtonHtmlForItem(object oneDataRow, int iRow, string strHtmlInECB)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		if (!SupportActionsMenu)
		{
			return string.Empty;
		}
		string menuID = "doc";
		HtmlMenuButton val = new HtmlMenuButton();
		val.MenuID = menuID;
		((Control)(object)val).ID = PrefixPartSpecificID(iRow.ToString(NumberFormatInfo.CurrentInfo));
		val.DisplayHtml = strHtmlInECB;
		val.Parameters.Add("Url", m_strCurrentRowUrl);
		return val.RenderAsHtml();
	}

	internal virtual void GenerateHtmlForRowColumn(object oneDataRow, StringBuilder strColumnHtml, int iColumn)
	{
		if (m_rgColumnURIs == null || iColumn >= m_rgColumnURIs.Length || !IsResultTableContainsColumn(m_rgColumnURIs[iColumn]))
		{
			return;
		}
		object dataRowColumnValue = GetDataRowColumnValue(oneDataRow, m_rgColumnURIs[iColumn]);
		if (iColumn == 0)
		{
			if (!string.IsNullOrEmpty(m_strCurrentRowUrl))
			{
				string text = null;
				if (IsResultTableContainsColumn("HrefTitle"))
				{
					text = (string)GetDataRowColumnValue(oneDataRow, "HrefTitle");
				}
				strColumnHtml.Append("<a id=\"");
				strColumnHtml.Append("_t");
				strColumnHtml.Append("\" href=\"");
				strColumnHtml.Append(m_strCurrentRowUrlForAttributeValueUrl);
				strColumnHtml.Append("\"");
				if (!string.IsNullOrEmpty(text))
				{
					strColumnHtml.Append(" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(text) + "\"");
				}
				if (OpenNewWindowForMatchingItems)
				{
					strColumnHtml.Append(" target=\"_blank\"");
				}
				strColumnHtml.Append(">");
			}
			if (dataRowColumnValue != null && DBNull.Value != dataRowColumnValue && !string.IsNullOrEmpty(dataRowColumnValue.ToString()))
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(dataRowColumnValue.ToString()));
			}
			else
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(GetLocResourceString(LocStringId.QueryBase_ItemRowColumnNullValue_Text)));
			}
			if (!string.IsNullOrEmpty(m_strCurrentRowUrl))
			{
				strColumnHtml.Append("</a>");
			}
		}
		else if (dataRowColumnValue != null && DBNull.Value != dataRowColumnValue && !string.IsNullOrEmpty(dataRowColumnValue.ToString()))
		{
			if (dataRowColumnValue.GetType() == DateTime.Now.GetType())
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(SearchCommon.FormatUTCTimeToTodayYesterday(m_si, (DateTime)dataRowColumnValue)));
			}
			else if (dataRowColumnValue is Control)
			{
				Control control = dataRowColumnValue as Control;
				StringWriter writer = new StringWriter(strColumnHtml, CultureInfo.CurrentCulture);
				HtmlTextWriter writer2 = new HtmlTextWriter(writer);
				control.RenderControl(writer2);
			}
			else
			{
				strColumnHtml.Append(SPHttpUtility.HtmlEncode(dataRowColumnValue.ToString()));
			}
		}
	}

	internal virtual string GenerateHtmlControlsBeforeIcon(object oneDataRow, int iIndexOfItemInGroup)
	{
		return null;
	}

	internal virtual string GetItemUrl(object oneDataRow)
	{
		if (IsResultTableContainsColumn("DAV:href"))
		{
			object dataRowColumnValue = GetDataRowColumnValue(oneDataRow, "DAV:href");
			if (dataRowColumnValue == null || DBNull.Value == dataRowColumnValue)
			{
				return string.Empty;
			}
			m_strCurrentRowCrawledUrl = dataRowColumnValue.ToString();
			return m_strCurrentRowCrawledUrl;
		}
		return string.Empty;
	}

	internal virtual string GetItemUrlForClickOnClient(int iIndexOfItemInDataSet, int iIndexOfItemInGroup)
	{
		return "javascript:GoToItemUrl('" + GenerateHtmlElementID("_i" + iIndexOfItemInDataSet.ToString(NumberFormatInfo.CurrentInfo) + "_g" + iIndexOfItemInGroup.ToString(NumberFormatInfo.CurrentInfo)) + "_t')";
	}

	internal virtual string GetItemUrlOnClient(int iIndexOfItemInDataSet, int iIndexOfItemInGroup)
	{
		return "GetItemUrl('" + GenerateHtmlElementID("_i" + iIndexOfItemInDataSet.ToString(NumberFormatInfo.CurrentInfo) + "_g" + iIndexOfItemInGroup.ToString(NumberFormatInfo.CurrentInfo)) + "_t')";
	}

	internal virtual string GetItemUrlOnClientPost(int iIndexOfItemInDataSet, int iIndexOfItemInGroup)
	{
		return "unescape(GetItemUrl('" + GenerateHtmlElementID("_i" + iIndexOfItemInDataSet.ToString(NumberFormatInfo.CurrentInfo) + "_g" + iIndexOfItemInGroup.ToString(NumberFormatInfo.CurrentInfo)) + "_t'))";
	}

	internal void InitSpacingHashTable()
	{
		m_rgSpacingStyle = new string[11];
		switch (SpacingStyleSheetID)
		{
		default:
			m_rgSpacingStyle[0] = "0px";
			m_rgSpacingStyle[1] = "20px";
			m_rgSpacingStyle[2] = "30px";
			m_rgSpacingStyle[3] = "5px";
			m_rgSpacingStyle[4] = "2px";
			m_rgSpacingStyle[5] = "2px";
			m_rgSpacingStyle[6] = "6px";
			m_rgSpacingStyle[7] = "6px";
			m_rgSpacingStyle[8] = "3px";
			m_rgSpacingStyle[9] = "7px";
			m_rgSpacingStyle[10] = "15px";
			break;
		case 11:
		case 12:
			m_rgSpacingStyle[0] = "15px";
			m_rgSpacingStyle[1] = "20px";
			m_rgSpacingStyle[2] = "30px";
			m_rgSpacingStyle[3] = "2px";
			m_rgSpacingStyle[5] = "16px";
			m_rgSpacingStyle[6] = "2px";
			m_rgSpacingStyle[7] = "6px";
			m_rgSpacingStyle[8] = "12px";
			m_rgSpacingStyle[9] = "7px";
			m_rgSpacingStyle[10] = "15px";
			break;
		case 31:
			m_rgSpacingStyle[0] = "0px";
			m_rgSpacingStyle[1] = "0px";
			m_rgSpacingStyle[2] = "30px";
			m_rgSpacingStyle[3] = "5px";
			m_rgSpacingStyle[4] = "2px";
			m_rgSpacingStyle[5] = "2px";
			m_rgSpacingStyle[6] = "6px";
			m_rgSpacingStyle[7] = "6px";
			m_rgSpacingStyle[8] = "3px";
			m_rgSpacingStyle[9] = "7px";
			m_rgSpacingStyle[10] = "15px";
			break;
		case 32:
			m_rgSpacingStyle[0] = "0px";
			m_rgSpacingStyle[1] = "0px";
			m_rgSpacingStyle[2] = "30px";
			m_rgSpacingStyle[3] = "5px";
			m_rgSpacingStyle[4] = "2px";
			m_rgSpacingStyle[5] = "2px";
			m_rgSpacingStyle[6] = "6px";
			m_rgSpacingStyle[7] = "6px";
			m_rgSpacingStyle[8] = "3px";
			m_rgSpacingStyle[9] = "7px";
			m_rgSpacingStyle[10] = "15px";
			break;
		case 33:
			m_rgSpacingStyle[0] = "0px";
			m_rgSpacingStyle[1] = "0px";
			m_rgSpacingStyle[2] = "30px";
			m_rgSpacingStyle[3] = "5px";
			m_rgSpacingStyle[4] = "2px";
			m_rgSpacingStyle[5] = "2px";
			m_rgSpacingStyle[6] = "6px";
			m_rgSpacingStyle[7] = "6px";
			m_rgSpacingStyle[8] = "3px";
			m_rgSpacingStyle[9] = "2px";
			m_rgSpacingStyle[10] = "5px";
			break;
		case 41:
			m_rgSpacingStyle[0] = "8px";
			m_rgSpacingStyle[1] = "0px";
			m_rgSpacingStyle[2] = "0px";
			m_rgSpacingStyle[3] = "0px";
			m_rgSpacingStyle[4] = "2px";
			m_rgSpacingStyle[5] = "5px";
			m_rgSpacingStyle[6] = "0px";
			m_rgSpacingStyle[7] = "0px";
			m_rgSpacingStyle[8] = "2px";
			m_rgSpacingStyle[9] = "7px";
			m_rgSpacingStyle[10] = "5px";
			break;
		case 42:
			m_rgSpacingStyle[0] = "0px";
			m_rgSpacingStyle[1] = "0px";
			m_rgSpacingStyle[2] = "20px";
			m_rgSpacingStyle[3] = "5px";
			m_rgSpacingStyle[4] = "0px";
			m_rgSpacingStyle[5] = "0px";
			m_rgSpacingStyle[6] = "0px";
			m_rgSpacingStyle[7] = "0px";
			m_rgSpacingStyle[8] = "0px";
			m_rgSpacingStyle[9] = "7px";
			m_rgSpacingStyle[10] = "15px";
			break;
		case 43:
			m_rgSpacingStyle[0] = "5px";
			m_rgSpacingStyle[1] = "0px";
			m_rgSpacingStyle[2] = "0px";
			m_rgSpacingStyle[3] = "0px";
			m_rgSpacingStyle[4] = "3px";
			m_rgSpacingStyle[5] = "0px";
			m_rgSpacingStyle[6] = "7px";
			m_rgSpacingStyle[7] = "6px";
			m_rgSpacingStyle[8] = "3px";
			m_rgSpacingStyle[9] = "6px";
			m_rgSpacingStyle[10] = "6px";
			break;
		case 60:
		case 70:
			m_rgSpacingStyle[0] = "0px";
			m_rgSpacingStyle[1] = "20px";
			m_rgSpacingStyle[2] = "30px";
			m_rgSpacingStyle[3] = "5px";
			m_rgSpacingStyle[4] = "0px";
			m_rgSpacingStyle[5] = "2px";
			m_rgSpacingStyle[6] = "6px";
			m_rgSpacingStyle[7] = "6px";
			m_rgSpacingStyle[8] = "0px";
			m_rgSpacingStyle[9] = "7px";
			m_rgSpacingStyle[10] = "15px";
			break;
		case 51:
			break;
		}
	}

	internal virtual string GetSpacing(SpacingStyle spacingKey)
	{
		if (m_rgSpacingStyle[(int)spacingKey] != null)
		{
			return m_rgSpacingStyle[(int)spacingKey];
		}
		return string.Empty;
	}

	internal virtual void GenerateHtmlOneRowForOneItem(object oneDataRow, StringBuilder sbRenderRowHtml, int rowID, string strStyleClass, int iIndexOfItemInDataSet, int iIndexOfItemInGroup)
	{
		string text = GenerateHtmlElementID("_i" + iIndexOfItemInDataSet.ToString(NumberFormatInfo.CurrentInfo) + "_g" + iIndexOfItemInGroup.ToString(NumberFormatInfo.CurrentInfo));
		if (rowID == 0)
		{
			sbRenderRowHtml.Append("<td align=\"" + HttpEncodingUtility.HtmlAttributeEncode(SiteInfo.GetRightAlignValue()) + "\" ");
			if (ShowRankForEachItem)
			{
				sbRenderRowHtml.Append("valign=\"top\" class=\"ms-descriptiontext\">");
				sbRenderRowHtml.Append(iIndexOfItemInDataSet);
			}
			else
			{
				sbRenderRowHtml.Append(">");
			}
			sbRenderRowHtml.Append("</td>\n");
			if (SupportGroupIcon)
			{
				sbRenderRowHtml.Append("<td></td>\n");
			}
			if (SupportItemIcon)
			{
				sbRenderRowHtml.Append("<td");
				sbRenderRowHtml.Append(SupportRowSeparator ? (" class=\"ms-vb2 ms-srchAlignTop\" " + ImageColumnStyleOverride) : string.Empty);
				sbRenderRowHtml.Append(" valign='middle' style='padding-" + HttpEncodingUtility.HtmlAttributeEncode(SiteInfo.GetLeftAlignValue()) + ":2px' align='" + HttpEncodingUtility.HtmlAttributeEncode(SiteInfo.GetLeftAlignValue()) + "'>\n");
				sbRenderRowHtml.Append(GenerateHtmlForItemIcon(oneDataRow, iIndexOfItemInDataSet, iIndexOfItemInGroup, text));
				sbRenderRowHtml.Append("</td>\n");
			}
			for (int i = 0; i < ColumnNumberForEachItem; i++)
			{
				string empty = string.Empty;
				empty = (SupportRowSeparator ? (empty + " class=\"ms-vb2 ms-srchAlignTop\"") : ((i != 0) ? (empty + " " + OtherColumnStyleClassWhenNoSeparator) : (empty + " class=\"" + HttpEncodingUtility.HtmlAttributeEncode(FirstColumnStyleClassWhenNoSeparator) + "\"")));
				string value = string.Empty;
				if (SupportHtmlIDForEachColumn)
				{
					value = " id=\"" + text + i.ToString(NumberFormatInfo.CurrentInfo) + "\"";
				}
				StringBuilder stringBuilder = AcquireStringBuilder(256);
				if (i == 0 && SupportActionsMenu)
				{
					sbRenderRowHtml.Append("<td valign=\"top\"");
					sbRenderRowHtml.Append(value);
					sbRenderRowHtml.Append(" ");
					sbRenderRowHtml.Append(empty);
					sbRenderRowHtml.Append(" style=\"padding-top:3px;padding-" + HttpEncodingUtility.HtmlAttributeEncode(SiteInfo.GetRightAlignValue()) + ":0px;padding-" + HttpEncodingUtility.HtmlAttributeEncode(SiteInfo.GetLeftAlignValue()) + ":");
					sbRenderRowHtml.Append(GetSpacing(SpacingStyle.FirstColumnPaddingLeft));
					sbRenderRowHtml.Append(IsIE55Plus ? ";word-wrap:break-word" : string.Empty);
					sbRenderRowHtml.Append("\">");
					GenerateHtmlForRowColumn(oneDataRow, stringBuilder, i);
					stringBuilder.Replace(" id=\"", " id=\"" + HttpEncodingUtility.HtmlAttributeEncode(text));
					string value2 = GenerateMenuButtonHtmlForItem(oneDataRow, iIndexOfItemInDataSet, stringBuilder.ToString());
					if (string.IsNullOrEmpty(value2))
					{
						sbRenderRowHtml.Append(stringBuilder.ToString());
					}
					else
					{
						sbRenderRowHtml.Append(value2);
					}
				}
				else
				{
					sbRenderRowHtml.Append("<td valign=\"top\"");
					sbRenderRowHtml.Append(value);
					sbRenderRowHtml.Append(empty);
					sbRenderRowHtml.Append(" style=\"padding-top:" + TopPadding.ToString(NumberFormatInfo.CurrentInfo) + "px;padding-" + HttpEncodingUtility.HtmlAttributeEncode(SiteInfo.GetRightAlignValue()) + ":");
					if (i == ColumnNumberForEachItem - 1)
					{
						sbRenderRowHtml.Append(GetSpacing(SpacingStyle.PartPaddingRight));
					}
					else
					{
						sbRenderRowHtml.Append("0px");
					}
					if (m_rgColumnWidths != null && m_rgColumnWidths.Length > i)
					{
						sbRenderRowHtml.Append(";width:");
						sbRenderRowHtml.Append(HttpEncodingUtility.HtmlAttributeEncode(m_rgColumnWidths[i]));
					}
					if (IsIE55Plus)
					{
						sbRenderRowHtml.Append(";word-wrap:break-word");
					}
					sbRenderRowHtml.Append(";padding-" + HttpEncodingUtility.HtmlAttributeEncode(SiteInfo.GetLeftAlignValue()) + ":");
					if (i == 0)
					{
						sbRenderRowHtml.Append(GetSpacing(SpacingStyle.FirstColumnPaddingLeft));
					}
					else
					{
						sbRenderRowHtml.Append(GetSpacing(SpacingStyle.NormalColumnPaddingLeft));
					}
					sbRenderRowHtml.Append((FixLayout && i == 0) ? ";height:100%" : string.Empty);
					sbRenderRowHtml.Append("\"");
					if (i == ColumnNumberForEachItem - 1 && !string.IsNullOrEmpty(LastColumnAlign))
					{
						sbRenderRowHtml.Append(" align=\"");
						sbRenderRowHtml.Append(HttpEncodingUtility.HtmlAttributeEncode(LastColumnAlign));
						sbRenderRowHtml.Append("\"");
					}
					sbRenderRowHtml.Append(">");
					GenerateHtmlForRowColumn(oneDataRow, stringBuilder, i);
					if (stringBuilder.Length == 0)
					{
						sbRenderRowHtml.Append("&nbsp;");
					}
					else
					{
						sbRenderRowHtml.Append(stringBuilder.ToString().Replace(" id=\"", " id=\"" + text));
					}
				}
				ReleaseStringBuilder(stringBuilder);
				sbRenderRowHtml.Append("</td>\n");
			}
			sbRenderRowHtml.Append("<td></td>");
		}
		else
		{
			if (rowID <= 0)
			{
				return;
			}
			int num = rowID + ColumnNumberForEachItem - 1;
			if (m_rgColumnURIs.Length > num && IsResultTableContainsColumn(m_rgColumnURIs[num]))
			{
				object dataRowColumnValue = GetDataRowColumnValue(oneDataRow, m_rgColumnURIs[num]);
				if (dataRowColumnValue != null && DBNull.Value != dataRowColumnValue && !string.IsNullOrEmpty(dataRowColumnValue.ToString()))
				{
					sbRenderRowHtml.Append(HtmlTableCellBeforeFirstColumn);
					sbRenderRowHtml.Append("<td id=\"");
					sbRenderRowHtml.Append(text);
					sbRenderRowHtml.Append("_x\"");
					sbRenderRowHtml.Append(" class=\"ms-vb\" colspan=\"");
					sbRenderRowHtml.Append((TotalColumnNumber - ColSpanBeforeFirstColumn - 1).ToString(NumberFormatInfo.CurrentInfo));
					sbRenderRowHtml.Append("\" style=\"padding-" + HttpEncodingUtility.HtmlAttributeEncode(SiteInfo.GetLeftAlignValue()) + ":");
					sbRenderRowHtml.Append(GetSpacing(SpacingStyle.FirstColumnPaddingLeft));
					sbRenderRowHtml.Append("\">");
					sbRenderRowHtml.Append(SPHttpUtility.HtmlEncode(dataRowColumnValue.ToString()));
					sbRenderRowHtml.Append("</td><td></td>\n");
				}
			}
		}
	}

	private void RenderOneGroup(GroupRenderInfo gri, StringBuilder sbReturn, int nMaxPreview, bool bExpaned)
	{
		if (m_error.IsFatal)
		{
			return;
		}
		int index = gri.index;
		if (m_bNeedGroupBy && !string.IsNullOrEmpty(gri.strHTMLGroupTitle))
		{
			sbReturn.Append("<tr");
			if (RenderActionMenuOnGroupTitle)
			{
				string actionsMenuControlIconIDForRow = GetActionsMenuControlIconIDForRow(index + MaxMatchingItemsNumber + 1);
				string value = (SupportActionsMenu ? ("; " + actionsMenuControlIconIDForRow + ".style.visibility='visible' ") : "");
				string value2 = (SupportActionsMenu ? ("; " + actionsMenuControlIconIDForRow + ".style.visibility='hidden' ") : "");
				sbReturn.Append(" onmouseover=\"");
				sbReturn.Append(value);
				sbReturn.Append("\"\r\n    onmouseout=\"");
				sbReturn.Append(value2);
				sbReturn.Append("\" ");
			}
			else
			{
				string actionsMenuControlIconIDForRow2 = GetActionsMenuControlIconIDForRow(index + MaxMatchingItemsNumber + 1);
				sbReturn.Append(" id='");
				sbReturn.Append(actionsMenuControlIconIDForRow2);
				sbReturn.Append("'");
			}
			sbReturn.Append(">\n<td>&nbsp;</td><td style=\"padding-top:");
			sbReturn.Append(GetSpacing(SpacingStyle.VAboveGroup));
			sbReturn.Append(";\" colspan=\"");
			sbReturn.Append((ColSpanNumberForGroupTitle > 0) ? ColSpanNumberForGroupTitle.ToString(NumberFormatInfo.CurrentInfo) : (TotalColumnNumber - 1).ToString(NumberFormatInfo.CurrentInfo));
			sbReturn.Append("\" axis=\"axG");
			sbReturn.Append(index.ToString(NumberFormatInfo.CurrentInfo));
			sbReturn.Append("\">");
			sbReturn.Append(gri.strHTMLGroupTitle);
			sbReturn.Append(GenerateHtmlGroupTitleStatisticsSuffix(gri, index));
			sbReturn.Append("</td></tr>\n");
		}
		if (SupportGroupBy && m_bNeedGroupBy)
		{
			if (RenderRowSeparatorAfterTheGroupTitle)
			{
				sbReturn.Append(GetHTMLRowForGroupSectionLine());
			}
			if (_GroupColumns == 1)
			{
				sbReturn.Append("<tr height=\"");
				sbReturn.Append(GetSpacing(SpacingStyle.VBelowGroupTitle));
				sbReturn.Append("\"><td></td></tr>\n");
			}
		}
		else if (SupportGroupBy && !m_bNeedGroupBy && _GroupColumns == 1)
		{
			sbReturn.Append("<tr height=\"");
			sbReturn.Append(GetSpacing(SpacingStyle.VAboveGroup));
			sbReturn.Append("\"><td></td></tr>\n");
		}
		int num = ((!m_bSupportTrimMatchingItemsToStart) ? m_startRowsOfCurrentPage : 0);
		int num2 = 0;
		gri.cTotalPreviewedItems = 0;
		int num3 = 100 / _GroupColumns;
		int num4 = TotalColumnNumber + 1;
		if (_GroupColumns > 1)
		{
			sbReturn.Append("<tr><td colspan='" + num4.ToString(NumberFormatInfo.CurrentInfo) + "'><table width='100%' cellspacing='0' cellpadding='0'>");
		}
		foreach (int rgItem in gri.rgItems)
		{
			string text;
			if (IsIE5Plus && (!EnableSmartGrouping || gri.cTotalNumberOfItems > 2) && num2 >= nMaxPreview && !gri.bIgnorePreviewLimit && gri.cTotalNumberOfItems > nMaxPreview + _GroupColumns)
			{
				text = ((!bExpaned) ? "groupHide" : "groupShow");
			}
			else
			{
				text = string.Empty;
				if (gri.cTotalPreviewedItems % 2 == 0 && UseAlternatingColors)
				{
					text = AlternatingCssClass;
				}
				gri.cTotalPreviewedItems++;
			}
			if (_GroupColumns > 1)
			{
				if (num2 % _GroupColumns == 0)
				{
					string text2 = GenerateHtmlElementID("_g" + gri.index.ToString(NumberFormatInfo.CurrentInfo) + "_r" + int.MaxValue.ToString(NumberFormatInfo.CurrentInfo));
					sbReturn.Append("<tr id='" + text2 + "' class='" + text + "'>");
				}
				sbReturn.Append("<td width='" + num3.ToString(NumberFormatInfo.CurrentInfo) + "%'>");
			}
			object row = GetRow(rgItem + num);
			if (_GroupColumns > 1)
			{
				sbReturn.Append("<table width='100%' cellpadding='0' cellspacing='0'>");
			}
			bool flag = RenderOneItem(row, sbReturn, rgItem + num, num2, text, gri.index);
			if (_GroupColumns > 1)
			{
				sbReturn.Append("</table>");
			}
			num2++;
			if (_GroupColumns > 1)
			{
				sbReturn.Append("</td>");
				if (num2 % _GroupColumns == 0 || num2 == gri.cTotalNumberOfItems)
				{
					if (num2 == gri.cTotalNumberOfItems)
					{
						int num6 = num2 % _GroupColumns;
						for (int i = 0; i < _GroupColumns - num6; i++)
						{
							sbReturn.Append("<td width='" + num3.ToString(NumberFormatInfo.CurrentInfo) + "%'></td>");
						}
					}
					sbReturn.Append("</tr>");
				}
			}
			if (!flag)
			{
				break;
			}
		}
		if (_GroupColumns > 1)
		{
			sbReturn.Append("</table></td></tr>");
		}
		GenerateHtmlGroupFooter(gri, bExpaned, sbReturn);
	}

	private void PerformGroupBy(int nRowsReturned, string strGroupByColumnName, GroupRenderInfo[] rgGRI, out int nRowsGrouped)
	{
		m_nTotalGroupNumber = 0;
		nRowsGrouped = 0;
		if (nRowsReturned <= 0)
		{
			return;
		}
		Hashtable hashtable = new Hashtable();
		for (nRowsGrouped = 0; nRowsGrouped < nRowsReturned; nRowsGrouped++)
		{
			object row = GetRow(nRowsGrouped + ((!m_bSupportTrimMatchingItemsToStart) ? m_startRowsOfCurrentPage : 0));
			m_strCurrentRowContentClass = (IsResultTableContainsColumn("DAV:contentclass") ? GetDataRowColumnValue(row, "DAV:contentclass").ToString() : string.Empty);
			GroupKeyInfo[] array = (m_bNeedGroupBy ? GetResultRowGroupKey(row, strGroupByColumnName) : new GroupKeyInfo[1]
			{
				new GroupKeyInfo()
			});
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].strGroupKey;
				if (!CaseSensitiveForGrouping)
				{
					text = text.ToLower(CultureInfo.InvariantCulture);
				}
				if (hashtable.Contains(text))
				{
					bool fInsert = false;
					if ("urn:schemas.microsoft.com:fulltextqueryinfo:sitename" == strGroupByColumnName && ("STS_Web" == m_strCurrentRowContentClass || "urn:content-classes:team" == m_strCurrentRowContentClass) && IsResultTableContainsColumn("urn:schemas-microsoft-com:office:office#ows_SiteName") && GetDataRowColumnValue(row, "urn:schemas-microsoft-com:office:office#ows_SiteName").ToString() == text)
					{
						fInsert = true;
					}
					rgGRI[(int)hashtable[text]].AddOneItem(nRowsGrouped, fInsert);
					break;
				}
				if (m_nTotalGroupNumber < MaxGroupsNumber)
				{
					hashtable.Add(text, m_nTotalGroupNumber);
					rgGRI[m_nTotalGroupNumber].gki = array[i];
					rgGRI[m_nTotalGroupNumber].strHTMLGroupTitle = GenerateHtmlGroupTitle(row, strGroupByColumnName, array[i], m_nTotalGroupNumber);
					rgGRI[m_nTotalGroupNumber].index = m_nTotalGroupNumber;
					rgGRI[m_nTotalGroupNumber].gki.strGroupDescription = array[i].strGroupDescription;
					rgGRI[m_nTotalGroupNumber].AddOneItem(nRowsGrouped, fInsert: false);
					m_nTotalGroupNumber++;
					continue;
				}
				if (i != 0)
				{
					break;
				}
				return;
			}
		}
	}

	internal virtual void ReSortGroupBeforeRender(ref GroupRenderInfo[] rgGRI)
	{
	}

	internal virtual void CreateManagementToolBarControl()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		m_ctrlManagementToolBar = (Control)new ToolBar();
		((Control)(ToolBar)m_ctrlManagementToolBar).ID = ResultListID + "_MGMTs";
		((ToolBar)m_ctrlManagementToolBar).Orientation = (ToolBarOrientation)0;
		((Control)(object)this).Controls.Add(m_ctrlManagementToolBar);
	}

	internal virtual void AddControlToManagementControl(Control ctrl)
	{
		if (ctrl != null)
		{
			int selectedIndex = 0;
			DropDownList dropDownList = ctrl as DropDownList;
			if (dropDownList != null)
			{
				selectedIndex = dropDownList.SelectedIndex;
			}
			m_ctrlManagementToolBar.Controls.Add(ctrl);
			if (dropDownList != null)
			{
				dropDownList.SelectedIndex = selectedIndex;
			}
		}
	}

	internal virtual void AddControlsToManagementControl(Control[] rgCtrls)
	{
		if (rgCtrls != null)
		{
			for (int i = 0; i < rgCtrls.Length; i++)
			{
				AddControlToManagementControl(rgCtrls[i]);
			}
		}
	}

	internal virtual void PreRenderManagementControl()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		if (IncludeManagementControls)
		{
			Control ctrl = CreateToolBarDropDownListForSortByControl();
			Control ctrl2 = CreateToolBarDropDownListForGroupByControl();
			Control ctrl3 = CreateToolBarButtonForToggleDetailControl();
			Control[] rgCtrls = CreateToolBarButtonForExpandCollapseAllControls();
			Control ctrl4 = CreateToolBarButtonForSubscribeControl();
			Control[] array = CreateToolBarButtonForPagingControls();
			AddControlToManagementControl(ctrl);
			AddControlToManagementControl(ctrl2);
			AddControlToManagementControl(ctrl3);
			AddControlsToManagementControl(rgCtrls);
			AddControlToManagementControl(ctrl4);
			RenderSubclassTools();
			if (array != null)
			{
				ToolBarCenterSpace ctrl5 = new ToolBarCenterSpace();
				AddControlToManagementControl((Control)(object)ctrl5);
			}
			AddControlsToManagementControl(array);
		}
	}

	internal virtual void RenderSubclassTools()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (OutOfContext || base.TemplateMode || (OnlyShowUpUnderPortalSite && !((WebPartLoc)this).UnderPortalSite))
		{
			return;
		}
		try
		{
			if (IncludeManagementControls)
			{
				CreateManagementToolBarControl();
			}
			m_ctrlResultList = new LiteralControl();
			((Control)(object)this).Controls.Add(m_ctrlResultList);
			if (SupportActionsMenu)
			{
				CreateActionMenusTemplates();
			}
		}
		catch (Exception ex)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Fatal, GetLocResourceString(LocStringId.QueryBase_ErrorRenderingResult_Text));
			m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex.ToString());
			m_objQueryHandle = null;
		}
	}

	internal virtual void SetDataColumnSchema(object objSchema)
	{
		string[] array = ParseToStringArray((string)objSchema);
		m_dataStorage.SetSchema(array);
		m_nSchemaColums = array.Length;
	}

	internal virtual void AddOneDataRow(object objNewRow)
	{
		object[] dataRow = (object[])objNewRow;
		m_dataStorage.AddRow(dataRow);
	}

	internal virtual void SetCurrentRow(int iRowID)
	{
		m_dataStorage.SetCurrentRow(iRowID);
	}

	protected virtual object GetCurrentRow()
	{
		return m_dataStorage.GetCurrentRow();
	}

	internal virtual object GetRow(int iRowID)
	{
		return m_dataStorage.GetRow(iRowID);
	}

	protected virtual int GetTotalResultRowNumber()
	{
		return m_dataStorage.GetTotalRowNumber();
	}

	internal virtual object GetDataRowColumnValue(object oneDataRow, object objColumnURI)
	{
		object[] array = (object[])oneDataRow;
		int columnID = m_dataStorage.GetColumnID(objColumnURI);
		return array[columnID];
	}

	internal virtual object GetDataRowColumnValue(int iRowIDInResultTable, object objColumnURI)
	{
		SetCurrentRow(iRowIDInResultTable);
		return m_dataStorage.GetCurrentRowColumnValue((string)objColumnURI);
	}

	internal virtual object GetDataRowColumnValue(int iRowIDInResultTable, int iColumnID)
	{
		SetCurrentRow(iRowIDInResultTable);
		return m_dataStorage.GetCurrentRowColumnValue(iColumnID);
	}

	internal virtual object GetCurrentDataRowColumnValue(object objColumnURI)
	{
		return m_dataStorage.GetCurrentRowColumnValue((string)objColumnURI);
	}

	internal virtual object GetCurrentDataRowColumnValue(int iColumnID)
	{
		return m_dataStorage.GetCurrentRowColumnValue(iColumnID);
	}

	protected virtual object GetQueryResults(object queryHandle)
	{
		return m_dataStorage;
	}

	internal virtual object GetQueryResultsDataTable(object objQueryResults)
	{
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		if (OutOfContext)
		{
			((WebPartLoc)this).RenderOutOfContextMode(writer);
		}
		else
		{
			if (OnlyShowUpUnderPortalSite && !((WebPartLoc)this).UnderPortalSite)
			{
				return;
			}
			if (base.TemplateMode)
			{
				try
				{
					((WebPartLoc)this).RenderTemplateMode(writer);
					return;
				}
				catch (Exception)
				{
					throw;
				}
			}
			try
			{
				((WebPartLoc)this).RenderWebPart(writer);
			}
			catch (Exception ex2)
			{
				try
				{
					m_error.AddMessage(QueryUIError.ErrorLevel.Fatal, GetLocResourceString(LocStringId.QueryBase_ErrorRenderingResult_Text));
					m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex2.ToString());
					writer.Write(m_error.ToHtmlString());
				}
				catch
				{
				}
			}
		}
	}

	internal virtual string GetDisplayHtmlForNoResults()
	{
		return SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(TextForNoResults);
	}

	protected override void OnPreRender(object sender, EventArgs e)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between I4 and Unknown
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		if (IsAdminContextOnly && ((((WebPart)this).ZoneID != null && ((WebPart)this).ZoneID.Length > 0) || 2 != (int)PageInfo.GetPageInfo().PageContext) && !(((Control)(object)this).Page is ProfileAdminPage))
		{
			OutOfContext = true;
		}
		if (OutOfContext || base.TemplateMode || (OnlyShowUpUnderPortalSite && !((WebPartLoc)this).UnderPortalSite))
		{
			return;
		}
		StringBuilder stringBuilder = null;
		int num = 0;
		try
		{
			RegisterClientScriptHiddenControls();
			int nRowsGrouped = 0;
			GroupRenderInfo[] rgGRI = new GroupRenderInfo[MaxGroupsNumber];
			string strGroupByColumnName = null;
			m_bNeedGroupBy = m_strCurrentGroupByKey != m_strGroupByNoneKey;
			if (m_bNeedGroupBy)
			{
				strGroupByColumnName = m_htGroupBy[m_strCurrentGroupByKey].ToString();
			}
			m_objQueryResults = GetQueryResults(m_objQueryHandle);
			m_objQueryResultsTable = GetQueryResultsDataTable(m_objQueryResults);
			num = ((m_objQueryResults != null) ? GetTotalResultRowNumber() : 0);
			if (num <= 0 && m_objQueryResults != null)
			{
				m_error.AddEncodedMessage(QueryUIError.ErrorLevel.Warning, GetDisplayHtmlForNoResults());
			}
			if (num < 0)
			{
				num = 0;
			}
			if (num > m_endRowsOfCurrentPage - m_startRowsOfCurrentPage + 1)
			{
				num = m_endRowsOfCurrentPage - m_startRowsOfCurrentPage + 1;
				m_bHasMoreResults = true;
			}
			else
			{
				m_bHasMoreResults = false;
			}
			if (num > 0)
			{
				for (int i = 0; i < MaxGroupsNumber; i++)
				{
					rgGRI[i] = new GroupRenderInfo();
				}
				PerformGroupBy(num, strGroupByColumnName, rgGRI, out nRowsGrouped);
			}
			if (!m_bHasMoreResults)
			{
				m_bHasMoreResults = nRowsGrouped < num;
			}
			m_endRowsOfCurrentPage = m_startRowsOfCurrentPage + nRowsGrouped - 1;
			stringBuilder = ((!UseHugeStringBuilderBuffer) ? new StringBuilder(BufMinAllocSize + num * BufAllocForEachItem) : AcquireHugeStringBuilder(BufMinAllocSize + num * BufAllocForEachItem));
			stringBuilder.Append("<table id=\"");
			stringBuilder.Append(PrefixPartSpecificID("SRCHRES"));
			stringBuilder.Append("\"");
			if (SupportRowSeparator && IsIE && !IsFirefox)
			{
				stringBuilder.Append(" rules=\"rows\" ");
			}
			if (FixLayout)
			{
				stringBuilder.Append(" style=\"TABLE-LAYOUT: fixed;\" ");
			}
			else
			{
				stringBuilder.Append(" width=\"100%\" ");
			}
			stringBuilder.Append(" class=\"ms-qrblinks\" ");
			stringBuilder.Append(" border=\"0\" cellpadding=\"1\" cellspacing=\"0\">\n");
			stringBuilder.Append(GenerateHTMLFirstRowforLayoutControl());
			GenerateHtmlResultHeader(stringBuilder);
			if (num > 0)
			{
				int nMaxPreview = MaxGroupPreviewNum;
				if (EnableSmartGrouping && m_nTotalGroupNumber <= 1)
				{
					nMaxPreview = MaxMatchingItemsNumber;
				}
				else if (EnableSmartGrouping && m_nTotalGroupNumber == 2)
				{
					nMaxPreview = Math.Max(MaxGroupPreviewNum, (3 - m_nTotalGroupNumber) * 2);
				}
				if (!m_bNeedGroupBy)
				{
					nMaxPreview = MaxMatchingItemsNumber;
				}
				if (SupportGroupBy && m_bNeedGroupBy && ShouldReSortGroupBeforeRender)
				{
					ReSortGroupBeforeRender(ref rgGRI);
				}
				for (int i = 0; i < m_nTotalGroupNumber; i++)
				{
					bool bExpaned = m_bExpandAll;
					if (m_strGroupExpandCollapse != null && m_strGroupExpandCollapse.Length > i)
					{
						bExpaned = m_strGroupExpandCollapse[i] == '1';
					}
					RenderOneGroup(rgGRI[i], stringBuilder, nMaxPreview, bExpaned);
				}
			}
			if (m_error.IsFatal || num <= 0)
			{
				string value = m_error.ToHtmlString();
				if (!string.IsNullOrEmpty(value) && m_error.HasError)
				{
					stringBuilder.Append("<tr><td>");
					if (FixLayout)
					{
						stringBuilder.Append("&nbsp;");
					}
					else
					{
						string text = SafeGetResourceFileUrl((ResourceFileContext)3, "blank.gif");
						if (text.Length > 0)
						{
							stringBuilder.Append("<img src=\"");
							stringBuilder.Append(SearchCommon.EncodeTrustedAttributeValueUrl(text));
							stringBuilder.Append("\" alt=\"\" height=1 style=\"width: ");
							stringBuilder.Append(GetSpacing(SpacingStyle.PartPaddingLeft));
							stringBuilder.Append("\">");
						}
						else
						{
							stringBuilder.Append("&nbsp;");
						}
					}
					stringBuilder.Append("</td><td id=\"spssb_nn\" colspan=\"");
					stringBuilder.Append((TotalColumnNumber - 1).ToString(NumberFormatInfo.CurrentInfo));
					stringBuilder.Append("\">");
					stringBuilder.Append(value);
					stringBuilder.Append("</td></tr>");
				}
			}
			if (stringBuilder != null)
			{
				stringBuilder.Append(GenerateHtmlResultFooter());
				stringBuilder.Append("</table>");
				WriteClientScriptHiddenControls(stringBuilder);
				m_ctrlResultList.Text = SPHttpUtility.NoEncode(stringBuilder.ToString());
				if (UseHugeStringBuilderBuffer)
				{
					ReleaseHugeStringBuilder(stringBuilder);
				}
			}
			if (IncludeManagementControls)
			{
				PreRenderManagementControl();
			}
		}
		catch (Exception ex)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Fatal, GetLocResourceString(LocStringId.QueryBase_ErrorRenderingResult_Text));
			m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex.ToString());
		}
	}

	internal virtual string GetItemIconUrl(object oneDataRow, string strContentclass, string strFileName, int iPixelSize, out string strDescription)
	{
		strDescription = string.Empty;
		return string.Empty;
	}

	internal string GetHTMLRowForSectionLineSeparator(int nColSpan)
	{
		return GetHTMLRowForSectionLineSeparator(nColSpan, 1, "ms-sectionline");
	}

	internal string GetHTMLRowForSectionLineSeparator(int nColSpan, int iHeight)
	{
		return GetHTMLRowForSectionLineSeparator(nColSpan, iHeight, "ms-sectionline");
	}

	internal string GetHTMLRowForSectionLineSeparator(int nColSpan, int iHeight, string strStyle)
	{
		return m_strSecionSeparatorTemplate.Replace("_COLSPAN_", nColSpan.ToString(NumberFormatInfo.CurrentInfo)).Replace("_HEIGHT_", iHeight.ToString(NumberFormatInfo.CurrentInfo)).Replace("__STYLECLASS__", HttpEncodingUtility.HtmlAttributeEncode(strStyle));
	}

	internal virtual string GetHTMLRowForGroupSectionLine()
	{
		return "<tr height=1><td></td><td colspan=" + (TotalColumnNumber - 1).ToString(NumberFormatInfo.CurrentInfo) + " height=1 class=\"ms-smallsectionline\"><img alt=\"ghr\" src=\"" + SearchCommon.EncodeTrustedAttributeValueUrl(SafeGetResourceFileUrl((ResourceFileContext)3, "blank.gif")) + "\" height=\"1\"></td><td></td></tr>";
	}

	private string GenerateHTMLFirstRowforLayoutControl()
	{
		StringBuilder stringBuilder = AcquireStringBuilder(256);
		stringBuilder.Append("\r\n                <tr height=\"1px\">\r\n                    <td style=\"width: ");
		stringBuilder.Append(GetSpacing(SpacingStyle.PartPaddingLeft));
		stringBuilder.Append("\"></td>");
		if (SupportGroupIcon)
		{
			stringBuilder.Append("\r\n                    <td width=\"16px\"></td>");
		}
		if (SupportItemIcon)
		{
			stringBuilder.Append("\r\n                    <td width=\"");
			stringBuilder.Append(HttpEncodingUtility.HtmlAttributeEncode(IconColumnWidth));
			stringBuilder.Append("\"></td>");
		}
		for (int i = 0; i < ColumnNumberForEachItem; i++)
		{
			stringBuilder.Append("<td \r\n                        ");
			if (m_rgColumnWidths != null && m_rgColumnWidths.Length > i)
			{
				stringBuilder.Append("width=\"");
				stringBuilder.Append(HttpEncodingUtility.HtmlAttributeEncode(m_rgColumnWidths[i]));
				stringBuilder.Append("\"");
			}
			if (i > 0)
			{
				stringBuilder.Append(" style=\"padding-" + HttpEncodingUtility.HtmlAttributeEncode(SiteInfo.GetLeftAlignValue()) + ":");
				stringBuilder.Append(GetSpacing(SpacingStyle.NormalColumnPaddingLeft));
				stringBuilder.Append("\"");
			}
			stringBuilder.Append(">");
			if (m_rgColumnDisplayNames != null && m_rgColumnDisplayNames.Length > i && FixLayout && IsIE && !IsFirefox)
			{
				stringBuilder.Append(SPHttpUtility.HtmlEncode(m_rgColumnDisplayNames[i]));
			}
			stringBuilder.Append("</td>");
		}
		stringBuilder.Append("</tr>");
		string result = stringBuilder.ToString();
		ReleaseStringBuilder(stringBuilder);
		return result;
	}

	internal virtual bool IsResultTableContainsColumn(string colName)
	{
		return m_dataStorage.ContainsColumn(colName);
	}

	internal ArrayList GetGroupByKeys()
	{
		return m_rgGroupByKeys;
	}

	internal Hashtable GetGroupByHashTable()
	{
		return m_htGroupBy;
	}

	internal string GetCurrentGroupByKey()
	{
		return m_strCurrentGroupByKey;
	}

	internal ArrayList GetSortByKeys()
	{
		return m_rgSortByKeys;
	}

	internal int GetTotalGroupNumber()
	{
		return m_nTotalGroupNumber;
	}

	internal Hashtable GetSortByHashTable()
	{
		return m_htSortBy;
	}

	internal string GetCurrentSortBy()
	{
		string text = m_strCurrentSortBy;
		if (text.IndexOf('"') == 0)
		{
			int num = text.LastIndexOf('"');
			if (num > 0)
			{
				text = text.Substring(1, num - 1);
			}
		}
		foreach (object key in m_htSortBy.Keys)
		{
			if (m_htSortBy[key].ToString().IndexOf(text) == 0)
			{
				return key.ToString();
			}
		}
		return string.Empty;
	}

	internal string GetCurrentSortByURI()
	{
		return m_strCurrentSortBy;
	}

	internal string GetCookieNameTemplate()
	{
		return PrefixPartSpecificID(AppendTypeNameWebpart("_COOKIE_"));
	}
}
