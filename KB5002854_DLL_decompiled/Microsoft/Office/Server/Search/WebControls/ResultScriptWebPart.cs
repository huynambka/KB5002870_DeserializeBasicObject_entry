using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[ScriptDescriptorComponentType("Srch.Result")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:ResultScriptWebPart")]
public class ResultScriptWebPart : DisplayScriptWebPart
{
	private const string DiscoveryMaxPagizeOverrideProperty = "Discovery_Max_Page_Size_Override";

	private const int DefaultMaxPageSize = 50;

	internal const char SlotDelimiter = ',';

	internal const char SlotPairDelimiter = ':';

	internal const char SlotMappingPropListDelimiter = ';';

	private SearchServerRenderer serverRender;

	private bool useSharedDataProvider;

	private DataProviderScriptWebPart dataProvider;

	private bool bypassResultTypes;

	private string itemTemplateId = "";

	private string groupTemplateId = "";

	private string itemBodyTemplateId = "";

	private string resultTypeId = "";

	private int resultsPerPage = 10;

	protected bool searchedForTemplateSelectedPropsValue;

	private string[] selectedProperties = DefaultSelectedProperties;

	internal static string[] DefaultSelectedProperties = null;

	private string[] hitHighlightedProperties = DefaultHitHighlightedProperties;

	internal static string[] DefaultHitHighlightedProperties = new string[5] { "Title", "Path", "Author", "SectionNames", "SiteDescription" };

	private int maxPagesBeforeCurrent = 4;

	private int maxPagesAfterCurrent = 1;

	private ComplexResultSort[] availableSorts;

	private bool showSortOptions;

	private bool isXGeoFlighted;

	private string searchCenterXGeoLocations = "";

	private string xGeoTenantsInfo = "";

	private bool showXGeoOptions;

	private bool isXGeo3SForwardingFlighted;

	private bool enableXGeo3SForwarding;

	private bool showLanguageOptions = true;

	private bool repositionLanguageDropDown;

	private bool showPaging = true;

	private bool showResults = true;

	private bool showBestBets = true;

	private bool showPersonalFavorites = true;

	private bool showDefinitions = true;

	private bool showDidYouMean = true;

	private bool showAdvancedLink = true;

	private string advancedSearchPageAddress = "advanced.aspx";

	private bool showPreferencesLink = true;

	private bool showResultCount = true;

	private bool showUpScopeMessage;

	private bool scrollToTopOnRedraw;

	private bool useSimplifiedQueryBuilder;

	private string[] preloadedItemTemplateIds;

	private bool showAlertMe = true;

	private bool showViewDuplicates;

	private SearchServerRenderer ServerRenderer
	{
		get
		{
			if (serverRender == null)
			{
				serverRender = new SearchServerRenderer(base.AppManager, this);
			}
			return serverRender;
		}
	}

	[Browsable(true)]
	[DefaultValue(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[EditorBrowsable(EditorBrowsableState.Always)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public override bool UseSharedDataProvider
	{
		get
		{
			return useSharedDataProvider;
		}
		set
		{
			useSharedDataProvider = value;
		}
	}

	internal DataProviderScriptWebPart DataProvider
	{
		get
		{
			if (UseSharedDataProvider)
			{
				return null;
			}
			if (dataProvider == null)
			{
				dataProvider = new DataProviderScriptWebPart();
				((Part)(object)dataProvider).ChromeType = PartChromeType.None;
				dataProvider.ParentResult = this;
			}
			return dataProvider;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string DataProviderJSON
	{
		get
		{
			if (DataProvider != null)
			{
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				javaScriptSerializer.RegisterConverters(new JavaScriptConverter[1]
				{
					new DataProviderConverter()
				});
				return javaScriptSerializer.Serialize(DataProvider);
			}
			return string.Empty;
		}
		set
		{
			if (!UseSharedDataProvider)
			{
				dataProvider = ScriptDeserialize<DataProviderScriptWebPart>(value);
				if (dataProvider != null)
				{
					dataProvider.ParentResult = this;
				}
			}
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool BypassResultTypes
	{
		get
		{
			return bypassResultTypes;
		}
		set
		{
			bypassResultTypes = value;
		}
	}

	[ClientPropertyName("itemTemplateId")]
	[DefaultValue("")]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string ItemTemplateId
	{
		get
		{
			return itemTemplateId;
		}
		set
		{
			value = RevertSiteCollectionToken(value);
			if (IsTemplateLocationValid(value))
			{
				if (!string.Equals(ItemTemplateId, value))
				{
					searchedForTemplateSelectedPropsValue = false;
				}
				itemTemplateId = value;
			}
		}
	}

	[ClientPropertyName("groupTemplateId")]
	[DefaultValue("")]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string GroupTemplateId
	{
		get
		{
			return groupTemplateId;
		}
		set
		{
			value = RevertSiteCollectionToken(value);
			if (IsTemplateLocationValid(value))
			{
				groupTemplateId = value;
			}
		}
	}

	[ClientPropertyName("itemBodyTemplateId")]
	[DefaultValue("")]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string ItemBodyTemplateId
	{
		get
		{
			if (string.IsNullOrEmpty(itemBodyTemplateId))
			{
				return DefaultItemBodyTemplateId;
			}
			return itemBodyTemplateId;
		}
		set
		{
			value = RevertSiteCollectionToken(value);
			if (IsTemplateLocationValid(value))
			{
				itemBodyTemplateId = value;
			}
		}
	}

	protected virtual string DefaultItemBodyTemplateId => "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_CommonItem_Body.js";

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string ResultTypeId
	{
		get
		{
			return resultTypeId;
		}
		set
		{
			resultTypeId = value;
		}
	}

	internal virtual int NumberOfResultsToRequest => ResultsPerPage;

	[DefaultValue(10)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public int ResultsPerPage
	{
		get
		{
			return resultsPerPage;
		}
		set
		{
			try
			{
				DataVerification.ThrowIfOutOfRange(value, "ResultsPerPage", 1, GetMaxPageSize(), UseWebPartPageUserException: true);
				resultsPerPage = value;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1417955u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Setting webpart property failed: {0}", ex.GetType());
				base.Messages.Add(new ControlMessage(null, MessageLevel.Error, -1, ex.GetType().ToString(), ex.Message, "", ex.StackTrace, ULS.CorrelationGetVisibleID().ToString(), showInEditModeOnly: false, showForViewerUsers: true, encodeDetails: true));
				throw ex;
			}
		}
	}

	protected virtual bool ShouldSearchForTemplateSelectedPropsValue
	{
		get
		{
			if (!searchedForTemplateSelectedPropsValue && BypassResultTypes)
			{
				return !string.IsNullOrEmpty(ItemTemplateId);
			}
			return false;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public string[] SelectedProperties
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("ResultScriptWebPart::get_SelectedProperties");
			try
			{
				if (ShouldSearchForTemplateSelectedPropsValue)
				{
					string managedPropertyMapping = SearchServerRenderer.GetManagedPropertyMapping(ItemTemplateId);
					ULS.SendTraceTag(1652236u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.VerboseEx, "Looked up cached ManagedPropertyMapping for item template: {0} = {1}", ItemTemplateId, managedPropertyMapping);
					searchedForTemplateSelectedPropsValue = true;
					if (!string.IsNullOrEmpty(managedPropertyMapping))
					{
						SyncSelectedPropertiesWithMappings(managedPropertyMapping);
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			return selectedProperties;
		}
		set
		{
			selectedProperties = value;
		}
	}

	[DefaultValue(null)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string SelectedPropertiesJson
	{
		get
		{
			return base.ScriptSerializer.Serialize(SelectedProperties);
		}
		set
		{
			SelectedProperties = ScriptDeserialize<string[]>(value);
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public string[] HitHighlightedProperties
	{
		get
		{
			return hitHighlightedProperties;
		}
		set
		{
			hitHighlightedProperties = value;
		}
	}

	[DefaultValue(null)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string HitHighlightedPropertiesJson
	{
		get
		{
			return base.ScriptSerializer.Serialize(HitHighlightedProperties);
		}
		set
		{
			HitHighlightedProperties = ScriptDeserialize<string[]>(value);
		}
	}

	[ClientPropertyName("maxPagesBeforeCurrent")]
	[DefaultValue(4)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public int MaxPagesBeforeCurrent
	{
		get
		{
			return maxPagesBeforeCurrent;
		}
		set
		{
			try
			{
				DataVerification.ThrowIfOutOfRange(value, "MaxPagesBeforeCurrent", 0, 10, UseWebPartPageUserException: true);
				maxPagesBeforeCurrent = value;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1417984u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Setting webpart property failed: {0}", ex.GetType());
				base.Messages.Add(new ControlMessage(null, MessageLevel.Error, -1, ex.GetType().ToString(), ex.Message, "", ex.StackTrace, ULS.CorrelationGetVisibleID().ToString(), showInEditModeOnly: false, showForViewerUsers: true, encodeDetails: true));
				throw ex;
			}
		}
	}

	[ClientPropertyName("maxPagesAfterCurrent")]
	[DefaultValue(1)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public int MaxPagesAfterCurrent
	{
		get
		{
			return maxPagesAfterCurrent;
		}
		set
		{
			try
			{
				DataVerification.ThrowIfOutOfRange(value, "MaxPagesAfterCurrent", 0, 10, UseWebPartPageUserException: true);
				maxPagesAfterCurrent = value;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1417985u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Setting webpart property failed: {0}", ex.GetType());
				base.Messages.Add(new ControlMessage(null, MessageLevel.Error, -1, ex.GetType().ToString(), ex.Message, "", ex.StackTrace, ULS.CorrelationGetVisibleID().ToString(), showInEditModeOnly: false, showForViewerUsers: true, encodeDetails: true));
				throw ex;
			}
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ComplexResultSort[] AvailableSorts
	{
		get
		{
			if (availableSorts == null)
			{
				return DefaultAvailableSorts;
			}
			return availableSorts;
		}
		set
		{
			availableSorts = value;
		}
	}

	protected virtual ComplexResultSort[] DefaultAvailableSorts
	{
		get
		{
			ComplexResultSort[] array = new ComplexResultSort[5];
			ComplexResultSort complexResultSort = new ComplexResultSort();
			complexResultSort.name = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_ResultsView_0);
			complexResultSort.sorts = new List<ResultSort>();
			array[0] = complexResultSort;
			complexResultSort = new ComplexResultSort();
			complexResultSort.name = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_ResultsView_DateNewest);
			complexResultSort.sorts = new List<ResultSort>();
			complexResultSort.sorts.Add(new ResultSort("Write", SortDirection.Descending));
			array[1] = complexResultSort;
			complexResultSort = new ComplexResultSort();
			complexResultSort.name = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_ResultsView_DateOldest);
			complexResultSort.sorts = new List<ResultSort>();
			complexResultSort.sorts.Add(new ResultSort("Write", SortDirection.Ascending));
			array[2] = complexResultSort;
			complexResultSort = new ComplexResultSort();
			complexResultSort.name = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_ResultsView_Lifetime);
			complexResultSort.sorts = new List<ResultSort>();
			complexResultSort.sorts.Add(new ResultSort("ViewsLifeTime", SortDirection.Descending));
			array[3] = complexResultSort;
			complexResultSort = new ComplexResultSort();
			complexResultSort.name = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_ResultsView_Recent);
			complexResultSort.sorts = new List<ResultSort>();
			complexResultSort.sorts.Add(new ResultSort("ViewsRecent", SortDirection.Descending));
			array[4] = complexResultSort;
			return array;
		}
	}

	[DefaultValue(null)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string AvailableSortsJson
	{
		get
		{
			return base.ScriptSerializer.Serialize(AvailableSorts);
		}
		set
		{
			AvailableSorts = ScriptDeserialize<ComplexResultSort[]>(value);
		}
	}

	[ClientPropertyName("showSortOptions")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool ShowSortOptions
	{
		get
		{
			return showSortOptions;
		}
		set
		{
			showSortOptions = value;
		}
	}

	[ClientPropertyName("isXGeoFlighted")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool IsXGeoFlighted
	{
		get
		{
			isXGeoFlighted = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.XGeoSearchUI);
			return isXGeoFlighted;
		}
		set
		{
			isXGeoFlighted = value;
		}
	}

	[ClientPropertyName("searchCenterXGeoLocations")]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string SearchCenterXGeoLocations
	{
		get
		{
			return searchCenterXGeoLocations;
		}
		set
		{
			searchCenterXGeoLocations = value;
		}
	}

	[ClientPropertyName("xGeoTenantsInfo")]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string XGeoTenantsInfo
	{
		get
		{
			return xGeoTenantsInfo;
		}
		set
		{
			xGeoTenantsInfo = value;
		}
	}

	[ClientPropertyName("showXGeoOptions")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool ShowXGeoOptions
	{
		get
		{
			return showXGeoOptions;
		}
		set
		{
			showXGeoOptions = value;
		}
	}

	[ClientPropertyName("isXGeo3SForwardingFlighted")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool IsXGeo3SForwardingFlighted
	{
		get
		{
			isXGeoFlighted = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.XGeo3SForwardingUI);
			return isXGeoFlighted;
		}
		set
		{
			isXGeo3SForwardingFlighted = value;
		}
	}

	[ClientPropertyName("enableXGeo3SForwarding")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool EnableXGeo3SForwarding
	{
		get
		{
			if (enableXGeo3SForwarding)
			{
				return IsXGeo3SForwardingFlighted;
			}
			return false;
		}
		set
		{
			enableXGeo3SForwarding = value;
		}
	}

	[ClientPropertyName("showLanguageOptions")]
	[DefaultValue(true)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool ShowLanguageOptions
	{
		get
		{
			return showLanguageOptions;
		}
		set
		{
			showLanguageOptions = value;
		}
	}

	[ClientPropertyName("repositionLanguageDropDown")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool RepositionLanguageDropDown
	{
		get
		{
			return repositionLanguageDropDown;
		}
		set
		{
			repositionLanguageDropDown = value;
		}
	}

	[ClientPropertyName("showPaging")]
	[DefaultValue(true)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool ShowPaging
	{
		get
		{
			return showPaging;
		}
		set
		{
			showPaging = value;
		}
	}

	[ClientPropertyName("showResults")]
	[DefaultValue(true)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool ShowResults
	{
		get
		{
			return showResults;
		}
		set
		{
			showResults = value;
		}
	}

	[ClientPropertyName("showBestBets")]
	[DefaultValue(true)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool ShowBestBets
	{
		get
		{
			return showBestBets;
		}
		set
		{
			showBestBets = value;
		}
	}

	[ClientPropertyName("showPersonalFavorites")]
	[DefaultValue(true)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool ShowPersonalFavorites
	{
		get
		{
			return showPersonalFavorites;
		}
		set
		{
			showPersonalFavorites = value;
		}
	}

	[ClientPropertyName("showDefinitions")]
	[DefaultValue(true)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool ShowDefinitions
	{
		get
		{
			return showDefinitions;
		}
		set
		{
			showDefinitions = value;
		}
	}

	[ClientPropertyName("showDidYouMean")]
	[DefaultValue(true)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool ShowDidYouMean
	{
		get
		{
			return showDidYouMean;
		}
		set
		{
			showDidYouMean = value;
		}
	}

	[ClientPropertyName("showAdvancedLink")]
	[DefaultValue(true)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool ShowAdvancedLink
	{
		get
		{
			return showAdvancedLink;
		}
		set
		{
			showAdvancedLink = value;
		}
	}

	[ClientPropertyName("advancedUrl")]
	[DefaultValue("advanced.aspx")]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string AdvancedSearchPageAddress
	{
		get
		{
			return advancedSearchPageAddress;
		}
		set
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			if (!string.IsNullOrEmpty(value))
			{
				if (!SPUrlUtility.IsProtocolAllowed(value))
				{
					throw new WebPartPageUserException(Microsoft.SharePoint.Portal.WebControls.SearchCommon.GetLocResourceString(LocStringId.SearchBox_ErrorURL));
				}
				advancedSearchPageAddress = value;
			}
		}
	}

	[ClientPropertyName("showPreferencesLink")]
	[DefaultValue(true)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool ShowPreferencesLink
	{
		get
		{
			return showPreferencesLink;
		}
		set
		{
			showPreferencesLink = value;
		}
	}

	[ClientPropertyName("showResultCount")]
	[DefaultValue(true)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool ShowResultCount
	{
		get
		{
			return showResultCount;
		}
		set
		{
			showResultCount = value;
		}
	}

	[ClientPropertyName("showUpScopeMessage")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool ShowUpScopeMessage
	{
		get
		{
			return showUpScopeMessage;
		}
		set
		{
			showUpScopeMessage = value;
		}
	}

	[ClientPropertyName("scrollToTopOnRedraw")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool ScrollToTopOnRedraw
	{
		get
		{
			return scrollToTopOnRedraw;
		}
		set
		{
			scrollToTopOnRedraw = value;
		}
	}

	[ClientPropertyName("useSimplifiedQueryBuilder")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool UseSimplifiedQueryBuilder
	{
		get
		{
			return useSimplifiedQueryBuilder;
		}
		set
		{
			useSimplifiedQueryBuilder = value;
		}
	}

	[Browsable(false)]
	[ClientPropertyName("preloadedItemTemplateIds")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ExtenderControlProperty]
	public string[] PreloadedItemTemplateIds
	{
		get
		{
			if (preloadedItemTemplateIds == null)
			{
				return DefaultPreloadedItemTemplateIds;
			}
			return preloadedItemTemplateIds;
		}
		set
		{
			if (value != null)
			{
				for (int i = 0; i < value.Length; i++)
				{
					string text = RevertSiteCollectionToken(value[i]);
					if (!IsTemplateLocationValid(text))
					{
						text = string.Empty;
					}
					value[i] = text;
				}
			}
			preloadedItemTemplateIds = value;
		}
	}

	protected virtual string[] DefaultPreloadedItemTemplateIds => new string[8] { "~sitecollection/_catalogs/masterpage/Display Templates/Search/Group_Default.js", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Default.js", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Site.js", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Word.js", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_PowerPoint.js", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Person_CompactHorizontal.js", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_BestBet.js", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_WebPage.js" };

	[DefaultValue(null)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string PreloadedItemTemplateIdsJson
	{
		get
		{
			return base.ScriptSerializer.Serialize(PreloadedItemTemplateIds);
		}
		set
		{
			PreloadedItemTemplateIds = ScriptDeserialize<string[]>(value);
		}
	}

	[ClientPropertyName("showAlertMe")]
	[DefaultValue(true)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool ShowAlertMe
	{
		get
		{
			if (showAlertMe)
			{
				try
				{
					return SearchCommon.GetSearchServiceApplicationInfo()?.AlertsEnabled ?? showAlertMe;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2233761u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Setting ShowAlertMe webpart property failed: {0}", ex.GetType());
					base.Messages.Add(new ControlMessage(null, MessageLevel.Error, -1, ex.GetType().ToString(), ex.Message, "", ex.StackTrace, ULS.CorrelationGetVisibleID().ToString(), showInEditModeOnly: false, showForViewerUsers: true, encodeDetails: true));
				}
			}
			return showAlertMe;
		}
		set
		{
			showAlertMe = value;
		}
	}

	[ClientPropertyName("showViewDuplicates")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool ShowViewDuplicates
	{
		get
		{
			return showViewDuplicates;
		}
		set
		{
			showViewDuplicates = value;
		}
	}

	protected void SyncSelectedPropertiesWithMappings(string propertyMappings)
	{
		SelectedProperties = ParseAllSelectedPropertiesFromMappings(propertyMappings);
	}

	protected override void OnInit(EventArgs e)
	{
		LogWebPartEventForAllResultsQuery("OnInit", "Start");
		base.OnInit(e);
		LogWebPartEventForAllResultsQuery("OnInit", "End");
	}

	protected override void OnLoad(EventArgs e)
	{
		LogWebPartEventForAllResultsQuery("OnLoad", "Start");
		SearchUXMonitoredScope searchUXMonitoredScope = new SearchUXMonitoredScope((WebPart)(object)this, "ResultScriptWebPart::OnLoad");
		try
		{
			if (IsSharePointCrawler())
			{
				LogWebPartEventForAllResultsQuery("OnLoad", "End");
				return;
			}
			if (string.IsNullOrEmpty(base.RenderTemplateId))
			{
				base.RenderTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Control_SearchResults.js";
			}
			if (DataProvider != null && DataProvider.Properties != null)
			{
				DataProvider.Properties["CrossGeoQuery"] = (EnableXGeo3SForwarding ? "true" : "false");
				if (SPContext.Current != null)
				{
					DataProvider.Properties["ListId"] = SPContext.Current.ListId.ToString();
				}
				if (SPContext.Current != null && SPContext.Current.ListItem != null)
				{
					DataProvider.Properties["ListItemId"] = ((SPItem)SPContext.Current.ListItem).ID;
				}
				TaxonomyNavigationContext current = TaxonomyNavigationContext.Current;
				if (current != null)
				{
					NavigationTerm friendlyUrlTerm = current.FriendlyUrlTerm;
					if (friendlyUrlTerm != null)
					{
						DataProvider.Properties["TermId"] = ((NavigationTermSetItem)friendlyUrlTerm).Id.ToString();
						DataProvider.Properties["TermSetId"] = ((NavigationTermSetItem)friendlyUrlTerm.TermSet).Id.ToString();
						DataProvider.Properties["TermStoreId"] = friendlyUrlTerm.TermSet.TermStoreId.ToString();
					}
				}
			}
			base.OnLoad(e);
			((Control)(object)this).EnsureChildControls();
		}
		finally
		{
			((IDisposable)searchUXMonitoredScope)?.Dispose();
		}
		LogWebPartEventForAllResultsQuery("OnLoad", "End");
	}

	protected override void CreateChildControls()
	{
		SearchUXMonitoredScope searchUXMonitoredScope = new SearchUXMonitoredScope((WebPart)(object)this, "ResultScriptWebPart::CreateChildControls");
		try
		{
			if (DataProvider != null)
			{
				((Control)(object)this).Controls.Add((Control)(object)DataProvider);
			}
			if (RenderOnServer && !IsSharePointCrawler())
			{
				((Control)(object)this).Controls.Add((Control)(object)ServerRenderer);
			}
			((Control)(object)this).CreateChildControls();
		}
		finally
		{
			((IDisposable)searchUXMonitoredScope)?.Dispose();
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		LogWebPartEventForAllResultsQuery("OnPreRender", "Start");
		SearchUXMonitoredScope searchUXMonitoredScope = new SearchUXMonitoredScope((WebPart)(object)this, "ResultScriptWebPart::OnPreRender");
		try
		{
			GenerateDataProviderMessage();
			if (!RenderOnServer && !IsSharePointCrawler())
			{
				RegisterTemplateScript(ItemBodyTemplateId);
				RegisterTemplateScript(ItemTemplateId);
				RegisterTemplateScript(GroupTemplateId);
				if (PreloadedItemTemplateIds != null)
				{
					string[] array = PreloadedItemTemplateIds;
					foreach (string text in array)
					{
						if (!string.IsNullOrEmpty(text))
						{
							RegisterTemplateScript(text);
						}
					}
				}
			}
			base.OnPreRender(e);
		}
		finally
		{
			((IDisposable)searchUXMonitoredScope)?.Dispose();
		}
		LogWebPartEventForAllResultsQuery("OnPreRender", "End");
	}

	protected override void Render(HtmlTextWriter writer)
	{
		LogWebPartEventForAllResultsQuery("Render", "Start");
		SearchUXMonitoredScope searchUXMonitoredScope = new SearchUXMonitoredScope((WebPart)(object)this, "ResultScriptWebPart::Render");
		try
		{
			if (RenderOnServer)
			{
				((Control)(object)this).RenderChildren(writer);
			}
			((WebPart)this).Render(writer);
		}
		finally
		{
			((IDisposable)searchUXMonitoredScope)?.Dispose();
		}
		LogWebPartEventForAllResultsQuery("Render", "End");
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		SearchUXMonitoredScope searchUXMonitoredScope = new SearchUXMonitoredScope((WebPart)(object)this, "ResultScriptWebPart::RenderWebPart");
		try
		{
			if (!RenderOnServer && !IsSharePointCrawler())
			{
				base.RenderWebPart(output);
			}
		}
		finally
		{
			((IDisposable)searchUXMonitoredScope)?.Dispose();
		}
	}

	protected override void RegisterFrameworkScript()
	{
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SearchUI.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.js", false);
		base.RegisterFrameworkScript();
	}

	public override ToolPart[] GetToolParts()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return (ToolPart[])(object)new ToolPart[2]
		{
			new ResultScriptToolPart(),
			(ToolPart)new WebPartToolPart()
		};
	}

	internal static Dictionary<string, List<string>> ParsePropertyMappingsString(string mappings)
	{
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		if (!string.IsNullOrEmpty(mappings))
		{
			mappings = mappings.Replace("&quot;", "");
			mappings = mappings.Replace("\"", "");
			mappings = mappings.Replace("'", "");
			mappings = Regex.Replace(mappings, "{[^}]+}", "");
			string[] array = mappings.Split(',');
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				string text = array[i];
				string[] array2 = text.Split(':');
				if (array2.Length < 1)
				{
					ULS.SendTraceTag(6324315u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.VerboseEx, "Invalid mapping value");
					continue;
				}
				string text2 = array2[0];
				if (string.IsNullOrWhiteSpace(text2))
				{
					ULS.SendTraceTag(6324316u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.VerboseEx, "Invalid slot mapping : {0}", text);
				}
				else if (dictionary.ContainsKey(text2))
				{
					ULS.SendTraceTag(6324317u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.VerboseEx, "Duplicate mapping value");
				}
				else if (array2.Length == 2)
				{
					string[] array3 = array2[1].Split(';');
					dictionary.Add(text2, new List<string>());
					string[] array4 = array3;
					foreach (string text3 in array4)
					{
						if (!string.IsNullOrWhiteSpace(text3) && !dictionary[text2].Contains(text3))
						{
							dictionary[text2].Add(text3);
						}
					}
				}
				else if (array2.Length == 1)
				{
					dictionary.Add(text2, null);
				}
			}
		}
		return dictionary;
	}

	internal static string[] ParseAllSelectedPropertiesFromMappings(string mappingsString)
	{
		return ParseAllSelectedPropertiesFromMappings(ParsePropertyMappingsString(mappingsString));
	}

	internal static string[] ParseAllSelectedPropertiesFromMappings(Dictionary<string, List<string>> mappingsDict)
	{
		if (mappingsDict != null && mappingsDict.Count > 0)
		{
			IEnumerable<List<string>> all = mappingsDict.Select((KeyValuePair<string, List<string>> eachPair) => (eachPair.Value != null) ? eachPair.Value : new string[1] { eachPair.Key }.ToList());
			return ScriptWebPart.Union(all, StringComparer.Ordinal).ToArray();
		}
		return new string[0];
	}

	private int GetMaxPageSize()
	{
		int result = 50;
		if (UseSharedDataProvider && base.AppManager.QueryGroups.TryGetValue(base.QueryGroupName, out var value))
		{
			object value2 = null;
			if (value.DataProvider != null && value.DataProvider.Properties != null && value.DataProvider.Properties.TryGetValue("Discovery_Max_Page_Size_Override", out value2))
			{
				result = (int)value2;
			}
		}
		return result;
	}

	internal string GetQueryPropertiesTemplateUrl()
	{
		if (SPContext.Current != null)
		{
			if (SPContext.Current.ListItem == null)
			{
				return SiteSearchQueryPropertiesTemplateBuilder.CreateQueryPropertiesTemplateUrl();
			}
			return ResultsWebPartQueryPropertiesTemplateBuilder.CreateQueryPropertiesTemplateUrl(this);
		}
		return "";
	}
}
