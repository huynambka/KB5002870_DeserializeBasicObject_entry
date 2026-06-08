using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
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
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages.Communication;
using Microsoft.Web.Design;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public sealed class SPWebPartManager : WebPartManager, IPostBackEventHandler
{
	internal class ClosedWebPartsEnumerator : IEnumerator, IEnumerable
	{
		private SPWebPartManager m_webPartManager;

		private WebPartCollection m_webParts;

		private int m_index;

		object IEnumerator.Current => m_webParts[m_index];

		internal ClosedWebPartsEnumerator(SPWebPartManager webPartManager)
		{
			if (webPartManager == null)
			{
				throw new ArgumentNullException();
			}
			m_webPartManager = webPartManager;
			m_webParts = webPartManager.WebParts;
			m_index = -1;
		}

		bool IEnumerator.MoveNext()
		{
			for (int i = m_index + 1; i < m_webParts.Count; i++)
			{
				if (m_webParts[i].IsClosed)
				{
					m_index = i;
					return true;
				}
			}
			return false;
		}

		void IEnumerator.Reset()
		{
			m_index = -1;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return new ClosedWebPartsEnumerator(m_webPartManager);
		}
	}

	internal struct CompressedWebPart
	{
		public System.Web.UI.WebControls.WebParts.WebPart m_part;

		public int m_index;

		public CompressedWebPart(System.Web.UI.WebControls.WebParts.WebPart part, int index)
		{
			m_part = part;
			m_index = index;
		}
	}

	internal class WebPartContextualInfoEx
	{
		public WebPartContextualInfo WebPartContextualInfo { get; set; }

		public bool InitiallyVisible { get; set; }
	}

	internal class WebPartOrderComparer : IComparer
	{
		public int Compare(object x, object y)
		{
			return ((System.Web.UI.WebControls.WebParts.WebPart)x).ZoneIndex - ((System.Web.UI.WebControls.WebParts.WebPart)y).ZoneIndex;
		}
	}

	internal enum Deserializer
	{
		XmlDeserializer,
		MicrosoftWebDesigner
	}

	internal class BaseWebPart : WebPart
	{
	}

	private const string WebPartPageScriptKey = "WebPartPageScript";

	private const string WPSCScriptBlock = "WPSCScriptBlock";

	private const string DdscConnectionXml = "DdscConnectionXml";

	internal const string DisplayCommunicationError = "MSO_DisplayCommError";

	private const string OldPartLabel = "oldpart";

	private const string OldPartIdLabel = "oldpartID";

	internal const string WikiZone_ID = "wpz";

	internal const string WikiZoneWebPartStorageIdFieldName = "_wpcmWpid";

	internal const string Javascript = "javascript:";

	internal const string JavascriptLayoutQualifier = "javascript:MSOLayout_";

	internal const string WebPartPageQualifier = "MSOWebPartPage_";

	internal const string SPWebPartManagerQualifier = "MSOSPWebPartManager_";

	internal const string LayoutQualifier = "MSOLayout_";

	internal const string OpenMenuFunctionName = "OpenWebPartMenu";

	internal const string OpenMenuFromChildLinkFunctionName = "OpenWebPartMenuFromLink";

	internal const string SetModeFunctionName = "MSOMode_SetMode";

	internal const string MinimizeRestoreFunctionName = "MSOLayout_MinimizeRestore";

	internal const string MinimizeRestoreToolPartFunctionName = "javascript:MSOLayout_MinimizeRestoreToolPart";

	internal const string RemoveFunctionName = "MSOLayout_RemoveWebPart";

	internal const string DownLevelSuffix = "DownLevel";

	internal const string ToggleLayoutFunctionName = "MSOLayout_ToggleLayoutMode";

	internal const string DesignViewFieldName = "MSOLayout_InDesignMode";

	internal const string _layoutChangesFieldName = "MSOLayout_LayoutChanges";

	internal const string _displayModeFieldName = "MSOSPWebPartManager_DisplayModeName";

	internal const string _oldDisplayModeFieldName = "MSOSPWebPartManager_OldDisplayModeName";

	internal const string _oldSelectedStorageKeyFieldName = "MSOSPWebPartManager_OldSelectedStorageKeyName";

	private const string _displayModeURLParam = "DisplayMode";

	internal const string _startWebPartEditingFieldName = "MSOSPWebPartManager_StartWebPartEditingName";

	internal const string _endWebPartEditingFieldName = "MSOSPWebPartManager_EndWebPartEditing";

	private const string _exitingDesignModeFieldName = "MSOSPWebPartManager_ExitingDesignMode";

	private const string ToolPaneViewParam = "ToolPaneView";

	private const string _restoreDefaultsFieldName = "MSOWebPartPage_RestorePageDefault";

	internal const string WebPartDataOriginKey = "WebPartDataOrigin";

	internal const string RemoveOnClickPrefix = "javascript:MSOLayout_RemoveWebPart(";

	internal const string RemoveOnClickDownLevelPrefix = "javascript:MSOLayout_RemoveWebPartDownLevel(";

	internal const string RemoveOnClickSuffix = ")";

	internal const string ShowErrorDetails = "javascript:MSOLayout_ShowErrorDetails()";

	internal const string HideErrorDetails = "javascript:MSOLayout_HideErrorDetails()";

	private const string WebPartComponentsVarName = "_spWebPartComponents";

	private static Guid refactorRegisterRibbonTabsKillSwitch;

	private SPWebPartConnectionCollection m_spStaticConnections;

	private SPWebPartConnectionCollection m_spDynamicConnections;

	private SPWebPartConnectionCollection m_spWebPartConnections;

	private IDictionary m_providerConnectionPointsCache;

	private IDictionary m_consumerConnectionPointsCache;

	private string m_clientConnectionXml;

	private bool m_hasDataChanged;

	private SPWeb m_web;

	private int _wpid;

	[ThreadStatic]
	private static Hashtable temp;

	private SPWeb _rootWeb;

	private bool _rootWebAccessDenied;

	private SharePointDataProvider _dataProvider;

	private IDictionary m_outsideZoneWebPartsHash;

	private ArrayList m_insideAndOutsideZoneWebParts;

	private ArrayList m_connectionWebParts;

	private IDictionary _webPartInterfaceGroups;

	internal ArrayList _webPartZones;

	private string _connectionError = string.Empty;

	internal ConnectionDesigner ConnectionDesigner;

	private bool _hasInZoneConnectibleParts;

	private bool _validZonesForSettings;

	private bool _validZonesAvailableAdd;

	private bool _validZonesAvailableLayout;

	private bool _validZonesAvailableEdit;

	private bool _validSwitchModes;

	private bool _zonePropertiesChecked;

	private bool _allowGlobalCatalogSet;

	private bool _allowGlobalCatalog;

	private ConnectionRuntime _connectionsRuntime;

	private ArrayList _v2Connections;

	private bool _v2ConnectionsLoaded;

	private bool _forWpRender;

	internal static string PostbackSourceFieldName;

	private static AssemblyName[] SharepointAssemblyNames;

	internal static string _sharedFieldName;

	internal string ErrorMessage = string.Empty;

	internal bool WebPartMenuRendered;

	internal bool HeaderPartMenuRendered;

	private BoolTriState _isContextCurrentValid;

	private bool _disableMenus;

	private bool _downLevelRender;

	private BrowserType _currentBrowser = BrowserType.None;

	private bool _isIEBrowser;

	private Guid _explicitStorageKey = Guid.Empty;

	private BoolTriState _inDesignModeFormField;

	internal static IRuntimeFilter RuntimeFilter;

	private static string s_runtimeFilterInitErrorString;

	private SafeForScriptingManager m_safeForScriptingManager;

	private SPWebPartManager m_rawWebPartManager;

	private IDictionary _displayTitles;

	private IDictionary _displayTitlesForToolTip;

	private bool _allowCreateDisplayTitles;

	private bool _pageInitComplete;

	private SPAttachedProperties m_attachedProperties;

	internal SPWebPartCollectionInitialState m_initialState;

	private string m_requestedFileHash;

	private SPFileLevel m_fileLevel;

	private Guid m_docId;

	private WebPartDataSet m_webPartDataSet;

	private object[,] m_connectionDataList;

	private IServerDocumentDesigner _documentDesigner;

	private List<CompressedWebPart> m_compressedWebPartsToSave;

	private int m_personalizationCount;

	private Uri m_fullUrl;

	private PersonalizationScope m_personalizationScope;

	private UserMode m_userMode;

	private WebPart.SaveWebPartCallback m_saveWebPartCallback;

	private SPLimitedWebPartManager m_limitedWebPartManager;

	private static SPWebPartManager m_staticWebPartManager;

	private bool m_onPage;

	private bool m_partsCreated;

	private bool m_isValid;

	private HybridDictionary m_registeredWebParts;

	private HybridDictionary m_registeredWebPartIds;

	private ArrayList m_closedWebParts;

	private int m_closedWebPartCount;

	private bool m_uninitalizedClosedWebParts;

	private IList m_unauthorizedWebParts;

	private bool m_authorizationFilterRun;

	private SPLimitedWebPartManager m_wpm;

	private StringBuilder m_textBlocks;

	private string[] m_webPartZoneIds;

	private static WebPartDisplayMode m_gallerySearchDisplayMode;

	private static WebPartDisplayMode m_importDisplayMode;

	private static WebPartDisplayMode m_navigationDisplayMode;

	private static WebPartDisplayMode m_downLevelWebPartMenuDisplayMode;

	private static WebPartDisplayMode m_toolPaneErrorDisplayMode;

	private static WebPartDisplayMode m_extensibleViewDisplayMode;

	private static Hashtable __runtimeFilterStringsHashtable;

	private bool m_disableSafeControlsCheck;

	internal ToolPane toolPane;

	private SPWebPartConnectionCollection scoopedConnections;

	private List<string> brokenConnections;

	private bool m_spConnectionsLoadedFromDB;

	private string m_importedZoneId;

	internal WebPartDisplayMode m_pageDisplayMode;

	internal bool IsBasicPage;

	private ArrayList m_pendingChangesList;

	private WebPartDisplayMode _oldDisplayMode;

	private bool m_ignoreHiddenFieldDisplayModeValue;

	private Menu _defaultWebPartMenu;

	private SPWebPartCollection m_spWebParts;

	private Dictionary<System.Web.UI.WebControls.WebParts.WebPart, WebPartContextualInfoEx> m_contextualInfos;

	private Guid? _oldSelectedStorageKey;

	private bool? _startWebPartEditingHiddenFieldValue = null;

	private bool? _endWebPartEditingHiddenFieldValue = null;

	private bool? _exitingDesignModeHiddenFieldValue = null;

	private SPWebPartConnectionCollection _spIgnoredCrossPageConnections;

	private bool m_isSPWebPartConnectionsDirty;

	private bool m_openClosedPart;

	internal static string dataViewKey;

	private static Guid WebPartAddPermCheckKillSwitch;

	private Dictionary<string, string> m_webPartMobileAdapters;

	private bool m_useMobileZoneIndexSort;

	private List<System.Web.UI.WebControls.WebParts.WebPart>[] m_webPartsInMobilePage;

	private List<System.Web.UI.WebControls.WebParts.WebPart> m_AllWebPartsInMobilePage;

	private List<System.Web.UI.WebControls.WebParts.WebPart>[] m_closedWebPartsInMobilePage;

	public static WebPartDisplayMode GallerySearchDisplayMode => m_gallerySearchDisplayMode;

	public static WebPartDisplayMode ImportDisplayMode => m_importDisplayMode;

	public static WebPartDisplayMode NavigationDisplayMode => m_navigationDisplayMode;

	public static WebPartDisplayMode DownLevelWebPartMenuDisplayMode => m_downLevelWebPartMenuDisplayMode;

	public static WebPartDisplayMode ToolPaneErrorDisplayMode => m_toolPaneErrorDisplayMode;

	public static WebPartDisplayMode ExtensibleViewDisplayMode => m_extensibleViewDisplayMode;

	internal SPWebPartConnectionCollection ScoopedConnections
	{
		get
		{
			if (scoopedConnections == null)
			{
				scoopedConnections = new SPWebPartConnectionCollection();
			}
			return scoopedConnections;
		}
		set
		{
			scoopedConnections = value;
		}
	}

	internal List<string> BrokenConnections
	{
		get
		{
			if (brokenConnections == null)
			{
				brokenConnections = new List<string>();
			}
			return brokenConnections;
		}
	}

	internal bool ConnectionsLoadedFromDB => m_spConnectionsLoadedFromDB;

	internal string ImportedZoneId => m_importedZoneId;

	internal IList PendingChangesList
	{
		get
		{
			if (m_pendingChangesList == null)
			{
				m_pendingChangesList = new ArrayList();
			}
			return m_pendingChangesList;
		}
	}

	internal bool ForWebPartRender
	{
		get
		{
			return _forWpRender;
		}
		set
		{
			_forWpRender = value;
		}
	}

	internal static bool ShouldValidateWebPartProperties
	{
		get
		{
			bool result = true;
			object obj = SPThreadContext.Get("ShouldValidateWebPartProperties");
			if (obj != null && obj is bool)
			{
				result = (bool)obj;
			}
			return result;
		}
		set
		{
			if (temp == null)
			{
				temp = new Hashtable();
			}
			SPThreadContext.Set("ShouldValidateWebPartProperties", value);
		}
	}

	internal SafeForScriptingManager SafeForScriptingManager
	{
		get
		{
			if (m_safeForScriptingManager == null)
			{
				m_safeForScriptingManager = new SafeForScriptingManager(this);
			}
			return m_safeForScriptingManager;
		}
	}

	internal SPWebPartManager RawWebPartManager
	{
		get
		{
			if (m_rawWebPartManager == null)
			{
				m_initialState.Web.WebPartManager = null;
				m_rawWebPartManager = new SPWebPartManager(m_initialState);
				m_rawWebPartManager.LoadWebParts();
				SPWeb web = m_initialState.Web;
				SPWebPartManager webPartManager = (Web.WebPartManager = this);
				web.WebPartManager = webPartManager;
			}
			return m_rawWebPartManager;
		}
	}

	internal bool OnPage => m_onPage;

	internal SPUserStorageCollection LengthByUser => new SPUserStorageCollection(m_web, m_initialState.ServerRelativeUrl);

	internal WebPartDisplayMode OldDisplayMode
	{
		get
		{
			if (_oldDisplayMode == null)
			{
				if (SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOSPWebPartManager_OldDisplayModeName", SPRequestParameterSource.Form) != null)
				{
					string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "MSOSPWebPartManager_OldDisplayModeName", SPRequestParameterSource.Form);
					_oldDisplayMode = base.SupportedDisplayModes[value];
					_oldDisplayMode = FixupDisplayMode(_oldDisplayMode, value);
				}
				if (_oldDisplayMode == null)
				{
					_oldDisplayMode = WebPartManager.BrowseDisplayMode;
				}
			}
			return _oldDisplayMode;
		}
	}

	internal bool IgnoreHiddenFieldDisplayModeValue
	{
		get
		{
			return m_ignoreHiddenFieldDisplayModeValue;
		}
		set
		{
			m_ignoreHiddenFieldDisplayModeValue = value;
		}
	}

	public bool AuthorizationFilterEnabled => null != RuntimeFilter;

	public ICollection UnauthorizedWebParts
	{
		get
		{
			if (!AuthorizationFilterRun)
			{
				throw new InvalidOperationException(SPResource.GetString("UnauthorizedWebPartsUninitialized"));
			}
			return UnauthorizedWebPartsInternal;
		}
	}

	internal IList UnauthorizedWebPartsInternal
	{
		get
		{
			if (m_unauthorizedWebParts == null)
			{
				m_unauthorizedWebParts = new ArrayList();
			}
			return m_unauthorizedWebParts;
		}
		set
		{
			m_unauthorizedWebParts = value;
		}
	}

	internal bool AuthorizationFilterRun
	{
		get
		{
			return m_authorizationFilterRun;
		}
		set
		{
			m_authorizationFilterRun = value;
		}
	}

	internal IEnumerable ClosedWebParts
	{
		get
		{
			if (m_closedWebParts == null && m_uninitalizedClosedWebParts)
			{
				CreateWebPartsFromRowSetData(onlyInitializeClosedWebParts: true);
			}
			if (m_closedWebParts != null)
			{
				return m_closedWebParts;
			}
			return new ClosedWebPartsEnumerator(this);
		}
	}

	internal IEnumerable SupersetWebParts
	{
		get
		{
			if (!m_onPage)
			{
				return LimitedWebPartManager.WebParts;
			}
			return base.WebParts;
		}
	}

	private System.Web.UI.WebControls.WebParts.WebPart this[Guid storageKey]
	{
		get
		{
			foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in base.WebParts)
			{
				if (WSSProps.GetStorageKey(webPart, AttachedProperties).Equals(storageKey))
				{
					return webPart;
				}
			}
			throw new ArgumentOutOfRangeException();
		}
	}

	internal SPAttachedProperties AttachedProperties
	{
		get
		{
			if (m_attachedProperties == null)
			{
				m_attachedProperties = new SPAttachedProperties();
			}
			return m_attachedProperties;
		}
	}

	internal Uri FullUrl
	{
		get
		{
			if (null == m_fullUrl)
			{
				m_fullUrl = Web.GetFullUrlFromUrl(m_initialState.ServerRelativeUrl, includeQueryString: true, canonicalizeUrl: false);
			}
			return m_fullUrl;
		}
	}

	public string ServerRelativeUrl
	{
		get
		{
			if (m_initialState != null)
			{
				return m_initialState.ServerRelativeUrl;
			}
			return null;
		}
	}

	internal PersonalizationScope Scope => m_personalizationScope;

	internal bool CustomizationMode => m_userMode == UserMode.Customization;

	internal bool PersonalizationMode => m_userMode == UserMode.Personalization;

	internal bool ViewMode
	{
		get
		{
			if ((CustomizationMode && !CanCustomizePages) || (PersonalizationMode && !CanPersonalizeWebParts))
			{
				return true;
			}
			return false;
		}
	}

	internal bool CanCustomizePages
	{
		get
		{
			if (m_initialState == null)
			{
				return false;
			}
			return m_initialState.CanCustomizePages;
		}
	}

	internal bool CanPersonalizeWebParts
	{
		get
		{
			if (m_initialState == null)
			{
				return false;
			}
			return m_initialState.CanPersonalizeWebParts;
		}
	}

	internal bool CanAddDeleteWebParts
	{
		get
		{
			if (m_initialState == null)
			{
				return false;
			}
			return m_initialState.CanAddDeleteWebParts;
		}
	}

	internal List<CompressedWebPart> CompressedWebPartsToSave
	{
		get
		{
			if (m_compressedWebPartsToSave == null)
			{
				m_compressedWebPartsToSave = new List<CompressedWebPart>(m_webPartDataSet.Count);
			}
			return m_compressedWebPartsToSave;
		}
	}

	internal WebPart.SaveWebPartCallback SaveWebPartCallback
	{
		get
		{
			if (m_saveWebPartCallback == null)
			{
				m_saveWebPartCallback = SaveChanges;
			}
			return m_saveWebPartCallback;
		}
	}

	internal SPLimitedWebPartManager LimitedWebPartManager
	{
		get
		{
			ThrowIfManagerIsInvalid();
			if (m_limitedWebPartManager == null)
			{
				m_limitedWebPartManager = new SPLimitedWebPartManager(this);
				if (m_partsCreated)
				{
					foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in base.WebParts)
					{
						m_limitedWebPartManager.WebParts.Add(webPart);
					}
				}
				else
				{
					CreateWebPartsFromRowSetData(onlyInitializeClosedWebParts: false);
				}
			}
			return m_limitedWebPartManager;
		}
	}

	internal string ConnectionError
	{
		get
		{
			return _connectionError;
		}
		set
		{
			_connectionError = value;
		}
	}

	internal bool HasInZoneConnectibleParts => _hasInZoneConnectibleParts;

	public bool HasPersonalizedParts => m_personalizationCount > 0;

	internal int NextWebPartId => ++_wpid;

	internal bool ValidZonesForSettings
	{
		get
		{
			if (!_zonePropertiesChecked)
			{
				CheckValidZones();
			}
			return _validZonesForSettings;
		}
	}

	internal bool ValidZonesAvailableAdd
	{
		get
		{
			if (!_zonePropertiesChecked)
			{
				CheckValidZones();
			}
			return _validZonesAvailableAdd;
		}
	}

	internal bool ValidZonesAvailableLayout
	{
		get
		{
			if (!_zonePropertiesChecked)
			{
				CheckValidZones();
			}
			return _validZonesAvailableLayout;
		}
	}

	internal bool ValidZonesAvailableEdit
	{
		get
		{
			if (!_zonePropertiesChecked)
			{
				CheckValidZones();
			}
			return _validZonesAvailableEdit;
		}
	}

	internal bool ValidSwitchModes
	{
		get
		{
			if (!_zonePropertiesChecked)
			{
				CheckValidZones();
			}
			return _validSwitchModes;
		}
	}

	internal bool ShowLayoutCanvas
	{
		get
		{
			if (InDesignMode)
			{
				return !DownLevelRender;
			}
			return false;
		}
	}

	internal Menu DefaultWebPartMenu
	{
		get
		{
			if (_defaultWebPartMenu == null)
			{
				_defaultWebPartMenu = GetDefaultWebPartMenu(null);
				_defaultWebPartMenu.IsWebPartPageDefaultMenu = true;
			}
			return _defaultWebPartMenu;
		}
	}

	internal SPWebPartCollection SPWebParts
	{
		get
		{
			ThrowIfManagerIsInvalid();
			if (m_spWebParts == null)
			{
				m_initialState.WebPartManager = this;
				m_spWebParts = new SPWebPartCollection(m_initialState);
			}
			return m_spWebParts;
		}
	}

	internal ArrayList WebPartZones => _webPartZones;

	internal string[] WebPartZoneIds
	{
		get
		{
			if (m_webPartZoneIds == null)
			{
				object pvarZoneIds = null;
				if (Web != null && Web.Request != null && ServerRelativeUrl != null)
				{
					try
					{
						Web.Request.GetZoneIds(Web.Url, Web.GetWebRelativeUrlFromUrl(ServerRelativeUrl), out pvarZoneIds);
					}
					catch (SPException)
					{
						ULS.SendTraceTag(926430817u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Could not retrieve webpart zone IDs.");
						throw;
					}
				}
				m_webPartZoneIds = pvarZoneIds as string[];
			}
			return m_webPartZoneIds;
		}
	}

	internal string RequestedFileHash => m_requestedFileHash;

	internal SPFileLevel FileLevel => m_fileLevel;

	internal Guid DocId => m_docId;

	internal SPWeb Web
	{
		get
		{
			if (m_web == null)
			{
				if (!IsContextCurrentValid)
				{
					throw new InvalidOperationException();
				}
				if (Context != null)
				{
					m_web = SPControl.GetContextWeb(Context);
				}
			}
			if (m_web == null || m_web.IsClosed)
			{
				throw new SPException(SPResource.GetString("SPWebIsClosed"));
			}
			return m_web;
		}
	}

	internal SPWeb RootWeb
	{
		get
		{
			if (_rootWeb == null && !_rootWebAccessDenied)
			{
				if (Web.IsRootWeb)
				{
					_rootWeb = Web;
				}
				else
				{
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						try
						{
							_rootWeb = Web.Site.OpenWeb("");
						}
						catch (UnauthorizedAccessException)
						{
							_rootWebAccessDenied = true;
							_rootWeb = null;
						}
					}
				}
			}
			return _rootWeb;
		}
	}

	internal int ClosedWebPartCount => m_closedWebPartCount;

	internal bool DisableSafeControlsCheck
	{
		get
		{
			return m_disableSafeControlsCheck;
		}
		set
		{
			m_disableSafeControlsCheck = value;
		}
	}

	internal WebPartManagerInternals ManagerInternals => base.Internals;

	internal string CrossPageQueryString
	{
		get
		{
			try
			{
				string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "XPage");
				if (value != null)
				{
					return value;
				}
			}
			catch
			{
			}
			return string.Empty;
		}
	}

	internal string AspCrossPageQueryString
	{
		get
		{
			try
			{
				string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "AspXPage");
				if (value != null)
				{
					return value;
				}
			}
			catch
			{
			}
			return string.Empty;
		}
	}

	internal bool DisableConnectionsMenus
	{
		get
		{
			return _disableMenus;
		}
		set
		{
			_disableMenus = value;
		}
	}

	internal bool AllowGlobalCatalog
	{
		get
		{
			if (!_allowGlobalCatalogSet)
			{
				try
				{
					if (SearchAWS.LibraryUrl != null)
					{
						if (toolPane == null || !toolPane.InCustomToolPane)
						{
							_allowGlobalCatalog = Web.AllowGlobalCatalog;
						}
						else
						{
							_allowGlobalCatalog = Web.Site.WebApplication.AllowAccessToWebPartCatalog;
						}
					}
					else
					{
						_allowGlobalCatalog = false;
					}
				}
				catch
				{
					_allowGlobalCatalog = false;
				}
				finally
				{
					_allowGlobalCatalogSet = true;
				}
			}
			return _allowGlobalCatalog;
		}
	}

	internal bool IsContextCurrentValid
	{
		get
		{
			if (_isContextCurrentValid == BoolTriState.Null)
			{
				_isContextCurrentValid = ((HttpContext.Current != null) ? BoolTriState.True : BoolTriState.False);
			}
			return _isContextCurrentValid == BoolTriState.True;
		}
	}

	internal bool InDesignMode
	{
		get
		{
			if (_inDesignModeFormField == BoolTriState.Null)
			{
				_inDesignModeFormField = ((IsContextCurrentValid && (SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOLayout_InDesignMode", SPRequestParameterSource.Form) == "1" || DisplayMode == WebPartManager.DesignDisplayMode)) ? BoolTriState.True : BoolTriState.False);
			}
			if (_inDesignModeFormField != BoolTriState.True || DisplayMode == WebPartManager.BrowseDisplayMode)
			{
				if (toolPane != null)
				{
					return toolPane.NeedLayoutCanvas;
				}
				return false;
			}
			return true;
		}
	}

	private string LayoutChanges
	{
		get
		{
			if (!IsContextCurrentValid)
			{
				return string.Empty;
			}
			return SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOLayout_LayoutChanges", SPRequestParameterSource.Form);
		}
	}

	internal bool RestorePageDefaults
	{
		get
		{
			if (IsContextCurrentValid)
			{
				return SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOWebPartPage_RestorePageDefault", SPRequestParameterSource.Form) == "true";
			}
			return false;
		}
	}

	internal bool RestorePartDefaults
	{
		get
		{
			if (!IsContextCurrentValid || SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSO_RestoreSettings", SPRequestParameterSource.Form) == null || !(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSO_RestoreSettings", SPRequestParameterSource.Form) != "0"))
			{
				return false;
			}
			return true;
		}
	}

	internal string RestorePartDefaultsPartID => SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSO_RestoreSettings", SPRequestParameterSource.Form);

	internal Guid ExplicitStorageKey => _explicitStorageKey;

	internal SharePointDataProvider SharePointDataProvider
	{
		get
		{
			if (_dataProvider == null)
			{
				_dataProvider = new SharePointDataProvider();
			}
			return _dataProvider;
		}
	}

	internal bool DownLevelRender => _downLevelRender;

	internal BrowserType BrowserType => _currentBrowser;

	internal bool IE50UpRender
	{
		get
		{
			if (_isIEBrowser)
			{
				return _currentBrowser != BrowserType.Type3;
			}
			return false;
		}
	}

	internal Dictionary<System.Web.UI.WebControls.WebParts.WebPart, WebPartContextualInfoEx> WebPartContextualInfos
	{
		get
		{
			if (m_contextualInfos == null)
			{
				m_contextualInfos = new Dictionary<System.Web.UI.WebControls.WebParts.WebPart, WebPartContextualInfoEx>();
			}
			return m_contextualInfos;
		}
	}

	internal Guid OldSelectedStorageKey
	{
		get
		{
			if (!_oldSelectedStorageKey.HasValue)
			{
				_oldSelectedStorageKey = SPRequestParameterUtility.TryGetValue<Guid?>(HttpContext.Current.Request, "MSOSPWebPartManager_OldSelectedStorageKeyName", SPRequestParameterSource.Form) ?? Guid.Empty;
			}
			return _oldSelectedStorageKey.Value;
		}
	}

	internal bool StartWebPartEditingHiddenFieldValue
	{
		get
		{
			if (!_startWebPartEditingHiddenFieldValue.HasValue)
			{
				_startWebPartEditingHiddenFieldValue = SPRequestParameterUtility.TryGetValue<bool?>(HttpContext.Current.Request, "MSOSPWebPartManager_StartWebPartEditingName", SPRequestParameterSource.Form) ?? false;
			}
			return _startWebPartEditingHiddenFieldValue.Value;
		}
	}

	internal bool EndWebPartEditingHiddenFieldValue
	{
		get
		{
			if (!_endWebPartEditingHiddenFieldValue.HasValue)
			{
				_endWebPartEditingHiddenFieldValue = SPRequestParameterUtility.TryGetValue<bool?>(HttpContext.Current.Request, "MSOSPWebPartManager_EndWebPartEditing", SPRequestParameterSource.Form) ?? false;
			}
			return _endWebPartEditingHiddenFieldValue.Value;
		}
	}

	internal bool ExitingDesignModeHiddenFieldValue
	{
		get
		{
			if (!_exitingDesignModeHiddenFieldValue.HasValue)
			{
				_exitingDesignModeHiddenFieldValue = SPRequestParameterUtility.TryGetValue<bool?>(HttpContext.Current.Request, "MSOSPWebPartManager_ExitingDesignMode", SPRequestParameterSource.Form) ?? false;
			}
			return _exitingDesignModeHiddenFieldValue.Value;
		}
	}

	private System.Web.UI.WebControls.WebParts.WebPart OldSelectedWebPart
	{
		get
		{
			System.Web.UI.WebControls.WebParts.WebPart result = null;
			if (!Utility.CheckForCustomToolpane(Page))
			{
				if (ForWebPartRender)
				{
					if (base.WebParts.Count > 0)
					{
						result = base.WebParts[0];
					}
				}
				else
				{
					_ = OldSelectedStorageKey;
					result = FindWebPartByStorageKey(OldSelectedStorageKey.ToString("B"));
				}
			}
			return result;
		}
	}

	private ArrayList InsideAndOutsideZoneWebParts
	{
		get
		{
			if (m_insideAndOutsideZoneWebParts == null)
			{
				m_insideAndOutsideZoneWebParts = new ArrayList();
				foreach (System.Web.UI.WebControls.WebParts.WebPart supersetWebPart in SupersetWebParts)
				{
					m_insideAndOutsideZoneWebParts.Add(supersetWebPart);
				}
				if (m_onPage)
				{
					foreach (System.Web.UI.WebControls.WebParts.WebPart value in OutsideZoneWebPartsHash.Values)
					{
						if (!m_insideAndOutsideZoneWebParts.Contains(value))
						{
							m_insideAndOutsideZoneWebParts.Add(value);
						}
					}
				}
			}
			return m_insideAndOutsideZoneWebParts;
		}
	}

	internal ArrayList ConnectionWebParts
	{
		get
		{
			if (m_connectionWebParts == null)
			{
				m_connectionWebParts = new ArrayList();
				foreach (System.Web.UI.WebControls.WebParts.WebPart insideAndOutsideZoneWebPart in InsideAndOutsideZoneWebParts)
				{
					if (!insideAndOutsideZoneWebPart.IsClosed)
					{
						m_connectionWebParts.Add(insideAndOutsideZoneWebPart);
					}
				}
			}
			return m_connectionWebParts;
		}
	}

	private IDictionary OutsideZoneWebPartsHash
	{
		get
		{
			if (m_outsideZoneWebPartsHash == null)
			{
				m_outsideZoneWebPartsHash = new HybridDictionary();
			}
			if (m_onPage && !SPStaticConnections.IsReadOnly && !SPDynamicConnections.IsReadOnly)
			{
				foreach (SPWebPartConnection sPWebPartConnection in SPWebPartConnections)
				{
					if (!string.IsNullOrEmpty(sPWebPartConnection.ProviderID) && base.WebParts[sPWebPartConnection.ProviderID] == null && !sPWebPartConnection.IsProviderCrossPageProxy)
					{
						System.Web.UI.WebControls.WebParts.WebPart webPart = FindOutsideZoneWebPartByID(sPWebPartConnection.ProviderID);
						if (webPart != null && m_outsideZoneWebPartsHash[webPart.ID] == null)
						{
							m_outsideZoneWebPartsHash.Add(webPart.ID, webPart);
						}
					}
					if (!string.IsNullOrEmpty(sPWebPartConnection.ConsumerID) && base.WebParts[sPWebPartConnection.ConsumerID] == null && !sPWebPartConnection.IsConsumerCrossPageProxy)
					{
						System.Web.UI.WebControls.WebParts.WebPart webPart2 = FindOutsideZoneWebPartByID(sPWebPartConnection.ConsumerID);
						if (webPart2 != null && m_outsideZoneWebPartsHash[webPart2.ID] == null)
						{
							m_outsideZoneWebPartsHash.Add(webPart2.ID, webPart2);
						}
					}
				}
			}
			return m_outsideZoneWebPartsHash;
		}
	}

	protected override bool IsCustomPersonalizationStateDirty
	{
		get
		{
			if (m_hasDataChanged)
			{
				return base.IsCustomPersonalizationStateDirty;
			}
			return false;
		}
	}

	internal ConnectionRuntime ConnectionRuntime
	{
		get
		{
			if (_connectionsRuntime == null)
			{
				_connectionsRuntime = new ConnectionRuntime(this);
			}
			return _connectionsRuntime;
		}
	}

	internal ArrayList V2Connections
	{
		get
		{
			if (_v2Connections == null || !_v2ConnectionsLoaded)
			{
				try
				{
					ConnectionRuntime.LoadConnections();
					_v2Connections = _connectionsRuntime.V2Connections;
					_v2ConnectionsLoaded = true;
				}
				catch (ConnectionFailedException)
				{
				}
				catch (ConnectionValidationException)
				{
				}
			}
			return _v2Connections;
		}
	}

	internal WebPartConnectionCollection AspConnections => base.Connections;

	internal WebPartConnectionCollection AspStaticConnections => base.StaticConnections;

	internal WebPartConnectionCollection AspDynamicConnections => base.DynamicConnections;

	[DefaultValue(null)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[MergableProperty(false)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	public SPWebPartConnectionCollection SPWebPartConnections
	{
		get
		{
			if (m_spWebPartConnections == null)
			{
				m_spWebPartConnections = new SPWebPartConnectionCollection(this);
			}
			if (m_spConnectionsLoadedFromDB && m_isSPWebPartConnectionsDirty)
			{
				m_spWebPartConnections = new SPWebPartConnectionCollection(this);
				if (m_spStaticConnections != null)
				{
					foreach (SPWebPartConnection sPStaticConnection in SPStaticConnections)
					{
						if (!SPConnectionDeleted(sPStaticConnection))
						{
							m_spWebPartConnections.Add(sPStaticConnection);
						}
					}
				}
				if (m_spDynamicConnections != null)
				{
					foreach (SPWebPartConnection sPDynamicConnection in SPDynamicConnections)
					{
						if (!SPConnectionDeleted(sPDynamicConnection))
						{
							m_spWebPartConnections.Add(sPDynamicConnection);
						}
					}
				}
				m_spWebPartConnections.SetReadOnlyExceptionKey("SPWebPartConnections");
				SetIsWebPartConnectionsDirty(isDirty: false);
			}
			return m_spWebPartConnections;
		}
	}

	internal SPWebPartConnectionCollection SPIgnoredCrossPageConnections
	{
		get
		{
			if (_spIgnoredCrossPageConnections == null)
			{
				_spIgnoredCrossPageConnections = new SPWebPartConnectionCollection(this);
			}
			return _spIgnoredCrossPageConnections;
		}
	}

	internal SPWebPartConnectionCollection SPStaticConnections
	{
		get
		{
			if (m_spStaticConnections == null)
			{
				m_spStaticConnections = new SPWebPartConnectionCollection(this);
			}
			return m_spStaticConnections;
		}
	}

	internal SPWebPartConnectionCollection SPDynamicConnections
	{
		get
		{
			if (m_spDynamicConnections == null)
			{
				m_spDynamicConnections = new SPWebPartConnectionCollection(this);
			}
			return m_spDynamicConnections;
		}
	}

	private bool CanPreLoadWebParts
	{
		get
		{
			if (m_registeredWebParts == null && m_webPartDataSet.Count == 1 && m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase)
			{
				Guid webPartTypeID = ((WebPartResultSet)m_webPartDataSet).WebPartTypeID;
				if (webPartTypeID == SPWebPartReflectionHelper.GetWebPartTypeID(typeof(XsltListViewWebPart)) || webPartTypeID == SPWebPartReflectionHelper.GetWebPartTypeID(typeof(ListFormWebPart)))
				{
					return true;
				}
			}
			return false;
		}
	}

	internal static ArrayList RuntimeFilterStrings
	{
		get
		{
			if (RuntimeFilter == null)
			{
				return null;
			}
			ArrayList arrayList = (ArrayList)__runtimeFilterStringsHashtable[CultureInfo.CurrentUICulture.LCID];
			if (arrayList != null)
			{
				return arrayList;
			}
			try
			{
				arrayList = RuntimeFilter.InitializeStrings(CultureInfo.CurrentUICulture);
			}
			catch
			{
			}
			if (!(RuntimeFilter is IRuntimeFilter2))
			{
				if (arrayList == null || arrayList.Count != 4 || arrayList[0] == null || arrayList[1] == null || arrayList[2] == null || arrayList[3] == null)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidInitializeStrings"));
				}
			}
			else if (arrayList == null || arrayList.Count != 1 || arrayList[0] == null)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidInitializeStrings"));
			}
			__runtimeFilterStringsHashtable[CultureInfo.CurrentUICulture.LCID] = arrayList;
			return arrayList;
		}
	}

	internal bool CustomToolPaneShowing => toolPane != null && toolPane.InCustomToolPane;

	internal IList<System.Web.UI.WebControls.WebParts.WebPart> WebPartsInMobilePage
	{
		get
		{
			List<System.Web.UI.WebControls.WebParts.WebPart> list = null;
			if (m_webPartsInMobilePage != null)
			{
				list = new List<System.Web.UI.WebControls.WebParts.WebPart>();
				List<System.Web.UI.WebControls.WebParts.WebPart>[] webPartsInMobilePage = m_webPartsInMobilePage;
				foreach (List<System.Web.UI.WebControls.WebParts.WebPart> list2 in webPartsInMobilePage)
				{
					if (list2 != null && list2.Count != 0)
					{
						if (!m_useMobileZoneIndexSort)
						{
							list2.Sort(new WebPartZoneIndexComparer());
						}
						list.AddRange(list2);
					}
				}
			}
			if (m_useMobileZoneIndexSort)
			{
				WebPartMobileZoneIndexComparer comparer = new WebPartMobileZoneIndexComparer((uint)list.Count, AttachedProperties);
				list.Sort(comparer);
			}
			return list;
		}
	}

	internal IList<System.Web.UI.WebControls.WebParts.WebPart> AllWebPartsInMobilePage
	{
		get
		{
			List<System.Web.UI.WebControls.WebParts.WebPart> list = null;
			if (m_AllWebPartsInMobilePage == null)
			{
				if (m_webPartsInMobilePage != null && m_closedWebPartsInMobilePage != null)
				{
					list = new List<System.Web.UI.WebControls.WebParts.WebPart>();
					List<System.Web.UI.WebControls.WebParts.WebPart>[] webPartsInMobilePage = m_webPartsInMobilePage;
					foreach (List<System.Web.UI.WebControls.WebParts.WebPart> list2 in webPartsInMobilePage)
					{
						if (list2 != null && list2.Count != 0)
						{
							list.AddRange(list2);
						}
					}
					List<System.Web.UI.WebControls.WebParts.WebPart>[] closedWebPartsInMobilePage = m_closedWebPartsInMobilePage;
					foreach (List<System.Web.UI.WebControls.WebParts.WebPart> list3 in closedWebPartsInMobilePage)
					{
						if (list3 != null && list3.Count != 0)
						{
							list.AddRange(list3);
						}
					}
				}
				m_AllWebPartsInMobilePage = list;
			}
			return m_AllWebPartsInMobilePage;
		}
	}

	internal IList<System.Web.UI.WebControls.WebParts.WebPart> ClosedWebPartsInMobilePage
	{
		get
		{
			List<System.Web.UI.WebControls.WebParts.WebPart> list = null;
			if (m_closedWebPartsInMobilePage != null)
			{
				list = new List<System.Web.UI.WebControls.WebParts.WebPart>();
				List<System.Web.UI.WebControls.WebParts.WebPart>[] closedWebPartsInMobilePage = m_closedWebPartsInMobilePage;
				foreach (List<System.Web.UI.WebControls.WebParts.WebPart> list2 in closedWebPartsInMobilePage)
				{
					if (list2 != null && list2.Count != 0)
					{
						list2.Sort(new WebPartZoneIndexComparer());
						list.AddRange(list2);
					}
				}
			}
			return list;
		}
	}

	static SPWebPartManager()
	{
		refactorRegisterRibbonTabsKillSwitch = new Guid("{47933329-1C90-4C07-A785-B07994C1BF46}");
		temp = null;
		PostbackSourceFieldName = "MSOWebPartPage_PostbackSource";
		SharepointAssemblyNames = new AssemblyName[4]
		{
			new AssemblyName("Microsoft.SharePoint, Version=12.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c"),
			new AssemblyName("Microsoft.SharePoint, Version=14.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c"),
			new AssemblyName("Microsoft.SharePoint, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c"),
			new AssemblyName("Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c")
		};
		_sharedFieldName = "MSOWebPartPage_Shared";
		m_gallerySearchDisplayMode = new GallerySearchToolPaneDisplayMode();
		m_importDisplayMode = new ImportToolPaneDisplayMode();
		m_navigationDisplayMode = new NavigationToolPaneDisplayMode();
		m_downLevelWebPartMenuDisplayMode = new DownLevelWebPartMenuToolPaneDisplayMode();
		m_toolPaneErrorDisplayMode = new ToolPaneErrorToolPaneDisplayMode();
		m_extensibleViewDisplayMode = new ExtensibleViewToolPaneDisplayMode();
		dataViewKey = SPUtilityInternal.VKEY_FPSEVer + "\\DataView";
		WebPartAddPermCheckKillSwitch = new Guid("c3e74644-5c63-489d-8fe2-76d461feec65");
		InitializeRuntimeFilter();
		if (HttpContext.Current != null)
		{
			HttpContext.Current.Items[Utility.IsThreadCultureSet] = null;
		}
	}

	public SPWebPartManager()
	{
		SPWebPartManagerCore(null);
	}

	internal SPWebPartManager(SPWebPartCollectionInitialState initialState)
	{
		SPWebPartManagerCore(initialState);
	}

	private void SPWebPartManagerCore(SPWebPartCollectionInitialState initialState)
	{
		HttpContext current = HttpContext.Current;
		bool flag = true;
		_webPartZones = new ArrayList();
		SPRequestModuleData sPRequestModuleData = null;
		m_staticWebPartManager = this;
		m_fullUrl = null;
		CheckAndLogRuntimeFilterInitError();
		if (initialState == null)
		{
			if (current != null && !SPRequestModule.IsExcludedPath(current.Request.CurrentExecutionFilePath))
			{
				sPRequestModuleData = SPRequestModuleData.GetRequestData(current, allowCreate: false);
			}
			if (sPRequestModuleData != null && sPRequestModuleData.RequestedFile != null)
			{
				initialState = sPRequestModuleData.RequestedFile.SPWebPartCollectionInitialState;
				m_requestedFileHash = sPRequestModuleData.RequestedFile.GetVirtualPathProviderFileHash(current, sPRequestModuleData);
				m_fileLevel = sPRequestModuleData.RequestedFile.Level;
				m_docId = sPRequestModuleData.RequestedFile.DocId;
				initialState = CheckForResetPersonalization(sPRequestModuleData, initialState);
				m_onPage = true;
			}
			flag = false;
		}
		if (initialState == null)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(current);
			Uri contextUri = SPAlternateUrl.ContextUri;
			initialState = new SPWebPartCollectionInitialState(contextWeb, contextUri, PageView.Default, 0, null, includeHidden: false, forRender: true, current);
		}
		m_initialState = initialState;
		if (current != null)
		{
			current.Items["WebPartDataOrigin"] = initialState.DataOrigin;
		}
		if (initialState.DataOrigin == WebPartDataOrigin.FromDataBase)
		{
			m_webPartDataSet = new WebPartResultSet(initialState.ResultSet, initialState.Count);
			if (!flag)
			{
				flag = CanPreLoadWebParts;
			}
		}
		else if (initialState.DataOrigin == WebPartDataOrigin.FromMarkup)
		{
			m_webPartDataSet = new WebPartMarkupDataSet(initialState.WebPartDataList, initialState.DocumentDesigner, initialState.WebPartUpdater);
			m_connectionDataList = initialState.ConnectionDataList;
		}
		m_web = initialState.Web;
		m_personalizationScope = ((PageView.Personal != initialState.PageView) ? PersonalizationScope.Shared : PersonalizationScope.User);
		m_userMode = initialState.InitialUserMode;
		m_web.WebPartManager = this;
		m_isValid = true;
		if (!m_onPage || !initialState.ForRender || current == null)
		{
			if (Page == null)
			{
				Utility.SplitUrl(initialState.ServerRelativeUrl, out var _, out var leafName);
				HttpRequest request = new HttpRequest(leafName, initialState.PageUrl.ToString(), null);
				HttpResponse response = new HttpResponse(new StringWriter(CultureInfo.InvariantCulture));
				HttpContext value = new HttpContext(request, response);
				Page page = new Page();
				new ReflectionPermission(ReflectionPermissionFlag.MemberAccess).Assert();
				try
				{
					FieldInfo field = typeof(Page).GetField("_context", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					field.SetValue(page, value);
					Page = page;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			m_limitedWebPartManager = new SPLimitedWebPartManager(this);
		}
		if (flag)
		{
			LoadWebParts();
		}
		else
		{
			InitializeScope();
		}
	}

	private static void CheckAndLogRuntimeFilterInitError()
	{
		string text = s_runtimeFilterInitErrorString;
		if (text != null)
		{
			string @string = WebPartPageResource.GetString("FailtoInitializeRuntimeFilterCriticalEvent", text);
			ULSEvent.eventULS6631.Send(@string);
			s_runtimeFilterInitErrorString = null;
		}
	}

	public override void Dispose()
	{
		base.Dispose();
		if (m_web != null && !m_web.IsClosed && m_web.IsOwnedByWebPartManager)
		{
			m_web.Dispose();
		}
		if (m_rawWebPartManager != null)
		{
			m_rawWebPartManager.Dispose();
		}
		m_isValid = false;
	}

	internal static SPWebPartManager GetCurrent()
	{
		return m_staticWebPartManager;
	}

	private WebPartType GetWebPartTypeFromDataSet(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException();
		}
		int index = m_webPartDataSet.Index;
		WebPartType result = WebPartType.Shared;
		Guid storageKey = WSSProps.GetStorageKey(webPart, AttachedProperties);
		m_webPartDataSet.Index = 0;
		while (m_webPartDataSet.Index < m_webPartDataSet.Count)
		{
			if (storageKey.Equals(m_webPartDataSet.StorageKey))
			{
				result = m_webPartDataSet.WebPartType;
				break;
			}
			m_webPartDataSet.Index++;
		}
		m_webPartDataSet.Index = index;
		return result;
	}

	internal static bool HasValidUrlDisplayModeParam(Page page, ref WebPartDisplayMode displayMode)
	{
		displayMode = WebPartManager.BrowseDisplayMode;
		try
		{
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "DisplayMode");
			if (value != null && !page.IsPostBack)
			{
				SPWebPartManager sPWebPartManager = WebPartManager.GetCurrentWebPartManager(page) as SPWebPartManager;
				WebPartDisplayMode paramDisplayMode = sPWebPartManager.SupportedDisplayModes[value];
				paramDisplayMode = FixupDisplayMode(paramDisplayMode, value);
				if (paramDisplayMode == WebPartManager.CatalogDisplayMode || paramDisplayMode == GallerySearchDisplayMode || paramDisplayMode == ImportDisplayMode || paramDisplayMode == WebPartManager.EditDisplayMode || paramDisplayMode == WebPartManager.DesignDisplayMode || paramDisplayMode == ExtensibleViewDisplayMode)
				{
					displayMode = paramDisplayMode;
					return true;
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
		return false;
	}

	internal static bool HasValidUrlParamView(Page page, ref WebPartDisplayMode displayMode)
	{
		displayMode = WebPartManager.BrowseDisplayMode;
		try
		{
			int? value = SPRequestParameterUtility.GetValue<int?>(HttpContext.Current.Request, "ToolPaneView");
			if (value.HasValue && !page.IsPostBack)
			{
				WebPartDisplayMode displayMode2 = ToolPane.conversionTable.GetDisplayMode((ToolPane.ToolPaneView)value.Value);
				if (displayMode2 == WebPartManager.CatalogDisplayMode || displayMode2 == GallerySearchDisplayMode || displayMode2 == ImportDisplayMode || displayMode2 == WebPartManager.EditDisplayMode || displayMode2 == ExtensibleViewDisplayMode)
				{
					displayMode = displayMode2;
					return true;
				}
			}
		}
		catch (FormatException)
		{
		}
		catch (OverflowException)
		{
		}
		return false;
	}

	private static WebPartDisplayMode FixupDisplayMode(WebPartDisplayMode paramDisplayMode, string displayModeNameField)
	{
		WebPartDisplayMode result = paramDisplayMode;
		if (paramDisplayMode == null)
		{
			if (displayModeNameField == "Edit")
			{
				result = WebPartManager.EditDisplayMode;
			}
			else if (displayModeNameField == "Catalog")
			{
				result = WebPartManager.CatalogDisplayMode;
			}
		}
		return result;
	}

	public WebPartDisplayMode GetDisplayMode()
	{
		WebPartDisplayMode displayMode = WebPartManager.BrowseDisplayMode;
		if (!HasValidUrlParamView(Page, ref displayMode) && !HasValidUrlDisplayModeParam(Page, ref displayMode))
		{
			if (SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOSPWebPartManager_DisplayModeName", SPRequestParameterSource.Form) != null && !IgnoreHiddenFieldDisplayModeValue)
			{
				string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOSPWebPartManager_DisplayModeName", SPRequestParameterSource.Form);
				displayMode = base.SupportedDisplayModes[value];
				displayMode = FixupDisplayMode(displayMode, value);
				if (displayMode == null)
				{
					displayMode = WebPartManager.BrowseDisplayMode;
				}
			}
			else if (SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOTlPn_View", SPRequestParameterSource.Form) != null && !IgnoreHiddenFieldDisplayModeValue)
			{
				try
				{
					ToolPane.ToolPaneView toolPaneView = (ToolPane.ToolPaneView)Enum.Parse(typeof(ToolPane.ToolPaneView), SPRequestParameterUtility.GetValue<string>(Context.Request, "MSOTlPn_View", SPRequestParameterSource.Form));
					if (!Enum.IsDefined(typeof(ToolPane.ToolPaneView), toolPaneView))
					{
						toolPaneView = ToolPane.ToolPaneView.Closed;
					}
					displayMode = ToolPane.conversionTable.GetDisplayMode(toolPaneView);
				}
				catch (ArgumentException)
				{
				}
			}
		}
		displayMode = GetChangedDisplayModeIfDesignViewFieldSet(Page, displayMode);
		if (!ToolPane.AllowDisplayModeForPage(Page, displayMode))
		{
			displayMode = WebPartManager.BrowseDisplayMode;
		}
		return displayMode;
	}

	internal static WebPartDisplayMode GetChangedDisplayModeIfDesignViewFieldSet(Page page, WebPartDisplayMode inputDisplayMode)
	{
		WebPartManager.GetCurrentWebPartManager(page);
		WebPartDisplayMode webPartDisplayMode = inputDisplayMode;
		if (webPartDisplayMode == WebPartManager.BrowseDisplayMode && SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOLayout_InDesignMode", SPRequestParameterSource.Form) != null && SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOLayout_InDesignMode", SPRequestParameterSource.Form) == "1")
		{
			webPartDisplayMode = WebPartManager.DesignDisplayMode;
		}
		return webPartDisplayMode;
	}

	public static string ReplaceTokens(HttpContext context, SPWeb web, System.Web.UI.WebControls.WebParts.WebPart webPart, string input)
	{
		return ReplaceTokens(context, web, webPart, input, null, minimalTokens: false, ReplacementTokensEncoding.None);
	}

	internal static string ReplaceTokens(HttpContext context, SPWeb web, System.Web.UI.WebControls.WebParts.WebPart webPart, string input, ReplacementTokens.ITokenLookup tokenLookup, bool minimalTokens, ReplacementTokensEncoding replacementTokenEncoding)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (input == null)
		{
			return "";
		}
		int currentIndex = input.IndexOf("_");
		if (currentIndex == -1)
		{
			return input;
		}
		int nextIndex = input.IndexOf("_", currentIndex + 1);
		if (nextIndex == -1)
		{
			return input;
		}
		StringBuilder stringBuilder = new StringBuilder("");
		if (currentIndex > 0)
		{
			stringBuilder.Append(input.Substring(0, currentIndex));
		}
		while (nextIndex != -1)
		{
			string text = input.Substring(currentIndex + 1, nextIndex - currentIndex - 1);
			bool flag = false;
			switch (text)
			{
			case "WPID":
				flag = AppendToken(stringBuilder, replacementTokenEncoding, webPart.ID);
				break;
			case "WPQ":
				flag = AppendToken(stringBuilder, replacementTokenEncoding, GetQualifier(webPart));
				break;
			case "WebLocaleId":
				flag = web == null || web.IsClosed || AppendToken(stringBuilder, replacementTokenEncoding, web.Language.ToString(CultureInfo.InvariantCulture));
				break;
			}
			if (!flag && !minimalTokens)
			{
				switch (text)
				{
				case "WPR":
					flag = AppendToken(stringBuilder, replacementTokenEncoding, GetClassResourcePath(web, webPart.GetType()));
					break;
				case "WPSRR":
					flag = AppendToken(stringBuilder, replacementTokenEncoding, GetServerRelativeClassResourcePath(web, webPart.GetType()));
					break;
				case "LogonUser":
				{
					string tokenValue = ((context != null && context.Request != null && context.Request.ServerVariables != null) ? context.Request.ServerVariables["LOGON_USER"] : string.Empty);
					flag = AppendToken(stringBuilder, replacementTokenEncoding, tokenValue);
					break;
				}
				}
			}
			if (!flag && tokenLookup != null && tokenLookup.LookupToken(text, out var value))
			{
				flag = AppendToken(stringBuilder, replacementTokenEncoding, value);
			}
			if (!flag)
			{
				stringBuilder.Append(input.Substring(currentIndex, nextIndex - currentIndex));
				AdvanceIndices(input, stringBuilder, ref currentIndex, ref nextIndex, 0);
				continue;
			}
			AdvanceIndices(input, stringBuilder, ref currentIndex, ref nextIndex, 1);
			if (nextIndex != -1)
			{
				if (nextIndex - currentIndex - 1 > 0)
				{
					stringBuilder.Append(input.Substring(currentIndex + 1, nextIndex - currentIndex - 1));
				}
				AdvanceIndices(input, stringBuilder, ref currentIndex, ref nextIndex, 0);
			}
		}
		return stringBuilder.ToString();
	}

	private static bool AppendToken(StringBuilder output, ReplacementTokensEncoding tokenEncoding, string tokenValue)
	{
		switch (tokenEncoding)
		{
		case ReplacementTokensEncoding.EcmaScriptEncode:
			tokenValue = SPHttpUtility.EcmaScriptStringLiteralEncode(tokenValue);
			break;
		case ReplacementTokensEncoding.UrlKeyValueEncode:
			tokenValue = SPHttpUtility.UrlKeyValueEncode(tokenValue);
			break;
		}
		output.Append(tokenValue);
		return true;
	}

	public static string GetClassResourcePath(SPWeb web, Type webPartType)
	{
		string text = null;
		if (null == webPartType)
		{
			throw new ArgumentNullException("webPartType");
		}
		if (web == null)
		{
			return null;
		}
		return ClassResourcePathOfType(webPartType, web);
	}

	public static string GetServerRelativeClassResourcePath(SPWeb web, Type webPartType)
	{
		if (null == webPartType)
		{
			throw new ArgumentNullException("webPartType");
		}
		if (web == null)
		{
			return null;
		}
		string text = null;
		return ServerRelativeClassResourcePathOfType(webPartType, web);
	}

	internal static string GetClientName(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		return "varPart" + GetQualifier(webPart);
	}

	internal static string GetDomObjectID(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		return "WebPart" + GetQualifier(webPart);
	}

	internal static string GetQualifier(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart is WebPart)
		{
			WebPart webPart2 = webPart as WebPart;
			return webPart2._wpq;
		}
		return webPart.ClientID;
	}

	private static void AdvanceIndices(string input, StringBuilder output, ref int currentIndex, ref int nextIndex, int offset)
	{
		currentIndex = nextIndex;
		nextIndex = input.IndexOf("_", currentIndex + 1);
		if (nextIndex == -1 && currentIndex + offset < input.Length)
		{
			output.Append(input.Substring(currentIndex + offset));
		}
	}

	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	internal static string ClassResourcePathOfType(Type type, SPWeb web)
	{
		return web.Url + "/" + web.TypeCache[type, web.IsAppWeb, false].WebRelativeClassResourcePath;
	}

	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	internal static string WebRelativeClassResourcePathOfType(Type type, SPWeb web)
	{
		return web.TypeCache[type, web.IsAppWeb, false].WebRelativeClassResourcePath;
	}

	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	internal static string ServerRelativeClassResourcePathOfType(Type type, SPWeb web)
	{
		return web.GetServerRelativeUrlFromUrl(web.TypeCache[type, web.IsAppWeb, false].WebRelativeClassResourcePath);
	}

	internal HttpContext GetHttpContext()
	{
		return Context;
	}

	internal bool IsStartPage()
	{
		return DeltaPage.IsStartPage;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		_currentBrowser = Utility.GetBrowserType(HttpContext.Current);
		_downLevelRender = _currentBrowser != BrowserType.Type1 && Utility.GetBrowserTier(HttpContext.Current) > 2;
		_isIEBrowser = HttpContext.Current != null && Utility.BrowserIsIE(HttpContext.Current.Request.Browser);
		if (Page != null && !IsStartPage())
		{
			Page.InitComplete += OnPageInitComplete;
			Page.LoadComplete += OnPageLoadComplete;
			Page.PreRenderComplete += OnPagePreRenderComplete;
		}
		base.OnInit(e);
	}

	internal void SetSelectedWebPartInternal(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		SetSelectedWebPart(part);
	}

	private void OnPagePreRenderComplete(object sender, EventArgs e)
	{
		RegisterWPSCScript();
	}

	internal void OnPageLoadComplete(object sender, EventArgs e)
	{
		_allowCreateDisplayTitles = true;
		if (ExitingDesignModeHiddenFieldValue && SPContext.Current != null && SPContext.Current.IsValidFormPageForRelationships(bNewFormIsValid: true))
		{
			string serverRelativeUrlFromUrl = Web.GetServerRelativeUrlFromUrl(SPContext.Current.List.DefaultView.Url);
			SPUtility.Redirect(serverRelativeUrlFromUrl, SPRedirectFlags.Static, HttpContext.Current);
		}
	}

	private void OnPageInitComplete(object sender, EventArgs e)
	{
		_pageInitComplete = true;
		HtmlForm form = Page.Form;
		if (form != null)
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SPWebPartManager), "FormNameVariable", "var MSOWebPartPageFormName = '" + form.Name + "';\n");
		}
		HttpContext current = HttpContext.Current;
		if (m_onPage && current != null && (WebPartZones.Count > 0 || (m_initialState != null && m_initialState.Count > 0)))
		{
			SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(current, allowCreate: false);
			if (requestData != null)
			{
				requestData.DynamicWebPartsLoaded = true;
			}
		}
		SetDisplayMode();
		LoadWebParts();
		ShowToolPaneIfNecessary();
		AddRelationshipsControlToPageIfNecessary();
		LogWebPartUsage();
	}

	private void LogWebPartUsage()
	{
		if (m_registeredWebParts == null)
		{
			return;
		}
		SPUsageManager local = SPUsageManager.Local;
		if (local == null || !local.LoggingEnabled || DisplayMode != WebPartManager.BrowseDisplayMode)
		{
			return;
		}
		foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in base.WebParts)
		{
			WebPartTypeInfo webPartTypeInfo = WebPartTypeInfo.GetWebPartTypeInfo(webPart);
			if (FullUrl != null)
			{
				SPFeatureUsageEntry sPFeatureUsageEntry = new SPFeatureUsageEntry();
				sPFeatureUsageEntry.FeatureId = webPartTypeInfo.WebPartTypeId;
				sPFeatureUsageEntry.SiteUrl = FullUrl.AbsoluteUri;
				sPFeatureUsageEntry.FeatureName = webPartTypeInfo.TypeFullName;
				local.LogUsage(sPFeatureUsageEntry);
			}
		}
	}

	private void AddRelationshipsControlToPageIfNecessary()
	{
		Control control = Page.Form;
		if (control == null)
		{
			control = Page;
		}
		if (InDesignMode || Page is WikiEditPage)
		{
			control.Controls.Add(new SPRelatedWebPartAdder());
		}
		if (SPContext.Current == null || !SPContext.Current.ShouldRegisterRelationshipsPageComponentOnPage(Page))
		{
			SPRibbon.GetCurrent(Page)?.TrimById("Ribbon.WebPartInsert.InsertRelatedDataToListForm");
		}
	}

	internal static string GetVerbOptionId(System.Web.UI.WebControls.WebParts.WebPart argPart, int idCount, WebPartVerb verb)
	{
		return "partverb_" + idCount + "_" + ((!string.IsNullOrEmpty(verb.ID)) ? verb.ID : "") + "_" + GetDomObjectID(argPart);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == null)
		{
			return;
		}
		string[] array = eventArgument.Split(';');
		if (array.Length != 2)
		{
			return;
		}
		System.Web.UI.WebControls.WebParts.WebPart webPart = FindWebPartByEitherID(array[0]);
		if (webPart != null)
		{
			Menu menu = null;
			if (webPart.Zone != null)
			{
				SPAttachedProperty sPAttachedProperty = AttachedProperties.Get(webPart, SPChrome.ChromeSettingsLabel);
				SPChromeSettings spChromeSettings = ((sPAttachedProperty == null) ? null : ((SPChromeSettings)sPAttachedProperty.Value));
				SPChrome sPChrome = ((WebPartZone)webPart.Zone).WebPartChrome as SPChrome;
				menu = sPChrome.GetMenu(webPart, spChromeSettings, dontUseDefaultMenu: true);
			}
			else
			{
				SPChrome.SPChromeHelper sPChromeHelper = new SPChrome.SPChromeHelper(null, this, Web, designTimeHtml: false);
				menu = sPChromeHelper.GetMenu(webPart, null, dontUseDefaultMenu: true);
			}
			WebPart.MenuOptionClick(menu, webPart, array[1]);
		}
	}

	public override void BeginWebPartEditing(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (DisplayMode == WebPartManager.EditDisplayMode && !Utility.CheckForCustomToolpane(Page))
		{
			base.BeginWebPartEditing(webPart);
			return;
		}
		if (base.SelectedWebPart != null)
		{
			EndWebPartEditing();
			if (base.SelectedWebPart != null)
			{
				return;
			}
		}
		WebPartCancelEventArgs e = new WebPartCancelEventArgs(webPart);
		OnSelectedWebPartChanging(e);
		if (!e.Cancel)
		{
			SetSelectedWebPart(webPart);
			base.Internals.CallOnEditModeChanged(webPart);
			OnSelectedWebPartChanged(new WebPartEventArgs(webPart));
		}
	}

	private void LoadWebParts()
	{
		using (new SPMonitoredScope(SPResource.GetString("SPAddWebPartScopeName")))
		{
			if (m_partsCreated)
			{
				LoadWebPartsIntoManager();
			}
			else
			{
				CreateWebPartsFromRowSetData(onlyInitializeClosedWebParts: false);
			}
			if (m_spWebParts != null)
			{
				m_spWebParts.LoadWebParts(m_initialState.IncludeHidden, m_initialState.IncludeHidden, initialized: false);
			}
			if (m_initialState.Context == null)
			{
				AuthorizationFilterRun = true;
				return;
			}
			if (RuntimeFilter != null && (PersonalizationMode || ViewMode || (RuntimeFilter is IRuntimeFilter2 && !InDesignMode)))
			{
				try
				{
					if (RuntimeFilter.IsFilterActive())
					{
						ArrayList arrayList = null;
						int num = 0;
						while (num < base.WebParts.Count)
						{
							System.Web.UI.WebControls.WebParts.WebPart webPart = base.WebParts[num];
							if (webPart.AuthorizationFilter.Length > 0 && webPart.IsShared)
							{
								try
								{
									if (!RuntimeFilter.CheckRuntimeRender(webPart.AuthorizationFilter))
									{
										if (arrayList == null)
										{
											arrayList = (ArrayList)(UnauthorizedWebPartsInternal = new ArrayList(base.WebParts.Count / 2 + 1));
										}
										arrayList.Add(webPart);
										if (!webPart.IsClosed)
										{
											SetIsClosed(webPart, isClosed: true, validate: false);
										}
										continue;
									}
								}
								catch
								{
								}
							}
							num++;
						}
					}
				}
				catch
				{
				}
			}
			AuthorizationFilterRun = true;
		}
	}

	internal void LoadWebPart(System.Web.UI.WebControls.WebParts.WebPart aspWebPart, string zoneId, int zoneIndex, bool isClosed)
	{
		SetZoneID(aspWebPart, zoneId, validate: false);
		SetZoneIndex(aspWebPart, zoneIndex);
		SetIsClosed(aspWebPart, isClosed, validate: false);
		AddDynamicWebPart(aspWebPart);
	}

	internal void ThrowIfManagerIsInvalid()
	{
		if (m_web == null || m_web.IsClosed)
		{
			throw new SPException(SPResource.GetString("SPWebIsClosed"));
		}
		if (!m_isValid)
		{
			throw new SPException(SPResource.GetString("InvalidWebPartManager"));
		}
	}

	internal void AddToClosedWebParts(System.Web.UI.WebControls.WebParts.WebPart aspWebPart)
	{
		if (m_closedWebParts == null)
		{
			m_closedWebParts = new ArrayList(5);
		}
		m_closedWebParts.Add(aspWebPart);
		m_closedWebPartCount++;
	}

	internal void RemoveFromClosedWebParts(System.Web.UI.WebControls.WebParts.WebPart aspWebPart)
	{
		if (m_closedWebParts != null)
		{
			m_closedWebParts.Remove(aspWebPart);
			m_closedWebPartCount--;
		}
	}

	private void AddDynamicWebPart(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart != null && DeveloperDashboard.IsEnabled)
		{
			webPart.Load += webPart_Load;
			webPart.PreRender += webPart_PreRender;
		}
		if (webPart is WebPart webPart2)
		{
			webPart2.PromoteStateIntoAspWebPart(this, null);
		}
		AddWebPartWithRetry(webPart);
	}

	private void AddWebPartWithRetry(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		try
		{
			base.Internals.AddWebPart(webPart);
		}
		catch
		{
			RemoveWebPartFromControlCollection(webPart);
			if (Controls != null)
			{
				foreach (Control control in Controls)
				{
					if (control.ID == webPart.ID)
					{
						ULS.SendTraceTag(7369095u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Duplicate webPart ID of '{0}' adding Web Part to control tree.", webPart.ID);
						EffectiveWebPartType effectiveWebPartType = GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Store);
						if (EffectiveWebPartType.AspNet == effectiveWebPartType)
						{
							ULS.SendTraceTag(7903361u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Duplicate asp.net webPart ID of '{0}' has already been added to the page.", webPart.ID);
							throw new WebPartPageUserException(WebPartPageResource.GetString("DuplicateWebPartId"));
						}
						webPart.ID = Utility.StorageKeyToID(Guid.NewGuid());
						try
						{
							base.Internals.AddWebPart(webPart);
							return;
						}
						catch
						{
							RemoveWebPartFromControlCollection(webPart);
							throw;
						}
					}
				}
			}
			throw;
		}
	}

	internal void SetZoneIndex(System.Web.UI.WebControls.WebParts.WebPart aspWebPart, int zoneIndex)
	{
		if (aspWebPart == null)
		{
			throw new ArgumentNullException();
		}
		if (zoneIndex < 0)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("ZoneIndexError"));
		}
		base.Internals.SetZoneIndex(aspWebPart, zoneIndex);
		if (aspWebPart is WebPart webPart)
		{
			webPart.PartOrder_NoValidation = zoneIndex;
		}
	}

	internal void SetIsStandaloneInternal(System.Web.UI.WebControls.WebParts.WebPart aspWebPart, bool value)
	{
		if (aspWebPart == null)
		{
			throw new ArgumentNullException();
		}
		base.Internals.SetIsStandalone(aspWebPart, value);
	}

	internal void SetIsClosed(System.Web.UI.WebControls.WebParts.WebPart aspWebPart, bool isClosed, bool validate)
	{
		if (aspWebPart == null)
		{
			throw new ArgumentNullException();
		}
		if (aspWebPart is WebPart webPart)
		{
			if (validate)
			{
				webPart.ValidateIsIncludedStateChange(!isClosed);
			}
			webPart.IsIncluded_NoValidation = !isClosed;
		}
		base.Internals.SetIsClosed(aspWebPart, isClosed);
		if (isClosed)
		{
			AddToClosedWebParts(aspWebPart);
			SPAttachedProperty sPAttachedProperty = AttachedProperties.Get(aspWebPart, "IsOrphaned");
			if ((sPAttachedProperty == null || !(bool)sPAttachedProperty.Value) && !Utility.CheckForCustomToolpane(Page))
			{
				RemoveWebPartFromControlCollection(aspWebPart);
			}
		}
	}

	internal void SetZoneID(System.Web.UI.WebControls.WebParts.WebPart aspWebPart, string zoneID, bool validate)
	{
		if (aspWebPart == null)
		{
			throw new ArgumentNullException();
		}
		if (aspWebPart is WebPart webPart)
		{
			if (validate)
			{
				webPart.ValidateZoneIDStateChange(zoneID);
			}
			webPart.ZoneID_NoValidation = zoneID;
		}
		base.Internals.SetZoneID(aspWebPart, zoneID);
		SPAttachedProperty sPAttachedProperty = AttachedProperties.Get(aspWebPart, "ZoneID");
		if (sPAttachedProperty == null)
		{
			sPAttachedProperty = new SPAttachedProperty(zoneID, isPersonalizable: false, PersonalizationScope.Shared);
			AttachedProperties.Set(aspWebPart, "ZoneID", sPAttachedProperty);
		}
		sPAttachedProperty.Value = zoneID;
	}

	internal string GetZoneID(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		string text = base.Internals.GetZoneID(webPart);
		if (string.IsNullOrEmpty(text))
		{
			SPAttachedProperty sPAttachedProperty = AttachedProperties.Get(webPart, "ZoneID");
			if (sPAttachedProperty == null)
			{
				if (webPart is WebPart webPart2)
				{
					text = webPart2.ZoneID_NoValidation;
				}
			}
			else
			{
				text = (string)sPAttachedProperty.Value;
			}
		}
		return text;
	}

	internal bool GetEffectiveAllowZoneChange(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (webPart.AllowZoneChange)
		{
			return true;
		}
		string zoneID = GetZoneID(webPart);
		if (!string.IsNullOrEmpty(zoneID))
		{
			return base.Zones[zoneID] == null;
		}
		return true;
	}

	public Guid GetStorageKey(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		ThrowIfNotOnPage(webPart);
		return WSSProps.GetStorageKey(webPart, AttachedProperties);
	}

	public override bool IsAuthorized(Type type, string path, string authorizationFilter, bool isShared)
	{
		if (null == type)
		{
			throw new ArgumentNullException("type");
		}
		return true;
	}

	internal static string CreateDisplayTitle(string title, System.Web.UI.WebControls.WebParts.WebPart webPart, int count, bool bForToolTip)
	{
		string text = title;
		string text2 = new string('\u202d', 1);
		string text3 = new string('\u202c', 1);
		bool flag = !bForToolTip && !Utility.IsBidiWeb();
		if (!((!webPart.IsStandalone || !(webPart is WebPart)) ? (!webPart.Hidden) : ((WebPart)webPart).IsVisible))
		{
			text = WebPartPageResource.GetString("HiddenFormatString", flag ? text2 : "", flag ? text3 : "", text);
		}
		if (webPart is System.Web.UI.WebControls.WebParts.ErrorWebPart)
		{
			text = WebPartPageResource.GetString("ErrorFormatString", text);
		}
		if (count != 0)
		{
			string text4 = text;
			text = text4 + " " + (flag ? text2 : "") + "[" + count.ToString(CultureInfo.CurrentCulture) + "]" + (flag ? text3 : "");
		}
		return text;
	}

	private static IDictionary CreateDisplayTitles(IEnumerable controls, bool bForToolTip)
	{
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		foreach (System.Web.UI.WebControls.WebParts.WebPart control in controls)
		{
			string text = control.Title;
			if (string.IsNullOrEmpty(text))
			{
				text = WebPartPageResource.GetString("Untitled");
			}
			if (control is UnauthorizedWebPart)
			{
				hashtable[control] = text;
				continue;
			}
			ArrayList arrayList = (ArrayList)hashtable2[text];
			if (arrayList == null)
			{
				arrayList = (ArrayList)(hashtable2[text] = new ArrayList());
				hashtable[control] = CreateDisplayTitle(text, control, 0, bForToolTip);
			}
			else
			{
				int count = arrayList.Count;
				if (count == 1)
				{
					System.Web.UI.WebControls.WebParts.WebPart webPart2 = (System.Web.UI.WebControls.WebParts.WebPart)arrayList[0];
					hashtable[webPart2] = CreateDisplayTitle(text, webPart2, 1, bForToolTip);
				}
				hashtable[control] = CreateDisplayTitle(text, control, count + 1, bForToolTip);
			}
			arrayList.Add(control);
		}
		return hashtable;
	}

	private IDictionary CreateDisplayTitles(bool bForToolTip)
	{
		return CreateDisplayTitles(Controls, bForToolTip);
	}

	private string GetDisplayTitle(System.Web.UI.WebControls.WebParts.WebPart webPart, bool bForToolTip)
	{
		string empty = string.Empty;
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (!_allowCreateDisplayTitles)
		{
			return empty;
		}
		if (!bForToolTip)
		{
			if (_displayTitles == null)
			{
				_displayTitles = CreateDisplayTitles(bForToolTip);
			}
			return (string)_displayTitles[webPart];
		}
		if (_displayTitlesForToolTip == null)
		{
			_displayTitlesForToolTip = CreateDisplayTitles(bForToolTip);
		}
		return (string)_displayTitlesForToolTip[webPart];
	}

	protected override string GetDisplayTitle(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		string empty = string.Empty;
		empty = GetDisplayTitle(webPart, bForToolTip: false);
		if (string.IsNullOrEmpty(empty) && webPart.Title != null)
		{
			empty = webPart.Title;
		}
		return empty;
	}

	internal string GetDisplayTitleForToolTip(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		string empty = string.Empty;
		empty = GetDisplayTitle(webPart, bForToolTip: true);
		if (string.IsNullOrEmpty(empty) && webPart.Title != null)
		{
			empty = webPart.Title;
		}
		return empty;
	}

	internal WebPartZone FindZoneByID(string zoneID)
	{
		if (WebPartZones != null)
		{
			foreach (WebPartZone webPartZone in WebPartZones)
			{
				if (WebPartZone.CompareZoneIDs(webPartZone.ID, zoneID) == 0)
				{
					return webPartZone;
				}
			}
		}
		return null;
	}

	private void SetupExplicitStorageKey()
	{
		try
		{
			string text = null;
			Guid? value = SPRequestParameterUtility.GetValue<Guid?>(HttpContext.Current.Request, "ShowWebPart");
			text = (value.HasValue ? value.Value.ToString() : ((string)ViewState["ShowWebPartValue"]));
			if (text != null)
			{
				_explicitStorageKey = new Guid(text);
				ViewState["ShowWebPartValue"] = text;
			}
		}
		catch (InvalidCastException)
		{
		}
	}

	private static void InitializeRuntimeFilter()
	{
		if (HttpContext.Current == null)
		{
			return;
		}
		string s = null;
		string s2 = null;
		string text = string.Empty;
		IDictionary dictionary = (IDictionary)ConfigurationManager.GetSection("SharePoint/RuntimeFilter");
		if (dictionary == null)
		{
			return;
		}
		Utility.InitializeFromDictionary(dictionary, "Assembly", ref s);
		Utility.InitializeFromDictionary(dictionary, "Class", ref s2);
		Utility.InitializeFromDictionary(dictionary, "BuilderURL", ref WebPart.__isIncludedFilterBuilderUrl);
		if (s != null && s2 != null)
		{
			try
			{
				Assembly assembly = SPAssemblyLoader.LoadStrongNamedAssembly(s);
				if (assembly != null)
				{
					Type type = assembly.GetType(s2, throwOnError: true, ignoreCase: true);
					if (type != null)
					{
						bool flag = false;
						if (!typeof(IRuntimeFilter2).IsAssignableFrom(type))
						{
							if (!typeof(IRuntimeFilter).IsAssignableFrom(type))
							{
								throw new Exception(WebPartPageResource.GetString("RuntimeFilterNotSupported"));
							}
							if (WebPart.__isIncludedFilterBuilderUrl == null)
							{
								throw new Exception(WebPartPageResource.GetString("BuilderUrlNotSpecified"));
							}
							WebPart.__isIncludedFilterBuilderUrl = HttpUtility.UrlDecode(WebPart.__isIncludedFilterBuilderUrl);
						}
						if (!flag)
						{
							RuntimeFilter = (IRuntimeFilter)Activator.CreateInstance(type, BindingFlags.Default, null, null, CultureInfo.CurrentUICulture);
							__runtimeFilterStringsHashtable = new Hashtable();
						}
					}
				}
			}
			catch (Exception ex)
			{
				text = ex.Message;
			}
		}
		if (RuntimeFilter == null)
		{
			s_runtimeFilterInitErrorString = text;
		}
	}

	internal static bool IsDownLevelRender(HttpContext httpContext)
	{
		if (httpContext != null)
		{
			if (Utility.GetBrowserType(httpContext) != BrowserType.Type1)
			{
				return Utility.GetBrowserTier(httpContext) > 2;
			}
			return false;
		}
		return true;
	}

	internal static bool IsIE50UpRender(HttpContext httpContext)
	{
		if (httpContext != null)
		{
			if (!Utility.BrowserIsIE(httpContext.Request.Browser) || Utility.GetBrowserType(httpContext) == BrowserType.Type3)
			{
				return Utility.IsWebServiceRequest();
			}
			return true;
		}
		return false;
	}

	internal static bool IsFF30UpRender(HttpContext httpContext)
	{
		if (httpContext != null)
		{
			if (!Utility.BrowserIsFF20OrAbove(httpContext.Request.Browser) || Utility.GetBrowserType(httpContext) == BrowserType.Type3)
			{
				return Utility.IsWebServiceRequest();
			}
			return true;
		}
		return false;
	}

	private bool BeginWebPartDataFetch()
	{
		bool result = false;
		foreach (System.Web.UI.WebControls.WebParts.WebPart insideAndOutsideZoneWebPart in InsideAndOutsideZoneWebParts)
		{
			if (insideAndOutsideZoneWebPart is IConnectionData connectionData && !insideAndOutsideZoneWebPart.IsClosed && connectionData.GetRequiresData())
			{
				result = true;
				connectionData.GetData();
			}
		}
		return result;
	}

	protected override void OnPreRender(EventArgs e)
	{
		SPWebPartEventTimeCounter sPWebPartEventTimeCounter = SPWebPartEventTimeCounter.FindWebPartsEventTimeCounter();
		if (sPWebPartEventTimeCounter != null)
		{
			sPWebPartEventTimeCounter.Reset();
			sPWebPartEventTimeCounter.RecordEvent("SPWebPartManager OnPreRender");
		}
		SPPageContentManager.RegisterHiddenField(Page, PostbackSourceFieldName, "");
		SPPageContentManager.RegisterHiddenField(Page, "MSOSPWebPartManager_DisplayModeName", SPHttpUtility.NoEncode(DisplayMode.Name));
		if (SPContext.Current.List != null && SPContext.Current.FormContext != null && SPContext.Current.FormContext.FormMode != SPControlMode.New && SPContext.Current.FormContext.FormMode != SPControlMode.Invalid && SPContext.Current.ShouldRegisterRelationshipsPageComponentOnPage(Page))
		{
			SPPageContentManager.RegisterHiddenField(Page, "currentListForRelationshipsRibbon", SPContext.Current.List.ID.ToString("B").ToUpperInvariant());
		}
		SPPageContentManager.RegisterHiddenField(Page, "MSOSPWebPartManager_ExitingDesignMode", "false");
		RegisterOWSScript(this, Page, Web);
		string script = "var _fV4UI = true;";
		if (Web.UIVersion > 3 && Page != null)
		{
			SPPageContentManager.RegisterStartupScript(Page, typeof(SPWebPartManager), "v4flag", script);
		}
		string hiddenFieldInitialValue = SPRequestParameterUtility.GetValue<string>(Context.Request, _sharedFieldName, SPRequestParameterSource.Form) ?? string.Empty;
		SPPageContentManager.RegisterHiddenField(Page, _sharedFieldName, hiddenFieldInitialValue);
		if (!Utility.CheckForCustomToolpane(Page))
		{
			RegisterSPWebPartManagerScript();
			if (!SPKillSwitch.IsActivated(refactorRegisterRibbonTabsKillSwitch, "02/09/2017", "add null ref check in RegisterRibbonTabs and break into smaller functions"))
			{
				RegisterRibbonTabs();
			}
			else
			{
				RegisterRibbonTabsOld();
			}
		}
		if (!DownLevelRender)
		{
			RegisterPopupMenuScript();
		}
		SPPageContentManager.RegisterHiddenField(Page, "MSOSPWebPartManager_OldDisplayModeName", SPHttpUtility.NoEncode(DisplayMode.Name));
		SPPageContentManager.RegisterHiddenField(Page, "MSOSPWebPartManager_StartWebPartEditingName", SPHttpUtility.NoEncode("false"));
		SPPageContentManager.RegisterHiddenField(Page, "MSOSPWebPartManager_EndWebPartEditing", SPHttpUtility.NoEncode("false"));
		base.OnPreRender(e);
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UserEngagementLogging))
		{
			using (new SPMonitoredScope("UserEngagementLogging:ViewedWebPartPage", 5u, new SPSqlQueryCounter(0)))
			{
				WriteWebPartManagerEngagementEvent("ViewedWebPartPage");
			}
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClassicPageWebPartManifests))
		{
			RenderClientSideWebPartScript(writer);
		}
		base.Render(writer);
		if (m_textBlocks != null)
		{
			writer.Write(m_textBlocks.ToString());
		}
	}

	private void RegisterRibbonTabsOld()
	{
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current == null || base.Zones.Count == 0)
		{
			return;
		}
		bool isListViewOrListFormPageApproximately = SPContext.IsListViewOrListFormPageApproximately;
		if (InDesignMode || !isListViewOrListFormPageApproximately)
		{
			current.MakeTabAvailable("Ribbon.WebPartPage");
		}
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\nfunction _RegisterWebPartPageCUI()\r\n{\r\n    var initInfo = {");
		bool flag = SiteActions.ShouldShowEditPageMenuItem(Page);
		stringBuilder.Append("editable: ");
		stringBuilder.Append(flag ? "true" : "false");
		stringBuilder.Append(",isEditMode: ");
		stringBuilder.Append(InDesignMode ? "true" : "false");
		bool flag2 = InDesignMode;
		if (PersonalizationMode && !Web.DoesUserHavePermissions(SPBasePermissions.AddDelPrivateWebParts))
		{
			flag2 = false;
		}
		stringBuilder.Append(",allowWebPartAdder: ");
		stringBuilder.Append(flag2 ? "true" : "false");
		if (SPContext.IsPageDoclibItem)
		{
			SPContext current2 = SPContext.Current;
			stringBuilder.Append(",listId: \"");
			stringBuilder.Append(current2.ListId.ToString("B"));
			stringBuilder.Append("\",itemId: ");
			stringBuilder.Append(current2.PageItemId);
			stringBuilder.Append(",recycleBinEnabled: ");
			stringBuilder.Append(current2.Site.WebApplication.RecycleBinEnabled ? "true" : "false");
			stringBuilder.Append(",enableMinorVersioning: ");
			stringBuilder.Append(current2.List.EnableMinorVersions ? "true" : "false");
			stringBuilder.Append(",enableModeration: ");
			stringBuilder.Append(current2.List.EnableModeration ? "true" : "false");
			stringBuilder.Append(",forceCheckout: ");
			stringBuilder.Append(current2.List.ForceCheckout ? "true" : "false");
			stringBuilder.Append(",rootFolderUrl: \"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(current2.List.RootFolderUrl));
			SPBasePermissions value = current2.ContextPageInfo.BasePermissions.Value;
			stringBuilder.Append("\",itemPermissions:");
			stringBuilder.Append(SPUtility.BasePermissionsToJson(value));
		}
		stringBuilder.Append("};\r\n    SP.Ribbon.WebPartComponent.registerWithPageManager(initInfo);\r\n    var wpcomp = SP.Ribbon.WebPartComponent.get_instance();\r\n    var hid;\r\n    hid = document.getElementById(\"_wpSelected\");\r\n    if (hid != null)\r\n    {\r\n        var wpid = hid.value;\r\n        if (wpid.length > 0)\r\n        {\r\n            var zc = document.getElementById(wpid);\r\n            if (zc != null)\r\n                wpcomp.selectWebPart(zc, false);\r\n        }\r\n    }\r\n    hid = document.getElementById(\"_wzSelected\");\r\n    if (hid != null)\r\n    {\r\n        var wzid = hid.value;\r\n        if (wzid.length > 0)\r\n        {\r\n            wpcomp.selectWebPartZone(null, wzid);\r\n        }\r\n    }\r\n};\r\nfunction __RegisterWebPartPageCUI() {\r\nExecuteOrDelayUntilScriptLoaded(_RegisterWebPartPageCUI, \"sp.ribbon.js\");}\r\n_spBodyOnLoadFunctionNames.push(\"__RegisterWebPartPageCUI\");");
		SPPageContentManager.RegisterStartupScript(Page, typeof(WebPartPage), "wpcompInit", stringBuilder.ToString());
		AddPageModeIndicatorStatusIfNecessary();
		string text = string.Empty;
		string valueToEncode = string.Empty;
		WebPartCollection webParts = base.WebParts;
		if (Page.IsPostBack)
		{
			if (InDesignMode && toolPane != null)
			{
				System.Web.UI.WebControls.WebParts.WebPart selectedAspWebPart = toolPane.SelectedAspWebPart;
				if (selectedAspWebPart != null)
				{
					text = "MSOZoneCell_" + GetDomObjectID(selectedAspWebPart);
				}
			}
			else
			{
				text = SPRequestParameterUtility.GetValue<string>(Page.Request, "_wpSelected", SPRequestParameterSource.Form);
				valueToEncode = SPRequestParameterUtility.GetValue<string>(Page.Request, "_wzSelected", SPRequestParameterSource.Form);
			}
		}
		else if (webParts.Count == 1 && isListViewOrListFormPageApproximately)
		{
			text = "MSOZoneCell_" + GetDomObjectID(webParts[0]);
		}
		if (InDesignMode)
		{
			if (string.IsNullOrEmpty(current.ActiveTabId) && !isListViewOrListFormPageApproximately)
			{
				current.SetInitialTabId("Ribbon.WebPartPage", "WSSWebPartPage");
			}
			current.MakeTabAvailable("Ribbon.WebPartInsert.Tab", "WSSWebPartPage");
			current.MakeTabAvailable("Ribbon.WebPartOption", "WSSWebPartPage");
		}
		if (SPUtility.IsBlogSitePage(Page))
		{
			current.DisableVisibilityContext("WSSFullPage");
			if (!InDesignMode)
			{
				current.DisableVisibilityContext("WSSWebPartPage");
			}
		}
		ScriptLink.RegisterOnDemand(Page, "inplview.js", localizable: false);
		bool flag3 = false;
		if (webParts.Count > 0 && current != null)
		{
			StringBuilder stringBuilder2 = new StringBuilder(webParts.Count * 512);
			stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "var {0} = new Object();", new object[1] { "_spWebPartComponents" });
			int num = 0;
			WebPartContextualInfo webPartContextualInfo = null;
			bool flag4 = false;
			foreach (System.Web.UI.WebControls.WebParts.WebPart item in webParts)
			{
				WebPartContextualInfo webPartContextualInfo2 = null;
				if (item is IWebPartPageComponentProvider webPartPageComponentProvider)
				{
					webPartContextualInfo2 = webPartPageComponentProvider.WebPartContextualInfo;
					if (webPartContextualInfo2 != null)
					{
						num++;
						webPartContextualInfo = webPartContextualInfo2;
					}
				}
				WebPartContextualInfos[item] = new WebPartContextualInfoEx
				{
					WebPartContextualInfo = webPartContextualInfo2
				};
				XsltListViewWebPart xsltListViewWebPart = item as XsltListViewWebPart;
				SPList sPList = xsltListViewWebPart?.SPList;
				if (Web.WebTemplateId == 9 && xsltListViewWebPart != null)
				{
					SPView view = xsltListViewWebPart.view;
					if (sPList == null || view == null || !SPUtility.IsBlogFreeFormListViews(sPList, view))
					{
						continue;
					}
					if (sPList.BaseTemplate == SPListTemplateType.Posts)
					{
						WebPartContextualInfo webPartContextualInfo3 = WebPartContextualInfos[item].WebPartContextualInfo;
						if (webPartContextualInfo3 != null)
						{
							webPartContextualInfo3.ConvertableToNormalTab = true;
							flag4 = true;
							webPartContextualInfo3.InitPageComponentScript = null;
						}
					}
					else
					{
						WebPartContextualInfos[item] = new WebPartContextualInfoEx
						{
							WebPartContextualInfo = null
						};
					}
				}
				else if (Web.WebTemplateId == 21 && sPList != null && sPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
				{
					flag3 = true;
				}
			}
			bool flag5 = flag4 || (num == 1 && webPartContextualInfo.ConvertableToNormalTab);
			bool initiallyVisible = (webParts.Count == 1 && isListViewOrListFormPageApproximately) || flag3 || flag5;
			foreach (WebPartContextualInfoEx value3 in WebPartContextualInfos.Values)
			{
				if (value3.WebPartContextualInfo != null)
				{
					value3.InitiallyVisible = initiallyVisible;
				}
			}
			foreach (System.Web.UI.WebControls.WebParts.WebPart item2 in webParts)
			{
				WebPartContextualInfo webPartContextualInfo4 = WebPartContextualInfos[item2].WebPartContextualInfo;
				if (webPartContextualInfo4 == null)
				{
					continue;
				}
				initiallyVisible = WebPartContextualInfos[item2].InitiallyVisible;
				foreach (WebPartRibbonContextualGroup contextualGroup in webPartContextualInfo4.ContextualGroups)
				{
					if (initiallyVisible)
					{
						current.MakeContextualGroupInitiallyVisible(contextualGroup.Id, contextualGroup.VisibilityContext);
					}
				}
				string text2 = null;
				foreach (WebPartRibbonTab tab in webPartContextualInfo4.Tabs)
				{
					if (text2 == null)
					{
						text2 = tab.Id;
					}
					current.MakeTabAvailable(tab.Id, tab.VisibilityContext);
				}
				string value2 = string.Format(CultureInfo.InvariantCulture, "{0}[\"{1}\"]", new object[2]
				{
					"_spWebPartComponents",
					GetDomObjectID(item2)
				});
				stringBuilder2.Append(value2);
				stringBuilder2.Append(" = new Object();");
				if (m_web.UIVersion >= 15 && !SPContext.Current.IsPopUI && !webPartContextualInfo4.AllowFirstTabOverride)
				{
					current.MakeTabAvailable("Ribbon.Read");
					stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "{0}[\"{1}\"].firstTabId = \"Ribbon.Read\";", new object[2]
					{
						"_spWebPartComponents",
						GetDomObjectID(item2)
					});
				}
				else if (text2 != null)
				{
					stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "{0}[\"{1}\"].firstTabId = \"{2}\";", new object[3]
					{
						"_spWebPartComponents",
						GetDomObjectID(item2),
						SPHttpUtility.EcmaScriptStringLiteralEncode(text2)
					});
				}
				if (!string.IsNullOrEmpty(webPartContextualInfo4.InitPageComponentScript))
				{
					stringBuilder2.Append(value2);
					stringBuilder2.Append(".initPageComponentScript = \"");
					stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(webPartContextualInfo4.InitPageComponentScript));
					stringBuilder2.Append("\";");
				}
				StringBuilder stringBuilder3 = new StringBuilder();
				stringBuilder3.Append("[");
				for (int i = 0; i < webPartContextualInfo4.ContextualGroups.Count; i++)
				{
					if (i != 0)
					{
						stringBuilder3.Append(", ");
					}
					stringBuilder3.Append("\"");
					stringBuilder3.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(webPartContextualInfo4.ContextualGroups[i].Command));
					stringBuilder3.Append("\"");
				}
				stringBuilder3.Append("]");
				stringBuilder2.Append(value2);
				stringBuilder2.Append(".contextualGroupCommands = ");
				stringBuilder2.Append(stringBuilder3.ToString());
				stringBuilder2.Append(";");
				bool flag6 = webPartContextualInfo4.ContextualGroups.Count > 0 && !initiallyVisible;
				stringBuilder2.Append(value2);
				stringBuilder2.Append(".hasNonPromotedContextualGroups = ");
				stringBuilder2.Append(flag6 ? "true" : "false");
				stringBuilder2.Append(";");
				stringBuilder2.Append(value2);
				stringBuilder2.Append(".isDefaultWebPart = ");
				stringBuilder2.Append(initiallyVisible ? "true" : "false");
				stringBuilder2.Append(";");
				if (!string.IsNullOrEmpty(webPartContextualInfo4.PageComponentId))
				{
					stringBuilder2.Append(value2);
					stringBuilder2.Append(".pageComponentId = \"");
					stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(webPartContextualInfo4.PageComponentId));
					stringBuilder2.Append("\";");
				}
				if (!string.IsNullOrEmpty(webPartContextualInfo4.StorageId))
				{
					stringBuilder2.Append(value2);
					stringBuilder2.Append(".storageId=\"");
					stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(webPartContextualInfo4.StorageId));
					stringBuilder2.Append("\";");
				}
				if (initiallyVisible && string.IsNullOrEmpty(text))
				{
					text = "MSOZoneCell_" + GetDomObjectID(item2);
				}
			}
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SPWebPartManager), "_spWebPartComponents", stringBuilder2.ToString());
		}
		SPPageContentManager.RegisterHiddenField(Page, "_wpSelected", SPHttpUtility.HtmlEncode(text));
		SPPageContentManager.RegisterHiddenField(Page, "_wzSelected", SPHttpUtility.HtmlEncode(valueToEncode));
	}

	private void RegisterRibbonTabs()
	{
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current == null || base.Zones == null || base.Zones.Count == 0)
		{
			return;
		}
		bool isListViewOrListFormPageApproximately = SPContext.IsListViewOrListFormPageApproximately;
		if (InDesignMode || !isListViewOrListFormPageApproximately)
		{
			current.MakeTabAvailable("Ribbon.WebPartPage");
		}
		RegisterRibbonTabs_RegisterStartUpScript();
		AddPageModeIndicatorStatusIfNecessary();
		string text = string.Empty;
		string valueToEncode = string.Empty;
		WebPartCollection webParts = base.WebParts;
		if (Page != null && Page.IsPostBack)
		{
			if (InDesignMode && toolPane != null)
			{
				System.Web.UI.WebControls.WebParts.WebPart selectedAspWebPart = toolPane.SelectedAspWebPart;
				if (selectedAspWebPart != null)
				{
					text = "MSOZoneCell_" + GetDomObjectID(selectedAspWebPart);
				}
			}
			else
			{
				text = SPRequestParameterUtility.GetValue<string>(Page.Request, "_wpSelected", SPRequestParameterSource.Form);
				valueToEncode = SPRequestParameterUtility.GetValue<string>(Page.Request, "_wzSelected", SPRequestParameterSource.Form);
			}
		}
		else if (webParts != null && webParts.Count == 1 && isListViewOrListFormPageApproximately)
		{
			text = "MSOZoneCell_" + GetDomObjectID(webParts[0]);
		}
		if (InDesignMode)
		{
			if (string.IsNullOrEmpty(current.ActiveTabId) && !isListViewOrListFormPageApproximately)
			{
				current.SetInitialTabId("Ribbon.WebPartPage", "WSSWebPartPage");
			}
			current.MakeTabAvailable("Ribbon.WebPartInsert.Tab", "WSSWebPartPage");
			current.MakeTabAvailable("Ribbon.WebPartOption", "WSSWebPartPage");
		}
		if (SPUtility.IsBlogSitePage(Page))
		{
			current.DisableVisibilityContext("WSSFullPage");
			if (!InDesignMode)
			{
				current.DisableVisibilityContext("WSSWebPartPage");
			}
		}
		ScriptLink.RegisterOnDemand(Page, "inplview.js", localizable: false);
		if (webParts.Count > 0)
		{
			string text2 = RegisterRibbonTabs_RegisterClientScript(webParts, current);
			text = (string.IsNullOrEmpty(text) ? text2 : text);
		}
		SPPageContentManager.RegisterHiddenField(Page, "_wpSelected", SPHttpUtility.HtmlEncode(text));
		SPPageContentManager.RegisterHiddenField(Page, "_wzSelected", SPHttpUtility.HtmlEncode(valueToEncode));
	}

	private void RegisterRibbonTabs_RegisterStartUpScript()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\nfunction _RegisterWebPartPageCUI()\r\n{\r\n    var initInfo = {");
		bool flag = SiteActions.ShouldShowEditPageMenuItem(Page);
		stringBuilder.Append("editable: ");
		stringBuilder.Append(flag ? "true" : "false");
		stringBuilder.Append(",isEditMode: ");
		stringBuilder.Append(InDesignMode ? "true" : "false");
		bool flag2 = InDesignMode;
		if (PersonalizationMode && Web != null && !Web.DoesUserHavePermissions(SPBasePermissions.AddDelPrivateWebParts))
		{
			flag2 = false;
		}
		stringBuilder.Append(",allowWebPartAdder: ");
		stringBuilder.Append(flag2 ? "true" : "false");
		if (SPContext.IsPageDoclibItem)
		{
			SPContext current = SPContext.Current;
			if (current != null && current.Site != null && current.Site.WebApplication != null && current.List != null)
			{
				_ = current.ListId;
				if (current.ContextPageInfo != null && current.ContextPageInfo.BasePermissions.HasValue)
				{
					stringBuilder.Append(",listId: \"");
					stringBuilder.Append(current.ListId.ToString("B"));
					stringBuilder.Append("\",itemId: ");
					stringBuilder.Append(current.PageItemId);
					stringBuilder.Append(",recycleBinEnabled: ");
					stringBuilder.Append(current.Site.WebApplication.RecycleBinEnabled ? "true" : "false");
					stringBuilder.Append(",enableMinorVersioning: ");
					stringBuilder.Append(current.List.EnableMinorVersions ? "true" : "false");
					stringBuilder.Append(",enableModeration: ");
					stringBuilder.Append(current.List.EnableModeration ? "true" : "false");
					stringBuilder.Append(",forceCheckout: ");
					stringBuilder.Append(current.List.ForceCheckout ? "true" : "false");
					stringBuilder.Append(",rootFolderUrl: \"");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(current.List.RootFolderUrl));
					SPBasePermissions value = current.ContextPageInfo.BasePermissions.Value;
					stringBuilder.Append("\",itemPermissions:");
					stringBuilder.Append(SPUtility.BasePermissionsToJson(value));
				}
			}
		}
		stringBuilder.Append("};\r\n    SP.Ribbon.WebPartComponent.registerWithPageManager(initInfo);\r\n    var wpcomp = SP.Ribbon.WebPartComponent.get_instance();\r\n    var hid;\r\n    hid = document.getElementById(\"_wpSelected\");\r\n    if (hid != null)\r\n    {\r\n        var wpid = hid.value;\r\n        if (wpid.length > 0)\r\n        {\r\n            var zc = document.getElementById(wpid);\r\n            if (zc != null)\r\n                wpcomp.selectWebPart(zc, false);\r\n        }\r\n    }\r\n    hid = document.getElementById(\"_wzSelected\");\r\n    if (hid != null)\r\n    {\r\n        var wzid = hid.value;\r\n        if (wzid.length > 0)\r\n        {\r\n            wpcomp.selectWebPartZone(null, wzid);\r\n        }\r\n    }\r\n};\r\nfunction __RegisterWebPartPageCUI() {\r\nExecuteOrDelayUntilScriptLoaded(_RegisterWebPartPageCUI, \"sp.ribbon.js\");}\r\n_spBodyOnLoadFunctionNames.push(\"__RegisterWebPartPageCUI\");");
		SPPageContentManager.RegisterStartupScript(Page, typeof(WebPartPage), "wpcompInit", stringBuilder.ToString());
	}

	private bool RegisterRibbonTabs_SetWebPartContextualInfo(WebPartCollection pageWebParts)
	{
		if (pageWebParts == null)
		{
			return false;
		}
		bool flag = false;
		int num = 0;
		WebPartContextualInfo webPartContextualInfo = null;
		bool flag2 = false;
		foreach (System.Web.UI.WebControls.WebParts.WebPart pageWebPart in pageWebParts)
		{
			if (pageWebPart == null)
			{
				continue;
			}
			WebPartContextualInfo webPartContextualInfo2 = null;
			if (pageWebPart is IWebPartPageComponentProvider webPartPageComponentProvider)
			{
				webPartContextualInfo2 = webPartPageComponentProvider.WebPartContextualInfo;
				if (webPartContextualInfo2 != null)
				{
					num++;
					webPartContextualInfo = webPartContextualInfo2;
				}
			}
			WebPartContextualInfos[pageWebPart] = new WebPartContextualInfoEx
			{
				WebPartContextualInfo = webPartContextualInfo2
			};
			XsltListViewWebPart xsltListViewWebPart = pageWebPart as XsltListViewWebPart;
			SPList sPList = xsltListViewWebPart?.SPList;
			if (Web.WebTemplateId == 9 && xsltListViewWebPart != null)
			{
				SPView view = xsltListViewWebPart.view;
				if (sPList == null || view == null || !SPUtility.IsBlogFreeFormListViews(sPList, view))
				{
					continue;
				}
				if (sPList.BaseTemplate == SPListTemplateType.Posts)
				{
					WebPartContextualInfo webPartContextualInfo3 = WebPartContextualInfos[pageWebPart].WebPartContextualInfo;
					if (webPartContextualInfo3 != null)
					{
						webPartContextualInfo3.ConvertableToNormalTab = true;
						flag2 = true;
						webPartContextualInfo3.InitPageComponentScript = null;
					}
				}
				else
				{
					WebPartContextualInfos[pageWebPart] = new WebPartContextualInfoEx
					{
						WebPartContextualInfo = null
					};
				}
			}
			else if (Web.WebTemplateId == 21 && sPList != null && sPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
			{
				flag = true;
			}
		}
		bool flag3 = flag2 || (num == 1 && webPartContextualInfo.ConvertableToNormalTab);
		return (pageWebParts.Count == 1 && SPContext.IsListViewOrListFormPageApproximately) || flag || flag3;
	}

	private string RegisterRibbonTabs_RegisterClientScript(WebPartCollection pageWebParts, SPRibbon ribbon)
	{
		if (pageWebParts == null || ribbon == null)
		{
			return string.Empty;
		}
		string text = string.Empty;
		StringBuilder stringBuilder = new StringBuilder(pageWebParts.Count * 512);
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "var {0} = new Object();", new object[1] { "_spWebPartComponents" });
		bool initiallyVisible = RegisterRibbonTabs_SetWebPartContextualInfo(pageWebParts);
		foreach (WebPartContextualInfoEx value2 in WebPartContextualInfos.Values)
		{
			if (value2 != null && value2.WebPartContextualInfo != null)
			{
				value2.InitiallyVisible = initiallyVisible;
			}
		}
		foreach (System.Web.UI.WebControls.WebParts.WebPart pageWebPart in pageWebParts)
		{
			if (pageWebPart == null)
			{
				continue;
			}
			WebPartContextualInfo webPartContextualInfo = WebPartContextualInfos[pageWebPart].WebPartContextualInfo;
			if (webPartContextualInfo == null)
			{
				continue;
			}
			initiallyVisible = WebPartContextualInfos[pageWebPart].InitiallyVisible;
			foreach (WebPartRibbonContextualGroup contextualGroup in webPartContextualInfo.ContextualGroups)
			{
				if (initiallyVisible && contextualGroup != null)
				{
					ribbon.MakeContextualGroupInitiallyVisible(contextualGroup.Id, contextualGroup.VisibilityContext);
				}
			}
			string text2 = null;
			foreach (WebPartRibbonTab tab in webPartContextualInfo.Tabs)
			{
				if (text2 == null)
				{
					text2 = tab.Id;
				}
				ribbon.MakeTabAvailable(tab.Id, tab.VisibilityContext);
			}
			string value = string.Format(CultureInfo.InvariantCulture, "{0}[\"{1}\"]", new object[2]
			{
				"_spWebPartComponents",
				GetDomObjectID(pageWebPart)
			});
			stringBuilder.Append(value);
			stringBuilder.Append(" = new Object();");
			if (m_web.UIVersion >= 15 && SPContext.Current != null && !SPContext.Current.IsPopUI && !webPartContextualInfo.AllowFirstTabOverride)
			{
				ribbon.MakeTabAvailable("Ribbon.Read");
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}[\"{1}\"].firstTabId = \"Ribbon.Read\";", new object[2]
				{
					"_spWebPartComponents",
					GetDomObjectID(pageWebPart)
				});
			}
			else if (text2 != null)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}[\"{1}\"].firstTabId = \"{2}\";", new object[3]
				{
					"_spWebPartComponents",
					GetDomObjectID(pageWebPart),
					SPHttpUtility.EcmaScriptStringLiteralEncode(text2)
				});
			}
			if (!string.IsNullOrEmpty(webPartContextualInfo.InitPageComponentScript))
			{
				stringBuilder.Append(value);
				stringBuilder.Append(".initPageComponentScript = \"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(webPartContextualInfo.InitPageComponentScript));
				stringBuilder.Append("\";");
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("[");
			for (int i = 0; i < webPartContextualInfo.ContextualGroups.Count; i++)
			{
				if (i != 0)
				{
					stringBuilder2.Append(", ");
				}
				stringBuilder2.Append("\"");
				stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(webPartContextualInfo.ContextualGroups[i].Command));
				stringBuilder2.Append("\"");
			}
			stringBuilder2.Append("]");
			stringBuilder.Append(value);
			stringBuilder.Append(".contextualGroupCommands = ");
			stringBuilder.Append(stringBuilder2.ToString());
			stringBuilder.Append(";");
			bool flag = webPartContextualInfo.ContextualGroups.Count > 0 && !initiallyVisible;
			stringBuilder.Append(value);
			stringBuilder.Append(".hasNonPromotedContextualGroups = ");
			stringBuilder.Append(flag ? "true" : "false");
			stringBuilder.Append(";");
			stringBuilder.Append(value);
			stringBuilder.Append(".isDefaultWebPart = ");
			stringBuilder.Append(initiallyVisible ? "true" : "false");
			stringBuilder.Append(";");
			if (!string.IsNullOrEmpty(webPartContextualInfo.PageComponentId))
			{
				stringBuilder.Append(value);
				stringBuilder.Append(".pageComponentId = \"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(webPartContextualInfo.PageComponentId));
				stringBuilder.Append("\";");
			}
			if (!string.IsNullOrEmpty(webPartContextualInfo.StorageId))
			{
				stringBuilder.Append(value);
				stringBuilder.Append(".storageId=\"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(webPartContextualInfo.StorageId));
				stringBuilder.Append("\";");
			}
			if (initiallyVisible && string.IsNullOrEmpty(text))
			{
				text = "MSOZoneCell_" + GetDomObjectID(pageWebPart);
			}
		}
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SPWebPartManager), "_spWebPartComponents", stringBuilder.ToString());
		return text;
	}

	private void AddPageModeIndicatorStatusIfNecessary()
	{
		if (InDesignMode && SPPageStateControl.GetCurrent(Page) == null && base.Personalization.Scope == PersonalizationScope.User)
		{
			string scriptLiteralToEncode = SPResource.GetString("PageInPersonalMode");
			string script = "var statusId = addStatus('', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "', false); setStatusPriColor(statusId, 'yellow');";
			SPPageContentManager.RegisterStartupScript(Page, typeof(WebPartPage), "PageModeIndicator", script);
		}
	}

	internal WebPartZone FindWikiWebPartZone()
	{
		return base.Zones["wpz"] as WebPartZone;
	}

	internal bool IsWikiWebpartZone(WebPartZoneBase zone)
	{
		bool result = false;
		if (zone != null && "wpz" == zone.ID)
		{
			result = true;
		}
		return result;
	}

	private void ExecuteAsyncWebPartTasks()
	{
		if (Page == null)
		{
			return;
		}
		foreach (object supersetWebPart in SupersetWebParts)
		{
			if (supersetWebPart is WebPart webPart)
			{
				webPart.WaitForWebPartLoad();
			}
		}
	}

	internal void ActivateV2ConnectionsAndSharePointDataFetch()
	{
		if (!Utility.CheckForCustomToolpane(Page) && !ActivateV2Connections() && BeginWebPartDataFetch())
		{
			if (_dataProvider != null)
			{
				_dataProvider.Execute();
			}
			ExecuteAsyncWebPartTasks();
		}
	}

	private SPWebPartCollectionInitialState CheckForResetPersonalization(SPRequestModuleData moduleData, SPWebPartCollectionInitialState initialState)
	{
		if ((RestorePageDefaults || RestorePartDefaults) && IsContextCurrentValid && SPUtility.StsCompareStrings(HttpContext.Current.Request.RequestType, "POST"))
		{
			bool flag = false;
			SPWeb web = initialState.Web;
			WebPartResultSet webPartResultSet = null;
			if (initialState.DataOrigin == WebPartDataOrigin.FromDataBase)
			{
				webPartResultSet = new WebPartResultSet(initialState.ResultSet, initialState.Count);
			}
			if (web != null && webPartResultSet != null)
			{
				if (RestorePageDefaults)
				{
					bool flag2 = false;
					webPartResultSet.Index = 0;
					while (webPartResultSet.Index < webPartResultSet.Count)
					{
						if (WebPartType.Shared != webPartResultSet.WebPartType)
						{
							flag2 = true;
							break;
						}
						webPartResultSet.Index++;
					}
					if (flag2)
					{
						web.Request.DeleteWebPartPagePersonalization(web.Url, fAllUsers: false);
						flag = true;
					}
				}
				else if (RestorePartDefaults)
				{
					string restorePartDefaultsPartID = RestorePartDefaultsPartID;
					Guid guid = new Guid(restorePartDefaultsPartID);
					webPartResultSet.Index = 0;
					while (webPartResultSet.Index < webPartResultSet.Count)
					{
						if (WebPartType.Shared != webPartResultSet.WebPartType && webPartResultSet.StorageKey == guid)
						{
							web.Request.DeleteWebPartPersonalization(web.Url, fAllUsers: false, webPartResultSet.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture));
							flag = true;
							break;
						}
						webPartResultSet.Index++;
					}
				}
			}
			if (flag)
			{
				SPWeb sPWeb = web.Site.OpenWeb();
				PageView requestedView = SPWeb.PageViewFromUri(moduleData.SiteUrl, HttpContext.Current);
				initialState = sPWeb.GetWebPartManagerInternalInitialState(SPAlternateUrl.ContextUri, 0, requestedView, forRender: true, includeHidden: false, out var _);
			}
		}
		return initialState;
	}

	internal bool HasSelectedPartChanged()
	{
		bool result = false;
		System.Web.UI.WebControls.WebParts.WebPart selectedAspWebPart = toolPane.SelectedAspWebPart;
		if (selectedAspWebPart != null)
		{
			result = ((!toolPane.InCustomToolPane) ? ((WSSProps.GetStorageKey(selectedAspWebPart, AttachedProperties) != OldSelectedStorageKey) ? true : false) : (!Page.IsPostBack));
		}
		return result;
	}

	internal void RegisterToolPane(ToolPane toolPane)
	{
		if (this.toolPane != null)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("ToolPaneAlreadyRegistered"));
		}
		this.toolPane = toolPane;
	}

	private void SetDisplayMode()
	{
		if (m_pageDisplayMode != null)
		{
			DisplayMode = m_pageDisplayMode;
		}
		else
		{
			DisplayMode = GetDisplayMode();
		}
	}

	internal void ShowToolPaneIfNecessary()
	{
		if (toolPane == null)
		{
			if ((OldDisplayMode == WebPartManager.EditDisplayMode || OldDisplayMode == ExtensibleViewDisplayMode) && EndWebPartEditingHiddenFieldValue)
			{
				System.Web.UI.WebControls.WebParts.WebPart oldSelectedWebPart = OldSelectedWebPart;
				if (oldSelectedWebPart != null)
				{
					SetSelectedWebPart(oldSelectedWebPart);
					EndWebPartEditing();
					SetSelectedWebPart(null);
				}
			}
			if (Page.Form != null)
			{
				ToolPane.RegisterScriptAndFormFields(this, Page.Form);
			}
			return;
		}
		toolPane._safeToAddRemoveToolParts = false;
		if ((DisplayMode == WebPartManager.EditDisplayMode || DisplayMode == ExtensibleViewDisplayMode) && (!ForWebPartRender || toolPane.SelectedAspWebPart != null))
		{
			System.Web.UI.WebControls.WebParts.WebPart selectedAspWebPart = toolPane.SelectedAspWebPart;
			if (selectedAspWebPart == null)
			{
				toolPane.SetErrorIfSelectedPartNull(selectedAspWebPart);
			}
			else if (StartWebPartEditingHiddenFieldValue || HasSelectedPartChanged())
			{
				BeginWebPartEditing(selectedAspWebPart);
			}
			else
			{
				SetSelectedWebPart(selectedAspWebPart);
				toolPane.CreateChildControlsInternal();
			}
		}
		else
		{
			toolPane.CreateChildControlsInternal();
		}
		toolPane.SetErrorDisplayModeIfRequired();
	}

	protected override void LoadControlState(object savedState)
	{
	}

	protected override object SaveControlState()
	{
		return null;
	}

	private void RegisterCore(ArrayList al, Control control)
	{
		if (al == null && !(control is ToolPane) && !base.WebParts.Contains((System.Web.UI.WebControls.WebParts.WebPart)control))
		{
			al = SPWebParts.AsArrayList;
		}
		if (al != null && !(control is ToolPane) && !al.Contains(control))
		{
			al.Add(control);
		}
	}

	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	internal void Register(WebPart webPart)
	{
		RegisterCore(null, webPart);
		if (!string.IsNullOrEmpty(webPart.ID) && !IsWebPartOnPage(webPart))
		{
			if (m_outsideZoneWebPartsHash == null)
			{
				m_outsideZoneWebPartsHash = new HybridDictionary();
			}
			if (m_outsideZoneWebPartsHash[webPart.ID] == null)
			{
				m_outsideZoneWebPartsHash.Add(webPart.ID, webPart);
			}
		}
	}

	internal void Register(WebPartZone webPartZone)
	{
		if (HttpContext.Current != null && _pageInitComplete)
		{
			throw new ApplicationException(WebPartPageResource.GetString("NoDynamicZones"));
		}
		RegisterCore(WebPartZones, webPartZone);
	}

	private void ApplyChangeList(string changeString)
	{
		bool flag = false;
		bool flag2 = false;
		string[] array = changeString.Split(',');
		if (array.Length < 3)
		{
			return;
		}
		Guid storageKey = new Guid(array[0]);
		System.Web.UI.WebControls.WebParts.WebPart webPart;
		try
		{
			webPart = this[storageKey];
		}
		catch (ArgumentOutOfRangeException)
		{
			for (int i = 2; i < array.Length; i += 2)
			{
				if (array[i - 1] == "isIncluded" && array[i] == "False")
				{
					return;
				}
			}
			throw;
		}
		if (RestorePartDefaults && WSSProps.GetStorageKeyAsString(webPart, AttachedProperties) == RestorePartDefaultsPartID)
		{
			return;
		}
		bool flag3 = webPart is ErrorWebPart;
		SPLayoutProperties sPLayoutProperties = new SPLayoutProperties(this, webPart);
		int num = 1;
		while (num < array.Length - 1)
		{
			string text = array[num++];
			string newValue = array[num++];
			if (flag3 && !("isIncluded" == text))
			{
				continue;
			}
			try
			{
				UpdateLayoutProperty(sPLayoutProperties, text, newValue);
				if (sPLayoutProperties.IsDirty)
				{
					flag2 = true;
				}
				else
				{
					flag = true;
				}
			}
			catch
			{
				ErrorMessage = WebPartPageResource.GetString("LayoutSaveFailed");
			}
		}
		if (flag || (flag2 && WebPartType.Shared == GetSPWebPartType(webPart) && Scope == PersonalizationScope.User))
		{
			try
			{
				WPSavePropertiesInternal(sPLayoutProperties);
				return;
			}
			catch (PropertySizeLimitException ex2)
			{
				ErrorMessage = WebPartPageResource.GetString("SaveChangesError", ex2.Message);
				return;
			}
			catch
			{
				ErrorMessage = WebPartPageResource.GetString("LayoutSaveFailed");
				return;
			}
		}
		if (flag2)
		{
			WPSaveSomeChanges(sPLayoutProperties);
		}
	}

	internal void WPSavePropertiesInternal(SPLayoutProperties layoutProperties)
	{
		if (layoutProperties == null)
		{
			throw new ArgumentNullException();
		}
		if (layoutProperties.WebPart is WebPart webPart)
		{
			webPart.SavePropertiesInternal(layoutProperties);
		}
		else
		{
			SaveChanges(layoutProperties, skipRightsCheck: false, skipSafeAgainstScriptCheck: false);
		}
	}

	internal void WPSaveSomeChanges(SPLayoutProperties layoutProperties)
	{
		if (layoutProperties.WebPart is WebPart webPart)
		{
			webPart.SaveSomeChanges(layoutProperties);
		}
		else
		{
			SaveSomeChanges(layoutProperties);
		}
	}

	internal void WPSaveIsIncludedToStore(SPLayoutProperties layoutProperties)
	{
		if (layoutProperties == null)
		{
			throw new ArgumentNullException();
		}
		if (layoutProperties.WebPart is WebPart webPart)
		{
			webPart.SaveIsIncludedToStore(layoutProperties);
		}
		else
		{
			SaveSomeChanges(layoutProperties);
		}
	}

	internal static void UpdateLayoutProperty(SPLayoutProperties layoutProperties, string propertyName, string newValue)
	{
		switch (propertyName)
		{
		case "isIncluded":
			layoutProperties.SetIsClosed(!Convert.ToBoolean(newValue, CultureInfo.InvariantCulture), validate: true);
			break;
		case "Zone":
			layoutProperties.SetZoneID(SPHttpUtility.HtmlDecode(newValue), validate: true);
			break;
		case "ZoneIndex":
		{
			int num = Convert.ToInt32(newValue, CultureInfo.InvariantCulture);
			layoutProperties.ZoneIndex = ((num >= 0) ? num : 0);
			break;
		}
		case "chromeState":
			layoutProperties.ChromeState = (PartChromeState)Convert.ToInt32(newValue, CultureInfo.InvariantCulture);
			break;
		}
	}

	protected override WebPartDisplayModeCollection CreateDisplayModes()
	{
		WebPartDisplayModeCollection webPartDisplayModeCollection = base.CreateDisplayModes();
		webPartDisplayModeCollection.Add(GallerySearchDisplayMode);
		webPartDisplayModeCollection.Add(ImportDisplayMode);
		webPartDisplayModeCollection.Add(NavigationDisplayMode);
		webPartDisplayModeCollection.Add(DownLevelWebPartMenuDisplayMode);
		webPartDisplayModeCollection.Add(ToolPaneErrorDisplayMode);
		webPartDisplayModeCollection.Add(ExtensibleViewDisplayMode);
		return webPartDisplayModeCollection;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public void SaveChanges(Guid storageKey)
	{
		System.Web.UI.WebControls.WebParts.WebPart webPart = ThrowIfInvalidStorageKey(storageKey);
		SPLayoutProperties layoutProperties = new SPLayoutProperties(this, webPart);
		SaveChangesInternal(layoutProperties, skipRightsCheck: false, skipSafeAgainstScriptCheck: false);
	}

	internal void SaveChanges(SPLayoutProperties layoutProperties, bool skipRightsCheck, bool skipSafeAgainstScriptCheck)
	{
		if (layoutProperties == null)
		{
			throw new ArgumentNullException();
		}
		System.Web.UI.WebControls.WebParts.WebPart webPart = layoutProperties.WebPart;
		System.Web.UI.WebControls.WebParts.WebPart webPart2 = ThrowIfInvalidStorageKey(WSSProps.GetStorageKey(webPart, AttachedProperties));
		if (m_spWebParts != null && webPart2 != webPart)
		{
			if (!webPart2.IsClosed)
			{
				SPWebParts.BasicRemove(webPart2);
			}
			else
			{
				SPWebParts.NotIncludedWebParts.Remove(webPart2);
			}
			if (layoutProperties.IsClosed)
			{
				SPWebParts.NotIncludedWebParts.Add(webPart);
			}
			else
			{
				SPWebParts.BasicAdd(webPart);
			}
		}
		SaveChangesInternal(layoutProperties, skipRightsCheck, skipSafeAgainstScriptCheck);
	}

	internal void SaveChangesInternal(SPLayoutProperties layoutProperties, bool skipRightsCheck, bool skipSafeAgainstScriptCheck)
	{
		if (layoutProperties == null)
		{
			throw new ArgumentNullException();
		}
		ProcessZoneId(layoutProperties.WebPart, throwIfLocked: false);
		if (Utility.IsHttpGetRequest())
		{
			try
			{
				SaveChangesOnGet(layoutProperties, skipRightsCheck, skipSafeAgainstScriptCheck);
				return;
			}
			catch (Exception ex)
			{
				string value = string.Empty;
				string value2 = string.Empty;
				if (null != FullUrl)
				{
					value = FullUrl.ToString();
				}
				System.Web.UI.WebControls.WebParts.WebPart webPart = layoutProperties.WebPart;
				if (webPart != null)
				{
					value2 = webPart.GetType().AssemblyQualifiedName;
				}
				string stringTemp = WebPartPageResource.GetStringTemp("FailedToSavePropertiesOnGetEventMsg", value, value2, ex.Message);
				ULSEvent.eventULS7047.Send(stringTemp);
				throw;
			}
		}
		SaveChangesCore(layoutProperties, httpGet: false, saveCompressed: false, skipRightsCheck, skipSafeAgainstScriptCheck);
	}

	internal bool IsAllowedToScript(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (CanUserScript(Web) || webPart == null || IsSafeAgainstScript(webPart))
		{
			return true;
		}
		return false;
	}

	internal static bool CanUserScript(SPWeb web)
	{
		if (web.AllowContributorsToEditScriptableParts || web.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages))
		{
			return true;
		}
		return false;
	}

	internal bool IsSafeAgainstScript(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		bool? flag = null;
		if (Web.SafeControls.SafeAgainstScript(webPart.GetType(), out var _))
		{
			bool? flag2 = (flag = GetSafeAgainstScriptAttachedProperty(webPart));
			if (!flag2.HasValue || flag.Value)
			{
				return true;
			}
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, UnsafeSaveOnGet = true)]
	private void SaveChangesOnGet(SPLayoutProperties layoutProperties, bool skipRightsCheck, bool skipSafeAgainstScriptCheck)
	{
		if (layoutProperties == null)
		{
			throw new ArgumentNullException();
		}
		SaveChangesCore(layoutProperties, httpGet: true, saveCompressed: false, skipRightsCheck, skipSafeAgainstScriptCheck);
	}

	private void SaveChangesCore(SPLayoutProperties layoutProperties, bool httpGet, bool saveCompressed, bool skipRightsCheck, bool skipSafeAgainstScriptCheck)
	{
		WebPartTypeInfo newTypeId = null;
		byte[] newAllUsersProperties = null;
		byte[] newPerUserProperties = null;
		string[] newLinks = null;
		SaveChangesCore(layoutProperties, httpGet, saveCompressed, skipRightsCheck, skipSafeAgainstScriptCheck, out newTypeId, ref newAllUsersProperties, ref newPerUserProperties, ref newLinks);
	}

	private void SaveChangesCore(SPLayoutProperties layoutProperties, bool httpGet, bool saveCompressed, bool skipRightsCheck, bool skipSafeAgainstScriptCheck, out WebPartTypeInfo newTypeId, ref byte[] newAllUsersProperties, ref byte[] newPerUserProperties, ref string[] newLinks)
	{
		if (layoutProperties == null)
		{
			throw new ArgumentNullException();
		}
		System.Web.UI.WebControls.WebParts.WebPart webPart = layoutProperties.WebPart;
		if (!skipSafeAgainstScriptCheck && !CanUserScript(Web))
		{
			SafeForScriptingManager.ProcessAllowContributorScriptPropertiesRollback(webPart);
		}
		newTypeId = null;
		IntPtr pWebPartUpdater = IntPtr.Zero;
		BinaryWebPartSerializer binaryWebPartSerializer = null;
		string bstrWebPartID = null;
		string bstrSource = null;
		bool fAllUsers;
		if (saveCompressed)
		{
			fAllUsers = true;
			if (m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup)
			{
				pWebPartUpdater = ((WebPartMarkupDataSet)m_webPartDataSet).pWebPartUpdater;
			}
		}
		else
		{
			fAllUsers = CustomizationMode;
		}
		bool flag = saveCompressed || CustomizationMode || (PersonalizationMode && GetSPWebPartType(webPart) == WebPartType.OnlyForMe);
		SerializationMode mode = (flag ? SerializationMode.UserAndShared : SerializationMode.UserOnly);
		if (webPart is ErrorWebPart errorWebPart)
		{
			if (!saveCompressed || m_webPartDataSet.DataOrigin != WebPartDataOrigin.FromMarkup)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("AttemptToSaveAnErrorWebPartDuringBrowse"));
			}
			bstrSource = errorWebPart.GetTextForSourceColumn();
		}
		else
		{
			try
			{
				binaryWebPartSerializer = BinaryWebPartSerializer.CreateBinaryWebPartSerializer(this, webPart);
				IBinaryWebPartDatabaseSerializedData binaryWebPartDatabaseSerializedData = binaryWebPartSerializer.Serialize(mode, BinaryWebPartSerializerFlag.PropertyMaskAll, new SPSerializationBinder(this));
				newLinks = (flag ? binaryWebPartDatabaseSerializedData.GetSharedDataLinks() : null);
				newAllUsersProperties = (flag ? binaryWebPartDatabaseSerializedData.GetSharedData() : null);
				newPerUserProperties = binaryWebPartDatabaseSerializedData.GetUserData();
				bstrWebPartID = BinaryWebPartSerializer.GetWebPartControlIdToSerialize(webPart, this);
			}
			catch (Exception e)
			{
				if (!saveCompressed || m_webPartDataSet.DataOrigin != WebPartDataOrigin.FromMarkup)
				{
					throw;
				}
				WebPartMarkupDataSet webPartMarkupDataSet = m_webPartDataSet as WebPartMarkupDataSet;
				Exception exceptionUsedForMessage;
				string errorMessageFromException = SPUtility.GetErrorMessageFromException(e, renderForEdit: false, WebPartPageResource.GetString("GenericErrorText"), out exceptionUsedForMessage);
				using StringReader stringReader = new StringReader(m_webPartDataSet.Source);
				SourceContent contentFromSource = SourceContent.GetContentFromSource(stringReader);
				System.Web.UI.WebControls.WebParts.WebPart webPart2 = new ErrorWebPart(this, webPart.GetType(), e, !layoutProperties.IsClosed, errorMessageFromException, contentFromSource, webPartMarkupDataSet.AllRegisterDirectives);
				webPart2.ID = webPart.ID;
				webPart = webPart2;
				bstrSource = ((ErrorWebPart)webPart).GetTextForSourceColumn();
				layoutProperties = new SPLayoutProperties(this, webPart);
			}
		}
		WebPartTypeInfo webPartTypeInfo = ((!(webPart is WebPart) || !(((WebPart)webPart).NewWebPartTypeId != Guid.Empty)) ? WebPartTypeInfo.GetWebPartTypeInfo(webPart) : WebPartTypeInfo.GetWellKnownWebPartTypeInfo(((WebPart)webPart).NewWebPartTypeId));
		string text = SPBuiltInContentTypeId.System.ToString();
		if (webPart is DataFormWebPart)
		{
			DataFormWebPart dataFormWebPart = webPart as DataFormWebPart;
			if (!string.IsNullOrEmpty(dataFormWebPart.ViewContentTypeId))
			{
				try
				{
					text = new SPContentTypeId(dataFormWebPart.ViewContentTypeId).ToString();
				}
				catch (ArgumentException)
				{
				}
			}
			else if (webPart is XsltListViewWebPart { View: not null } xsltListViewWebPart)
			{
				_ = xsltListViewWebPart.View.ContentTypeId;
				text = xsltListViewWebPart.View.ContentTypeId.ToString();
			}
		}
		else if (webPart is ListViewWebPart)
		{
			ListViewWebPart listViewWebPart = webPart as ListViewWebPart;
			if (listViewWebPart.ViewContentTypeId != null)
			{
				try
				{
					text = new SPContentTypeId(listViewWebPart.ViewContentTypeId).ToString();
				}
				catch (ArgumentException)
				{
				}
			}
		}
		newTypeId = webPartTypeInfo;
		layoutProperties.Commit();
		if (!ForWebPartRender)
		{
			try
			{
				string text2 = null;
				int num = -1;
				int num2 = -1;
				int num3 = -1;
				IListWebPart listWebPart = webPart as IListWebPart;
				if (m_webPartDataSet is WebPartMarkupDataSet webPartMarkupDataSet2 && !string.IsNullOrEmpty(webPartMarkupDataSet2.ListName))
				{
					text2 = webPartMarkupDataSet2.ListName.ToUpper(CultureInfo.InvariantCulture);
					num = webPartMarkupDataSet2.Flags;
					num2 = webPartMarkupDataSet2.Type;
					num3 = webPartMarkupDataSet2.BaseViewId;
					ULS.SendTraceTag(842490997u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attemping to add or update a webpart from markup.");
				}
				else if (listWebPart != null && Guid.Empty != listWebPart.ListId)
				{
					text2 = listWebPart.ListId.ToString("B").ToUpper(CultureInfo.InvariantCulture);
					num = (int)listWebPart.ViewFlags;
					num2 = (int)listWebPart.PageType;
					num3 = listWebPart.ViewId;
					ULS.SendTraceTag(842490998u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attemping to add or update an IListWebPart.");
				}
				ULS.SendTraceTag(842490999u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attemping to add or update webpart id {0}, list {1}, flags {2}, type {3}, base view id {4}.", saveCompressed ? m_webPartDataSet.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture) : WSSProps.GetStorageKeyAsString(webPart, AttachedProperties).ToUpper(CultureInfo.InvariantCulture), string.IsNullOrEmpty(text2) ? "<not specified>" : text2, num, num2, num3);
				if (text == SPBuiltInContentTypeId.System.ToString() && num3 == 3 && webPart is XsltListViewWebPart { SPList: { BaseTemplate: SPListTemplateType.DiscussionBoard } })
				{
					text = SPBuiltInContentTypeId.RootOfList.ToString();
				}
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						Web.Request.UpdateWebPart(Web.Url, fAllUsers, saveCompressed || skipRightsCheck, saveCompressed ? m_webPartDataSet.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture) : WSSProps.GetStorageKeyAsString(webPart, AttachedProperties).ToUpper(CultureInfo.InvariantCulture), FullUrl.ToString(), webPartTypeInfo.TpWebPartTypeId, webPartTypeInfo.TpAssembly, webPartTypeInfo.TpClass, webPartTypeInfo.TpSolutionId, webPartTypeInfo.TpSolutionWebId, !webPart.IsClosed, (byte)WebPart.ConvertToWSSFrameState(webPart.ChromeState), saveCompressed ? m_webPartDataSet.ZoneId : layoutProperties.PersistedZoneID, Convert.ToInt32(webPart.ZoneIndex), text, bstrSource, ref newAllUsersProperties, ref newPerUserProperties, bstrWebPartID, ref newLinks, httpGet, pWebPartUpdater, text2, num, num2, num3);
					}
					catch
					{
						throw;
					}
				}
				OnPostWebPartSave(webPart);
			}
			catch (FileLoadException ex3)
			{
				throw new WebPartPageUserException(ex3.Message);
			}
			catch (FileNotFoundException)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotFound"));
			}
			catch (SPException ex5)
			{
				throw new WebPartPageUserException(ex5.Message);
			}
			catch
			{
				if (m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup)
				{
					throw;
				}
			}
		}
		if (Scope == PersonalizationScope.User && GetSPWebPartType(webPart) == WebPartType.Shared)
		{
			m_personalizationCount++;
		}
		if (!flag)
		{
			SetSPWebPartType(webPart, WebPartType.Personalized);
		}
		else if (webPart is WebPart)
		{
			((WebPart)webPart).Version = ((WebPart)webPart).Version + 1;
		}
	}

	internal void SaveSomeChanges(SPLayoutProperties layoutProperties)
	{
		bool flag = false;
		bool allowUnsafeUpdates = false;
		bool ignoreCheckOutLock = false;
		if (layoutProperties == null)
		{
			throw new ArgumentNullException();
		}
		System.Web.UI.WebControls.WebParts.WebPart webPart = layoutProperties.WebPart;
		ThrowIfInvalidStorageKey(WSSProps.GetStorageKey(webPart, AttachedProperties));
		ProcessZoneId(webPart, throwIfLocked: false);
		try
		{
			flag = Utility.IsHttpGetRequest();
			if (flag)
			{
				allowUnsafeUpdates = Web.AllowUnsafeUpdates;
				ignoreCheckOutLock = Web.IgnoreCheckOutLock;
				Web.AllowUnsafeUpdates = true;
				Web.IgnoreCheckOutLock = true;
			}
			layoutProperties.Commit();
			OnPreWebPartSave(webPart);
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					Web.Request.UpdateWebPartIsIncluded(Web.Url, PersonalizationScope.Shared == Scope, WSSProps.GetStorageKeyAsString(webPart, AttachedProperties).ToUpper(CultureInfo.InvariantCulture), !webPart.IsClosed, layoutProperties.PersistedZoneID, webPart.ZoneIndex, (byte)WebPart.ConvertToWSSFrameState(webPart.ChromeState));
				}
				catch
				{
					throw;
				}
			}
			OnPostWebPartSave(webPart);
		}
		catch (FileLoadException ex)
		{
			throw new WebPartPageUserException(ex.Message);
		}
		catch (FileNotFoundException)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotFound"));
		}
		catch (SPException ex3)
		{
			throw new WebPartPageUserException(ex3.Message);
		}
		finally
		{
			if (flag)
			{
				Web.AllowUnsafeUpdates = allowUnsafeUpdates;
				Web.IgnoreCheckOutLock = ignoreCheckOutLock;
			}
		}
	}

	internal void ThrowIfNotOnPage(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (!IsWebPartOnPage(webPart))
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotInCollection"));
		}
	}

	internal System.Web.UI.WebControls.WebParts.WebPart ThrowIfInvalidStorageKey(Guid storageKey)
	{
		return ThrowIfInvalidStorageKey(storageKey, SPBehaviorInternal.Version3);
	}

	internal System.Web.UI.WebControls.WebParts.WebPart ThrowIfInvalidStorageKey(Guid storageKey, SPBehaviorInternal behavior)
	{
		if (m_uninitalizedClosedWebParts)
		{
			_ = ClosedWebParts;
		}
		if (behavior == SPBehaviorInternal.Version2)
		{
			foreach (System.Web.UI.WebControls.WebParts.WebPart webPart12 in base.WebParts)
			{
				if (webPart12 is WebPart { StorageKey: var storageKey2 } webPart2 && storageKey2.Equals(storageKey))
				{
					return webPart2;
				}
			}
			if (m_closedWebParts != null)
			{
				foreach (System.Web.UI.WebControls.WebParts.WebPart closedWebPart in m_closedWebParts)
				{
					if (closedWebPart is WebPart { StorageKey: var storageKey3 } webPart4 && storageKey3.Equals(storageKey))
					{
						return webPart4;
					}
				}
			}
			if (m_spWebParts != null)
			{
				foreach (System.Web.UI.WebControls.WebParts.WebPart spWebPart in m_spWebParts)
				{
					if (spWebPart is WebPart { StorageKey: var storageKey4 } webPart6 && storageKey4.Equals(storageKey))
					{
						return webPart6;
					}
				}
			}
			if (m_limitedWebPartManager != null)
			{
				foreach (System.Web.UI.WebControls.WebParts.WebPart webPart13 in m_limitedWebPartManager.WebParts)
				{
					if (webPart13 is WebPart { StorageKey: var storageKey5 } webPart8 && storageKey5.Equals(storageKey))
					{
						return webPart8;
					}
				}
			}
		}
		else
		{
			foreach (System.Web.UI.WebControls.WebParts.WebPart webPart14 in base.WebParts)
			{
				if (WSSProps.GetStorageKey(webPart14, AttachedProperties).Equals(storageKey))
				{
					return webPart14;
				}
			}
			if (m_closedWebParts != null)
			{
				foreach (System.Web.UI.WebControls.WebParts.WebPart closedWebPart2 in m_closedWebParts)
				{
					if (WSSProps.GetStorageKey(closedWebPart2, AttachedProperties).Equals(storageKey))
					{
						return closedWebPart2;
					}
				}
			}
			if (m_limitedWebPartManager != null)
			{
				foreach (System.Web.UI.WebControls.WebParts.WebPart webPart15 in m_limitedWebPartManager.WebParts)
				{
					if (WSSProps.GetStorageKey(webPart15, AttachedProperties).Equals(storageKey))
					{
						return webPart15;
					}
				}
			}
		}
		throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotInCollection"));
	}

	internal void ProcessZoneId(System.Web.UI.WebControls.WebParts.WebPart webPart, bool throwIfLocked)
	{
		if (GetZoneID(webPart) != null)
		{
			try
			{
				ThrowIfCantModifyZone(GetZoneID(webPart), throwIfLocked);
			}
			catch (ZoneMissingException)
			{
			}
		}
	}

	internal bool IsWebPartOnPage(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (m_registeredWebParts != null)
		{
			return m_registeredWebParts.Contains(webPart);
		}
		return false;
	}

	internal void RegisterWebPart(System.Web.UI.WebControls.WebParts.WebPart webPart, bool allowDuplicateControlId)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (m_registeredWebParts == null)
		{
			m_registeredWebParts = new HybridDictionary(2);
			m_registeredWebPartIds = new HybridDictionary(2);
		}
		try
		{
			if (m_registeredWebParts.Contains(webPart))
			{
				return;
			}
			if (webPart.ID != null)
			{
				if (m_registeredWebPartIds.Contains(webPart.ID))
				{
					EffectiveWebPartType effectiveWebPartType = GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Store);
					ULS.SendTraceTag(7369097u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Duplicate webPart ID of '{0}' in RegisterWebPart. EffectiveType: {1}.", webPart.ID, effectiveWebPartType);
					if (EffectiveWebPartType.AspNet == effectiveWebPartType)
					{
						if (!allowDuplicateControlId)
						{
							throw new WebPartPageUserException(WebPartPageResource.GetString("DuplicateWebPartId"));
						}
					}
					else
					{
						webPart.ID = Utility.StorageKeyToID(Guid.NewGuid());
						m_registeredWebPartIds.Add(webPart.ID, null);
					}
				}
				else
				{
					m_registeredWebPartIds.Add(webPart.ID, null);
				}
			}
			m_registeredWebParts.Add(webPart, null);
			if (webPart is WebPart webPart2)
			{
				webPart2.WebPartManager = this;
			}
		}
		catch (ArgumentException)
		{
		}
	}

	internal void webPart_PreRender(object sender, EventArgs e)
	{
		if (sender is System.Web.UI.WebControls.WebParts.WebPart webPart)
		{
			SPWebPartEventTimeCounter.FindWebPartsEventTimeCounter()?.RecordEvent(string.Format(CultureInfo.InvariantCulture, "    {0} OnPreRender", new object[1] { webPart.Title }));
		}
	}

	internal void webPart_Load(object sender, EventArgs e)
	{
		if (sender is System.Web.UI.WebControls.WebParts.WebPart webPart)
		{
			SPWebPartEventTimeCounter.FindWebPartsEventTimeCounter()?.RecordEvent(string.Format(CultureInfo.InvariantCulture, "    {0} OnLoad", new object[1] { webPart.Title }));
		}
	}

	internal void UnregisterWebPart(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (m_registeredWebParts != null)
		{
			m_registeredWebPartIds.Remove(webPart.ID);
			m_registeredWebParts.Remove(webPart);
			if (webPart is WebPart webPart2)
			{
				webPart2.WebPartManager = null;
			}
		}
	}

	internal void ThrowIfCantModifyZone(string zoneID, bool throwIfLocked)
	{
		string text = null;
		if (zoneID == null)
		{
			throw new ArgumentNullException();
		}
		if (m_initialState.ForRender)
		{
			WebPartZone webPartZone = FindZoneByID(zoneID);
			if (webPartZone == null)
			{
				throw new ZoneMissingException(WebPartPageResource.GetString("ZoneMissing"));
			}
			text = ((!webPartZone.AllowLayoutChange && throwIfLocked) ? "ZoneLocked" : ((PersonalizationScope.Shared == Scope && !webPartZone.AllowCustomization) ? "ZoneDisallowCustomization" : ((Scope == PersonalizationScope.User && !webPartZone.AllowPersonalization) ? "ZoneDisallowPersonalization" : (((PersonalizationScope.Shared != Scope || !webPartZone.AllowCustomization) && (Scope != PersonalizationScope.User || !webPartZone.AllowPersonalization)) ? "ZoneUnknownState" : null))));
		}
		else
		{
			try
			{
				Web.Request.CheckZoneProps(Web.Url, Web.GetWebRelativeUrlFromUrl(m_initialState.ServerRelativeUrl), MapToPersistedZoneID(zoneID), out var _, out var _, out var _);
			}
			catch (SPException ex)
			{
				if (SPRequestErrorCodes.ERROR_TAG_NOT_FOUND == ((COMException)ex.InnerException).ErrorCode)
				{
					throw new ZoneMissingException(WebPartPageResource.GetString("ZoneMissing"));
				}
			}
		}
		if (text != null)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString(text));
		}
	}

	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	private void CheckValidZones()
	{
		if (Web == null)
		{
			return;
		}
		if (!ViewMode)
		{
			bool personalizationMode = PersonalizationMode;
			bool customizationMode = CustomizationMode;
			foreach (WebPartZone webPartZone in WebPartZones)
			{
				bool flag = personalizationMode && webPartZone.AllowPersonalization;
				bool flag2 = customizationMode && webPartZone.AllowCustomization;
				bool flag3 = flag || flag2;
				if (webPartZone.AllowLayoutChange)
				{
					if ((flag && CanAddDeleteWebParts) || flag2)
					{
						_validZonesAvailableAdd = true;
					}
					if (flag3)
					{
						_validZonesAvailableLayout = true;
					}
				}
				if (flag3)
				{
					_validZonesAvailableEdit = true;
				}
			}
		}
		_validSwitchModes = WebPartZones.Count > 0 && ((PersonalizationMode && CanCustomizePages) || (CustomizationMode && CanPersonalizeWebParts));
		_validZonesForSettings = _validZonesAvailableAdd || _validZonesAvailableLayout || _validZonesAvailableEdit || _validSwitchModes || (!CanPersonalizeWebParts && HasPersonalizedParts);
		_zonePropertiesChecked = true;
	}

	internal System.Web.UI.WebControls.WebParts.WebPart FindWebPart(string ID)
	{
		return FindControl(ID) as System.Web.UI.WebControls.WebParts.WebPart;
	}

	internal System.Web.UI.WebControls.WebParts.WebPart FindWebPartByID(string ID)
	{
		if (string.IsNullOrEmpty(ID))
		{
			return null;
		}
		if (m_limitedWebPartManager == null)
		{
			System.Web.UI.WebControls.WebParts.WebPart webPart = base.WebParts[ID];
			if (webPart != null)
			{
				return webPart;
			}
		}
		else
		{
			System.Web.UI.WebControls.WebParts.WebPart webPart = m_limitedWebPartManager.WebParts[ID];
			if (webPart != null)
			{
				return webPart;
			}
		}
		if (OutsideZoneWebPartsHash[ID] is System.Web.UI.WebControls.WebParts.WebPart result)
		{
			return result;
		}
		return null;
	}

	private System.Web.UI.WebControls.WebParts.WebPart FindOutsideZoneWebPartByID(string webPartID)
	{
		if (!m_onPage || m_outsideZoneWebPartsHash == null)
		{
			return null;
		}
		if (m_outsideZoneWebPartsHash[webPartID] == null)
		{
			Control control = Page.FindControl(webPartID);
			if (control == null && Page.Master != null)
			{
				control = Page.Master.FindControl(webPartID);
				if (control == null)
				{
					control = FindControlInPlaceHolders(webPartID);
				}
			}
			if (control == null)
			{
				return null;
			}
			if (!(control is System.Web.UI.WebControls.WebParts.WebPart result))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("ControlNotSPOrAspWebPart", webPartID));
			}
			return result;
		}
		return (System.Web.UI.WebControls.WebParts.WebPart)m_outsideZoneWebPartsHash[webPartID];
	}

	private Control FindControlInPlaceHolders(string webPartID)
	{
		Control control = null;
		FieldInfo field = typeof(MasterPage).GetField("_contentPlaceHolders", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		IList list = (IList)field.GetValue(Page.Master);
		foreach (string item in list)
		{
			ContentPlaceHolder contentPlaceHolder = (ContentPlaceHolder)Page.Master.FindControl(item);
			if (contentPlaceHolder != null)
			{
				control = contentPlaceHolder.FindControl(webPartID);
				if (control != null)
				{
					break;
				}
			}
		}
		return control;
	}

	internal System.Web.UI.WebControls.WebParts.WebPart FindWebPartByStorageKey(string ID)
	{
		try
		{
			if (string.IsNullOrEmpty(ID))
			{
				return null;
			}
			Guid guid = ((38 == ID.Length) ? Utility.IDToStorageKey(ID) : Guid.Empty);
			if (Guid.Empty == guid)
			{
				guid = new Guid(ID);
			}
			System.Web.UI.WebControls.WebParts.WebPart result = null;
			foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in base.WebParts)
			{
				if (WSSProps.GetStorageKey(webPart, AttachedProperties).Equals(guid))
				{
					result = webPart;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			if (ex is FormatException || ex is ArgumentOutOfRangeException)
			{
				return null;
			}
			throw;
		}
	}

	internal System.Web.UI.WebControls.WebParts.WebPart FindWebPartByEitherID(string ID)
	{
		if (string.IsNullOrEmpty(ID))
		{
			return null;
		}
		System.Web.UI.WebControls.WebParts.WebPart webPart = FindWebPartByID(ID);
		if (webPart == null)
		{
			webPart = FindWebPartByStorageKey(ID);
		}
		if (webPart == null && m_onPage)
		{
			webPart = Page.FindControl(ID) as System.Web.UI.WebControls.WebParts.WebPart;
		}
		if (webPart != null)
		{
			return webPart;
		}
		return FindWebPart(ID);
	}

	private void CreateConnectionDesigner()
	{
		ConnectionDesigner = new ConnectionDesigner(this, ConnectionRuntime);
		try
		{
			foreach (System.Web.UI.WebControls.WebParts.WebPart connectionWebPart in ConnectionWebParts)
			{
				if (GetInterfaceGroups(connectionWebPart) != null && connectionWebPart.AllowConnect)
				{
					_hasInZoneConnectibleParts = true;
					break;
				}
			}
		}
		catch (ConnectionFailedException ex)
		{
			ConnectionRuntime.DisableAllConnections(ex.Message);
		}
		catch (ConnectionValidationException ex2)
		{
			ConnectionDesigner.ErrorConnectionsDesign(ex2.Part, ex2.Message, ex2.DisableMenus);
		}
		if (_hasInZoneConnectibleParts)
		{
			try
			{
				ConnectionRuntime.LoadConnections();
				_v2ConnectionsLoaded = true;
			}
			catch (ConnectionFailedException ex3)
			{
				if (!ConnectionDesigner.IsConnectionsButtonClicked(Page))
				{
					ConnectionRuntime.DisableAllConnections(ex3.Message);
				}
			}
			catch (ConnectionValidationException ex4)
			{
				ConnectionDesigner.ErrorConnectionsDesign(ex4.Part, ex4.Message, ex4.DisableMenus);
			}
			try
			{
				ConnectionDesigner.DetermineWpCompatibilities();
				ConnectionDesigner.PersistChangedConnections();
				return;
			}
			catch (ConnectionFailedException ex5)
			{
				RegisterConnectionFailedScript(ex5.Message);
				return;
			}
			catch (ConnectionValidationException ex6)
			{
				ConnectionDesigner.ErrorConnectionsDesign(ex6.Part, ex6.Message, ex6.DisableMenus);
				return;
			}
		}
		DisableConnectionsMenus = true;
	}

	private bool ActivateV2Connections()
	{
		ScriptBuilder scriptBuilder = new ScriptBuilder(includeScriptTags: false);
		bool flag = false;
		if (Web.AllowP2P)
		{
			foreach (System.Web.UI.WebControls.WebParts.WebPart connectionWebPart in ConnectionWebParts)
			{
				if (connectionWebPart is WebPart && !string.IsNullOrEmpty(((WebPart)connectionWebPart).Connections))
				{
					flag = true;
					break;
				}
			}
			if (!flag && SPWebPartConnections != null && SPWebPartConnections.Count > 0)
			{
				foreach (SPWebPartConnection sPWebPartConnection in SPWebPartConnections)
				{
					if (sPWebPartConnection.IsProviderV2Interface || sPWebPartConnection.IsConsumerV2Interface)
					{
						flag = true;
						break;
					}
				}
			}
			try
			{
				if (ConnectionDesigner != null && ConnectionDesigner.IsConnectionsButtonClicked(Page) && ConnectionRuntime != null)
				{
					ConnectionRuntime.LoadConnections();
					_v2ConnectionsLoaded = true;
				}
			}
			catch (ConnectionFailedException ex)
			{
				ConnectionRuntime.DisableAllConnections(ex.Message);
				flag = false;
			}
			catch (ConnectionValidationException)
			{
			}
			if (flag)
			{
				try
				{
					ConnectionRuntime.StartPartCommunication(_v2ConnectionsLoaded);
					if (BeginWebPartDataFetch())
					{
						if (_dataProvider != null)
						{
							_dataProvider.Execute();
						}
						ExecuteAsyncWebPartTasks();
					}
					ConnectionRuntime.FirePartCommunicationInit();
					int num = 1;
					ConnectionRuntime.FirePartCommunicationMain();
					while (BeginWebPartDataFetch())
					{
						if (num > ConnectionRuntime.MaxChainLength)
						{
							throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationOverMaxDataFetchLimit"));
						}
						num++;
						if (_dataProvider != null)
						{
							_dataProvider.Execute();
						}
						ExecuteAsyncWebPartTasks();
						ConnectionRuntime.FirePartCommunicationMain();
					}
					ConnectionRuntime.EndPartCommunication();
					ConnectionRuntime.RegisterClientTransformScript(ref scriptBuilder);
					m_clientConnectionXml = ConnectionRuntime.GetConnectionXML();
					if (!string.IsNullOrEmpty(m_clientConnectionXml))
					{
						AddTextBlock(m_clientConnectionXml);
					}
				}
				catch (ConnectionFailedException ex3)
				{
					ConnectionRuntime.DisableAllConnections(ex3.Message);
					flag = false;
				}
				catch (ConnectionValidationException)
				{
				}
			}
		}
		return flag;
	}

	internal void RegisterConnectionFailedScript(string errorMessage)
	{
		ScriptBuilder scriptBuilder = new ScriptBuilder(includeScriptTags: false);
		ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder.AddFunction("MSO_DisplayCommError");
		scriptFunction.AddStatement("alert(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(errorMessage) + "\");");
		scriptBuilder.AddStatement("MSO_DisplayCommError()");
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(SPWebPartManager), "MSO_DisplayCommError"))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SPWebPartManager), "MSO_DisplayCommError", scriptBuilder.ScriptText);
		}
	}

	private void RegisterWPSCScript()
	{
		if (Utility.GetBrowserTier(HttpContext.Current) > 1)
		{
			return;
		}
		int wpscWebPartCount = 0;
		StringBuilder clientScript = null;
		bool flag = false;
		foreach (System.Web.UI.WebControls.WebParts.WebPart webPart5 in base.WebParts)
		{
			if (webPart5 is WebPart webPart2 && webPart2.RequiresWebPartClientScript())
			{
				flag = true;
				AddWebPartToWPSCScript(webPart2, ref clientScript, ref wpscWebPartCount);
			}
		}
		SPWebPartCollection sPWebParts = SPWebParts;
		if (sPWebParts != null)
		{
			foreach (System.Web.UI.WebControls.WebParts.WebPart item in sPWebParts)
			{
				if (item is WebPart { Zone: null } webPart4 && webPart4.RequiresWebPartClientScript())
				{
					flag = true;
					AddWebPartToWPSCScript(webPart4, ref clientScript, ref wpscWebPartCount);
				}
			}
		}
		if (wpscWebPartCount > 0 && clientScript != null)
		{
			clientScript.Append("WPSC.WebPartPage.WebURL = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(Web.Url, allowHashParameter: true, encodeUnicodeCharacters: true)) + "';\n");
			clientScript.Append("WPSC.WebPartPage.WebServerRelativeURL = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(Web.ServerRelativeUrl, allowHashParameter: true, encodeUnicodeCharacters: true)) + "';\n");
			if (!string.IsNullOrEmpty(m_clientConnectionXml))
			{
				clientScript.Append("WPSC.InitPartCommunication();\n");
			}
			ScriptBuilder scriptBuilder = new ScriptBuilder(includeScriptTags: false);
			scriptBuilder.AddStatement(clientScript.ToString());
			SPPageContentManager.RegisterStartupScript(Page, typeof(SPWebPartManager), "WPSCScriptBlock", scriptBuilder.ScriptText);
		}
		if (flag)
		{
			Utility.RegisterBrowserScriptFile(this, Page);
		}
	}

	private void AddWebPartToWPSCScript(WebPart wp, ref StringBuilder clientScript, ref int wpscWebPartCount)
	{
		if (wp.Parent != null && !wp.IsClosed)
		{
			if (wpscWebPartCount == 0)
			{
				clientScript = new StringBuilder(1024);
				clientScript.Append("WPSC.Init(document);\n");
			}
			wpscWebPartCount++;
			if (clientScript != null)
			{
				clientScript.Append("var " + wp.ClientName + " = WPSC.WebPartPage.Parts.Register('" + GetQualifier(wp) + "','" + WSSProps.GetStorageKeyAsString(wp, AttachedProperties) + "',document.getElementById('" + GetDomObjectID(wp) + "'));\n");
			}
		}
	}

	private void RegisterPopupMenuScript()
	{
		ScriptBuilder scriptBuilder = new ScriptBuilder(includeScriptTags: false);
		HtcMenuClientFiles.RegisterScript(Page);
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SPWebPartManager), "OpenWebPartMenu", scriptBuilder.ScriptText);
	}

	internal void RegisterBrowserScriptFile()
	{
		Utility.RegisterBrowserScriptFile(this, Page, InDesignMode || toolPane != null);
	}

	private void RegisterSPWebPartManagerScript()
	{
		RegisterBrowserScriptFile();
		RegisterLayoutScript();
	}

	private void RegisterLayoutScript()
	{
		SPPageContentManager.RegisterHiddenField(Page, "MSOLayout_LayoutChanges", string.Empty);
		string valueToEncode = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOLayout_InDesignMode", SPRequestParameterSource.Form);
		if (DisplayMode == WebPartManager.DesignDisplayMode)
		{
			valueToEncode = "1";
		}
		else if (DisplayMode == WebPartManager.BrowseDisplayMode)
		{
			valueToEncode = "";
		}
		SPPageContentManager.RegisterHiddenField(Page, "MSOLayout_InDesignMode", SPHttpUtility.NoEncode(valueToEncode));
		if (!DownLevelRender && InDesignMode)
		{
			RegisterStartInLayoutModeScript();
		}
	}

	internal static void RegisterOWSScript(Control ctrl, Page page, SPWeb web)
	{
		if (!ScriptLink.IsMinimalMode)
		{
			ScriptLink.RegisterCore(page, defer: true);
		}
		else
		{
			ScriptLink.Register(ctrl, page, "init.js", SPUtility.ContextCompatibilityLevel < 15);
		}
		page.ClientScript.GetPostBackEventReference(page, string.Empty);
		if (web != null)
		{
			string customJSUrl = web.CustomJSUrl;
			if (!string.IsNullOrEmpty(customJSUrl))
			{
				page.ClientScript.RegisterClientScriptInclude(typeof(SPWebPartManager), "CustomJS", SPHttpUtility.UrlPathEncodeEx(customJSUrl, allowHashParameter: true));
			}
		}
	}

	private void RenderClientSideWebPartScript(HtmlTextWriter writer)
	{
		List<Guid> list = new List<Guid>();
		ClientSideWebPart clientSideWebPart = null;
		foreach (WebPart sPWebPart in SPWebParts)
		{
			if (sPWebPart is ClientSideWebPart clientSideWebPart2)
			{
				list.Add(clientSideWebPart2.ClientSideWebPartId);
				clientSideWebPart = clientSideWebPart2;
			}
		}
		if (clientSideWebPart != null)
		{
			IClientSidePageGenerator clientSidePageGenerator = null;
			clientSidePageGenerator = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled)) ? new ClientSidePageGenerator() : RacerUtility.Instantiate<IClientSidePageGenerator>("ClientSidePageGenerator", "SPWebPartManager.RenderClientSideWebPartScript"));
			clientSidePageGenerator.Initialize(SPWellKnownComponentIds.ClassicPagesComponentId, list);
			clientSidePageGenerator.RenderScript(writer);
		}
	}

	internal void RegisterStartInLayoutModeScript()
	{
		if (!DownLevelRender)
		{
			SPPageContentManager.RegisterStartupScript(Page, typeof(SPWebPartManager), "StartInLayoutModeStartupKey", "MSOLayout_SetupLayoutFlags();");
		}
	}

	internal MenuItem GetDeleteMenuItem(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		string displayText = WebPartPageResource.GetString("Delete");
		string text = "MSOMenu_Delete";
		DeleteMenuItemHandler deleteMenuItemHandler = null;
		if (part != null)
		{
			deleteMenuItemHandler = new DeleteMenuItemHandler(part);
		}
		MenuItem menuItem = ((deleteMenuItemHandler != null) ? new MenuItem(displayText, text, deleteMenuItemHandler.DeleteMenuOptionClick) : ((Page == null) ? new MenuItem(displayText, "", text) : new MenuItem(displayText, "MSOWebPartPage_MenuDoPostBack('" + UniqueID + "', MenuWebPartID + ';" + text + "');", text)));
		menuItem.ClientEvent = "MSOWebPartPage_partDeleted = MenuWebPartID;" + menuItem.ClientEvent;
		if (part is ListFormWebPart)
		{
			menuItem.ConfirmText = WebPartPageResource.GetString("DeleteConfirmationForListForm");
		}
		else
		{
			menuItem.ConfirmText = WebPartPageResource.GetString("DeleteConfirmation");
		}
		menuItem.Icon = Utility.MakeLayoutsRootServerRelative("images/DelItem.gif");
		menuItem.PopupText = WebPartPageResource.GetString("DeleteTooltip");
		return menuItem;
	}

	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	internal Menu GetDefaultWebPartMenu(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		Menu menu = new Menu();
		MenuItemCollection menuItems = menu.MenuItems;
		bool needsEncoding = CultureInfo.CurrentUICulture.LCID != 1033;
		if (!ViewMode && (part == null || GetPermissions(part) != Permissions.None))
		{
			MenuItem menuItem = null;
			MenuItem menuItem2 = null;
			string clientEvent = "javascript:MSOTlPn_ShowToolPane2Wrapper('" + WebPartManager.EditDisplayMode.Name + "', " + PostbackSource.ChromeProperties.ToString("D") + ", MenuWebPartID)";
			string originalString = SPAlternateUrl.ContextUri.OriginalString;
			string scriptLiteralToEncode = SPHttpUtility.UrlPathEncode(Web.GetServerRelativeUrlFromUrl("_vti_bin/exportwp.aspx"), allowHashParameter: false) + "?pageurl=" + SPHttpUtility.UrlKeyValueEncode(originalString) + "&guidstring=";
			string clientEvent2 = "javascript:MSOWebPartPage_ExportCheckWarning('" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "'+ escape(MenuWebPartID), MenuWebPart.getAttribute('HasPers') == 'true')";
			string clientEvent3;
			string clientEvent4;
			string clientEvent5;
			if (!DownLevelRender)
			{
				string text = "javascript:MSOLayout_MinimizeRestore(MenuWebPart)";
				clientEvent3 = text;
				clientEvent4 = text;
				clientEvent5 = "javascript:MSOLayout_RemoveWebPart(MenuWebPart)";
			}
			else
			{
				clientEvent3 = "javascript:MSOLayout_MinimizeRestoreDownLevel(MenuWebPartID, 'Minimized'," + PostbackSource.ChromeDLMinimize.ToString("D") + ")";
				clientEvent4 = "javascript:MSOLayout_MinimizeRestoreDownLevel(MenuWebPartID, 'Normal'," + PostbackSource.ChromeDLRestore.ToString("D") + ")";
				clientEvent5 = "javascript:MSOLayout_RemoveWebPartDownLevel(MenuWebPartID, true)";
			}
			string displayText;
			string popupText;
			if (PersonalizationMode)
			{
				displayText = WebPartPageResource.GetString("ModifyMyPart");
				popupText = WebPartPageResource.GetString("ModifyMyPartTooltip");
			}
			else
			{
				displayText = WebPartPageResource.GetString("ModifySharedPart");
				popupText = WebPartPageResource.GetString("ModifySharedPartTooltip");
			}
			menu.MenuID = "MSOMenu_WebPartMenu";
			MenuItem menuItem3 = new MenuItem(WebPartPageResource.GetString("Minimize"), clientEvent3, "MSOMenu_Minimize");
			menuItem3.NeedsEncoding = needsEncoding;
			menuItem3.PopupText = WebPartPageResource.GetString("MinimizeWebPartTooltip");
			menuItems.Add(menuItem3);
			MenuItem menuItem4 = new MenuItem(WebPartPageResource.GetString("Restore"), clientEvent4, "MSOMenu_Restore");
			menuItem4.NeedsEncoding = needsEncoding;
			menuItem4.PopupText = WebPartPageResource.GetString("RestoreWebPartTooltip");
			menuItems.Add(menuItem4);
			if ((CustomizationMode && CanCustomizePages) || (PersonalizationMode && CanAddDeleteWebParts))
			{
				menuItem2 = new MenuItem(WebPartPageResource.GetString("Close"), clientEvent5, "MSOMenu_Close");
				menuItem2.NeedsEncoding = needsEncoding;
				menuItem2.PopupText = WebPartPageResource.GetString("CloseWebPartTooltip");
				menuItems.Add(menuItem2);
				menuItem = GetDeleteMenuItem(part);
				menuItem.NeedsEncoding = needsEncoding;
				menuItems.Add(menuItem);
			}
			MenuItem menuItem5 = new MenuItem(displayText, clientEvent, "MSOMenu_Edit");
			menuItem5.PopupText = popupText;
			menuItem5.BeginSection = true;
			menuItem5.Icon = Utility.MakeLayoutsRootServerRelative("images/EditItem.gif");
			menuItem5.NeedsEncoding = needsEncoding;
			menuItems.Add(menuItem5);
			if (!DownLevelRender && Web.AllowP2P)
			{
				MenuItem menuItem6 = new MenuItem(WebPartPageResource.GetString("Connections"), "", "MSOMenu_Connections");
				menuItem6.NeedsEncoding = needsEncoding;
				menuItem6.PopupText = WebPartPageResource.GetString("ConnectionsTooltip");
				menuItems.Add(menuItem6);
			}
			MenuItem menuItem7 = new MenuItem(WebPartPageResource.GetString("Export"), clientEvent2, "MSOMenu_Export");
			menuItem7.BeginSection = true;
			menuItem7.NeedsEncoding = needsEncoding;
			menuItem7.PopupText = WebPartPageResource.GetString("ExportTooltip");
			menuItems.Add(menuItem7);
			if ((!DownLevelRender || (part != null && GetSPWebPartType(part) == WebPartType.Personalized)) && PersonalizationMode)
			{
				MenuItem menuItem8 = new MenuItem(WebPartPageResource.GetString("ResetWebPartContent"), "MSOWebPartPage_RestorePartDefaults(MenuWebPartID);", "MSOMenu_RestorePartDefaults");
				menuItem8.NeedsEncoding = needsEncoding;
				menuItem8.PopupText = WebPartPageResource.GetString("RestorePartsDefaultsTooltip");
				menuItems.Add(menuItem8);
			}
			if ((CustomizationMode && !CanCustomizePages) || (PersonalizationMode && !CanPersonalizeWebParts))
			{
				menuItem5.Visible = false;
			}
			if (part != null)
			{
				if (!part.AllowMinimize)
				{
					menuItem3.Visible = false;
					menuItem4.Visible = false;
				}
				else if (part.ChromeState == PartChromeState.Minimized)
				{
					menuItem3.Visible = false;
				}
				else
				{
					menuItem4.Visible = false;
				}
				if (!part.AllowClose && menuItem2 != null)
				{
					menuItem2.Visible = false;
				}
				if (!part.AllowEdit && PersonalizationMode)
				{
					menuItem5.Visible = false;
				}
				if (!GetAllowDelete(part) && menuItem != null)
				{
					menuItem.Visible = false;
				}
				if (part.ExportMode == WebPartExportMode.None)
				{
					menuItem7.Visible = false;
				}
			}
		}
		MenuItem menuItem9 = new MenuItem(WebPartPageResource.GetString("Help"), "MSOWebPartPage_SetNewWindowLocation(MenuWebPart.getAttribute('helpLink'), MenuWebPart.getAttribute('helpMode'))", "MSOMenu_Help");
		string value = part?.HelpUrl;
		menuItem9.Visible = !string.IsNullOrEmpty(value);
		menuItem9.Icon = Utility.MakeLayoutsRootServerRelative("images/HelpIcon.gif");
		menuItem9.NeedsEncoding = needsEncoding;
		menuItems.Add(menuItem9);
		return menu;
	}

	internal void RenderDefaultWebPartMenu(HtmlTextWriter output)
	{
		if (!WebPartMenuRendered)
		{
			DefaultWebPartMenu.RenderAsPopup(output, null);
			WebPartMenuRendered = true;
		}
	}

	internal bool GetWebPartIsClosed(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		return webPart.IsClosed;
	}

	protected override bool CheckRenderClientScript()
	{
		return false;
	}

	protected override void OnLoad(EventArgs e)
	{
		SPWebPartEventTimeCounter sPWebPartEventTimeCounter = SPWebPartEventTimeCounter.FindWebPartsEventTimeCounter();
		if (sPWebPartEventTimeCounter != null)
		{
			sPWebPartEventTimeCounter.Reset();
			sPWebPartEventTimeCounter.RecordEvent("SPWebPartManager OnLoad");
		}
		base.OnLoad(e);
		WebPartCollection webParts = base.WebParts;
		HttpContext.Current.Items["CalendarViewPresentOnPage"] = 0;
		for (int i = 0; i < webParts.Count; i++)
		{
			System.Web.UI.WebControls.WebParts.WebPart webPart = webParts[i];
			if (webPart is ListViewWebPart && ((ListViewWebPart)webPart).ViewType == ViewType.Calendar)
			{
				HttpContext.Current.Items["CalendarViewPresentOnPage"] = 1;
				break;
			}
		}
		string layoutChanges = LayoutChanges;
		if (!RestorePageDefaults && !string.IsNullOrEmpty(layoutChanges))
		{
			string[] array = layoutChanges.Split('|');
			string[] array2 = array;
			foreach (string changeString in array2)
			{
				ApplyChangeList(changeString);
			}
		}
	}

	protected override WebPartPersonalization CreatePersonalization()
	{
		SPWebPartPersonalization sPWebPartPersonalization = new SPWebPartPersonalization(this);
		if (!m_onPage && sPWebPartPersonalization.Scope != Scope)
		{
			sPWebPartPersonalization.ChangeScopeInternal(Scope);
		}
		return sPWebPartPersonalization;
	}

	internal static Control ToControl(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart is GenericWebPart { ChildControl: var childControl })
		{
			if (childControl != null)
			{
				return childControl;
			}
			throw new InvalidOperationException(WebPartPageResource.GetString("GenericWebPart_ChildControlIsNull"));
		}
		return webPart;
	}

	internal static bool IsStorageWebPart(WebPartConnection connection, System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (connection.Consumer == webPart)
		{
			return true;
		}
		return false;
	}

	internal static bool IsStorageWebPart(SPWebPartConnection spConnection, System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (spConnection.StorageWebPart == webPart)
		{
			return true;
		}
		return false;
	}

	internal string GetAspTransformerTypeName(System.Web.UI.WebControls.WebParts.WebPart providerWebPart, System.Web.UI.WebControls.WebParts.WebPart consumerWebPart, string providerConnectionPointID, string consumerConnectionPointID, bool isCrossPage)
	{
		string result = string.Empty;
		ToControl(providerWebPart);
		Control control = ToControl(consumerWebPart);
		ProviderConnectionPoint providerConnectionPoint = GetProviderConnectionPoints(providerWebPart)[providerConnectionPointID];
		ConsumerConnectionPoint consumerConnectionPoint = GetConsumerConnectionPoints(consumerWebPart)[consumerConnectionPointID];
		if (!isCrossPage || (providerConnectionPoint.InterfaceType == typeof(IWebPartRow) && consumerConnectionPoint.InterfaceType == typeof(IWebPartParameters)))
		{
			foreach (Type availableTransformer in base.AvailableTransformers)
			{
				Type consumerType = WebPartTransformerAttribute.GetConsumerType(availableTransformer);
				Type providerType = WebPartTransformerAttribute.GetProviderType(availableTransformer);
				if (consumerType == providerConnectionPoint.InterfaceType && providerType == consumerConnectionPoint.InterfaceType && consumerConnectionPoint.SupportsConnection(control, ConnectionInterfaceCollection.Empty))
				{
					Type type2 = availableTransformer;
					if (availableTransformer == typeof(RowToParametersTransformer))
					{
						type2 = typeof(SPRowToParametersTransformer);
					}
					result = type2.AssemblyQualifiedName;
					break;
				}
			}
		}
		return result;
	}

	internal static AspCrossPageSource GetAspCrossPageSource(SPWebPartConnection spConnection)
	{
		return new AspCrossPageSource(spConnection);
	}

	internal static AspCrossPageTarget GetAspCrossPageTarget(SPWebPartConnection spConnection)
	{
		return new AspCrossPageTarget(spConnection);
	}

	internal void SetConnectErrorMessageInternal(System.Web.UI.WebControls.WebParts.WebPart webPart, string connectErrorMessage)
	{
		base.Internals.SetConnectErrorMessage(webPart, connectErrorMessage);
	}

	internal object CreateObjectFromType(Type type)
	{
		return base.Internals.CreateObjectFromType(type);
	}

	internal void SetIsShared(WebPartConnection connection, bool isShared)
	{
		base.Internals.SetIsShared(connection, isShared);
	}

	internal void SetIsShared(SPWebPartConnection spConnection, bool isShared)
	{
		spConnection.SetIsShared(isShared);
	}

	internal void SetIsStatic(WebPartConnection connection, bool isStatic)
	{
		base.Internals.SetIsStatic(connection, isStatic);
	}

	internal void SetIsStatic(SPWebPartConnection spConnection, bool isStatic)
	{
		spConnection.SetIsStatic(isStatic);
	}

	internal void SetTransformer(WebPartConnection connection, WebPartTransformer transformer)
	{
		base.Internals.SetTransformer(connection, transformer);
	}

	internal void SetTransformer(SPWebPartConnection spConnection, WebPartTransformer transformer)
	{
		spConnection.SetTransformer(transformer);
	}

	internal void SetIsEnabled(SPWebPartConnection spConnection, bool isEnabled)
	{
		spConnection.SetIsEnabled(isEnabled);
	}

	internal bool AspConnectionDeleted(WebPartConnection connection)
	{
		return base.Internals.ConnectionDeleted(connection);
	}

	internal void DeleteAspConnection(WebPartConnection connection)
	{
		base.Internals.DeleteConnection(connection);
	}

	internal bool SPConnectionDeleted(SPWebPartConnection spConnection)
	{
		return spConnection.Deleted;
	}

	internal void DeleteSPConnection(SPWebPartConnection spConnection)
	{
		spConnection.Deleted = true;
		SetIsWebPartConnectionsDirty(isDirty: true);
	}

	private bool IsPlainAspConnection(SPWebPartConnection spConnection)
	{
		return IsPlainAspConnectionCore(spConnection.Provider, spConnection.ProviderConnectionPoint, spConnection.Consumer, spConnection.ConsumerConnectionPoint, throwOnError: false);
	}

	private bool IsPlainAspConnection(System.Web.UI.WebControls.WebParts.WebPart provider, ProviderConnectionPoint providerConnectionPoint, System.Web.UI.WebControls.WebParts.WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint)
	{
		return IsPlainAspConnectionCore(provider, providerConnectionPoint, consumer, consumerConnectionPoint, throwOnError: false);
	}

	private bool IsPlainAspConnectionCore(System.Web.UI.WebControls.WebParts.WebPart provider, ProviderConnectionPoint providerConnectionPoint, System.Web.UI.WebControls.WebParts.WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, bool throwOnError)
	{
		if (provider == null || providerConnectionPoint == null || consumer == null || consumerConnectionPoint == null)
		{
			return false;
		}
		if (IsV2Interface(provider, providerConnectionPoint.ID))
		{
			if (throwOnError)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_UseSPWebPartConnectionForV2Interface", providerConnectionPoint.ID, provider.ID));
			}
			return false;
		}
		if (IsV2Interface(consumer, consumerConnectionPoint.ID))
		{
			if (throwOnError)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_UseSPWebPartConnectionForV2Interface", consumerConnectionPoint.ID, consumer.ID));
			}
			return false;
		}
		if (m_limitedWebPartManager == null && provider.Zone == null)
		{
			if (throwOnError)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_UseSPWebPartConnectionForOutsideZone", provider.ID));
			}
			return false;
		}
		if (m_limitedWebPartManager == null && consumer.Zone == null)
		{
			if (throwOnError)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_UseSPWebPartConnectionForOutsideZone", consumer.ID));
			}
			return false;
		}
		return true;
	}

	private void SetIsWebPartConnectionsDirty(bool isDirty)
	{
		m_isSPWebPartConnectionsDirty = isDirty;
	}

	public override bool CanConnectWebParts(System.Web.UI.WebControls.WebParts.WebPart provider, ProviderConnectionPoint providerConnectionPoint, System.Web.UI.WebControls.WebParts.WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, WebPartTransformer transformer)
	{
		bool flag = false;
		if (!base.CanConnectWebParts(provider, providerConnectionPoint, consumer, consumerConnectionPoint, transformer))
		{
			return false;
		}
		if (!IsPlainAspConnection(provider, providerConnectionPoint, consumer, consumerConnectionPoint))
		{
			return false;
		}
		if (!CanSPConnectWebPartsCore(provider, providerConnectionPoint, consumer, consumerConnectionPoint, transformer, throwOnError: false))
		{
			return false;
		}
		return true;
	}

	public bool CanSPConnectWebParts(System.Web.UI.WebControls.WebParts.WebPart provider, ProviderConnectionPoint providerConnectionPoint, System.Web.UI.WebControls.WebParts.WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, WebPartTransformer transformer)
	{
		return CanSPConnectWebPartsCore(provider, providerConnectionPoint, consumer, consumerConnectionPoint, transformer, throwOnError: false);
	}

	private bool CanSPConnectWebPartsCore(System.Web.UI.WebControls.WebParts.WebPart provider, ProviderConnectionPoint providerConnectionPoint, System.Web.UI.WebControls.WebParts.WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, WebPartTransformer transformer, bool throwOnError)
	{
		if (!base.Personalization.IsModifiable)
		{
			if (!throwOnError)
			{
				return false;
			}
			base.Personalization.EnsureEnabled(ensureModifiable: true);
		}
		if (provider == null)
		{
			throw new ArgumentNullException("provider");
		}
		if (FindWebPartByID(provider.ID) == null)
		{
			throw new ArgumentException(WebPartPageResource.GetString("SPWebPartManager_UnknownWebPart"), "provider");
		}
		if (consumer == null)
		{
			throw new ArgumentNullException("consumer");
		}
		if (FindWebPartByID(consumer.ID) == null)
		{
			throw new ArgumentException(WebPartPageResource.GetString("SPWebPartManager_UnknownWebPart"), "consumer");
		}
		if (m_limitedWebPartManager == null && (provider.Zone == null || (provider.Zone != null && provider.Zone.GetType() != typeof(WebPartZone))))
		{
			throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartConnection_CantConnectOutsideZoneWebPartsThruOM", provider.ID));
		}
		if (m_limitedWebPartManager == null && (consumer.Zone == null || (consumer.Zone != null && consumer.Zone.GetType() != typeof(WebPartZone))))
		{
			throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartConnection_CantConnectOutsideZoneWebPartsThruOM", consumer.ID));
		}
		if (providerConnectionPoint == null)
		{
			throw new ArgumentNullException("providerConnectionPoint");
		}
		if (consumerConnectionPoint == null)
		{
			throw new ArgumentNullException("consumerConnectionPoint");
		}
		Control control = null;
		Control control2 = null;
		bool flag = IsV2Interface(provider, providerConnectionPoint.ID);
		bool flag2 = IsV2Interface(consumer, consumerConnectionPoint.ID);
		bool flag3 = IsAspInterface(provider, providerConnectionPoint.ID);
		bool flag4 = IsAspInterface(consumer, consumerConnectionPoint.ID);
		if (flag && flag2)
		{
			if (throwOnError)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_NotSupportV2ToV2", provider.ID, providerConnectionPoint.ID, consumer.ID, consumerConnectionPoint.ID));
			}
			return false;
		}
		if (flag && flag4)
		{
			control = ((WebPart)provider).GetConnectionAgentByInterfaceName(providerConnectionPoint.ID);
			control2 = ToControl(consumer);
		}
		else if (flag3 && flag2)
		{
			control = ToControl(provider);
			control2 = ((WebPart)consumer).GetConnectionAgentByInterfaceName(consumerConnectionPoint.ID);
		}
		else if (flag3 && flag4)
		{
			control = ToControl(provider);
			control2 = ToControl(consumer);
		}
		if (providerConnectionPoint.ControlType != control.GetType())
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_InvalidConnectionPoint"));
		}
		if (consumerConnectionPoint.ControlType != control2.GetType())
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_InvalidConnectionPoint"));
		}
		if (provider == consumer)
		{
			if (throwOnError)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_CantConnectToSelf"));
			}
			return false;
		}
		if (provider.IsClosed)
		{
			if (throwOnError)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_CantConnectClosed", provider.ID));
			}
			return false;
		}
		if (consumer.IsClosed)
		{
			if (throwOnError)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_CantConnectClosed", consumer.ID));
			}
			return false;
		}
		if (!providerConnectionPoint.GetEnabled(control))
		{
			if (throwOnError)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_DisabledConnectionPoint", providerConnectionPoint.ID, provider.ID));
			}
			return false;
		}
		if (!consumerConnectionPoint.GetEnabled(control2))
		{
			if (throwOnError)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_DisabledConnectionPoint", consumerConnectionPoint.ID, consumer.ID));
			}
			return false;
		}
		if (!providerConnectionPoint.AllowsMultipleConnections)
		{
			foreach (SPWebPartConnection sPWebPartConnection3 in SPWebPartConnections)
			{
				if (sPWebPartConnection3.Provider == provider && sPWebPartConnection3.ProviderConnectionPoint == providerConnectionPoint)
				{
					if (throwOnError)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_Duplicate", providerConnectionPoint.ID, provider.ID));
					}
					return false;
				}
			}
			foreach (Connection v2Connection in V2Connections)
			{
				if (v2Connection.Provider == provider && v2Connection.ProviderInterfaceName == providerConnectionPoint.ID)
				{
					if (throwOnError)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_Duplicate", providerConnectionPoint.ID, provider.ID));
					}
					return false;
				}
			}
		}
		if (!consumerConnectionPoint.AllowsMultipleConnections)
		{
			foreach (SPWebPartConnection sPWebPartConnection4 in SPWebPartConnections)
			{
				if (sPWebPartConnection4.Consumer == consumer && sPWebPartConnection4.ConsumerConnectionPoint == consumerConnectionPoint)
				{
					if (throwOnError)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_Duplicate", consumerConnectionPoint.ID, consumer.ID));
					}
					return false;
				}
			}
			foreach (Connection v2Connection2 in V2Connections)
			{
				if (v2Connection2.Consumer == consumer && v2Connection2.ConsumerInterfaceName == consumerConnectionPoint.ID)
				{
					if (throwOnError)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_Duplicate", consumerConnectionPoint.ID, consumer.ID));
					}
					return false;
				}
			}
		}
		if (transformer == null)
		{
			if (providerConnectionPoint.InterfaceType != consumerConnectionPoint.InterfaceType)
			{
				if (throwOnError)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_NoCommonInterface", providerConnectionPoint.DisplayName, provider.ID, consumerConnectionPoint.DisplayName, consumer.ID));
				}
				return false;
			}
			ConnectionInterfaceCollection secondaryInterfaces = providerConnectionPoint.GetSecondaryInterfaces(control);
			if (!consumerConnectionPoint.SupportsConnection(control2, secondaryInterfaces))
			{
				if (throwOnError)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_IncompatibleSecondaryInterfaces", consumerConnectionPoint.DisplayName, consumer.ID, providerConnectionPoint.DisplayName, provider.ID));
				}
				return false;
			}
		}
		else
		{
			Type type = transformer.GetType();
			if (HttpContext.Current != null && !base.AvailableTransformers.Contains(type))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_TransformerNotAvailable", type.FullName));
			}
			Type consumerType = WebPartTransformerAttribute.GetConsumerType(type);
			Type providerType = WebPartTransformerAttribute.GetProviderType(type);
			if (providerConnectionPoint.InterfaceType != consumerType)
			{
				if (throwOnError)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_IncompatibleProviderTransformer", providerConnectionPoint.DisplayName, provider.ID, type.FullName));
				}
				return false;
			}
			if (providerType != consumerConnectionPoint.InterfaceType)
			{
				if (throwOnError)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_IncompatibleConsumerTransformer", type.FullName, consumerConnectionPoint.DisplayName, consumer.ID));
				}
				return false;
			}
			if (!consumerConnectionPoint.SupportsConnection(control2, new ConnectionInterfaceCollection()))
			{
				if (throwOnError)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_ConsumerRequiresSecondaryInterfaces", consumerConnectionPoint.DisplayName, consumer.ID));
				}
				return false;
			}
		}
		return true;
	}

	private List<SPWebPartConnection> SPConnectionsToActivate()
	{
		List<SPWebPartConnection> list = new List<SPWebPartConnection>();
		HybridDictionary spConnectionIDs = new HybridDictionary();
		SPWebPartConnection[] array = new SPWebPartConnection[SPStaticConnections.Count + SPDynamicConnections.Count];
		SPStaticConnections.CopyTo(array, 0);
		SPDynamicConnections.CopyTo(array, SPStaticConnections.Count);
		SPWebPartConnection[] array2 = array;
		foreach (SPWebPartConnection spConnection in array2)
		{
			SPConnectionsToActivateHelper(spConnection, spConnectionIDs, list);
		}
		List<SPWebPartConnection> list2 = new List<SPWebPartConnection>(list);
		foreach (SPWebPartConnection item in list2)
		{
			if (item.IsShared)
			{
				continue;
			}
			ArrayList arrayList = new ArrayList();
			foreach (SPWebPartConnection item2 in list)
			{
				if (item != item2 && item2.IsShared && item.ConflictsWith(item2))
				{
					arrayList.Add(item2);
				}
			}
			foreach (SPWebPartConnection item3 in arrayList)
			{
				SPDisconnectWebParts(item3);
				list.Remove(item3);
			}
		}
		list2.Clear();
		list2.AddRange(list);
		foreach (SPWebPartConnection item4 in list2)
		{
			if (!item4.IsShared || item4.IsStatic)
			{
				continue;
			}
			ArrayList arrayList2 = new ArrayList();
			foreach (SPWebPartConnection item5 in list)
			{
				if (item4 != item5 && item5.IsStatic && item4.ConflictsWith(item5))
				{
					arrayList2.Add(item5);
				}
			}
			foreach (SPWebPartConnection item6 in arrayList2)
			{
				SPDisconnectWebParts(item6);
				list.Remove(item6);
			}
		}
		List<SPWebPartConnection> list3 = new List<SPWebPartConnection>();
		foreach (SPWebPartConnection item7 in list)
		{
			bool flag = false;
			foreach (SPWebPartConnection item8 in list)
			{
				if (item7 != item8)
				{
					if (item7.ConflictsWithConsumer(item8))
					{
						SetConnectErrorMessageInternal(item7.Consumer, WebPartPageResource.GetString("SPWebPartConnection_Duplicate", item7.ConsumerConnectionPoint.DisplayName, item7.Consumer.DisplayTitle));
						flag = true;
					}
					if (item7.ConflictsWithProvider(item8))
					{
						SetConnectErrorMessageInternal(item7.Consumer, WebPartPageResource.GetString("SPWebPartConnection_Duplicate", item7.ProviderConnectionPoint.DisplayName, item7.Provider.DisplayTitle));
						flag = true;
					}
				}
			}
			if (!flag)
			{
				list3.Add(item7);
			}
		}
		if (list3.Count > 1)
		{
			ThrowIfCyclePresent(list3);
		}
		SPStaticConnections.SetReadOnlyExceptionKey("SPStaticConnections");
		SPDynamicConnections.SetReadOnlyExceptionKey("SPDynamicConnections");
		return list3;
	}

	private void ThrowIfCyclePresent(List<SPWebPartConnection> finalSPConnectionsToActivate)
	{
		RuntimeConnectionCycleDetection runtimeConnectionCycleDetection = new RuntimeConnectionCycleDetection(finalSPConnectionsToActivate);
		runtimeConnectionCycleDetection.ThrowIfCyclePresent();
	}

	private void SPConnectionsToActivateHelper(SPWebPartConnection spConnection, IDictionary spConnectionIDs, List<SPWebPartConnection> spConnectionsToActivate)
	{
		string iD = spConnection.ID;
		if (string.IsNullOrEmpty(iD))
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_NoID"));
		}
		if (spConnectionIDs.Contains(iD))
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_DuplicateConnectionID", iD));
		}
		spConnectionIDs.Add(iD, null);
		if (spConnection.Deleted || !spConnection.IsEnabled || spConnection.IsCrossPageDisabled)
		{
			return;
		}
		System.Web.UI.WebControls.WebParts.WebPart provider = spConnection.Provider;
		if (provider == null)
		{
			if (spConnection.IsStatic)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_NoProvider", spConnection.ProviderID));
			}
			if (!spConnection.IsProviderStorageWebPart)
			{
				SPDisconnectWebParts(spConnection, saveChanges: true);
			}
			else
			{
				SPDisconnectWebParts(spConnection, saveChanges: false);
			}
			return;
		}
		System.Web.UI.WebControls.WebParts.WebPart consumer = spConnection.Consumer;
		if (consumer == null)
		{
			if (spConnection.IsStatic)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_NoConsumer", spConnection.ConsumerID));
			}
			if (spConnection.IsProviderStorageWebPart)
			{
				SPDisconnectWebParts(spConnection, saveChanges: true);
			}
			else
			{
				SPDisconnectWebParts(spConnection, saveChanges: false);
			}
		}
		else
		{
			if (provider is ProxyWebPart || consumer is ProxyWebPart)
			{
				return;
			}
			Control control = ToControl(provider);
			Control control2 = ToControl(consumer);
			bool flag = false;
			if (control2 is XsltListViewWebPart && spConnection.ConsumerConnectionPointID == "ListViewFilterConsumer_WPQ_")
			{
				spConnection.ConsumerConnectionPointID = "DFWP Filter Consumer ID";
				flag = true;
			}
			if (control is XsltListViewWebPart && spConnection.ProviderConnectionPointID == "ListViewRowProvider_WPQ_")
			{
				spConnection.ProviderConnectionPointID = "DFWP Row Provider ID";
				flag = true;
			}
			if (flag)
			{
				SPDisconnectWebParts(spConnection, saveChanges: true);
				SPConnectWebParts(spConnection.Provider, spConnection.ProviderConnectionPoint, spConnection.Consumer, spConnection.ConsumerConnectionPoint, spConnection.Transformer, bCheck: false);
			}
			if (control == control2)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_CantConnectToSelf"));
			}
			ProviderConnectionPoint providerConnectionPoint = spConnection.ProviderConnectionPoint;
			if (providerConnectionPoint == null)
			{
				SetConnectErrorMessageInternal(consumer, WebPartPageResource.GetString("SPWebPartConnection_NoProviderConnectionPoint", spConnection.ProviderConnectionPointID, provider.DisplayTitle));
				return;
			}
			ConsumerConnectionPoint consumerConnectionPoint = spConnection.ConsumerConnectionPoint;
			if (consumerConnectionPoint == null)
			{
				SetConnectErrorMessageInternal(consumer, WebPartPageResource.GetString("SPWebPartConnection_NoConsumerConnectionPoint", spConnection.ConsumerConnectionPointID, consumer.DisplayTitle));
			}
			else
			{
				spConnectionsToActivate.Add(spConnection);
			}
		}
	}

	private WebPartConnection CreateAspConnection(SPWebPartConnection spConnection)
	{
		WebPartConnection webPartConnection = new WebPartConnection();
		webPartConnection.ID = spConnection.ID;
		webPartConnection.ProviderID = spConnection.ProviderID;
		webPartConnection.ConsumerID = spConnection.ConsumerID;
		webPartConnection.ProviderConnectionPointID = spConnection.ProviderConnectionPointID;
		webPartConnection.ConsumerConnectionPointID = spConnection.ConsumerConnectionPointID;
		if (spConnection.Transformer != null)
		{
			SetTransformer(webPartConnection, spConnection.Transformer);
		}
		SetIsShared(webPartConnection, Scope == PersonalizationScope.Shared);
		SetIsStatic(webPartConnection, isStatic: false);
		return webPartConnection;
	}

	public override WebPartConnection ConnectWebParts(System.Web.UI.WebControls.WebParts.WebPart provider, ProviderConnectionPoint providerConnectionPoint, System.Web.UI.WebControls.WebParts.WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, WebPartTransformer transformer)
	{
		SPWebPartConnection sPWebPartConnection = null;
		IsPlainAspConnectionCore(provider, providerConnectionPoint, consumer, consumerConnectionPoint, throwOnError: true);
		sPWebPartConnection = SPConnectWebParts(provider, providerConnectionPoint, consumer, consumerConnectionPoint, transformer);
		return GetAspConnection(sPWebPartConnection);
	}

	public SPWebPartConnection SPConnectWebParts(System.Web.UI.WebControls.WebParts.WebPart provider, ProviderConnectionPoint providerConnectionPoint, System.Web.UI.WebControls.WebParts.WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint)
	{
		return SPConnectWebParts(provider, providerConnectionPoint, consumer, consumerConnectionPoint, null);
	}

	public SPWebPartConnection SPConnectWebParts(System.Web.UI.WebControls.WebParts.WebPart provider, ProviderConnectionPoint providerConnectionPoint, System.Web.UI.WebControls.WebParts.WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, WebPartTransformer transformer)
	{
		return SPConnectWebParts(provider, providerConnectionPoint, consumer, consumerConnectionPoint, transformer, bCheck: true);
	}

	internal SPWebPartConnection SPConnectWebParts(System.Web.UI.WebControls.WebParts.WebPart provider, ProviderConnectionPoint providerConnectionPoint, System.Web.UI.WebControls.WebParts.WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, WebPartTransformer transformer, bool bCheck)
	{
		if (bCheck)
		{
			CanSPConnectWebPartsCore(provider, providerConnectionPoint, consumer, consumerConnectionPoint, transformer, throwOnError: true);
		}
		if (SPDynamicConnections.IsReadOnly)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_ConnectTooLate"));
		}
		WebPartConnectionsCancelEventArgs e = new WebPartConnectionsCancelEventArgs(provider, providerConnectionPoint, consumer, consumerConnectionPoint);
		OnWebPartsConnecting(e);
		if (e.Cancel)
		{
			return null;
		}
		Control control = ToControl(provider);
		Control control2 = ToControl(consumer);
		SPWebPartConnection sPWebPartConnection = new SPWebPartConnection();
		sPWebPartConnection.ID = CreateDynamicConnectionID();
		sPWebPartConnection.ProviderID = control.ID;
		sPWebPartConnection.ConsumerID = control2.ID;
		sPWebPartConnection.ProviderConnectionPointID = providerConnectionPoint.ID;
		sPWebPartConnection.ConsumerConnectionPointID = consumerConnectionPoint.ID;
		if (transformer != null)
		{
			SetTransformer(sPWebPartConnection, transformer);
		}
		SetIsShared(sPWebPartConnection, Scope == PersonalizationScope.Shared);
		SetIsStatic(sPWebPartConnection, isStatic: false);
		SPDynamicConnections.Add(sPWebPartConnection);
		SetIsWebPartConnectionsDirty(isDirty: true);
		if (IsPlainAspConnection(sPWebPartConnection))
		{
			WebPartConnection value = CreateAspConnection(sPWebPartConnection);
			AspDynamicConnections.Add(value);
		}
		m_hasDataChanged = true;
		bool flag = IsV2Interface(provider, providerConnectionPoint.ID);
		bool flag2 = IsV2Interface(consumer, consumerConnectionPoint.ID);
		if (flag || flag2)
		{
			_v2ConnectionsLoaded = false;
		}
		OnWebPartsConnected(new WebPartConnectionsEventArgs(provider, providerConnectionPoint, consumer, consumerConnectionPoint));
		((SPWebPartPersonalization)base.Personalization).SetWebPartDirty(sPWebPartConnection.Provider);
		((SPWebPartPersonalization)base.Personalization).SetWebPartDirty(sPWebPartConnection.Consumer);
		return sPWebPartConnection;
	}

	internal void SPDisconnectWebParts(System.Web.UI.WebControls.WebParts.WebPart provider, ProviderConnectionPoint providerConnectionPoint, System.Web.UI.WebControls.WebParts.WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint)
	{
		SPWebPartConnection sPConnection = GetSPConnection(provider, providerConnectionPoint, consumer, consumerConnectionPoint);
		if (sPConnection != null)
		{
			SPDisconnectWebParts(sPConnection);
		}
	}

	protected override void DisconnectWebPart(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		foreach (SPWebPartConnection sPWebPartConnection in SPWebPartConnections)
		{
			if (sPWebPartConnection.Provider == webPart || sPWebPartConnection.Consumer == webPart)
			{
				SPDisconnectWebParts(sPWebPartConnection);
			}
		}
	}

	internal void DisconnectWebPartInternal(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		DisconnectWebPart(webPart);
	}

	public override void DisconnectWebParts(WebPartConnection connection)
	{
		if (connection == null)
		{
			throw new ArgumentNullException("connection");
		}
		SPWebPartConnection sPConnection = GetSPConnection(connection);
		if (sPConnection != null)
		{
			SPDisconnectWebParts(sPConnection);
		}
	}

	public void SPDisconnectWebParts(SPWebPartConnection spConnection)
	{
		SPDisconnectWebParts(spConnection, saveChanges: true);
	}

	private void SPDisconnectWebParts(SPWebPartConnection spConnection, bool saveChanges)
	{
		base.Personalization.EnsureEnabled(ensureModifiable: true);
		if (spConnection == null)
		{
			throw new ArgumentNullException("spConnection");
		}
		System.Web.UI.WebControls.WebParts.WebPart provider = spConnection.Provider;
		ProviderConnectionPoint providerConnectionPoint = spConnection.ProviderConnectionPoint;
		System.Web.UI.WebControls.WebParts.WebPart consumer = spConnection.Consumer;
		ConsumerConnectionPoint consumerConnectionPoint = spConnection.ConsumerConnectionPoint;
		WebPartConnectionsCancelEventArgs e = new WebPartConnectionsCancelEventArgs(provider, providerConnectionPoint, consumer, consumerConnectionPoint);
		OnWebPartsDisconnecting(e);
		if (e.Cancel)
		{
			return;
		}
		if (consumer is XsltListViewWebPart && spConnection.Transformer is SPRowToParametersTransformer)
		{
			string[] consumerFieldNames = ((SPRowToParametersTransformer)spConnection.Transformer).ConsumerFieldNames;
			foreach (string key in consumerFieldNames)
			{
				((XsltListViewWebPart)consumer).FilterOperations.Remove(key);
			}
		}
		WebPartConnectionsEventArgs e2 = new WebPartConnectionsEventArgs(provider, providerConnectionPoint, consumer, consumerConnectionPoint);
		foreach (SPWebPartConnection sPStaticConnection in SPStaticConnections)
		{
			if (sPStaticConnection == spConnection)
			{
				if (SPStaticConnections.IsReadOnly)
				{
					throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartManager_DisconnectTooLate"));
				}
				if (SPConnectionDeleted(sPStaticConnection))
				{
					throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartManager_AlreadyDisconnected"));
				}
				sPStaticConnection.Deleted = true;
				m_hasDataChanged = true;
				SetIsWebPartConnectionsDirty(isDirty: true);
				if (saveChanges && sPStaticConnection.Provider != null && sPStaticConnection.Consumer != null)
				{
					((SPWebPartPersonalization)base.Personalization).SetWebPartDirty(sPStaticConnection.Provider);
					((SPWebPartPersonalization)base.Personalization).SetWebPartDirty(sPStaticConnection.Consumer);
				}
				OnWebPartsDisconnected(e2);
				return;
			}
		}
		foreach (SPWebPartConnection sPDynamicConnection in SPDynamicConnections)
		{
			if (sPDynamicConnection != spConnection)
			{
				continue;
			}
			if (SPDynamicConnections.IsReadOnly)
			{
				throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartManager_DisconnectTooLate"));
			}
			WebPartConnection webPartConnection = null;
			if (IsPlainAspConnection(spConnection))
			{
				webPartConnection = GetAspConnection(spConnection.Provider, spConnection.ProviderConnectionPoint, spConnection.Consumer, spConnection.ConsumerConnectionPoint);
			}
			if (ShouldRemoveSPConnection(sPDynamicConnection))
			{
				SPDynamicConnections.Remove(sPDynamicConnection);
				if (webPartConnection != null)
				{
					AspDynamicConnections.Remove(webPartConnection);
				}
			}
			else
			{
				if (SPConnectionDeleted(sPDynamicConnection))
				{
					throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartManager_AlreadyDisconnected"));
				}
				DeleteSPConnection(sPDynamicConnection);
				if (webPartConnection != null)
				{
					DeleteAspConnection(webPartConnection);
				}
			}
			m_hasDataChanged = true;
			SetIsWebPartConnectionsDirty(isDirty: true);
			if (saveChanges && sPDynamicConnection.Provider != null && sPDynamicConnection.Consumer != null)
			{
				((SPWebPartPersonalization)base.Personalization).SetWebPartDirty(sPDynamicConnection.Provider);
				((SPWebPartPersonalization)base.Personalization).SetWebPartDirty(sPDynamicConnection.Consumer);
			}
			OnWebPartsDisconnected(e2);
			return;
		}
		throw new ArgumentException(WebPartPageResource.GetString("SPWebPartManager_NoSPWebPartConnectionFound", spConnection));
	}

	private bool ShouldRemoveSPConnection(SPWebPartConnection spConnection)
	{
		if (spConnection.IsShared && Scope == PersonalizationScope.User)
		{
			return false;
		}
		return true;
	}

	private ICollection GetEnabledConnectionPoints(ICollection connectionPoints, System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (connectionPoints == null || webPart == null)
		{
			return null;
		}
		Control control = ToControl(webPart);
		ArrayList arrayList = new ArrayList();
		foreach (ConnectionPoint connectionPoint in connectionPoints)
		{
			if (connectionPoint.GetEnabled(control))
			{
				arrayList.Add(connectionPoint);
			}
		}
		return arrayList;
	}

	internal bool HasSPWebPartConnection(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		SPWebPartConnectionCollection sPWebPartConnectionCollection = null;
		sPWebPartConnectionCollection = ((WebPartDataOrigin.FromMarkup != m_webPartDataSet.DataOrigin) ? SPWebPartConnections : m_spDynamicConnections);
		if (sPWebPartConnectionCollection != null)
		{
			foreach (SPWebPartConnection item in sPWebPartConnectionCollection)
			{
				if (item.ProviderID == webPart.ID || item.ConsumerID == webPart.ID)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal ProviderConnectionPointCollection GetEnabledDirectProviderConnectionPoints(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		ICollection enabledConnectionPoints = GetEnabledConnectionPoints(GetDirectProviderConnectionPoints(webPart), webPart);
		return new ProviderConnectionPointCollection(enabledConnectionPoints);
	}

	internal ConsumerConnectionPointCollection GetEnabledDirectConsumerConnectionPoints(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		ICollection enabledConnectionPoints = GetEnabledConnectionPoints(GetDirectConsumerConnectionPoints(webPart), webPart);
		return new ConsumerConnectionPointCollection(enabledConnectionPoints);
	}

	internal ArrayList GetInterfaceGroups(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (_webPartInterfaceGroups == null)
		{
			_webPartInterfaceGroups = new HybridDictionary();
		}
		if (!_webPartInterfaceGroups.Contains(webPart))
		{
			ArrayList interfaceGroups = null;
			if (webPart is WebPart)
			{
				ArrayList interfaceProperties = ((WebPart)webPart).Connector.InterfaceProperties;
				if (interfaceProperties != null && interfaceProperties.Count > 0)
				{
					foreach (InterfaceProperties item in interfaceProperties)
					{
						item.ValidateV2InterfaceProperties((WebPart)webPart);
						AddInterfacePropertiesToInterfaceGroups(item, webPart, ref interfaceGroups);
					}
				}
			}
			ProviderConnectionPointCollection enabledDirectProviderConnectionPoints = GetEnabledDirectProviderConnectionPoints(webPart);
			if (enabledDirectProviderConnectionPoints != null && enabledDirectProviderConnectionPoints.Count > 0)
			{
				if (interfaceGroups == null)
				{
					interfaceGroups = new ArrayList();
				}
				foreach (ProviderConnectionPoint item2 in enabledDirectProviderConnectionPoints)
				{
					InterfaceProperties interfaceProperties3 = new InterfaceProperties(webPart, item2);
					AddInterfacePropertiesToInterfaceGroups(interfaceProperties3, webPart, ref interfaceGroups);
				}
			}
			ConsumerConnectionPointCollection enabledDirectConsumerConnectionPoints = GetEnabledDirectConsumerConnectionPoints(webPart);
			if (enabledDirectConsumerConnectionPoints != null && enabledDirectConsumerConnectionPoints.Count > 0)
			{
				if (interfaceGroups == null)
				{
					interfaceGroups = new ArrayList();
				}
				foreach (ConsumerConnectionPoint item3 in enabledDirectConsumerConnectionPoints)
				{
					InterfaceProperties interfaceProperties4 = new InterfaceProperties(webPart, item3);
					AddInterfacePropertiesToInterfaceGroups(interfaceProperties4, webPart, ref interfaceGroups);
				}
			}
			_webPartInterfaceGroups.Add(webPart, interfaceGroups);
		}
		return (ArrayList)_webPartInterfaceGroups[webPart];
	}

	private void AddInterfacePropertiesToInterfaceGroups(InterfaceProperties interfaceProperties, System.Web.UI.WebControls.WebParts.WebPart webPart, ref ArrayList interfaceGroups)
	{
		if (interfaceGroups == null)
		{
			interfaceGroups = new ArrayList();
		}
		if (webPart is WebPart && interfaceProperties.IsV2Type)
		{
			interfaceProperties.ValidateV2InterfaceProperties((WebPart)webPart);
		}
		if (interfaceGroups.Count >= 12)
		{
			throw new ConnectionValidationException(webPart, WebPartPageResource.GetString("CommunicationMaxInterfaceLimitReached", WebPart.GetEffectiveTitleUnencoded(webPart)), disableMenus: true);
		}
		foreach (InterfaceGroup interfaceGroup in interfaceGroups)
		{
			if (interfaceGroup.InterfaceProperties.InterfaceName == interfaceProperties.InterfaceName)
			{
				throw new ConnectionValidationException(webPart, WebPartPageResource.GetString("CommunicationDuplicateInterfaceName", interfaceProperties.InterfaceName, WebPart.GetEffectiveTitleUnencoded(webPart)), disableMenus: true);
			}
		}
		InterfaceGroup value = new InterfaceGroup(interfaceProperties);
		interfaceGroups.Add(value);
	}

	public override ProviderConnectionPointCollection GetProviderConnectionPoints(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (m_providerConnectionPointsCache == null)
		{
			m_providerConnectionPointsCache = new HybridDictionary();
		}
		if (!m_providerConnectionPointsCache.Contains(webPart))
		{
			ProviderConnectionPointCollection value = null;
			if (webPart is WebPart)
			{
				ArrayList arrayList = new ArrayList();
				ProviderConnectionPointCollection providerConnectionPointsOnConnectionAgent = ((WebPart)webPart).ProviderConnectionPointsOnConnectionAgent;
				if (providerConnectionPointsOnConnectionAgent != null && providerConnectionPointsOnConnectionAgent.Count > 0)
				{
					foreach (ProviderConnectionPoint item in providerConnectionPointsOnConnectionAgent)
					{
						arrayList.Add(item);
					}
				}
				ProviderConnectionPointCollection directProviderConnectionPoints = GetDirectProviderConnectionPoints(webPart);
				if (directProviderConnectionPoints != null && directProviderConnectionPoints.Count > 0)
				{
					foreach (ProviderConnectionPoint item2 in directProviderConnectionPoints)
					{
						arrayList.Add(item2);
					}
				}
				value = new ProviderConnectionPointCollection(arrayList);
			}
			else if (webPart != null)
			{
				value = GetDirectProviderConnectionPoints(webPart);
			}
			m_providerConnectionPointsCache.Add(webPart, value);
		}
		return (ProviderConnectionPointCollection)m_providerConnectionPointsCache[webPart];
	}

	internal ProviderConnectionPointCollection GetDirectProviderConnectionPoints(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			return null;
		}
		return base.GetProviderConnectionPoints(webPart);
	}

	public override ConsumerConnectionPointCollection GetConsumerConnectionPoints(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (m_consumerConnectionPointsCache == null)
		{
			m_consumerConnectionPointsCache = new HybridDictionary();
		}
		if (!m_consumerConnectionPointsCache.Contains(webPart))
		{
			ConsumerConnectionPointCollection value = null;
			if (webPart is WebPart)
			{
				ArrayList arrayList = new ArrayList();
				ConsumerConnectionPointCollection consumerConnectionPointsOnConnectionAgent = ((WebPart)webPart).ConsumerConnectionPointsOnConnectionAgent;
				if (consumerConnectionPointsOnConnectionAgent != null && consumerConnectionPointsOnConnectionAgent.Count > 0)
				{
					foreach (ConsumerConnectionPoint item in consumerConnectionPointsOnConnectionAgent)
					{
						arrayList.Add(item);
					}
				}
				ConsumerConnectionPointCollection directConsumerConnectionPoints = GetDirectConsumerConnectionPoints(webPart);
				if (directConsumerConnectionPoints != null && directConsumerConnectionPoints.Count > 0)
				{
					foreach (ConsumerConnectionPoint item2 in directConsumerConnectionPoints)
					{
						arrayList.Add(item2);
					}
				}
				value = new ConsumerConnectionPointCollection(arrayList);
			}
			else if (webPart != null)
			{
				value = GetDirectConsumerConnectionPoints(webPart);
			}
			m_consumerConnectionPointsCache.Add(webPart, value);
		}
		return (ConsumerConnectionPointCollection)m_consumerConnectionPointsCache[webPart];
	}

	internal ConsumerConnectionPointCollection GetDirectConsumerConnectionPoints(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			return null;
		}
		return base.GetConsumerConnectionPoints(webPart);
	}

	internal bool IsV2Interface(System.Web.UI.WebControls.WebParts.WebPart webPart, string ConnectionPointID)
	{
		if (webPart is WebPart && ((WebPart)webPart).InterfaceProperties != null && ((WebPart)webPart).InterfaceProperties.Count > 0)
		{
			foreach (InterfaceProperties interfaceProperty in ((WebPart)webPart).InterfaceProperties)
			{
				if (interfaceProperty.InterfaceName == ConnectionPointID)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal bool IsAspInterface(System.Web.UI.WebControls.WebParts.WebPart webPart, string ConnectionPointID)
	{
		ProviderConnectionPointCollection directProviderConnectionPoints = GetDirectProviderConnectionPoints(webPart);
		ConsumerConnectionPointCollection directConsumerConnectionPoints = GetDirectConsumerConnectionPoints(webPart);
		if (directProviderConnectionPoints != null && directProviderConnectionPoints.Count > 0 && directProviderConnectionPoints[ConnectionPointID] != null)
		{
			return true;
		}
		if (directConsumerConnectionPoints != null && directConsumerConnectionPoints.Count > 0 && directConsumerConnectionPoints[ConnectionPointID] != null)
		{
			return true;
		}
		return false;
	}

	internal SPWebPartConnection GetSPConnection(string providerID, string providerConnectionPointID, string consumerID, string consumerConnectionPointID)
	{
		if (string.IsNullOrEmpty(providerID) || string.IsNullOrEmpty(providerConnectionPointID) || string.IsNullOrEmpty(consumerID) || string.IsNullOrEmpty(consumerConnectionPointID))
		{
			return null;
		}
		foreach (SPWebPartConnection sPWebPartConnection in SPWebPartConnections)
		{
			if (sPWebPartConnection.ProviderID == providerID && sPWebPartConnection.ProviderConnectionPointID == providerConnectionPointID && sPWebPartConnection.ConsumerID == consumerID && sPWebPartConnection.ConsumerConnectionPointID == consumerConnectionPointID)
			{
				return sPWebPartConnection;
			}
		}
		return null;
	}

	internal SPWebPartConnection GetSPConnection(System.Web.UI.WebControls.WebParts.WebPart provider, ProviderConnectionPoint providerConnectionPoint, System.Web.UI.WebControls.WebParts.WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint)
	{
		if (provider == null || providerConnectionPoint == null || consumer == null || consumerConnectionPoint == null)
		{
			return null;
		}
		return GetSPConnection(provider.ID, providerConnectionPoint.ID, consumer.ID, consumerConnectionPoint.ID);
	}

	internal SPWebPartConnection GetSPConnection(WebPartConnection connection)
	{
		if (connection == null)
		{
			return null;
		}
		return GetSPConnection(connection.Provider, connection.ProviderConnectionPoint, connection.Consumer, connection.ConsumerConnectionPoint);
	}

	internal WebPartConnection GetAspConnection(string providerID, string providerConnectionPointID, string consumerID, string consumerConnectionPointID)
	{
		if (string.IsNullOrEmpty(providerID) || string.IsNullOrEmpty(providerConnectionPointID) || string.IsNullOrEmpty(consumerID) || string.IsNullOrEmpty(consumerConnectionPointID))
		{
			return null;
		}
		foreach (WebPartConnection aspConnection in AspConnections)
		{
			if (aspConnection.ProviderID == providerID && aspConnection.ProviderConnectionPointID == providerConnectionPointID && aspConnection.ConsumerID == consumerID && aspConnection.ConsumerConnectionPointID == consumerConnectionPointID)
			{
				return aspConnection;
			}
		}
		return null;
	}

	internal WebPartConnection GetAspConnection(System.Web.UI.WebControls.WebParts.WebPart provider, ProviderConnectionPoint providerConnectionPoint, System.Web.UI.WebControls.WebParts.WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint)
	{
		if (provider == null || providerConnectionPoint == null || consumer == null || consumerConnectionPoint == null)
		{
			return null;
		}
		return GetAspConnection(provider.ID, providerConnectionPoint.ID, consumer.ID, consumerConnectionPoint.ID);
	}

	internal WebPartConnection GetAspConnection(SPWebPartConnection spConnection)
	{
		if (spConnection == null)
		{
			return null;
		}
		return GetAspConnection(spConnection.Provider, spConnection.ProviderConnectionPoint, spConnection.Consumer, spConnection.ConsumerConnectionPoint);
	}

	protected override void ActivateConnections()
	{
		using (new SPMonitoredScope("Activate web part connections", TraceSeverity.Verbose, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			if (base.StaticConnections.Count > 0)
			{
				throw new ArgumentException(WebPartPageResource.GetString("SPWebPartManager_NoStaticConnectionsAllowed"));
			}
			if (Web.AllowP2P)
			{
				if (InDesignMode)
				{
					CreateConnectionDesigner();
				}
				foreach (SPWebPartConnection item in SPConnectionsToActivate())
				{
					item.Activate();
				}
			}
			ActivateV2ConnectionsAndSharePointDataFetch();
			if (Web.AllowP2P)
			{
				RegisterConnectionScriptAndFormFields();
				if (!string.IsNullOrEmpty(ErrorMessage))
				{
					ScriptBuilder scriptBuilder = new ScriptBuilder(includeScriptTags: false);
					scriptBuilder.AddStatement("alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ErrorMessage) + "');");
					SPPageContentManager.RegisterStartupScript(Page, typeof(SPWebPartManager), "ErrorMsgAlert", scriptBuilder.ScriptText);
				}
			}
		}
	}

	internal void ActivateConnectionsOnDemand()
	{
		ActivateConnections();
	}

	internal void AddTextBlock(string text)
	{
		if (m_textBlocks == null)
		{
			m_textBlocks = new StringBuilder();
		}
		m_textBlocks.Append(text);
	}

	private void RegisterConnectionScriptAndFormFields()
	{
		if (ConnectionDesigner != null && InDesignMode && !DownLevelRender && !DisableConnectionsMenus)
		{
			try
			{
				ConnectionDesigner.RegisterScriptAndFormFields();
			}
			catch (ConnectionFailedException ex)
			{
				RegisterConnectionFailedScript(ex.Message);
			}
			catch (ConnectionValidationException ex2)
			{
				ConnectionDesigner.ErrorConnectionsDesign(ex2.Part, ex2.Message, ex2.DisableMenus);
			}
		}
	}

	[SharePointPermission(SecurityAction.Assert, Unrestricted = true)]
	private void CreateWebPartsFromRowSetData(bool onlyInitializeClosedWebParts)
	{
		List<System.Web.UI.WebControls.WebParts.WebPart> list = null;
		SafeControls safeControls = null;
		bool flag = false;
		if (m_webPartDataSet.Count < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (m_registeredWebParts == null && m_webPartDataSet.Count > 0)
		{
			m_registeredWebParts = new HybridDictionary(m_webPartDataSet.Count);
			m_registeredWebPartIds = new HybridDictionary(m_webPartDataSet.Count);
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(WebPartNameTable.GlobalNameTable());
		ShouldValidateWebPartProperties = false;
		bool flag2 = null != HttpContext.Current;
		bool flag3 = false;
		if (flag2)
		{
			SetupExplicitStorageKey();
			flag3 = ExplicitStorageKey != Guid.Empty;
		}
		m_closedWebPartCount = 0;
		m_uninitalizedClosedWebParts = false;
		string name = SPResource.GetString("SPAddWebPartWithError");
		m_webPartDataSet.Index = 0;
		for (; m_webPartDataSet.Index < m_webPartDataSet.Count; m_webPartDataSet.Index++)
		{
			if (flag3 && m_webPartDataSet.StorageKey != ExplicitStorageKey)
			{
				continue;
			}
			bool flag4 = false;
			if (m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase)
			{
				flag4 = !((WebPartResultSet)m_webPartDataSet).IsIncluded;
				if (!flag4 && onlyInitializeClosedWebParts)
				{
					continue;
				}
			}
			WebPartType webPartType = m_webPartDataSet.WebPartType;
			if (webPartType != WebPartType.Shared)
			{
				m_personalizationCount++;
			}
			if (m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase && flag4 && m_onPage && !onlyInitializeClosedWebParts)
			{
				m_closedWebPartCount++;
				m_uninitalizedClosedWebParts = true;
				continue;
			}
			System.Web.UI.WebControls.WebParts.WebPart webPart = null;
			Guid guid = Guid.Empty;
			using (new SPMonitoredScope(name, TraceSeverity.Verbose, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
			{
				Type type = null;
				if (m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase)
				{
					guid = ((WebPartResultSet)m_webPartDataSet).WebPartTypeID;
				}
				string source = m_webPartDataSet.Source;
				if (!string.IsNullOrEmpty(source))
				{
					try
					{
						if (safeControls == null && !m_disableSafeControlsCheck)
						{
							safeControls = Web.SafeControls;
						}
						ShouldValidateWebPartProperties = true;
						webPart = CompressWebPartNoSave(flag4);
						if (m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase)
						{
							type = webPart.GetType();
							webPart = FixupListWebParts(webPart, type, flag4);
						}
						else if (m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup && webPart != null && m_webPartDataSet is WebPartMarkupDataSet webPartMarkupDataSet && webPart is IListWebPart)
						{
							IListWebPart listWebPart = (IListWebPart)webPart;
							if (!webPartMarkupDataSet.IsFieldNull(WebPartMarkupDataSet.WebPartMarkupFields.ListName) && !string.IsNullOrEmpty(webPartMarkupDataSet.ListName))
							{
								Guid guid2 = Guid.Empty;
								if (SPUtility.TryParseGuid(webPartMarkupDataSet.ListName, out guid2))
								{
									listWebPart.ListId = guid2;
								}
								else
								{
									ULS.SendTraceTag(926444653u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Failed to convert the list name {0} to a Guid. When creating an IListWebPart from markup, the ListName must be the SPList Id Guid in string format. This conversion failure will be ignored and operation will continue. This web part will not have a SPList association", webPartMarkupDataSet.ListName);
								}
							}
							if (!webPartMarkupDataSet.IsFieldNull(WebPartMarkupDataSet.WebPartMarkupFields.Type) && -1 != webPartMarkupDataSet.Type)
							{
								listWebPart.PageType = (PAGETYPE)webPartMarkupDataSet.Type;
							}
							if (!webPartMarkupDataSet.IsFieldNull(WebPartMarkupDataSet.WebPartMarkupFields.Flags) && -1 != webPartMarkupDataSet.Flags)
							{
								listWebPart.ViewFlags = (SPViewFlags)webPartMarkupDataSet.Flags;
							}
							if (!webPartMarkupDataSet.IsFieldNull(WebPartMarkupDataSet.WebPartMarkupFields.BaseViewId) && -1 != webPartMarkupDataSet.BaseViewId)
							{
								listWebPart.ViewId = webPartMarkupDataSet.BaseViewId;
							}
						}
						if (m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup && webPart != null)
						{
							IPersonalizable personalizable = webPart as IPersonalizable;
							SPUserCodeWebPart sPUserCodeWebPart = webPart as SPUserCodeWebPart;
							if (personalizable != null || sPUserCodeWebPart != null || EffectiveWebPartType.AspNet == GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Store) || m_web.IsMultilingual)
							{
								if (m_wpm == null)
								{
									try
									{
										m_wpm = m_web.GetLimitedWebPartManager(m_initialState.PageUrl.ToString(), PersonalizationScope.Shared);
									}
									catch
									{
									}
								}
								if (m_wpm != null && m_wpm.WebParts.TryGetWebPart(m_webPartDataSet.StorageKey, out var webPart2) && WebPartTypeInfo.GetWebPartTypeInfo(webPart).WebPartTypeId == WebPartTypeInfo.GetWebPartTypeInfo(webPart2).WebPartTypeId)
								{
									TransferNonMarkupProperties(m_wpm.WebPartManager, webPart2, this, webPart);
								}
							}
						}
						ShouldValidateWebPartProperties = false;
						if (WebPartType.Personalized == webPartType)
						{
							WebPartResultSet webPartResultSet = m_webPartDataSet as WebPartResultSet;
							type = safeControls.GetTypeFromGuid(Web.IsAppWeb, guid, webPartResultSet.SolutionId, webPartResultSet.SolutionWebId, webPartResultSet.AssemblyFullName, webPartResultSet.TypeFullName, throwIfNotSafe: true);
							BinaryWebPartDeserializer binaryWebPartDeserializer = BinaryWebPartDeserializer.CreateBinaryDeserializer(this, new SPSerializationBinder(this), xmlNamespaceManager, guid, webPartResultSet.AssemblyFullName, webPartResultSet.TypeFullName, webPartResultSet.SolutionId, webPartResultSet.SolutionHash, webPartResultSet.SolutionValidatorsHash, webPartResultSet.SolutionValidationErrorUrl, webPartResultSet.SolutionValidationErrorMessage, webPartResultSet.PerUserProperties, webPartResultSet.AllUsersProperties, webPartResultSet.ID, webPartResultSet.Links, null, type, Web, null, BinaryWebPartDeserializerFlag.None, webPartResultSet.StorageKey, webPartResultSet.PropertyResources);
							webPart = binaryWebPartDeserializer.Deserialize();
							webPart = FixupListWebParts(webPart, type, flag4);
						}
						else if (!string.IsNullOrEmpty(m_webPartDataSet.ID))
						{
							webPart.ID = m_webPartDataSet.ID;
						}
					}
					catch (Exception e)
					{
						if (webPart == null)
						{
							SourceContent sourceContent = null;
							SourceContent contentFromSource = SourceContent.GetContentFromSource(new StringReader(source));
							string allDirectives = null;
							if (m_webPartDataSet is WebPartMarkupDataSet)
							{
								sourceContent = contentFromSource;
								allDirectives = ((WebPartMarkupDataSet)m_webPartDataSet).AllRegisterDirectives;
							}
							else if (contentFromSource.SrcType == "BADMARKUP")
							{
								try
								{
									sourceContent = GetOriginalSourceContentFromBadMarkup(contentFromSource, out allDirectives);
								}
								catch (Exception e2)
								{
									webPart = new ErrorWebPart(this, null, e2, !flag4);
									webPart.ID = m_webPartDataSet.ID;
								}
							}
							else
							{
								sourceContent = contentFromSource;
							}
							if (webPart == null)
							{
								webPart = new ErrorWebPart(this, type, e, !flag4, sourceContent, allDirectives);
								webPart.ID = m_webPartDataSet.ID;
							}
						}
					}
					ThrowIfPartIsNull(webPart);
					CompressedWebPartsToSave.Add(new CompressedWebPart(webPart, m_webPartDataSet.Index));
				}
				else
				{
					try
					{
						if (m_webPartDataSet is WebPartResultSet)
						{
							WebPartResultSet webPartResultSet2 = m_webPartDataSet as WebPartResultSet;
							if (safeControls == null)
							{
								safeControls = Web.SafeControls;
							}
							type = safeControls.GetTypeFromGuid(Web.IsAppWeb, guid, webPartResultSet2.SolutionId, webPartResultSet2.SolutionWebId, webPartResultSet2.AssemblyFullName, webPartResultSet2.TypeFullName, throwIfNotSafe: true);
							BinaryWebPartDeserializer binaryWebPartDeserializer2 = BinaryWebPartDeserializer.CreateBinaryDeserializer(this, new SPSerializationBinder(this), xmlNamespaceManager, guid, webPartResultSet2.AssemblyFullName, webPartResultSet2.TypeFullName, webPartResultSet2.SolutionId, webPartResultSet2.SolutionHash, webPartResultSet2.SolutionValidatorsHash, webPartResultSet2.SolutionValidationErrorUrl, webPartResultSet2.SolutionValidationErrorMessage, webPartResultSet2.PerUserProperties, webPartResultSet2.AllUsersProperties, webPartResultSet2.ID, webPartResultSet2.Links, null, type, Web, null, BinaryWebPartDeserializerFlag.None, webPartResultSet2.StorageKey, webPartResultSet2.PropertyResources);
							webPart = binaryWebPartDeserializer2.Deserialize();
							if (!IsValidMetrics(webPart.Width) || !IsValidMetrics(webPart.Height))
							{
								webPart = null;
								throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyHeightWidthInvalidUnitType"));
							}
							if (!(webPart is SPUserCodeWebPart))
							{
								Guid webPartTypeID = SPWebPartReflectionHelper.GetWebPartTypeID(webPart.GetType());
								if (guid != webPartTypeID)
								{
									string text = webPartResultSet2.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture);
									string @string = WebPartPageResource.GetString("UpgradedWebPartEventMsg", (null != FullUrl) ? FullUrl.ToString() : string.Empty, type.AssemblyQualifiedName, text, guid, webPartTypeID);
									ULSEvent.eventULS2122.Send(@string);
									WebPartTypeInfo webPartTypeInfo = WebPartTypeInfo.GetWebPartTypeInfo(webPart);
									Web.Request.UpdateWebPartTypeId(Web.Url, text, webPartTypeInfo.TpWebPartTypeId, webPartTypeInfo.TpAssembly, webPartTypeInfo.TpClass, webPartTypeInfo.TpSolutionId, webPartTypeInfo.TpSolutionWebId);
								}
							}
						}
					}
					catch (Exception e3)
					{
						if (webPart == null)
						{
							webPart = new ErrorWebPart(this, type, e3, logError: false);
							webPart.ID = m_webPartDataSet.ID;
							if (type == null && source == null)
							{
								((ErrorWebPart)webPart).FatalError = true;
								((ErrorWebPart)webPart).ErrorType = ErrorType.Unsafe;
							}
							else if (type != null && string.IsNullOrEmpty(source))
							{
								try
								{
									WebPartResultSet webPartResultSet3 = m_webPartDataSet as WebPartResultSet;
									int num = BinaryWebPartSerializer.SerializationVersion(webPartResultSet3.PerUserProperties, webPartResultSet3.AllUsersProperties);
									if (1 == num)
									{
										XmlReader xmlReader = new CompressedXmlReader(xmlNamespaceManager, webPartResultSet3.PerUserProperties, webPartResultSet3.AllUsersProperties);
										if (xmlReader.MoveToContent() != XmlNodeType.None)
										{
											XmlDocument xmlDocument = new XmlDocument();
											xmlDocument.Load(xmlReader);
											webPart = new ErrorWebPart(this, type, e3, logError: false, WebPartPageResource.GetString("CannotDeserialize"), xmlDocument.OuterXml, null, null);
											webPart.ID = m_webPartDataSet.ID;
										}
									}
									else
									{
										_ = 2;
									}
								}
								catch
								{
									webPart = new ErrorWebPart(this, type, e3, logError: false, WebPartPageResource.GetString("CannotDeserialize"));
									webPart.ID = m_webPartDataSet.ID;
									((ErrorWebPart)webPart).FatalError = true;
									((ErrorWebPart)webPart).ErrorType = ErrorType.Deserialize;
								}
							}
							if (!flag4)
							{
								((ErrorWebPart)webPart).LogError();
							}
						}
					}
					ThrowIfPartIsNull(webPart);
				}
				RegisterWebPart(webPart, allowDuplicateControlId: true);
				WebPart webPart3 = webPart as WebPart;
				try
				{
					WSSProps.SetIgnoreLayoutLocked(webPart, value: true, AttachedProperties);
					if (string.IsNullOrEmpty(source) && m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase)
					{
						webPart = FixupListWebParts(webPart, type, flag4);
					}
					WSSProps.SetStorageKeyInternal(webPart, m_webPartDataSet.StorageKey, AttachedProperties);
					SetSPWebPartType(webPart, webPartType);
					if (m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase)
					{
						WebPartResultSet webPartResultSet4 = m_webPartDataSet as WebPartResultSet;
						SetIsClosed(webPart, flag4, validate: false);
						if (webPart3 != null)
						{
							webPart3.Version = webPartResultSet4.Version;
							webPart3.PartCacheUpdate(this, webPartResultSet4.AllUsersCache, webPartResultSet4.PerUserCache);
						}
						webPart.ChromeState = WebPart.ConvertToAspPartChromeState(webPartResultSet4.FrameState);
					}
					string zoneID = MapToValidZoneID(m_webPartDataSet.ZoneId);
					SetZoneID(webPart, zoneID, validate: false);
					SetZoneIndex(webPart, (m_webPartDataSet.PartOrder >= 0) ? m_webPartDataSet.PartOrder : 0);
				}
				finally
				{
					WSSProps.SetIgnoreLayoutLocked(webPart, value: false, AttachedProperties);
				}
				WSSProps.SetIgnoreLayoutLocked(webPart, value: false, AttachedProperties);
				if (!(webPart is ErrorWebPart) && WSSProps.GetIsDirty(webPart, AttachedProperties) != EffectedProperties.None)
				{
					if (list == null)
					{
						list = new List<System.Web.UI.WebControls.WebParts.WebPart>(2);
					}
					list.Add(webPart);
				}
				if (m_limitedWebPartManager != null)
				{
					m_limitedWebPartManager.WebParts.Add(webPart);
				}
				else if (m_onPage && flag2 && !flag4 && (m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase || m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromRemoteRender))
				{
					AddDynamicWebPart(webPart);
					if (webPart.Zone == null && !webPart.IsClosed)
					{
						string text2 = string.Empty;
						if (m_initialState != null && null != m_initialState.PageUrl)
						{
							text2 = m_initialState.PageUrl.ToString();
						}
						ULS.SendTraceTag(275864u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "%s", string.Concat("Orphaned WebPart. WebPartId: ", webPart.ID, " StorageKey: ", m_webPartDataSet.StorageKey, " ZoneID: ", m_webPartDataSet.ZoneId, " PageUrl: ", text2, " DataOrigin: ", m_webPartDataSet.DataOrigin.ToString()));
						flag = true;
					}
				}
				SPMonitoredScope.Current.Name = (string.IsNullOrEmpty(webPart.Title) ? webPart.GetType().Name : webPart.Title);
			}
		}
		if (m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup)
		{
			ParseConnectionData();
		}
		if (m_wpm != null)
		{
			m_wpm.Dispose();
			m_wpm = null;
		}
		xmlNamespaceManager = null;
		if (m_compressedWebPartsToSave != null)
		{
			foreach (CompressedWebPart item in CompressedWebPartsToSave)
			{
				System.Web.UI.WebControls.WebParts.WebPart part = item.m_part;
				m_webPartDataSet.Index = item.m_index;
				SaveCompressedWebPart(part);
			}
			m_compressedWebPartsToSave = null;
		}
		ShouldValidateWebPartProperties = true;
		m_partsCreated = true;
		if (_documentDesigner != null)
		{
			_documentDesigner.Destroy();
			_documentDesigner = null;
		}
		if (HasPersonalizedParts)
		{
			SetPersonalizationScope(PersonalizationScope.User);
			((SPWebPartPersonalization)base.Personalization).SetScope(m_personalizationScope);
		}
		if (flag && base.Zones != null && base.Zones.Count > 0)
		{
			WebPartZoneBase webPartZoneBase = null;
			for (int num2 = base.Zones.Count - 1; num2 >= 0; num2--)
			{
				WebPartZoneBase webPartZoneBase2 = base.Zones[num2];
				if (!IsWikiWebpartZone(webPartZoneBase2))
				{
					webPartZoneBase = webPartZoneBase2;
					break;
				}
			}
			if (webPartZoneBase != null)
			{
				int num3 = -1;
				foreach (System.Web.UI.WebControls.WebParts.WebPart webPart7 in webPartZoneBase.WebParts)
				{
					if (webPart7.ZoneIndex > num3)
					{
						num3 = webPart7.ZoneIndex;
					}
				}
				foreach (System.Web.UI.WebControls.WebParts.WebPart webPart8 in base.WebParts)
				{
					if (webPart8.Zone == null && !webPart8.IsClosed)
					{
						RemoveWebPartFromControlCollection(webPart8);
						SetZoneID(webPart8, webPartZoneBase.ID, validate: false);
						num3++;
						SetZoneIndex(webPart8, num3);
						AddDynamicWebPart(webPart8);
					}
				}
			}
		}
		if (list != null)
		{
			bool flag5 = (PersonalizationScope.Shared == Scope && CanCustomizePages) || (Scope == PersonalizationScope.User && CanPersonalizeWebParts);
			if (flag5 || PersonalizationScope.Shared == Scope)
			{
				foreach (System.Web.UI.WebControls.WebParts.WebPart item2 in list)
				{
					try
					{
						if (PersonalizationScope.Shared == Scope)
						{
							SPLayoutProperties layoutProperties = new SPLayoutProperties(this, item2);
							SaveChanges(layoutProperties, skipRightsCheck: true, skipSafeAgainstScriptCheck: true);
						}
						else if (flag5)
						{
							EffectedProperties isDirty = WSSProps.GetIsDirty(item2, AttachedProperties);
							if (GetSPWebPartType(item2) == WebPartType.OnlyForMe || (GetSPWebPartType(item2) == WebPartType.Personalized && (EffectedProperties.User == isDirty || EffectedProperties.All == isDirty)))
							{
								System.Web.UI.WebControls.WebParts.WebPart webPart6 = ThrowIfInvalidStorageKey(WSSProps.GetStorageKey(item2, AttachedProperties));
								SPLayoutProperties layoutProperties2 = new SPLayoutProperties(this, webPart6);
								SaveChangesInternal(layoutProperties2, skipRightsCheck: false, skipSafeAgainstScriptCheck: true);
							}
						}
					}
					catch
					{
					}
					finally
					{
						WSSProps.SetIsDirty(item2, EffectedProperties.None, AttachedProperties);
					}
				}
			}
			list = null;
		}
		if (m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase && !onlyInitializeClosedWebParts)
		{
			LoadConnectionsState();
		}
		if (m_onPage && WebPartZones.Count > 0 && m_initialState.Count - m_closedWebPartCount > Utility.ConfigSettings.MaxZoneParts)
		{
			string text3 = WebPartPageResource.GetString("TooManyWebParts");
			ULSEvent.eventULS7049.Send(FullUrl.ToString(), text3);
			throw new MaxZonePartsExceededException(text3);
		}
	}

	internal void ThrowIfPartIsNull(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		if (part == null)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("UnexpectedError"));
		}
	}

	private bool MatchesValidSharepointAssemblyVersion(AssemblyName assembly)
	{
		AssemblyName[] sharepointAssemblyNames = SharepointAssemblyNames;
		foreach (AssemblyName assemblyName in sharepointAssemblyNames)
		{
			if (assemblyName.Version.Equals(assembly.Version))
			{
				return true;
			}
		}
		return false;
	}

	private void ParseConnectionData()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		bool flag = true;
		int num = 1 + m_connectionDataList.GetUpperBound(1);
		if (num == 0)
		{
			return;
		}
		if (_documentDesigner == null)
		{
			_documentDesigner = ((WebPartMarkupDataSet)m_webPartDataSet).documentDesigner;
		}
		RegisterDirectiveManager registerDirectiveManager = _documentDesigner.GetRegisterDirectiveManager();
		string text = null;
		bool flag2 = false;
		string fullName = typeof(System.Web.UI.WebControls.WebParts.WebPart).Assembly.FullName;
		AssemblyName assemblyName = new AssemblyName(Assembly.GetExecutingAssembly().FullName);
		foreach (RegisterDirective item in (RegisterDirectiveCollection)registerDirectiveManager.AllDirectives)
		{
			RegisterDirective val = item;
			try
			{
				AssemblyName assemblyName2 = new AssemblyName(val.Assembly);
				if (!val.IsImplicit && val.IsCustomControl && string.Compare(assemblyName2.Name, assemblyName.Name, ignoreCase: true, CultureInfo.InvariantCulture) == 0 && MatchesValidSharepointAssemblyVersion(assemblyName2) && assemblyName2.CultureInfo.Equals(assemblyName.CultureInfo) && string.Compare(BitConverter.ToString(assemblyName2.GetPublicKeyToken()), BitConverter.ToString(assemblyName.GetPublicKeyToken()), ignoreCase: true, CultureInfo.InvariantCulture) == 0 && string.Compare(val.Namespace, "Microsoft.SharePoint.WebPartPages", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					text = val.TagPrefix;
				}
			}
			catch (ArgumentException)
			{
			}
			if (val.IsCustomControl && string.Compare(val.Assembly, fullName, ignoreCase: true, CultureInfo.InvariantCulture) == 0 && string.Compare(val.Namespace, "System.Web.UI.WebControls.WebParts", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				flag2 = true;
			}
		}
		if (!flag2)
		{
			_documentDesigner.AddCustomControlRegisterDirective("asp", "System.Web.UI.WebControls.WebParts", fullName);
		}
		if (text != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<" + text + ":SPWebPartsConnectionBuilder runat=\"server\" id=\"connectionBuilder\">");
			stringBuilder.AppendLine("<SPWebPartConnections>");
			for (int i = 0; i < num; i++)
			{
				stringBuilder.AppendLine((string)m_connectionDataList[0, i]);
			}
			stringBuilder.AppendLine("</SPWebPartConnections>");
			stringBuilder.AppendLine("</" + text + ":SPWebPartsConnectionBuilder>");
			string text2 = stringBuilder.ToString();
			SPWebPartsConnectionBuilder sPWebPartsConnectionBuilder = null;
			try
			{
				sPWebPartsConnectionBuilder = _documentDesigner.ParseControl(text2) as SPWebPartsConnectionBuilder;
			}
			catch
			{
				flag = false;
			}
			if (flag && sPWebPartsConnectionBuilder != null && sPWebPartsConnectionBuilder.SPWebPartConnections.Count == num)
			{
				ScoopedConnections = sPWebPartsConnectionBuilder.SPWebPartConnections;
			}
			else if (num == 1)
			{
				BrokenConnections.Add((string)m_connectionDataList[0, 0]);
			}
			else
			{
				for (int j = 0; j < num; j++)
				{
					flag = true;
					stringBuilder.Remove(0, stringBuilder.Length);
					stringBuilder.AppendLine("<" + text + ":SPWebPartsConnectionBuilder runat=\"server\" id=\"connectionBuilder" + j + "\">");
					stringBuilder.AppendLine("<SPWebPartConnections>");
					stringBuilder.AppendLine((string)m_connectionDataList[0, j]);
					stringBuilder.AppendLine("</SPWebPartConnections>");
					stringBuilder.AppendLine("</" + text + ":SPWebPartsConnectionBuilder>");
					text2 = stringBuilder.ToString();
					try
					{
						sPWebPartsConnectionBuilder = _documentDesigner.ParseControl(text2) as SPWebPartsConnectionBuilder;
					}
					catch
					{
						flag = false;
					}
					if (flag && sPWebPartsConnectionBuilder != null && sPWebPartsConnectionBuilder.SPWebPartConnections.Count == 1)
					{
						ScoopedConnections.Add(sPWebPartsConnectionBuilder.SPWebPartConnections[0]);
					}
					else
					{
						BrokenConnections.Add((string)m_connectionDataList[0, j]);
					}
				}
			}
		}
		else
		{
			for (int k = 0; k < num; k++)
			{
				BrokenConnections.Add((string)m_connectionDataList[0, k]);
			}
		}
		if (ScoopedConnections == null || ScoopedConnections.Count <= 0)
		{
			return;
		}
		foreach (SPWebPartConnection scoopedConnection in ScoopedConnections)
		{
			SPDynamicConnections.Add(scoopedConnection);
		}
	}

	private void LoadWebPartsIntoManager()
	{
		if (m_limitedWebPartManager == null || !m_onPage || HttpContext.Current == null)
		{
			return;
		}
		m_attachedProperties = m_limitedWebPartManager.WebPartManager.AttachedProperties;
		m_personalizationCount = 0;
		foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in m_limitedWebPartManager.WebParts)
		{
			if (base.Internals.GetZoneID(webPart) == null)
			{
				string zoneID = GetZoneID(webPart);
				SetZoneID(webPart, zoneID, validate: false);
			}
			AddDynamicWebPart(webPart);
			if (GetSPWebPartType(webPart) != WebPartType.Shared)
			{
				m_personalizationCount++;
			}
		}
		if (HasPersonalizedParts)
		{
			SetPersonalizationScope(PersonalizationScope.User);
			((SPWebPartPersonalization)base.Personalization).SetScope(m_personalizationScope);
		}
		LoadConnectionsState();
	}

	private void LoadConnectionsState()
	{
		bool flag = false;
		foreach (SPWebPartConnection sPWebPartConnection in SPWebPartConnections)
		{
			flag = true;
			sPWebPartConnection.SetWebPartManager(this);
			if (sPWebPartConnection.IsCrossPage && sPWebPartConnection.IsCrossPageDisabled)
			{
				SPIgnoredCrossPageConnections.Add(sPWebPartConnection);
			}
			else
			{
				SPStaticConnections.Add(sPWebPartConnection);
			}
		}
		if (flag)
		{
			SetIsWebPartConnectionsDirty(isDirty: true);
		}
		foreach (System.Web.UI.WebControls.WebParts.WebPart supersetWebPart in SupersetWebParts)
		{
			LoadConnectionsState(supersetWebPart);
		}
		m_spConnectionsLoadedFromDB = true;
	}

	internal void LoadConnectionsState(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		LoadSPDynamicConnections(webPart, PersonalizationScope.Shared);
		LoadSPDynamicConnections(webPart, PersonalizationScope.User);
		LoadDeletedSPConnections(webPart, PersonalizationScope.Shared);
		LoadDeletedSPConnections(webPart, PersonalizationScope.User);
	}

	private void LoadSPDynamicConnections(System.Web.UI.WebControls.WebParts.WebPart webPart, PersonalizationScope scope)
	{
		SPAttachedProperty sPAttachedProperty = ((scope != PersonalizationScope.User) ? AttachedProperties.Get(webPart, "SPConnectionsShared") : AttachedProperties.Get(webPart, "SPConnectionsUser"));
		if (sPAttachedProperty == null || sPAttachedProperty.Value == null)
		{
			return;
		}
		SPConnectionsAttachedPropertyData sPConnectionsAttachedPropertyData = sPAttachedProperty.Value as SPConnectionsAttachedPropertyData;
		object[] array = null;
		if (sPConnectionsAttachedPropertyData != null)
		{
			array = sPConnectionsAttachedPropertyData.m_spDynamicConnectionState;
		}
		if (array == null)
		{
			return;
		}
		for (int i = 0; i < array.Length; i += 12)
		{
			string iD = (string)array[i];
			string consumerID = (string)array[i + 1];
			string consumerConnectionPointID = (string)array[i + 2];
			string providerID = (string)array[i + 3];
			string providerConnectionPointID = (string)array[i + 4];
			SPWebPartConnection sPWebPartConnection = new SPWebPartConnection();
			sPWebPartConnection.ID = iD;
			sPWebPartConnection.ConsumerID = consumerID;
			sPWebPartConnection.ConsumerConnectionPointID = consumerConnectionPointID;
			sPWebPartConnection.ProviderID = providerID;
			sPWebPartConnection.ProviderConnectionPointID = providerConnectionPointID;
			SetIsShared(sPWebPartConnection, scope == PersonalizationScope.Shared);
			SetIsStatic(sPWebPartConnection, isStatic: false);
			Type type = array[i + 5] as Type;
			if (type != null)
			{
				object savedState = array[i + 6];
				WebPartTransformer transformer = (WebPartTransformer)CreateObjectFromType(type);
				base.Internals.LoadConfigurationState(transformer, savedState);
				SetTransformer(sPWebPartConnection, transformer);
			}
			string crossPageConnectionID = (string)array[i + 7];
			string sourcePageUrl = (string)array[i + 8];
			string targetPageUrl = (string)array[i + 9];
			string crossPageSchema = (string)array[i + 10];
			sPWebPartConnection.CrossPageConnectionID = crossPageConnectionID;
			sPWebPartConnection.SourcePageUrl = sourcePageUrl;
			sPWebPartConnection.TargetPageUrl = targetPageUrl;
			sPWebPartConnection.CrossPageSchema = crossPageSchema;
			sPWebPartConnection.SetWebPartManager(this);
			if (sPWebPartConnection.IsCrossPage && sPWebPartConnection.IsCrossPageDisabled)
			{
				SPIgnoredCrossPageConnections.Add(sPWebPartConnection);
				continue;
			}
			SPDynamicConnections.Add(sPWebPartConnection);
			SetIsWebPartConnectionsDirty(isDirty: true);
			if (IsPlainAspConnection(sPWebPartConnection))
			{
				WebPartConnection value = CreateAspConnection(sPWebPartConnection);
				AspDynamicConnections.Add(value);
			}
		}
	}

	private void LoadDeletedSPConnections(System.Web.UI.WebControls.WebParts.WebPart webPart, PersonalizationScope scope)
	{
		SPAttachedProperty sPAttachedProperty = ((scope != PersonalizationScope.User) ? AttachedProperties.Get(webPart, "DeletedConnectionsShared") : AttachedProperties.Get(webPart, "DeletedConnectionsUser"));
		if (sPAttachedProperty == null || sPAttachedProperty.Value == null)
		{
			return;
		}
		string[] array = (string[])sPAttachedProperty.Value;
		if (array == null)
		{
			return;
		}
		foreach (string text in array)
		{
			SPWebPartConnection sPWebPartConnection = null;
			foreach (SPWebPartConnection sPStaticConnection in SPStaticConnections)
			{
				if (sPStaticConnection.ID == text)
				{
					sPWebPartConnection = sPStaticConnection;
					break;
				}
			}
			if (sPWebPartConnection == null)
			{
				foreach (SPWebPartConnection sPDynamicConnection in SPDynamicConnections)
				{
					if (sPDynamicConnection.ID == text)
					{
						sPWebPartConnection = sPDynamicConnection;
						break;
					}
				}
			}
			if (sPWebPartConnection != null)
			{
				DeleteSPConnection(sPWebPartConnection);
				if (IsPlainAspConnection(sPWebPartConnection))
				{
					WebPartConnection aspConnection = GetAspConnection(sPWebPartConnection);
					DeleteAspConnection(aspConnection);
				}
			}
			else
			{
				m_hasDataChanged = true;
				((SPWebPartPersonalization)base.Personalization).SetWebPartDirty(webPart);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override TransformerTypeCollection CreateAvailableTransformers()
	{
		TransformerTypeCollection transformerTypeCollection = base.CreateAvailableTransformers();
		ArrayList arrayList = new ArrayList(transformerTypeCollection.Count);
		foreach (Type item in transformerTypeCollection)
		{
			if (item == typeof(RowToParametersTransformer))
			{
				arrayList.Add(typeof(SPRowToParametersTransformer));
			}
			else
			{
				arrayList.Add(item);
			}
		}
		return new TransformerTypeCollection(arrayList);
	}

	internal WebPartTransformer GetTransformer(string typeName, string serializedConfig)
	{
		WebPartTransformer webPartTransformer = null;
		if (!string.IsNullOrEmpty(typeName))
		{
			Type typeFromAssembly = Utility.GetTypeFromAssembly(typeName, throwOnError: false, ignoreCase: false);
			if (typeFromAssembly != null)
			{
				if (typeFromAssembly.IsSubclassOf(typeof(WebPartTransformer)))
				{
					webPartTransformer = (WebPartTransformer)CreateObjectFromType(typeFromAssembly);
					SPSerializationBinderBase binder = new SPSerializationBinder(this);
					object savedState = Utility.DeserializeStringToObject(binder, serializedConfig);
					base.Internals.LoadConfigurationState(webPartTransformer, savedState);
				}
				else
				{
					ULS.SendTraceTag(537687371u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Type {0} attempted to be initialized and does not inherit from WebPartTransformer", typeName);
				}
			}
		}
		return webPartTransformer;
	}

	internal string GetSerializedConfig(WebPartTransformer transformer)
	{
		string result = null;
		if (transformer != null)
		{
			object obj = base.Internals.SaveConfigurationState(transformer);
			if (obj != null)
			{
				SPSerializationBinderBase binder = new SPSerializationBinder(this);
				result = Utility.SerializeObjectToString(binder, obj);
			}
		}
		return result;
	}

	internal void LoadConfigurationState(WebPartTransformer transformer, object savedState)
	{
		base.Internals.LoadConfigurationState(transformer, savedState);
	}

	internal object SaveConfigurationState(WebPartTransformer transformer)
	{
		return base.Internals.SaveConfigurationState(transformer);
	}

	internal void OpenClosedPart(System.Web.UI.WebControls.WebParts.WebPart webPart, WebPartZoneBase zone, int zoneIndex)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (zone == null)
		{
			throw new ArgumentNullException("zone");
		}
		try
		{
			m_openClosedPart = true;
			LoadWebPart(webPart, zone.ID, zoneIndex, isClosed: false);
		}
		finally
		{
			m_openClosedPart = false;
		}
	}

	internal void ClearPendingChanges()
	{
		m_pendingChangesList = null;
	}

	internal void SavePendingChanges()
	{
		foreach (SPLayoutProperties pendingChanges in PendingChangesList)
		{
			WPSaveSomeChanges(pendingChanges);
		}
	}

	internal int DetermineZoneIndexFromDroppedPartLocation(int newPartLocation, string zoneID)
	{
		int num = 0;
		IList list = SPGetAllWebPartsForZone(zoneID);
		if (list == null || list.Count < 1)
		{
			return 0;
		}
		if (newPartLocation == list.Count)
		{
			return ((System.Web.UI.WebControls.WebParts.WebPart)list[newPartLocation - 1]).ZoneIndex + 1;
		}
		int zoneIndex = ((System.Web.UI.WebControls.WebParts.WebPart)list[newPartLocation]).ZoneIndex;
		if (newPartLocation > 0)
		{
			int zoneIndex2 = ((System.Web.UI.WebControls.WebParts.WebPart)list[newPartLocation - 1]).ZoneIndex;
			if (zoneIndex - zoneIndex2 > 1)
			{
				return zoneIndex - 1;
			}
			return zoneIndex;
		}
		return 0;
	}

	internal int MakeSpaceForWebPart(System.Web.UI.WebControls.WebParts.WebPart webPartToPlace, int zoneIndex, string zoneID, bool storeInPendingChangesList)
	{
		if (string.IsNullOrEmpty(zoneID))
		{
			return 0;
		}
		IList list = SPGetAllWebPartsForZone(zoneID);
		if (list == null || list.Count < 1)
		{
			return 0;
		}
		int num = ((list.Count < 4) ? 1 : 2);
		int num2 = 0;
		if (zoneIndex > ((System.Web.UI.WebControls.WebParts.WebPart)list[list.Count - 1]).ZoneIndex)
		{
			num2 = ((zoneIndex != ((System.Web.UI.WebControls.WebParts.WebPart)list[list.Count - 1]).ZoneIndex + 1) ? zoneIndex : (((System.Web.UI.WebControls.WebParts.WebPart)list[list.Count - 1]).ZoneIndex + num));
		}
		else
		{
			int num3 = 0;
			int num4 = 0;
			int num5 = (num2 = zoneIndex);
			bool flag = false;
			bool flag2 = true;
			while (num3 < list.Count)
			{
				System.Web.UI.WebControls.WebParts.WebPart webPart = (System.Web.UI.WebControls.WebParts.WebPart)list[num3];
				if (webPart == webPartToPlace)
				{
					flag = true;
				}
				else if (webPart.ZoneIndex >= num2)
				{
					if (webPart.ZoneIndex == num2)
					{
						if (flag)
						{
							num4++;
							num2 += num;
						}
						num5 = num2;
						break;
					}
					if (webPart.ZoneIndex > num2)
					{
						flag2 = false;
						break;
					}
				}
				num4 = ++num3;
			}
			if (flag2)
			{
				for (num3 = num4; num3 < list.Count; num3++)
				{
					System.Web.UI.WebControls.WebParts.WebPart webPart2 = (System.Web.UI.WebControls.WebParts.WebPart)list[num3];
					if (webPart2 != webPartToPlace)
					{
						if (webPart2.ZoneIndex > num5)
						{
							break;
						}
						SPLayoutProperties sPLayoutProperties = new SPLayoutProperties(this, webPart2);
						num5 = (sPLayoutProperties.ZoneIndex = num5 + num);
						if (storeInPendingChangesList)
						{
							PendingChangesList.Add(sPLayoutProperties);
						}
						else
						{
							WPSaveSomeChanges(sPLayoutProperties);
						}
					}
				}
			}
		}
		if (num2 < 0)
		{
			num2 = ((System.Web.UI.WebControls.WebParts.WebPart)list[list.Count - 1]).ZoneIndex;
			if (num2 + 1 > 0)
			{
				num2++;
			}
		}
		return num2;
	}

	internal Guid AddWebPartInternal(SPSupersetWebPart superset)
	{
		return AddWebPartInternal(superset, throwIfLocked: true);
	}

	internal Guid AddWebPartInternal(SPSupersetWebPart superset, bool throwIfLocked)
	{
		OnWebPartAddingCore(superset, throwIfLocked);
		ListViewWebPart listViewWebPart = superset.WebPart as ListViewWebPart;
		XsltListViewWebPart xsltListViewWebPart = superset.WebPart as XsltListViewWebPart;
		Guid result;
		if (listViewWebPart == null && xsltListViewWebPart == null)
		{
			result = AddWebPartToStore(superset.WebPart, 0, null);
		}
		else
		{
			if (listViewWebPart != null)
			{
				listViewWebPart.Web = Web;
			}
			else
			{
				xsltListViewWebPart.Web = Web;
				xsltListViewWebPart.EnsureList();
			}
			result = AddWebPartToStore(superset.WebPart, listViewWebPart?.AppropriateBaseViewId ?? xsltListViewWebPart.AppropriateBaseViewId, (listViewWebPart == null) ? xsltListViewWebPart.AppropriateBaseViewGuid : listViewWebPart.AppropriateBaseViewGuid);
		}
		try
		{
			AddWebPartInternalShared(superset.WebPart);
			return result;
		}
		catch (Exception ex)
		{
			WebPartType sPWebPartType = GetSPWebPartType(superset.WebPart);
			bool fAllUsers = PersonalizationScope.User != Scope;
			Web.Request.DeleteWebPart(Web.Url, result.ToString().ToUpper(CultureInfo.InvariantCulture), fAllUsers, sPWebPartType == WebPartType.OnlyForMe);
			throw new WebPartPageUserException(ex.Message, ex);
		}
	}

	internal Guid AddWebPartInternal(SPSupersetWebPart superset, int viewId, string viewGuid, bool throwIfLocked)
	{
		ListViewWebPart listViewWebPart = superset.WebPart as ListViewWebPart;
		XsltListViewWebPart xsltListViewWebPart = superset.WebPart as XsltListViewWebPart;
		if (listViewWebPart == null && xsltListViewWebPart == null)
		{
			throw new ArgumentException("superset");
		}
		OnWebPartAddingCore(superset, throwIfLocked);
		Guid result = AddWebPartToStore(superset.WebPart, viewId, viewGuid);
		AddWebPartInternalShared(superset.WebPart);
		return result;
	}

	private void AddWebPartInternalShared(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (HttpContext.Current != null)
		{
			WebPartZone webPartZone = FindZoneByID(GetZoneID(webPart));
			if (webPartZone != null)
			{
				LoadWebPart(webPart, webPartZone.ID, webPart.ZoneIndex, isClosed: false);
			}
		}
		WebPartEventArgs e = new WebPartEventArgs(webPart);
		OnWebPartAdded(e);
	}

	internal static bool UseDataView(SPList list, SPView view)
	{
		return UseDataView(list, view, forCustomToolpane: false);
	}

	[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0\\DataView")]
	internal static bool UseDataView(SPList list, SPView view, bool forCustomToolpane)
	{
		bool flag = true;
		if (flag && list != null && !list.HasExternalDataSource)
		{
			int baseTemplate = (int)list.BaseTemplate;
			if ((baseTemplate >= 200 && baseTemplate < 300) || baseTemplate == 110 || baseTemplate == 112 || baseTemplate == 114 || baseTemplate == 116 || baseTemplate == 117 || baseTemplate == 118 || (baseTemplate == 120 && !SPUtility.IsCompatibilityLevel15Up) || baseTemplate == 121 || (baseTemplate == 106 && forCustomToolpane))
			{
				flag = false;
			}
			else
			{
				if (view == null)
				{
					view = list.DefaultView;
				}
				if (view != null && string.IsNullOrEmpty(view.Xsl) && string.IsNullOrEmpty(view.XslLink) && string.IsNullOrEmpty(view.JS) && string.IsNullOrEmpty(view.JSLink))
				{
					flag = false;
				}
			}
		}
		return flag;
	}

	private Guid AddWebPartToStore(System.Web.UI.WebControls.WebParts.WebPart webPart, int viewId, string viewGuid)
	{
		if (!SPKillSwitch.IsActivated(WebPartAddPermCheckKillSwitch, "10/23/2015", "WebPartAddPermCheck"))
		{
			Web.Request.AddWebPartRightsCheck(Web.Url, PersonalizationScope.Shared == Scope);
			if (webPart != null && !CanUserScript(Web))
			{
				SafeForScriptingManager.ProcessAllowContributorScriptPropertiesRollback(webPart);
			}
		}
		Guid guid = Guid.NewGuid();
		string text = guid.ToString().ToUpper(CultureInfo.InvariantCulture);
		Type type = webPart.GetType();
		bool flag = PersonalizationScope.User != Scope;
		SetSPWebPartType(webPart, flag ? WebPartType.Shared : WebPartType.OnlyForMe);
		WebPart webPart2 = webPart as WebPart;
		if (webPart2 != null)
		{
			webPart2.Web = Web;
		}
		if (webPart is ClientWebPart clientWebPart)
		{
			clientWebPart.Web = Web;
		}
		BinaryWebPartSerializer binaryWebPartSerializer = BinaryWebPartSerializer.CreateBinaryWebPartSerializer(this, webPart);
		IBinaryWebPartDatabaseSerializedData binaryWebPartDatabaseSerializedData = binaryWebPartSerializer.Serialize(SerializationMode.UserAndShared, BinaryWebPartSerializerFlag.PropertyMaskAll, new SPSerializationBinder(this));
		string[] ppsaLinks = binaryWebPartDatabaseSerializedData.GetSharedDataLinks();
		byte[] ppsaAllUsersProperties = binaryWebPartDatabaseSerializedData.GetSharedData();
		byte[] ppsaPerUserProperties = binaryWebPartDatabaseSerializedData.GetUserData();
		string webPartControlIdToSerialize = BinaryWebPartSerializer.GetWebPartControlIdToSerialize(webPart, this);
		ULS.SendTraceTag(842491000u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attemping to add webpart id {0} to web {1}.", text, Web.Url);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["WebPartId"] = text;
		ClientSideWebPart clientSideWebPart = webPart as ClientSideWebPart;
		dictionary["IsClientSideWebPart"] = clientSideWebPart != null;
		dictionary["ClientSideWebPartId"] = clientSideWebPart?.ClientSideWebPartId ?? Guid.Empty;
		SPUserEngagement.WriteLog("WebPartAdding", dictionary);
		XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
		IListWebPart listWebPart = webPart as IListWebPart;
		ListViewWebPart listViewWebPart = webPart as ListViewWebPart;
		bool flag2 = false;
		SPList sPList = null;
		if (listViewWebPart != null)
		{
			sPList = listViewWebPart.List;
		}
		else if (xsltListViewWebPart != null)
		{
			sPList = xsltListViewWebPart.SPList;
		}
		if (listWebPart != null && Guid.Empty != listWebPart.ListId && SPUtility.IsFormPageType(listWebPart.PageType))
		{
			flag2 = true;
		}
		if (flag2)
		{
			if (!ForWebPartRender)
			{
				string text2 = listWebPart.ListId.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				ULS.SendTraceTag(842491187u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding IListWebPart web part calling SPRequest::AddWebPartToList. Flags {0}, PageType {1}, ViewId {2}, List name {3}, web part id {4}, web {5}.", listWebPart.ViewFlags.ToString(), listWebPart.PageType.ToString(), listWebPart.ViewId, text2, text, Web.Url);
				WebPartTypeInfo webPartTypeInfo = WebPartTypeInfo.GetWebPartTypeInfo(webPart);
				Web.Request.AddWebPartToList(Web.Url, flag, text, webPartTypeInfo.TpWebPartTypeId, webPartTypeInfo.TpAssembly, webPartTypeInfo.TpClass, !webPart.IsClosed, (byte)WebPart.ConvertToWSSFrameState(webPart.ChromeState), MapToPersistedZoneID(GetZoneID(webPart)), webPart.ZoneIndex, (int)listWebPart.ViewFlags, (int)listWebPart.PageType, listWebPart.ViewId, text2, ref ppsaAllUsersProperties, ref ppsaPerUserProperties, webPartControlIdToSerialize, ref ppsaLinks);
			}
		}
		else if (listViewWebPart != null || xsltListViewWebPart != null)
		{
			uint pdwBaseViewId = 0u;
			uint pdwFlags = 0u;
			SPView sPView = null;
			string text3 = null;
			Guid webId;
			if (listViewWebPart == null)
			{
				sPView = xsltListViewWebPart.view;
				webId = xsltListViewWebPart.WebId;
				if (webId == Guid.Empty)
				{
					xsltListViewWebPart.WebId = Web.ID;
				}
				text3 = xsltListViewWebPart.ListName;
			}
			else
			{
				sPView = listViewWebPart.View;
				webId = listViewWebPart.WebId;
				if (webId == Guid.Empty)
				{
					listViewWebPart.WebId = Web.ID;
				}
				text3 = listViewWebPart.ListName;
			}
			if (sPView != null && SPViewCollection.StringToSPViewType(sPView.Type) == SPViewCollection.SPViewType.Grid && webId != Web.ID && webId != Guid.Empty)
			{
				throw new SPException(WebPartPageResource.GetString("CrossWebPart"));
			}
			if (!ForWebPartRender)
			{
				try
				{
					ULS.SendTraceTag(842491188u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding {0} calling SPRequest::CreateListViewPart. Web part id {1}, web {2}", (listViewWebPart != null) ? "ListViewWebPart" : "XsltListViewWebPart", text, Web.Url);
					Web.Request.CreateListViewPart(Web.Url, flag, text, WebPartTypeInfo.GetListViewPartWebPartTpTypeId(type), webPart2.IsIncluded, (byte)webPart2.ChromeState, MapToPersistedZoneID(webPart2.ZoneID), webPart2.PartOrder, text3, viewId, ref ppsaAllUsersProperties, ref ppsaPerUserProperties, webPartControlIdToSerialize, ref ppsaLinks, viewGuid, out pdwFlags, out pdwBaseViewId);
				}
				catch (SPException ex)
				{
					if (-2147467259 == ((COMException)ex.InnerException).ErrorCode || SPRequestErrorCodes.DISP_E_EXCEPTION == ((COMException)ex.InnerException).ErrorCode)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("CannotAddListViewWebPart"));
					}
					throw;
				}
			}
			if (!ForWebPartRender)
			{
				if (listViewWebPart == null)
				{
					xsltListViewWebPart.ViewGuid = "{" + text + "}";
					sPList = xsltListViewWebPart.SPList;
				}
				else
				{
					listViewWebPart.ViewGuid = "{" + text + "}";
					sPList = listViewWebPart.List;
				}
				if (listWebPart != null)
				{
					listWebPart.ViewFlags = (SPViewFlags)pdwFlags;
					listWebPart.ViewId = (int)pdwBaseViewId;
				}
				sPList.SetViewsAsDirty();
				if (sPView == null && xsltListViewWebPart != null)
				{
					if (!string.IsNullOrEmpty(xsltListViewWebPart.XmlDefinition))
					{
						XmlDocument xmlDocument = new XmlDocument();
						using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xsltListViewWebPart.XmlDefinition)))
						{
							xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument.Load(xmlTextReader);
						}
						sPView = new SPView(sPList, xmlDocument);
					}
					else
					{
						sPView = sPList.TryGetView(guid);
					}
					if (sPView != null)
					{
						if (!string.IsNullOrEmpty(sPView.ListViewXml))
						{
							xsltListViewWebPart.XmlDefinition = sPView.ListViewXml;
						}
						xsltListViewWebPart.view = sPView;
						xsltListViewWebPart._bClientRender = null;
					}
				}
			}
		}
		else if (!ForWebPartRender)
		{
			ULS.SendTraceTag(842491189u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding web part calling SPRequest::AddWebPartToList.  Web part id {0}, web {1}", text, Web.Url);
			WebPartTypeInfo webPartTypeInfo2 = WebPartTypeInfo.GetWebPartTypeInfo(webPart);
			Web.Request.AddWebPart(Web.Url, flag, text, webPartTypeInfo2.TpWebPartTypeId, webPartTypeInfo2.TpAssembly, webPartTypeInfo2.TpClass, webPartTypeInfo2.TpSolutionId, webPartTypeInfo2.TpSolutionWebId, !webPart.IsClosed, (byte)WebPart.ConvertToWSSFrameState(webPart.ChromeState), MapToPersistedZoneID(GetZoneID(webPart)), webPart.ZoneIndex, ref ppsaAllUsersProperties, ref ppsaPerUserProperties, webPartControlIdToSerialize, ref ppsaLinks);
		}
		OnPostWebPartSave(webPart);
		if (ForWebPartRender && !string.IsNullOrEmpty(webPart.ID))
		{
			if (webPart is WebPart webPart3)
			{
				string text4 = null;
				if (webPart3.StorageKey != Guid.Empty)
				{
					guid = webPart3.StorageKey;
				}
				else
				{
					if (xsltListViewWebPart != null)
					{
						XmlNode listViewXmlDom = xsltListViewWebPart.ListViewXmlDom;
						if (listViewXmlDom != null && listViewXmlDom.Attributes["Name"] != null)
						{
							text4 = listViewXmlDom.Attributes["Name"].Value;
							guid = new Guid(text4);
						}
					}
					if (text4 == null)
					{
						text4 = webPart.ID;
						guid = Utility.IDToStorageKey(text4);
					}
				}
			}
			else
			{
				guid = Utility.IDToStorageKey(webPart.ID);
			}
		}
		WSSProps.SetStorageKeyInternal(webPart, guid, AttachedProperties);
		return guid;
	}

	internal void AddWebPartToControlCollection(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (!Controls.Contains(webPart))
		{
			AddWebPartWithRetry(webPart);
		}
	}

	internal void RemoveWebPartFromControlCollection(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (Controls.Contains(webPart))
		{
			base.Internals.RemoveWebPart(webPart);
		}
	}

	protected override void OnWebPartAdding(WebPartAddingEventArgs eventArgs)
	{
		System.Web.UI.WebControls.WebParts.WebPart webPart = eventArgs.WebPart;
		if (!m_openClosedPart)
		{
			SPSupersetWebPart superset = new SPSupersetWebPart(webPart);
			OnWebPartAddingCore(superset, throwIfLocked: true);
			AddWebPartToStore(webPart, 0, null);
			base.OnWebPartAdding(eventArgs);
		}
	}

	private void OnWebPartAddingCore(SPSupersetWebPart superset, bool throwIfLocked)
	{
		System.Web.UI.WebControls.WebParts.WebPart webPart = superset.WebPart;
		string zoneID = superset.ZoneID;
		int zoneIndex = superset.ZoneIndex;
		RegisterWebPart(webPart, allowDuplicateControlId: false);
		SetZoneID(webPart, zoneID, validate: true);
		zoneIndex = MakeSpaceForWebPart(webPart, zoneIndex, zoneID, storeInPendingChangesList: false);
		SetZoneIndex(webPart, zoneIndex);
		WebPartEventArgs eventArgs = null;
		if (ViewMode)
		{
			bool fAllUsers = PersonalizationScope.User != Scope;
			Web.Request.AddWebPartRightsCheck(Web.Url, fAllUsers);
		}
		ProcessZoneId(webPart, throwIfLocked);
		if (m_spWebParts != null || m_limitedWebPartManager != null)
		{
			eventArgs = new WebPartEventArgs(webPart);
		}
		if (m_spWebParts != null)
		{
			m_spWebParts.OnWebPartAdding(eventArgs);
		}
		if (m_limitedWebPartManager != null)
		{
			m_limitedWebPartManager.OnWebPartAdding(eventArgs);
		}
	}

	protected override void OnWebPartAdded(WebPartEventArgs eventArgs)
	{
		_ = eventArgs.WebPart;
		if (!m_openClosedPart)
		{
			if (Scope == PersonalizationScope.User)
			{
				m_personalizationCount++;
			}
			if (m_spWebParts != null)
			{
				m_spWebParts.OnWebPartAdded(eventArgs);
			}
			if (m_limitedWebPartManager != null)
			{
				m_limitedWebPartManager.OnWebPartAdded(eventArgs);
			}
			base.OnWebPartAdded(eventArgs);
		}
	}

	internal void DeleteWebPartInternal(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (m_onPage)
		{
			DeleteWebPart(webPart);
			return;
		}
		WebPartCancelEventArgs e = new WebPartCancelEventArgs(webPart);
		OnWebPartDeleting(e);
		if (!e.Cancel)
		{
			WebPartEventArgs e2 = new WebPartEventArgs(webPart);
			OnWebPartDeleted(e2);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnWebPartDeleting(WebPartCancelEventArgs eventArgs)
	{
		if (eventArgs.Cancel)
		{
			return;
		}
		Guid storageKey = WSSProps.GetStorageKey(eventArgs.WebPart, AttachedProperties);
		System.Web.UI.WebControls.WebParts.WebPart webPart = ThrowIfInvalidStorageKey(storageKey);
		WebPartType sPWebPartType = GetSPWebPartType(webPart);
		bool fAllUsers = PersonalizationScope.User != Scope;
		if ((WebPartType.Shared == sPWebPartType || WebPartType.Personalized == sPWebPartType) && Scope == PersonalizationScope.User)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("CantDeleteAllUserPart"));
		}
		if (m_spWebParts != null)
		{
			m_spWebParts.OnWebPartDeleting(eventArgs);
		}
		if (m_limitedWebPartManager != null)
		{
			m_limitedWebPartManager.OnWebPartDeleting(eventArgs);
		}
		try
		{
			Web.Request.DeleteWebPart(Web.Url, storageKey.ToString().ToUpper(CultureInfo.InvariantCulture), fAllUsers, sPWebPartType == WebPartType.OnlyForMe);
			if (webPart is ListViewWebPart)
			{
				((ListViewWebPart)webPart).ViewGuid = null;
			}
			else if (webPart is XsltListViewWebPart)
			{
				((XsltListViewWebPart)webPart).view = null;
				((XsltListViewWebPart)webPart).ViewGuid = null;
			}
			if (webPart is ClientWebPart clientWebPart)
			{
				clientWebPart.Web = null;
			}
		}
		catch (Exception ex)
		{
			throw new WebPartPageUserException(ex.Message);
		}
		UnregisterWebPart(webPart);
		base.OnWebPartDeleting(eventArgs);
	}

	protected override void OnWebPartDeleted(WebPartEventArgs eventArgs)
	{
		System.Web.UI.WebControls.WebParts.WebPart webPart = eventArgs.WebPart;
		WebPartType sPWebPartType = GetSPWebPartType(webPart);
		if (WebPartType.Shared != sPWebPartType)
		{
			m_personalizationCount--;
		}
		if (m_spWebParts != null)
		{
			m_spWebParts.OnWebPartDeleted(eventArgs);
		}
		if (m_limitedWebPartManager != null)
		{
			m_limitedWebPartManager.OnWebPartDeleted(eventArgs);
		}
		AttachedProperties.DeleteProperties(webPart);
		base.OnWebPartDeleted(eventArgs);
	}

	protected override void OnWebPartClosed(WebPartEventArgs e)
	{
		base.OnWebPartClosed(e);
		if (e.WebPart.Zone == null)
		{
			ULS.SendTraceTag(1622755u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Orphaning WebPart with id {0} on Page {1}.", e.WebPart.ID, (m_web != null) ? m_web.DefaultUrl : string.Empty);
			SPAttachedProperty sPAttachedProperty = AttachedProperties.Get(e.WebPart, "IsOrphaned");
			if (sPAttachedProperty == null)
			{
				sPAttachedProperty = new SPAttachedProperty(true, isPersonalizable: false, PersonalizationScope.Shared);
			}
			else
			{
				sPAttachedProperty.Value = true;
			}
			AttachedProperties.Set(e.WebPart, "IsOrphaned", sPAttachedProperty);
		}
	}

	private void ResetPersonalizationStateCore(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		Guid storageKey = WSSProps.GetStorageKey(webPart, AttachedProperties);
		Web.Request.DeleteWebPartPersonalization(Web.Url, PersonalizationScope.Shared == Scope, storageKey.ToString().ToUpper(CultureInfo.InvariantCulture));
		if (WebPartType.Personalized == GetSPWebPartType(webPart))
		{
			SetSPWebPartType(webPart, WebPartType.Shared);
			m_personalizationCount--;
			if (m_spWebParts != null && webPart is WebPart)
			{
				m_spWebParts.PersonalizationCount--;
			}
		}
	}

	internal void ResetPersonalizationState(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		ThrowIfNotOnPage(webPart);
		ResetPersonalizationStateCore(webPart);
	}

	internal void ResetPersonalizationState(Guid storageKey)
	{
		System.Web.UI.WebControls.WebParts.WebPart webPart = ThrowIfInvalidStorageKey(storageKey);
		ResetPersonalizationStateCore(webPart);
	}

	internal void ResetAllPersonalizationState()
	{
		bool fAllUsers = PersonalizationScope.Shared == Scope;
		Web.Request.DeleteWebPartPagePersonalization(Web.Url, fAllUsers);
		RevertToShared();
	}

	internal bool ResetAllPersonalizationState(int userId)
	{
		Web.Request.DeleteWebPartPagePersonalizationForAUser(Web.Url, PersonalizationScope.Shared == Scope, userId, out var pfIsCurrentUser);
		if (pfIsCurrentUser)
		{
			RevertToShared();
		}
		return pfIsCurrentUser;
	}

	private void RevertToShared()
	{
		if (m_spWebParts != null)
		{
			m_spWebParts.RevertToShared();
		}
		if (m_limitedWebPartManager == null)
		{
			return;
		}
		ArrayList arrayList = new ArrayList(5);
		foreach (System.Web.UI.WebControls.WebParts.WebPart webPart3 in m_limitedWebPartManager.WebParts)
		{
			if (WebPartType.Personalized == GetSPWebPartType(webPart3))
			{
				SetSPWebPartType(webPart3, WebPartType.Shared);
			}
			else if (WebPartType.OnlyForMe == GetSPWebPartType(webPart3))
			{
				arrayList.Add(webPart3);
			}
		}
		foreach (System.Web.UI.WebControls.WebParts.WebPart item in arrayList)
		{
			m_limitedWebPartManager.WebParts.Remove(item);
		}
		m_personalizationCount = 0;
	}

	private void InitializeScope()
	{
		m_webPartDataSet.Index = 0;
		while (m_webPartDataSet.Index < m_webPartDataSet.Count)
		{
			if (WebPartType.Shared != m_webPartDataSet.WebPartType && WebPartType.Shared != m_webPartDataSet.WebPartType)
			{
				SetPersonalizationScope(PersonalizationScope.User);
				break;
			}
			m_webPartDataSet.Index++;
		}
	}

	private void SetPersonalizationScope(PersonalizationScope personalizationScope)
	{
		m_personalizationScope = personalizationScope;
		if (m_userMode != UserMode.None)
		{
			if (personalizationScope == PersonalizationScope.User)
			{
				m_userMode = UserMode.Personalization;
			}
			else if (PersonalizationScope.Shared == personalizationScope)
			{
				m_userMode = UserMode.Customization;
			}
		}
	}

	private string ExtractTypeNameFromSource(string source)
	{
		return "";
	}

	private System.Web.UI.WebControls.WebParts.WebPart CompressUsingXmlDeserializer(SourceContent sourceContent)
	{
		System.Web.UI.WebControls.WebParts.WebPart webPart = null;
		WebPartTagReader webPartTagReader = new WebPartTagReader(this, FullUrl, sourceContent.AssemblyName, sourceContent.Namespace, sourceContent.Source, m_webPartDataSet.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture), Web);
		webPart = webPartTagReader.WebPart;
		UnregisterWebPart(webPart);
		return webPart;
	}

	private System.Web.UI.WebControls.WebParts.WebPart CompressUsingMicrosoftWebDesigner(SourceContent sourceContent, string allRegisterDirectives)
	{
		WebPartMarkupDataSet webPartMarkupDataSet = m_webPartDataSet as WebPartMarkupDataSet;
		System.Web.UI.WebControls.WebParts.WebPart webPart = null;
		if (_documentDesigner == null)
		{
			if (webPartMarkupDataSet != null)
			{
				_documentDesigner = webPartMarkupDataSet.documentDesigner;
			}
			else
			{
				ServerWebApplication webApplication = new ServerWebApplication(Web, null, FullUrl);
				_documentDesigner = PageParser.CreateAndInitializeDocumentDesigner(FullUrl.AbsolutePath, Web, FullUrl.AbsolutePath, null, MarkupOption.PropertiesOnly, (IServerWebApplication)(object)webApplication);
			}
		}
		string text = sourceContent.Source;
		if (webPartMarkupDataSet == null && string.IsNullOrEmpty(allRegisterDirectives))
		{
			try
			{
				_documentDesigner.AddCustomControlRegisterDirective(sourceContent.TagPrefix, sourceContent.Namespace, sourceContent.AssemblyName);
			}
			catch (Exception)
			{
			}
		}
		else
		{
			text = allRegisterDirectives + sourceContent.Source;
		}
		webPart = _documentDesigner.ParseControl(text) as System.Web.UI.WebControls.WebParts.WebPart;
		if (webPart != null)
		{
			TagParser tagParser = new TagParser(sourceContent.Source, 0);
			webPart.ID = null;
			WSSProps.AssignIdAndStorageKey(webPart, tagParser, m_webPartDataSet.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture), AttachedProperties);
			bool result = false;
			if (!(webPart is WebPart) && tagParser != null && bool.TryParse(tagParser.Attributes["__designer:IsClosed"] as string, out result) && result)
			{
				SetIsClosed(webPart, isClosed: true, validate: true);
			}
			if (webPart is WebPart)
			{
				((WebPart)webPart).PromoteStateIntoAspWebPart(this, null);
			}
		}
		return webPart;
	}

	private System.Web.UI.WebControls.WebParts.WebPart CompressInOrder(Deserializer firstMethod, Deserializer secondMethod, SourceContent sourceContent, string allRegisterDirectives, bool isClosed)
	{
		if (sourceContent.AssemblyName == null || sourceContent.AssemblyName.Length == 0 || sourceContent.Namespace == null || sourceContent.Namespace.Length == 0 || sourceContent.TagPrefix == null || sourceContent.TagPrefix.Length == 0)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("UnknownServerTag"));
		}
		Exception ex = null;
		System.Web.UI.WebControls.WebParts.WebPart webPart = null;
		try
		{
			webPart = ((firstMethod != Deserializer.XmlDeserializer) ? CompressUsingMicrosoftWebDesigner(sourceContent, allRegisterDirectives) : CompressUsingXmlDeserializer(sourceContent));
		}
		catch (Exception ex2)
		{
			if (ex2 is SafeControls.UnsafeControlException)
			{
				return GetErrorWebPart(ex2, null, sourceContent, allRegisterDirectives, isClosed);
			}
			ex = ex2;
		}
		System.Web.UI.WebControls.WebParts.WebPart webPart2 = null;
		Exception ex3 = null;
		if (webPart == null || GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Designer) == (EffectiveWebPartType)((secondMethod != Deserializer.MicrosoftWebDesigner) ? 1 : 2))
		{
			try
			{
				webPart2 = ((secondMethod != Deserializer.MicrosoftWebDesigner) ? CompressUsingXmlDeserializer(sourceContent) : CompressUsingMicrosoftWebDesigner(sourceContent, allRegisterDirectives));
			}
			catch (Exception ex4)
			{
				if (ex4 is SafeControls.UnsafeControlException)
				{
					return GetErrorWebPart(ex4, null, sourceContent, allRegisterDirectives, isClosed);
				}
				ex3 = ex4;
			}
			if (webPart2 == null)
			{
				if (webPart != null && GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Designer, ignoreSupportsAttributeMarkup: true) == (EffectiveWebPartType)((secondMethod == Deserializer.MicrosoftWebDesigner) ? 1 : 2))
				{
					return webPart;
				}
				if (webPart != null)
				{
					if (secondMethod == Deserializer.MicrosoftWebDesigner)
					{
						return GetErrorWebPart(null, WebPartPageResource.GetString("VSAttributeMarkupShouldBeSpecfied"), sourceContent, allRegisterDirectives, isClosed);
					}
					return GetErrorWebPart(null, WebPartPageResource.GetString("XMLMarkupShouldBeSpecfied"), sourceContent, allRegisterDirectives, isClosed);
				}
				if (ex != null)
				{
					return GetErrorWebPart(ex, null, sourceContent, allRegisterDirectives, isClosed);
				}
				if (ex3 != null)
				{
					return GetErrorWebPart(ex3, null, sourceContent, allRegisterDirectives, isClosed);
				}
				return GetErrorWebPart(null, WebPartPageResource.GetString("UnexpectedError"), sourceContent, allRegisterDirectives, isClosed);
			}
			webPart = webPart2;
		}
		return webPart;
	}

	private SourceContent GetOriginalSourceContentFromBadMarkup(SourceContent sourceContent, out string allDirectives)
	{
		BadMarkupData badMarkupData = null;
		allDirectives = null;
		try
		{
			badMarkupData = BadMarkupData.GetBadMarkupData(sourceContent.Source);
		}
		catch (Exception)
		{
		}
		if (badMarkupData != null)
		{
			StringReader stringReader = new StringReader(badMarkupData.ObtainOriginalSource());
			sourceContent = SourceContent.GetContentFromSource(stringReader);
			allDirectives = badMarkupData.AllRegisterDirectives;
		}
		return sourceContent;
	}

	private System.Web.UI.WebControls.WebParts.WebPart CompressWebPartNoSave(bool isClosed)
	{
		System.Web.UI.WebControls.WebParts.WebPart webPart = null;
		string source = m_webPartDataSet.Source;
		StringReader stringReader = new StringReader(source);
		string allDirectives = null;
		SourceContent sourceContent = null;
		try
		{
			SourceContent contentFromSource = SourceContent.GetContentFromSource(stringReader);
			if (m_webPartDataSet is WebPartMarkupDataSet)
			{
				sourceContent = contentFromSource;
				allDirectives = ((WebPartMarkupDataSet)m_webPartDataSet).AllRegisterDirectives;
			}
			else if (contentFromSource.SrcType == "BADMARKUP")
			{
				try
				{
					sourceContent = GetOriginalSourceContentFromBadMarkup(contentFromSource, out allDirectives);
				}
				catch (Exception e)
				{
					webPart = new ErrorWebPart(this, null, e, !isClosed);
					webPart.ID = m_webPartDataSet.ID;
					return webPart;
				}
			}
			else
			{
				sourceContent = contentFromSource;
			}
			if (sourceContent.SrcType == "TAG")
			{
				if (sourceContent.AssemblyName == null || sourceContent.AssemblyName.Length == 0 || sourceContent.Namespace == null || sourceContent.Namespace.Length == 0)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("UnknownServerTag"));
				}
				webPart = CompressUsingXmlDeserializer(sourceContent);
			}
			else if (sourceContent.SrcType == "TAG2")
			{
				webPart = CompressInOrder(Deserializer.XmlDeserializer, Deserializer.MicrosoftWebDesigner, sourceContent, allDirectives, isClosed);
			}
			else if (sourceContent.SrcType == "VSMARKUP")
			{
				webPart = CompressInOrder(Deserializer.MicrosoftWebDesigner, Deserializer.XmlDeserializer, sourceContent, allDirectives, isClosed);
			}
			else
			{
				if (!(sourceContent.SrcType == "DWP"))
				{
					webPart = new ErrorWebPart(this, null, null, !isClosed);
					webPart.ID = m_webPartDataSet.ID;
					return webPart;
				}
				using StringReader input = new StringReader(sourceContent.Source);
				XmlTextReader xmlTextReader = new XmlTextReader(input);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				WebPartImporter webPartImporter = WebPartImporter.Import(this, xmlTextReader, clearConnections: false, FullUrl, Web);
				webPart = webPartImporter.ImportedWebPart;
				if (webPart == null)
				{
					webPart = GetErrorWebPart(null, webPartImporter.ErrorMessage, sourceContent, null, isClosed);
				}
			}
			if (!IsValidMetrics(webPart.Width) || !IsValidMetrics(webPart.Height))
			{
				webPart = null;
				throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyHeightWidthInvalidUnitType"));
			}
		}
		catch (Exception e2)
		{
			webPart = GetErrorWebPart(e2, null, sourceContent, allDirectives, isClosed);
		}
		return webPart;
	}

	private ErrorWebPart GetErrorWebPart(Exception e, string message, SourceContent sourceContent, string allRegisterDirectives, bool isClosed)
	{
		ErrorWebPart errorWebPart = null;
		errorWebPart = ((e is WebPartPageUserException || e is SPException || e is HttpParseException) ? new ErrorWebPart(this, null, e, !isClosed, e.Message, sourceContent, allRegisterDirectives) : ((message == null) ? new ErrorWebPart(this, null, e, !isClosed, WebPartPageResource.GetString("UnexpectedError"), sourceContent, allRegisterDirectives) : new ErrorWebPart(this, null, e, !isClosed, message, sourceContent, allRegisterDirectives)));
		errorWebPart.ID = m_webPartDataSet.ID;
		return errorWebPart;
	}

	private void SaveCompressedWebPart(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		bool flag = false;
		try
		{
			if (!(part is ErrorWebPart))
			{
				Type type = part.GetType();
				if (m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup && part is WebPart webPart)
				{
					webPart.WebPartManager = this;
				}
				CompressSource(part, type);
			}
			else if (part is ErrorWebPart && m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup)
			{
				flag = true;
				((ErrorWebPart)part).WebPartManager = this;
				Type type = part.GetType();
				CompressSource(part, type);
			}
		}
		catch (Exception ex)
		{
			if (m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup)
			{
				throw;
			}
			if (ex is WebPartPageUserException || ex is SPException)
			{
				if (flag)
				{
					((ErrorWebPart)part).ErrorMessage = ex.Message;
					return;
				}
				System.Web.UI.WebControls.WebParts.WebPart webPart2 = new ErrorWebPart(this, (!(part is ErrorWebPart)) ? part.GetType() : null, ex, !part.IsClosed, ex.Message);
				webPart2.ID = part.ID;
				part = webPart2;
			}
			else if (flag)
			{
				((ErrorWebPart)part).ErrorMessage = WebPartPageResource.GetString("UnexpectedError");
			}
			else
			{
				System.Web.UI.WebControls.WebParts.WebPart webPart3 = new ErrorWebPart(this, (!(part is ErrorWebPart)) ? part.GetType() : null, ex, !part.IsClosed, WebPartPageResource.GetString("UnexpectedError"));
				webPart3.ID = part.ID;
				part = webPart3;
			}
		}
	}

	private void CompressSource(System.Web.UI.WebControls.WebParts.WebPart webPart, Type newType)
	{
		SPLayoutProperties layoutProperties = new SPLayoutProperties(this, webPart);
		WebPartTypeInfo newTypeId = null;
		byte[] newAllUsersProperties = null;
		byte[] newPerUserProperties = null;
		string[] newLinks = null;
		try
		{
			SaveChangesCore(layoutProperties, m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase, saveCompressed: true, skipRightsCheck: true, skipSafeAgainstScriptCheck: true, out newTypeId, ref newAllUsersProperties, ref newPerUserProperties, ref newLinks);
		}
		catch
		{
			if (m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup)
			{
				throw;
			}
		}
		if (m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase)
		{
			WebPartResultSet webPartResultSet = m_webPartDataSet as WebPartResultSet;
			if (newTypeId != null && webPartResultSet.WebPartTypeID != newTypeId.WebPartTypeId)
			{
				webPartResultSet.WebPartTypeID = newTypeId.WebPartTypeId;
				webPartResultSet.AssemblyFullName = newTypeId.TpAssembly;
				webPartResultSet.TypeFullName = newTypeId.TpClass;
				webPartResultSet.SolutionId = (string.IsNullOrEmpty(newTypeId.TpSolutionId) ? Guid.Empty : new Guid(newTypeId.TpSolutionId));
				webPartResultSet.SolutionWebId = (string.IsNullOrEmpty(newTypeId.TpSolutionWebId) ? ((Guid?)null) : new Guid?(new Guid(newTypeId.TpSolutionWebId)));
				webPartResultSet.WebPartType = WebPartType.Shared;
			}
			webPartResultSet.AllUsersProperties = newAllUsersProperties;
			webPartResultSet.Links = newLinks;
			if (webPartResultSet.WebPartType == WebPartType.Shared)
			{
				webPartResultSet.PerUserProperties = newPerUserProperties;
			}
		}
	}

	internal static void TransferNonMarkupProperties(SPWebPartManager managerSrc, System.Web.UI.WebControls.WebParts.WebPart partSrc, SPWebPartManager managerDest, System.Web.UI.WebControls.WebParts.WebPart partDest)
	{
		IPersonalizable personalizable = partSrc as IPersonalizable;
		IPersonalizable personalizable2 = partDest as IPersonalizable;
		if (personalizable != null)
		{
			try
			{
				PersonalizationDictionary state = new PersonalizationDictionary(2);
				ITrackingPersonalizable trackingPersonalizable = personalizable as ITrackingPersonalizable;
				trackingPersonalizable?.BeginSave();
				personalizable.Save(state);
				trackingPersonalizable?.EndSave();
				trackingPersonalizable = personalizable2 as ITrackingPersonalizable;
				trackingPersonalizable?.BeginLoad();
				personalizable2.Load(state);
				trackingPersonalizable?.EndLoad();
			}
			catch
			{
			}
		}
		if (partDest is SPUserCodeWebPart sPUserCodeWebPart)
		{
			SPUserCodeWebPart sPUserCodeWebPart2 = partSrc as SPUserCodeWebPart;
			if (sPUserCodeWebPart2 != null)
			{
				sPUserCodeWebPart.Properties.ApplyPropertyMetaDataFromCollection(sPUserCodeWebPart2.Properties);
			}
			if (SPUserCodeWebPart.CompareAssemblyFullNames(sPUserCodeWebPart2.AssemblyFullName, sPUserCodeWebPart.AssemblyFullName))
			{
				sPUserCodeWebPart.AssemblyFullName = sPUserCodeWebPart2.AssemblyFullName;
			}
		}
		IDictionary properties = managerSrc.AttachedProperties.GetProperties(partSrc);
		foreach (string key in properties.Keys)
		{
			if (string.Compare(key, "SPConnectionsShared", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(key, "SPConnectionsUser", StringComparison.OrdinalIgnoreCase) != 0)
			{
				SPAttachedProperty sPAttachedProperty = (SPAttachedProperty)properties[key];
				if (sPAttachedProperty.IsPersonalizable)
				{
					managerDest.AttachedProperties.Set(partDest, key, sPAttachedProperty);
				}
				else if (key.EndsWith("Resource", StringComparison.OrdinalIgnoreCase))
				{
					managerDest.AttachedProperties.Set(partDest, key, sPAttachedProperty);
				}
			}
		}
	}

	private System.Web.UI.WebControls.WebParts.WebPart FixupListWebParts(System.Web.UI.WebControls.WebParts.WebPart part, Type type, bool isClosed)
	{
		WebPartResultSet webPartResultSet = m_webPartDataSet as WebPartResultSet;
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			try
			{
				if (part is IListWebPart)
				{
					IListWebPart listWebPart = (IListWebPart)part;
					if (!webPartResultSet.IsFieldNull(WebPartResultSet.Fields.ListInternalName) && !string.IsNullOrEmpty(webPartResultSet.ListName))
					{
						Guid guid = Guid.Empty;
						if (SPUtility.TryParseGuid(webPartResultSet.ListName, out guid))
						{
							listWebPart.ListId = guid;
						}
						else
						{
							ULS.SendTraceTag(926444849u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Failed to convert the list name {0} to a Guid. When creating an IListWebPart from markup, the ListName must be the SPList Id Guid in string format. This conversion failure will be ignored and operation will continue. This web part will not have a SPList association", webPartResultSet.ListName);
						}
					}
					if (!webPartResultSet.IsFieldNull(WebPartResultSet.Fields.FormType))
					{
						listWebPart.PageType = (PAGETYPE)Convert.ToInt32(webPartResultSet.FormType);
					}
					if (!webPartResultSet.IsFieldNull(WebPartResultSet.Fields.Flags) && webPartResultSet.Flags != 0)
					{
						listWebPart.ViewFlags = (SPViewFlags)webPartResultSet.Flags;
					}
					if (!webPartResultSet.IsFieldNull(WebPartResultSet.Fields.BaseViewId) && webPartResultSet.BaseViewId != 0)
					{
						listWebPart.ViewId = webPartResultSet.BaseViewId;
					}
				}
				if (part is XsltListViewWebPart && !string.IsNullOrEmpty(webPartResultSet.ListName))
				{
					XsltListViewWebPart xsltListViewWebPart = (XsltListViewWebPart)part;
					if (webPartResultSet.FormType == 0)
					{
						xsltListViewWebPart.Default = "TRUE";
					}
					SPContext sPContext = null;
					if (OnPage)
					{
						sPContext = SPContext.GetContext(Context, webPartResultSet.StorageKey, new Guid(webPartResultSet.ListName), Web);
					}
					SPList sPList = null;
					try
					{
						if (sPContext != null)
						{
							sPList = sPContext.List;
						}
						if (sPList == null)
						{
							sPList = Web.Lists.ItemByInternalName(xsltListViewWebPart.WebId, webPartResultSet.ListName);
							if (sPList != null && sPContext != null && sPContext.ListId == sPList.ID)
							{
								sPContext.UpdateContextFromTarget(sPList);
							}
						}
					}
					catch (ArgumentException)
					{
					}
					xsltListViewWebPart.ViewGuid = "{" + webPartResultSet.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture) + "}";
					if (string.IsNullOrEmpty(xsltListViewWebPart.Title))
					{
						xsltListViewWebPart.Title = ((sPList != null) ? sPList.Title : webPartResultSet.ListTitle);
					}
					if (string.IsNullOrEmpty(xsltListViewWebPart.Description))
					{
						xsltListViewWebPart.Description = ((sPList != null) ? sPList.Description : webPartResultSet.ListDescription);
					}
					if (string.IsNullOrEmpty(xsltListViewWebPart.TitleUrl))
					{
						xsltListViewWebPart.TitleUrl = SPHttpUtility.UrlPathDecode(webPartResultSet.ListDefaultView, allowHashParameter: true);
					}
					if (sPList != null)
					{
						sPList.FullBlownView = true;
						SPView sPView = sPList.LightweightViews[webPartResultSet.StorageKey];
						if (sPView != null)
						{
							xsltListViewWebPart.DisplayName = sPView.Title;
							xsltListViewWebPart.SPList = sPList;
							xsltListViewWebPart.view = sPView;
							if (sPContext != null)
							{
								sPContext.ViewContext.View = sPView;
							}
							string listViewXml = sPView.ListViewXml;
							if (!string.IsNullOrEmpty(listViewXml))
							{
								xsltListViewWebPart.XmlDefinition = listViewXml;
							}
							xsltListViewWebPart.SetEffectiveList(sPContext);
						}
					}
				}
				else if (part is DataFormWebPart && !string.IsNullOrEmpty(webPartResultSet.ListName))
				{
					DataFormWebPart dataFormWebPart = (DataFormWebPart)part;
					if (webPartResultSet.FormType == 0)
					{
						dataFormWebPart.Default = "TRUE";
					}
					SPList sPList2 = Web.Lists[new Guid(webPartResultSet.ListName)];
					if (sPList2 != null)
					{
						SPView sPView2 = sPList2.TryGetView(webPartResultSet.StorageKey);
						if (sPView2 != null)
						{
							dataFormWebPart.DisplayName = sPView2.Title;
						}
					}
				}
				else if (part is ListViewWebPart)
				{
					ListViewWebPart listViewWebPart = (ListViewWebPart)part;
					listViewWebPart.ViewGuid = "{" + webPartResultSet.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture) + "}";
					if (string.IsNullOrEmpty(listViewWebPart.Description))
					{
						listViewWebPart.Description = webPartResultSet.ListDescription;
					}
					if (string.IsNullOrEmpty(listViewWebPart.Title))
					{
						listViewWebPart.Title = webPartResultSet.ListTitle;
					}
					if (string.IsNullOrEmpty(listViewWebPart.TitleUrl))
					{
						listViewWebPart.TitleUrl = SPHttpUtility.UrlPathDecode(webPartResultSet.ListDefaultView, allowHashParameter: true);
					}
				}
				else if (part is DataViewWebPart && !string.IsNullOrEmpty(webPartResultSet.ListName))
				{
					DataViewWebPart dataViewWebPart = (DataViewWebPart)part;
					if (webPartResultSet.FormType == 0)
					{
						dataViewWebPart.Default = "TRUE";
					}
					SPList sPList3 = Web.Lists[new Guid(webPartResultSet.ListName)];
					if (sPList3 != null)
					{
						SPView sPView3 = sPList3.TryGetView(webPartResultSet.StorageKey);
						if (sPView3 != null)
						{
							dataViewWebPart.DisplayName = sPView3.Title;
						}
					}
				}
			}
			catch (UnauthorizedAccessException e)
			{
				System.Web.UI.WebControls.WebParts.WebPart webPart = new ErrorWebPart(this, type, e, !isClosed, SPResource.GetString("RequestAccessMessage1"));
				webPart.AuthorizationFilter = part.AuthorizationFilter;
				webPart.ID = part.ID;
				part = webPart;
			}
			catch (Exception e2)
			{
				System.Web.UI.WebControls.WebParts.WebPart webPart2 = new ErrorWebPart(this, type, e2, !isClosed);
				webPart2.AuthorizationFilter = part.AuthorizationFilter;
				webPart2.ID = part.ID;
				part = webPart2;
			}
		}
		return part;
	}

	internal void SetSPWebPartType(System.Web.UI.WebControls.WebParts.WebPart aspPart, WebPartType type)
	{
		base.Internals.SetIsShared(aspPart, WebPartType.OnlyForMe != type);
		base.Internals.SetHasUserData(aspPart, WebPartType.Personalized == type);
		base.Internals.SetIsStandalone(aspPart, isStandalone: false);
		base.Internals.SetHasSharedData(aspPart, hasSharedData: false);
		base.Internals.SetIsStatic(aspPart, isStatic: false);
	}

	internal static WebPartType GetSPWebPartType(System.Web.UI.WebControls.WebParts.WebPart aspPart)
	{
		if (aspPart.IsShared)
		{
			if (aspPart.HasUserData)
			{
				return WebPartType.Personalized;
			}
			return WebPartType.Shared;
		}
		if (aspPart.IsStandalone)
		{
			return WebPartType.Shared;
		}
		return WebPartType.OnlyForMe;
	}

	internal bool GetIsPersonalized(System.Web.UI.WebControls.WebParts.WebPart aspPart)
	{
		return GetSPWebPartType(aspPart) != WebPartType.Shared;
	}

	private string MapToValidZoneID(string zoneID)
	{
		return zoneID;
	}

	internal string MapToPersistedZoneID(string zoneID)
	{
		if (base.Zones != null)
		{
			foreach (WebPartZoneBase zone in base.Zones)
			{
				if (zone.UniqueID.Equals(zoneID))
				{
					zoneID = zone.ID;
					break;
				}
			}
		}
		if (!string.IsNullOrEmpty(zoneID))
		{
			return zoneID;
		}
		return null;
	}

	private void OnPreWebPartSave(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (webPart is ITrackingPersonalizable trackingPersonalizable)
		{
			trackingPersonalizable.BeginSave();
		}
	}

	internal void OnPostWebPartSave(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		WSSProps.SetIsDirty(webPart, EffectedProperties.None, AttachedProperties);
		if (webPart is ITrackingPersonalizable trackingPersonalizable)
		{
			trackingPersonalizable.EndSave();
		}
	}

	internal IList SPGetAllWebPartsForZone(string zoneID)
	{
		if (zoneID == null)
		{
			throw new ArgumentNullException("zoneID");
		}
		SortedList sortedList = new SortedList(new WebPartOrderComparer());
		foreach (System.Web.UI.WebControls.WebParts.WebPart supersetWebPart in SupersetWebParts)
		{
			if (supersetWebPart.IsClosed)
			{
				continue;
			}
			string zoneID2 = base.Internals.GetZoneID(supersetWebPart);
			zoneID2 = MapToPersistedZoneID(zoneID2);
			if (zoneID2 != null && zoneID2.Length > 0 && zoneID2.Equals(zoneID))
			{
				try
				{
					sortedList.Add(supersetWebPart, null);
				}
				catch (ArgumentException)
				{
				}
			}
		}
		return sortedList.GetKeyList();
	}

	internal static bool SupportsAttributeMarkup(Type type)
	{
		object[] customAttributes = type.GetCustomAttributes(typeof(SupportsAttributeMarkupAttribute), inherit: true);
		if (customAttributes.Length == 0)
		{
			return false;
		}
		return ((SupportsAttributeMarkupAttribute)customAttributes[0]).SupportsAttributeMarkup;
	}

	internal static EffectiveWebPartType GetEffectiveWebPartType(Type aspWebPartType, SerializationTarget serializationTarget)
	{
		return GetEffectiveWebPartType(aspWebPartType, serializationTarget, ignoreSupportsAttributeMarkup: false);
	}

	internal static EffectiveWebPartType GetEffectiveWebPartType(Type webPartType, SerializationTarget serializationTarget, bool ignoreSupportsAttributeMarkup)
	{
		EffectiveWebPartType result = EffectiveWebPartType.AspNet;
		if (webPartType.IsSubclassOf(typeof(WebPart)))
		{
			if (SerializationTarget.Designer == serializationTarget && !ignoreSupportsAttributeMarkup && SupportsAttributeMarkup(webPartType))
			{
				return EffectiveWebPartType.AspNet;
			}
			return SPWebPartReflectionHelper.GetEffectiveWebPartType(webPartType);
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override System.Web.UI.WebControls.WebParts.WebPart ImportWebPart(XmlReader reader, out string errorMessage)
	{
		System.Web.UI.WebControls.WebParts.WebPart webPart = null;
		errorMessage = null;
		try
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			Web.Request.AddWebPartRightsCheck(Web.Url, PersonalizationScope.Shared == Scope);
			WebPartImporter webPartImporter = WebPartImporter.Import(this, reader, clearConnections: true, Web);
			webPart = webPartImporter.ImportedWebPart;
			errorMessage = webPartImporter.ErrorMessage;
			m_importedZoneId = webPartImporter.ZoneID;
			if (!CanUserScript(Web))
			{
				SafeForScriptingManager.ProcessAllowContributorScriptPropertiesRollback(webPart);
			}
		}
		catch (Exception ex)
		{
			if (string.IsNullOrEmpty(errorMessage))
			{
				errorMessage = ex.Message;
			}
			throw;
		}
		return webPart;
	}

	internal System.Web.UI.WebControls.WebParts.WebPart ImportWebPartBase(XmlReader reader, string importErrorMessage)
	{
		SPSerializationBinderBase sPSerializationBinderBase = null;
		sPSerializationBinderBase = new SPSerializationBinder(this);
		System.Web.UI.WebControls.WebParts.WebPart webPart = ImportWebPartFile.Import(sPSerializationBinderBase, reader);
		if (importErrorMessage != null)
		{
			webPart.ImportErrorMessage = importErrorMessage;
		}
		RegisterWebPart(webPart, allowDuplicateControlId: false);
		return webPart;
	}

	internal void ExportWebPartInternal(System.Web.UI.WebControls.WebParts.WebPart webPart, XmlWriter writer)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		bool flag = Controls.Contains(webPart);
		if (!flag)
		{
			AddWebPartWithRetry(webPart);
		}
		ITrackingPersonalizable trackingPersonalizable = webPart as ITrackingPersonalizable;
		trackingPersonalizable?.BeginSave();
		base.ExportWebPart(webPart, writer);
		trackingPersonalizable?.EndSave();
		if (!flag)
		{
			base.Internals.RemoveWebPart(webPart);
		}
	}

	internal string GetWebPartXml(System.Web.UI.WebControls.WebParts.WebPart webPart, bool shouldUTF8Encode)
	{
		return GetWebPartXml(webPart, shouldUTF8Encode, shouldExcludeSpecialProperties: true, export: true);
	}

	internal string GetWebPartXml(System.Web.UI.WebControls.WebParts.WebPart webPart, bool shouldUTF8Encode, bool shouldExcludeSpecialProperties, bool export)
	{
		string result = null;
		bool flag = false;
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (PersonalizationScope.Shared == Scope && shouldExcludeSpecialProperties)
		{
			if (CanCustomizePages)
			{
				shouldExcludeSpecialProperties = false;
			}
			else if (!m_onPage)
			{
				flag = true;
			}
		}
		WebPartExportMode exportMode = webPart.ExportMode;
		if (shouldExcludeSpecialProperties)
		{
			webPart.ExportMode = WebPartExportMode.NonSensitiveData;
		}
		else
		{
			webPart.ExportMode = WebPartExportMode.All;
		}
		try
		{
			if (flag)
			{
				SetPersonalizationScope(PersonalizationScope.User);
				((SPWebPartPersonalization)base.Personalization).SetScope(m_personalizationScope);
			}
			if (GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Export) == EffectiveWebPartType.AspNet)
			{
				if (shouldUTF8Encode)
				{
					MemoryStream stream = new MemoryStream();
					StreamWriter streamWriter = new StreamWriter(stream);
					XmlTextWriter xmlTextWriter = new XmlTextWriter(streamWriter);
					xmlTextWriter.Formatting = Formatting.Indented;
					ExportWebPartInternal(webPart, xmlTextWriter);
					xmlTextWriter.Flush();
					UTF8Encoding uTF8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
					char[] chars = uTF8Encoding.GetChars((streamWriter.BaseStream as MemoryStream).ToArray());
					result = new string(chars);
				}
				else
				{
					StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
					XmlTextWriter xmlTextWriter2 = new XmlTextWriter(stringWriter);
					xmlTextWriter2.Formatting = Formatting.Indented;
					ExportWebPartInternal(webPart, xmlTextWriter2);
					xmlTextWriter2.Flush();
					result = stringWriter.ToString();
				}
			}
			else
			{
				WebPart webPart2 = webPart as WebPart;
				XmlDocument xmlDocument = new XmlDocument();
				XmlElement xmlElement = xmlDocument.CreateElement("Assembly", "http://schemas.microsoft.com/WebPart/v2");
				xmlElement.InnerText = webPart2.GetType().Assembly.FullName.ToString();
				webPart2.UnknownXmlElements.Add(xmlElement);
				XmlElement xmlElement2 = xmlDocument.CreateElement("TypeName", "http://schemas.microsoft.com/WebPart/v2");
				xmlElement2.InnerText = webPart2.GetType().ToString();
				webPart2.UnknownXmlElements.Add(xmlElement2);
				webPart2.IsExporting = export;
				result = (shouldUTF8Encode ? webPart2.WriteXmlAsUtf8(shouldExcludeSpecialProperties) : webPart2.WriteXml(shouldExcludeSpecialProperties));
			}
		}
		finally
		{
			if (flag)
			{
				SetPersonalizationScope(PersonalizationScope.Shared);
				((SPWebPartPersonalization)base.Personalization).SetScope(m_personalizationScope);
			}
			webPart.ExportMode = exportMode;
		}
		return result;
	}

	private static bool IsValidMetrics(Unit unitValue)
	{
		bool flag = false;
		switch (unitValue.Type)
		{
		case UnitType.Pixel:
		case UnitType.Point:
		case UnitType.Pica:
		case UnitType.Inch:
		case UnitType.Mm:
		case UnitType.Cm:
			return true;
		default:
			return false;
		}
	}

	public static void SetIsIncludedFilter(System.Web.UI.WebControls.WebParts.WebPart part, string value)
	{
		if (RuntimeFilter != null)
		{
			try
			{
				value = RuntimeFilter.ValidateIsIncludedFilter(value);
			}
			catch
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("IsIncludedFilterValidationFailure", RuntimeFilterStrings[0]));
			}
		}
		if (!(part is WebPart webPart))
		{
			part.AuthorizationFilter = value;
		}
		else
		{
			webPart.AuthorizationFilterBase = value;
		}
	}

	internal static bool GetAllowEditingInPersonalView(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		try
		{
			if (webPart.Zone is WebPartZone webPartZone)
			{
				return webPartZone.AllowPersonalization;
			}
		}
		catch (NullReferenceException)
		{
		}
		return true;
	}

	internal static bool GetAllowLayoutChange(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		try
		{
			WebPartZoneBase zone = webPart.Zone;
			if (zone != null)
			{
				return zone.AllowLayoutChange;
			}
		}
		catch (NullReferenceException)
		{
		}
		return true;
	}

	internal bool GetAllowDelete(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (!IsWebPartOnPage(webPart))
		{
			return false;
		}
		bool result = false;
		if (GetAllowLayoutChange(webPart) || IsWikiWebpartZone(webPart.Zone))
		{
			result = GetPermissions(webPart) == Permissions.AllProperties;
		}
		return result;
	}

	internal bool? GetSafeAgainstScriptAttachedProperty(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		SPAttachedProperty sPAttachedProperty = AttachedProperties.Get(webPart, "SafeAgainstScript");
		if (sPAttachedProperty != null)
		{
			return (bool)sPAttachedProperty.Value;
		}
		return null;
	}

	public Permissions GetPermissions(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (CustomToolPaneShowing)
		{
			return Permissions.AllProperties;
		}
		WebPart webPart2 = webPart as WebPart;
		if (!IsWebPartOnPage(webPart) || (webPart2 != null && webPart2.InAfterDeserialize))
		{
			return Permissions.None;
		}
		SPAttachedProperty sPAttachedProperty = AttachedProperties.Get(webPart, "Permissions");
		if (sPAttachedProperty == null)
		{
			bool flag = true;
			bool flag2 = true;
			bool flag3 = true;
			if (m_onPage)
			{
				flag3 = webPart.AllowEdit;
				if (webPart.Zone is WebPartZone webPartZone)
				{
					flag = webPartZone.AllowPersonalization;
					flag2 = webPartZone.AllowCustomization;
				}
			}
			Permissions permissions = ((!CustomizationMode && CanPersonalizeWebParts && flag) ? ((GetSPWebPartType(webPart) != WebPartType.OnlyForMe) ? (flag3 ? Permissions.PersonalProperties : Permissions.None) : Permissions.AllProperties) : ((((!CustomizationMode || !CanCustomizePages) && !ForWebPartRender) || !flag2) ? Permissions.None : Permissions.AllProperties));
			sPAttachedProperty = new SPAttachedProperty(permissions, isPersonalizable: false, PersonalizationScope.Shared);
			AttachedProperties.Set(webPart, "Permissions", sPAttachedProperty);
		}
		return (Permissions)sPAttachedProperty.Value;
	}

	protected override System.Web.UI.WebControls.WebParts.WebPart CopyWebPart(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		return webPart;
	}

	internal void CacheWriteInternal(Guid storageKey, byte[] cacheData, Storage storage, bool omCall)
	{
		if (cacheData != null && (cacheData.Length < 0 || cacheData.Length > int.MaxValue))
		{
			throw new ArgumentOutOfRangeException();
		}
		System.Web.UI.WebControls.WebParts.WebPart webPart = ThrowIfInvalidStorageKey(storageKey);
		if (storage == Storage.None)
		{
			storage = ((WebPartType.Shared != GetSPWebPartType(webPart)) ? Storage.Personal : Storage.Shared);
		}
		if ((Storage.Personal == storage && !CanPersonalizeWebParts) || ((PersonalizationScope.Shared != m_personalizationScope || Storage.Shared != storage) && m_personalizationScope != PersonalizationScope.User))
		{
			return;
		}
		try
		{
			if (m_personalizationScope == PersonalizationScope.User && Storage.Personal == storage)
			{
				ThrowIfCantModifyZone(GetZoneID(webPart), throwIfLocked: false);
			}
		}
		catch
		{
			return;
		}
		Web.Request.UpdateWebPartCache(Web.Url, storage == Storage.Shared, storageKey.ToString().ToUpper(CultureInfo.InvariantCulture), ref cacheData, omCall);
	}

	internal void CacheWriteInternal(Guid storageKey, byte[] cacheData, Storage storage)
	{
		CacheWriteInternal(storageKey, cacheData, storage, omCall: false);
	}

	internal void CacheWrite(Guid storageKey, byte[] cacheData, Storage storage)
	{
		CacheWriteInternal(storageKey, cacheData, storage, omCall: true);
	}

	internal bool CanEditWebPartProperties(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		if (part == null || part.Zone == null)
		{
			return false;
		}
		if (GetPermissions(part) == Permissions.None)
		{
			return false;
		}
		if (part is ErrorWebPart)
		{
			return false;
		}
		if (part is TitleBarWebPart)
		{
			return CustomizationMode;
		}
		return true;
	}

	internal void InitWebPartMobileRenderingAdapters(HttpBrowserCapabilities browser)
	{
		if (browser == null)
		{
			throw new ArgumentNullException("browser");
		}
		if (m_webPartMobileAdapters != null || browser.Adapters == null)
		{
			return;
		}
		Type typeFromHandle = typeof(System.Web.UI.WebControls.WebParts.WebPart);
		m_webPartMobileAdapters = new Dictionary<string, string>();
		foreach (string key in browser.Adapters.Keys)
		{
			Type type = Type.GetType(key);
			if (type.IsSubclassOf(typeFromHandle))
			{
				string value = browser.Adapters[key] as string;
				m_webPartMobileAdapters.Add(key, value);
			}
		}
	}

	internal bool HasMobileRenderingAdapter(System.Web.UI.WebControls.WebParts.WebPart aspWebPart)
	{
		if (aspWebPart == null)
		{
			throw new ArgumentNullException("aspWebPart");
		}
		bool result = false;
		HttpRequest httpRequest = (IsContextCurrentValid ? HttpContext.Current.Request : null);
		if (httpRequest != null && httpRequest.Browser != null)
		{
			InitWebPartMobileRenderingAdapters(httpRequest.Browser);
			Type type = aspWebPart.GetType();
			if (null != type)
			{
				result = m_webPartMobileAdapters.ContainsKey(type.AssemblyQualifiedName);
			}
		}
		return result;
	}

	internal void SetMobileIsClosed(System.Web.UI.WebControls.WebParts.WebPart aspWebPart, bool isClosed)
	{
		if (aspWebPart == null)
		{
			throw new ArgumentNullException("aspWebPart");
		}
		string mobileIsClosedProperty = WebPartMobileUtility.MobileIsClosedProperty;
		SPAttachedProperty sPAttachedProperty = AttachedProperties.Get(aspWebPart, mobileIsClosedProperty);
		if (sPAttachedProperty == null && isClosed)
		{
			sPAttachedProperty = new SPAttachedProperty(true, isPersonalizable: true, PersonalizationScope.Shared);
			AttachedProperties.Set(aspWebPart, mobileIsClosedProperty, sPAttachedProperty);
		}
		else if (sPAttachedProperty != null && !isClosed)
		{
			AttachedProperties.Remove(aspWebPart, mobileIsClosedProperty);
		}
	}

	internal void SetMobileZoneIndex(System.Web.UI.WebControls.WebParts.WebPart aspWebPart, uint zoneIndex)
	{
		if (aspWebPart == null)
		{
			throw new ArgumentNullException();
		}
		string mobileZoneIndexProperty = WebPartMobileUtility.MobileZoneIndexProperty;
		SPAttachedProperty propertyData = new SPAttachedProperty(zoneIndex, isPersonalizable: true, PersonalizationScope.Shared);
		AttachedProperties.Set(aspWebPart, mobileZoneIndexProperty, propertyData);
	}

	internal void InitWebPartsInMobilePage()
	{
		if (m_webPartsInMobilePage != null || m_closedWebPartsInMobilePage != null)
		{
			return;
		}
		int num = ((WebPartZoneIds != null) ? WebPartZoneIds.Length : (-1));
		if (num == -1)
		{
			return;
		}
		m_webPartsInMobilePage = new List<System.Web.UI.WebControls.WebParts.WebPart>[num + 1];
		m_closedWebPartsInMobilePage = new List<System.Web.UI.WebControls.WebParts.WebPart>[num + 1];
		foreach (System.Web.UI.WebControls.WebParts.WebPart supersetWebPart in SupersetWebParts)
		{
			if (supersetWebPart == null || supersetWebPart.IsClosed || !HasMobileRenderingAdapter(supersetWebPart) || (supersetWebPart is XsltListViewWebPart && !WebPartMobileUtility.IsMobileEnabledXsltLvwp(supersetWebPart)) || (supersetWebPart is ListViewWebPart && !WebPartMobileUtility.IsMobileEnabledLvwp(supersetWebPart)))
			{
				continue;
			}
			SPAttachedProperty sPAttachedProperty = AttachedProperties.Get(supersetWebPart, WebPartMobileUtility.MobileIsClosedProperty);
			SPAttachedProperty sPAttachedProperty2 = AttachedProperties.Get(supersetWebPart, WebPartMobileUtility.ZoneIdProperty);
			if (!m_useMobileZoneIndexSort)
			{
				SPAttachedProperty sPAttachedProperty3 = AttachedProperties.Get(supersetWebPart, WebPartMobileUtility.MobileZoneIndexProperty);
				if (sPAttachedProperty3 != null)
				{
					m_useMobileZoneIndexSort = true;
				}
			}
			int num2 = Array.IndexOf(WebPartZoneIds, sPAttachedProperty2.Value);
			if (-1 == num2)
			{
				num2 = num;
			}
			if (sPAttachedProperty == null)
			{
				if (m_webPartsInMobilePage[num2] == null)
				{
					m_webPartsInMobilePage[num2] = new List<System.Web.UI.WebControls.WebParts.WebPart>();
				}
				m_webPartsInMobilePage[num2].Add(supersetWebPart);
			}
			else
			{
				if (m_closedWebPartsInMobilePage[num2] == null)
				{
					m_closedWebPartsInMobilePage[num2] = new List<System.Web.UI.WebControls.WebParts.WebPart>();
				}
				m_closedWebPartsInMobilePage[num2].Add(supersetWebPart);
			}
		}
	}

	internal string GetDisplayTitleInMobilePage(System.Web.UI.WebControls.WebParts.WebPart webPart, bool includeClosedWebParts)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (!_allowCreateDisplayTitles)
		{
			return string.Empty;
		}
		if (_displayTitles == null)
		{
			InitWebPartsInMobilePage();
			if (includeClosedWebParts)
			{
				_displayTitles = CreateDisplayTitles(AllWebPartsInMobilePage, bForToolTip: true);
			}
			else
			{
				_displayTitles = CreateDisplayTitles(WebPartsInMobilePage, bForToolTip: true);
			}
		}
		return (string)_displayTitles[webPart];
	}

	public static WebPart CreateWebPartFromList(SPList list)
	{
		return CreateWebPartFromList(list, forCustomToolpane: false);
	}

	public static WebPart CreateWebPartFromList(SPList list, bool forCustomToolpane)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		WebPart webPart;
		if (UseDataView(list, null, forCustomToolpane))
		{
			XsltListViewWebPart xsltListViewWebPart = new XsltListViewWebPart();
			xsltListViewWebPart.ListName = list.InternalName;
			if (SPContext.Current != null && SPContext.Current.Web != null && list.ParentWeb.ID != SPContext.Current.Web.ID)
			{
				xsltListViewWebPart.WebId = list.ParentWeb.ID;
			}
			webPart = xsltListViewWebPart;
		}
		else
		{
			ListViewWebPart listViewWebPart = new ListViewWebPart();
			listViewWebPart.ListName = list.InternalName;
			if (SPContext.Current != null && SPContext.Current.Web != null && list.ParentWeb.ID != SPContext.Current.Web.ID)
			{
				listViewWebPart.WebId = list.ParentWeb.ID;
			}
			webPart = listViewWebPart;
		}
		webPart.Title = list.Title;
		webPart.Description = list.Description;
		webPart.CatalogIconImageUrl = list.ImageUrl;
		if (!string.IsNullOrEmpty(list.DefaultViewUrl))
		{
			webPart.TitleUrl = list.DefaultViewUrl;
		}
		SPWeb sPWeb = null;
		if (webPart != null && webPart.Web != null)
		{
			sPWeb = webPart.Web;
		}
		else if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			sPWeb = SPContext.Current.Web;
		}
		if (sPWeb != null && !CanUserScript(sPWeb) && webPart != null && sPWeb.SafeControls != null && !sPWeb.SafeControls.SafeAgainstScript(webPart.GetType(), out var unsafeErrorMessage))
		{
			throw new SafeControls.UnsafeControlException(SafeControls.UnsafeControlException.MakeGenericUnsafeExceptionMessage(unsafeErrorMessage));
		}
		return webPart;
	}

	private void WriteWebPartManagerEngagementEvent(string eventName)
	{
		int num = 0;
		if (SPContext.IsCurrentContextInitialized && SPContext.Current.Web != null)
		{
			SPWeb web = SPContext.Current.Web;
			num = web.WebTemplateId;
		}
		SPUserEngagement.WriteLog(eventName, new Dictionary<string, object> { { "WebTemplateId", num } });
	}
}
