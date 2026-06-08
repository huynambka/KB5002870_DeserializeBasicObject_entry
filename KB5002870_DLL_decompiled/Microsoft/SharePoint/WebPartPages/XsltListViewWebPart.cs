using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.PageInstrumentation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebControls.SharePointJsApiUtils.SPGantt;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class XsltListViewWebPart : BaseXsltListWebPart, IWebPartTable, ISupportIndexing, IWebPartToolPaneCustomProperties
{
	[Flags]
	internal enum WOPIDocumentTypes
	{
		None = 0,
		Invalid = 1,
		Word = 2,
		Excel = 4,
		PowerPoint = 8,
		OneNote = 0x10,
		ExcelForm = 0x20,
		Folder = 0x40,
		SuiteExtensionApp = 0x80,
		Visio = 0x100
	}

	internal class NewWOPIDocumentInfo
	{
		private static readonly Guid KillSwitchVisioEditLicense = new Guid("75d2f2a7-baaa-4fe4-a315-d9c10a9f33ae");

		private static readonly Guid KillSwitchEnforceVisioEditLicense = new Guid("aec820b0-20a9-4be2-abf8-106d4b42db09");

		internal bool NewWOPIDocumentEnabled { get; private set; }

		internal string NewWOPIDocumentUrl { get; private set; }

		internal WOPIDocumentTypes NewWOPIDocumentTypes { get; private set; }

		internal NewWOPIDocumentInfo(SPList list, SPWeb web, string rootFolder, SPWeb realWeb)
		{
			NewWOPIDocumentEnabled = false;
			bool flag = web.Site.WebApplication.IsUserLicensedForEntity("OfficeWebAppsEdit");
			if (!SPKillSwitch.IsActivated(KillSwitchVisioEditLicense, "08/10/2017", "KillSwitchVisioEditLicense") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioEditLicenseCheck))
			{
				NewWOPIDocumentTypes = (flag ? (WOPIDocumentTypes.Word | WOPIDocumentTypes.Excel | WOPIDocumentTypes.PowerPoint | WOPIDocumentTypes.OneNote | WOPIDocumentTypes.ExcelForm) : WOPIDocumentTypes.None);
				if (!SPKillSwitch.IsActivated(KillSwitchEnforceVisioEditLicense, "12/28/2017", "KillSwitchEnforceVisioEditLicense") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnforceVisioEditLicenseCheck))
				{
					if (web.Site.WebApplication.IsUserLicensedForEntity("VisioOnlineEdit"))
					{
						flag = true;
						NewWOPIDocumentTypes |= WOPIDocumentTypes.Visio;
					}
				}
				else if (web.SiteSubscriptionSettingsCache.PreviewFeaturesEnabled || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioDrawingCreation) || web.Site.WebApplication.IsUserLicensedForEntity("VisioOnlineEdit"))
				{
					flag = true;
					NewWOPIDocumentTypes |= WOPIDocumentTypes.Visio;
				}
			}
			if (!(list is SPDocumentLibrary) || list.BaseTemplate == SPListTemplateType.WebPageLibrary || !(list.TemplateFeatureId != GuidConstants.CorporateCatalogFeatureID) || !(list.TemplateFeatureId != GuidConstants.OfficeExtensionCatalogFeatureID) || list is SPPictureLibrary || (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.NewDocumentTemplate) && list.ContentTypesEnabled) || list.BaseTemplate == SPListTemplateType.ThemeCatalog || !flag || !UserHasFolderAddListItemPermission(list, rootFolder) || !SPWOPIHost.IsWOPIEnabled(list, SPWOPIAction.EditNew))
			{
				return;
			}
			string text = SPWOPIHost.GetWOPIRedirectUrl("dotx", "", SPTypeOfRedirect.GetCreateRedirect);
			string text2 = ((realWeb == null || SPContext.Current == null || !SPContext.Current.HasRemoteContext) ? list.ParentWebUrl : realWeb.Url);
			if (!string.IsNullOrEmpty(text2) && text2 != "/")
			{
				text = text2 + text;
			}
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			int num = text.IndexOf("id=", StringComparison.OrdinalIgnoreCase);
			string text3 = text;
			if (num != -1)
			{
				text3 = text.Substring(0, num);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(text3);
			if (!text3.EndsWith("?", StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder.Append("?");
			}
			string text4 = (string.IsNullOrEmpty(rootFolder) ? list.RootFolderUrl : rootFolder);
			if (string.IsNullOrEmpty(text4))
			{
				return;
			}
			stringBuilder.Append("SaveLocation");
			stringBuilder.Append("=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text4));
			stringBuilder.Append("&");
			stringBuilder.Append("DefaultItemOpen=1");
			if (realWeb != null && SPContext.Current != null && SPContext.Current.HasRemoteContext)
			{
				string remoteListQueryStringParameters = SPUtility.GetRemoteListQueryStringParameters();
				if (remoteListQueryStringParameters != null)
				{
					stringBuilder.Append(remoteListQueryStringParameters);
				}
			}
			NewWOPIDocumentEnabled = true;
			NewWOPIDocumentUrl = SPHttpUtility.UrlPathEncode(stringBuilder.ToString(), allowHashParameter: false);
		}
	}

	private const string AutoModeString = "InlineEdit";

	private const string formKey = "dvt_form_key";

	private const string TitleName = "Title";

	private const string IsNextParameterName = "IsNext";

	private const string c_ShowRibbonParameterName = "ShowRibbon";

	internal const string c_MinimizePage = "Minimized";

	internal const string c_ExplorerWindowUrl = "ExplorerWindowUrl";

	internal const string c_FilePickerQueryParam = "p";

	private bool _hasOverrideSelectCommand;

	private bool _addServerFilterOperationHash;

	private string _additionalQueryString;

	private bool _disableColumnFiltering;

	private PropertyDescriptorCollection _tableSchema;

	private DataTable _dataTable;

	internal ArrayList fieldJSLinkUrls = new ArrayList();

	private SPGridInitGenerator _gridInitGenerator;

	internal bool renderForRenderListData;

	internal HierarchyIntrinsicFields _hierarchyFields;

	internal bool _bDefaultControl;

	internal bool _bInsideWikiPage;

	private bool? inplaceSearchEnabled;

	private bool? disableViewSelectorMenu;

	private bool? disableSaveAsNewViewButton;

	private bool _showOnTimelineIfAvailable = true;

	private string _timelineViewName;

	internal static Guid s_guidDocIdFeatureGuid = new Guid("{B50E3104-6812-424f-A011-CC90E6327318}");

	internal static Guid s_guidMetadataNavFeatureGuid = new Guid("7201d6a4-a5d3-49a1-8c19-19c4bac6e668");

	internal static Guid s_guidCMSNavigationFeatureGuid = new Guid("89E0306D-453B-4ec5-8D68-42067CDBF98E");

	private PageImpressionWebPart _loggingWebPart;

	private static XsltListViewWebPart s_default;

	private CSRViewSelectorMenuPivotControl m_viewSelectorPivot;

	private bool _showControlDivDefault;

	private static List<CustomWebPartProperty> customXlvProps = new List<CustomWebPartProperty>
	{
		new CustomWebPartProperty
		{
			PropertyName = "ServerRender",
			PropertyDescription = "ServerRenderDescription",
			Catetory = "Miscellaneous",
			RequiresDesignerPermission = false,
			IsCSROnly = false,
			V14Hidden = true
		},
		new CustomWebPartProperty
		{
			PropertyName = "DisableViewSelectorMenu",
			PropertyDescription = "DisableViewSelectorMenu",
			Catetory = "Miscellaneous",
			RequiresDesignerPermission = false,
			IsCSROnly = true
		},
		new CustomWebPartProperty
		{
			PropertyName = "DisableSaveAsNewViewButton",
			PropertyDescription = "DisableSaveAsNewViewButton",
			Catetory = "Miscellaneous",
			RequiresDesignerPermission = false,
			IsCSROnly = true
		},
		new CustomWebPartProperty
		{
			PropertyName = "InplaceSearchEnabled",
			PropertyDescription = "InplaceSearchEnabled",
			Catetory = "Miscellaneous",
			RequiresDesignerPermission = false,
			IsCSROnly = true
		},
		new CustomWebPartProperty
		{
			PropertyName = "JSLink",
			PropertyDescription = "JSLinkDescription",
			Catetory = "Miscellaneous",
			RequiresDesignerPermission = true,
			propertyType = SPClientWebPartElement.ClientWebPartPropertyType.String,
			V14Hidden = true
		}
	};

	private bool? _shouldRenderAsParentHierarchy;

	internal bool? _bClientRender;

	private bool? _viewGrouped = null;

	private IDictionary<Guid, string> m_dictDisabledColumnFilters;

	private static readonly string defaultParameterBinding = "  <ParameterBinding Name=\"dvt_sortdir\" Location=\"Postback;Connection\"/>\r\n            <ParameterBinding Name=\"dvt_sortfield\" Location=\"Postback;Connection\"/>\r\n            <ParameterBinding Name=\"dvt_startposition\" Location=\"Postback\" DefaultValue=\"\"/>\r\n            <ParameterBinding Name=\"dvt_firstrow\" Location=\"Postback;Connection\"/>\r\n            <ParameterBinding Name=\"OpenMenuKeyAccessible\" Location=\"Resource(wss,OpenMenuKeyAccessible)\" />\r\n            <ParameterBinding Name=\"open_menu\" Location=\"Resource(wss,open_menu)\" />\r\n            <ParameterBinding Name=\"select_deselect_all\" Location=\"Resource(wss,select_deselect_all)\" />\r\n            <ParameterBinding Name=\"idPresEnabled\" Location=\"Resource(wss,idPresEnabled)\" />";

	private static readonly string defaultParameterBinding2 = " <ParameterBinding Name=\"NoAnnouncements\" Location=\"Resource(wss,noXinviewofY_LIST)\" />\r\n           <ParameterBinding Name=\"NoAnnouncementsHowTo\" Location=\"Resource(core,noXinviewofY_DEFAULT)\" />\r\n           <ParameterBinding Name=\"AddNewAnnouncement\" Location=\"Resource(wss,addnewitem)\" />\r\n           <ParameterBinding Name=\"MoreAnnouncements\" Location=\"Resource(wss,moreItemsParen)\" />";

	private static readonly string defaultDocDetailParameterBinding = "  <ParameterBinding Name=\"Modified_By\" Location=\"Resource(wss,Modified_By)\" />\r\n            <ParameterBinding Name=\"Modified\" Location=\"Resource(wss,Modified)\" />";

	private SPDataSourceMode _dataSourceMode;

	private SPViewScope _dataSourceOriginalViewScope;

	private string _selectParameters;

	private XmlNode groupNode;

	internal static string StartupJSLinkScript = "var SPClientTemplates={};\r\nSPClientTemplates.TemplateManager={};\r\nSPClientTemplates.TemplateManager.c_templateOverrides = {};\r\nSPClientTemplates.TemplateManager.RegisterTemplateOverrides = function(override)\r\n{\r\n        if (override && override.Templates && override.Templates.Fields) {\r\n            for(var key in override.Templates.Fields) {\r\n                SPClientTemplates.TemplateManager.c_templateOverrides[key] = override.Templates.Fields[key];\r\n            }\r\n        }\r\n};";

	private static string[] c_precludedFieldType = new string[3] { "image", "html", "summarylinks" };

	private static Guid c_nullFieldReferenceKillSwitchId = new Guid("{1E35CC07-611C-4926-9334-D59295A90624}");

	internal static readonly string sortable = "Sortable";

	internal static readonly string filterable = "Filterable";

	private SPFieldUser viewUserField;

	private bool bCalloutMenuSet;

	private static Guid s_gPinnedToFiltersPaneAttrKillswitch = new Guid("{BB7D0852-30FA-4C3E-80CE-A7EA5A960C8F}");

	private static Guid s_gEncodeCalculatedField = new Guid("{E67C60E3-956B-43D7-96AA-7D0F53358400}");

	private static Guid s_gShowInFiltersPaneKillswitch = new Guid("{2FAAE3EC-1873-4BE7-985F-E696F9EB6714}");

	[ThreadStatic]
	internal static int _viewCounter;

	private bool? _bInGridMode;

	private string rootFolder;

	private string viewSchemaXML;

	private string _jsControllerInstanceName;

	private GridSerializer m_gridDataSerializer;

	private SPGridSerializerGenerator m_gridSerializerGen;

	private bool isSLVInited;

	private bool isSingleListView;

	private string odNextListViewContainerId = "";

	private static Guid KillSwitchDelayedLoadJSGridCssRef = new Guid("9A751857-2C66-4335-885D-2D0436272125");

	internal static readonly string ShowRibbonCookieName = "XSLTListViewWebPartShowRibbon";

	private bool hasAdvancedField;

	internal bool hasTitleField;

	private int? m_viewCounter = null;

	private NewWOPIDocumentInfo m_WOPIInfo;

	private static readonly Guid KillSwitchVisioEditLicense = new Guid("75D2F2A7-BAAA-4FE4-A315-D9C10A9F33AE");

	private static readonly Guid KillSwitchVisioEditFakeLicense = new Guid("BDE14C63-89F3-40C1-80AA-136EF1076BE6");

	private string _overrideScope;

	internal static readonly Guid DecodedUrlKillSwitch = new Guid("17917D2C-CD30-4101-A3BA-2F1BE9E43F5E");

	private static Guid s_guidExpandGroupWithRenderOption = new Guid("52A96703-889E-42FB-AE6A-0E5BF9A46959");

	private static readonly Guid s_returnFileSizeKillSwitch = new Guid("975DA8CE-2718-4349-B367-AD62507ECF58");

	internal static Guid s_guidLogListView = new Guid("3061D208-CA1D-476C-9B67-32FA26C80583");

	private static Guid s_guidAddVirusStatusField = new Guid("D0C19CCC-0B38-4181-A887-D17BA8B87E1F");

	private static Guid s_guidAddRequiredFields = new Guid("562315A8-5ABE-4C80-A451-338CCE0C435A");

	private static Guid s_guidCheckIDQueryString = new Guid("6B0D3B18-3E3A-48FF-98B2-DAEC8876CE78");

	private static Guid s_guidAddSizeFieldKillSwitch = new Guid("60F51AC6-A7BC-4FE2-929F-D07414C67A31");

	private static readonly Guid DisableNewExperienceInDialogKillSwitch = new Guid("DD563A26-EF5E-4A9A-8A38-98F286DADFB0");

	private static readonly Guid ClassicVsModern = new Guid("e8eaacc2-89bf-4f85-919d-059ad3f0eb0b");

	private static readonly Guid ForceRenderNewExperienceKillSwitch = new Guid("2D687343-FFD2-4069-9FDA-F0C4E0B0442F");

	private static readonly string ForceRenderNewExperienceQueryStringParameterKey = "TryNewFeature";

	private static readonly Guid CheckUnghostedKillSwitch = new Guid("477507A5-2C17-4AE0-9572-B383ED66CEC8");

	private static readonly Guid UseLookupIDInQueryKillSwitch = new Guid("CA1CF838-5077-489B-8E6F-9409614806D9");

	private bool _hasClientDataSource;

	PropertyDescriptorCollection IWebPartTable.Schema
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (_tableSchema == null && DataTable != null)
			{
				_tableSchema = GetSchema(DataTable.DefaultView[0]);
			}
			return _tableSchema;
		}
	}

	private CSRViewSelectorMenuPivotControl ViewSelectorPivot
	{
		get
		{
			if (m_viewSelectorPivot == null)
			{
				m_viewSelectorPivot = new CSRViewSelectorMenuPivotControl();
				m_viewSelectorPivot.List = SPList;
			}
			return m_viewSelectorPivot;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.Shared, true)]
	public bool DisableViewSelectorMenu
	{
		get
		{
			if (disableViewSelectorMenu.HasValue)
			{
				return disableViewSelectorMenu.Value;
			}
			if (SPList != null && SPList.BaseTemplate == SPListTemplateType.Survey)
			{
				return true;
			}
			if (HideOneDriveViewSelector)
			{
				return true;
			}
			_showControlDivDefault = true;
			return !ShowControlDiv;
		}
		set
		{
			disableViewSelectorMenu = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(true)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.User)]
	public bool ShowTimelineIfAvailable
	{
		get
		{
			return _showOnTimelineIfAvailable;
		}
		set
		{
			_showOnTimelineIfAvailable = value;
		}
	}

	private bool HideOneDriveViewSelector
	{
		get
		{
			if (SPList != null && SPContext.Current != null && SPContext.Current.ListId == SPList.ID && SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MoveSearchToLeftNav))
			{
				if (view != null)
				{
					return view.Views.Count <= 1;
				}
				return false;
			}
			return false;
		}
	}

	private bool HideOneDriveInplaceSearch
	{
		get
		{
			if (SPList != null && SPContext.Current != null && SPContext.Current.ListId == SPList.ID && SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MoveSearchToLeftNav) && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ShowOneDriveInplaceSearch))
			{
				return true;
			}
			return false;
		}
	}

	private bool ShowControlDiv
	{
		get
		{
			if (SPList == null || SPContext.Current == null || SPContext.Current.ListId == Guid.Empty)
			{
				if (_bDefaultControl && (SPRequestModule.IsCsomRestRequest(HttpContext.Current) || HttpContext.Current == null))
				{
					return _showControlDivDefault;
				}
				return true;
			}
			if ((SPContext.Current.ListId == SPList.ID || m_hasEffectiveList) && (!_bDefaultControl || !_bInsideWikiPage) && SPList.BaseTemplate != SPListTemplateType.Survey)
			{
				if (SPList.BaseTemplate == SPListTemplateType.WebPageLibrary && base.WebPartManager != null && base.WebPartManager.Page != null)
				{
					return !(base.WebPartManager.Page is WikiEditPage);
				}
				return true;
			}
			return false;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.Shared, true)]
	public bool DisableSaveAsNewViewButton
	{
		get
		{
			if (SPList != null && SPList.HasExternalDataSource)
			{
				return true;
			}
			if (HideOneDriveViewSelector)
			{
				return true;
			}
			if (disableSaveAsNewViewButton.HasValue)
			{
				return disableSaveAsNewViewButton.Value;
			}
			_showControlDivDefault = true;
			return !ShowControlDiv;
		}
		set
		{
			disableSaveAsNewViewButton = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public new string ViewFlag
	{
		get
		{
			return string.Empty;
		}
		set
		{
		}
	}

	public bool ViewSelectorFetchAsync { get; set; }

	internal bool UseFullPivotViewSelector
	{
		get
		{
			if (!ViewSelectorFetchAsync && Page != null && Page is WebPartPage && SPContext.Current != null && SPList != null)
			{
				return SPContext.Current.ListId == SPList.ID;
			}
			return false;
		}
	}

	[PersistenceMode(PersistenceMode.Attribute)]
	[Personalizable(PersonalizationScope.Shared, false)]
	public bool InplaceSearchEnabled
	{
		get
		{
			if (SPList != null && SPList.Hidden)
			{
				return false;
			}
			if (SPList != null && SPList.HasExternalDataSource)
			{
				return false;
			}
			if (HideOneDriveInplaceSearch)
			{
				return false;
			}
			if (inplaceSearchEnabled.HasValue)
			{
				return inplaceSearchEnabled.Value;
			}
			_showControlDivDefault = false;
			return ShowControlDiv;
		}
		set
		{
			inplaceSearchEnabled = value;
		}
	}

	[PersistenceMode(PersistenceMode.Attribute)]
	[Personalizable(PersonalizationScope.Shared, true)]
	public bool ServerRender { get; set; }

	internal uint RealRowLimit { get; set; }

	internal bool RenderDataFromDataSource { get; set; }

	internal bool ShouldRenderAsParentHierarchy
	{
		get
		{
			if (!_shouldRenderAsParentHierarchy.HasValue)
			{
				if (!ClientRender || DoesViewDoGrouping() || SPList.ItemCount >= base.Web.Site.WebApplication.LargeListThrottleSettings.MaximumResultSet)
				{
					_shouldRenderAsParentHierarchy = false;
				}
				else
				{
					SPDataSourceView sPDataSourceView = ((GetDataSource() is SPDataSource sPDataSource) ? sPDataSource.GetView() : null);
					if (sPDataSourceView != null && sPDataSourceView.SelectParametersDictionary.ContainsKey(SPInlineSearch.SearchIDsParameter))
					{
						_shouldRenderAsParentHierarchy = false;
					}
					else
					{
						if (_hierarchyFields == null)
						{
							_hierarchyFields = HierarchyIntrinsicFields.GetIntrinsicFieldsFromView(view);
						}
						_shouldRenderAsParentHierarchy = !string.IsNullOrEmpty(_hierarchyFields.ParentID) && !string.IsNullOrEmpty(_hierarchyFields.Order);
					}
				}
			}
			return _shouldRenderAsParentHierarchy.Value;
		}
	}

	public bool ClientRender
	{
		get
		{
			if (!_bClientRender.HasValue)
			{
				if (ServerRender || ecbmode || renderForRenderListData || !IsGhosted || base.Web == null || base.Web.UIVersion < 15 || SPList == null || view == null || (view != null && !string.IsNullOrEmpty(view.InlineEdit)) || (SPList != null && SPList.HasExternalDataSource && view != null && !SPExternalList.IsClientRenderingSupported(view, ListViewXmlDom)) || (!base.DesignMode && Context != null && Context.Request != null && SPUtility.IsSearchCrawlerRequest(Context.Request)))
				{
					_bClientRender = false;
				}
				else if (RenderDataFromDataSource || IsClientRenderEnabledForView())
				{
					_bClientRender = true;
				}
				else
				{
					_bClientRender = false;
				}
			}
			return _bClientRender.Value;
		}
		set
		{
		}
	}

	private DataTable DataTable
	{
		get
		{
			if (_dataTable == null)
			{
				EnsureList();
				if (SPList != null && base.Web != null)
				{
					SPQuery sPQuery = new SPQuery();
					sPQuery.IncludeMandatoryColumns = false;
					string originalString = SPAlternateUrl.ContextUri.OriginalString;
					IDictionaryEnumerator enumerator = base.ParameterValues.Collection.GetEnumerator();
					while (enumerator.MoveNext())
					{
						base.Web.Request.SetVar(originalString, (string)enumerator.Key, (string)enumerator.Value);
					}
					if (!string.IsNullOrEmpty(base.RootFolder))
					{
						base.Web.Request.SetVar(originalString, "RootFolder", base.RootFolder);
					}
					ResolveQueryStringsToParameterValues();
					int num = 1;
					foreach (string key in base.FilterOperations.Keys)
					{
						base.Web.Request.SetVar(originalString, "FilterField" + Convert.ToInt32(num), key);
						base.Web.Request.SetVar(originalString, "FilterValue" + Convert.ToInt32(num), base.FilterOperations[key].FilterValue);
						num++;
					}
					sPQuery.ViewXml = ListViewXmlDom.OuterXml;
					SPListItemCollection items = SPList.GetItems(sPQuery, null);
					_dataTable = items.GetDataTable();
					if (_dataTable == null && ListViewXmlDom != null)
					{
						XmlNodeList xmlNodeList = ListViewXmlDom.SelectNodes("ViewFields/FieldRef");
						_dataTable = new DataTable(SPList.Title);
						_dataTable.Locale = CultureInfo.CurrentCulture;
						foreach (XmlNode item in xmlNodeList)
						{
							string value = item.Attributes["Name"].Value;
							SPField fieldByInternalName = SPList.Fields.GetFieldByInternalName(value, bThrowException: false);
							if (fieldByInternalName != null)
							{
								_dataTable.Columns.Add(fieldByInternalName.InternalName, Type.GetType(items.ComputeFieldTypeString(fieldByInternalName, bUseBooleanDataType: false, bUseCalculatedDataType: false, bRetrieveLookupIds: false)));
							}
						}
					}
				}
			}
			return _dataTable;
		}
	}

	[DefaultValue(true)]
	[PersistenceMode(PersistenceMode.Attribute)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DataFormWebPartAsyncDataFetch", "DataFormWebPartAJAXOptions", "DataFormWebPartAsyncDataFetchDescription")]
	[WebBrowsable(true)]
	public override bool InitialAsyncDataFetch
	{
		get
		{
			if (_bDefaultControl)
			{
				return true;
			}
			if (SPList == null || !SPList.HasExternalDataSource)
			{
				return false;
			}
			return base.InitialAsyncDataFetch;
		}
		set
		{
			_asyncDataFetch = value;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.None)]
	public bool HasOverrideSelectCommand
	{
		get
		{
			return _hasOverrideSelectCommand;
		}
		set
		{
			_hasOverrideSelectCommand = value;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.None)]
	public bool AddServerFilterOperationHash
	{
		get
		{
			return _addServerFilterOperationHash;
		}
		set
		{
			_addServerFilterOperationHash = value;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.None)]
	public string AdditionalQueryString
	{
		get
		{
			return _additionalQueryString;
		}
		set
		{
			_additionalQueryString = value;
			if (!string.IsNullOrEmpty(_additionalQueryString))
			{
				char[] trimChars = new char[1] { '&' };
				_additionalQueryString = _additionalQueryString.Trim(trimChars);
			}
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.None)]
	public bool DisableColumnFiltering
	{
		get
		{
			return _disableColumnFiltering;
		}
		set
		{
			_disableColumnFiltering = value;
		}
	}

	public IDictionary<Guid, string> DisabledColumnFilters
	{
		get
		{
			if (m_dictDisabledColumnFilters == null)
			{
				m_dictDisabledColumnFilters = new Dictionary<Guid, string>();
			}
			return m_dictDisabledColumnFilters;
		}
	}

	[DefaultValue("")]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DataViewWebPartParameterBindingsLiteral", "Miscellaneous", "DataViewWebPartParameterBindingsDescription")]
	[WebBrowsable(false)]
	public override string ParameterBindings
	{
		get
		{
			if (string.IsNullOrEmpty(_paramBindings))
			{
				if (!base.IsClientRender)
				{
					EnsureView();
				}
				_paramBindings = defaultParameterBinding;
				string text = null;
				if (view != null)
				{
					text = view.ParameterBindings;
				}
				if (!string.IsNullOrEmpty(text))
				{
					_paramBindings += text;
				}
				else
				{
					_paramBindings += defaultParameterBinding2;
				}
				if (view != null && view.BaseViewID == "14")
				{
					_paramBindings += defaultDocDetailParameterBinding;
				}
				if (view == null)
				{
					string paramBindings = _paramBindings;
					_paramBindings = string.Empty;
					return paramBindings;
				}
			}
			return _paramBindings;
		}
		set
		{
			base.ParameterBindings = value;
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.Shared)]
	public string SelectParameters
	{
		get
		{
			return Utility.GetMemberString(_selectParameters);
		}
		set
		{
			Utility.SetMemberString(ref _selectParameters, value);
		}
	}

	[DefaultValue(SPDataSourceMode.List)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public SPDataSourceMode DataSourceMode
	{
		get
		{
			return _dataSourceMode;
		}
		set
		{
			_dataSourceMode = value;
		}
	}

	internal bool GroupCollapse => groupNode != null;

	internal bool hasGeolocationField { get; set; }

	internal bool HasBusinessDataField { get; set; }

	internal bool RequireFileRefField { get; set; }

	internal bool AddRequiredFields { get; set; }

	internal bool IsModernUI => RequireFileRefField;

	internal bool ModernGroupInUTC
	{
		get
		{
			if (IsModernUI && base.HasGroupBy)
			{
				return !GroupCollapse;
			}
			return false;
		}
	}

	internal bool DatesInUTC
	{
		get
		{
			if ((base.RenderListDataParameters == null || !base.RenderListDataParameters.DatesInUtc) && !ModernGroupInUTC && !base.HasCustomFormatter)
			{
				return NeedUTCDateTime(SPList);
			}
			return true;
		}
	}

	internal bool hasPublishingfield { get; set; }

	internal bool HasTaskOutcomeField { get; set; }

	internal bool HasJSLink { get; set; }

	internal Guid[] FieldClientSideComponentIds { get; set; }

	internal Guid[] CustomActionClientSideComponentIds { get; set; }

	private bool ListAutomaticallyGetsCallout
	{
		get
		{
			if (base.Web.UIVersion >= 15 && SPList != null)
			{
				if (!(SPList is SPDocumentLibrary))
				{
					return SPList.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy;
				}
				return true;
			}
			return false;
		}
	}

	internal bool InGridMode
	{
		get
		{
			if (!_bInGridMode.HasValue)
			{
				if ((base.ViewFlags & SPViewFlags.Grid) != 0)
				{
					_bInGridMode = true;
				}
				else
				{
					_bInGridMode = Context != null && Context.Request != null && SPRequestParameterUtility.QueryStringEquals(Context.Request, "ShowInGrid", "True", StringComparison.Ordinal);
				}
			}
			_ = _bInGridMode.Value;
			return _bInGridMode.Value;
		}
		set
		{
			_bInGridMode = value;
		}
	}

	internal bool AllowGridMode
	{
		get
		{
			if (SPUtility.ContextCompatibilityLevel > 14 && ClientRender && SPList != null && view != null && base.Web != null && base.Web == SPList.ParentWeb && !SPList.DisableGridEditing && !(Page is WebPartMobilePage) && view.TabularView && !view.IsGroupByView && SPList.BaseTemplate != SPListTemplateType.Survey && !SPList.HasExternalDataSource)
			{
				return SPList.DoesUserHavePermissions(SPBasePermissions.EditListItems);
			}
			return false;
		}
	}

	internal bool InGridFullRender
	{
		get
		{
			if (InGridMode && Context.Request != null && SPRequestParameterUtility.QueryStringEquals(Context.Request, "Cmd", "Grid", StringComparison.Ordinal))
			{
				return !SPRequestParameterUtility.QueryStringEquals(Context.Request, "GridMode", "SchemaOnly", StringComparison.Ordinal);
			}
			return false;
		}
	}

	public SPView View
	{
		get
		{
			if (view == null)
			{
				EnsureView();
			}
			return view;
		}
	}

	private string InitScript => string.Format(CultureInfo.InvariantCulture, "g_spPreFetchKeys.push('spgantt.js'); ExecuteOrDelayUntilScriptLoaded(function() {{ g_SPGridInitInfo['{5}'] = new SPGridInitInfo('{0}', {1}, {2}, {3}, '{4}'); }}, 'inplview.js');", JSControllerInstanceName, (GridDataSerializer != null) ? ("\"" + JsonUtility.JsonEncode(Serializer.Shared.SerializeToJson(GridDataSerializer)) + "\"") : "null", (JsInitObject != null) ? Serializer.Shared.SerializeToJson(JsInitObject) : "null", "false", (DataSourceItemCollection == null || DataSourceItemCollection.ListItemCollectionPosition == null) ? string.Empty : DataSourceItemCollection.ListItemCollectionPosition.PagingInfo, (view != null) ? view.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture) : string.Empty);

	private string StartupScript => string.Format(CultureInfo.InvariantCulture, "SP.UI.Workspace.add_resized(function(){{\r\n                        SP.UI.Workspace.remove_resized(arguments.callee);\r\n                        EnsureScriptParams(\r\n                            'inplview',\r\n                            'InitGridFromView',\r\n                            '{0}');\r\n                    }});", new object[1] { (view != null) ? view.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture) : string.Empty });

	public object JsInitObject { get; set; }

	private string JSControllerInstanceName
	{
		get
		{
			if (!string.IsNullOrEmpty(_jsControllerInstanceName))
			{
				return _jsControllerInstanceName;
			}
			return ClientID + "_JSGridController";
		}
		set
		{
			_jsControllerInstanceName = value;
		}
	}

	internal GridSerializer GridDataSerializer
	{
		get
		{
			return m_gridDataSerializer;
		}
		set
		{
			m_gridDataSerializer = value;
		}
	}

	private bool IsSingleListView
	{
		get
		{
			if (!isSLVInited)
			{
				bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SingleListView);
				bool flag2 = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeRibbonOneDrive);
				bool flag3 = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AjaxFolderNav);
				bool flag4 = SPList != null && SPList.ParentWeb.WebTemplateId == 21 && SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && View != null && (View.BaseViewID == null || View.BaseViewID.Equals("51", StringComparison.OrdinalIgnoreCase));
				bool flag5 = SPContext.Current != null && SPContext.Current.HasRemoteContext && SPContext.Current.Web != null && SPContext.Current.Web.WebTemplateId == 21;
				bool flag6 = !ShouldShowRibbon;
				isSingleListView = flag && flag2 && flag3 && (flag4 || flag5) && flag6;
				isSLVInited = true;
			}
			return isSingleListView;
		}
	}

	private bool IsODNextListView
	{
		get
		{
			bool flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.OneDriveNextListEverywhere);
			if (flag && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "IsNext", SPRequestParameterSource.QueryString))
			{
				flag = SPRequestParameterUtility.GetValue<bool>(HttpContext.Current.Request, "IsNext", SPRequestParameterSource.QueryString);
			}
			return flag;
		}
	}

	private bool IsDeribboned { get; set; }

	private bool ShouldShowRibbon
	{
		get
		{
			if (!IsRibbonVisibilityRelevant())
			{
				return true;
			}
			if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "ShowRibbon", SPRequestParameterSource.QueryString))
			{
				bool value = SPRequestParameterUtility.GetValue<bool>(HttpContext.Current.Request, "ShowRibbon", SPRequestParameterSource.QueryString);
				if (value)
				{
					SPReliabilityMonitorBase.WriteUsageTag(6157144u, "User requested to show the ribbon");
				}
				else
				{
					SPReliabilityMonitorBase.WriteUsageTag(6157145u, "User requested to hide the ribbon");
				}
				string value2 = (value ? "1" : "0");
				HttpCookieCollection cookies = HttpContext.Current.Response.Cookies;
				HttpCookie httpCookie = cookies[ShowRibbonCookieName];
				httpCookie.Value = value2;
				httpCookie.Expires = DateTime.Now.AddYears(1);
				if (!SPFarm.CheckFlag((ServerDebugFlags)114))
				{
					Uri contextUri = SPAlternateUrl.ContextUri;
					if (contextUri != null && string.Equals(Uri.UriSchemeHttps, contextUri.Scheme, StringComparison.OrdinalIgnoreCase))
					{
						httpCookie.Secure = true;
					}
					httpCookie.HttpOnly = true;
				}
				return value;
			}
			HttpCookie httpCookie2 = HttpContext.Current.Request.Cookies[ShowRibbonCookieName];
			if (httpCookie2 != null && httpCookie2.Value == "1")
			{
				return true;
			}
			return false;
		}
	}

	internal SPListItemCollection DataSourceItemCollection { get; set; }

	internal bool InlineEdit
	{
		get
		{
			if (base.AutoMode && (view == null || !view.IsGroupRender))
			{
				XmlNode xmlNode = ListViewXmlDom.SelectSingleNode("ViewStyle");
				if (xmlNode == null || xmlNode.Attributes["ID"] == null || string.IsNullOrEmpty(xmlNode.Attributes["ID"].Value))
				{
					return true;
				}
			}
			return false;
		}
	}

	internal bool CanAsyncRefresh => !hasAdvancedField;

	private bool NoAJAX
	{
		get
		{
			if ((SPList == null || !SPList.HasExternalDataSource || ClientRender) && view != null && !AsyncRefresh)
			{
				if (SPList != null && SPList.BaseTemplate == SPListTemplateType.PictureLibrary)
				{
					return base.Web.UIVersion < 15;
				}
				return false;
			}
			return true;
		}
	}

	internal string CurrentFilterOperationsQString
	{
		get
		{
			string result = string.Empty;
			if (base.FilterOperations.Count > 0 || !string.IsNullOrEmpty(AdditionalQueryString))
			{
				result = FilterOperation.EncodeAsQstring(base.FilterOperations);
				result = ((!string.IsNullOrEmpty(result)) ? (result + "&" + AdditionalQueryString) : AdditionalQueryString);
			}
			return result;
		}
	}

	internal string CurrentMultiFilterQString
	{
		get
		{
			string result = string.Empty;
			if (base.FilterOperations.Count > 0)
			{
				result = FilterOperation.EncodeAsQstring(base.FilterOperations, bMultiOnly: true);
			}
			return result;
		}
	}

	private string ClientRenderContainerId => base.Qualifier;

	private string ClientRenderSchemaDataVar => base.Qualifier + "SchemaData";

	private string ClientRenderListDataVar => base.Qualifier + "ListData";

	internal string TemplateType => Convert.ToInt32(SPList.BaseTemplate, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);

	internal string OfficialFileNames
	{
		get
		{
			OfficialFile.GetOfficialFileNames(base.Web.Site.WebApplication, out var serializedNames);
			return SPHttpUtility.EcmaScriptStringLiteralEncode(serializedNames);
		}
	}

	internal int ViewCounter
	{
		get
		{
			if (!m_viewCounter.HasValue)
			{
				if (AsyncRefresh || (Page != null && Page.IsPostBack))
				{
					if ((Page != null && !Page.IsPostBack) || ViewState["_viewCounter"] == null)
					{
						m_viewCounter = ((_viewCount >= 0) ? _viewCount : _viewCounter);
						ViewState["_viewCounter"] = ((_viewCount >= 0) ? _viewCount : _viewCounter);
						_viewCounter++;
					}
					else
					{
						m_viewCounter = (int)ViewState["_viewCounter"];
					}
				}
				else
				{
					m_viewCounter = ((_viewCount >= 0) ? _viewCount : _viewCounter);
					ViewState["_viewCounter"] = ((_viewCount >= 0) ? _viewCount : _viewCounter);
					_viewCounter++;
				}
			}
			return m_viewCounter.Value;
		}
	}

	internal int RegionalSettingsTimeZoneBias
	{
		get
		{
			SPRegionalSettings sPRegionalSettings = ((SPContext.Current != null) ? SPContext.Current.RegionalSettings : ((base.Web.CurrentUser == null || base.Web.CurrentUser.RegionalSettings == null) ? base.Web.RegionalSettings : base.Web.CurrentUser.RegionalSettings));
			return sPRegionalSettings.TimeZone.Information.Bias;
		}
	}

	private NewWOPIDocumentInfo WOPIInfo
	{
		get
		{
			if (m_WOPIInfo == null)
			{
				m_WOPIInfo = new NewWOPIDocumentInfo(SPList, base.Web, base.RootFolder, m_hasEffectiveList ? m_realWeb : null);
			}
			return m_WOPIInfo;
		}
	}

	internal bool NewWOPIDocumentEnabled => WOPIInfo.NewWOPIDocumentEnabled;

	internal string NewWOPIDocumentUrl => WOPIInfo.NewWOPIDocumentUrl;

	internal WOPIDocumentTypes NewWOPIDocumentTypes => WOPIInfo.NewWOPIDocumentTypes;

	internal bool CanShareLinkForNewDocument
	{
		get
		{
			if (SPList.DoesUserHavePermissions(SPBasePermissions.EditListItems))
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ManagePermissions | SPBasePermissions.EnumeratePermissions))
				{
					return SPList.CanManageSharingLinkForNewDocument(isReadWrite: true, !string.IsNullOrWhiteSpace(base.RootFolder));
				}
			}
			return false;
		}
	}

	internal bool IsMapView => view.JSLink == "mapviewtemplate.js";

	internal string OverrideScope
	{
		get
		{
			return _overrideScope;
		}
		private set
		{
			_overrideScope = value;
		}
	}

	internal string BasePermissionsForContextInfo => SPUtility.BasePermissionsToJson(SPList.EffectiveBasePermissionsForUI, new Tuple<string, SPBasePermissions>("ManageLists", SPBasePermissions.ManageLists), new Tuple<string, SPBasePermissions>("ManagePersonalViews", SPBasePermissions.ManagePersonalViews), new Tuple<string, SPBasePermissions>("OpenItems", SPBasePermissions.OpenItems), new Tuple<string, SPBasePermissions>("UseClientIntegration", SPBasePermissions.UseClientIntegration));

	private string DragUploadInitScript
	{
		get
		{
			string format = "if(typeof g_spPreFetchKeys != 'undefined'){{ g_spPreFetchKeys.push('DragDrop.js'); _spBodyOnLoadFunctionNames.push('WPQRegisterDragDropUpload'); g_spDragDropUpload['{0}'] = new SPDragUploadInfo('{0}','{1}','{2}','{3}','{4}', {5}, {6}, null, null, null, null);}}";
			SPFolder sPFolder;
			if (!SPKillSwitch.IsActivated(DecodedUrlKillSwitch, "8/28/2016", "Use decoded Url"))
			{
				SPResourcePath strUrl = (string.IsNullOrEmpty(base.RootFolder) ? SPList.RootFolderPath : SPResourcePath.FromDecodedUrl(base.RootFolder));
				sPFolder = new SPFolder(SPList.ParentWeb, strUrl, bServerRel: true, Guid.Empty);
			}
			else
			{
				string strUrl2 = (string.IsNullOrEmpty(base.RootFolder) ? SPList.RootFolderUrl : base.RootFolder);
				sPFolder = new SPFolder(SPList.ParentWeb, strUrl2, bServerRel: true);
			}
			string scriptLiteralToEncode = "";
			if (sPFolder != null)
			{
				string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(sPFolder.Path);
				scriptLiteralToEncode = (decodedUrlOrDefault.StartsWith("/", StringComparison.OrdinalIgnoreCase) ? decodedUrlOrDefault : ("/" + decodedUrlOrDefault));
			}
			return string.Format(CultureInfo.InvariantCulture, format, "WebPart" + base.Qualifier, SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.ServerUrl), (string.Compare(base.Web.ServerRelativeUrl, "/", StringComparison.OrdinalIgnoreCase) == 0) ? "" : SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.ServerRelativeUrl), ListName, SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode), "false", "false");
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Personalizable(PersonalizationScope.Shared, false)]
	[WebBrowsable(false)]
	public bool HasClientDataSource
	{
		get
		{
			return _hasClientDataSource;
		}
		set
		{
			_hasClientDataSource = value;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebBrowsable(false)]
	public bool IsFilePickerMode { get; set; }

	private bool IsFilePickerModeEnabled
	{
		get
		{
			if (SPContext.Current == null)
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ListViewFilePickerMode);
			}
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ListViewFilePickerMode);
		}
	}

	public XsltListViewWebPart()
	{
		defaultXSLName = "main.xsl";
		_asyncDataFetch = true;
	}

	internal static XsltListViewWebPart GetDefaultControl()
	{
		if (s_default == null)
		{
			s_default = Activator.CreateInstance(typeof(XsltListViewWebPart)) as XsltListViewWebPart;
		}
		return s_default;
	}

	bool ISupportIndexing.IsSafeForIndexing()
	{
		bool flag = false;
		return SPList != null && !SPList.HasUniqueScopes && SPContext.Current != null && SPContext.Current.ContextPageInfo != null && SPContext.Current.ContextPageInfo.DocScopeId.Equals(SPList.SecurableObjectImpl.ScopeId) && SPList.ReadSecurity == 1;
	}

	[SPConnectionProvider("XlvTableConnectionPointDisplayName", "TableProvider", typeof(XlvProviderConnectionPoint), AllowsMultipleConnections = true)]
	public IWebPartTable ConnectionInterface()
	{
		return this;
	}

	public string GetTimelineViewName()
	{
		if (string.IsNullOrEmpty(_timelineViewName))
		{
			_timelineViewName = TimelineControl.GetTimelineViewName(SPList);
		}
		return _timelineViewName;
	}

	public void SaveTimelineViewName(string value)
	{
		if (GetTimelineViewName() != value)
		{
			TimelineControl.SaveTimelineViewName(SPList, value);
			_timelineViewName = value;
		}
	}

	List<SPEditorPartProperty> IWebPartToolPaneCustomProperties.GetToolPaneCustomProperties(bool excludeSharedProperties)
	{
		CustomWebpartPropertyHelper customWebpartPropertyHelper = new CustomWebpartPropertyHelper(this, customXlvProps, ClientRender);
		return customWebpartPropertyHelper.GetToolPaneCustomProperties(excludeSharedProperties);
	}

	internal void OverrideShouldRenderAsParentHierarchy(bool val)
	{
		_shouldRenderAsParentHierarchy = val;
	}

	private bool DoesViewDoGrouping()
	{
		if (!_viewGrouped.HasValue)
		{
			_viewGrouped = false;
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<Query>" + view.Query + "</Query>"));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.LocalName.Equals("GroupBy", StringComparison.OrdinalIgnoreCase))
				{
					_viewGrouped = true;
					break;
				}
			}
		}
		return _viewGrouped.Value;
	}

	private bool IsClientRenderEnabledForView()
	{
		bool result = false;
		if (!string.IsNullOrEmpty(base.JSLink) || (view != null && !string.IsNullOrEmpty(view.JSLink) && (view.BaseViewID != "0" || view.JSLink != "clienttemplates.js") && string.IsNullOrEmpty(view.StyleID)))
		{
			result = true;
		}
		else if (view != null && string.Equals(view.StyleID, "6"))
		{
			result = true;
		}
		if (view != null && SPList != null && SPList.BaseTemplate == SPListTemplateType.Events && view.RecurrenceRowset)
		{
			result = false;
		}
		return result;
	}

	public void ResetClientRender()
	{
		_bClientRender = null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IWebPartTable.GetTableData(TableCallback callback)
	{
		callback((DataTable != null) ? DataTable.DefaultView : null);
	}

	private bool IsV15SearchRequestForDiscussions()
	{
		if (SPUtility.IsSearchCrawlerRequest(Context.Request) && SPUtility.IsCompatibilityLevel15Up && SPList != null)
		{
			return SPList.BaseTemplate == SPListTemplateType.DiscussionBoard;
		}
		return false;
	}

	internal override void OutputECB(HtmlTextWriter output)
	{
		if (SPList != null && base.Web != null && !ClientRender && !IsV15SearchRequestForDiscussions())
		{
			output.Write(SPCustomActionElement.RenderECBItemsAsHtml(base.Web, SPList));
		}
	}

	public override void CleanUpDataSource()
	{
		_dataSource = null;
		_singleDataSource = null;
	}

	private void FillInFieldsDictionary(XmlNode viewField, SPList list, Dictionary<string, int> fieldsDictionary, Dictionary<string, bool> computerdFieldsDictionary)
	{
		if (viewField == null || viewField.Attributes["Name"] == null)
		{
			return;
		}
		string value = viewField.Attributes["Name"].Value;
		int num = 0;
		SPField fieldByInternalName = list.Fields.GetFieldByInternalName(value, bThrowException: false);
		if (fieldByInternalName == null)
		{
			return;
		}
		if (fieldByInternalName.InternalName == "Created_x0020_Date")
		{
			hasCreateDateField = true;
		}
		if (IsModernUI && !string.IsNullOrEmpty(fieldByInternalName.CustomFormatter))
		{
			base.HasCustomFormatter = true;
		}
		if (!string.IsNullOrEmpty(fieldByInternalName.JSLink))
		{
			fieldJSLinkUrls.Add(fieldByInternalName.JSLink);
		}
		if (fieldByInternalName is SPFieldMultiLineText { RichText: not false } sPFieldMultiLineText)
		{
			hasAdvancedField = true;
			if (Page != null && (AllowGridMode || list.BaseTemplate == SPListTemplateType.DiscussionBoard) && sPFieldMultiLineText.RichTextMode == SPRichTextMode.FullHtml)
			{
				ScriptLink.RegisterOnDemand(Page, "SP.UI.Rte.js", localizable: false);
				ScriptLink.RegisterDemandDependency(this, Page, "spgantt.js", "SP.UI.Rte.js");
				SPRibbon current = SPRibbon.GetCurrent(Page);
				if (current != null)
				{
					if (SPPageStateControl.GetCurrent(Page) == null)
					{
						current.MakeRTETabsAvailable();
					}
					current.CommandUIVisible = true;
				}
				SPUtility.SetRteRenderingFlag();
			}
		}
		if (fieldByInternalName.Type == SPFieldType.Invalid)
		{
			hasAdvancedField = true;
		}
		if (fieldByInternalName.ServerRender)
		{
			ServerRender = true;
		}
		if (fieldByInternalName is SPFieldLookup sPFieldLookup)
		{
			hasAdvancedField = true;
			if (ClientRender)
			{
				sPFieldLookup.IsClientRender = true;
			}
			if (sPFieldLookup != null && sPFieldLookup.HasPrefix && sPFieldLookup.IsDependentLookup)
			{
				sPFieldLookup.RenderAsText = true;
			}
		}
		if (fieldByInternalName.Type == SPFieldType.Computed && (fieldByInternalName.InternalName == "ContentType" || fieldByInternalName.InternalName == "PrincipalCount"))
		{
			if (!fieldsDictionary.ContainsKey(fieldByInternalName.InternalName))
			{
				fieldsDictionary.Add(fieldByInternalName.InternalName, num);
			}
		}
		else if (fieldByInternalName.Type == SPFieldType.DateTime && !fieldByInternalName.HasExternalDataSource && string.Equals(fieldByInternalName.GetFieldAttributeValue("Format", 16), "original", StringComparison.OrdinalIgnoreCase))
		{
			num = 2;
		}
		else if (fieldByInternalName.Type == SPFieldType.Text)
		{
			if (fieldsDictionary.ContainsKey(fieldByInternalName.InternalName) && fieldsDictionary[fieldByInternalName.InternalName] == 0)
			{
				fieldsDictionary.Remove(fieldByInternalName.InternalName);
				fieldsDictionary.Add(fieldByInternalName.InternalName, 1);
			}
			num = 1;
		}
		else if (!SPKillSwitch.IsActivated(UseLookupIDInQueryKillSwitch, "03/12/2018", "UseLookupIDInQuery") && viewField.Attributes["LookupId"] != null && !string.IsNullOrEmpty(viewField.Attributes["LookupId"].Value))
		{
			num = 3;
		}
		if (fieldByInternalName.Type == SPFieldType.Invalid && fieldByInternalName.TypeAsString == "BusinessData")
		{
			fieldsDictionary[fieldByInternalName.RelatedField] = 0;
			ScriptLink.Register(Page, "wssactionmenu.js", localizable: false);
			ScriptLink.Register(Page, "wsshtmlmenus.js", localizable: false);
		}
		FillInFieldsDictionary(fieldsDictionary, computerdFieldsDictionary, fieldByInternalName, num);
	}

	internal bool RegsterFieldJSLink()
	{
		HasJSLink = false;
		HashSet<Guid> hashSet = new HashSet<Guid>();
		bool flag = !SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideExtensionTenantCheckKillSwitch, "05/17/2017", "Enable client side extensions via dev tenant") && ((SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FieldCustomizerInListNext)) || SPClientSideFrameworkFlights.IsTenantDevSite());
		for (int i = 0; i < view.ViewFields.Count; i++)
		{
			string strName = view.ViewFields[i];
			SPField fieldByInternalName = SPList.Fields.GetFieldByInternalName(strName, bThrowException: false);
			if (!SPKillSwitch.IsActivated(c_nullFieldReferenceKillSwitchId, "5/23/2017", "Null reference check for field variable") && fieldByInternalName == null)
			{
				continue;
			}
			if (fieldByInternalName != null && !string.IsNullOrEmpty(fieldByInternalName.JSLink) && fieldByInternalName.JSLink != "clienttemplates.js" && fieldByInternalName.JSLink != "sp.ui.reputation.js" && !fieldByInternalName.IsTaxField)
			{
				HasJSLink = true;
			}
			if (fieldByInternalName is SPBusinessDataField)
			{
				HasBusinessDataField = true;
			}
			else if (fieldByInternalName is SPFieldGeolocation)
			{
				hasGeolocationField = true;
			}
			else if (fieldByInternalName != null && !string.IsNullOrEmpty(fieldByInternalName.TypeAsString) && fieldByInternalName.TypeAsString.Equals("OutcomeChoice", StringComparison.OrdinalIgnoreCase))
			{
				HasTaskOutcomeField = true;
			}
			else if (!SPKillSwitch.IsActivated(new Guid("5CE44F89-565E-4E4A-9B59-EC58876BF557"), "10/26/2016", "check publishing fields for SPlistNext") && fieldByInternalName != null && !string.IsNullOrEmpty(fieldByInternalName.TypeAsString) && Array.IndexOf(c_precludedFieldType, fieldByInternalName.TypeAsString.ToLowerInvariant()) >= 0)
			{
				hasPublishingfield = true;
			}
			if (flag)
			{
				Guid clientSideComponentId = fieldByInternalName.ClientSideComponentId;
				if (clientSideComponentId != Guid.Empty)
				{
					hashSet.Add(clientSideComponentId);
				}
			}
		}
		if (flag)
		{
			FieldClientSideComponentIds = hashSet.ToArray();
		}
		return HasJSLink;
	}

	internal Guid[] GetListClientSideExtensionCustomActions()
	{
		if (SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideExtensionTenantCheckKillSwitch, "05/17/2017", "Enable client side extensions via dev tenant") || ((SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CustomActionsInListNext)) && !SPClientSideFrameworkFlights.IsTenantDevSite()))
		{
			return null;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetListClientSideExtensionCustomActions", TaggingUtilities.ReserveTag(22098016u), TaggingUtilities.ReserveTag(22098017u), TaggingUtilities.ReserveTag(22098018u));
		using (new SPMonitoredScope("XSLTListViewWebPart.GetListClientSideExtensionCustomActions", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
		{
			try
			{
				HashSet<Guid> hashSet = new HashSet<Guid>();
				SPCustomActionElementCollection clientSideExtensionCustomActions = SPList.GetClientSideExtensionCustomActions();
				foreach (SPCustomActionElement item in clientSideExtensionCustomActions)
				{
					Guid clientSideComponentId = item.ClientSideComponentId;
					if (clientSideComponentId != Guid.Empty)
					{
						hashSet.Add(clientSideComponentId);
					}
				}
				sPReliabilityMonitor.Success();
				return hashSet.ToArray();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22098019u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "XSLTListViewWebPart.GetListCustomActions exception: {0}", ex);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22098048u), ex);
				return null;
			}
		}
	}

	public override IDataSource GetDataSource()
	{
		if (_dataSource != null)
		{
			return _dataSource;
		}
		if (!base.DesignMode && SPList != null && SPList.ItemCount == 0 && view != null && view.BaseViewID == "0" && (SPList.BaseTemplate == SPListTemplateType.Announcements || SPList.BaseTemplate == SPListTemplateType.Events || SPList.BaseTemplate == SPListTemplateType.Links))
		{
			return null;
		}
		_dataSource = base.GetDataSource();
		if (_dataSource == null && SPList != null)
		{
			SPDataSource sPDataSource = new SPDataSource(SPList);
			sPDataSource.DataSourceMode = SPDataSourceMode.List;
			sPDataSource.UseServerDataFormat = true;
			SPDataSource sPDataSource2 = (SPDataSource)(_dataSource = sPDataSource);
			if (view != null && view.IncludeRootFolder)
			{
				sPDataSource2.IncludeRootFolder = true;
			}
			if (ListViewXmlDom != null)
			{
				XmlNodeList xmlNodeList = ListViewXmlDom.SelectNodes("Query//GetVar[@Scope='Request']");
				if (xmlNodeList != null)
				{
					foreach (XmlNode item in xmlNodeList)
					{
						string value = item.Attributes["Name"].Value;
						XmlText newChild = ListViewXmlDom.OwnerDocument.CreateTextNode("{" + value + "}");
						XmlNode parentNode = item.ParentNode;
						parentNode.ReplaceChild(newChild, item);
						QueryStringParameter queryStringParameter = new QueryStringParameter();
						queryStringParameter.Name = value;
						queryStringParameter.QueryStringField = value;
						queryStringParameter.DefaultValue = string.Empty;
						QueryStringParameter queryStringParameter2 = queryStringParameter;
						sPDataSource2.SelectParameters.Add(queryStringParameter2);
						if (_queryStringParamers == null)
						{
							_queryStringParamers = new List<QueryStringParameter>();
						}
						_queryStringParamers.Add(queryStringParameter2);
					}
				}
				XmlNode xmlNode2 = null;
				XmlNode xmlNode3 = null;
				XmlNode xmlNode4 = null;
				XmlNode xmlNode5 = null;
				XmlNode xmlNode6 = null;
				XmlNode xmlNode7 = null;
				foreach (XmlNode childNode in ListViewXmlDom.ChildNodes)
				{
					switch (childNode.Name)
					{
					case "Query":
						xmlNode2 = childNode;
						break;
					case "ViewFields":
						xmlNode4 = childNode;
						break;
					case "RowLimit":
						xmlNode5 = childNode;
						break;
					case "Method":
						xmlNode3 = childNode;
						break;
					case "Joins":
						xmlNode6 = childNode;
						break;
					case "ProjectedFields":
						xmlNode7 = childNode;
						break;
					}
				}
				if (xmlNode7 != null)
				{
					sPDataSource2.List.projectFieldsString = xmlNode7.InnerXml;
					if (xmlNode6 != null)
					{
						sPDataSource2.List.joinsString = xmlNode6.InnerXml;
					}
				}
				if (ListViewXmlDom.Attributes["RecurrenceRowset"] != null && ListViewXmlDom.Attributes["RecurrenceRowset"].Value == "TRUE")
				{
					sPDataSource2.RecurrenceRowset = true;
				}
				if (ListViewXmlDom.Attributes["Scope"] != null)
				{
					sPDataSource2.Scope = SPView.ConvertStringToViewScope(ListViewXmlDom.Attributes["Scope"].Value);
					_dataSourceOriginalViewScope = sPDataSource2.Scope;
				}
				sPDataSource2.DataSourceMode = _dataSourceMode;
				if (Page != null && !string.IsNullOrEmpty(SelectParameters))
				{
					string format = "<SharePoint:SPDataSource runat=\"server\"><SelectParameters>{0}</SelectParameters></SharePoint:SPDataSource>";
					format = string.Format(CultureInfo.InvariantCulture, format, new object[1] { SelectParameters });
					format = _assemblyReferences[0] + format;
					Control control;
					using (new AllowUnsafeControlsOverride())
					{
						control = Page.ParseControl(format, ignoreParserFilter: false);
					}
					foreach (Control control2 in control.Controls)
					{
						if (!(control2 is SPDataSource sPDataSource3))
						{
							continue;
						}
						foreach (Parameter selectParameter in sPDataSource3.SelectParameters)
						{
							sPDataSource2.SelectParameters.Add(selectParameter);
						}
						break;
					}
				}
				string text = ((xmlNode5 != null) ? xmlNode5.InnerText : string.Empty);
				if (SPList != null && SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && View != null && View.BaseViewID != null && View.BaseViewID.Equals("51", StringComparison.OrdinalIgnoreCase) && text != null && text.Equals("10", StringComparison.OrdinalIgnoreCase))
				{
					if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharedFoldersView) || !string.IsNullOrWhiteSpace(GetRootFolder()))
					{
						text = "30";
						RealRowLimit = 30u;
					}
				}
				else if (m_hasEffectiveList)
				{
					text = "30";
					RealRowLimit = 30u;
				}
				if (expandForClient)
				{
					if (xmlNode5 != null)
					{
						int num = Convert.ToInt32(text, CultureInfo.InvariantCulture);
						if (num > 5)
						{
							text = "5";
						}
					}
					else
					{
						text = "5";
					}
				}
				if (string.IsNullOrEmpty(text) && SPList != null && SPList.BaseTemplate == SPListTemplateType.Survey && view != null && view.BaseViewID == "3")
				{
					text = "1";
				}
				if (!string.IsNullOrEmpty(text))
				{
					AddDataSourceParameters(sPDataSource2.SelectParameters, "MaximumRows", text);
				}
				if (xmlNode5 != null)
				{
					if (SPList.BaseTemplate == SPListTemplateType.Events && view != null && view.BaseViewID == "0")
					{
						AddDataSourceParameters(sPDataSource2.SelectParameters, "nextpagedata", "0");
					}
					else if (xmlNode5.Attributes["Paged"] != null)
					{
						pageParam = AddDataSourceParameters(sPDataSource2.SelectParameters, "nextpagedata", "0");
						prevPageParam = AddDataSourceParameters(sPDataSource2.SelectParameters, "prevpagedata", "0");
						AddDataSourceParameters(sPDataSource2.SelectParameters, "StartRowIndex", "0");
						rowCountParam = AddDataSourceParameters(sPDataSource2.SelectParameters, DataFormWebPart.DVT_ROWCOUNT, "0");
					}
				}
				if (string.IsNullOrEmpty(base.RootFolder))
				{
					XmlNode xmlNode9 = ListViewXmlDom.SelectSingleNode("RootFolder");
					if (xmlNode9 != null)
					{
						base.RootFolder = xmlNode9.InnerText;
					}
				}
				Parameter parameter2 = AddDataSourceParameters(sPDataSource2.SelectParameters, "RootFolder", base.RootFolder);
				if (SPMeeting.IsMeetingWorkspaceWeb(base.Web))
				{
					_ = SPAlternateUrl.ContextUri.OriginalString;
					base.Web.MeetingInformation.InitInstanceInfo();
					if (SPContext.Current != null && SPContext.Current.ViewContext != null)
					{
						_rootFolder = SPContext.Current.ViewContext.RootFolder;
					}
					string text2 = string.Empty;
					if (Context != null && Context.Request != null)
					{
						string value2 = SPRequestParameterUtility.GetValue<string>(Context.Request, "View", SPRequestParameterSource.QueryStringValues);
						if (value2 != null)
						{
							text2 = value2;
						}
					}
					if (string.IsNullOrEmpty(_rootFolder) || !IsForCurrentView(text2))
					{
						string strViewInstanceID = ((!base.DesignMode && Context.Request != null) ? SPRequestParameterUtility.GetValue<string>(Context.Request, "InstanceID") : null);
						if (base.ParameterValues != null && base.ParameterValues.Collection != null && !string.IsNullOrEmpty(base.ParameterValues.Collection["RootFolder"] as string))
						{
							_rootFolder = base.ParameterValues.Collection["RootFolder"] as string;
						}
						else
						{
							_rootFolder = base.Web.MeetingInformation.GetListViewRootFolder(ListName, null, strViewInstanceID);
						}
						if (!string.IsNullOrEmpty(_rootFolder))
						{
							_rootFolderSetByMeetingInfo = true;
						}
					}
					if (!string.IsNullOrEmpty(_rootFolder))
					{
						parameter2.DefaultValue = _rootFolder;
						if (HttpContext.Current != null)
						{
							HttpContext.Current.Items["mws-rootfolder-" + SPList.ID.ToString("D")] = _rootFolder;
						}
					}
					if (!base.DesignMode && Context.Request != null)
					{
						string[] values = Context.Request.QueryString.GetValues("InstanceID");
						if (values != null && text2 != null && text2 == base.ViewGuid && values.Length == 1 && !string.IsNullOrEmpty(values[0]) && SPUtility.StsCompareStrings(values[0], "ALL"))
						{
							sPDataSource2.GetView().MeetingInstanceId = -1;
						}
					}
				}
				if (xmlNode4 == null && IsModernUI)
				{
					foreach (SPField field in SPList.Fields)
					{
						if (!string.IsNullOrEmpty(field.CustomFormatter))
						{
							base.HasCustomFormatter = true;
							break;
						}
					}
				}
				if (sPDataSource2.DataSourceMode == SPDataSourceMode.CrossList)
				{
					sPDataSource2.SelectCommand = ListViewXmlDom.OuterXml;
				}
				else if (xmlNode2 != null || xmlNode3 != null || xmlNode4 != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<View>");
					if (xmlNode4 != null)
					{
						Dictionary<string, int> dictionary = new Dictionary<string, int>();
						Dictionary<string, bool> computerdFieldsDictionary = new Dictionary<string, bool>();
						if (!SPList.HasExternalDataSource)
						{
							dictionary.Add("ID", 0);
							dictionary.Add("PermMask", 0);
							dictionary.Add("FSObjType", 0);
							if (SPList is SPDocumentLibrary)
							{
								dictionary.Add("HTML_x0020_File_x0020_Type", 0);
								dictionary.Add("UniqueId", 0);
								dictionary.Add("ProgId", 0);
								if (SPList.Fields.GetFieldByInternalName("NoExecute", bThrowException: false) != null)
								{
									dictionary.Add("NoExecute", 0);
								}
							}
							if (ClientRender && SPList.ContentTypesEnabled)
							{
								dictionary.Add("ContentType", 0);
							}
							if (!SPKillSwitch.IsActivated(s_guidAddRequiredFields, "01/15/2018", "Add Required Fields") && IsModernUI)
							{
								dictionary.Add("ContentTypeId", 0);
							}
							if (SPList.BaseTemplate == SPListTemplateType.DiscussionBoard)
							{
								dictionary.Add("FileLeafRef", 0);
								dictionary.Add("DiscussionTitleLookup", 0);
							}
							if (RequireFileRefField)
							{
								dictionary.Add("FileRef", 0);
								if (SPList.EnableModeration)
								{
									dictionary.Add("_ModerationStatus", 0);
								}
								if ((SPList.EnableMinorVersions || SPList.BaseTemplate == SPListTemplateType.WebPageLibrary) && !dictionary.ContainsKey("_UIVersion"))
								{
									dictionary.Add("_UIVersion", 0);
								}
								dictionary.Add("ItemChildCount", 0);
								dictionary.Add("FolderChildCount", 0);
								if (SPList.Fields.GetFieldByInternalName("SMTotalSize", bThrowException: false) != null)
								{
									dictionary.Add("SMTotalSize", 0);
								}
								if (!SPKillSwitch.IsActivated(s_returnFileSizeKillSwitch, "5/11/2017", "Return file size") && SPList.Fields.GetFieldByInternalName("File_x0020_Size", bThrowException: false) != null)
								{
									dictionary.Add("File_x0020_Size", 0);
								}
								if (SPList.Fields.GetFieldByInternalName("MediaServiceFastMetadata", bThrowException: false) != null)
								{
									dictionary.Add("MediaServiceFastMetadata", 0);
								}
							}
						}
						else
						{
							dictionary.Add("BdcIdentity", 0);
						}
						foreach (XmlNode childNode2 in xmlNode4.ChildNodes)
						{
							FillInFieldsDictionary(childNode2, sPDataSource2.List, dictionary, computerdFieldsDictionary);
							if (childNode2.Attributes["Name"].Value == "Title")
							{
								hasTitleField = true;
							}
						}
						if (SPList.BaseTemplate == SPListTemplateType.Posts && !dictionary.ContainsKey("_ModerationStatus"))
						{
							dictionary.Add("_ModerationStatus", 0);
						}
						if (!ecbmode)
						{
							XmlNodeList xmlNodeList2 = ListViewXmlDom.SelectNodes("Query/GroupBy/FieldRef");
							if (xmlNodeList2.Count > 0)
							{
								base.HasGroupBy = true;
								AddNodesToFieldsDictionary(xmlNodeList2, dictionary, computerdFieldsDictionary, handleFieldRef: true);
							}
							AddNodesToFieldsDictionary(ListViewXmlDom.SelectNodes("Query/OrderBy/FieldRef | Query/Where//FieldRef"), dictionary, computerdFieldsDictionary, handleFieldRef: false);
							if (!string.IsNullOrEmpty(base.GroupName) && !dictionary.ContainsKey(base.GroupName))
							{
								dictionary.Add(base.GroupName, 0);
							}
						}
						if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AddToOneDrive))
						{
							if (SPList.Fields.ContainsField("_mpSPSiteId"))
							{
								dictionary.Add("_mpSPSiteId", 0);
							}
							if (SPList.Fields.ContainsField("_mpSPWebId"))
							{
								dictionary.Add("_mpSPWebId", 0);
							}
							if (SPList.Fields.ContainsField("_mpItemUniqueId"))
							{
								dictionary.Add("_mpItemUniqueId", 0);
							}
						}
						if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.NewECBExperience) && SPContext.Current.Web != null && SPContext.Current.Web.Site != null)
						{
							SPFeature sPFeature = SPContext.Current.Web.Site.Features[s_guidDocIdFeatureGuid];
							if (sPFeature != null && SPList.Fields.ContainsField("_dlc_DocIdUrl") && !dictionary.ContainsKey("_dlc_DocIdUrl"))
							{
								dictionary.Add("_dlc_DocIdUrl", 0);
							}
						}
						if (!SPKillSwitch.IsActivated(s_guidAddSizeFieldKillSwitch, "04/15/2018", "Add Required Fields") && SPList is SPDocumentLibrary && IsModernUI && SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && !dictionary.ContainsKey("FileSizeDisplay"))
						{
							dictionary.Add("FileSizeDisplay", 0);
						}
						if (IsModernUI && SPList is SPDocumentLibrary && SPList.Fields.ContainsField("_StubFile") && !dictionary.ContainsKey("_StubFile"))
						{
							dictionary.Add("_StubFile", 0);
						}
						if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.TenantTagPolicyEnabled && SPList is SPDocumentLibrary && SPList.Fields.ContainsField("_ComplianceTag") && !dictionary.ContainsKey("_ComplianceTag"))
						{
							dictionary.Add("_ComplianceTag", 0);
						}
						if (SPList is SPDocumentLibrary && SPList.Fields.ContainsField("ContentVersion") && !dictionary.ContainsKey("ContentVersion"))
						{
							dictionary.Add("ContentVersion", 0);
						}
						if (!SPKillSwitch.IsActivated(s_guidAddVirusStatusField, "8/5/2017", "OneDriveWeb_MediaTA") && SPList is SPDocumentLibrary && SPList.Fields.ContainsField("_VirusStatus") && !dictionary.ContainsKey("_VirusStatus"))
						{
							dictionary.Add("_VirusStatus", 0);
						}
						if (!SPKillSwitch.IsActivated(s_guidAddRequiredFields, "9/15/2017", "Add Required Fields") && AddRequiredFields && SPList != null && !SPList.HasExternalDataSource && SPList.Fields.FieldsSafeArray != null)
						{
							IList<SPContentType> defaultContentTypeOrder = SPList.DefaultContentTypeOrder;
							foreach (SPContentType item2 in defaultContentTypeOrder)
							{
								foreach (SPFieldLink fieldLink in item2.FieldLinks)
								{
									string name = fieldLink.Name;
									if (fieldLink.Required && !(name == "Title") && !(name == "FileLeafRef"))
									{
										SPField fieldById = SPList.Fields.GetFieldById(fieldLink.Id, bThrowException: false);
										if (fieldById != null && !dictionary.ContainsKey(fieldById.InternalName))
										{
											dictionary.Add(fieldById.InternalName, (fieldById is SPFieldLookup) ? 3 : 0);
										}
										else if (fieldById == null)
										{
											ULS.SendTraceTag(25970180u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Failed to get SPField for contentType: {0}. FieldLink: {1}", item2.Name, name);
										}
									}
								}
							}
						}
						if (!expandForClient)
						{
							stringBuilder.Append("<ViewFields>");
							foreach (string key in dictionary.Keys)
							{
								stringBuilder.Append("<FieldRef Name=\"");
								stringBuilder.Append(key);
								if (dictionary[key] == 1)
								{
									if (SPList.BaseTemplate == (SPListTemplateType)550)
									{
										switch (key)
										{
										case "Url":
										case "ParentUrl":
										case "IconUrl":
											stringBuilder.Append("\"/>");
											continue;
										}
									}
									if (SPList.BaseTemplate == SPListTemplateType.Categories && key == "Title")
									{
										hasTitleField = false;
										stringBuilder.Append("\"/>");
									}
									else if (SPList.BaseTemplate == SPListTemplateType.Posts && key == "Title")
									{
										hasTitleField = false;
										stringBuilder.Append("\"/>");
									}
									else
									{
										stringBuilder.Append("\" AutoHyperLink=\"TRUE\"/>");
									}
								}
								else if (dictionary[key] == 2)
								{
									stringBuilder.Append("\" Format=\"original\"/>");
								}
								else if (view != null && view.BaseViewID == "0" && ((SPList.BaseTemplate == SPListTemplateType.Announcements && key == "Body") || (SPList.BaseTemplate == SPListTemplateType.Events && key == "Description")))
								{
									stringBuilder.Append("\" Len=\"250\" MoreText=\"...\"/>");
									SPField fieldByInternalName = SPList.Fields.GetFieldByInternalName(key, bThrowException: false);
									if (fieldByInternalName != null)
									{
										fieldByInternalName.LimitLength = true;
									}
								}
								else if (!SPKillSwitch.IsActivated(UseLookupIDInQueryKillSwitch, "03/12/2018", "UseLookupIDInQuery") && dictionary[key] == 3)
								{
									stringBuilder.Append("\" LookupId=\"True\"/>");
								}
								else
								{
									stringBuilder.Append("\"/>");
								}
							}
							stringBuilder.Append("</ViewFields>");
						}
					}
					ResolveAutoMode();
					if (xmlNode2 != null)
					{
						groupNode = xmlNode2.SelectSingleNode("GroupBy[@Collapse='TRUE']");
						SPWebPartManager webPartManager = base.WebPartManager;
						if (groupNode != null && webPartManager != null)
						{
							for (int i = 0; i < webPartManager.SPWebPartConnections.Count; i++)
							{
								SPWebPartConnection sPWebPartConnection = webPartManager.SPWebPartConnections[i];
								if (sPWebPartConnection.Provider == this)
								{
									XmlAttribute xmlAttribute = groupNode.OwnerDocument.CreateAttribute("Collapse");
									xmlAttribute.Value = "FALSE";
									groupNode.Attributes.SetNamedItem(xmlAttribute);
									groupNode = null;
									break;
								}
							}
						}
						if (groupNode != null)
						{
							if (!SPKillSwitch.IsActivated(s_guidExpandGroupWithRenderOption, "1/12/2017", "ExpandGroupWithRenderOption"))
							{
								ExpandFilteredByGroup();
							}
							if (groupNode.Attributes["GroupLimit"] != null)
							{
								base.GroupLimit = Convert.ToUInt32(groupNode.Attributes["GroupLimit"].Value, CultureInfo.InvariantCulture);
							}
							if ((SPList == null || !SPList.HasExternalDataSource) && groupNode.Attributes["GroupLimit"] != null && (view == null || !view.IsGroupRender))
							{
								RealRowLimit = Convert.ToUInt32(groupNode.Attributes["GroupLimit"].Value, CultureInfo.InvariantCulture);
							}
							if (view != null && !expandForClient && !NoAJAX && !base.AutoMode)
							{
								if (view.IsGroupRender)
								{
									string value3 = SPRequestParameterUtility.GetValue<string>(Context.Request, "groupString");
									if (!string.IsNullOrEmpty(value3))
									{
										string originalString = SPAlternateUrl.ContextUri.OriginalString;
										base.Web.Request.SetVar(originalString, "GroupString", value3);
										base.Web.Request.SetVar(originalString, "ClientCallback", BaseXsltListWebPart.XslOneString);
									}
								}
							}
							else
							{
								string originalString2 = SPAlternateUrl.ContextUri.OriginalString;
								base.Web.Request.SetVar(originalString2, "IsGroupRender", BaseXsltListWebPart.XslOneString);
							}
						}
						stringBuilder.Append(xmlNode2.OuterXml);
						if (view != null && view.IsGroupRender)
						{
							if (groupNode != null)
							{
								xmlNode2.RemoveChild(groupNode);
							}
							XmlNode xmlNode11 = ListViewXmlDom.SelectSingleNode("Aggregations");
							if (xmlNode11 != null)
							{
								ListViewXmlDom.RemoveChild(xmlNode11);
							}
						}
					}
					if (xmlNode3 != null)
					{
						stringBuilder.Append(xmlNode3.OuterXml);
					}
					if (xmlNode7 != null)
					{
						stringBuilder.Append(xmlNode7.OuterXml);
					}
					if (xmlNode6 != null)
					{
						stringBuilder.Append(xmlNode6.OuterXml);
					}
					stringBuilder.Append("</View>");
					sPDataSource2.SelectCommand = stringBuilder.ToString();
				}
			}
		}
		return _dataSource;
	}

	private void ExpandFilteredByGroup()
	{
		if (groupNode == null)
		{
			return;
		}
		ResolveQueryStringsToParameterValues();
		if (base.FilterOperations.Count == 0)
		{
			return;
		}
		string text = string.Empty;
		string text2 = string.Empty;
		XmlNode firstChild = groupNode.FirstChild;
		if (firstChild != null && firstChild.Attributes["Name"] != null)
		{
			text = firstChild.Attributes["Name"].Value;
		}
		firstChild = firstChild.NextSibling;
		if (firstChild != null && firstChild.Attributes["Name"] != null)
		{
			text2 = firstChild.Attributes["Name"].Value;
		}
		bool flag = false;
		bool flag2 = false;
		foreach (string key in base.FilterOperations.Keys)
		{
			if (key == text)
			{
				flag = true;
			}
			else if (key == text2)
			{
				flag2 = true;
			}
		}
		if ((flag && string.IsNullOrEmpty(text2)) || (flag && flag2))
		{
			XmlAttribute xmlAttribute = groupNode.Attributes["Collapse"];
			xmlAttribute.Value = "FALSE";
		}
	}

	internal void RegisterWebPartForLogging()
	{
		if (PageImpressionManager.IsLoggingEnabled())
		{
			PageImpressionManager current = PageImpressionManager.GetCurrent(Page);
			RegisterWebPartForLogging(current);
		}
	}

	internal void RegisterWebPartForLogging(PageImpressionManager piMgr)
	{
		if (piMgr != null)
		{
			_loggingWebPart = piMgr.AddWebPart(this);
		}
	}

	internal PageImpressionList AddPageImpressionList()
	{
		if (_loggingWebPart != null)
		{
			PageImpressionList pageImpressionList = _loggingWebPart.AddList(SPList.ID, trackReferenceToClickInfoMap: false);
			if (pageImpressionList != null)
			{
				pageImpressionList.ListType = Enum.GetName(typeof(SPListTemplateType), SPList.BaseTemplate);
				if (!string.IsNullOrEmpty(base.ParameterValues.GetAt("dvt_sortfield")))
				{
					pageImpressionList.SortField = base.ParameterValues.GetAt("dvt_sortfield");
				}
				if (!string.IsNullOrEmpty(base.ParameterValues.GetAt("dvt_sortdir")))
				{
					pageImpressionList.SortDirection = base.ParameterValues.GetAt("dvt_sortdir");
				}
				if (!string.IsNullOrEmpty(_firstRow))
				{
					pageImpressionList.FirstItemIndex = int.Parse(_firstRow, NumberFormatInfo.InvariantInfo) - 1;
				}
				else
				{
					pageImpressionList.FirstItemIndex = _pageFirstRow;
				}
				if (view != null)
				{
					pageImpressionList.ViewId = view.ID;
				}
			}
			return pageImpressionList;
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		Dictionary<string, object> dictionary = null;
		if (View != null && SPList != null)
		{
			dictionary = new Dictionary<string, object>();
			dictionary.Add("ListID", SPList.ID);
			dictionary.Add("ViewID", View.ID);
			dictionary.Add("DefaultView", View.DefaultView);
			dictionary.Add("PersonalView", View.PersonalView);
			dictionary.Add("Flags", View.Flags);
			dictionary.Add("JSLink", View.JSLink);
			dictionary.Add("ListBaseTemplate", TemplateType);
		}
		if (TemplateType == "100")
		{
			SPReliabilityMonitorBase.WriteUsageTag(19776588u, "CustomList ListView rendered", null, default(Guid), dictionary);
		}
		else if (TemplateType == "101")
		{
			SPReliabilityMonitorBase.WriteUsageTag(19776589u, "DocumentLibrary ListView rendered", null, default(Guid), dictionary);
		}
		else
		{
			SPReliabilityMonitorBase.WriteUsageTag(8258703u, "ListView rendered", null, default(Guid), dictionary);
		}
		if (IsSingleListView)
		{
			SingleListViewRender(output);
			return;
		}
		if (IsODNextListView)
		{
			ODNextListViewRender(output);
			return;
		}
		if (!ShouldShowRibbon && ToolbarControl.RenderContext.CurrentPageComponent is SPListViewWebPartPageComponent sPListViewWebPartPageComponent)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			HtmlTextWriter output2 = new HtmlTextWriter(stringWriter);
			sPListViewWebPartPageComponent.RenderToolbarData(output2, sPListViewWebPartPageComponent.FunctionName, bHasRibbon: false, this);
			ScriptManager.RegisterStartupScript(Page, typeof(SPToolbarRibbonAdapter), sPListViewWebPartPageComponent.FunctionName, stringWriter.ToString(), addScriptTags: true);
		}
		if (SPList != null && SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && View != null && View.BaseViewID != null && View.BaseViewID.Equals("55", StringComparison.OrdinalIgnoreCase) && Hidden)
		{
			SPReliabilityMonitorBase.WriteStartTag(5269200u, "Skip rendering of hidden Shared Folders XSLTListView webpart");
			return;
		}
		if (SPList != null)
		{
			if (base.WebPartException == null)
			{
				if (ClientRender)
				{
					if (View != null && View.ViewSupportsTimeline && ShowTimelineIfAvailable)
					{
						SPList.FetchPropertyBagForListView = true;
					}
					string key = base.StorageKey.ToString("D").ToLowerInvariant().Trim('{', '}');
					StringWriter stringWriter2 = new StringWriter(CultureInfo.InvariantCulture);
					HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter2);
					htmlTextWriter.Write("var ");
					htmlTextWriter.Write(ClientRenderListDataVar);
					htmlTextWriter.Write(" = ");
					if (!SPList.HasExternalDataSource || (SPList.HasExternalDataSource && Page != null && Page.IsCallback))
					{
						SPList.RenderListData(this, view, htmlTextWriter);
					}
					else
					{
						htmlTextWriter.Write("{ \"Row\" : [] }");
					}
					htmlTextWriter.Write(";");
					if (base.Arc != null)
					{
						htmlTextWriter.Write("var ");
						htmlTextWriter.Write(ClientRenderSchemaDataVar);
						htmlTextWriter.Write(" = ");
						SPList.RenderListSchema(this, view, htmlTextWriter);
						htmlTextWriter.Write(";");
					}
					SPPageContentManager.RegisterStartupScript(Page, typeof(XsltListViewWebPart), key, stringWriter2.ToString());
				}
				if (base.Web != null && base.Web.UIVersion >= 15 && view != null && AllowGridMode)
				{
					SPPageContentManager.RegisterStartupScript(Page, Page.GetType(), ClientID + "_JsGridInitScript", InitScript);
					if (InGridMode)
					{
						SPPageContentManager.RegisterStartupScript(Page, Page.GetType(), ClientID + "_JsGridStartUpScript", StartupScript);
					}
				}
			}
			base.RenderChildren(output);
			OutputECB(output);
			if (SPList.BaseTemplate == SPListTemplateType.DiscussionBoard && View != null && View.BaseViewID == "2")
			{
				string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "RootFolder");
				if (!string.IsNullOrEmpty(value))
				{
					string text = (text = SPUrlUtility.CombineUrl(base.Web.Site.ServerUrl, value));
					try
					{
						SPAnalyticsUsageEntry.LogAnalyticsEvent(1, text, base.Web.Site);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(2363423u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Failed to log Discussion List Flat View visit to: {0}. Exception: {1}", text, ex);
					}
				}
			}
		}
		else
		{
			output.Write(SPResource.GetString(CultureInfo.InvariantCulture, "RequestAccessMessage1"));
		}
		if (curWeb != null)
		{
			curWeb.Close();
		}
	}

	private void AddNodesToFieldsDictionary(XmlNodeList fieldRefs, Dictionary<string, int> fieldsDictionary, Dictionary<string, bool> computerdFieldsDictionary, bool handleFieldRef)
	{
		if (fieldRefs == null || fieldRefs.Count <= 0)
		{
			return;
		}
		string text = null;
		foreach (XmlNode fieldRef in fieldRefs)
		{
			if (handleFieldRef)
			{
				text = fieldRef.Attributes["Name"].Value;
				if (text == "Title")
				{
					hasTitleField = true;
				}
				FillInFieldsDictionary(fieldRef, SPList, fieldsDictionary, computerdFieldsDictionary);
			}
			else if (fieldRef != null && fieldRef.Attributes["Name"] != null)
			{
				text = fieldRef.Attributes["Name"].Value;
				if (!fieldsDictionary.ContainsKey(text))
				{
					fieldsDictionary.Add(text, 0);
				}
			}
		}
	}

	internal void AddInFieldSchema(XmlNodeList fieldRefNodes, SPList list)
	{
		bool flag = false;
		XmlNode xmlNode = null;
		bool flag2 = false;
		bool flag3 = false;
		foreach (XmlNode fieldRefNode in fieldRefNodes)
		{
			string value = fieldRefNode.Attributes["Name"].Value;
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName(value, bThrowException: false);
			if (fieldByInternalName == null)
			{
				continue;
			}
			fieldByInternalName.IsXLVWPGroupRendering = GroupCollapse && view != null && !view.IsGroupRender;
			fieldByInternalName.AnnotateField(fieldRefNode);
			if (fieldByInternalName is SPFieldUser sPFieldUser)
			{
				if (sPFieldUser.DefaultRender)
				{
					SPField.AddAttributeNode(fieldRefNode, "ImnHeader", "TRUE");
				}
				if (ClientRender)
				{
					if (viewUserField == null)
					{
						viewUserField = sPFieldUser;
					}
					if (sPFieldUser.DefaultRender)
					{
						SPField.AddAttributeNode(fieldRefNode, "DefaultRender", BaseXsltListWebPart.XslOneString);
					}
					if (sPFieldUser.PictureOnly)
					{
						SPField.AddAttributeNode(fieldRefNode, "ImnHeader", "TRUE");
						SPField.AddAttributeNode(fieldRefNode, "PictureOnly", BaseXsltListWebPart.XslOneString);
					}
					if (sPFieldUser.WithPicture)
					{
						SPField.AddAttributeNode(fieldRefNode, "WithPicture", BaseXsltListWebPart.XslOneString);
					}
					if (sPFieldUser.WithPictureDetail)
					{
						SPField.AddAttributeNode(fieldRefNode, "ImnHeader", "TRUE");
						SPField.AddAttributeNode(fieldRefNode, "WithPictureDetail", BaseXsltListWebPart.XslOneString);
						if (SPUtility.IsCompatibilityLevel15Up)
						{
							sPFieldUser.PictureSize = SPFieldUser.UserPictureSize.Size_36px;
						}
					}
					if (sPFieldUser.HasUserLink)
					{
						SPField.AddAttributeNode(fieldRefNode, "HasUserLink", BaseXsltListWebPart.XslOneString);
					}
					if (sPFieldUser.AllowMultipleValues)
					{
						SPField.AddAttributeNode(fieldRefNode, "AllowMultipleValues", BaseXsltListWebPart.XslOneString);
					}
					if (sPFieldUser.CustomDetail != null)
					{
						SPField.AddAttributeNode(fieldRefNode, "CustomDetail", sPFieldUser.CustomDetail);
					}
					if (sPFieldUser.RenderCallback != null)
					{
						SPField.AddAttributeNode(fieldRefNode, "RenderCallback", sPFieldUser.RenderCallback);
					}
					if (sPFieldUser.PictureSize != SPFieldUser.UserPictureSize.None)
					{
						SPField.AddAttributeNode(fieldRefNode, "PictureSize", sPFieldUser.PictureSize.ToString());
					}
				}
			}
			if (fieldByInternalName is SPFieldCalculated)
			{
				string fieldAttributeValue = fieldByInternalName.GetFieldAttributeValue("ResultType", 25);
				if (!SPKillSwitch.IsActivated(s_gEncodeCalculatedField, "3/25/2017", "EncodeCalculatedField") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EncodeCalculateField) && !list.ParentWeb.Site.WebApplication.AllowCustomMarkupInCalculatedField && list.ParentWeb.Site.WebApplication.CustomMarkupInCalculatedFieldDisabled && (fieldAttributeValue == "Number" || fieldAttributeValue == "Currency"))
				{
					SPField.AddAttributeNode(fieldRefNode, "Type", "Text");
				}
				else
				{
					SPField.AddAttributeNode(fieldRefNode, "Type", fieldAttributeValue);
				}
				SPField.AddAttributeNode(fieldRefNode, "ResultType", fieldAttributeValue);
			}
			else
			{
				SPField.AddAttributeNode(fieldRefNode, "Type", fieldByInternalName.TypeAsKnownString);
			}
			if (fieldByInternalName is SPFieldLookup && fieldByInternalName.IsDateTimeField)
			{
				SPField.AddAttributeNode(fieldRefNode, "ResultType", "DateTime");
			}
			if (fieldByInternalName is SPFieldGeolocation)
			{
				string bingMapsKey = SPFieldGeolocation.GetBingMapsKey(list.ParentWeb);
				SPField.AddAttributeNode(fieldRefNode, "BingMapsKey", bingMapsKey);
				if (SPFieldGeolocation.IsBingMapBlockedInCurrentRegion())
				{
					SPField.AddAttributeNode(fieldRefNode, "IsBingMapBlockedInCurrentRegion", "TRUE");
				}
				else
				{
					SPField.AddAttributeNode(fieldRefNode, "IsBingMapBlockedInCurrentRegion", "FALSE");
				}
			}
			if (list.BaseTemplate == SPListTemplateType.DiscussionBoard && fieldByInternalName.Type == SPFieldType.Computed && (value == "Threading" || value == "BodyAndMore"))
			{
				SPField fieldByInternalName2 = list.Fields.GetFieldByInternalName("Body", bThrowException: false);
				if (fieldByInternalName2 is SPFieldMultiLineText { RichText: not false })
				{
					SPField.AddAttributeNode(fieldRefNode, "RichText", "TRUE");
				}
			}
			if (expandForClient && !list.HasExternalDataSource)
			{
				SPFieldType type = fieldByInternalName.Type;
				if (fieldByInternalName.Hidden || fieldByInternalName.ShowInViewForms == false || (type == SPFieldType.Computed && !fieldByInternalName.Sortable) || (type == SPFieldType.Lookup && fieldByInternalName is SPFieldLookup && (fieldByInternalName as SPFieldLookup).CountRelated) || (!list.EnableAttachments && SPFieldType.Attachments == type) || (fieldByInternalName is SPFieldLookup && (fieldByInternalName as SPFieldLookup).AllowMultipleValues) || fieldByInternalName is SPFieldCalculated || fieldByInternalName is SPFieldMultiLineText || fieldByInternalName is SPFieldMultiColumn || type == SPFieldType.MultiChoice || type == SPFieldType.GridChoice)
				{
					SPField.AddAttributeNode(fieldRefNode, "NoAggregate", "TRUE");
				}
			}
			if (fieldByInternalName.Type == SPFieldType.Text && !list.HasExternalDataSource && !fieldByInternalName.ReadOnlyField && !fieldByInternalName.Hidden && ((list.BaseTemplate != SPListTemplateType.Posts && list.BaseTemplate != SPListTemplateType.Categories) || !(value == "Title")))
			{
				SPField.AddAttributeNode(fieldRefNode, "AutoHyperLink", "TRUE");
			}
			if (!fieldByInternalName.Filterable || DisableColumnFiltering || DisabledColumnFilters.ContainsKey(fieldByInternalName.Id))
			{
				SPField.AddAttributeNode(fieldRefNode, filterable, "FALSE");
				if (DisabledColumnFilters.ContainsKey(fieldByInternalName.Id))
				{
					SPField.AddAttributeNode(fieldRefNode, "FilterDisableMessage", DisabledColumnFilters[fieldByInternalName.Id]);
				}
			}
			if (fieldByInternalName.IsTaxField)
			{
				disableSaveAsNewViewButton = true;
			}
			if (fieldRefNode.Attributes["CalloutMenu"] != null && string.Compare(fieldRefNode.Attributes["CalloutMenu"].Value, "TRUE", StringComparison.OrdinalIgnoreCase) == 0)
			{
				bCalloutMenuSet = true;
			}
			if ((ClientRender || renderForRenderListData) && fieldByInternalName.Type == SPFieldType.Invalid && string.IsNullOrEmpty(fieldByInternalName.JSLink) && !(fieldByInternalName is SPBusinessDataField))
			{
				SPField.AddAttributeNode(fieldRefNode, "XSLRender", BaseXsltListWebPart.XslOneString);
				flag3 = true;
			}
			if (fieldByInternalName.ListItemMenu)
			{
				SPField.AddAttributeNode(fieldRefNode, ClientRender ? "listItemMenu" : "ListItemMenu", "TRUE");
				flag = true;
				if (ListAutomaticallyGetsCallout && (Context == null || Context.Request == null || !SPRequestParameterUtility.QueryStringEquals(Context.Request, "CalloutMenu", "false", StringComparison.OrdinalIgnoreCase)))
				{
					SPField.AddAttributeNode(fieldRefNode, "CalloutMenu", "TRUE");
					bCalloutMenuSet = true;
				}
				else if (Context != null && Context.Request != null && SPRequestParameterUtility.QueryStringEquals(Context.Request, "CalloutMenu", "true", StringComparison.OrdinalIgnoreCase))
				{
					SPField.AddAttributeNode(fieldRefNode, "CalloutMenu", "TRUE");
					bCalloutMenuSet = true;
				}
			}
			if (fieldByInternalName.LinkToItem)
			{
				SPField.AddAttributeNode(fieldRefNode, (ClientRender && !flag3) ? "linkToItem" : "LinkToItem", "TRUE");
			}
			if (fieldByInternalName.CalloutMenu)
			{
				SPField.AddAttributeNode(fieldRefNode, "CalloutMenu", "TRUE");
				bCalloutMenuSet = true;
			}
			if (xmlNode == null)
			{
				xmlNode = fieldRefNode;
				flag2 = flag3;
			}
			AddInFieldSchemaForIPE(list, fieldRefNode, fieldByInternalName);
			SPField.AddAttributeNode(fieldRefNode, "ClientSideComponentId", fieldByInternalName.ClientSideComponentId.ToString());
			SPField.AddAttributeNode(fieldRefNode, "ClientSideComponentProperties", fieldByInternalName.ClientSideComponentProperties);
			if (!SPKillSwitch.IsActivated(s_gPinnedToFiltersPaneAttrKillswitch, "01/19/2017", "PinnedToFiltersPaneAttrKillswitch"))
			{
				SPField.AddAttributeNode(fieldRefNode, "PinnedToFiltersPane", fieldByInternalName.PinnedToFiltersPane ? "TRUE" : "FALSE");
			}
			if (!SPKillSwitch.IsActivated(s_gShowInFiltersPaneKillswitch, "03/30/2017", "ShowInFiltersPaneKillswitch"))
			{
				SPField.AddAttributeNode(fieldRefNode, "ShowInFiltersPane", fieldByInternalName.ShowInFiltersPane.ToString());
			}
			string customFormatter = fieldByInternalName.CustomFormatter;
			if (string.IsNullOrEmpty(customFormatter) && (fieldByInternalName.InternalName == "LinkTitle" || fieldByInternalName.InternalName == "LinkTitleNoMenu"))
			{
				SPField fieldByInternalName3 = list.Fields.GetFieldByInternalName("Title", bThrowException: false);
				if (fieldByInternalName3 != null)
				{
					customFormatter = fieldByInternalName3.CustomFormatter;
				}
			}
			SPField.AddAttributeNode(fieldRefNode, "CustomFormatter", customFormatter);
		}
		if (list.HasExternalDataSource && !flag && xmlNode != null)
		{
			SPField.AddAttributeNode(xmlNode, ClientRender ? "listItemMenu" : "ListItemMenu", "TRUE");
			SPField.AddAttributeNode(xmlNode, (ClientRender && !flag2) ? "linkToItem" : "LinkToItem", "TRUE");
		}
	}

	private void AddInFieldSchemaForIPE(SPList list, XmlNode fieldRefNode, SPField field)
	{
		SPField field2 = field;
		if ((field.ListItemMenu || field.CalloutMenu || field.Type == SPFieldType.Computed) && !string.IsNullOrEmpty(field.DisplayNameSrcField))
		{
			field2 = list.Fields.GetFieldByInternalName(field.DisplayNameSrcField, bThrowException: false);
		}
		if (fieldRefNode.Attributes["AllowGridEditing"] == null)
		{
			SPField.AddAttributeNode(fieldRefNode, "AllowGridEditing", SPGridSerializerGenerator.IsReadOnlyField(field2) ? "FALSE" : "TRUE");
		}
	}

	internal void PreProcessCachedXSL(string mainXslFolderPath, XmlDocument xmlDocument, XmlNamespaceManager mgr, string prefix, int compatibilityLevel)
	{
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(mainXslFolderPath);
				string searchPattern = prefix + "*.xsl";
				string b = prefix + ".xsl";
				FileInfo[] files = directoryInfo.GetFiles(searchPattern);
				XmlNode xmlNode = null;
				XmlNode xmlNode2 = null;
				XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/xsl:stylesheet/xsl:import | /xsl:stylesheet/xsl:include", mgr);
				if (xmlNodeList != null && xmlNodeList.Count > 0)
				{
					xmlNode = xmlNodeList[xmlNodeList.Count - 1];
					xmlNode2 = xmlNode.ParentNode;
				}
				else
				{
					xmlNode2 = xmlDocument.SelectSingleNode("/xsl:stylesheet", mgr);
				}
				FileInfo[] array = files;
				foreach (FileInfo fileInfo in array)
				{
					if (!string.Equals(fileInfo.Name, b, StringComparison.OrdinalIgnoreCase))
					{
						XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "xsl", "include", "http://www.w3.org/1999/XSL/Transform");
						XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("href");
						xmlAttribute.Value = "/" + SPUtility.GetLayoutsFolder(compatibilityLevel) + "/xsl/" + fileInfo.Name;
						xmlNode3.Attributes.SetNamedItem(xmlAttribute);
						xmlNode2.InsertAfter(xmlNode3, xmlNode);
					}
				}
			}
		}
		catch
		{
			throw;
		}
	}

	internal static string GetFilteredViewXml(SPList list, SPView view, string strViewXml)
	{
		XsltListViewWebPart xsltListViewWebPart = new XsltListViewWebPart();
		xsltListViewWebPart.view = view;
		xsltListViewWebPart.StorageKeyInternal = view.ID;
		xsltListViewWebPart.ListName = list.InternalName;
		xsltListViewWebPart.SPList = list;
		xsltListViewWebPart.XmlDefinition = strViewXml;
		IDataSource dataSource = xsltListViewWebPart.GetDataSource();
		if (!(dataSource is SPDataSource sPDataSource))
		{
			return strViewXml;
		}
		xsltListViewWebPart.ecbmode = false;
		xsltListViewWebPart.PrepareTransform();
		return sPDataSource.SelectCommand;
	}

	private void InitializeForGridView()
	{
		if (viewSchemaXML != null)
		{
			return;
		}
		if (ViewState["RootFolder"] != null)
		{
			rootFolder = (string)ViewState["RootFolder"];
		}
		else
		{
			string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "RootFolder", SPRequestParameterSource.QueryStringValues);
			if (value != null)
			{
				rootFolder = value;
			}
		}
		if (view != null)
		{
			viewSchemaXML = view.SchemaXml;
			viewType = ViewType.Grid;
			SPContext context = SPContext.GetContext(Context, view.ID, SPList.ID, base.Web);
			context.ViewContext.ViewType = viewType;
			context.ViewContext.RedirectIfNecessary();
		}
	}

	private string GetListItemsAsXml()
	{
		SPList sPList = SPList;
		if (sPList == null || view == null)
		{
			return null;
		}
		SPQuery sPQuery = new SPQuery();
		StringReader input = new StringReader(viewSchemaXML);
		XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		StringBuilder stringBuilder = new StringBuilder();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		sPQuery.Query = view.Query;
		sPQuery.Joins = view.Joins;
		sPQuery.ProjectedFields = view.ProjectedFields;
		while (xmlTextReader.Read())
		{
			if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.IsStartElement() && xmlTextReader.Name == "View" && xmlTextReader.HasAttributes)
			{
				while (xmlTextReader.MoveToNextAttribute())
				{
					xmlTextWriter.WriteAttributeString(xmlTextReader.Name, xmlTextReader.Value);
				}
			}
		}
		sPQuery.IncludeMandatoryColumns = true;
		SPViewFieldCollection viewFields = view.ViewFields;
		if (!viewFields.Exists("ContentTypeId"))
		{
			viewFields.Add("ContentTypeId");
		}
		sPQuery.ViewFields = view.ViewFields.SchemaXml;
		sPQuery.ViewAttributes = stringBuilder.ToString();
		if (sPList != null)
		{
			SPFolder sPFolder = null;
			if (rootFolder != null && rootFolder.Length != 0)
			{
				sPFolder = base.Web.GetFolder(SPResourcePath.FromDecodedUrlUnsafe(rootFolder));
				if (sPFolder != null && !sPList.SubsumedByListRootFolder(rootFolder))
				{
					sPFolder = null;
					rootFolder = null;
				}
			}
			sPQuery.Folder = sPFolder;
		}
		if (view == null || view.Paged)
		{
			sPQuery.RowLimit = 100u;
		}
		else
		{
			sPQuery.RowLimit = view.RowLimit;
		}
		xmlTextReader?.Close();
		return sPList.GetItems(sPQuery).Xml;
	}

	private void EnsureGridInitGenerator()
	{
		if (_gridInitGenerator == null)
		{
			EnsureView();
			_gridInitGenerator = new SPGridInitGenerator(SPList, view, base.Web, bSharePointGrid: true)
			{
				HierarchyFields = (ShouldRenderAsParentHierarchy ? _hierarchyFields : null)
			};
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (IsSingleListView || IsODNextListView)
		{
			return;
		}
		EnsureView();
		if (ClientRender && SPList.HasExternalDataSource && Page != null && !Page.IsCallback)
		{
			InitialAsyncDataFetch = false;
			_asyncDelayed = true;
		}
		if (AllowGridMode)
		{
			EnsureGridInitGenerator();
			Controls.Add(_gridInitGenerator.Control);
		}
		if (SPUtility.ContextCompatibilityLevel == 14 && InGridMode)
		{
			SPContext context = SPContext.GetContext(Context, view.ID, SPList.ID, base.Web);
			if (Page != null && Page.Request != null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "RootFolder", SPRequestParameterSource.QueryStringValues);
				if (value != null)
				{
					rootFolder = value;
				}
			}
			context.ViewContext.ViewType = ViewType.Grid;
			if (ToolbarControl != null)
			{
				Controls.Add(ToolbarControl);
			}
			InitializeForGridView();
			string valueToEncode = "<p class=\"ms-descriptiontext\">" + string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ErrorMsgInsideObjectTag")), new object[1] { "<a onclick=\"javascript:GCNavigateToNonGridPage(); javascript:return false;\" href=\"?ShowInGrid=False\" target=_self>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ErrorMsgInsideObjectTagLink")) + "</a>" }) + "</p>";
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(SPHttpUtility.NoEncode(ListViewWebPart.layoutTop));
			string text = "STSListControl" + base.Qualifier;
			stringBuilder.Append("<object id=\"");
			stringBuilder.Append(SPHttpUtility.NoEncode(text));
			stringBuilder.Append("\" name=\"");
			stringBuilder.Append(SPHttpUtility.NoEncode(text));
			stringBuilder.Append("\" classid=CLSID:");
			stringBuilder.Append(SPHttpUtility.NoEncode(Utility.ConfigSettings.DatasheetControlGuid));
			stringBuilder.Append(" class=\"ms-dlgDisable\"");
			if (base.Height.Length != 0)
			{
				stringBuilder.Append(" style=\"HEIGHT: " + SPHttpUtility.HtmlEncode(base.Height) + "\"");
			}
			stringBuilder.Append(" width=\"99%\" tabindex=\"1\">");
			stringBuilder.Append("<param name=\"ListName\" value=\"");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(ListName));
			stringBuilder.Append("\">");
			if (!string.IsNullOrEmpty(rootFolder))
			{
				stringBuilder.Append("<param name=\"RootFolder\" value=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(rootFolder));
				stringBuilder.Append("\">");
			}
			stringBuilder.Append("<param name=\"ViewGuid\" value=\"");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(base.ViewGuid));
			stringBuilder.Append("\">");
			stringBuilder.Append("<param name=\"ListWeb\" value=\"");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(base.Web.Url));
			stringBuilder.Append("/_vti_bin");
			stringBuilder.Append("\">");
			stringBuilder.Append("<param name=\"ListData\" value=\"");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(GetListItemsAsXml()));
			stringBuilder.Append("\">");
			stringBuilder.Append("<param name=\"ViewSchema\" value=\"");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(viewSchemaXML));
			stringBuilder.Append("\">");
			stringBuilder.Append("<param name=\"ListSchema\" value=\"");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(SPList.SchemaXmlInCurrentUICulture));
			stringBuilder.Append("\">");
			stringBuilder.Append("<param name=\"ControlName\" value=\"");
			stringBuilder.Append(SPHttpUtility.NoEncode(text));
			stringBuilder.Append("\">");
			stringBuilder.Append(SPHttpUtility.NoEncode(valueToEncode));
			stringBuilder.Append("</OBJECT>");
			stringBuilder2.Append("<script>\nRenderActiveX(\"");
			stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(stringBuilder.ToString()));
			stringBuilder2.Append("\");\n</script>\n");
			stringBuilder2.Append(SPHttpUtility.NoEncode(ListViewWebPart.layoutBottom));
			StringBuilder stringBuilder3 = new StringBuilder(ListViewWebPart.toolbarMethods);
			stringBuilder3.Append(ListViewWebPart.resizeMethods);
			stringBuilder3.Replace("|1", text);
			stringBuilder3.Replace("|2", base.Web.Url);
			stringBuilder3.Replace("_WPQ_", base.Qualifier);
			if (Page != null && !SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(BaseXsltListWebPart), "toolbarHtml"))
			{
				SPPageContentManager.RegisterClientScriptBlock(Page, typeof(BaseXsltListWebPart), "toolbarHtml", stringBuilder3.ToString());
			}
			if (Page != null && !SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(BaseXsltListWebPart), ListViewWebPart.gridSentinelKey))
			{
				SPPageContentManager.RegisterClientScriptBlock(Page, typeof(BaseXsltListWebPart), ListViewWebPart.gridSentinelKey, ListViewWebPart.gridSentinelScript);
			}
			if (!UseSchemaXmlToolbar)
			{
				if (base.PageComponent != null)
				{
					ToolbarControl.RenderContext.CurrentPageComponent = base.PageComponent;
				}
				Controls.Add(ToolbarControl);
			}
			Literal literal = new Literal();
			literal.Text = stringBuilder2.ToString();
			AddParsedSubObject(literal);
		}
		else
		{
			AddProjectSiteHeader(SPList, Controls);
			if (View != null && View.ViewSupportsTimeline && ShowTimelineIfAvailable)
			{
				TimelineControl timelineControl = new TimelineControl();
				timelineControl.MinHeight = 110;
				int initialHeight = timelineControl.MinHeight;
				Controls.Add(timelineControl);
				timelineControl.AddScriptBlockToPage(timelineControl.GenerateStandardListDatasource(SPList, GetTimelineViewName(), ref initialHeight));
				timelineControl.Style[HtmlTextWriterStyle.Display] = "block";
				timelineControl.Style[HtmlTextWriterStyle.MarginBottom] = "8px";
				timelineControl.Style[HtmlTextWriterStyle.Height] = initialHeight + "px";
			}
			if (ClientRender && !DisableViewSelectorMenu)
			{
				Controls.Add(ViewSelectorPivot);
			}
			base.CreateChildControls();
		}
	}

	internal static void AddProjectSiteHeader(SPList list, ControlCollection controls)
	{
		if (list != null && list.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy && list.ReadOnlyUI)
		{
			DelegateControl delegateControl = new DelegateControl();
			delegateControl.ControlId = "TasksWithTimelineAndHierarchyHeader";
			controls.AddAt(0, delegateControl);
		}
	}

	private void SetGridFilterState(SPGridSerializerGenerator SPGridSerializerGenerator)
	{
		int num = 1;
		foreach (string key in base.FilterOperations.Keys)
		{
			SPGridSerializerGenerator.FilterState[key] = base.FilterOperations[key].FilterValue;
			num++;
		}
	}

	internal void EnsureJSonObject()
	{
		if (JsInitObject != null && m_gridDataSerializer != null)
		{
			return;
		}
		EnsureView();
		SPListItemCollection sPListItemCollection = null;
		if (base.SingleDataSource.GetXPathNavigator() is SPListNavigator sPListNavigator)
		{
			sPListItemCollection = sPListNavigator.ListItems;
		}
		if (sPListItemCollection != null)
		{
			m_gridSerializerGen = new SPGridSerializerGenerator(SPList, view, base.Web, bSharePointGrid: true);
			if (ShouldRenderAsParentHierarchy)
			{
				m_gridSerializerGen.EnableHierarchy(_hierarchyFields);
			}
			DataSourceItemCollection = sPListItemCollection;
			m_gridSerializerGen.DataSourceItemCollection = DataSourceItemCollection;
			if (InGridFullRender)
			{
				m_gridSerializerGen.DataSource = (_dataTable = DataSourceItemCollection.GetDataTableCore(DataTableFetchOptions.ForGridSerializer));
			}
			else if (ShouldRenderAsParentHierarchy)
			{
				m_gridSerializerGen.DataSource = (_dataTable = DataSourceItemCollection.GetDataTableCore(DataTableFetchOptions.ForHierarchyInformation));
			}
			SetGridFilterState(m_gridSerializerGen);
			EnsureGridInitGenerator();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("siteUrl", _web.Url);
			dictionary.Add("viewCounter", _viewCounter);
			dictionary.Add("spGrid", true);
			dictionary.Add("showAddColumn", true);
			dictionary.Add("bHidableColumns", false);
			dictionary.Add("bMovableColumns", false);
			Dictionary<string, object> dictionary2 = dictionary;
			if (DataSourceItemCollection != null)
			{
				dictionary2["viewRowLimit"] = DataSourceItemCollection.Count;
				dictionary2["totalItemCount"] = DataSourceItemCollection.Count;
			}
			_gridInitGenerator.AdditionalInitProperties = dictionary2;
			JsInitObject = _gridInitGenerator.GetInitObject(base.Qualifier);
			if (base.Qualifier != null)
			{
				_jsControllerInstanceName = _gridInitGenerator.GetInstanceName(base.Qualifier);
			}
			m_gridDataSerializer = m_gridSerializerGen.CreateGridSerializer();
		}
	}

	private void RegisterDelegateControlAdapter(string delegateControlId)
	{
		DelegateControl delegateControl = new DelegateControl();
		delegateControl.ControlId = delegateControlId;
		try
		{
			delegateControl.CreateChildControlsInternal();
			delegateControl.CallFormInitForChildren(new KeyValuePair<object, object>(this, base.Web.Site));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(803164u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Error when creating delegate control: " + ex.ToString());
		}
	}

	private void RegisterSearchAdapter()
	{
		RegisterDelegateControlAdapter(SPDataSourceView.searchControlId);
	}

	private void RegisterCalloutViewCount()
	{
		RegisterDelegateControlAdapter("CalloutUsage");
	}

	private void SingleListViewPreRender()
	{
		if (SPList is SPDocumentLibrary)
		{
			CssRegistration.Register(this, "QCB.css", enableTheming: false, null);
		}
		ScriptLink.RegisterOnDemand(Page, "listview.js", localizable: false);
		ScriptLink.RegisterOnDemand(Page, "callout.js", localizable: false);
		ScriptLink.RegisterOnDemand(Page, "filePreview.js", localizable: false);
		RegisterDragDrop();
		RegisterMoveCopy();
		RegisterDlp();
		HandleRibbonVisibility();
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			ScriptLink.RegisterOnDemand(Page, "createsharedfolderdialog.js", localizable: false);
		}
		if (SPUtility.IsCompatibilityLevel15Up && SPList != null && SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
		{
			ScriptLink.RegisterOnDemand(Page, "mydocs.js", localizable: false);
		}
		SPRenderListDataParameters sPRenderListDataParameters = new SPRenderListDataParameters();
		sPRenderListDataParameters.RenderOptions = SPRenderListDataOptions.ContextInfo | SPRenderListDataOptions.ListData | SPRenderListDataOptions.ListSchema;
		SPRenderListDataOverrideParameters sPRenderListDataOverrideParameters = new SPRenderListDataOverrideParameters();
		sPRenderListDataOverrideParameters.View = View.ID.ToString();
		Stream stream = SPList.RenderListDataAsStream(sPRenderListDataParameters, sPRenderListDataOverrideParameters);
		StreamReader streamReader = new StreamReader(stream);
		string scriptLiteralToEncode = streamReader.ReadToEnd();
		string script = "if (typeof(_spPageContextInfo) != 'undefined') { _spPageContextInfo['isSLV'] = true; }";
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "IsSLV", script);
		string script2 = "\r\n                function RenderSLV()\r\n                {\r\n                    var wpq = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.Qualifier) + "';\r\n                    var listData = JSON.parse('" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "');\r\n                    var container = document.getElementById('SLVContainer_' + wpq);\r\n                    SingleListView.RenderListView(container, listData, wpq);\r\n                }\r\n                EnsureScriptFunc('listview.js', 'ListView', RenderSLV);\r\n            ";
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "InitializeListViewRendering", script2);
	}

	private void SingleListViewRender(HtmlTextWriter output)
	{
		output.AddAttribute("id", "SLVContainer_" + base.Qualifier);
		output.RenderBeginTag("div");
		output.RenderEndTag();
	}

	private void RegisterODNextListView()
	{
		odNextListViewContainerId = "ODNListView_" + base.Qualifier;
		string script = string.Format(CultureInfo.InvariantCulture, "\r\n                ModuleLink.loadManifest('ODBOneDriveControls', function() {{\r\n                  require(['local/ODBOneDriveControls'], function(odbOneDriveControls) {{\r\n                    odbOneDriveControls.instantiateListControl(document.getElementById('{0}'), '{1}', '{2}');\r\n                  }});\r\n                }});\r\n            ", new object[3]
		{
			SPEncode.ScriptEncode(odNextListViewContainerId),
			SPEncode.ScriptEncode(base.ListUrlDirForContextInfo),
			SPEncode.ScriptEncode(View.ID.ToString())
		});
		SPPageContentManager.RegisterStartupScript(Page, Page.GetType(), "RegisterODNListView", script);
	}

	private void ODNextListViewRender(HtmlTextWriter output)
	{
		output.AddAttribute("id", odNextListViewContainerId);
		output.RenderBeginTag("div");
		output.RenderEndTag();
	}

	protected override void OnInit(EventArgs e)
	{
		RegisterWebPartForLogging();
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (IsODNextListView)
		{
			RegisterODNextListView();
			return;
		}
		base.OnPreRender(e);
		if (SPList != null && SPList.ID == SPContext.Current.ListId && SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && Page != null && SPRibbon.GetCurrent(Page) != null)
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeRibbonOneDrive))
			{
				SPReliabilityMonitorBase.WriteUsageTag(6902685u, "Deribboning flight is on.");
			}
			else
			{
				SPReliabilityMonitorBase.WriteUsageTag(6902686u, "Deribboning flight is off.");
			}
		}
		if (IsSingleListView)
		{
			SingleListViewPreRender();
			return;
		}
		EnsureChildControls();
		if (base.WebPartException != null)
		{
			return;
		}
		if (AllowGridMode)
		{
			bool flag = !SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized", SPRequestParameterSource.QueryString);
			if (!SPKillSwitch.IsActivated(KillSwitchDelayedLoadJSGridCssRef, "09/16/2017", "KillSwitchDelayedLoadJSGridCssRef"))
			{
				flag = flag && !InGridMode;
			}
			CssRegistration.Register(this, Microsoft.SharePoint.WebControls.JSGrid.CssRef, enableTheming: true, flag);
			ScriptLink.RegisterOnDemand(Page, "SPGantt.js", localizable: false);
			ScriptLink.RegisterOnDemand(Page, "datepicker.js", localizable: false);
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				ScriptLink.RegisterOnDemand(Page, "clientforms.js", localizable: false);
				ScriptLink.RegisterOnDemand(Page, "clienttemplates.js", localizable: false);
				ScriptLink.RegisterOnDemand(Page, "clientpeoplepicker.js", localizable: false);
				ScriptLink.RegisterOnDemand(Page, "autofill.js", localizable: false);
			}
			ScriptLink.RegisterOnDemand(Page, "SP.UI.ComboBox.js", localizable: false);
			ScriptLink.RegisterOnDemand(Page, "SP.js", localizable: false);
			ScriptLink.RegisterOnDemand(Page, "SP.Runtime.js", localizable: false);
		}
		if (AllowGridMode || ShouldRenderAsParentHierarchy)
		{
			EnsureJSonObject();
		}
		JsApiManager.RegisterJsApiScript(Page, Context);
		if (InGridMode)
		{
			JsApiManager.RegisterApiOfType(ClientApi.SPGantt, Page);
		}
		if (base.PageComponent != null)
		{
			SPRibbon current = SPRibbon.GetCurrent(Page);
			if (current != null)
			{
				current.MakeListViewTabsAvailable(SPList, View);
				current.TrimById("Ribbon.List.GanttView");
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					current.TrimById("Ribbon.Library.Datasheet");
					current.TrimById("Ribbon.List.Datasheet");
				}
				if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessFormsOverSPLists))
				{
					current.TrimById("Ribbon.List.CustomizeList.Controls.CustomizeFormInAccessButton");
				}
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessDeprecateIPFS) && base.Web.SiteSubscriptionSettingsCache.IsEnabled && base.Web.SiteSubscriptionSettingsCache.InfoPathFormBrowserDisabled)
				{
					current.TrimById("Ribbon.List.CustomizeList.Controls.btnCustomizeList2");
				}
				if (!ShouldRenderAsParentHierarchy)
				{
					current.TrimHierarchyControls();
				}
				if (SPList != null && SPList.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy)
				{
					ScriptLink.RegisterOnDemand(Page, "SP.UI.Timeline.js", localizable: false);
					ScriptLink.RegisterOnDemand(Page, "hierarchytaskslist.js", localizable: false);
				}
			}
		}
		ScriptLink.RegisterOnDemand(Page, "SP.js", localizable: false);
		ScriptLink.RegisterOnDemand(Page, "core.js", SPUtility.ContextCompatibilityLevel < 15);
		ScriptLink.RegisterOnDemand(Page, "inplview.js", localizable: false);
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			ScriptLink.RegisterOnDemand(Page, "createsharedfolderdialog.js", localizable: false);
		}
		if (SPList != null && SPList.BaseTemplate == SPListTemplateType.PictureLibrary && base.Web.UIVersion < 15)
		{
			ScriptLink.Register(Page, "imglib.js", localizable: true, defer: false);
		}
		RegisterDragDrop();
		if (SPList != null && SPList.BaseTemplate == SPListTemplateType.AccessRequest)
		{
			SPRibbon current2 = SPRibbon.GetCurrent(Page);
			if (current2 != null)
			{
				if (!base.Web.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
				{
					current2.TrimById("Ribbon.AccessRequestsContextualGroup");
				}
				current2.TrimById("Ribbon.WebPartPage");
			}
		}
		if (FRegisterScriptBlock() && Page != null && !SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(XsltListViewWebPart), ListViewWebPart.strDocConvScriptBlockName))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(XsltListViewWebPart), ListViewWebPart.strDocConvScriptBlockName, ListViewWebPart.GenerateDocConvScriptBlock(base.Web, SPList));
		}
		if (base.AutoMode || (base.SingleDataSource != null && base.SingleDataSource._viewStyleId == "20"))
		{
			CssRegistration.Register(this, "forms.css");
		}
		if (base.AutoMode)
		{
			ScriptLink.Register(this, Page, "form.js", SPUtility.ContextCompatibilityLevel < 15);
			ScriptLink.Register(this, Page, "entityeditor.js", localizable: false);
		}
		if (ClientRender)
		{
			ScriptLink.Register(this, Page, "clienttemplates.js", localizable: false, defer: false);
			ScriptLink.RegisterOnDemand(Page, "callout.js", localizable: false);
			RegisterSuiteExtensionsFile();
			foreach (string fieldJSLinkUrl in fieldJSLinkUrls)
			{
				ScriptLink.RegisterEachJSLink(this, Page, fieldJSLinkUrl);
			}
			if (!string.IsNullOrEmpty(base.JSLink))
			{
				ScriptLink.RegisterEachJSLink(this, Page, base.JSLink);
			}
			else if (view != null && !string.IsNullOrEmpty(view.JSLink))
			{
				ScriptLink.RegisterEachJSLink(this, Page, view.JSLink);
			}
			string text = "g_spPreFetchKeys.push('sharing.js');";
			if (bCalloutMenuSet)
			{
				text += "g_spPreFetchKeys.push('callout.js');";
				ScriptLink.RegisterOnDemand(Page, "filePreview.js", localizable: false);
			}
			SPPageContentManager.RegisterStartupScript(Page, Page.GetType(), ClientID + "_JsPrefetchScript", text);
			if (InplaceSearchEnabled)
			{
				RegisterDelegateControlAdapter(SPDataSourceView.searchControlId);
			}
			if (string.Compare(SPList.TemplateFeatureId.ToString(), "0AC11793-9C2F-4CAC-8F22-33F93FAC18F2", StringComparison.OrdinalIgnoreCase) == 0)
			{
				RegisterDelegateControlAdapter(SPDataSourceView.AutoHostedBillingResourceBarControlId);
			}
			RegisterCalloutViewCount();
			if (SPContext.Current != null && (SPList is SPDocumentLibrary || SPList.BaseTemplate == SPListTemplateType.GenericList) && SPUtility.IsCompatibilityLevel15Up && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocumentLibraryQCB))
			{
				CssRegistration.Register(this, "QCB.css", enableTheming: false, null);
				HandleRibbonVisibility();
			}
			else if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized", SPRequestParameterSource.QueryString))
			{
				HandleRibbonVisibility();
			}
			RegisterMoveCopy();
			RegisterDlp();
		}
		if (SPUtility.IsCompatibilityLevel15Up && SPList != null && SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
		{
			ScriptLink.RegisterOnDemand(Page, "mydocs.js", localizable: false);
		}
		RegisterSuiteExtensionsFile();
		if (base.WebPartManager != null && base.WebPartManager.WebParts.Count > 1)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("WebPart Count", base.WebPartManager.WebParts.Count);
			SPReliabilityMonitorBase.WriteUsageTag(9027788u, "OneDrive custom webpart counts", null, default(Guid), dictionary);
		}
		if (SPUtility.IsCompatibilityLevel15Up && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AddToOneDrive) && SPList != null && SPList is SPDocumentLibrary)
		{
			ScriptLink.RegisterOnDemand(Page, "mountpoint.js", localizable: false);
		}
		if (SPContext.Current != null && IsDeribboned)
		{
			RegisterSyncButtonPopupScript();
		}
	}

	private void RegisterSyncButtonPopupScript()
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocumentLibraryQCB))
		{
			ScriptLink.RegisterOnDemand(Page, "offline.js", localizable: false);
			string format = "\r\n                var g_syncButtonUsePopup = {0};\r\n                ";
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), ClientID, string.Format(CultureInfo.InvariantCulture, format, new object[1] { (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SyncOfflinePopup)) ? "true" : "false" }));
		}
	}

	private void RegisterSuiteExtensionsFile()
	{
		if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.FileExtensionControls) && SPGlobal.IsSPO && SPUtility.IsCompatibilityLevel15Up && SPList.BaseType == SPBaseType.DocumentLibrary)
		{
			ScriptLink.RegisterOnDemand(Page, "online/scripts/SuiteExtensions.js", localizable: false);
		}
	}

	private void HandleRibbonVisibility()
	{
		if (!IsRibbonVisibilityRelevant())
		{
			return;
		}
		bool flag = false;
		IsDeribboned = true;
		if (!ShouldShowRibbon)
		{
			SPRibbon current = SPRibbon.GetCurrent(Page);
			if (current != null)
			{
				SPReliabilityMonitorBase.WriteUsageTag(6902687u, "Hiding ribbon.");
				ULS.SendTraceTag(6157143u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Hiding ribbon.");
				current.Visible = false;
				current.HideRibbonRow(Page);
				flag = true;
			}
		}
		else
		{
			SPReliabilityMonitorBase.WriteUsageTag(6902688u, "Showing ribbon.");
			ULS.SendTraceTag(6157146u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Showing ribbon.");
			IsDeribboned = false;
		}
		SPPageContentManager.RegisterStartupScript(Page, Page.GetType(), "PageIsDeRibboned", string.Format(CultureInfo.InvariantCulture, "var g_pageIsDeRibboned = {0};", new object[1] { flag ? "true" : "false" }));
		AddShowHideRibbonButtonToSiteActions(flag);
	}

	private bool IsRibbonVisibilityRelevant()
	{
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeRibbonOneDrive) || SPList == null || !(SPList.ID == SPContext.Current.ListId) || SPList.BaseTemplate != SPListTemplateType.MySiteDocumentLibrary || Page == null || SPRibbon.GetCurrent(Page) == null)
		{
			return SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized", SPRequestParameterSource.QueryString);
		}
		return true;
	}

	private void RegisterDragDrop()
	{
		if (base.Web.UIVersion >= 15 && SPList is SPDocumentLibrary && SPList.BaseTemplate != SPListTemplateType.WebPageLibrary && !(Page is WebPartMobilePage) && (!IsFilePickerModeEnabled || !IsFilePickerMode))
		{
			ScriptLink.RegisterOnDemand(Page, "DragDrop.js", localizable: false);
			ScriptManager.RegisterStartupScript(Page, Page.GetType(), ClientID + "_JsDragUploadInitScript", DragUploadInitScript, addScriptTags: true);
		}
	}

	private void RegisterMoveCopy()
	{
		if (SPContext.Current != null && SPList is SPDocumentLibrary && SPUtility.IsCompatibilityLevel15Up && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocumentLibraryMoveCopy))
		{
			ULS.SendTraceTag(6899296u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Registering CSS for Move/Copy Feature");
			CssRegistration.Register(this, "movecopy.css", enableTheming: false, bDelayLoad: true);
			ScriptLink.RegisterOnDemand(Page, "movecopy.js", localizable: false);
		}
	}

	private void RegisterDlp()
	{
		if (SPUtility.IsCompatibilityLevel15Up && SPList is SPDocumentLibrary && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DLPPolicyTipDialog))
		{
			ScriptLink.RegisterOnDemand(Page, "dlp.js", localizable: false);
			ScriptLink.RegisterOnDemand(Page, "SP.DateTimeUtil.js", localizable: false);
		}
	}

	private void AddShowHideRibbonButtonToSiteActions(bool ribbonIsHidden)
	{
		SiteActions.GetCurrent(Page)?.AddMenuItem("MenuItem_" + (ribbonIsHidden ? "Show" : "Hide") + "Ribbon", WebPartPageResource.GetString(ribbonIsHidden ? "siteactions_showribbon" : "siteactions_hideribbon"), SPUtility.GetImageUrlWithRevision(SPUtility.MakeLayoutsUrl("images/" + (ribbonIsHidden ? "ribbonshowhh.png" : "ribbonhidehh.png"), null, localizable: false)), WebPartPageResource.GetString(ribbonIsHidden ? "siteactions_showribbondescription" : "siteactions_hideribbondescription"), null, "STSNavigate(StURLSetVar2(ajaxNavigate.get_href(), 'ShowRibbon', '" + (ribbonIsHidden ? "true" : "false") + "'));");
	}

	private bool FRegisterScriptBlock()
	{
		EnsureList();
		if (_splist != null && base.Web != null && _splist.BaseType == SPBaseType.DocumentLibrary)
		{
			return base.Web.Site.WebApplication.DocumentConversionsEnabled;
		}
		return false;
	}

	internal void ResolveAutoMode()
	{
		if (!base.AutoMode)
		{
			if (view != null)
			{
				base.AutoMode = !string.IsNullOrEmpty(view.InlineEdit);
			}
			else if (ListViewXmlDom != null)
			{
				XmlNode xmlNode = ListViewXmlDom.SelectSingleNode("InlineEdit");
				base.AutoMode = xmlNode != null;
			}
		}
		if (!InlineEdit)
		{
			return;
		}
		base.ParameterValues.Set("InlineEdit", BaseXsltListWebPart.XslOneString);
		string text = null;
		if (_postbackParams != null)
		{
			text = _postbackParams.GetAt("dvt_form_key");
			if (text != null)
			{
				base.ParameterValues.Set("dvt_form_key", text);
			}
		}
		AsyncRefresh = CanAsyncRefresh;
	}

	protected internal override void RegisterFilterCallback()
	{
		ResolveAutoMode();
		if (NoAJAX)
		{
			base.RegisterFilterCallback();
		}
	}

	internal override void ApplyPagingParams()
	{
		if (NoAJAX)
		{
			base.ApplyPagingParams();
		}
	}

	internal void AddInTypeInfoIntoViewXml(XmlNode viewXml)
	{
		IDataSource dataSource = GetDataSource();
		if (dataSource != null)
		{
			AddInFieldSchema(viewXml.SelectNodes("ViewFields/FieldRef"), SPList);
			AddInFieldSchema(viewXml.SelectNodes("Query/GroupBy/FieldRef"), SPList);
			AddInFieldSchema(viewXml.SelectNodes("Query/Where/*/FieldRef"), SPList);
			if (!string.IsNullOrEmpty(base.GroupName))
			{
				AddInFieldSchema(viewXml.SelectNodes("Query/OrderBy/FieldRef[@Name='" + base.GroupName + "']"), SPList);
			}
			if (_rowProviderConnectedCount > 0 && SPList.HasExternalDataSource)
			{
				XmlNode xmlNode = viewXml.SelectSingleNode("ViewFields");
				XmlNode xmlNode2 = viewXml.OwnerDocument.CreateElement("FieldRef");
				SPField.AddAttributeNode(xmlNode2, "Name", "SelectTitle");
				SPField.AddAttributeNode(xmlNode2, "DisplayName", "");
				SPField.AddAttributeNode(xmlNode2, "ID", "b1f7969b-ea65-42e1-8b54-b588292635f2");
				SPField.AddAttributeNode(xmlNode2, "Type", "Computed");
				SPField.AddAttributeNode(xmlNode2, "FieldType", "Computed");
				SPField.AddAttributeNode(xmlNode2, "ReadOnly", "TRUE");
				SPField.AddAttributeNode(xmlNode2, "Hidden", "TRUE");
				SPField.AddAttributeNode(xmlNode2, "CanToggleHidden", "TRUE");
				SPField.AddAttributeNode(xmlNode2, "Sortable", "FALSE");
				SPField.AddAttributeNode(xmlNode2, "Filterable", "FALSE");
				xmlNode.InsertBefore(xmlNode2, xmlNode.FirstChild);
			}
		}
	}

	internal void SetShowWebPart(out StringBuilder sb)
	{
		sb = null;
		if (base.ParameterValues.Collection["PageView"] != null)
		{
			sb = new StringBuilder();
			sb.Append("&PageView=");
			sb.Append(SPEncode.UrlEncode((string)base.ParameterValues.Collection["PageView"]));
		}
		if (base.ParameterValues.Collection["ShowWebPart"] != null)
		{
			if (sb == null)
			{
				sb = new StringBuilder();
			}
			sb.Append("&ShowWebPart=");
			sb.Append(SPEncode.UrlEncode((string)base.ParameterValues.Collection["ShowWebPart"]));
		}
	}

	protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
	{
		if (ListViewXmlDom == null || SPList == null)
		{
			return;
		}
		argList.AddParameter("ClientRender", string.Empty, ClientRender ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
		argList.AddParameter("ForRenderListData", string.Empty, renderForRenderListData ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
		if (ClientRender && !string.IsNullOrEmpty(base.Qualifier))
		{
			argList.AddParameter("ContainerId", string.Empty, ClientRenderContainerId);
			argList.AddParameter("ListData", string.Empty, ClientRenderListDataVar);
			argList.AddParameter("SchemaData", string.Empty, ClientRenderSchemaDataVar);
		}
		XmlNode listViewXmlDom = ListViewXmlDom;
		if (IsGhosted && !UseSchemaXmlToolbar && ToolbarControl != null)
		{
			argList.AddParameter("IsGhosted", string.Empty, BaseXsltListWebPart.XslOneString);
		}
		argList.AddParameter("ViewCounter", string.Empty, ViewCounter);
		XmlNode xmlNode = null;
		xmlNode = listViewXmlDom.SelectSingleNode("List");
		if (xmlNode != null)
		{
			listViewXmlDom.RemoveChild(xmlNode);
		}
		xmlNode = listViewXmlDom.OwnerDocument.CreateElement("List");
		xmlNode = listViewXmlDom.AppendChild(xmlNode);
		SPField.AddAttributeNode(xmlNode, "Direction", SPList.Direction);
		SPField.AddAttributeNode(xmlNode, "TemplateType", TemplateType);
		SPField.AddAttributeNode(xmlNode, "title", SPList.Title);
		SPField.AddAttributeNode(xmlNode, "description", SPList.Description);
		SPField.AddAttributeNode(xmlNode, "basetype", Convert.ToInt32(SPList.BaseType, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
		if (view == null || view.BaseViewID == "0")
		{
			string text = 0.ToString(CultureInfo.InvariantCulture);
			string urlToEncode = base.Web.Url + "/" + SPUtility.GetLayoutsFolder(base.Web) + "/listform.aspx?ListId=" + SPHttpUtility.UrlKeyValueEncode(SPList.InternalName) + "&PageType=" + text;
			SPField.AddAttributeNode(xmlNode, "defaultviewurl", SPHttpUtility.UrlPathEncodeEx(urlToEncode, allowHashParameter: true));
		}
		SPField.AddAttributeNode(xmlNode, "RootFolder", SPEncode.UrlEncode(base.RootFolder));
		SPField.AddAttributeNode(xmlNode, "version", SPList.Version.ToString(CultureInfo.InvariantCulture));
		SPField.AddAttributeNode(xmlNode, "name", SPList.InternalName);
		int lCID = Thread.CurrentThread.CurrentUICulture.LCID;
		AddInTypeInfoIntoViewXml(listViewXmlDom);
		int num = 0;
		int result = 0;
		if (rowCountParam != null && !string.IsNullOrEmpty(rowCountParam.DefaultValue))
		{
			num = Convert.ToInt32(rowCountParam.DefaultValue, CultureInfo.InvariantCulture);
		}
		if (num <= 0 && _dataNavigator is SPListNavigator)
		{
			num = ((SPListNavigator)_dataNavigator).RowCount;
			if (SPList.BaseTemplate == SPListTemplateType.DiscussionBoard && view != null && view.IncludeRootFolder)
			{
				num--;
			}
		}
		if (result == 0 && view != null && view.BaseViewID == "0")
		{
			XmlNode xmlNode2 = listViewXmlDom.SelectSingleNode("RowLimit");
			if (xmlNode2 != null && !int.TryParse(xmlNode2.InnerText, out result))
			{
				result = 0;
			}
		}
		argList.AddParameter(DataFormWebPart.DVT_ROWCOUNT, string.Empty, num);
		XmlNode namedItem = listViewXmlDom.Attributes.GetNamedItem("BaseViewID");
		if (((ClientRender && (view == null || view.JSLink == "clienttemplates.js")) || (_singleDataSource != null && !string.IsNullOrEmpty(_singleDataSource._viewStyleId))) && namedItem != null && namedItem.Value == "0")
		{
			namedItem.Value = "1";
		}
		if (view != null)
		{
			if (view.TabularView && view.BaseViewID != "0")
			{
				argList.AddParameter("TabularView", string.Empty, BaseXsltListWebPart.XslOneString);
			}
			else
			{
				argList.AddParameter("TabularView", string.Empty, BaseXsltListWebPart.XslZeroString);
			}
		}
		else
		{
			XmlNode namedItem2 = listViewXmlDom.Attributes.GetNamedItem("TabularView");
			if (namedItem2 != null && string.Compare(namedItem2.Value, "FALSE", StringComparison.OrdinalIgnoreCase) == 0)
			{
				argList.AddParameter("TabularView", string.Empty, BaseXsltListWebPart.XslZeroString);
			}
			else if (namedItem != null && namedItem.Value == "0")
			{
				argList.AddParameter("TabularView", string.Empty, BaseXsltListWebPart.XslZeroString);
			}
			else
			{
				argList.AddParameter("TabularView", string.Empty, BaseXsltListWebPart.XslOneString);
			}
		}
		argList.AddParameter("NavigateForFormsPages", string.Empty, SPList.NavigateForFormsPages ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
		argList.AddParameter("AllowGridMode", string.Empty, AllowGridMode ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
		argList.AddParameter("InGridMode", string.Empty, InGridMode ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
		argList.AddParameter("InGridFullRender", string.Empty, InGridFullRender ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
		argList.AddParameter("BasePermissions", string.Empty, BasePermissionsForContextInfo);
		SPUser currentUser = base.Web.CurrentUser;
		argList.AddParameter("CurrentUserIsSiteAdmin", string.Empty, (currentUser != null && currentUser.IsSiteAdmin) ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
		argList.AddParameter("IsAppWeb", string.Empty, base.Web.IsAppWeb ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
		if (!GroupCollapse)
		{
			argList.AddParameter("NoGroupCollapse", string.Empty, BaseXsltListWebPart.XslOneString);
		}
		if (view != null)
		{
			string text2 = "";
			text2 = ((SPList.DefaultItemOpen != DefaultItemOpen.Browser) ? BaseXsltListWebPart.XslZeroString : BaseXsltListWebPart.XslOneString);
			SPField.AddAttributeNode(xmlNode, "itemcount", SPList.ItemCount.ToString(CultureInfo.InvariantCulture));
			if (view.BaseViewID != "0")
			{
				SPField.AddAttributeNode(xmlNode, "moderatedlist", SPList.EnableModeration ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
				SPField.AddAttributeNode(xmlNode, "SendToLocationName", SPHttpUtility.EcmaScriptStringLiteralEncode(SPList.SendToLocationName));
				SPField.AddAttributeNode(xmlNode, "SendToLocationUrl", SPHttpUtility.EcmaScriptStringLiteralEncode(SPList.SendToLocationUrl));
				SPField.AddAttributeNode(xmlNode, "WriteSecurity", SPList.WriteSecurity.ToString(CultureInfo.InvariantCulture));
				SPField.AddAttributeNode(xmlNode, "EnableMinorVersions", SPList.EnableMinorVersions ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
				SPField.AddAttributeNode(xmlNode, "VersioningEnabled", SPList.EnableVersioning ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
				SPField.AddAttributeNode(xmlNode, "ForceCheckout", SPList.ForceCheckout ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
				SPField.AddAttributeNode(xmlNode, "WorkflowsAssociated", SPList.WorkflowsAssociated ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
				if (_singleDataSource != null && SPView.IsViewIdFreeForm(_singleDataSource._viewStyleId))
				{
					argList.AddParameter("FreeForm", string.Empty, 1);
				}
			}
			else if (result > 0)
			{
				argList.AddParameter("RowLimit", string.Empty, result);
			}
			SPField.AddAttributeNode(xmlNode, "DefaultItemOpen", text2);
			if (SPList.IrmEnabled && (SPUtility.ContextCompatibilityLevel < 15 || SPWOPIHost.IsWacDisabledDueToIrm(SPList)))
			{
				SPField.AddAttributeNode(xmlNode, "IRMEnabled", BaseXsltListWebPart.XslOneString);
			}
		}
		if (SPList.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems))
		{
			argList.AddParameter("ListRight_AddListItems", string.Empty, BaseXsltListWebPart.XslOneString);
		}
		if (ClientRender && !DisableViewSelectorMenu)
		{
			if (UseFullPivotViewSelector)
			{
				argList.AddParameter("RenderViewSelectorPivotMenu", string.Empty, "True");
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				string scriptLiteralToEncode = javaScriptSerializer.Serialize(ViewSelectorPivot.ViewPivotOptions);
				argList.AddParameter("ViewSelectorPivotMenuOptions", string.Empty, SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode));
			}
			else
			{
				argList.AddParameter("RenderViewSelectorPivotMenuAsync", string.Empty, "True");
			}
		}
		if (ClientRender && !DisableSaveAsNewViewButton)
		{
			argList.AddParameter("RenderSaveAsNewViewButton", string.Empty, "True");
		}
		if (SPList.HasExternalDataSource)
		{
			argList.AddParameter("ExternalDataListPermissions", string.Empty, "0x" + ((ulong)SPList.EffectiveBasePermissionsForUI).ToString("x"));
			if (_dataNavigator is SPListNavigator)
			{
				argList.AddParameter("RowTotalCount", string.Empty, ((SPListNavigator)_dataNavigator).RowCount);
			}
		}
		argList.AddParameter("NoAJAX", string.Empty, NoAJAX ? BaseXsltListWebPart.XslOneString : "");
		argList.AddParameter("HasTitleField", string.Empty, hasTitleField ? BaseXsltListWebPart.XslOneString : "");
		if (view != null && view.BaseViewID == "3" && TemplateType == "102")
		{
			argList.AddParameter("NoCTX", string.Empty, BaseXsltListWebPart.XslOneString);
		}
		if (ecbmode)
		{
			argList.AddParameter("EcbMode", string.Empty, BaseXsltListWebPart.XslOneString);
		}
		argList.AddParameter("MasterVersion", string.Empty, base.Web.UIVersion);
		if (SPList.HasRelatedCascadeLists == true)
		{
			argList.AddParameter("HasRelatedCascadeLists", string.Empty, 1);
		}
		if (view != null && view.IsGroupRender)
		{
			argList.AddParameter("GroupingRender", string.Empty, BaseXsltListWebPart.XslOneString);
		}
		if (!IsModernUI)
		{
			SPField.AddAttributeNode(xmlNode, "RecycleBinEnabled", base.Web.Site.WebApplication.RecycleBinEnabled ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
			SPField.AddAttributeNode(xmlNode, "ExternalDataList", SPList.HasExternalDataSource ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
			SPField.AddAttributeNode(xmlNode, "OfficialFileName", SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.WebApplication.OfficialFileName));
			SPField.AddAttributeNode(xmlNode, "OfficialFileNames", OfficialFileNames);
			SPField.AddAttributeNode(xmlNode, "PortalUrl", base.Web.Site.PortalUrl);
		}
		if (SPList.EnableSyndication)
		{
			SPField.AddAttributeNode(xmlNode, "EnableSyndication", BaseXsltListWebPart.XslOneString);
		}
		if (SPPageManager.BrowserAlertsEnabled())
		{
			argList.AddParameter("EnableAlert", string.Empty, BaseXsltListWebPart.XslOneString);
		}
		if (SPList is SPDocumentLibrary)
		{
			SPDocumentLibrary sPDocumentLibrary = (SPDocumentLibrary)SPList;
			SPField.AddAttributeNode(xmlNode, "templateurl", base.Web.Url + "/" + sPDocumentLibrary.DocumentTemplateUrl);
			argList.AddParameter("IsDocLib", string.Empty, BaseXsltListWebPart.XslOneString);
			SPField.AddAttributeNode(xmlNode, "webimagewidth", sPDocumentLibrary.WebImageWidth.ToString(CultureInfo.InvariantCulture));
			SPField.AddAttributeNode(xmlNode, "webimageheight", sPDocumentLibrary.WebImageHeight.ToString(CultureInfo.InvariantCulture));
			SPField.AddAttributeNode(xmlNode, "thumbnailsize", sPDocumentLibrary.ThumbnailSize.ToString(CultureInfo.InvariantCulture));
			if (base.Web.DocumentLibraryCalloutOfficeWebAppPreviewersDisabled)
			{
				argList.AddParameter("DocumentLibraryCalloutOfficeWebAppPreviewersDisabled", string.Empty, 1);
			}
		}
		if (SPList.BaseType == SPBaseType.Survey)
		{
			SPField.AddAttributeNode(xmlNode, "created", SPFieldDateTime.GetFieldValueAsHtml(SPList.Created, base.Web, SPDateFormat.DateTime).Trim());
		}
		SPField.AddAttributeNode(xmlNode, "enablecontenttypes", SPList.ContentTypesEnabled ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
		IDataSource dataSource = GetDataSource();
		if (num == 0 && dataSource != null && base.FilterOperations.Count > 0)
		{
			argList.AddParameter("dvt_HasFilter", string.Empty, BaseXsltListWebPart.XslOneString);
		}
		string currentFilterOperationsQString = CurrentFilterOperationsQString;
		if (!string.IsNullOrEmpty(currentFilterOperationsQString))
		{
			argList.AddParameter("OverrideFilterQstring", string.Empty, SPHttpUtility.EcmaScriptStringLiteralEncode(currentFilterOperationsQString));
		}
		if (AddServerFilterOperationHash)
		{
			argList.AddParameter("AddServerFilterOperationHash", string.Empty, BaseXsltListWebPart.XslOneString);
		}
		if (Page != null && Page.IsPostBack)
		{
			argList.AddParameter("IsPostBack", string.Empty, BaseXsltListWebPart.XslOneString);
		}
		if (ManualRefresh && argList.GetParameter("ManualRefresh", string.Empty) == null)
		{
			argList.AddParameter("ManualRefresh", string.Empty, "True");
		}
		if (_asyncDelayed)
		{
			if (!ClientRender)
			{
				argList.AddParameter("RenderCTXOnly", string.Empty, "True");
			}
			else
			{
				argList.AddParameter("AsyncDataLoad", string.Empty, BaseXsltListWebPart.XslOneString);
			}
		}
		if (AsyncRefresh && base.PostBackObject != null && base.PostBackObject.UniqueID != null)
		{
			argList.AddParameter("WebPartClientID", string.Empty, base.PostBackObject.UniqueID);
		}
		else if (UniqueID != null)
		{
			argList.AddParameter("WebPartClientID", string.Empty, UniqueID);
		}
		argList.AddParameter("LCID", string.Empty, lCID.ToString(CultureInfo.InvariantCulture));
		if (num > 0)
		{
			argList.AddParameter("NewGifAltString", string.Empty, HttpContext.GetGlobalResourceObject("wss", "new_gif_alttext", CultureInfo.CurrentUICulture));
		}
		SPListDataSource dataSource2 = SPList.DataSource;
		if (dataSource2 != null)
		{
			argList.AddParameter("EntityName", string.Empty, dataSource2.GetProperty("Entity"));
			argList.AddParameter("EntityNamespace", string.Empty, dataSource2.GetProperty("EntityNamespace"));
			argList.AddParameter("SpecificFinderName", string.Empty, dataSource2.GetProperty("SpecificFinder"));
			argList.AddParameter("LobSystemInstanceName", string.Empty, dataSource2.GetProperty("LobSystemInstance"));
		}
		argList.AddParameter("XmlDefinition", string.Empty, listViewXmlDom);
		if (Context.Request != null && SPRequestParameterUtility.QueryStringEquals(Context.Request, "Filter", "1", StringComparison.Ordinal))
		{
			argList.AddParameter("Filter", string.Empty, BaseXsltListWebPart.XslOneString);
		}
		if (Context != null && Context.Request != null)
		{
			StringBuilder stringBuilder = null;
			StringBuilder stringBuilder2 = null;
			if (view != null)
			{
				stringBuilder = new StringBuilder();
				stringBuilder.Append("View=");
				stringBuilder.Append(view.ID.ToString("B"));
				stringBuilder.Append('&');
			}
			string value = string.Empty;
			if (!string.IsNullOrEmpty(base.RootFolder))
			{
				value = string.Format(CultureInfo.InvariantCulture, "{0}={1}&", new object[2]
				{
					"RootFolder",
					SPHttpUtility.UrlKeyValueEncode(base.RootFolder)
				});
			}
			if (!string.IsNullOrEmpty(value))
			{
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder();
				}
				stringBuilder.Append(value);
			}
			if (!DisableViewSelectorMenu)
			{
				stringBuilder2 = new StringBuilder();
				if (!string.IsNullOrEmpty(value))
				{
					stringBuilder2.Append(value);
				}
				if (SPContext.Current != null && SPContext.Current.ViewContext != null && !string.IsNullOrEmpty(value) && SPList.ContentTypesEnabled)
				{
					stringBuilder2.Append("FolderCTID");
					stringBuilder2.Append('=');
					stringBuilder2.Append(SPContext.Current.ViewContext.FolderContentTypeId.ToString());
				}
			}
			if (stringBuilder != null)
			{
				argList.AddParameter("RootFolderParam", string.Empty, stringBuilder.ToString());
			}
			if (stringBuilder2 != null)
			{
				argList.AddParameter("ViewSelector_ViewParameters", string.Empty, stringBuilder2.ToString());
			}
		}
		if (Context != null && Context.Request != null)
		{
			StringBuilder stringBuilder3 = null;
			if (!string.IsNullOrEmpty(currentFilterOperationsQString))
			{
				if (stringBuilder3 == null)
				{
					stringBuilder3 = new StringBuilder();
				}
				stringBuilder3.Append(currentFilterOperationsQString + "&");
			}
			if (stringBuilder3 != null)
			{
				argList.AddParameter("FieldSortParam", string.Empty, stringBuilder3.ToString());
			}
			stringBuilder3 = null;
			if (!string.IsNullOrEmpty(base.ParameterValues.GetAt("dvt_sortfield")))
			{
				stringBuilder3 = new StringBuilder();
				stringBuilder3.Append("SortField");
				stringBuilder3.Append('=');
				stringBuilder3.Append(SPEncode.UrlEncode(base.ParameterValues.GetAt("dvt_sortfield")));
				stringBuilder3.Append('&');
			}
			if (!string.IsNullOrEmpty(base.ParameterValues.GetAt("dvt_sortdir")))
			{
				if (stringBuilder3 == null)
				{
					stringBuilder3 = new StringBuilder();
				}
				stringBuilder3.Append("SortDir");
				stringBuilder3.Append('=');
				if (string.Compare(base.ParameterValues.GetAt("dvt_sortdir"), "ascending", StringComparison.OrdinalIgnoreCase) == 0)
				{
					stringBuilder3.Append("Asc");
				}
				else
				{
					stringBuilder3.Append("Desc");
				}
				stringBuilder3.Append('&');
			}
			if (stringBuilder3 != null)
			{
				argList.AddParameter("SortQueryString", string.Empty, stringBuilder3.ToString());
			}
			SetShowWebPart(out stringBuilder3);
			if (stringBuilder3 != null)
			{
				argList.AddParameter("ShowWebPart", string.Empty, stringBuilder3.ToString());
			}
		}
		if (dataSource is SPDataSource sPDataSource)
		{
			if (HasOverrideSelectCommand)
			{
				argList.AddParameter("OverrideSelectCommand", string.Empty, SPHttpUtility.EcmaScriptStringLiteralEncode(sPDataSource.SelectCommand));
			}
			if (sPDataSource.Scope != _dataSourceOriginalViewScope)
			{
				OverrideScope = SPHttpUtility.EcmaScriptStringLiteralEncode(sPDataSource.Scope.ToString());
				argList.AddParameter("OverrideScope", string.Empty, OverrideScope);
			}
		}
		if (m_realWeb != null)
		{
			argList.AddParameter("RealHttpRoot", string.Empty, SPHttpUtility.UrlPathEncodeEx(m_realWeb.Url, allowHashParameter: true));
		}
		bool flag = SPContext.Current != null && SPContext.Current.Site != null && SPUtility.IsNoScriptEnabled(SPContext.Current.Site);
		argList.AddParameter("NoScriptEnabled", string.Empty, flag ? 1 : 0);
		if (IsFilePickerModeEnabled && IsFilePickerMode)
		{
			argList.AddParameter("QCBDisabled", string.Empty, 1);
		}
		if (viewUserField != null)
		{
			string serverRelativeUrlFromUrl = base.Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(base.Web) + "/userdisp.aspx");
			serverRelativeUrlFromUrl = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(serverRelativeUrlFromUrl, allowHashParameter: false));
			argList.AddParameter("UserDispUrl", string.Empty, serverRelativeUrlFromUrl);
			argList.AddParameter("EffectivePresenceEnabled", string.Empty, viewUserField.EffectivePresenceEnabled ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
			argList.AddParameter("PresenceAlt", string.Empty, SPUtility.GetLocalizedString("$Resources:core,userinfo_schema_nopresenceinfo;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID));
			if (view != null && (view.StyleWithVanillaUserField || (view.BaseViewID == "0" && !(SPList is SPDocumentLibrary))))
			{
				argList.AddParameter("UserVanilla", string.Empty, BaseXsltListWebPart.XslOneString);
			}
		}
		if (!string.IsNullOrEmpty(_firstRow))
		{
			argList.AddParameter(DataFormWebPart.DVT_FIRSTROW, string.Empty, _firstRow);
		}
		argList.AddParameter("RegionalSettingsTimeZoneBias", string.Empty, RegionalSettingsTimeZoneBias);
		argList.AddParameter("NewWOPIDocumentEnabled", string.Empty, NewWOPIDocumentEnabled ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
		if (NewWOPIDocumentEnabled && !string.IsNullOrEmpty(NewWOPIDocumentUrl))
		{
			argList.AddParameter("NewWOPIDocumentUrl", string.Empty, NewWOPIDocumentUrl);
		}
		argList.AddParameter("CanShareLinkForNewDocument", string.Empty, CanShareLinkForNewDocument ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
		if (!SPKillSwitch.IsActivated(KillSwitchVisioEditLicense, "08/10/2017", "KillSwitchVisioEditLicense") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioEditLicenseCheck))
		{
			argList.AddParameter("NewWOPIDocumentTypes", string.Empty, (int)NewWOPIDocumentTypes);
			argList.AddParameter("VisioDrawingCreationEnabled", string.Empty, ((NewWOPIDocumentTypes & WOPIDocumentTypes.Visio) != WOPIDocumentTypes.None) ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
		}
		else if (!SPKillSwitch.IsActivated(KillSwitchVisioEditFakeLicense, "06/18/2017", "KillSwitchVisioEditFakeLicense"))
		{
			bool flag2 = base.Web.SiteSubscriptionSettingsCache.PreviewFeaturesEnabled || (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioDrawingCreation));
			argList.AddParameter("VisioDrawingCreationEnabled", string.Empty, flag2 ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
		}
		if (view != null)
		{
			if (IsMapView)
			{
				argList.AddParameter("IsMapView", string.Empty, BaseXsltListWebPart.XslOneString);
			}
			else
			{
				argList.AddParameter("IsMapView", string.Empty, BaseXsltListWebPart.XslZeroString);
			}
		}
		argList.AddParameter("AllowCreateFolder", string.Empty, SPList.EnableFolderCreation ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
		if (IsV15SearchRequestForDiscussions())
		{
			argList.AddParameter("HideListViewHeader", string.Empty, BaseXsltListWebPart.XslOneString);
		}
		if (UserHasFolderAddListItemPermission(SPList, base.RootFolder))
		{
			argList.AddParameter("FolderRight_AddListItems", string.Empty, BaseXsltListWebPart.XslOneString);
		}
		argList.AddParameter("SiteTemplateId", string.Empty, base.Web.WebTemplateId.ToString(CultureInfo.InvariantCulture));
		if (m_realWeb != null)
		{
			argList.AddParameter("RealSiteTemplateId", string.Empty, m_realWeb.WebTemplateId.ToString(CultureInfo.InvariantCulture));
		}
		argList.AddParameter("ExcludeFromOfflineClient", string.Empty, (SPList.EffectiveExcludeFromOfflineClient || base.Web.EffectiveExcludeFromOfflineClient) ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
	}

	internal static bool UserHasFolderAddListItemPermission(SPList list, string rootfolder)
	{
		bool result = false;
		SPContext sPContext = ((SPContext.Current != null && SPContext.Current.HasRemoteContext) ? SPContext.Current.GetRemoteContext() : SPContext.Current);
		if ((sPContext != null && (rootfolder.Equals(sPContext.QueryStringRootFolderUrl) || (list.FetchedInfoForCurrentFolder && sPContext.QueryStringRootFolderUrl == string.Empty && (SPKillSwitch.IsActivated(s_guidCheckIDQueryString, "9/28/2017", "Check id querystring") || string.IsNullOrEmpty(sPContext.QueryStringIdUrl))))) || (rootfolder.Equals("*") && sPContext.QueryStringRootFolderUrl.Equals("")))
		{
			if (list.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems, checkFolder: true))
			{
				result = true;
			}
		}
		else
		{
			SPFolder sPFolder;
			if (!SPKillSwitch.IsActivated(DecodedUrlKillSwitch, "8/28/2016", "Use decoded Url"))
			{
				SPResourcePath strUrl = (string.IsNullOrEmpty(rootfolder) ? list.RootFolderPath : SPResourcePath.FromDecodedUrl(rootfolder));
				sPFolder = new SPFolder(list.ParentWeb, strUrl, bServerRel: true, Guid.Empty);
			}
			else
			{
				string strUrl2 = (string.IsNullOrEmpty(rootfolder) ? list.RootFolderUrl : rootfolder);
				sPFolder = new SPFolder(list.ParentWeb, strUrl2, bServerRel: true);
			}
			if (sPFolder.CheckPermissions(SPBasePermissions.AddListItems))
			{
				result = true;
			}
		}
		return result;
	}

	internal static void SetManifest(out string manifestName, out string scenarioName)
	{
		manifestName = "SPList";
		scenarioName = "SPList";
	}

	internal bool ShouldRenderNewExperience(out string manifestName, out string scenarioName, out SPFile.ListPageRenderType renderType)
	{
		return ShouldRenderNewExperience(out manifestName, out scenarioName, out renderType, null);
	}

	internal bool ShouldRenderNewExperience(out string manifestName, out string scenarioName, out SPFile.ListPageRenderType renderType, SPList list)
	{
		Dictionary<string, object> dictionary = null;
		if (!SPKillSwitch.IsActivated(ClassicVsModern, "12/12/2016", "Instrumentation for classic versus modern") && list == null)
		{
			dictionary = new Dictionary<string, object>();
			if (_splist != null)
			{
				dictionary.Add("ListTemplate", _splist.BaseTemplate.ToString());
				dictionary.Add("WebTemplateId", _splist.ParentWeb.WebTemplateId.ToString());
			}
			else
			{
				dictionary.Add("ListTemplate", "na");
				dictionary.Add("WebTemplateId", "na");
			}
		}
		renderType = SPFile.ListPageRenderType.Undefined;
		SetManifest(out manifestName, out scenarioName);
		if (!SPKillSwitch.IsActivated(ForceRenderNewExperienceKillSwitch, "5/15/2017", "Force render new experience") && HttpContext.Current != null && HttpContext.Current.Request != null && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, ForceRenderNewExperienceQueryStringParameterKey)))
		{
			return true;
		}
		if ((!string.IsNullOrEmpty(base.JSLink) && base.JSLink != "clienttemplates.js") || (!string.IsNullOrEmpty(base.XslLink) && base.XslLink != "main.xsl") || !string.IsNullOrEmpty(Xsl))
		{
			string text = base.JSLink;
			string text2 = "ListView_JSLinkCustomized";
			if (string.IsNullOrEmpty(text))
			{
				text = base.XslLink;
				renderType = SPFile.ListPageRenderType.XslLinkCustomization;
				text2 = "ListView_XSLCustomized";
			}
			else
			{
				text2 = "ListView_JSLinkCustomized";
				renderType = SPFile.ListPageRenderType.JSLinkCustomization;
			}
			SPReliabilityMonitorBase.WriteUsageTag(18490560u, "SPListNext - OFF because XLV has JSLink or XSL/XSLLink " + text);
			ULS.SendTraceTag(18113482u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because XLV has JSLink or XSL/XSLLink, {0}", text);
			if (dictionary != null)
			{
				dictionary.Add("Reason", text2);
				dictionary.Add("IsModern", false);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			return false;
		}
		if (base.Web.FileType == SPTemplateFileType.WikiPage)
		{
			if (dictionary != null)
			{
				dictionary.Add("Reason", "ListView_IsWikipage");
				dictionary.Add("IsModern", false);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			renderType = SPFile.ListPageRenderType.WikiPage;
			return false;
		}
		if (list == null && SPContext.Current != null)
		{
			list = SPContext.Current.List;
		}
		if (SPList == null || SPContext.Current == null || (list != null && SPList.ID != list.ID) || View == null)
		{
			if (dictionary != null)
			{
				dictionary.Add("Reason", "ListView_NotSupportedByPage");
				dictionary.Add("IsModern", false);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			renderType = SPFile.ListPageRenderType.NoSPList;
			return false;
		}
		if (!SPKillSwitch.IsActivated(CheckUnghostedKillSwitch, "03/16/2018", "Check ghosted view") && SPList != null && (SPList.BaseTemplate == (SPListTemplateType)850 || SPList.BaseTemplate == (SPListTemplateType)851) && !base.Web.IsGhosted)
		{
			if (dictionary != null)
			{
				dictionary.Add("Reason", "ListView_PageUnghosted");
				dictionary.Add("IsModern", false);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			renderType = SPFile.ListPageRenderType.IsUnghosted;
			return false;
		}
		if (!SPKillSwitch.IsActivated(DisableNewExperienceInDialogKillSwitch, "10/6/2016", "Block new client view experience in dialog"))
		{
			string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "IsDlg");
			if (!string.IsNullOrEmpty(value) && value.StartsWith("1", StringComparison.Ordinal))
			{
				if (dictionary != null)
				{
					dictionary.Add("Reason", "ListView_BlockInDialog");
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				return false;
			}
		}
		if (HasJSLink)
		{
			SPReliabilityMonitorBase.WriteUsageTag(18675098u, "SPListNext - OFF because XLV has JSLink in one of the field definitions.");
			ULS.SendTraceTag(18675099u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because XLV has JSLink in one of the fields definitions");
			if (dictionary != null)
			{
				dictionary.Add("Reason", "ListView_HasJSLinkInLink");
				dictionary.Add("IsModern", false);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			renderType = SPFile.ListPageRenderType.JSLinkCustomization;
			return false;
		}
		if (HasBusinessDataField)
		{
			SPReliabilityMonitorBase.WriteUsageTag(18490561u, "SPListNext - OFF because view has BusinesssData Field");
			ULS.SendTraceTag(18113483u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because view has BusinesssData Field");
			if (dictionary != null)
			{
				dictionary.Add("Reason", "ListView_HasBizDataField");
				dictionary.Add("IsModern", false);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			renderType = SPFile.ListPageRenderType.HasBusinessDataField;
			return false;
		}
		if (HasTaskOutcomeField)
		{
			SPReliabilityMonitorBase.WriteUsageTag(19511325u, "SPListNext - OFF because viwe has TaskOutcome Field");
			ULS.SendTraceTag(19511326u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because view has TaskOutcome Field");
			if (dictionary != null)
			{
				dictionary.Add("Reason", "ListView_HasTaskOutcomeField");
				dictionary.Add("IsModern", false);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			renderType = SPFile.ListPageRenderType.HasTaskOutcomeField;
			return false;
		}
		if (hasPublishingfield)
		{
			SPReliabilityMonitorBase.WriteUsageTag(20489792u, "SPListNext - OFF because viwe has Publishing Field");
			ULS.SendTraceTag(20489793u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because viwe has Publishing Field");
			if (dictionary != null)
			{
				dictionary.Add("Reason", "ListView_HasPublishingField");
				dictionary.Add("IsModern", false);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			renderType = SPFile.ListPageRenderType.HasPublishingfield;
			return false;
		}
		if (hasGeolocationField)
		{
			SPReliabilityMonitorBase.WriteUsageTag(18638805u, "SPListNext - OFF because viwe has GeoLocation Field");
			ULS.SendTraceTag(18638806u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because viwe has Geolocation Field");
			if (dictionary != null)
			{
				dictionary.Add("Reason", "ListView_HasGeolocationField");
				dictionary.Add("IsModern", false);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			renderType = SPFile.ListPageRenderType.HasGeolocationField;
			return false;
		}
		if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeferredListData) && !string.IsNullOrEmpty(SPList.ParentWeb.ContentTypeOrder))
		{
			SPReliabilityMonitorBase.WriteUsageTag(18675100u, "SPListNext - OFF because current folder has ContendtType Order customization.");
			ULS.SendTraceTag(18675101u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because current folder has ContendtType Order customization.");
			if (dictionary != null)
			{
				dictionary.Add("Reason", "ListView_HasContentTypeOrderCustomization");
				dictionary.Add("IsModern", false);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			return false;
		}
		if (((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPListPublishingNav) && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListPublishingNav)) || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RenderMetadataNavInFiltersPane)) && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.Features[s_guidMetadataNavFeatureGuid] != null)
		{
			SPReliabilityMonitorBase.WriteUsageTag(19214798u, "SPListNext - OFF because Web MetadataNav feature is on.");
			ULS.SendTraceTag(19214799u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because Web MetadataNav feature is on.");
			if (dictionary != null)
			{
				dictionary.Add("Reason", "ListView_WebMetadataNavOn");
				dictionary.Add("IsModern", false);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			renderType = SPFile.ListPageRenderType.HasMetadataNavFeature;
			return false;
		}
		return View.ShouldRenderNewExperience(out renderType, dictionary != null);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected internal override bool RequiresWebPartClientScript()
	{
		return false;
	}

	internal override SPWebPartPageComponent CreateWebPartPageComponent()
	{
		return new SPListViewWebPartPageComponent(SPRibbon.GetWebPartPageComponentId(this), this);
	}

	internal override void EnsureNecessaryFields()
	{
		if (view != null)
		{
			try
			{
				if (view.ViewFields.Exists("SelectTitle"))
				{
					return;
				}
				view.ViewFields.Add("SelectTitle", fPrepend: true);
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(view.ListViewXml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				_viewXml = xmlDocument.FirstChild;
				view.ViewFields.Delete("SelectTitle");
			}
			catch (Exception)
			{
				ULS.SendTraceTag(1664580145u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", "Error ensuring necessary fields for connection of web part: " + base.StorageKey);
			}
		}
		else if (ListViewXmlDom != null)
		{
			XmlNode xmlNode = ListViewXmlDom.SelectSingleNode("/View/ViewFields");
			XmlNode xmlNode2 = ListViewXmlDom.OwnerDocument.CreateElement("FieldRef");
			XmlAttribute xmlAttribute = ListViewXmlDom.OwnerDocument.CreateAttribute("Name");
			xmlAttribute.Value = "SelectTitle";
			xmlNode2.Attributes.SetNamedItem(xmlAttribute);
			xmlNode.InsertBefore(xmlNode2, xmlNode.FirstChild);
		}
		ForceTransformRerun();
	}

	public override string[] GetThemedImages()
	{
		return new string[22]
		{
			"attach16.png", "commentcollapse12.png", "commentexpand12.png", "ecbarw.png", "ecbbutton.png", "ecbbuttonrtl.png", "CommunitiesGiftedBadge.16x16x32.png", "DisabledDeleteFilterGlyph.png", "DeleteFilterGlyph.png", "Like.11x11x32.png",
			"LikeFull.11x11x32.png", "mtgicnhd.gif", "mtgicon.gif", "PopularityBar.png", "PopularityBarShadow.png", "RatingsLargeStarFilled.png", "RatingsSmallStarEmpty.png", "RatingsSmallStarFilled.png", "RatingsSmallStarLeftHalfFilled.png", "RatingsSmallStarRightHalfFilled.png",
			"RatingsSmallStarHoveroverEmpty.png", "RatingsSmallStarHoveroverFilled.png"
		};
	}

	public override string[] GetThemedLocalizedImages()
	{
		return new string[2] { "SortDownGlyph.png", "SortUpGlyph.png" };
	}

	private string GetRootFolder()
	{
		if (!string.IsNullOrWhiteSpace(base.RootFolder))
		{
			return base.RootFolder;
		}
		if (SPContext.Current != null && !string.IsNullOrWhiteSpace(SPContext.Current.QueryStringRootFolderUrl))
		{
			return SPContext.Current.QueryStringRootFolderUrl;
		}
		if (!string.IsNullOrWhiteSpace(SPRequestParameterUtility.GetValue<string>(Context.Request, "InplRootFolder", SPRequestParameterSource.Form)))
		{
			return SPRequestParameterUtility.GetValue<string>(Context.Request, "InplRootFolder", SPRequestParameterSource.Form);
		}
		return string.Empty;
	}
}
