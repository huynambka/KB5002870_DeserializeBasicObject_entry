using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

public class MetadataNavigationContext
{
	internal delegate List<string> ConfigPageBreakawayUrlCallbackType();

	internal const string MetadataNavigationContextPropName = "MOSS_MetadataNavigationContext";

	private const string MetadataNavigationHintsPropPrefix = "mossMDNHints";

	internal const string ContextCachedListViewCamlQueryPropName = "MOSS_CachedListViewCamlQuery";

	internal const string ContextCachedListViewFieldFilterOpsPropName = "MOSS_CachedListViewFieldFilterOps";

	internal const char TreePathSeparator = '\b';

	internal const string FallbackPanelBeginText = "<DIV><STRONG>";

	internal const string FallbackIntroSuggestionTextSeparator = "</STRONG> ";

	internal const string FallbackPanelEndText = "</DIV>";

	internal const string FieldNameSeparator = ",";

	private const string prepareMDNScript = "function loadMDN2() { EnsureScript('MDN.js', typeof(loadFilterFn), null); }\r\nfunction loadMDN1() { ExecuteOrDelayUntilScriptLoaded(loadMDN2, 'sp.ribbon.js'); }\r\n_spBodyOnLoadFunctionNames.push('loadMDN1');";

	private bool isConfigPageMode;

	private bool isConfigPageFoldersOnly;

	private bool addedPageInitEventHandler;

	private MetadataHierarchyDataSourceControl hierarchyDataSourceControl;

	private KeyFiltersControl keyFiltersControl;

	private XsltListViewWebPart xsltListViewWebPart;

	private SPDataSource listViewDataSource;

	private SPContext currentSPContext;

	private Guid contextWebId = Guid.Empty;

	private SPWeb contextSPWeb;

	private Guid contextListId = Guid.Empty;

	private SPList contextSPList;

	private SPResourcePath contextFolderPath;

	private bool fIsTaxNodeSelected;

	private bool fShowIncludeDescendantsUI;

	private bool fIncludeDescendants;

	private bool forceIncludeDescendantsOff;

	private bool retrievedMDSettings;

	private MetadataNavigationSettings contextMDSettings;

	private Dictionary<Guid, Dictionary<Guid, MetadataNavigationHints>> metadataNavigationHintsPerWeb = new Dictionary<Guid, Dictionary<Guid, MetadataNavigationHints>>();

	private Dictionary<Guid, Dictionary<Guid, MetadataNavigationHints>> metadataNavigationHintsToUpdatePerWeb = new Dictionary<Guid, Dictionary<Guid, MetadataNavigationHints>>();

	private bool useCurrentPageUrl;

	private bool m_canUseMetaDataNavOnCurrentListView;

	private string selectedTreeField;

	private Guid taxTermId;

	private string selectedTreeFilterValue;

	private bool initializedSelectedPathAndTreeValues;

	private static readonly Guid s_guidLogTaxonomyUsageInMetadataNav = new Guid("{D434E9E8-B386-44A5-80F8-9F463DBAC13D}");

	private SPViewScope? forceViewScope;

	private bool haveAlreadyPerformedDataBinding;

	private ParsedCamlQuery contextCamlQueryParsed;

	private List<KeyValuePair<string, FilterOperation>> cachedAndedFilterOps = new List<KeyValuePair<string, FilterOperation>>();

	private QueryClauseCollection overrideQueryClauseCache = new QueryClauseCollection();

	private bool? m_isListRootFolder = null;

	private string m_folderPath;

	private string uniqueNodePath;

	private string selectedNodePath;

	private List<string> m_configPageBreakawayUrls;

	private IndexedListQueryExecutionContext queryExecutionContext;

	private int fallbackLimitId = -1;

	private string indexKey = string.Empty;

	private bool selectedNodeViewSettingsInitialized;

	private NodeViewSettings selectedNodeViewSettings;

	private Dictionary<Guid, string> webIdToServerRelativeUrlCache;

	private Dictionary<Guid, SPWeb> webTreeCache;

	public static MetadataNavigationContext Current
	{
		get
		{
			MetadataNavigationContext result = null;
			if (HttpContext.Current != null)
			{
				result = GetContext(HttpContext.Current);
			}
			return result;
		}
	}

	internal bool IsConfigPageMode
	{
		get
		{
			return isConfigPageMode;
		}
		set
		{
			isConfigPageMode = value;
		}
	}

	internal bool IsConfigPageFoldersOnly
	{
		get
		{
			return isConfigPageFoldersOnly;
		}
		set
		{
			isConfigPageFoldersOnly = value;
		}
	}

	internal bool HideFoldersNode
	{
		get
		{
			if (!IsConfigPageMode && NavigationSettings != null)
			{
				return NavigationSettings.HideFoldersNode;
			}
			return false;
		}
	}

	public MetadataHierarchyDataSourceControl HierarchyDataSourceControl
	{
		get
		{
			return hierarchyDataSourceControl;
		}
		set
		{
			EnsurePageInitEventHandling(value);
			hierarchyDataSourceControl = value;
		}
	}

	public KeyFiltersControl KeyFiltersControl
	{
		get
		{
			return keyFiltersControl;
		}
		set
		{
			EnsurePageInitEventHandling((Control)(object)value);
			keyFiltersControl = value;
		}
	}

	public XsltListViewWebPart XsltListViewWebPart
	{
		get
		{
			return xsltListViewWebPart;
		}
		set
		{
			xsltListViewWebPart = value;
			if (value != null)
			{
				EnsurePageInitEventHandling((Control)(object)value);
				((Control)(object)xsltListViewWebPart).DataBinding += XsltListViewWebPart_DataBinding;
				((Control)(object)xsltListViewWebPart).PreRender += XsltListViewWebPart_PreRender;
			}
		}
	}

	public SPDataSource ListViewDataSource
	{
		get
		{
			return listViewDataSource;
		}
		set
		{
			listViewDataSource = value;
			if (value != null)
			{
				EnsurePageInitEventHandling((Control)(object)value);
				listViewDataSource.Selecting += ListViewDataSource_Selecting;
			}
		}
	}

	private SPContext CurrentSPContext
	{
		get
		{
			return currentSPContext;
		}
		set
		{
			currentSPContext = value;
		}
	}

	public Guid WebId => contextWebId;

	public SPWeb Web => contextSPWeb;

	public Guid ListId => contextListId;

	public SPList List => contextSPList;

	public string FolderUrl => contextFolderPath.DecodedUrl;

	public SPResourcePath FolderUrlPath => contextFolderPath;

	public bool IsTaxNodeSelected => fIsTaxNodeSelected;

	public bool ShowIncludeDescendantsUI
	{
		get
		{
			if (fShowIncludeDescendantsUI)
			{
				return !forceIncludeDescendantsOff;
			}
			return false;
		}
	}

	public bool IncludeDescendants
	{
		get
		{
			if (fIncludeDescendants)
			{
				return !forceIncludeDescendantsOff;
			}
			return false;
		}
	}

	public MetadataNavigationSettings NavigationSettings
	{
		get
		{
			if (!retrievedMDSettings && Web != null && Guid.Empty != ListId)
			{
				contextMDSettings = MetadataNavigationSettings.GetMetadataNavigationSettings(Web, ListId);
				retrievedMDSettings = true;
			}
			return contextMDSettings;
		}
	}

	public bool UseCurrentPageUrl
	{
		get
		{
			return useCurrentPageUrl;
		}
		set
		{
			useCurrentPageUrl = value;
		}
	}

	internal bool ShowKeyFilters
	{
		get
		{
			if (XsltListViewWebPart != null && NavigationSettings != null && NavigationSettings.IsEnabled && NavigationSettings.ConfiguredKeyFilters.Count != 0 && KeyFiltersControl != null && !IsConfigPageMode)
			{
				return currentSPContext.ItemId == 0;
			}
			return false;
		}
	}

	private static bool IsTemporaryGridView
	{
		get
		{
			if (HttpContext.Current == null)
			{
				return false;
			}
			NameValueCollection queryString = HttpContext.Current.Request.QueryString;
			string[] values = queryString.GetValues("ShowInGrid");
			if (values != null)
			{
				if (!(values[0] == "True") && !(values[0] == "true"))
				{
					return values[0] == "TRUE";
				}
				return true;
			}
			return false;
		}
	}

	internal bool CanUseMetaDataNavOnCurrentListView
	{
		get
		{
			if (m_canUseMetaDataNavOnCurrentListView || xsltListViewWebPart != null || (ListId != Guid.Empty && currentSPContext.ItemId != 0))
			{
				return !IsTemporaryGridView;
			}
			return false;
		}
		set
		{
			m_canUseMetaDataNavOnCurrentListView = value;
		}
	}

	internal bool CanUseMetaDataNavOnCurrentTreeView
	{
		get
		{
			bool result = SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.TreeViewEnabled;
			if (!CanUseMetaDataNavOnCurrentListView)
			{
				return result;
			}
			return true;
		}
	}

	internal string SelectedTreeField
	{
		get
		{
			if (string.IsNullOrEmpty(selectedTreeField))
			{
				InitializeSelectedPathAndTreeValues();
			}
			return selectedTreeField;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				selectedTreeField = string.Empty;
			}
			else
			{
				selectedTreeField = value;
			}
		}
	}

	internal Guid TaxTermId => taxTermId;

	internal MetadataNavigationHierarchy SelectedHierarchy { get; private set; }

	private SPTreeView SPTreeView { get; set; }

	internal TreeNode SelectedNode
	{
		get
		{
			if (SPTreeView != null)
			{
				return ((TreeView)(object)SPTreeView).FindNode(SelectedNodePath);
			}
			return null;
		}
	}

	internal string SelectedDataPath
	{
		get
		{
			TreeNode selectedNode = SelectedNode;
			if (selectedNode == null)
			{
				return string.Empty;
			}
			return selectedNode.DataPath;
		}
	}

	internal string SelectedTreeFilterValue
	{
		get
		{
			if (string.IsNullOrEmpty(selectedTreeFilterValue))
			{
				InitializeSelectedPathAndTreeValues();
			}
			return selectedTreeFilterValue;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				selectedTreeFilterValue = string.Empty;
			}
			else
			{
				selectedTreeFilterValue = value;
			}
		}
	}

	internal static bool TreeNodeWasClicked => !string.IsNullOrEmpty(HttpContext.Current.Request.Params["_spTreeNodeClicked"]);

	internal SPViewScope? ForceViewScope
	{
		get
		{
			return forceViewScope;
		}
		set
		{
			forceViewScope = value;
		}
	}

	internal static string CachedListViewCamlQuery
	{
		get
		{
			string text = HttpContext.Current.Items["MOSS_CachedListViewCamlQuery"] as string;
			if (string.IsNullOrEmpty(text))
			{
				text = string.Empty;
			}
			return text;
		}
		set
		{
			HttpContext.Current.Items["MOSS_CachedListViewCamlQuery"] = value;
		}
	}

	internal List<KeyValuePair<string, FilterOperation>> CachedListViewFieldFilterOps
	{
		get
		{
			HttpContext.Current.Items["MOSS_CachedListViewFieldFilterOps"] = cachedAndedFilterOps;
			return cachedAndedFilterOps;
		}
		set
		{
			cachedAndedFilterOps = value;
			HttpContext.Current.Items["MOSS_CachedListViewFieldFilterOps"] = cachedAndedFilterOps;
		}
	}

	internal QueryClauseCollection AllAndedQueryClauses
	{
		get
		{
			if (contextCamlQueryParsed == null)
			{
				return null;
			}
			return contextCamlQueryParsed.AllAndedClauses;
		}
	}

	internal bool IsListRootFolder
	{
		get
		{
			if (!m_isListRootFolder.HasValue)
			{
				CompareFolderUrlToListUrl();
			}
			return m_isListRootFolder.Value;
		}
	}

	protected string FolderPath
	{
		get
		{
			if (m_folderPath == null)
			{
				CompareFolderUrlToListUrl();
			}
			return m_folderPath;
		}
	}

	public string UniqueNodePath
	{
		get
		{
			if (string.IsNullOrEmpty(uniqueNodePath))
			{
				uniqueNodePath = string.Empty;
			}
			return uniqueNodePath;
		}
	}

	public string SelectedNodePath
	{
		get
		{
			if (string.IsNullOrEmpty(selectedNodePath))
			{
				InitializeSelectedPathAndTreeValues();
			}
			return selectedNodePath;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				selectedNodePath = string.Empty;
			}
			else
			{
				selectedNodePath = value;
			}
		}
	}

	internal ConfigPageBreakawayUrlCallbackType ConfigPageBreakawayUrlCallback { get; set; }

	internal List<string> ConfigPageBreakawayUrls
	{
		get
		{
			if (m_configPageBreakawayUrls == null)
			{
				if (ConfigPageBreakawayUrlCallback != null)
				{
					m_configPageBreakawayUrls = ConfigPageBreakawayUrlCallback();
				}
				else
				{
					m_configPageBreakawayUrls = new List<string>();
				}
			}
			return m_configPageBreakawayUrls;
		}
		set
		{
			m_configPageBreakawayUrls = value;
		}
	}

	private bool HasCurrentLargeListException
	{
		get
		{
			Exception webPartException = ((DataFormWebPart)XsltListViewWebPart).WebPartException;
			return IndexedListQueryExecutionContext.IsLargeListException(webPartException);
		}
	}

	internal bool IsInFallbackMode => FallbackLimitId > 0;

	internal int FallbackLimitId => fallbackLimitId;

	internal string IndexKey => indexKey;

	internal NodeViewSettings SelectedNodeViewSettings
	{
		get
		{
			if (!selectedNodeViewSettingsInitialized)
			{
				selectedNodeViewSettingsInitialized = true;
				MetadataNavigationSettings navigationSettings = NavigationSettings;
				if (navigationSettings == null)
				{
					return null;
				}
				Guid fieldId = ((SelectedHierarchy == null) ? Guid.Empty : SelectedHierarchy.FieldId);
				selectedNodeViewSettings = navigationSettings.LookupNodeSettingsRecursiveFolderHint(List, fieldId, UniqueNodePath, FolderUrl);
			}
			return selectedNodeViewSettings;
		}
	}

	internal bool IsAssetPickerMode
	{
		get
		{
			if (!IsConfigPageMode && UseCurrentPageUrl && HierarchyDataSourceControl != null)
			{
				return !string.IsNullOrEmpty(HierarchyDataSourceControl.AdditionalQueryString);
			}
			return false;
		}
	}

	internal bool IsSingleListMode
	{
		get
		{
			if (!IsConfigPageMode)
			{
				if (ListId != Guid.Empty && WebId != Guid.Empty && !Web.TreeViewEnabled)
				{
					return !UseCurrentPageUrl;
				}
				return false;
			}
			return true;
		}
	}

	internal bool HideTreeWhenKeyFiltersOnly
	{
		get
		{
			if (IsSingleListMode && !IsConfigPageMode && NavigationSettings != null)
			{
				return (NavigationSettings.NavigationHints & (MetadataNavigationHints.HasMetadataHierarchies | MetadataNavigationHints.HasKeyFilters)) == MetadataNavigationHints.HasKeyFilters;
			}
			return false;
		}
	}

	private Dictionary<Guid, string> WebIdToServerRelativeUrlCache
	{
		get
		{
			if (webIdToServerRelativeUrlCache == null)
			{
				webIdToServerRelativeUrlCache = new Dictionary<Guid, string>();
				AddCachedWebServerRelativeUrl(SPContext.Current.Web.ID, SPContext.Current.Web.ServerRelativeUrl);
				AddCachedWebServerRelativeUrl(WebId, Web.ServerRelativeUrl);
			}
			return webIdToServerRelativeUrlCache;
		}
	}

	internal Dictionary<Guid, SPWeb> WebTreeCache
	{
		get
		{
			if (webTreeCache == null)
			{
				webTreeCache = new Dictionary<Guid, SPWeb>();
				webTreeCache.Add(SPContext.Current.Web.ID, SPContext.Current.Web);
				if (WebId != SPContext.Current.Web.ID)
				{
					webTreeCache.Add(WebId, Web);
				}
			}
			return webTreeCache;
		}
	}

	private MetadataNavigationContext()
	{
	}

	private MetadataNavigationContext(HttpContext context)
	{
		currentSPContext = SPContext.GetContext(context);
		if (currentSPContext != null && currentSPContext.Web != null)
		{
			SetNewContextLocation(CurrentSPContext.Web, CurrentSPContext.List, CurrentSPContext.RootFolderUrl);
		}
	}

	public static MetadataNavigationContext GetContext(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		MetadataNavigationContext metadataNavigationContext = (MetadataNavigationContext)context.Items["MOSS_MetadataNavigationContext"];
		if (metadataNavigationContext == null)
		{
			metadataNavigationContext = new MetadataNavigationContext(context);
			context.Items["MOSS_MetadataNavigationContext"] = metadataNavigationContext;
		}
		return metadataNavigationContext;
	}

	internal void EnsurePageInitEventHandling(Control controlOnPage)
	{
		if (!addedPageInitEventHandler && controlOnPage != null && controlOnPage.Page != null && NavigationSettings != null && NavigationSettings.IsEnabled)
		{
			controlOnPage.Page.InitComplete += Page_InitComplete;
			controlOnPage.Page.Unload += Page_Unload;
			addedPageInitEventHandler = true;
		}
	}

	private void ClearSelectedPathAndTreeValues()
	{
		SelectedNodePath = null;
		SelectedTreeField = null;
		SelectedTreeFilterValue = null;
		initializedSelectedPathAndTreeValues = false;
	}

	public void SetNewContextLocation(SPWeb web, SPList list, string folderUrl)
	{
		SetNewContextLocation(web, list, SPResourcePath.FromLegacyUrl(folderUrl), null);
	}

	public void SetNewContextLocation(SPWeb web, SPList list, SPResourcePath folderPath)
	{
		SetNewContextLocation(web, list, folderPath, null);
	}

	internal void SetNewContextLocation(SPWeb web, SPList list, SPResourcePath folderPath, NameValueCollection queryString)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		Guid guid = ((list == null) ? Guid.Empty : list.ID);
		SPResourcePath val = ((list == null || SPResourcePath.IsNullOrEmpty(folderPath)) ? SPResourcePath.FromDecodedUrl("") : folderPath);
		bool flag = contextWebId == web.ID && contextListId == guid;
		ClearSelectedPathAndTreeValues();
		contextSPWeb = web;
		contextWebId = web.ID;
		contextSPList = list;
		contextListId = guid;
		contextFolderPath = val;
		ULS.SendTraceTag(892497511u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "MetadataNavigationContext initialized location web \"{0}\"[{1}] list \"{2}\"[{3}] folder[{4}]", web.Title, web.ID.ToString("B", CultureInfo.InvariantCulture), (list == null) ? "{No List}" : list.Title, contextListId.ToString("B", CultureInfo.InvariantCulture), contextFolderPath.DecodedUrl);
		contextMDSettings = null;
		retrievedMDSettings = false;
		if (HierarchyDataSourceControl != null)
		{
			HierarchyDataSourceControl.ResetUnderlyingSPDataSourceContext();
		}
		if (ShowKeyFilters && !flag)
		{
			KeyFiltersControl.ResetCurrentFiltersForm();
		}
		if (queryString != null)
		{
			InitializeSelectedPathAndTreeValues(queryString);
		}
	}

	internal void ForceTreeDescendentsOff()
	{
		fIncludeDescendants = false;
		fShowIncludeDescendantsUI = false;
		forceIncludeDescendantsOff = true;
	}

	internal MetadataNavigationHints? GetMetadataNavigationHintsForList(SPWeb web, Guid listGuid)
	{
		ICachedArea cachedArea = MetadataNavigationSettings.GetCachedArea(web);
		MetadataNavigationHints? result = GetMetadataNavigationHintsForList(webProperties: (cachedArea == null) ? web.AllProperties : cachedArea.Properties, webGuid: web.ID, listGuid: listGuid);
		if (!result.HasValue)
		{
			MetadataNavigationSettings metadataNavigationSettings = MetadataNavigationSettings.GetMetadataNavigationSettings(web, listGuid, checkWebPropHint: false);
			if (metadataNavigationSettings != null)
			{
				result = metadataNavigationSettings.NavigationHints;
				AddPendingWebCacheUpdateEntry(web.ID, listGuid, result.Value);
			}
		}
		return result;
	}

	internal static MetadataNavigationHints? GetMetadataNavigationHintsForListStatic(Guid webGuid, Hashtable webProperties, Guid listGuid)
	{
		MetadataNavigationContext metadataNavigationContext = new MetadataNavigationContext();
		return metadataNavigationContext.GetMetadataNavigationHintsForList(webGuid, webProperties, listGuid);
	}

	internal MetadataNavigationHints? GetMetadataNavigationHintsForList(Guid webGuid, Hashtable webProperties, Guid listGuid)
	{
		EnsureCachedMetadataNavigationHintsForWeb(webGuid, webProperties);
		if (!metadataNavigationHintsPerWeb[webGuid].ContainsKey(listGuid))
		{
			return null;
		}
		return metadataNavigationHintsPerWeb[webGuid][listGuid];
	}

	private void EnsureCachedMetadataNavigationHintsForWeb(Guid webGuid, Hashtable webProperties)
	{
		if (metadataNavigationHintsPerWeb.ContainsKey(webGuid))
		{
			return;
		}
		metadataNavigationHintsPerWeb[webGuid] = new Dictionary<Guid, MetadataNavigationHints>();
		foreach (DictionaryEntry webProperty in webProperties)
		{
			string text = webProperty.Key as string;
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(new char[1] { '_' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length == 2 && string.CompareOrdinal(array[0], "mossMDNHints") == 0)
				{
					PopulateMetadataNavigationHintsCacheForList(webGuid, webProperty.Value as string, CommonUtility.GuidFromString(array[1]));
				}
			}
		}
	}

	private void PopulateMetadataNavigationHintsCacheForList(Guid webGuid, string webPropValue, Guid listGuid)
	{
		int result = -1;
		if (Guid.Empty != listGuid && !string.IsNullOrEmpty(webPropValue) && int.TryParse(webPropValue, out result))
		{
			metadataNavigationHintsPerWeb[webGuid][listGuid] = (MetadataNavigationHints)result;
		}
		ULS.SendTraceTag(1702191416u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.VerboseEx, "Found MetadataNavigationHints: [{0}]_[{1}] = [{2}]{3}", webGuid.ToString(), listGuid.ToString(), webPropValue, (-1 == result) ? "*Entry is not valid and ignored*" : string.Empty);
	}

	internal static void AddEntryAndUpdateWebCache(SPWeb web, SPList sourceList, MetadataNavigationHints hintsToUpdate)
	{
		MetadataNavigationContext metadataNavigationContext = Current;
		if (metadataNavigationContext == null)
		{
			metadataNavigationContext = new MetadataNavigationContext();
			metadataNavigationContext.SetNewContextLocation(web, sourceList, string.Empty);
		}
		metadataNavigationContext.AddPendingWebCacheUpdateEntry(web.ID, sourceList.ID, hintsToUpdate);
		metadataNavigationContext.UpdateAllPendingWebCachedMetadataNavigationHints();
	}

	internal void AddPendingWebCacheUpdateEntry(Guid webGuid, Guid listGuid, MetadataNavigationHints hintsToUpdate)
	{
		if (!metadataNavigationHintsToUpdatePerWeb.ContainsKey(webGuid))
		{
			metadataNavigationHintsToUpdatePerWeb[webGuid] = new Dictionary<Guid, MetadataNavigationHints>();
		}
		if (!metadataNavigationHintsPerWeb.ContainsKey(webGuid))
		{
			metadataNavigationHintsPerWeb[webGuid] = new Dictionary<Guid, MetadataNavigationHints>();
		}
		ULSCat msoulscat_DLC_DM = ULSCat.msoulscat_DLC_DM;
		object[] array = new object[4]
		{
			webGuid.ToString(),
			listGuid.ToString(),
			null,
			null
		};
		int num = (int)hintsToUpdate;
		array[2] = num.ToString(CultureInfo.InvariantCulture);
		array[3] = hintsToUpdate.ToString();
		ULS.SendTraceTag(1702191417u, msoulscat_DLC_DM, ULSTraceLevel.Medium, "Pending update MetadataNavigationHints for Web[{0}]List[{1}] = {2} ({3})", array);
		metadataNavigationHintsToUpdatePerWeb[webGuid][listGuid] = hintsToUpdate;
		metadataNavigationHintsPerWeb[webGuid][listGuid] = hintsToUpdate;
	}

	private void UpdateAllPendingWebCachedMetadataNavigationHints()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		ElevatedSiteAndWebProcessor val = null;
		if (metadataNavigationHintsToUpdatePerWeb.Count == 0)
		{
			return;
		}
		SPMonitoredScope val2 = new SPMonitoredScope("Update MDNavigationHints web cache");
		try
		{
			SPSite site = Web.Site;
			SPWeb web = Web;
			if (val == null)
			{
				val = (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0006: Expected O, but got Unknown
					SuppressAccessDeniedRedirectInScope val3 = new SuppressAccessDeniedRedirectInScope();
					try
					{
						foreach (KeyValuePair<Guid, Dictionary<Guid, MetadataNavigationHints>> item in metadataNavigationHintsToUpdatePerWeb)
						{
							UpdateWebCachedMetadataNavigationHints(siteElev, item.Key, item.Value);
						}
						metadataNavigationHintsToUpdatePerWeb = new Dictionary<Guid, Dictionary<Guid, MetadataNavigationHints>>();
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				};
			}
			CommonUtilities.RunWithElevatedSiteAndWebEx(site, web, false, false, val);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private static void UpdateWebCachedMetadataNavigationHints(SPSite siteElev, Guid webGuid, Dictionary<Guid, MetadataNavigationHints> listHintsForWeb)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		if (listHintsForWeb.Count == 0)
		{
			return;
		}
		bool updatedProps = false;
		CodeToRun val = null;
		SPWeb webElev = siteElev.OpenWeb(webGuid);
		try
		{
			SPWeb obj = webElev;
			if (val == null)
			{
				val = (CodeToRun)delegate
				{
					foreach (KeyValuePair<Guid, MetadataNavigationHints> item in listHintsForWeb)
					{
						string text = "mossMDNHints_" + item.Key.ToString();
						string text2 = ((int)item.Value).ToString(CultureInfo.InvariantCulture);
						if (webElev.AllProperties.Contains(text) && webElev.AllProperties[text] as string == text2)
						{
							ULS.SendTraceTag(1702191664u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Skip Redundant update MetadataNavigationHints for Web[{0}]List[{1}] = {2} ({3})", webGuid.ToString(), text, text2, item.Value.ToString());
						}
						else
						{
							ULS.SendTraceTag(1702191665u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Updating MetadataNavigationHints for Web[{0}]List[{1}] = {2} ({3})", webGuid.ToString(), text, text2, item.Value.ToString());
							webElev.AllProperties[text] = text2;
							updatedProps = true;
						}
					}
					if (updatedProps)
					{
						ULS.SendTraceTag(1702191666u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Calling web.Update() for MetadataNavigationHints Web[{0}]", webGuid.ToString());
						try
						{
							webElev.Update();
						}
						catch (Exception ex)
						{
							ULS.SendExceptionTag(1702191667u, ULSCat.msoulscat_DLC_DM, ex, "Error Updating MetadataNavigationHints for Web[{0}]", webGuid.ToString());
						}
					}
				};
			}
			CmsSecurityUtilities.RunWithAllowUnsafeUpdates(obj, val);
		}
		finally
		{
			if (webElev != null)
			{
				((IDisposable)webElev).Dispose();
			}
		}
	}

	private Page GetCurrentPageObject()
	{
		Page page = ((HierarchyDataSourceControl != null) ? HierarchyDataSourceControl.Page : null);
		page = ((page == null && KeyFiltersControl != null) ? ((Control)(object)KeyFiltersControl).Page : page);
		page = ((page == null && ListViewDataSource != null) ? ((Control)(object)ListViewDataSource).Page : page);
		return (page == null && XsltListViewWebPart != null) ? ((Control)(object)XsltListViewWebPart).Page : page;
	}

	internal XsltListViewWebPart GetCurrentXsltListViewWebPart()
	{
		return GetCurrentXsltListViewWebPart(GetCurrentPageObject());
	}

	internal static XsltListViewWebPart GetCurrentXsltListViewWebPart(Page currentPage)
	{
		if (currentPage == null)
		{
			return null;
		}
		WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(currentPage);
		SPWebPartManager val = (SPWebPartManager)(object)((currentWebPartManager is SPWebPartManager) ? currentWebPartManager : null);
		if (val != null && ((WebPartManager)(object)val).WebParts != null && ((WebPartManager)(object)val).WebParts.Count > 0)
		{
			WebPart webPart = ((WebPartManager)(object)val).WebParts[0];
			return (XsltListViewWebPart)(object)((webPart is XsltListViewWebPart) ? webPart : null);
		}
		return null;
	}

	private void InitializeSelectedPathAndTreeValues()
	{
		InitializeSelectedPathAndTreeValues(null);
	}

	private void InitializeSelectedPathAndTreeValues(NameValueCollection queryString)
	{
		if (initializedSelectedPathAndTreeValues)
		{
			return;
		}
		initializedSelectedPathAndTreeValues = true;
		selectedTreeField = string.Empty;
		selectedTreeFilterValue = string.Empty;
		selectedNodePath = string.Empty;
		if (queryString == null)
		{
			if (HttpContext.Current == null)
			{
				return;
			}
			queryString = HttpContext.Current.Request.QueryString;
		}
		if (!CanUseMetaDataNavOnCurrentTreeView)
		{
			return;
		}
		MetadataNavigationSettings navigationSettings = NavigationSettings;
		if (!SPKillSwitch.IsActivated(s_guidLogTaxonomyUsageInMetadataNav, "3/7/2017", "LogTaxonomyUsageInMetadataNav") && navigationSettings != null)
		{
			int num = 0;
			foreach (MetadataNavigationHierarchy configuredHierarchy in navigationSettings.ConfiguredHierarchies)
			{
				if (configuredHierarchy.IsTaxonomyField)
				{
					num++;
				}
			}
			int num2 = 0;
			foreach (MetadataNavigationKeyFilter configuredKeyFilter in navigationSettings.ConfiguredKeyFilters)
			{
				if (configuredKeyFilter.IsTaxonomyField)
				{
					num2++;
				}
			}
			if (num > 0)
			{
				SPUserEngagement.WriteLog("TaxonomyFieldInMetadataNavHierarchies", new Dictionary<string, object> { { "count", num } });
			}
			if (num2 > 0)
			{
				SPUserEngagement.WriteLog("TaxonomyFieldInMetadataNavKeyFilters", new Dictionary<string, object> { { "count", num2 } });
			}
		}
		string filterValue = queryString["TreeValue"];
		string text = queryString["TaxDesc"];
		string text2 = queryString["FallbackLimit"];
		int result = -1;
		indexKey = queryString["IndexKey"];
		if (!string.IsNullOrEmpty(text2) && int.TryParse(text2, out result))
		{
			fallbackLimitId = result;
		}
		fIncludeDescendants = true;
		if (!string.IsNullOrEmpty(text))
		{
			int.TryParse(text, out var result2);
			fIncludeDescendants = result2 != 0;
		}
		string text3 = queryString["TreeField"];
		bool flag = !string.IsNullOrEmpty(FolderPath);
		if (flag)
		{
			text3 = "Folders";
			filterValue = FolderPath;
		}
		if (!string.IsNullOrEmpty(text3) && navigationSettings != null && (navigationSettings.IsEnabled || flag))
		{
			if (!flag && !IsListRootFolder)
			{
				ULS.SendTraceTag(892497523u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Not at root of metadata enabled list context so clear viewstate SelectedTreeField[{0}] and SelectedTreeFilterValue[{1}]", SelectedTreeField, SelectedTreeFilterValue);
				SelectedNodePath = null;
				SelectedTreeField = null;
				SelectedTreeFilterValue = null;
			}
			else if (List != null && navigationSettings != null)
			{
				foreach (MetadataNavigationHierarchy configuredHierarchy2 in navigationSettings.ConfiguredHierarchies)
				{
					if (SetContextSelectedPathForHierarchy(filterValue, text3, configuredHierarchy2))
					{
						SelectedHierarchy = configuredHierarchy2;
						break;
					}
				}
			}
		}
		if (XsltListViewWebPart != null && string.IsNullOrEmpty(selectedNodePath) && List != null)
		{
			selectedNodePath = List.Title;
		}
		RefreshWebPartAdditionalQueryString();
		UpdateSelectedPathWithWeb();
	}

	private void RefreshWebPartAdditionalQueryString()
	{
		if (XsltListViewWebPart != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(SelectedTreeField))
			{
				stringBuilder.Append("TreeField");
				stringBuilder.Append("=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SelectedTreeField));
				stringBuilder.Append("&");
			}
			if (!string.IsNullOrEmpty(SelectedTreeFilterValue))
			{
				stringBuilder.Append("TreeValue");
				stringBuilder.Append("=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SelectedTreeFilterValue));
				stringBuilder.Append("&");
			}
			if (!IncludeDescendants)
			{
				stringBuilder.Append("TaxDesc");
				stringBuilder.Append("=0&");
			}
			if (!string.IsNullOrEmpty(IndexKey))
			{
				stringBuilder.Append("IndexKey");
				stringBuilder.Append("=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(IndexKey));
				stringBuilder.Append("&");
			}
			if (ForceViewScope.HasValue)
			{
				stringBuilder.Append("OverrideScope=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(ForceViewScope.ToString()));
				stringBuilder.Append("&");
				XsltListViewWebPart.AddServerFilterOperationHash = true;
			}
			if (FallbackLimitId > 0)
			{
				stringBuilder.Append("FallbackLimit");
				stringBuilder.Append("=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(FallbackLimitId.ToString(CultureInfo.InvariantCulture)));
				stringBuilder.Append("&");
			}
			if (stringBuilder.Length > 0 || overrideQueryClauseCache.Count > 0)
			{
				stringBuilder.Append("ProcessQStringToCAML=1&");
			}
			XsltListViewWebPart.AdditionalQueryString = stringBuilder.ToString();
		}
	}

	private void UpdateSelectedPathWithWeb()
	{
		string text = string.Empty;
		if (HierarchyDataSourceControl == null || HierarchyDataSourceControl.UnderlyingSPDataSource == null || !(HierarchyDataSourceControl.UnderlyingSPDataSource.RootWebId != Guid.Empty.ToString()))
		{
			return;
		}
		Guid guid = new Guid(HierarchyDataSourceControl.UnderlyingSPDataSource.RootWebId);
		if (contextSPWeb == null || !(contextWebId != Guid.Empty) || !(guid != contextWebId))
		{
			return;
		}
		SPWeb parentWeb = contextSPWeb;
		SPWeb val = null;
		try
		{
			do
			{
				if (!string.IsNullOrEmpty(text))
				{
					text = '\b' + text;
				}
				text = parentWeb.Title + text;
				val = parentWeb;
				parentWeb = val.ParentWeb;
				if (val.ID != SPContext.Current.Web.ID)
				{
					val.Close();
				}
			}
			while (parentWeb != null && parentWeb.ID != guid);
		}
		catch (UnauthorizedAccessException)
		{
			HierarchyDataSourceControl.UnderlyingSPDataSource.RootWebId = val.ID.ToString();
		}
		if (parentWeb.ID != SPContext.Current.Web.ID)
		{
			parentWeb.Close();
		}
		if (string.IsNullOrEmpty(selectedNodePath))
		{
			selectedNodePath = text;
		}
		else
		{
			selectedNodePath = text + '\b' + selectedNodePath;
		}
	}

	private bool SetContextSelectedPathForChoiceHierarchy(string filterValue, MetadataNavigationHierarchy hierarchy)
	{
		SelectedNodePath = List.Title + '\b' + hierarchy.FieldDisplayName + '\b' + filterValue;
		SelectedTreeField = hierarchy.FieldTitle;
		SelectedTreeFilterValue = filterValue;
		uniqueNodePath = filterValue;
		QueryClause overrideQueryClause = new QueryClause(SelectedTreeField, ((object)(SPFieldType)2).ToString(), "Eq", filterValue);
		AddOverrideClause(overrideQueryClause);
		return true;
	}

	private bool SetContextSelectedPathForFolderHierarchy(string filterValue, MetadataNavigationHierarchy hierarchy)
	{
		StringBuilder stringBuilder = new StringBuilder(200);
		stringBuilder.Append(List.Title);
		stringBuilder.Append('\b');
		if (NavigationSettings != null && NavigationSettings.IsEnabled && !IsConfigPageFoldersOnly)
		{
			stringBuilder.Append(hierarchy.FieldDisplayName);
			stringBuilder.Append('\b');
		}
		stringBuilder.Append(filterValue.Replace('/', '\b'));
		SelectedNodePath = stringBuilder.ToString();
		SelectedTreeField = hierarchy.FieldTitle;
		SelectedTreeFilterValue = filterValue;
		Guid guid = Guid.Empty;
		try
		{
			SPFolder folder = Web.GetFolder(FolderUrlPath);
			guid = folder.UniqueId;
		}
		catch
		{
		}
		uniqueNodePath = guid.ToString();
		return true;
	}

	private bool SetContextSelectedPathForContentTypeHierarchy(string filterValue, MetadataNavigationHierarchy hierarchy)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		try
		{
			SPContentTypeId val = default(SPContentTypeId);
			((SPContentTypeId)(ref val))._002Ector(filterValue);
			QueryClause overrideQueryClause = new QueryClause(hierarchy.FieldTitle, ((object)(SPFieldType)25).ToString(), "Eq", filterValue);
			AddOverrideClause(overrideQueryClause);
			SPContentType val2 = List.ContentTypes[val];
			text = val2.Name;
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(892497720u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Could not retrieve a content type object from the list for the content type ID filter value[{0}]", filterValue);
		}
		if (!string.IsNullOrEmpty(text))
		{
			SelectedNodePath = List.Title + '\b' + hierarchy.FieldDisplayName + '\b' + text;
			SelectedTreeField = hierarchy.FieldTitle;
			SelectedTreeFilterValue = filterValue;
			uniqueNodePath = filterValue;
			return true;
		}
		return false;
	}

	private bool SetContextSelectedPathForTaxonomyHierarchy(string filterValue, MetadataNavigationHierarchy hierarchy)
	{
		if (!MetadataHierarchyNodeTaxonomy.ResolveTreePathFromFilterValue(hierarchy, filterValue, List, out var path, out fShowIncludeDescendantsUI, out taxTermId))
		{
			return false;
		}
		fIsTaxNodeSelected = true;
		SelectedNodePath = List.Title + '\b' + hierarchy.FieldDisplayName + '\b' + path;
		SelectedTreeField = hierarchy.FieldTitle;
		SelectedTreeFilterValue = filterValue;
		uniqueNodePath = taxTermId.ToString();
		return true;
	}

	private bool SetContextSelectedPathForHierarchy(string filterValue, string treeField, MetadataNavigationHierarchy hierarchy)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between I4 and Unknown
		bool result = false;
		if (hierarchy.FieldTitle.Equals(treeField, StringComparison.OrdinalIgnoreCase))
		{
			if (!string.IsNullOrEmpty(filterValue))
			{
				if (6 == (int)hierarchy.FieldType)
				{
					result = SetContextSelectedPathForChoiceHierarchy(filterValue, hierarchy);
				}
				else
				{
					if (!string.IsNullOrEmpty(filterValue))
					{
						int num = filterValue.IndexOf('#');
						if (num != -1)
						{
							filterValue = filterValue.Substring(0, num);
						}
					}
					if (hierarchy.IsContentTypeField)
					{
						result = SetContextSelectedPathForContentTypeHierarchy(filterValue, hierarchy);
					}
					else if (hierarchy.IsTaxonomyField)
					{
						result = SetContextSelectedPathForTaxonomyHierarchy(filterValue, hierarchy);
					}
					else if (hierarchy.IsFolderHierarchy)
					{
						result = SetContextSelectedPathForFolderHierarchy(filterValue, hierarchy);
					}
				}
			}
			else
			{
				SelectedNodePath = List.Title + '\b' + hierarchy.FieldDisplayName;
				SelectedTreeField = hierarchy.FieldTitle;
				result = true;
			}
			ULS.SendTraceTag(892497763u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "MetadataNavigationContext: Found meta data navigation tree context in the following field[{0}] Calculated SelectedNodePath[{1}]", treeField, SelectedNodePath);
		}
		return result;
	}

	private void Page_Unload(object sender, EventArgs e)
	{
		UpdateAllPendingWebCachedMetadataNavigationHints();
	}

	private void PreservePersonalViewQueryString()
	{
		if (HierarchyDataSourceControl != null && HttpContext.Current != null && HttpContext.Current.Request != null && !string.IsNullOrEmpty(HttpContext.Current.Request.QueryString["ShowWebPart"]))
		{
			string text = HierarchyDataSourceControl.AdditionalQueryString ?? string.Empty;
			string text2 = text;
			text = text2 + SPHttpUtility.UrlKeyValueEncode("ShowWebPart", HttpContext.Current.Request.QueryString["ShowWebPart"]) + "&" + SPHttpUtility.UrlKeyValueEncode("PageView", HttpContext.Current.Request.QueryString["PageView"]) + "&" + SPHttpUtility.UrlKeyValueEncode("FolderCTID", HttpContext.Current.Request.QueryString["FolderCTID"]);
			HierarchyDataSourceControl.AdditionalQueryString = text;
		}
	}

	private void SetViewSelectorPlvHandling()
	{
		if (XsltListViewWebPart != null && NavigationSettings != null && (NavigationSettings.NavigationHints & MetadataNavigationHints.HasPlvSettings) != MetadataNavigationHints.NoSettings)
		{
			XsltListViewWebPart.ViewSelectorFetchAsync = true;
		}
	}

	private void ForceTreeViewNavigationAreaVisible()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		SPNavigationManager parentSPNavigationManager = GetParentSPNavigationManager(HierarchyDataSourceControl);
		if (parentSPNavigationManager != null)
		{
			ControlCollection controls = ((Control)(object)parentSPNavigationManager).Controls;
			PageRenderMode val = new PageRenderMode();
			val.RenderModeType = (PageRenderModeType)0;
			controls.Add((Control)(object)val);
			parentSPNavigationManager.ForceVisible = true;
			if (IsSingleListMode)
			{
				HideTreeHierarchyTitle((Control)(object)parentSPNavigationManager);
			}
		}
	}

	private void DisableConflictingColumnFilters()
	{
		if (XsltListViewWebPart == null || NavigationSettings == null)
		{
			return;
		}
		IDictionary<Guid, string> disabledColumnFilters = XsltListViewWebPart.DisabledColumnFilters;
		string value = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.ColumnFilterDisabled_KeyFilter, CultureInfo.CurrentUICulture);
		foreach (MetadataNavigationKeyFilter configuredKeyFilter in NavigationSettings.ConfiguredKeyFilters)
		{
			disabledColumnFilters.Add(configuredKeyFilter.FieldId, value);
		}
		if (string.IsNullOrEmpty(SelectedTreeField))
		{
			return;
		}
		Guid guid = Guid.Empty;
		foreach (MetadataNavigationHierarchy configuredHierarchy in NavigationSettings.ConfiguredHierarchies)
		{
			if (string.CompareOrdinal(configuredHierarchy.FieldTitle, SelectedTreeField) == 0)
			{
				guid = configuredHierarchy.FieldId;
				if (guid == SPBuiltInFieldId.ContentTypeId)
				{
					guid = SPBuiltInFieldId.ContentType;
				}
				break;
			}
		}
		value = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.ColumnFilterDisabled_Tree, CultureInfo.CurrentUICulture);
		if (disabledColumnFilters.ContainsKey(guid))
		{
			disabledColumnFilters[guid] = value;
		}
		else
		{
			disabledColumnFilters.Add(guid, value);
		}
	}

	private void Page_InitComplete(object sender, EventArgs e)
	{
		if (xsltListViewWebPart == null)
		{
			XsltListViewWebPart = GetCurrentXsltListViewWebPart();
		}
		PreservePersonalViewQueryString();
		if (CanUseMetaDataNavOnCurrentListView)
		{
			SetViewSelectorPlvHandling();
			if (XsltListViewWebPart != null && NavigationSettings != null && NavigationSettings.IsEnabled)
			{
				ForceTreeViewNavigationAreaVisible();
				DisableConflictingColumnFilters();
				NavResizerControl.RegisterForceInitScript(GetCurrentPageObject());
				CssRegistration.Register("EDiscovery.css");
				ULS.SendTraceTag(3539607u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "FeatureUsageEvent: Rendering List View with MetaData Navigation Enabled");
			}
		}
		else
		{
			ULS.SendTraceTag(892497764u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.VerboseEx, "MetadataNavigationContext Page_InitComplete: No XsltListViewWebPart was discovered on this page[{0}] so large list query throttle handling, key filters and metadata navigation tree filters handling are not needed for this request.", Microsoft.Office.Server.Utilities.CommonUtility.CurrentUri.PathAndQuery);
			if (KeyFiltersControl != null)
			{
				((Control)(object)KeyFiltersControl).Visible = false;
			}
		}
		InitializeSelectedPathAndTreeValues();
		ULS.SendTraceTag(892497765u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "MetadataNavigationContext Page_InitComplete with the following controls: HierarchyDataSourceControl[{0}] KeyFiltersControl [{1}] XsltListViewWebPart[{2}] ListViewDataSource[{3}]", (HierarchyDataSourceControl == null) ? "{Not Found}" : HierarchyDataSourceControl.UniqueID, (KeyFiltersControl == null) ? "{Not Found}" : ((Control)(object)KeyFiltersControl).UniqueID, (XsltListViewWebPart == null) ? "{Not Found}" : ((Control)(object)XsltListViewWebPart).UniqueID, (ListViewDataSource == null) ? "{Not Yet Provided. Expected to find during DataBinding}" : ((Control)(object)ListViewDataSource).UniqueID);
	}

	private static bool HideTreeHierarchyTitle(Control navManager)
	{
		if (navManager != null)
		{
			for (int i = 0; i < navManager.Controls.Count; i++)
			{
				Control control = navManager.Controls[i];
				if (!string.IsNullOrEmpty(control.ID) && control.ID.Contains("idNavLinkSiteHierarchy"))
				{
					control.Visible = false;
					return true;
				}
			}
		}
		return false;
	}

	private void XsltListViewWebPart_DataBinding(object sender, EventArgs e)
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		if (xsltListViewWebPart == null || haveAlreadyPerformedDataBinding)
		{
			return;
		}
		haveAlreadyPerformedDataBinding = true;
		if (TreeNodeWasClicked)
		{
			((DataFormWebPart)xsltListViewWebPart).FilterOperations.Clear();
		}
		IDataSource dataSource = ((DataFormWebPart)xsltListViewWebPart).DataSource;
		ListViewDataSource = (SPDataSource)((dataSource is SPDataSource) ? dataSource : null);
		if (ListViewDataSource != null)
		{
			SPViewScope? val = DetectOverrideScope();
			if (!ForceViewScope.HasValue && val.HasValue)
			{
				ForceViewScope = val;
			}
			if (!string.IsNullOrEmpty(HttpContext.Current.Request.QueryString["TreeValue"]) && IsListRootFolder)
			{
				ForceViewScope = (SPViewScope)2;
			}
			if (KeyFiltersControl != null && NavigationSettings != null && NavigationSettings.ConfiguredKeyFilters.Count > 0)
			{
				KeyFiltersControl.ApplyOrClearKeyFilterConditionsToContext();
			}
			if (IsTaxNodeSelected)
			{
				ConvertTaxonomyQueryParamsToFilterOperations();
			}
			if (ForceViewScope.HasValue)
			{
				ListViewDataSource.Scope = ForceViewScope.Value;
			}
		}
		else
		{
			UseCurrentPageUrl = true;
		}
		RefreshWebPartAdditionalQueryString();
		ULS.SendTraceTag(892497766u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "MetadataNavigationContext XsltListViewWebPart_DataBinding: XsltListViewWebPart[{0}] found ListViewDataSource[{1}] setting Scope[{2}] and key filters from[{3}] for list view context folder[{4}]", (XsltListViewWebPart == null) ? "{Not Found}" : ((Control)(object)XsltListViewWebPart).UniqueID, (ListViewDataSource == null) ? "{Not Found}" : ((Control)(object)ListViewDataSource).UniqueID, (ListViewDataSource == null) ? "{No SPDataSource Found}" : ((object)ListViewDataSource.Scope).ToString(), (KeyFiltersControl == null) ? "{No key filters found}" : ((Control)(object)KeyFiltersControl).UniqueID, FolderUrl);
	}

	private static SPViewScope? DetectOverrideScope()
	{
		SPViewScope? result = null;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			string text = current.Request.QueryString["OverrideScope"];
			if (!string.IsNullOrEmpty(text))
			{
				result = text switch
				{
					"Recursive" => (SPViewScope)1, 
					"RecursiveAll" => (SPViewScope)2, 
					"FilesOnly" => (SPViewScope)3, 
					_ => (SPViewScope)0, 
				};
			}
		}
		return result;
	}

	private void ListViewDataSource_Selecting(object sender, EventArgs e)
	{
		if (ListViewDataSource != null)
		{
			ULS.SendTraceTag(892497767u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "MetadataNavigationContext ListViewDataSource_Selecting: SPDataSource[{0}] is ready to query data with the following CAML: [{1}]", ((Control)(object)ListViewDataSource).ID + "[" + ((Control)(object)ListViewDataSource).UniqueID + "]", ListViewDataSource.SelectCommand);
			if (contextCamlQueryParsed == null)
			{
				CacheContextFilterOpsAndCaml();
			}
		}
	}

	internal void CacheContextFilterOpsAndCaml()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		if (HttpContext.Current == null)
		{
			return;
		}
		CachedListViewCamlQuery = ListViewDataSource.SelectCommand;
		using (StaticScopeValue staticScopeValue = new StaticScopeValue("CAML and Overridden Clauses", CachedListViewCamlQuery, "The CAML query for this request, highlighting any parsed or overriden clauses"))
		{
			SPMonitoredScope val = new SPMonitoredScope("Parse CAML XML", 30u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { staticScopeValue });
			try
			{
				contextCamlQueryParsed = new ParsedCamlQuery(ListViewDataSource.SelectCommand);
				string text = contextCamlQueryParsed.AllAndedClauses.ToString();
				ApplyOverrideClauses();
				staticScopeValue.Value = CachedListViewCamlQuery + " Parsed clauses: " + text + " OverrideClauses: " + overrideQueryClauseCache.ToString();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		CachedListViewFieldFilterOps.Clear();
		foreach (QueryClause allAndedClause in contextCamlQueryParsed.AllAndedClauses)
		{
			AddCachedFieldFilterOp(allAndedClause);
			if (allAndedClause.SecondRangeClause != null)
			{
				AddCachedFieldFilterOp(allAndedClause.SecondRangeClause);
			}
		}
	}

	private void ApplyOverrideClauses()
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		bool flag = contextCamlQueryParsed != null && null != ListViewDataSource;
		bool flag2 = overrideQueryClauseCache.Count > 0;
		bool flag3 = false;
		if (flag)
		{
			flag3 = contextCamlQueryParsed.HasMultipleLookupIdInClauses();
		}
		if (!flag || (!flag2 && !flag3))
		{
			return;
		}
		foreach (QueryClause item in overrideQueryClauseCache)
		{
			contextCamlQueryParsed.AddClause(item, replaceConflicting: true);
			FilterOperation val = item.ConvertToFilterOperation(useTermId: false);
			if (XsltListViewWebPart != null && val != null)
			{
				((DataFormWebPart)XsltListViewWebPart).FilterOperations.Remove(item.FieldName);
				((DataFormWebPart)XsltListViewWebPart).FilterOperations.Add(item.FieldName, val);
			}
		}
		ListViewDataSource.SelectCommand = contextCamlQueryParsed.GenerateCamlXml();
		if (ForceViewScope.HasValue)
		{
			ListViewDataSource.Scope = ForceViewScope.Value;
		}
		XsltListViewWebPart.HasOverrideSelectCommand = true;
		CachedListViewCamlQuery = ListViewDataSource.SelectCommand;
	}

	private void AddCachedFieldFilterOp(QueryClause eachClause)
	{
		FilterOperation val = eachClause.ConvertToFilterOperation(useTermId: true);
		if (val != null)
		{
			KeyValuePair<string, FilterOperation> item = new KeyValuePair<string, FilterOperation>(eachClause.FieldName, val);
			CachedListViewFieldFilterOps.Add(item);
		}
	}

	internal void ForceDataBind(bool rebuildCache)
	{
		if (XsltListViewWebPart != null)
		{
			if (rebuildCache)
			{
				contextCamlQueryParsed = null;
			}
			((DataFormWebPart)XsltListViewWebPart).CleanUpDataSource();
			IDataSource dataSource = ((DataFormWebPart)XsltListViewWebPart).DataSource;
			ListViewDataSource = (SPDataSource)((dataSource is SPDataSource) ? dataSource : null);
			((DataFormWebPart)XsltListViewWebPart).ForceDataBind();
		}
	}

	internal void AddOverrideClause(QueryClause overrideQueryClause)
	{
		overrideQueryClauseCache.Add(overrideQueryClause);
		if (contextCamlQueryParsed != null)
		{
			contextCamlQueryParsed.AddClause(overrideQueryClause, replaceConflicting: true);
		}
	}

	protected void CompareFolderUrlToListUrl()
	{
		m_isListRootFolder = false;
		m_folderPath = string.Empty;
		if (List == null)
		{
			return;
		}
		string currentListRootFolderUrl = GetCurrentListRootFolderUrl();
		if (!string.IsNullOrEmpty(FolderUrl))
		{
			string text = UrlUtility.EnsureTrailingSlash(currentListRootFolderUrl);
			if (FolderUrl.StartsWith(text, StringComparison.OrdinalIgnoreCase))
			{
				m_folderPath = FolderUrl.Substring(text.Length);
			}
		}
		m_isListRootFolder = string.IsNullOrEmpty(FolderUrl) || 0 == string.Compare(currentListRootFolderUrl, FolderUrl, StringComparison.OrdinalIgnoreCase);
	}

	internal string GetCurrentListRootFolderUrl()
	{
		string result = string.Empty;
		if (Web != null && Guid.Empty != ListId)
		{
			ICachedList cachedList = MetadataNavigationSettings.GetCachedList(Web, ListId);
			if (cachedList != null)
			{
				result = cachedList.RootFolderPath.DecodedUrl;
			}
		}
		return result;
	}

	internal static SPNavigationManager GetParentSPNavigationManager(Control control)
	{
		if (control != null)
		{
			Control parent = control.Parent;
			while (parent != null && !(parent is HtmlForm) && !(parent is Page))
			{
				SPNavigationManager val = (SPNavigationManager)(object)((parent is SPNavigationManager) ? parent : null);
				if (val != null)
				{
					return val;
				}
				parent = parent.Parent;
			}
		}
		return null;
	}

	private void XsltListViewWebPart_PreRender(object sender, EventArgs e)
	{
		if (XsltListViewWebPart != null)
		{
			RecoverFromAnyWebPartException();
		}
		RegisterTreeLoadScript();
		if (KeyFiltersControl != null && !((Control)(object)KeyFiltersControl).Page.IsPostBack && NavigationSettings != null && NavigationSettings.ConfiguredKeyFilters.Count > 0)
		{
			KeyFiltersControl.MatchKeyFiltersFormToContextFilterValues();
		}
		ULS.SendTraceTag(892497768u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "MetadataNavigationContext XsltListViewWebPart_PreRender with the following controls: HierarchyDataSourceControl[{0}] KeyFiltersControl[{1}] XsltListViewWebPart[{2}] ListViewDataSource[{3}] AllAndedQueryClauses[{4}]", (HierarchyDataSourceControl == null) ? "{Not Found}" : HierarchyDataSourceControl.UniqueID, (KeyFiltersControl == null) ? "{Not Found}" : ((Control)(object)KeyFiltersControl).UniqueID, (XsltListViewWebPart == null) ? "{Not Found}" : ((Control)(object)XsltListViewWebPart).UniqueID, (ListViewDataSource == null) ? "{Not Found}" : ((Control)(object)ListViewDataSource).UniqueID, (AllAndedQueryClauses == null) ? "{None found}" : AllAndedQueryClauses.ToString());
	}

	private void RecoverFromAnyWebPartException()
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Invalid comparison between I4 and Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (HasCurrentLargeListException && ListViewDataSource != null)
		{
			if ((IsListRootFolder || (int)ListViewDataSource.Scope == 1) && (int)ListViewDataSource.Scope != 2)
			{
				ForceViewScope = (SPViewScope)2;
				ListViewDataSource.Scope = (SPViewScope)2;
			}
			queryExecutionContext = IndexedListQueryExecutionContext.ExecuteListQueryWithRetryAndFallback(Web, List, contextCamlQueryParsed, ListViewDataSource.Scope, ExecutionContext_QueryExecutionCallback);
		}
		if (FallbackLimitId > 0 || (ListViewDataSource != null && 2 != (int)ListViewDataSource.Scope && HasCurrentLargeListException))
		{
			if (queryExecutionContext == null)
			{
				queryExecutionContext = IndexedListQueryExecutionContext.GenerateFallbackRecoverySuggestionInfo(Web, List, contextCamlQueryParsed, ListViewDataSource.Scope);
			}
			((Control)(object)XsltListViewWebPart).Controls.AddAt(0, CreateFallBackRecoverySuggestionControl(queryExecutionContext));
		}
	}

	private Exception ExecutionContext_QueryExecutionCallback(string listCamlQuery, FieldIndexRef indexUsed, bool isPartialResultsFallback, IndexedListQueryExecutionContext context)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		ListViewDataSource.SelectCommand = listCamlQuery;
		XsltListViewWebPart.HasOverrideSelectCommand = true;
		if (context.PartialResultsLowerLimitId > 0)
		{
			fallbackLimitId = context.PartialResultsLowerLimitId;
			((DataFormWebPart)XsltListViewWebPart).FilterOperations.Remove("ID");
			FilterOperation val = new FilterOperation();
			val.OperationType = "Geq";
			val.FilterValue = context.PartialResultsLowerLimitId.ToString(CultureInfo.InvariantCulture);
			((DataFormWebPart)XsltListViewWebPart).FilterOperations.Add("ID", val);
		}
		if (context.IndexUsed != null && !context.IndexUsed.IsNoIndex)
		{
			indexKey = context.IndexUsed.FieldIndexKey;
		}
		if (context.ReturningPartialResults && context.IndexUsed != null && context.IndexUsed.IsNoIndex)
		{
			ListViewDataSource.SelectParameters.Add("ItemIdQuery", "true");
		}
		RefreshWebPartAdditionalQueryString();
		((DataFormWebPart)XsltListViewWebPart).ForceDataBind();
		return ((DataFormWebPart)XsltListViewWebPart).WebPartException;
	}

	internal Control CreateFallBackRecoverySuggestionControl(IndexedListQueryExecutionContext executionContext)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		string selectedTreeFieldDisplayNameIfPresent = GetSelectedTreeFieldDisplayNameIfPresent(executionContext.UsedIndexedInClauseFields);
		string fieldDisplayNameListString = GetFieldDisplayNameListString(executionContext.UnsuccessfulIndexedFields);
		string fieldDisplayNameListString2 = GetFieldDisplayNameListString(executionContext.UnusedIndexedFields);
		bool flag = !IndexedListQueryExecutionContext.IsRecursiveScope(executionContext.ListQueryScope);
		ULS.SendTraceTag(1667724857u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "FeatureUsageEvent: Constructing fallback recovery UI from execution context index suggestions: inClauses[{0}:SelectedTreeDesc({1})] unsuccessful[{2}:Shown({3})] unused[{4}:Shown({5})] scope[{6}]", string.Join(",", executionContext.UsedIndexedInClauseFields.AllKeys), selectedTreeFieldDisplayNameIfPresent, string.Join(",", executionContext.UnsuccessfulIndexedFields.AllKeys), fieldDisplayNameListString, string.Join(",", executionContext.UnusedIndexedFields.AllKeys), fieldDisplayNameListString2, ((object)executionContext.ListQueryScope).ToString());
		Literal literal = new Literal();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<table cellpadding='2' cellspacing='0' width='100%' class='ms-informationbar s4-status-s3 ms-status-msg ms-status-yellow' style='margin-bottom: 5px;' border='0'><tbody><tr><td>");
		stringBuilder.Append("<DIV><STRONG>");
		stringBuilder.Append(IndexedListQueryExecutionContext.GetThrottlingText(executionContext.ListQueryScope));
		string text = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.ListQueryExecution_FallbackMessage_ActionsHeader, CultureInfo.CurrentUICulture);
		if (flag)
		{
			text = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.ListQueryExecution_FallbackMessage_FolderActionsHeader, CultureInfo.CurrentUICulture);
		}
		stringBuilder.Append("</STRONG> ");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(text));
		stringBuilder.Append("</DIV>");
		stringBuilder.Append("</td></tr></tbody></table>");
		literal.Text = SPHttpUtility.NoEncode(stringBuilder.ToString());
		return literal;
	}

	private string GetSelectedTreeFieldDisplayNameIfPresent(NameValueCollection fieldIndexDict)
	{
		if (fieldIndexDict[SelectedTreeField] != null && fIncludeDescendants && NavigationSettings != null)
		{
			foreach (MetadataNavigationHierarchy configuredHierarchy in NavigationSettings.ConfiguredHierarchies)
			{
				if (string.CompareOrdinal(configuredHierarchy.FieldTitle, SelectedTreeField) == 0)
				{
					return configuredHierarchy.FieldDisplayName;
				}
			}
		}
		return string.Empty;
	}

	private string GetFieldDisplayNameListString(NameValueCollection fieldIndexDict)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		if (NavigationSettings != null)
		{
			foreach (MetadataNavigationHierarchy configuredHierarchy in NavigationSettings.ConfiguredHierarchies)
			{
				if (fieldIndexDict[configuredHierarchy.FieldTitle] != null)
				{
					nameValueCollection.Add(configuredHierarchy.FieldDisplayName, configuredHierarchy.FieldTitle);
				}
			}
			foreach (MetadataNavigationKeyFilter configuredKeyFilter in NavigationSettings.ConfiguredKeyFilters)
			{
				if (fieldIndexDict[configuredKeyFilter.FieldTitle] != null)
				{
					nameValueCollection.Add(configuredKeyFilter.FieldDisplayName, configuredKeyFilter.FieldTitle);
				}
			}
		}
		return string.Join(",", nameValueCollection.AllKeys);
	}

	public void OnTreeViewLoad(SPTreeView spTreeView)
	{
		if (spTreeView == null)
		{
			return;
		}
		if (IsAssetPickerMode)
		{
			NavResizerControl.RegisterForceInitScript(GetCurrentPageObject());
			CssRegistration.Register("EDiscovery.css");
		}
		SPTreeView = spTreeView;
		if (((Control)(object)spTreeView).Visible)
		{
			((TreeView)(object)spTreeView).PathSeparator = '\b';
			spTreeView.SelectedNodePath = SelectedNodePath;
		}
		if (IsConfigPageMode && !((Control)(object)spTreeView).Page.IsPostBack && SelectedNode == null)
		{
			((Control)(object)spTreeView).DataBind();
		}
		if (!IsConfigPageMode)
		{
			if (((Control)(object)spTreeView).Page.IsPostBack || !((Control)(object)spTreeView).Visible)
			{
				RegisterPlvScript();
			}
			if (!SPPageContentManager.IsStartupScriptRegistered(((Control)(object)spTreeView).Page, typeof(MetadataNavigationContext), "prepareMDNScript"))
			{
				SPPageContentManager.RegisterStartupScript(((Control)(object)spTreeView).Page, typeof(MetadataNavigationContext), "prepareMDNScript", "function loadMDN2() { EnsureScript('MDN.js', typeof(loadFilterFn), null); }\r\nfunction loadMDN1() { ExecuteOrDelayUntilScriptLoaded(loadMDN2, 'sp.ribbon.js'); }\r\n_spBodyOnLoadFunctionNames.push('loadMDN1');");
			}
			ScriptLink.RegisterOnDemand(((Control)(object)spTreeView).Page, "MDN.js", false);
			if (XsltListViewWebPart == null)
			{
				RegisterTreeLoadScript();
			}
		}
	}

	private void RegisterTreeLoadScript()
	{
		if (!IsConfigPageMode && SPTreeView != null && ((Control)(object)SPTreeView).Visible)
		{
			TreeViewInit treeViewInit = new TreeViewInit();
			treeViewInit.IncludeDescendants = IncludeDescendants;
			treeViewInit.ShowIncludeDescendantsUI = ShowIncludeDescendantsUI;
			CommonUtilities.OutputJson<TreeViewInit>(treeViewInit, ((Control)(object)SPTreeView).Page, "dlc_tvi");
		}
	}

	internal void RegisterPlvScript()
	{
		MetadataNavigationSettings navigationSettings = NavigationSettings;
		if (navigationSettings == null)
		{
			return;
		}
		foreach (MetadataNavigationHierarchy configuredHierarchy in navigationSettings.ConfiguredHierarchies)
		{
			if (configuredHierarchy.IsFolderHierarchy)
			{
				RegisterClientViewSwitchingInfo(((Control)(object)SPTreeView).Page, configuredHierarchy.ConfiguredViews);
			}
		}
	}

	internal void RegisterClientViewSwitchingInfo(Page page, ViewSettingsCollection vsc)
	{
		ViewSwitchingInfo viewSwitchingInfo = new ViewSwitchingInfo();
		List<string> list = new List<string>();
		List<FolderDefaultView> list2 = new List<FolderDefaultView>();
		foreach (NodeViewSettings item in vsc)
		{
			if (PerLocationViewManager.NeedToSwitchView(SPContext.Current.ViewContext.ViewId, item))
			{
				FolderDefaultView folderDefaultView = new FolderDefaultView();
				folderDefaultView.FolderId = item.FolderId;
				string cachedUrl = item[item.DefaultViewId].CachedUrl;
				if (!list.Contains(cachedUrl))
				{
					list.Add(cachedUrl);
				}
				folderDefaultView.ViewId = list.IndexOf(cachedUrl);
				list2.Add(folderDefaultView);
			}
		}
		viewSwitchingInfo.ViewUrls = list.ToArray();
		viewSwitchingInfo.DefaultViews = list2.ToArray();
		viewSwitchingInfo.WebUrl = Web.ServerRelativeUrl;
		CommonUtilities.OutputJson<ViewSwitchingInfo>(viewSwitchingInfo, page, "dlc_fvsi");
	}

	protected void ConvertTaxonomyQueryParamsToFilterOperations()
	{
		string filterValue = MetadataHierarchyNodeTaxonomy.GetFilterValue(List, SelectedHierarchy.FieldId, TaxTermId, IncludeDescendants);
		QueryClause queryClause = new QueryClause(SelectedTreeField, ((object)(SPFieldType)2).ToString(), "In", filterValue, clauseIsLookupId: true);
		queryClause.CorrectClauseXmlValueType((SPFieldType)7);
		queryClause.TermId = TaxTermId;
		queryClause.TermIncludeDescendents = IncludeDescendants;
		AddOverrideClause(queryClause);
	}

	internal string GetCachedWebServerRelativeUrl(Guid webId)
	{
		if (!WebIdToServerRelativeUrlCache.ContainsKey(webId))
		{
			SPWeb val = SPContext.Current.Site.OpenWeb(webId);
			try
			{
				WebIdToServerRelativeUrlCache[webId] = val.ServerRelativeUrl;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return WebIdToServerRelativeUrlCache[webId];
	}

	internal void AddCachedWebServerRelativeUrl(Guid webId, string webUrl)
	{
		if (!WebIdToServerRelativeUrlCache.ContainsKey(webId))
		{
			WebIdToServerRelativeUrlCache[webId] = webUrl;
		}
	}

	internal void ClearWebTreeCache()
	{
		foreach (KeyValuePair<Guid, SPWeb> item in WebTreeCache)
		{
			if (item.Key != SPContext.Current.Web.ID && item.Value != null)
			{
				item.Value.Close();
			}
		}
		WebTreeCache.Clear();
	}
}
