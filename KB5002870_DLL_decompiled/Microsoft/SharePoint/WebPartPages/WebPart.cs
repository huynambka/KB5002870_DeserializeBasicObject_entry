using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(false)]
[SupportsAttributeMarkup(false)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2")]
[XmlType("Microsoft.SharePoint.WebPartPages.WebPart", Namespace = "http://schemas.microsoft.com/WebPart/v2")]
public abstract class WebPart : System.Web.UI.WebControls.WebParts.WebPart, INamingContainer, IAttributeAccessor, IConnectionData
{
	private class EmbeddedXmlReader : XmlTextReader
	{
		public HashSet PropertyNames;

		private TypeCacheEntry _tce;

		public EmbeddedXmlReader(TextReader reader, Type type, SPWeb spWeb)
			: base(reader)
		{
			base.DtdProcessing = DtdProcessing.Prohibit;
			PropertyNames = new HashSet();
			_tce = spWeb.TypeCache[type, spWeb.IsAppWeb, false];
		}

		public override bool Read()
		{
			bool flag = base.Read();
			if (flag && base.NodeType == XmlNodeType.Element && base.Depth == 1)
			{
				string key = (base.NamespaceURI + ":" + base.LocalName).ToLower(_tce.AssemblyCulture);
				string text = (string)_tce.PersistedNames[key];
				if (text != null)
				{
					PropertyNames.Add(text);
				}
			}
			return flag;
		}
	}

	private class TimeoutThreadPacket
	{
		public object state;

		public WaitCallback beginCallBack;

		public CultureInfo currentCulture;

		public CultureInfo currentUICulture;
	}

	internal class GetNextLinkHelper
	{
		private string[] m_links;

		private int m_linkIndex;

		internal GetNextLinkHelper(string[] links)
		{
			m_links = links;
		}

		internal string GetNextLink()
		{
			if (m_links != null)
			{
				return m_links[m_linkIndex++];
			}
			return null;
		}
	}

	internal class Typeof
	{
		internal static Type ContentEditorWebPart;

		internal static Type PageViewerWebPart;

		internal static Type ImageWebPart;

		internal static Type XmlWebPart;

		internal static Type DataViewWebPart;

		internal static Type ListFormWebPart;

		internal static Type TitleBarWebPart;

		static Typeof()
		{
			ContentEditorWebPart = typeof(ContentEditorWebPart);
			PageViewerWebPart = typeof(PageViewerWebPart);
			ImageWebPart = typeof(ImageWebPart);
			XmlWebPart = typeof(XmlWebPart);
			DataViewWebPart = typeof(DataViewWebPart);
			ListFormWebPart = typeof(ListFormWebPart);
			TitleBarWebPart = typeof(TitleBarWebPart);
		}
	}

	internal delegate void SaveWebPartCallback(SPLayoutProperties layoutProperties, bool skipRightsCheck, bool skipSafeAgainstScriptCheck);

	internal class V2AsyncResult : IAsyncResult
	{
		private bool _completed;

		private IAsyncResult _innerAsyncResult;

		bool IAsyncResult.IsCompleted => _completed;

		WaitHandle IAsyncResult.AsyncWaitHandle => _innerAsyncResult.AsyncWaitHandle;

		object IAsyncResult.AsyncState => _innerAsyncResult.AsyncState;

		bool IAsyncResult.CompletedSynchronously => _innerAsyncResult.CompletedSynchronously;

		public IAsyncResult InnerAsyncResult => _innerAsyncResult;

		public V2AsyncResult(IAsyncResult asyncResult)
		{
			_innerAsyncResult = asyncResult;
		}

		public void SetCompleted()
		{
			_completed = true;
		}
	}

	internal const string StorageKeyQualifier = "MSOWebPart_";

	private const string WebPartKey = "WebPart";

	internal const int MaximumZoneIDLength = 64;

	public const int UnlimitedConnections = -1;

	public const int LimitOneConnection = 1;

	internal Task m_webPartLoadTask;

	internal static Guid g_wptidListViewWebPart = new Guid("{7368C644-A968-5565-FDEB-0A1AFF5668B4}");

	internal static Guid g_wptidDataViewWebPart = new Guid("{531620EE-9A5D-3C78-C2E6-8DF7EC4F5766}");

	private SPWebPartPageComponent m_pageComponent;

	private static string WebPartQualifier = "WPQ";

	internal static string __isIncludedFilterBuilderUrl;

	internal static string __isIncludedFilterFriendlyName;

	internal static string __isIncludedFilterTooltip;

	private static int __webPartPropertySizeLimit = 1024;

	internal string _wpq;

	private UnknownXmlElementCollection _unknownXmlElements;

	private string _serializedAttachedPropertiesShared;

	private string _serializedAttachedPropertiesUser;

	private IDictionary _attachedProperties;

	private PartCache _partCache;

	internal bool _stale;

	private CacheType __cacheType;

	internal string _cacheFileHash;

	internal SPFileLevel _fileLevel = SPFileLevel.Published;

	internal Guid _docId;

	private int _version;

	internal Guid _newWebPartType = Guid.Empty;

	private bool _cacheTypeInitialized;

	private Guid _storageKey;

	private string _storageKeyAsString = string.Empty;

	private string _storageKeyAsId;

	private Guid _connectionID = Guid.Empty;

	internal bool _inDesign;

	internal bool _noHeaderFooter;

	private string _caption = string.Empty;

	internal bool _serializeAll;

	private WebPart _webPartDefault;

	private PartChromeType _effectiveChromeType = PartChromeType.TitleAndBorder;

	private bool _isIncluded = true;

	private bool _suppressWebPartChrome;

	private bool _useIsIncluded = true;

	private string _zoneID;

	private bool _onInitFired;

	private bool _onDataBindingFired;

	private bool _onPreRenderFired;

	private bool _onUnloadFired;

	private Menu _webPartMenu;

	internal SPWeb _web;

	private bool _saveProperties;

	private bool _saveSomeProperties;

	private bool _ignoreLayoutLocked;

	private EffectedProperties _isDirty;

	private bool _isVisible = true;

	private string _uniqueTitleForToolTip;

	private SaveWebPartCallback _saveWebPartCallback;

	private bool _inAfterDeserialize;

	private SPLimitedWebPartManager _limitedWebPartManager;

	private SPWebPartManager _webPartManager;

	private bool _connectionsLinksFixedUp;

	private bool _isExporting;

	internal bool _dataHasBeenSet;

	private string _connections = string.Empty;

	private string _spConnections = string.Empty;

	private bool _useDefaultStyles = true;

	private bool _useDefaultMenu = true;

	private bool _connectionFailed;

	private WebPartConnector _connector;

	private bool _hasParsedLiteralControlDWP;

	private IDictionary _connectionAgents;

	private ProviderConnectionPointCollection _providerConnectionPointsOnConnectionAgent;

	private ConsumerConnectionPointCollection _consumerConnectionPointsOnConnectionAgent;

	private string _styleSheet;

	private int _partOrder;

	private string _importErrorMessage;

	private bool m_statePromoted;

	private SPWebPartCollection _parentCollection;

	private RenderMode m_ExplicitlySetRenderMode = RenderMode.NotSet;

	private ArrayList _v2AsyncResultList = new ArrayList();

	internal SPWebPartPageComponent PageComponent
	{
		get
		{
			return m_pageComponent;
		}
		set
		{
			m_pageComponent = value;
		}
	}

	internal CacheType _cacheType
	{
		get
		{
			return __cacheType;
		}
		set
		{
			__cacheType = value;
		}
	}

	[Category("Appearance")]
	[Description("Title")]
	[WebPartStorage(Storage = Storage.Personal)]
	[XmlElement("Title", IsNullable = false)]
	public override string Title
	{
		get
		{
			return base.Title;
		}
		set
		{
			base.Title = value;
		}
	}

	[Category("General")]
	[Description("FrameType")]
	[Obsolete("Use ChromeType instead.")]
	[WebPartStorage(Storage = Storage.Personal)]
	[XmlElement("FrameType", IsNullable = false)]
	public FrameType FrameType
	{
		get
		{
			return ConvertToWSSFrameType(ChromeType);
		}
		set
		{
			ChromeType = ConvertToAspPartChromeType(value);
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage = Storage.None)]
	public bool SuppressWebPartChrome
	{
		get
		{
			return _suppressWebPartChrome;
		}
		set
		{
			_suppressWebPartChrome = value;
		}
	}

	[Category("Advanced")]
	[Description("Description")]
	[WebPartStorage(Storage = Storage.Shared)]
	[XmlElement("Description", IsNullable = false)]
	public override string Description
	{
		get
		{
			return base.Description;
		}
		set
		{
			base.Description = value;
		}
	}

	[Category("Layout")]
	[Description("IsIncluded")]
	[Obsolete("Use IsClosed instead.")]
	[WebPartStorage(Storage = Storage.Personal)]
	[XmlElement("IsIncluded")]
	public bool IsIncluded
	{
		get
		{
			SPWebPartManager webPartManager = WebPartManager;
			if (webPartManager == null)
			{
				return _isIncluded;
			}
			if (_useIsIncluded)
			{
				IsIncluded = _isIncluded;
			}
			return !base.IsClosed;
		}
		set
		{
			SPWebPartManager webPartManager = WebPartManager;
			if (webPartManager == null)
			{
				_useIsIncluded = true;
				if (_isIncluded != value)
				{
					ValidateIsIncludedStateChange(value);
					_isIncluded = value;
				}
			}
			else
			{
				_useIsIncluded = false;
				if (base.IsClosed == !value)
				{
					_isIncluded = value;
				}
				else
				{
					webPartManager.SetIsClosed(this, !value, validate: true);
				}
			}
		}
	}

	internal bool IsIncluded_NoValidation
	{
		set
		{
			_isIncluded = value;
		}
	}

	internal Guid NewWebPartTypeId
	{
		get
		{
			return _newWebPartType;
		}
		set
		{
			_newWebPartType = value;
		}
	}

	[Category("Layout")]
	[Description("ZoneID")]
	[WebPartStorage(Storage = Storage.Personal)]
	[XmlElement("ZoneID", IsNullable = false)]
	public string ZoneID
	{
		get
		{
			SPWebPartManager webPartManager = WebPartManager;
			string value = ((webPartManager != null) ? webPartManager.GetZoneID(this) : _zoneID);
			return Utility.GetMemberString(value);
		}
		set
		{
			if (!(_zoneID == value))
			{
				SPWebPartManager webPartManager = WebPartManager;
				if (webPartManager == null)
				{
					ValidateZoneIDStateChange(value);
					Utility.SetMemberString(ref _zoneID, value);
				}
				else
				{
					webPartManager.SetZoneID(this, value, validate: true);
				}
			}
		}
	}

	internal string ZoneID_NoValidation
	{
		get
		{
			return _zoneID;
		}
		set
		{
			Utility.SetMemberString(ref _zoneID, value);
		}
	}

	[Category("Layout")]
	[Description("PartOrder")]
	[Obsolete("Use ZoneIndex instead.")]
	[WebPartStorage(Storage = Storage.Personal)]
	[XmlElement("PartOrder")]
	public int PartOrder
	{
		get
		{
			if (WebPartManager != null)
			{
				return base.ZoneIndex;
			}
			return _partOrder;
		}
		set
		{
			_partOrder = ((value >= 0) ? value : 0);
			WebPartManager?.SetZoneIndex(this, _partOrder);
		}
	}

	internal int PartOrder_NoValidation
	{
		get
		{
			return _partOrder;
		}
		set
		{
			_partOrder = value;
		}
	}

	[Category("Appearance")]
	[Description("FrameState")]
	[Obsolete("Use ChromeState instead.")]
	[WebPartStorage(Storage = Storage.Personal)]
	[XmlElement("FrameState")]
	public FrameState FrameState
	{
		get
		{
			return ConvertToWSSFrameState(ChromeState);
		}
		set
		{
			ChromeState = ConvertToAspPartChromeState(value);
		}
	}

	[Category("Size")]
	[Description("Height")]
	[Personalizable]
	[WebPartStorage(Storage = Storage.Personal)]
	[XmlElement("Height", IsNullable = false)]
	public new string Height
	{
		get
		{
			return base.Height.ToString();
		}
		set
		{
			base.Height = ConvertStringToUnit(value);
		}
	}

	[Category("Size")]
	[Description("Width")]
	[Personalizable]
	[WebPartStorage(Storage = Storage.Personal)]
	[XmlElement("Width", IsNullable = false)]
	public new string Width
	{
		get
		{
			return base.Width.ToString();
		}
		set
		{
			base.Width = ConvertStringToUnit(value);
		}
	}

	[Category("Advanced")]
	[Description("AllowRemove")]
	[Obsolete("Use AllowClose instead.")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("AllowRemove")]
	public bool AllowRemove
	{
		get
		{
			return base.AllowClose;
		}
		set
		{
			base.AllowClose = value;
		}
	}

	[Category("Advanced")]
	[Description("AllowZoneChange")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("AllowZoneChange")]
	public override bool AllowZoneChange
	{
		get
		{
			return base.AllowZoneChange;
		}
		set
		{
			base.AllowZoneChange = value;
		}
	}

	[Category("Advanced")]
	[Description("AllowMinimize")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("AllowMinimize")]
	public override bool AllowMinimize
	{
		get
		{
			return base.AllowMinimize;
		}
		set
		{
			base.AllowMinimize = value;
		}
	}

	[Category("Advanced")]
	[Description("AllowConnect")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("AllowConnect")]
	public override bool AllowConnect
	{
		get
		{
			return base.AllowConnect;
		}
		set
		{
			base.AllowConnect = value;
		}
	}

	[Category("Advanced")]
	[Description("AllowEdit")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("AllowEdit")]
	public override bool AllowEdit
	{
		get
		{
			return base.AllowEdit;
		}
		set
		{
			base.AllowEdit = value;
		}
	}

	[Category("Advanced")]
	[Description("AllowHide")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("AllowHide")]
	public override bool AllowHide
	{
		get
		{
			return base.AllowHide;
		}
		set
		{
			base.AllowHide = value;
		}
	}

	[Category("Appearance")]
	[Description("IsVisible")]
	[Obsolete("Use Hidden instead.")]
	[WebPartStorage(Storage = Storage.Personal)]
	[XmlElement("IsVisible")]
	public bool IsVisible
	{
		get
		{
			return _isVisible;
		}
		set
		{
			_isVisible = value;
		}
	}

	[WebPartStorage(Storage.None)]
	public override bool Hidden
	{
		get
		{
			if (!base.IsStandalone)
			{
				return !IsVisible;
			}
			return false;
		}
		set
		{
			IsVisible = !value;
		}
	}

	[WebPartStorage(Storage.None)]
	public override string CatalogIconImageUrl
	{
		get
		{
			return base.CatalogIconImageUrl;
		}
		set
		{
			if (ShouldValidate && !string.IsNullOrEmpty(value) && Web != null)
			{
				string text = Utility.ConvertServerLinksToRelative(value, Web);
				if (text != null)
				{
					value = text;
				}
			}
			base.CatalogIconImageUrl = value;
		}
	}

	[WebPartStorage(Storage.None)]
	public override string TitleIconImageUrl
	{
		get
		{
			return base.TitleIconImageUrl;
		}
		set
		{
			if (ShouldValidate && !string.IsNullOrEmpty(value) && Web != null)
			{
				string text = Utility.ConvertServerLinksToRelative(value, Web);
				if (text != null)
				{
					value = text;
				}
			}
			base.TitleIconImageUrl = value;
		}
	}

	[WebPartStorage(Storage.None)]
	public override string TitleUrl
	{
		get
		{
			return base.TitleUrl;
		}
		set
		{
			if (ShouldValidate && !string.IsNullOrEmpty(value) && Web != null)
			{
				string text = Utility.ConvertServerLinksToRelative(value, Web);
				if (text != null)
				{
					value = text;
				}
			}
			base.TitleUrl = value;
		}
	}

	[Category("Advanced")]
	[Description("DetailLink")]
	[HtmlDesigner("", HtmlEditorBuilderType = "file")]
	[Obsolete("Use TitleUrl instead.")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("DetailLink", IsNullable = false)]
	public string DetailLink
	{
		get
		{
			return TitleUrl;
		}
		set
		{
			TitleUrl = value;
		}
	}

	[WebPartStorage(Storage.None)]
	public override string HelpUrl
	{
		get
		{
			return base.HelpUrl;
		}
		set
		{
			if (ShouldValidate && !string.IsNullOrEmpty(value) && Web != null)
			{
				string text = Utility.ConvertServerLinksToRelative(value, Web);
				if (text != null)
				{
					value = text;
				}
			}
			base.HelpUrl = value;
		}
	}

	[Category("Setup")]
	[Description("HelpLink")]
	[HtmlDesigner("", HtmlEditorBuilderType = "file")]
	[Obsolete("Use HelpUrl instead.")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("HelpLink", IsNullable = false)]
	public string HelpLink
	{
		get
		{
			return HelpUrl;
		}
		set
		{
			HelpUrl = value;
		}
	}

	[Category("Setup")]
	[Description("HelpMode")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("HelpMode")]
	public override WebPartHelpMode HelpMode
	{
		get
		{
			return base.HelpMode;
		}
		set
		{
			base.HelpMode = value;
		}
	}

	[Category("Appearance")]
	[Description("Dir")]
	[Obsolete("Use Direction instead.")]
	[WebPartStorage(Storage.Personal)]
	[XmlElement("Dir")]
	public Direction Dir
	{
		get
		{
			return ConvertToWSSDirection(Direction);
		}
		set
		{
			base.Direction = ConvertToAspDirection(value);
		}
	}

	[Category("Setup")]
	[Description("PartImageSmall")]
	[HtmlDesigner("", HtmlEditorBuilderType = "picture")]
	[Obsolete("Use TitleIconImageUrl instead.")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("PartImageSmall")]
	public string PartImageSmall
	{
		get
		{
			return TitleIconImageUrl;
		}
		set
		{
			TitleIconImageUrl = value;
		}
	}

	[Category("Setup")]
	[Description("MissingAssembly")]
	[Obsolete("Use ImportErrorMessage instead.")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("MissingAssembly")]
	public string MissingAssembly
	{
		get
		{
			return ImportErrorMessage;
		}
		set
		{
			ImportErrorMessage = value;
		}
	}

	[WebPartStorage(Storage.None)]
	public override string ImportErrorMessage
	{
		get
		{
			if (_importErrorMessage == null)
			{
				_importErrorMessage = WebPartPageResource.GetString("DefaultImportErrorMessage");
			}
			return _importErrorMessage;
		}
		set
		{
			_importErrorMessage = value;
		}
	}

	[Category("Setup")]
	[Description("PartImageLarge")]
	[HtmlDesigner("", HtmlEditorBuilderType = "picture")]
	[Obsolete("Use CatalogIconImageUrl instead.")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("PartImageLarge")]
	public string PartImageLarge
	{
		get
		{
			return CatalogIconImageUrl;
		}
		set
		{
			CatalogIconImageUrl = value;
		}
	}

	[Category("Advanced")]
	[HtmlDesigner("MSO_DynamicBuilder")]
	[Obsolete("Use AuthorizationFilter instead.")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("IsIncludedFilter")]
	public string IsIncludedFilter
	{
		get
		{
			return AuthorizationFilter;
		}
		set
		{
			AuthorizationFilter = value;
		}
	}

	internal string AuthorizationFilterBase
	{
		set
		{
			base.AuthorizationFilter = value;
		}
	}

	[WebPartStorage(Storage.None)]
	public override string AuthorizationFilter
	{
		get
		{
			return base.AuthorizationFilter;
		}
		set
		{
			SPWebPartManager.SetIsIncludedFilter(this, value);
		}
	}

	[Category("Advanced")]
	[Description("ExportControlledProperties")]
	[Obsolete("Use ExportMode instead.")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("ExportControlledProperties", IsNullable = false)]
	public bool ExportControlledProperties
	{
		get
		{
			if (ExportMode != WebPartExportMode.All)
			{
				return false;
			}
			return true;
		}
		set
		{
			if (value)
			{
				ExportMode = WebPartExportMode.All;
			}
			else
			{
				ExportMode = WebPartExportMode.NonSensitiveData;
			}
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage = Storage.Shared)]
	[XmlElement("ConnectionID")]
	public Guid ConnectionID
	{
		get
		{
			return _connectionID;
		}
		set
		{
			_connectionID = value;
		}
	}

	internal bool ConnectionFailed
	{
		get
		{
			return _connectionFailed;
		}
		set
		{
			ULS.ShipAssertTag(943286898u, ULSCat.msoulscat_WSS_WebParts, value, "why are we trying to set connection failed to false?");
			_connectionFailed = true;
		}
	}

	protected CacheType CacheType
	{
		get
		{
			if (!_cacheTypeInitialized)
			{
				throw new InvalidOperationException();
			}
			return _cacheType;
		}
	}

	internal BrowserType BrowserType => SmartControl.GetBrowserType(WebPartManager);

	internal bool DownLevelRender => SmartControl.GetDownLevelRender(WebPartManager);

	internal WebPartZone WebPartZone
	{
		get
		{
			if (_inDesign || (SPContext.Current != null && SPContext.Current.IsDesignTime))
			{
				return Parent as WebPartZone;
			}
			if (base.WebPartManager != null)
			{
				return (WebPartZone)base.Zone;
			}
			return null;
		}
	}

	internal int Version
	{
		get
		{
			return _version;
		}
		set
		{
			_version = value;
		}
	}

	protected internal Menu WebPartMenu
	{
		get
		{
			EnsureChildControls();
			if (_webPartMenu == null && _useDefaultMenu)
			{
				SPWebPartManager webPartManager = WebPartManager;
				_webPartMenu = ((webPartManager != null) ? webPartManager.GetDefaultWebPartMenu(this) : new Menu());
				_webPartMenu.MenuID = WebPartMenuID;
			}
			_useDefaultMenu = false;
			return _webPartMenu;
		}
		set
		{
			_useDefaultMenu = false;
			_webPartMenu = value;
		}
	}

	internal Menu WebPartMenuReadOnly
	{
		get
		{
			SPWebPartManager webPartManager = WebPartManager;
			if (_useDefaultMenu && webPartManager != null)
			{
				return webPartManager.DefaultWebPartMenu;
			}
			return WebPartMenu;
		}
	}

	internal new SPWebPartManager WebPartManager
	{
		get
		{
			SPWebPartManager sPWebPartManager = (SPWebPartManager)base.WebPartManager;
			if (sPWebPartManager == null && LimitedWebPartManager != null)
			{
				sPWebPartManager = LimitedWebPartManager.WebPartManager;
			}
			if (sPWebPartManager == null && Page != null)
			{
				sPWebPartManager = (SPWebPartManager)System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(Page);
			}
			if (sPWebPartManager == null && ParentCollection != null)
			{
				sPWebPartManager = ParentCollection.WebPartManager;
			}
			if (sPWebPartManager == null)
			{
				sPWebPartManager = _webPartManager;
			}
			_webPartManager = sPWebPartManager;
			return _webPartManager;
		}
		set
		{
			_webPartManager = value;
		}
	}

	internal SPLimitedWebPartManager LimitedWebPartManager
	{
		get
		{
			return _limitedWebPartManager;
		}
		set
		{
			if (value != null)
			{
				PromoteStateIntoAspWebPart(value.WebPartManager, null);
			}
			_limitedWebPartManager = value;
		}
	}

	internal SPWebPartCollection ParentCollection
	{
		get
		{
			return _parentCollection;
		}
		set
		{
			_parentCollection = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage = Storage.Shared)]
	[XmlElement("ID")]
	public override string ID
	{
		get
		{
			return base.ID;
		}
		set
		{
			base.ID = value;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebPartStorage(Storage.None)]
	public Guid StorageKey => _storageKey;

	internal Guid StorageKeyInternal
	{
		set
		{
			_storageKey = value;
			_storageKeyAsString = _storageKey.ToString();
			_storageKeyAsId = "g_" + _storageKeyAsString.Replace('-', '_');
			if (string.IsNullOrEmpty(base.ID))
			{
				base.ID = _storageKeyAsId;
			}
		}
	}

	internal string StorageKeyAsString
	{
		get
		{
			if (_storageKeyAsString.Length <= 0)
			{
				return Guid.Empty.ToString();
			}
			return _storageKeyAsString;
		}
	}

	protected virtual bool OverflowAuto => true;

	internal bool OverFlowAutoInternal => OverflowAuto;

	internal SPWeb Web
	{
		get
		{
			if (_web == null)
			{
				SPWebPartManager webPartManager = WebPartManager;
				if (webPartManager != null)
				{
					_web = webPartManager.Web;
				}
				else if (ParentCollection != null)
				{
					_web = ParentCollection.Web;
				}
				else if (Context != null)
				{
					_web = SPControl.GetContextWeb(Context);
				}
			}
			return _web;
		}
		set
		{
			_web = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage = Storage.Shared)]
	[XmlElement("Connections", IsNullable = false)]
	public string Connections
	{
		get
		{
			return _connections;
		}
		set
		{
			_connections = value;
		}
	}

	internal bool IsExporting
	{
		get
		{
			return _isExporting;
		}
		set
		{
			_isExporting = value;
		}
	}

	internal WebPartConnector Connector
	{
		get
		{
			if (_connector == null)
			{
				_connector = new WebPartConnector(this);
			}
			return _connector;
		}
	}

	internal ArrayList InterfaceProperties => Connector.InterfaceProperties;

	[Browsable(false)]
	[DefaultValue(null)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[TypeConverter(typeof(WebPartXmlElementCollectionConverter))]
	[WebPartStorage(Storage.Shared)]
	[XmlAnyElement]
	public UnknownXmlElementCollection UnknownXmlElements
	{
		get
		{
			if (_unknownXmlElements == null)
			{
				_unknownXmlElements = new UnknownXmlElementCollection();
			}
			return _unknownXmlElements;
		}
	}

	[Browsable(false)]
	[DefaultValue(null)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("AttachedPropertiesShared")]
	public string SerializedAttachedPropertiesShared
	{
		get
		{
			return _serializedAttachedPropertiesShared;
		}
		set
		{
			_serializedAttachedPropertiesShared = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(null)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebPartStorage(Storage.Personal)]
	[XmlElement("AttachedPropertiesUser")]
	public string SerializedAttachedPropertiesUser
	{
		get
		{
			return _serializedAttachedPropertiesUser;
		}
		set
		{
			_serializedAttachedPropertiesUser = value;
		}
	}

	[WebPartStorage(Storage.None)]
	public virtual string CssStyleSheet
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return _styleSheet;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			_styleSheet = value;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebPartStorage(Storage.None)]
	public bool UseDefaultStyles
	{
		get
		{
			return _useDefaultStyles;
		}
		set
		{
			_useDefaultStyles = value;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public string Qualifier => SPWebPartManager.GetQualifier(this);

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public string ClientName => SPWebPartManager.GetClientName(this);

	internal string DomObjectID => SPWebPartManager.GetDomObjectID(this);

	internal string WebPartZoneCellID => "MSOZoneCell_" + DomObjectID;

	internal string WebPartTitleID => "WebPartTitle" + Qualifier;

	internal string WebPartMenuID => DomObjectID + "_Menu";

	internal RenderMode RenderMode
	{
		get
		{
			if (m_ExplicitlySetRenderMode != RenderMode.NotSet)
			{
				return m_ExplicitlySetRenderMode;
			}
			if (_inDesign)
			{
				return RenderMode.Design;
			}
			if (Parent is WebPartPreview)
			{
				return RenderMode.Preview;
			}
			return RenderMode.Browse;
		}
		set
		{
			m_ExplicitlySetRenderMode = value;
		}
	}

	protected string ClassResourcePath => SPWebPartManager.GetClassResourcePath(Web, GetType());

	protected string ServerRelativeClassResourcePath => SPWebPartManager.GetServerRelativeClassResourcePath(Web, GetType());

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Obsolete("Use Subtitle instead.")]
	[WebPartStorage(Storage.None)]
	public string Caption
	{
		get
		{
			return _caption;
		}
		set
		{
			TruncateStringProperty(ref value, __webPartPropertySizeLimit);
			_caption = value;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override string Subtitle => _caption;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Obsolete("Use SPWebPartManager.GetPermissions instead.")]
	public Permissions Permissions
	{
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		get
		{
			if (WebPartManager != null)
			{
				return WebPartManager.GetPermissions(this);
			}
			return Permissions.None;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Obsolete("Use WebPartManager.DisplayMode instead.")]
	public bool BrowserDesignMode => WebPartManager?.InDesignMode ?? false;

	[Obsolete("Use WebPartZone.ContainerWidth instead.")]
	protected string ContainerWidth
	{
		get
		{
			if (WebPartZone == null)
			{
				return string.Empty;
			}
			return WebPartZone.ContainerWidth;
		}
	}

	protected internal bool ShouldValidate => SPWebPartManager.ShouldValidateWebPartProperties;

	protected bool SerializeAll => _serializeAll;

	internal WebPart WebPartDefault
	{
		get
		{
			if (_webPartDefault == null)
			{
				bool disableSafeControlsCheck = false;
				bool isAppWeb = false;
				if (WebPartManager != null)
				{
					disableSafeControlsCheck = WebPartManager.DisableSafeControlsCheck;
					if (WebPartManager.Web != null)
					{
						isAppWeb = WebPartManager.Web.IsAppWeb;
					}
				}
				TypeCacheEntry typeCacheEntry = Web.TypeCache[GetType(), isAppWeb, disableSafeControlsCheck];
				if (typeCacheEntry.WebPartDefaults[CultureInfo.CurrentUICulture.Name] == null)
				{
					lock (typeCacheEntry)
					{
						typeCacheEntry.WebPartDefaults[CultureInfo.CurrentUICulture.Name] = (WebPart)Activator.CreateInstance(GetType(), BindingFlags.Default, null, null, CultureInfo.CurrentUICulture);
					}
				}
				_webPartDefault = (WebPart)typeCacheEntry.WebPartDefaults[CultureInfo.CurrentUICulture.Name];
			}
			return _webPartDefault;
		}
	}

	[Obsolete("Use Page.RegisterAsyncTask instead.")]
	protected bool WorkItemTimeout => _stale;

	internal bool CanUseLayout
	{
		get
		{
			if (this is ErrorWebPart)
			{
				return false;
			}
			if (WebPartZone != null && WebPartZone.AllowLayoutChange && WebPartZone.CanUseLayout && WebPartManager != null)
			{
				return WebPartManager.GetPermissions(this) != Permissions.None;
			}
			return false;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public string EffectiveTitle => GetEffectiveTitle(this);

	internal string UniqueTitleForToolTip
	{
		get
		{
			return _uniqueTitleForToolTip;
		}
		set
		{
			_uniqueTitleForToolTip = value;
		}
	}

	protected internal bool SaveProperties
	{
		get
		{
			return _saveProperties;
		}
		set
		{
			bool flag = value;
			try
			{
				SetSavePropertiesInternal(flag);
			}
			catch (Exception ex)
			{
				if (flag && Utility.IsHttpGetRequest())
				{
					string text = string.Empty;
					if (WebPartManager != null && null != WebPartManager.FullUrl)
					{
						text = WebPartManager.FullUrl.ToString();
					}
					string @string = WebPartPageResource.GetString("FailedToSavePropertiesOnGetEventMsg", text, GetType().AssemblyQualifiedName, ex.Message);
					ULSEvent.eventULS7050.Send(@string);
				}
				throw;
			}
		}
	}

	internal bool SaveSomeProperties
	{
		get
		{
			return _saveSomeProperties;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			if (value && Utility.IsHttpGetRequest())
			{
				SetSaveSomePropertiesOnGet(value);
			}
			else
			{
				_saveSomeProperties = value;
			}
		}
	}

	internal bool IgnoreLayoutLocked
	{
		get
		{
			return _ignoreLayoutLocked;
		}
		set
		{
			_ignoreLayoutLocked = value;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Storage EffectiveStorage
	{
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		get
		{
			if (WebPartManager == null || !WebPartManager.IsWebPartOnPage(this))
			{
				return Storage.None;
			}
			if (PersonalizationScope.Shared != WebPartManager.Scope)
			{
				return Storage.Personal;
			}
			return Storage.Shared;
		}
	}

	internal EffectedProperties IsDirty
	{
		get
		{
			return _isDirty;
		}
		set
		{
			_isDirty = value;
		}
	}

	internal bool InAfterDeserialize
	{
		get
		{
			return _inAfterDeserialize;
		}
		set
		{
			_inAfterDeserialize = value;
		}
	}

	internal IDictionary ConnectionAgents
	{
		get
		{
			if (_connectionAgents == null)
			{
				_connectionAgents = new HybridDictionary();
				foreach (InterfaceProperties interfaceProperty in Connector.InterfaceProperties)
				{
					string interfaceName = interfaceProperty.InterfaceName;
					if (interfaceName != null && interfaceName.Length > 0 && _connectionAgents[interfaceName] == null && (interfaceProperty.RunAtOptions == ConnectionRunAt.Server || interfaceProperty.RunAtOptions == ConnectionRunAt.ServerAndClient))
					{
						ConnectionAgent connectionAgent = CreateConnectionAgentByInterfaceName(interfaceName);
						if (connectionAgent != null)
						{
							_connectionAgents.Add(interfaceName, connectionAgent);
						}
					}
				}
			}
			return _connectionAgents;
		}
	}

	internal ConsumerConnectionPointCollection ConsumerConnectionPointsOnConnectionAgent
	{
		get
		{
			if (_consumerConnectionPointsOnConnectionAgent == null)
			{
				ArrayList arrayList = new ArrayList();
				foreach (InterfaceProperties interfaceProperty in Connector.InterfaceProperties)
				{
					string interfaceName = interfaceProperty.InterfaceName;
					if (!interfaceProperty.IsProvider)
					{
						ConnectionPoint connectionPoint = CreateAgentConnectionPoint(interfaceName);
						if (connectionPoint != null)
						{
							arrayList.Add(connectionPoint);
						}
					}
				}
				_consumerConnectionPointsOnConnectionAgent = new ConsumerConnectionPointCollection(arrayList);
			}
			return _consumerConnectionPointsOnConnectionAgent;
		}
	}

	internal ProviderConnectionPointCollection ProviderConnectionPointsOnConnectionAgent
	{
		get
		{
			if (_providerConnectionPointsOnConnectionAgent == null)
			{
				ArrayList arrayList = new ArrayList();
				foreach (InterfaceProperties interfaceProperty in Connector.InterfaceProperties)
				{
					string interfaceName = interfaceProperty.InterfaceName;
					if (interfaceProperty.IsProvider)
					{
						ConnectionPoint connectionPoint = CreateAgentConnectionPoint(interfaceName);
						if (connectionPoint != null)
						{
							arrayList.Add(connectionPoint);
						}
					}
				}
				_providerConnectionPointsOnConnectionAgent = new ProviderConnectionPointCollection(arrayList);
			}
			return _providerConnectionPointsOnConnectionAgent;
		}
	}

	internal PartChromeType EffectiveChromeType
	{
		get
		{
			_effectiveChromeType = ChromeType;
			WebPartZone webPartZone = WebPartZone;
			if (webPartZone != null)
			{
				_effectiveChromeType = webPartZone.GetEffectiveChromeType(this);
			}
			if (_effectiveChromeType == PartChromeType.Default)
			{
				_effectiveChromeType = PartChromeType.TitleAndBorder;
			}
			return _effectiveChromeType;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Obsolete("Use WebPartZone.GetEffectiveChromeType() instead.")]
	public FrameType EffectiveFrameType => ConvertToWSSFrameType(EffectiveChromeType);

	internal bool IsDesignTime => base.DesignMode;

	protected override void LoadViewState(object savedState)
	{
		PartChromeType chromeType = ChromeType;
		string description = Description;
		string title = Title;
		ContentDirection direction = Direction;
		Unit width = base.Width;
		Unit height = base.Height;
		base.LoadViewState(savedState);
		ChromeType = chromeType;
		Description = description;
		Title = title;
		Direction = direction;
		base.Width = width;
		base.Height = height;
	}

	internal void ValidateIsIncludedStateChange(bool newState)
	{
		bool flag = IgnoreLayoutLocked;
		if (!flag)
		{
			if ((WebPartManager != null && WebPartManager.CustomizationMode) || (Page != null && WebPartManager != null && WebPartManager.CustomToolPaneShowing))
			{
				if (WebPartManager.CanCustomizePages)
				{
					flag = true;
				}
			}
			else if (WebPartManager != null && WebPartManager.CanPersonalizeWebParts && SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			ThrowIfLayoutLocked();
		}
		if (!newState && !AllowClose && WebPartManager != null && !WebPartManager.CustomToolPaneShowing && !flag)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("CantRemove"));
		}
		if (_isIncluded != newState && ParentCollection != null)
		{
			_isIncluded = newState;
			ParentCollection.UpdateNotIncludedCollection(this);
		}
		else
		{
			_isIncluded = newState;
		}
	}

	internal void ValidateZoneIDStateChange(string newState)
	{
		ThrowIfLayoutLocked();
		if (_onInitFired && !AllowZoneChange && !IgnoreLayoutLocked)
		{
			throw new InvalidOperationException(WebPartPageResource.GetString("ZoneLocked"));
		}
		if (newState != null && newState.Length > 64)
		{
			newState = newState.Substring(0, 64);
		}
	}

	protected internal virtual bool RequiresWebPartClientScript()
	{
		return true;
	}

	public virtual string[] GetThemedImages()
	{
		return null;
	}

	public virtual string[] GetThemedLocalizedImages()
	{
		return null;
	}

	internal void PromoteStateIntoAspWebPart(SPWebPartManager manager, string[] links)
	{
		if (base.WebPartManager != null || manager == null || m_statePromoted)
		{
			return;
		}
		if (links != null && !_connectionsLinksFixedUp && _serializedAttachedPropertiesShared != null)
		{
			SPSerializationBinderBase binder = new SPSerializationBinder(manager);
			ArrayList arrayList = (ArrayList)Utility.DeserializeStringToObject(binder, _serializedAttachedPropertiesShared);
			int count = arrayList.Count;
			int num = 0;
			while (num < count)
			{
				string strA = (string)arrayList[num++];
				object value = arrayList[num++];
				if (string.Compare(strA, "SPConnectionsShared") == 0)
				{
					GetNextLinkHelper getNextLinkHelper = new GetNextLinkHelper(links);
					BinaryWebPartSerializerHelper.GetNextLinkMethod getNextLink = getNextLinkHelper.GetNextLink;
					value = BinaryWebPartSerializerHelper.UpdateLinks(value, getNextLink);
				}
			}
			_serializedAttachedPropertiesShared = Utility.SerializeObjectToString(binder, arrayList);
			_connectionsLinksFixedUp = true;
			_attachedProperties = null;
		}
		manager.SetZoneID(this, Utility.GetMemberString(_zoneID), validate: false);
		manager.SetZoneIndex(this, (_partOrder >= 0) ? _partOrder : 0);
		manager.SetIsClosed(this, !_isIncluded, validate: false);
		_webPartManager = manager;
		m_statePromoted = true;
	}

	internal IDictionary GetAttachedProperties()
	{
		if (_attachedProperties == null)
		{
			int num = 0;
			int num2 = 0;
			ArrayList arrayList = null;
			ArrayList arrayList2 = null;
			if (_serializedAttachedPropertiesShared != null || _serializedAttachedPropertiesUser != null)
			{
				if (WebPartManager != null)
				{
					SPSerializationBinderBase binder = new SPSerializationBinder(WebPartManager);
					if (_serializedAttachedPropertiesShared != null)
					{
						arrayList = (ArrayList)Utility.DeserializeStringToObject(binder, _serializedAttachedPropertiesShared);
						num = arrayList.Count;
					}
					if (_serializedAttachedPropertiesUser != null)
					{
						arrayList2 = (ArrayList)Utility.DeserializeStringToObject(binder, _serializedAttachedPropertiesUser);
						num2 = arrayList2.Count;
					}
				}
				else
				{
					ULS.SendTraceTag(3981539u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "WebPartManager is NULL when initializing GetAttachedProperties");
				}
			}
			if (num + num2 >= 1)
			{
				_attachedProperties = new HybridDictionary((num + num2) / 2);
				int num3 = 0;
				while (num3 < num)
				{
					string key = (string)arrayList[num3++];
					object value = arrayList[num3++];
					SPAttachedProperty value2 = new SPAttachedProperty(value, isPersonalizable: true, PersonalizationScope.Shared);
					_attachedProperties[key] = value2;
				}
				arrayList = null;
				num3 = 0;
				while (num3 < num2)
				{
					string key2 = (string)arrayList2[num3++];
					object value3 = arrayList2[num3++];
					SPAttachedProperty value4 = new SPAttachedProperty(value3, isPersonalizable: true, PersonalizationScope.User);
					_attachedProperties[key2] = value4;
				}
				arrayList2 = null;
			}
		}
		return _attachedProperties;
	}

	internal IDictionary CreateAttachedPropertyDictionary()
	{
		_attachedProperties = new HybridDictionary();
		return _attachedProperties;
	}

	internal void DeleteAttachedPropertyDictionary()
	{
		_attachedProperties = null;
	}

	internal void DemoteAttachedProperties(SPSerializationBinderBase binder, PersonalizationScope scope, ref ArrayList links)
	{
		if (_attachedProperties == null)
		{
			return;
		}
		bool flag = Web != null && Web.IsMultilingual;
		ArrayList arrayList = null;
		ArrayList arrayList2 = null;
		foreach (DictionaryEntry attachedProperty in _attachedProperties)
		{
			SPAttachedProperty sPAttachedProperty = (SPAttachedProperty)attachedProperty.Value;
			if (sPAttachedProperty == null)
			{
				continue;
			}
			if (sPAttachedProperty.IsPersonalizable)
			{
				if (sPAttachedProperty.Scope == PersonalizationScope.User)
				{
					if (arrayList2 == null)
					{
						arrayList2 = new ArrayList(20);
					}
					arrayList2.Add((string)attachedProperty.Key);
					arrayList2.Add(sPAttachedProperty.Value);
					continue;
				}
				if (arrayList == null)
				{
					arrayList = new ArrayList(20);
				}
				string text = (string)attachedProperty.Key;
				if (PersonalizationScope.Shared == scope && string.Compare(text, "SPConnectionsShared", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					sPAttachedProperty.Value = BinaryWebPartSerializerHelper.ExtractLinks(text, sPAttachedProperty.Value, fixup: true, convertServerLinksToRelative: false, WebPartManager, ref links);
				}
				arrayList.Add(text);
				arrayList.Add(sPAttachedProperty.Value);
				continue;
			}
			string text2 = (string)attachedProperty.Key;
			if (scope != PersonalizationScope.Shared || !text2.EndsWith("Resource", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			Type type = GetType();
			text2 = text2.Remove(text2.Length - 8);
			MemberInfo[] member = type.GetMember(text2);
			if (member.Length == 0)
			{
				continue;
			}
			PropertyInfo propertyInfo = (PropertyInfo)member[0];
			object value = propertyInfo.GetValue(this, null);
			SPUserResource sPUserResource = (flag ? Web.UserResources["_WP{" + StorageKey.ToString() + "}" + text2] : null);
			string strA = ((sPUserResource != null) ? sPUserResource.Value : SPUtility.GetLocalizedString((sPAttachedProperty.Value is XmlNode) ? ((XmlNode)sPAttachedProperty.Value).InnerText : (sPAttachedProperty.Value as string), null, (uint)CultureInfo.CurrentUICulture.LCID));
			string text3 = ((!(value is XmlNode xmlNode)) ? (value as string) : xmlNode.InnerText);
			bool flag2 = true;
			if (string.Compare(strA, text3, ignoreCase: false, CultureInfo.CurrentUICulture) != 0)
			{
				if (flag)
				{
					if (sPUserResource == null)
					{
						sPUserResource = new SPUserResource("_WP{" + StorageKey.ToString() + "}" + text2, text3, SPResourceType.MultiLine, Web, null, CultureInfo.CurrentUICulture);
						Web.UserResources.Add(sPUserResource);
					}
					else
					{
						sPUserResource.Value = text3;
						sPUserResource.UpdateInternal();
					}
					if (Web.Language == CultureInfo.CurrentUICulture.LCID)
					{
						flag2 = false;
						sPAttachedProperty.Value = value;
					}
				}
				else
				{
					flag2 = false;
				}
			}
			if (flag2)
			{
				propertyInfo.SetValue(this, sPAttachedProperty.Value, null);
			}
		}
		_serializedAttachedPropertiesUser = Utility.SerializeObjectToString(binder, arrayList2);
		_serializedAttachedPropertiesShared = Utility.SerializeObjectToString(binder, arrayList);
	}

	internal void LocalizePersonalizedProperties()
	{
		Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties = SPWebPartReflectionHelper.GetPersonalizableProperties(GetType());
		foreach (KeyValuePair<string, SPPersonalizablePropertyEntry> item in personalizableProperties)
		{
			SPPersonalizablePropertyEntry value = item.Value;
			object value2 = value.GetValue(this);
			string text = null;
			XmlNode xmlNode = value2 as XmlNode;
			text = ((xmlNode == null) ? (value2 as string) : xmlNode.InnerText);
			bool flag = value.GetMultilingualAttribute() != null && Web.IsMultilingual;
			if (!flag && (string.IsNullOrEmpty(text) || !text.Contains("$Resources")))
			{
				continue;
			}
			if (flag)
			{
				SPUserResource sPUserResource = null;
				if (Web != null)
				{
					sPUserResource = Web.UserResources["_WP{" + StorageKey.ToString() + "}" + value.Name];
				}
				text = ((sPUserResource != null) ? sPUserResource.Value : SPUtility.GetLocalizedString(text, null, (uint)CultureInfo.CurrentUICulture.LCID));
			}
			else
			{
				text = SPUtility.GetLocalizedString(text, null, Web.Language);
			}
			if (xmlNode != null)
			{
				xmlNode.InnerText = text;
				value2 = xmlNode;
			}
			else
			{
				value2 = text;
			}
			value.SetValue(this, value2);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	private void SetSavePropertiesInternal(bool dirty)
	{
		if (dirty && !InAfterDeserialize)
		{
			ThrowIfSaveWouldFail();
		}
		if (dirty && Utility.IsHttpGetRequest())
		{
			SetSavePropertiesOnGet(dirty);
		}
		else
		{
			_saveProperties = dirty;
		}
	}

	[SharePointPermission(SecurityAction.Demand, UnsafeSaveOnGet = true)]
	private void SetSavePropertiesOnGet(bool value)
	{
		_saveProperties = value;
	}

	[SharePointPermission(SecurityAction.Demand, UnsafeSaveOnGet = true)]
	private void SetSaveSomePropertiesOnGet(bool value)
	{
		_saveSomeProperties = value;
	}

	protected WebPart()
	{
		base.Load += OnWebPartMenuCreate;
		base.ExportMode = WebPartExportMode.All;
		base.HelpMode = WebPartHelpMode.Modeless;
	}

	public override void Dispose()
	{
		base.Dispose();
	}

	internal void CleanupDuplicateProperties(TypeCacheEntry tce)
	{
		int count = UnknownXmlElements.Count;
		while (0 < count--)
		{
			XmlElement xmlElement = UnknownXmlElements[count];
			if (tce.DwpNamespaces[xmlElement.LocalName.ToLower(CultureInfo.InvariantCulture)] is TypeCacheEntry.PropertyMapping propertyMapping && string.Compare(xmlElement.NamespaceURI, propertyMapping.Namespace, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				UnknownXmlElements.RemoveAt(count);
			}
		}
	}

	internal static WebPart ParseXml(XmlReader reader, Type type, string[] links, SPWeb spWeb)
	{
		if (!type.IsSubclassOf(typeof(WebPart)))
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("NotAWebPart", type.FullName, typeof(WebPart).FullName));
		}
		try
		{
			TypeCacheEntry typeCacheEntry = spWeb.TypeCache[type, spWeb?.IsAppWeb ?? false, false];
			XmlSerializer xmlSerializer = typeCacheEntry.XmlSerializer;
			WebPart webPart = (WebPart)xmlSerializer.Deserialize(reader);
			if (webPart != null)
			{
				SPWebPartManager webPartManager = spWeb.WebPartManager;
				DoPostDeserializationTasks(webPart, webPartManager, links, typeCacheEntry);
			}
			return webPart;
		}
		catch (WebPartPageUserException)
		{
			throw;
		}
		catch (SPException ex2)
		{
			throw new WebPartPageUserException(ex2.Message, ex2);
		}
		catch (Exception ex3)
		{
			Exception ex4 = ex3;
			while (ex4.InnerException != null)
			{
				ex4 = ex4.InnerException;
				if (ex4 is WebPartPageUserException || ex4 is SecurityException || ex4 is PolicyException)
				{
					throw;
				}
			}
			throw new WebPartPageUserException(WebPartPageResource.GetString("CannotDeserialize"), ex3);
		}
	}

	internal static void DoPostDeserializationTasks(WebPart webPart, SPWebPartManager manager, string[] links, TypeCacheEntry tce)
	{
		if (manager != null)
		{
			manager.RegisterWebPart(webPart, allowDuplicateControlId: true);
			webPart.PromoteStateIntoAspWebPart(manager, links);
		}
		if (webPart is ITrackingPersonalizable trackingPersonalizable)
		{
			trackingPersonalizable.BeginLoad();
		}
		if (tce != null)
		{
			webPart.CleanupDuplicateProperties(tce);
		}
		try
		{
			webPart.InAfterDeserialize = true;
			webPart.AfterDeserialize();
			webPart.InAfterDeserialize = false;
			if (webPart.SaveProperties)
			{
				webPart.IsDirty = EffectedProperties.All;
				webPart.SaveProperties = false;
			}
		}
		catch
		{
			webPart.InAfterDeserialize = false;
		}
	}

	internal static WebPart Parse(string s, Type type, string[] links, SPWeb spWeb)
	{
		WebPart webPart = null;
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		return ParseXml(xmlTextReader, type, null, spWeb);
	}

	internal static WebPart ParseCompressed(SPWebPartManager manager, XmlNamespaceManager xmlnsManager, byte[] personal, byte[] global, string[] links, Type type, SPWeb spWeb)
	{
		WebPart webPart = null;
		if (personal == null && global == null)
		{
			webPart = ((type == typeof(ListViewWebPart)) ? new ListViewWebPart() : ((!(type == typeof(ListFormWebPart))) ? ((WebPart)Activator.CreateInstance(type, BindingFlags.Default, null, null, CultureInfo.CurrentUICulture)) : new ListFormWebPart()));
		}
		else
		{
			XmlReader reader = new CompressedXmlReader(xmlnsManager, personal, global);
			webPart = ParseXml(reader, type, links, spWeb);
		}
		webPart.PromoteStateIntoAspWebPart(manager, links);
		return webPart;
	}

	private void SerializeXml(XmlWriter writer, XmlSerializer xmls, bool shouldSerializeAll)
	{
		_serializeAll = shouldSerializeAll;
		xmls.Serialize(writer, this);
	}

	private byte[] WriteXmlAsBytes(XmlSerializer xmls)
	{
		byte[] array = null;
		MemoryStream memoryStream = new MemoryStream();
		CompressedXmlWriter compressedXmlWriter = new CompressedXmlWriter(memoryStream);
		SerializeXml(compressedXmlWriter, xmls, shouldSerializeAll: false);
		if (!compressedXmlWriter.IsEmpty)
		{
			array = memoryStream.ToArray();
		}
		if (array != null && Utility.ConfigSettings.PropertySizeLimit >= 0 && array.Length > Utility.ConfigSettings.PropertySizeLimit)
		{
			throw new PropertySizeLimitException(WebPartPageResource.GetString("PropertySizeLimit"));
		}
		return array;
	}

	internal byte[] WriteXmlGlobal(bool disableSafeControlsCheck)
	{
		XmlSerializer xmlSerializerGlobal = Web.TypeCache[GetType(), Web.IsAppWeb, disableSafeControlsCheck].XmlSerializerGlobal;
		return WriteXmlAsBytes(xmlSerializerGlobal);
	}

	internal byte[] WriteXmlPersonal(bool disableSafeControlsCheck)
	{
		XmlSerializer xmlSerializerPersonal = Web.TypeCache[GetType(), Web.IsAppWeb, disableSafeControlsCheck].XmlSerializerPersonal;
		return WriteXmlAsBytes(xmlSerializerPersonal);
	}

	internal string WriteXml()
	{
		return WriteXml(shouldExcludeSpecialProperties: false);
	}

	internal string WriteXml(bool shouldExcludeSpecialProperties)
	{
		string text = null;
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		SerializeWebPartXml(shouldExcludeSpecialProperties, stringWriter);
		return stringWriter.ToString();
	}

	internal string WriteXmlAsUtf8(bool shouldExcludeSpecialProperties)
	{
		char[] value = null;
		using (MemoryStream stream = new MemoryStream())
		{
			using StreamWriter streamWriter = new StreamWriter(stream);
			SerializeWebPartXml(shouldExcludeSpecialProperties, streamWriter);
			UTF8Encoding uTF8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
			value = uTF8Encoding.GetChars((streamWriter.BaseStream as MemoryStream).ToArray());
		}
		return new string(value);
	}

	private void SerializeWebPartXml(bool shouldExcludeSpecialProperties, TextWriter writer)
	{
		XmlTextWriter xmlTextWriter = new XmlTextWriter(writer);
		xmlTextWriter.Formatting = Formatting.Indented;
		bool flag = Web != null && Web.WebPartManager != null && Web.WebPartManager.PersonalizationMode;
		XmlSerializer xmls = ((shouldExcludeSpecialProperties && flag && !ExportControlledProperties) ? Web.TypeCache[GetType(), Web.IsAppWeb, false].XmlNoSpecialSerializer : Web.TypeCache[GetType(), Web.IsAppWeb, false].XmlSerializer);
		SerializeXml(xmlTextWriter, xmls, shouldSerializeAll: true);
	}

	internal static string GetClassResourceSubDir(AssemblyName assemblyName, bool globalAssembly, bool localPath)
	{
		string text = assemblyName.Name;
		if (globalAssembly)
		{
			string text2 = assemblyName.Version.ToString();
			string name = assemblyName.CultureInfo.Name;
			string text3 = null;
			string format = "{0:x2}";
			byte[] publicKeyToken = assemblyName.GetPublicKeyToken();
			for (int i = 0; i < publicKeyToken.Length; i++)
			{
				text3 += string.Format(format, publicKeyToken[i]);
			}
			if (text2 == null || text3 == null)
			{
				return null;
			}
			string text4 = text;
			text = text4 + (localPath ? "\\" : "/") + text2 + "_" + name + "_" + text3;
		}
		return text;
	}

	public virtual void AfterDeserialize()
	{
	}

	public virtual bool ShouldSerializeTitle()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.Title != Title;
		}
		return true;
	}

	public virtual bool ShouldSerializeFrameType()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.FrameType != FrameType;
		}
		return true;
	}

	public virtual bool ShouldSerializeDescription()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.Description != Description;
		}
		return true;
	}

	public virtual bool ShouldSerializeIsIncluded()
	{
		return SerializeAll;
	}

	public virtual bool ShouldSerializeZoneID()
	{
		return SerializeAll;
	}

	public virtual bool ShouldSerializePartOrder()
	{
		return SerializeAll;
	}

	public virtual bool ShouldSerializeFrameState()
	{
		return SerializeAll;
	}

	public virtual bool ShouldSerializeHeight()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.Height != Height;
		}
		return true;
	}

	public virtual bool ShouldSerializeWidth()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.Width != Width;
		}
		return true;
	}

	public virtual bool ShouldSerializeAllowRemove()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.AllowClose != AllowClose;
		}
		return true;
	}

	public virtual bool ShouldSerializeAllowZoneChange()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.AllowZoneChange != AllowZoneChange;
		}
		return true;
	}

	public virtual bool ShouldSerializeAllowMinimize()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.AllowMinimize != AllowMinimize;
		}
		return true;
	}

	public virtual bool ShouldSerializeAllowConnect()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.AllowConnect != AllowConnect;
		}
		return true;
	}

	public virtual bool ShouldSerializeAllowEdit()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.AllowEdit != AllowEdit;
		}
		return true;
	}

	public virtual bool ShouldSerializeAllowHide()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.AllowHide != AllowHide;
		}
		return true;
	}

	public virtual bool ShouldSerializeIsVisible()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.IsVisible != IsVisible;
		}
		return true;
	}

	public virtual bool ShouldSerializeDetailLink()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.DetailLink != DetailLink;
		}
		return true;
	}

	public virtual bool ShouldSerializeHelpLink()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.HelpLink != HelpLink;
		}
		return true;
	}

	public virtual bool ShouldSerializeHelpMode()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.HelpMode != HelpMode;
		}
		return true;
	}

	public virtual bool ShouldSerializeDir()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.Dir != Dir;
		}
		return true;
	}

	public virtual bool ShouldSerializePartImageSmall()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.PartImageSmall != PartImageSmall;
		}
		return true;
	}

	public virtual bool ShouldSerializeMissingAssembly()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.MissingAssembly != MissingAssembly;
		}
		return true;
	}

	public virtual bool ShouldSerializePartImageLarge()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.PartImageLarge != PartImageLarge;
		}
		return true;
	}

	public virtual bool ShouldSerializeIsIncludedFilter()
	{
		if (!SerializeAll)
		{
			return WebPartDefault.IsIncludedFilter != IsIncludedFilter;
		}
		return true;
	}

	public virtual bool ShouldSerializeExportControlledProperties()
	{
		if (SerializeAll || WebPartDefault.ExportControlledProperties != ExportControlledProperties)
		{
			return !IsExporting;
		}
		return false;
	}

	public virtual bool ShouldSerializeConnectionID()
	{
		if (SerializeAll || ConnectionID != Guid.Empty)
		{
			return !IsExporting;
		}
		return false;
	}

	public bool ShouldSerializeConnections()
	{
		if (_connections != null && _connections.Length > 0)
		{
			return !IsExporting;
		}
		return false;
	}

	public virtual bool ShouldSerializeID()
	{
		if (SerializeAll || (_webPartManager != null && _webPartManager.HasSPWebPartConnection(this)) || (!string.IsNullOrEmpty(ID) && ID != _storageKeyAsId))
		{
			return !IsExporting;
		}
		return false;
	}

	internal Uri GetFullURLPath(string url)
	{
		if (url == null || url.Length == 0)
		{
			return null;
		}
		try
		{
			Uri contextUri = SPAlternateUrl.ContextUri;
			if (contextUri == null)
			{
				contextUri = SPAlternateUrl.GetContextUri(Context);
			}
			return new Uri(SPUtility.AlternateServerUrlFromHttpRequestUrl(contextUri), url);
		}
		catch
		{
		}
		return null;
	}

	internal bool TryToGetFileFromDatabase(Uri fullUrl, out string output)
	{
		output = null;
		bool result = false;
		if (null != fullUrl)
		{
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					output = Web.GetFileAsString(fullUrl.AbsoluteUri);
					result = true;
				}
				catch (UnauthorizedAccessException)
				{
					output = SPResource.GetString("RequestAccessMessage1");
					result = true;
				}
				catch
				{
					output = null;
					result = false;
				}
			}
		}
		return result;
	}

	internal bool TryToGetFileAndTimeLevelFromDatabase(Uri fullUrl, out string output, out DateTime modifiedTime, out byte level)
	{
		output = null;
		modifiedTime = default(DateTime);
		level = 0;
		if (null != fullUrl)
		{
			try
			{
				Web.GetFileAndModifiedDateLevelAsString(fullUrl.AbsoluteUri, out output, out modifiedTime, out level);
				return true;
			}
			catch
			{
				output = null;
			}
		}
		return false;
	}

	internal void SetEffectiveChromeType(PartChromeType ct)
	{
		_effectiveChromeType = ct;
	}

	private void ThrowIfLayoutLocked()
	{
		if (!_ignoreLayoutLocked && !SPWebPartManager.GetAllowLayoutChange(this))
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("LayoutLocked"));
		}
	}

	protected override void OnInit(EventArgs e)
	{
		if (_onInitFired)
		{
			return;
		}
		_onInitFired = true;
		SPWebPartManager webPartManager = WebPartManager;
		if (string.IsNullOrEmpty(_wpq))
		{
			if (webPartManager != null)
			{
				webPartManager.Register(this);
				_wpq = ComputeWebPartQualifier(webPartManager);
			}
			else
			{
				_wpq = ClientID;
			}
		}
		InitializeCacheType(webPartManager);
		if (SPContext.Current != null && SPContext.Current.ShowRibbon(Page))
		{
			SetWebPartPageComponent();
		}
		base.OnInit(e);
	}

	internal static string ComputeWebPartQualifier(SPWebPartManager manager)
	{
		return WebPartQualifier + Utility.IntToString(manager.NextWebPartId);
	}

	protected void SetWebPartPageComponent()
	{
		PageComponent = CreateWebPartPageComponent();
	}

	internal virtual SPWebPartPageComponent CreateWebPartPageComponent()
	{
		return new SPWebPartPageComponent(SPRibbon.GetWebPartPageComponentId(this), this);
	}

	protected override void OnDataBinding(EventArgs e)
	{
		if (!_onDataBindingFired)
		{
			_onDataBindingFired = true;
			base.OnDataBinding(e);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (!_onPreRenderFired)
		{
			if (!string.IsNullOrEmpty(CssStyleSheet))
			{
				CssRegistration.Register(this, CssStyleSheet);
			}
			if (Web.UIVersion == 4)
			{
				ImageLink.AddImageToPage(Utility.MakeLayoutsRootServerRelative("images/wpmenuarrow.png"));
			}
			else
			{
				ImageLink.AddImageToPage(Utility.MakeLayoutsRootServerRelative("images/spcommon.png"));
			}
			_onPreRenderFired = true;
			base.OnPreRender(e);
		}
	}

	protected override void OnUnload(EventArgs e)
	{
		if (_onUnloadFired)
		{
			return;
		}
		_onUnloadFired = true;
		base.OnUnload(e);
		SPWebPartManager webPartManager = WebPartManager;
		if ((SaveProperties || SaveSomeProperties) && webPartManager != null && webPartManager.IsWebPartOnPage(this))
		{
			SPLayoutProperties layoutProperties = new SPLayoutProperties(webPartManager, this);
			if (SaveProperties)
			{
				SavePropertiesInternal(layoutProperties);
			}
			else if (SaveSomeProperties)
			{
				SaveSomeChanges(layoutProperties);
			}
		}
		if (webPartManager != null && _partCache != null && _cacheType == CacheType.Database && StorageKey != Guid.Empty)
		{
			DatabasePartCache databasePartCache = (DatabasePartCache)_partCache;
			if (databasePartCache.needToSaveAll)
			{
				webPartManager.CacheWriteInternal(StorageKey, databasePartCache.GetCacheBlob(allUsers: true), Storage.Shared);
			}
			if (databasePartCache.needToSaveUser)
			{
				webPartManager.CacheWriteInternal(StorageKey, databasePartCache.GetCacheBlob(allUsers: false), Storage.Personal);
			}
		}
	}

	private void OnWebPartMenuCreate(object sender, EventArgs s)
	{
		if (RenderMode != RenderMode.Preview && WebPartManager != null)
		{
			CreateWebPartMenu();
		}
	}

	private void OnWebPartPreRenderComplete(object sender, EventArgs args)
	{
		WaitForWebPartLoad();
	}

	private void InheritProperties(WebPart webPartFrom, HashSet propertyNames)
	{
		Type type = GetType();
		if (type != webPartFrom.GetType())
		{
			throw new ArgumentException(WebPartPageResource.GetString("WebPartFormNotSameTypeAsThisError"));
		}
		PropertyInfo[] properties = type.GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyNames.Contains(propertyInfo.Name))
			{
				if (propertyInfo.CanWrite)
				{
					propertyInfo.SetValue(this, propertyInfo.GetValue(webPartFrom, BindingFlags.Default, null, null, CultureInfo.CurrentUICulture), BindingFlags.Default, null, null, CultureInfo.CurrentUICulture);
				}
				else if (string.Compare(propertyInfo.Name, "UnknownXmlElements", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					UnknownXmlElementCollection unknownXmlElements = (UnknownXmlElementCollection)propertyInfo.GetValue(webPartFrom, BindingFlags.Default, null, null, CultureInfo.CurrentUICulture);
					_unknownXmlElements = unknownXmlElements;
				}
			}
		}
	}

	protected override void AddParsedSubObject(object obj)
	{
		if (obj is LiteralControl literalControl && !_hasParsedLiteralControlDWP)
		{
			string text = literalControl.Text;
			if (text.Trim().Length > 0)
			{
				SPWeb spWeb;
				try
				{
					spWeb = Utility.CurrentWeb();
				}
				catch (InvalidOperationException)
				{
					throw;
				}
				catch (Exception)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartChild"));
				}
				try
				{
					Type type = GetType();
					EmbeddedXmlReader embeddedXmlReader = new EmbeddedXmlReader(new StringReader(text), type, spWeb);
					WebPart webPart = ParseXml(embeddedXmlReader, type, null, spWeb);
					if (webPart.UnknownXmlElements.Count > 0)
					{
						foreach (XmlElement unknownXmlElement in webPart.UnknownXmlElements)
						{
							if (unknownXmlElement.NamespaceURI == "http://schemas.microsoft.com/WebPart/v2" && (string.Compare(unknownXmlElement.Name, "Assembly", ignoreCase: true, CultureInfo.InvariantCulture) == 0 || string.Compare(unknownXmlElement.Name, "TypeName", ignoreCase: true, CultureInfo.InvariantCulture) == 0))
							{
								throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
							}
						}
					}
					InheritProperties(webPart, embeddedXmlReader.PropertyNames);
					_hasParsedLiteralControlDWP = true;
					return;
				}
				catch (WebPartPageUserException)
				{
					if (SPContext.Current != null && !SPContext.Current.IsDesignTime)
					{
						throw;
					}
				}
				catch (Exception)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartChild"));
				}
			}
		}
		base.AddParsedSubObject(obj);
	}

	public virtual void CreateWebPartMenu()
	{
	}

	public string GetDesignTimeHeader()
	{
		EnsureDesignTimeRender(this, WebPartZone, WebPartManager, Web, out var designTimeHeaderHtml, out var _);
		return designTimeHeaderHtml;
	}

	public string GetDesignTimeFooter()
	{
		EnsureDesignTimeRender(this, WebPartZone, WebPartManager, Web, out var _, out var designTimeFooterHtml);
		return designTimeFooterHtml;
	}

	internal static string GetFullDesignTimeHtml(WebPart webPart)
	{
		IDesignTimeHtmlProvider designTimeHtmlProvider = webPart as IDesignTimeHtmlProvider;
		string text = null;
		webPart._inDesign = true;
		webPart._noHeaderFooter = true;
		object value = HttpContext.Current.Items["designRender"];
		HttpContext.Current.Items["designRender"] = true;
		if (designTimeHtmlProvider != null)
		{
			text = designTimeHtmlProvider.GetDesignTimeHtml();
		}
		string designTimeHeaderHtml = null;
		string designTimeFooterHtml = null;
		EnsureDesignTimeRender(webPart, webPart.WebPartZone, webPart.WebPartManager, webPart.Web, out designTimeHeaderHtml, out designTimeFooterHtml);
		text = designTimeHeaderHtml + "<div id=\"WebPartContent\"" + ((text == null) ? " PreviewAvailable=\"false\">" : ">") + text + "</div>" + designTimeFooterHtml;
		webPart._inDesign = false;
		webPart._noHeaderFooter = false;
		HttpContext.Current.Items["designRender"] = value;
		return text;
	}

	internal static void EnsureDesignTimeRender(WebPart webPart, WebPartZone zone, WebPartManager webPartManager, SPWeb web, out string designTimeHeaderHtml, out string designTimeFooterHtml)
	{
		SPChrome.SPChromeHelper sPChromeHelper = new SPChrome.SPChromeHelper(zone, webPartManager, web, designTimeHtml: true);
		sPChromeHelper.SetupForRender(webPart);
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		sPChromeHelper.RenderHeader(writer);
		designTimeHeaderHtml = stringWriter.ToString();
		stringWriter.GetStringBuilder().Length = 0;
		sPChromeHelper.RenderFooter(writer);
		designTimeFooterHtml = stringWriter.ToString();
	}

	protected virtual void RenderWebPart(HtmlTextWriter output)
	{
		base.Render(output);
	}

	internal static void DeleteMenuOptionClick(System.Web.UI.WebControls.WebParts.WebPart part, object sender, EventArgs eventArgs)
	{
		SPWebPartManager sPWebPartManager = System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(part.Page) as SPWebPartManager;
		ToolPane toolPane = sPWebPartManager?.toolPane;
		if (toolPane != null && toolPane.SelectedAspWebPart == part)
		{
			toolPane.CloseToolPane();
		}
		if (part is WebPart)
		{
			sPWebPartManager?.SPWebParts.Delete(((WebPart)part).StorageKey);
			((WebPart)part)._isIncluded = false;
		}
		else
		{
			sPWebPartManager.DeleteWebPartInternal(part);
		}
	}

	internal static void MenuOptionClick(Menu menu, System.Web.UI.WebControls.WebParts.WebPart part, string menuOptionID)
	{
		menu.MenuItems.ItemFromID(menuOptionID)?.Click(part, null);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		SPChrome.SPChromeHelper sPChromeHelper = null;
		if (WebPartZone == null && !SuppressWebPartChrome)
		{
			sPChromeHelper = new SPChrome.SPChromeHelper(null, System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(Page), Web, _inDesign);
			sPChromeHelper.SetupForRender(this);
			sPChromeHelper.RenderHeader(writer);
		}
		RenderWebPartInternal(writer);
		if (WebPartZone == null && !SuppressWebPartChrome)
		{
			sPChromeHelper.RenderFooter(writer);
		}
	}

	private void RenderWebPartInternal(HtmlTextWriter writer)
	{
		if (ConnectionFailed && _webPartManager.GetInterfaceGroups(this) != null)
		{
			RenderConnectionFailedMessage(writer);
		}
		else if (_stale)
		{
			RenderWorkItemTimeout(writer);
		}
		else
		{
			RenderWebPart(writer);
		}
	}

	protected internal string ReplaceTokens(string input)
	{
		string result = string.Empty;
		if (WebPartManager != null)
		{
			result = SPWebPartManager.ReplaceTokens(WebPartManager.GetHttpContext(), WebPartManager.Web, this, input);
		}
		else if (input != null)
		{
			result = input;
		}
		return result;
	}

	internal string RenderWebPartForDesign()
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		bool inDesign = _inDesign;
		_inDesign = true;
		SPChrome.SPChromeHelper sPChromeHelper = null;
		if (!_noHeaderFooter && WebPartZone == null)
		{
			sPChromeHelper = new SPChrome.SPChromeHelper(null, null, Web, _inDesign);
			sPChromeHelper.SetupForRender(this);
			sPChromeHelper.RenderHeader(htmlTextWriter);
		}
		RenderWebPart(htmlTextWriter);
		if (!_noHeaderFooter && WebPartZone == null)
		{
			sPChromeHelper.RenderFooter(htmlTextWriter);
		}
		_inDesign = inDesign;
		return stringWriter.ToString();
	}

	internal string GetFullDesignTimeHtml()
	{
		return GetFullDesignTimeHtml(this);
	}

	public virtual string LoadResource(string id)
	{
		return string.Empty;
	}

	public virtual ToolPart[] GetToolParts()
	{
		return GetBaseToolParts();
	}

	internal static ToolPart[] GetBaseToolParts()
	{
		WebPartToolPart webPartToolPart = new WebPartToolPart();
		CustomPropertyToolPart customPropertyToolPart = new CustomPropertyToolPart();
		ToolPart[] array = new ToolPart[2];
		webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
		array[0] = webPartToolPart;
		array[1] = customPropertyToolPart;
		return array;
	}

	internal void SavePropertiesInternal(SPLayoutProperties layoutProperties)
	{
		if (layoutProperties == null)
		{
			throw new ArgumentNullException();
		}
		if (!layoutProperties.WebPartManager.CustomToolPaneShowing && !(this is ErrorWebPart))
		{
			if (Page != null && layoutProperties.WebPartManager.GetPermissions(this) == Permissions.None)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("CantPersonalizeWebPart", EffectiveTitle));
			}
			if (Connections != null && Connections.Length > 0 && layoutProperties.WebPartManager.SPWebParts.Count > 0)
			{
				ConnectionFixUp();
			}
			SavePropertiesToStore(layoutProperties);
		}
	}

	private static void TruncateStringProperty(ref string property, int length)
	{
		if (property != null && property.Length > length)
		{
			property = property.Substring(0, length);
		}
	}

	internal void RegisterSaveWebPartCallback(SaveWebPartCallback callBack)
	{
		_saveWebPartCallback = callBack;
	}

	private void SavePropertiesToStore(SPLayoutProperties layoutProperties)
	{
		if (layoutProperties == null)
		{
			throw new ArgumentNullException();
		}
		if (_saveWebPartCallback == null)
		{
			_saveWebPartCallback = layoutProperties.WebPartManager.SaveWebPartCallback;
		}
		_saveWebPartCallback(layoutProperties, skipRightsCheck: false, skipSafeAgainstScriptCheck: false);
		SaveProperties = false;
		SaveSomeProperties = false;
		PartCacheOnPropertiesPersisted();
	}

	internal void SaveIsIncludedToStore(SPLayoutProperties layoutProperties)
	{
		bool isIncluded = IsIncluded;
		string zoneID = ZoneID;
		try
		{
			layoutProperties.WebPartManager.SaveSomeChanges(layoutProperties);
		}
		catch (Exception)
		{
			_isIncluded = isIncluded;
			_zoneID = zoneID;
			throw;
		}
		SaveSomeProperties = false;
	}

	internal void SaveSomeChanges(SPLayoutProperties layoutProperties)
	{
		layoutProperties.WebPartManager.SaveSomeChanges(layoutProperties);
		SaveSomeProperties = false;
	}

	private string GetStringPropertyValue(string propertyName)
	{
		Type type = GetType();
		MemberInfo[] member = type.GetMember(propertyName);
		if (member.Length == 0)
		{
			return null;
		}
		PropertyInfo propertyInfo = (PropertyInfo)member[0];
		object value = propertyInfo.GetValue(this, BindingFlags.Default, null, null, CultureInfo.CurrentUICulture);
		string text = ((!(propertyInfo.PropertyType == typeof(XmlNode)) && !propertyInfo.PropertyType.IsSubclassOf(typeof(XmlNode))) ? value.ToString() : ((XmlNode)value).InnerText);
		if (text != null && text.Length == 0)
		{
			text = null;
		}
		return text;
	}

	private bool ShouldSerializeProperty(string propertyName)
	{
		Type type = GetType();
		MemberInfo[] member = type.GetMember("ShouldSerialize" + propertyName);
		if (member.Length == 0)
		{
			return false;
		}
		MethodInfo methodInfo = (MethodInfo)member[0];
		return (bool)methodInfo.Invoke(this, BindingFlags.Default, null, null, CultureInfo.CurrentUICulture);
	}

	private void PartCacheEnsure()
	{
		if (_partCache != null)
		{
			return;
		}
		using (SPInitializeOnceLock.AcquireWriterLock())
		{
			if (_partCache == null)
			{
				if (_cacheType == CacheType.Database)
				{
					_partCache = new DatabasePartCache(this);
				}
				else
				{
					_partCache = new MemoryPartCache(this);
				}
			}
		}
	}

	private Storage CalculateStorage(Storage storage)
	{
		if (storage == Storage.None)
		{
			storage = ((EffectiveStorage != Storage.None) ? ((WebPartType.Shared != SPWebPartManager.GetSPWebPartType(this)) ? Storage.Personal : Storage.Shared) : Storage.Shared);
		}
		return storage;
	}

	protected void PartCacheWrite(Storage storage, string key, object value, TimeSpan timeout)
	{
		if (_cacheType != CacheType.None)
		{
			storage = CalculateStorage(storage);
			PartCacheEnsure();
			_partCache.Add(key, value, timeout, storage == Storage.Shared);
		}
	}

	protected object PartCacheRead(Storage storage, string key)
	{
		if (_cacheType == CacheType.None)
		{
			return null;
		}
		storage = CalculateStorage(storage);
		PartCacheEnsure();
		return _partCache.Get(key, storage == Storage.Shared);
	}

	protected void PartCacheInvalidate(Storage storage, string key)
	{
		if (_cacheType != CacheType.None)
		{
			storage = CalculateStorage(storage);
			PartCacheEnsure();
			_partCache.Invalidate(key, storage == Storage.Shared);
		}
	}

	protected internal void PartCacheInvalidate(Storage storage)
	{
		if (_cacheType != CacheType.None)
		{
			storage = CalculateStorage(storage);
			PartCacheEnsure();
			_partCache.InvalidateAll(storage == Storage.Shared);
		}
	}

	public void PartCacheInvalidate()
	{
		if (_cacheType != CacheType.None)
		{
			PartCacheEnsure();
			_partCache.InvalidateAll(allUsers: true);
			_partCache.InvalidateAll(allUsers: false);
		}
	}

	internal void InitializeCacheType(SPWebPartManager manager)
	{
		if (!_cacheTypeInitialized)
		{
			_cacheTypeInitialized = true;
			if (manager != null)
			{
				_cacheFileHash = manager.RequestedFileHash;
				_fileLevel = manager.FileLevel;
				_docId = manager.DocId;
			}
			_cacheType = PartCache.GetCacheType(this);
		}
	}

	internal virtual void PartCacheUpdate(SPWebPartManager manager, byte[] webPartAllUsers, byte[] webPartPerUser)
	{
		InitializeCacheType(manager);
		if (_cacheType == CacheType.Database && (webPartAllUsers != null || webPartPerUser != null))
		{
			PartCacheEnsure();
			DatabasePartCache databasePartCache = (DatabasePartCache)_partCache;
			if (webPartAllUsers != null)
			{
				databasePartCache.SetCacheBlob(webPartAllUsers, allUsers: true);
			}
			if (webPartPerUser != null)
			{
				databasePartCache.SetCacheBlob(webPartPerUser, allUsers: false);
			}
		}
	}

	private void PartCacheOnPropertiesPersisted()
	{
		if (_cacheType == CacheType.None)
		{
			return;
		}
		SPWebPartManager webPartManager = WebPartManager;
		if (webPartManager != null)
		{
			PartCacheEnsure();
			_partCache.ClearCachedData(allUsers: false);
			if (WebPartType.Personalized != SPWebPartManager.GetSPWebPartType(this))
			{
				_partCache.ClearCachedData(allUsers: true);
			}
		}
	}

	internal void PartCacheOnResetPersonalization()
	{
		if (_cacheType == CacheType.CacheObject)
		{
			PartCacheEnsure();
			switch (SPWebPartManager.GetSPWebPartType(this))
			{
			case WebPartType.Personalized:
				_partCache.ClearCachedData(allUsers: false);
				break;
			case WebPartType.OnlyForMe:
				_partCache.ClearCachedData(allUsers: true);
				_partCache.ClearCachedData(allUsers: false);
				break;
			case WebPartType.Shared:
				break;
			}
		}
	}

	bool IConnectionData.GetRequiresData()
	{
		return GetRequiresData();
	}

	[Obsolete("Use IConnectionData.GetRequiresData() instead.")]
	public virtual bool GetRequiresData()
	{
		if (this is ISharePointDataConsumer)
		{
			return !_dataHasBeenSet;
		}
		return false;
	}

	void IConnectionData.GetData()
	{
		GetData();
	}

	[Obsolete("Use IConnectionData.GetData() instead.")]
	public virtual void GetData()
	{
	}

	[Obsolete("Use Page.RegisterAsyncTask instead.")]
	protected bool RegisterWorkItemCallback(WaitCallback beginCallBack, object state)
	{
		if (_stale)
		{
			return false;
		}
		TimeoutThreadPacket timeoutThreadPacket = new TimeoutThreadPacket();
		timeoutThreadPacket.state = state;
		timeoutThreadPacket.beginCallBack = beginCallBack;
		timeoutThreadPacket.currentCulture = Thread.CurrentThread.CurrentCulture;
		timeoutThreadPacket.currentUICulture = Thread.CurrentThread.CurrentUICulture;
		PageAsyncTask task = new PageAsyncTask(OnTaskBeginWithWaitCallback, OnTaskEnd, OnTaskTimeout, timeoutThreadPacket, executeInParallel: true);
		if (Page != null)
		{
			Page.RegisterAsyncTask(task);
		}
		return true;
	}

	private IAsyncResult OnTaskBeginWithWaitCallback(object sender, EventArgs e, AsyncCallback cb, object ttp)
	{
		WaitCallback waitCallback = CallbackWrapper;
		return waitCallback.BeginInvoke((TimeoutThreadPacket)ttp, cb, null);
	}

	private void CallbackWrapper(object state)
	{
		TimeoutThreadPacket timeoutThreadPacket = state as TimeoutThreadPacket;
		using (new ThreadCultureScope(timeoutThreadPacket.currentCulture, timeoutThreadPacket.currentUICulture))
		{
			WaitCallback beginCallBack = timeoutThreadPacket.beginCallBack;
			object state2 = timeoutThreadPacket.state;
			beginCallBack(state2);
		}
	}

	private void OnTaskEnd(IAsyncResult ar)
	{
	}

	private void OnTaskTimeout(IAsyncResult ar)
	{
		_stale = true;
	}

	[Obsolete("Use Page.RegisterAsyncTask instead.")]
	protected bool RegisterWorkItem(IAsyncResult ar)
	{
		if (_stale)
		{
			return false;
		}
		V2AsyncResult v2AsyncResult = new V2AsyncResult(ar);
		_v2AsyncResultList.Add(v2AsyncResult);
		PageAsyncTask task = new PageAsyncTask(OnTaskBeginWithAsyncResult, OnTaskEnd, OnTaskTimeout, v2AsyncResult, executeInParallel: true);
		if (Page != null)
		{
			Page.RegisterAsyncTask(task);
		}
		return true;
	}

	private IAsyncResult OnTaskBeginWithAsyncResult(object sender, EventArgs e, AsyncCallback cb, object v2ar)
	{
		return (IAsyncResult)v2ar;
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[Obsolete("Use Page.RegisterAsyncTask instead.")]
	protected void NotifyWorkItemComplete(IAsyncResult iar)
	{
		foreach (V2AsyncResult v2AsyncResult in _v2AsyncResultList)
		{
			if (v2AsyncResult.InnerAsyncResult == iar)
			{
				v2AsyncResult.SetCompleted();
				_v2AsyncResultList.Remove(v2AsyncResult);
			}
		}
	}

	[Obsolete("Use Page.RegisterAsyncTask instead.")]
	protected virtual void RenderWorkItemTimeout(HtmlTextWriter writer)
	{
		string text = WebPartPageResource.GetString("WebPartTimeout");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", fEncode: false);
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		writer.Write(SPHttpUtility.HtmlEncode(text));
		writer.RenderEndTag();
		ULSEvent.eventULS6634.Send(WebPartManager.FullUrl.ToString(), text);
	}

	private HttpWebRequest GetHttpWebRequest(Uri fullUrl, SPContext context)
	{
		return (HttpWebRequest)SPWebRequest.SafeCreate(fullUrl, context, GetType(), StorageKey.ToString());
	}

	private void GetHttpWebResponse(Uri fullUrl, SPContext context, out HttpWebResponse response)
	{
		Verify.ArgumentNotNullTag(2367698u, ULSCat.msoulscat_WSS_General, fullUrl, "fullUrl");
		Verify.ArgumentNotNullTag(2367699u, ULSCat.msoulscat_WSS_General, context, "context");
		try
		{
			HttpWebRequest httpWebRequest = GetHttpWebRequest(fullUrl, context);
			response = (HttpWebResponse)httpWebRequest.GetResponse();
		}
		catch (WebException ex)
		{
			response = (HttpWebResponse)ex.Response;
		}
		catch (Exception)
		{
			response = null;
		}
	}

	private Encoding DetectBOM(byte[] rgbSrc, out int preambleSize)
	{
		preambleSize = 0;
		Encoding result = null;
		if (rgbSrc.Length >= 2)
		{
			if (rgbSrc[0] == byte.MaxValue && rgbSrc[1] == 254)
			{
				preambleSize = 2;
				result = Encoding.Unicode;
			}
			else if (rgbSrc[0] == 254 && rgbSrc[1] == byte.MaxValue)
			{
				preambleSize = 2;
				result = Encoding.BigEndianUnicode;
			}
			else if (rgbSrc.Length >= 3 && rgbSrc[0] == 239 && rgbSrc[1] == 187 && rgbSrc[2] == 191)
			{
				preambleSize = 3;
				result = Encoding.UTF8;
			}
		}
		return result;
	}

	internal void WaitForWebPartLoad()
	{
		if (m_webPartLoadTask != null)
		{
			m_webPartLoadTask.GetAwaiter().GetResult();
		}
	}

	internal void RegisterWebPartLoadTask(Action action)
	{
		Page.PreRenderComplete += OnWebPartPreRenderComplete;
		ULS.SendTraceTag(20268323u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Using TPL for PageAsyncTask");
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(Page.AsyncTimeout);
		m_webPartLoadTask = GetAsyncTask(action, cancellationTokenSource.Token);
	}

	private async Task GetAsyncTask(Action action, CancellationToken cancellationToken)
	{
		cancellationToken.Register(delegate
		{
			OnTaskTimeout(null);
		}, useSynchronizationContext: false);
		await Task.Run(delegate
		{
			action();
		}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal HttpStatusCode GetHttpWebResponse(string url, SPContext context, out string output)
	{
		Verify.ArgumentNotNullTag(2367700u, ULSCat.msoulscat_WSS_General, url, "url");
		Verify.ArgumentNotNullTag(2367701u, ULSCat.msoulscat_WSS_General, context, "context");
		Uri fullURLPath = GetFullURLPath(ReplaceTokens(url));
		GetHttpWebResponse(fullURLPath, context, out var response);
		output = null;
		if (response == null)
		{
			return HttpStatusCode.BadRequest;
		}
		try
		{
			if (response.StatusCode == HttpStatusCode.OK)
			{
				Stream responseStream = response.GetResponseStream();
				Encoding encoding = null;
				byte[] array = new byte[512];
				int preambleSize = 0;
				int num = responseStream.Read(array, 0, 512);
				encoding = DetectBOM(array, out preambleSize);
				if (encoding == null)
				{
					try
					{
						HttpContentTypeHeader httpContentTypeHeader = new HttpContentTypeHeader(response.ContentType);
						encoding = httpContentTypeHeader.ContentEncoding;
						if (encoding == null)
						{
							if ("text/xml" == httpContentTypeHeader.MimeType)
							{
								try
								{
									MemoryStream input = new MemoryStream(array);
									XmlTextReader xmlTextReader = new XmlTextReader(input);
									xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
									xmlTextReader.Read();
									encoding = xmlTextReader.Encoding;
								}
								catch
								{
									encoding = null;
								}
							}
							else
							{
								_ = "text/html" == httpContentTypeHeader.MimeType;
							}
						}
					}
					catch
					{
						encoding = null;
					}
				}
				if (encoding == null)
				{
					encoding = Encoding.UTF8;
				}
				StringBuilder stringBuilder = new StringBuilder();
				string value = encoding.GetString(array, preambleSize, num - preambleSize);
				stringBuilder.Append(value);
				StreamReader streamReader = new StreamReader(responseStream, encoding);
				value = streamReader.ReadToEnd();
				stringBuilder.Append(value);
				output = stringBuilder.ToString();
			}
		}
		finally
		{
			response.Close();
		}
		return response.StatusCode;
	}

	private void RenderConnectionFailedMessage(HtmlTextWriter output)
	{
		SPWebPartManager webPartManager = WebPartManager;
		string valueToEncode = ((webPartManager == null) ? string.Empty : webPartManager.ConnectionError);
		output.Write("<div class=\"UserGeneric\" ErrorWebPart=\"2\"><span class=\"ms-bold\"> " + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("WebPartError")) + "</span> &#160;" + SPHttpUtility.HtmlEncode(valueToEncode) + "</div>");
	}

	[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
	public virtual void EnsureInterfaces()
	{
	}

	[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
	public virtual InitEventArgs GetInitEventArgs(string InterfaceName)
	{
		return null;
	}

	private void ConnectionFixUp()
	{
		ArrayList arrayList = new ArrayList();
		string[] array = _connections.Split(';');
		if (array == null || array.Length <= 0)
		{
			return;
		}
		string[] array2 = array;
		foreach (string text in array2)
		{
			bool flag = false;
			Connection connection = null;
			try
			{
				connection = new Connection(text, WebPartManager, this);
				if (connection.Consumer != null && connection.Provider != null)
				{
					if ((((WebPartConnector)connection.Consumer).WebPart.ConnectionID != ConnectionID && ((WebPartConnector)connection.Provider).WebPart.ConnectionID != ConnectionID && ((WebPartConnector)connection.Consumer).WebPart.ID != ID && ((WebPartConnector)connection.Consumer).WebPart.ID != ID) || (((WebPartConnector)connection.Consumer).WebPart.ConnectionID == ConnectionID && ((WebPartConnector)connection.Provider).WebPart.ConnectionID == ConnectionID && ((WebPartConnector)connection.Consumer).WebPart.ID == ID && ((WebPartConnector)connection.Consumer).WebPart.ID == ID))
					{
						flag = true;
					}
				}
				else if (!connection.IsConsumerCrossPageDesign && !connection.IsProviderCrossPageDesign)
				{
					bool flag2 = false;
					SPWebPartManager webPartManager = WebPartManager;
					if (connection.Provider == null && webPartManager != null)
					{
						if (ConnectionRuntime.FindWebPartByConnectionID(webPartManager.SPWebParts.NotIncludedWebParts, connection.ProviderID) != null || ConnectionRuntime.FindWebPartByID(webPartManager.SPWebParts.NotIncludedWebParts, connection.ProviderID) != null)
						{
							flag2 = true;
						}
					}
					else if (webPartManager != null && (ConnectionRuntime.FindWebPartByConnectionID(webPartManager.SPWebParts.NotIncludedWebParts, connection.ConsumerID) != null || ConnectionRuntime.FindWebPartByID(webPartManager.SPWebParts.NotIncludedWebParts, connection.ConsumerID) != null))
					{
						flag2 = true;
					}
					if (!flag2)
					{
						flag = true;
					}
				}
				else if ((connection.IsConsumerCrossPageDesign && ((WebPartConnector)connection.Provider).WebPart.ConnectionID != ConnectionID) || (connection.IsProviderCrossPageDesign && ((WebPartConnector)connection.Consumer).WebPart.ConnectionID != ConnectionID))
				{
					flag = true;
				}
			}
			catch (ConnectionFailedException)
			{
				flag = true;
			}
			catch (IgnoreCrossPageConnectionException)
			{
			}
			if (!flag)
			{
				arrayList.Add(text);
			}
		}
		string text2 = string.Empty;
		for (int j = 0; j < arrayList.Count; j++)
		{
			text2 += arrayList[j];
			if (j < arrayList.Count - 1)
			{
				text2 += ";";
			}
		}
		Connections = text2;
	}

	[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
	protected void RegisterInterface(string interfaceName, string interfaceType, int maxConnections, ConnectionRunAt runAtOptions, object interfaceObject, string interfaceClientReference, string menuLabel, string description)
	{
		RegisterInterface(interfaceName, interfaceType, maxConnections, runAtOptions, interfaceObject, interfaceClientReference, menuLabel, description, allowCrossPageConnection: false);
	}

	[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
	protected void RegisterInterface(string interfaceName, string interfaceTypeName, int maxConnections, ConnectionRunAt runAtOptions, object interfaceObject, string interfaceClientReference, string menuLabel, string description, bool allowCrossPageConnection)
	{
		if (interfaceName != null && interfaceName.Length > 0)
		{
			interfaceName = interfaceName.Trim();
		}
		if (menuLabel != null && menuLabel.Length > 0)
		{
			menuLabel = menuLabel.Trim();
		}
		interfaceClientReference = ((interfaceClientReference == null || interfaceClientReference.Length <= 0) ? null : interfaceClientReference.Replace("\"", "'").Trim());
		InterfaceProperties value = new InterfaceProperties(interfaceName, interfaceTypeName, maxConnections, runAtOptions, interfaceObject, interfaceClientReference, menuLabel, description, allowCrossPageConnection);
		Connector.InterfaceProperties.Add(value);
	}

	[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
	public virtual ConnectionRunAt CanRunAt()
	{
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationMethodNotImplementedError", "CanRunAt", GetEffectiveTitleUnencoded(this)));
	}

	[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
	public virtual void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationMethodNotImplementedError", "PartCommunicationConnect", GetEffectiveTitleUnencoded(this)));
	}

	[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
	public virtual void PartCommunicationInit()
	{
	}

	[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
	public virtual void PartCommunicationMain()
	{
	}

	internal string GetBuilder(string propertyName)
	{
		if (propertyName == "IsIncludedFilter")
		{
			return __isIncludedFilterBuilderUrl;
		}
		return GetCustomBuilder(propertyName);
	}

	protected virtual string GetCustomBuilder(string propertyName)
	{
		return null;
	}

	private void ThrowIfSaveWouldFail()
	{
		if (WebPartManager == null && LimitedWebPartManager == null)
		{
			throw new InvalidOperationException();
		}
		if (WebPartManager.GetPermissions(this) == Permissions.None)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("CantPersonalizeWebPart", EffectiveTitle));
		}
	}

	string IAttributeAccessor.GetAttribute(string key)
	{
		return null;
	}

	void IAttributeAccessor.SetAttribute(string key, string value)
	{
		if (string.Compare(key, "__WebPartId", ignoreCase: true, CultureInfo.InvariantCulture) == 0 && value != null)
		{
			Guid storageKey = new Guid(value);
			if (string.IsNullOrEmpty(base.ID))
			{
				base.ID = Utility.StorageKeyToID(storageKey);
			}
		}
		else if (string.Compare(key, "Height", ignoreCase: true, CultureInfo.InvariantCulture) == 0 && value != null)
		{
			Height = value;
		}
		else if (string.Compare(key, "Width", ignoreCase: true, CultureInfo.InvariantCulture) == 0 && value != null)
		{
			Width = value;
		}
	}

	internal ConnectionAgent GetConnectionAgentByInterfaceName(string interfaceName)
	{
		if (_connectionAgents == null)
		{
			_connectionAgents = new HybridDictionary();
		}
		if (interfaceName != null && interfaceName.Length > 0 && _connectionAgents[interfaceName] == null)
		{
			ConnectionAgent connectionAgent = CreateConnectionAgentByInterfaceName(interfaceName);
			if (connectionAgent != null)
			{
				_connectionAgents.Add(interfaceName, connectionAgent);
			}
		}
		return (ConnectionAgent)_connectionAgents[interfaceName];
	}

	private ConnectionAgent CreateConnectionAgentByInterfaceName(string interfaceName)
	{
		InterfaceProperties interfacePropertiesByName = Connector.GetInterfacePropertiesByName(interfaceName);
		ConnectionAgent connectionAgent = null;
		if (interfacePropertiesByName != null)
		{
			connectionAgent = interfacePropertiesByName.InterfaceTypeName switch
			{
				"IRowConsumer" => new RowConsumerConnectionAgent(this, interfacePropertiesByName), 
				"IRowProvider" => new RowProviderConnectionAgent(this, interfacePropertiesByName), 
				"ICellConsumer" => new CellConsumerConnectionAgent(this, interfacePropertiesByName), 
				"ICellProvider" => new CellProviderConnectionAgent(this, interfacePropertiesByName), 
				"IFilterConsumer" => new FilterConsumerConnectionAgent(this, interfacePropertiesByName), 
				"IFilterProvider" => new FilterProviderConnectionAgent(this, interfacePropertiesByName), 
				"IListConsumer" => new ListConsumerConnectionAgent(this, interfacePropertiesByName), 
				"IListProvider" => new ListProviderConnectionAgent(this, interfacePropertiesByName), 
				"IParametersInConsumer" => new ParametersInConsumerConnectionAgent(this, interfacePropertiesByName), 
				"IParametersInProvider" => new ParametersInProviderConnectionAgent(this, interfacePropertiesByName), 
				"IParametersOutConsumer" => new ParametersOutConsumerConnectionAgent(this, interfacePropertiesByName), 
				"IParametersOutProvider" => new ParametersOutProviderConnectionAgent(this, interfacePropertiesByName), 
				_ => null, 
			};
		}
		if (connectionAgent != null)
		{
			connectionAgent.SPWebPart = this;
		}
		return connectionAgent;
	}

	private ConnectionPoint CreateAgentConnectionPoint(string interfaceName)
	{
		InterfaceProperties interfacePropertiesByName = Connector.GetInterfacePropertiesByName(interfaceName);
		ConnectionAgent connectionAgentByInterfaceName = GetConnectionAgentByInterfaceName(interfaceName);
		Type type = connectionAgentByInterfaceName.GetType();
		if (!connectionAgentByInterfaceName.IsAspProvider)
		{
			MethodInfo method = type.GetMethod("SetConnectionInterface");
			object[] customAttributes = method.GetCustomAttributes(typeof(ConnectionConsumerAttribute), inherit: true);
			if (customAttributes.Length == 1)
			{
				ParameterInfo[] parameters = method.GetParameters();
				Type type2 = null;
				if (parameters.Length == 1)
				{
					type2 = parameters[0].ParameterType;
				}
				if (method.ReturnType == typeof(void) && type2 != null)
				{
					ConnectionConsumerAttribute connectionConsumerAttribute = customAttributes[0] as ConnectionConsumerAttribute;
					string menuLabel = interfacePropertiesByName.MenuLabel;
					Type connectionPointType = connectionConsumerAttribute.ConnectionPointType;
					bool flag = interfacePropertiesByName.MaxConnections == -1;
					if (connectionPointType == null)
					{
						return new ConsumerConnectionPoint(method, type2, connectionAgentByInterfaceName.GetType(), menuLabel, interfaceName, flag);
					}
					object[] args = new object[6]
					{
						method,
						type2,
						connectionAgentByInterfaceName.GetType(),
						menuLabel,
						interfaceName,
						flag
					};
					return (ConsumerConnectionPoint)Activator.CreateInstance(connectionPointType, args);
				}
			}
		}
		else
		{
			MethodInfo method2 = type.GetMethod("GetConnectionInterface");
			object[] customAttributes2 = method2.GetCustomAttributes(typeof(ConnectionProviderAttribute), inherit: true);
			if (customAttributes2.Length == 1)
			{
				Type returnType = method2.ReturnType;
				if (returnType != typeof(void) && method2.GetParameters().Length == 0)
				{
					ConnectionProviderAttribute connectionProviderAttribute = customAttributes2[0] as ConnectionProviderAttribute;
					string menuLabel2 = interfacePropertiesByName.MenuLabel;
					Type connectionPointType2 = connectionProviderAttribute.ConnectionPointType;
					bool flag2 = interfacePropertiesByName.MaxConnections == -1;
					if (connectionPointType2 == null)
					{
						return new ProviderConnectionPoint(method2, returnType, connectionAgentByInterfaceName.GetType(), menuLabel2, interfaceName, flag2);
					}
					object[] args2 = new object[6]
					{
						method2,
						returnType,
						connectionAgentByInterfaceName.GetType(),
						menuLabel2,
						interfaceName,
						flag2
					};
					return (ProviderConnectionPoint)Activator.CreateInstance(connectionPointType2, args2);
				}
			}
		}
		return null;
	}

	internal void SetPreviousFilterExpression(string interfaceName, string filterExpression)
	{
		ViewState["__PreviousFilterExpression_" + interfaceName] = filterExpression;
	}

	internal string GetPreviousFilterExpression(string interfaceName)
	{
		string text = (string)ViewState["__PreviousFilterExpression_" + interfaceName];
		if (text != null)
		{
			return text;
		}
		return string.Empty;
	}

	internal void SetPreviousParameterValues(string interfaceName, string parameterValuesString)
	{
		ViewState["__PreviousParameterValues_" + interfaceName] = parameterValuesString;
	}

	internal string GetPreviousParameterValues(string interfaceName)
	{
		string text = (string)ViewState["__PreviousParameterValues_" + interfaceName];
		if (text != null)
		{
			return text;
		}
		return string.Empty;
	}

	internal static Direction ConvertToWSSDirection(ContentDirection direction)
	{
		Direction result = Microsoft.SharePoint.WebPartPages.Direction.Default;
		switch (direction)
		{
		case ContentDirection.LeftToRight:
			result = Microsoft.SharePoint.WebPartPages.Direction.LeftToRight;
			break;
		case ContentDirection.NotSet:
			result = Microsoft.SharePoint.WebPartPages.Direction.Default;
			break;
		case ContentDirection.RightToLeft:
			result = Microsoft.SharePoint.WebPartPages.Direction.RightToLeft;
			break;
		}
		return result;
	}

	internal static ContentDirection ConvertToAspDirection(Direction wssDirection)
	{
		ContentDirection result = ContentDirection.NotSet;
		switch (wssDirection)
		{
		case Microsoft.SharePoint.WebPartPages.Direction.LeftToRight:
			result = ContentDirection.LeftToRight;
			break;
		case Microsoft.SharePoint.WebPartPages.Direction.Default:
			result = ContentDirection.NotSet;
			break;
		case Microsoft.SharePoint.WebPartPages.Direction.RightToLeft:
			result = ContentDirection.RightToLeft;
			break;
		}
		return result;
	}

	internal static FrameType ConvertToWSSFrameType(PartChromeType partChromeType)
	{
		FrameType result = FrameType.Default;
		switch (partChromeType)
		{
		case PartChromeType.None:
			result = FrameType.None;
			break;
		case PartChromeType.TitleOnly:
			result = FrameType.TitleBarOnly;
			break;
		case PartChromeType.Default:
			result = FrameType.Default;
			break;
		case PartChromeType.TitleAndBorder:
			result = FrameType.Standard;
			break;
		case PartChromeType.BorderOnly:
			result = FrameType.BorderOnly;
			break;
		}
		return result;
	}

	internal static PartChromeType ConvertToAspPartChromeType(FrameType frameType)
	{
		PartChromeType result = PartChromeType.Default;
		switch (frameType)
		{
		case FrameType.None:
			result = PartChromeType.None;
			break;
		case FrameType.TitleBarOnly:
			result = PartChromeType.TitleOnly;
			break;
		case FrameType.Default:
			result = PartChromeType.Default;
			break;
		case FrameType.Standard:
			result = PartChromeType.TitleAndBorder;
			break;
		case FrameType.BorderOnly:
			result = PartChromeType.BorderOnly;
			break;
		}
		return result;
	}

	internal static FrameState ConvertToWSSFrameState(PartChromeState partChromeState)
	{
		FrameState result = FrameState.Normal;
		switch (partChromeState)
		{
		case PartChromeState.Normal:
			result = FrameState.Normal;
			break;
		case PartChromeState.Minimized:
			result = FrameState.Minimized;
			break;
		}
		return result;
	}

	internal static PartChromeState ConvertToAspPartChromeState(FrameState frameState)
	{
		PartChromeState result = PartChromeState.Normal;
		switch (frameState)
		{
		case FrameState.Normal:
			result = PartChromeState.Normal;
			break;
		case FrameState.Minimized:
			result = PartChromeState.Minimized;
			break;
		}
		return result;
	}

	internal static Orientation ConvertToWSSOrientation(System.Web.UI.WebControls.Orientation layoutOrientation)
	{
		Orientation result = Orientation.Vertical;
		switch (layoutOrientation)
		{
		case System.Web.UI.WebControls.Orientation.Vertical:
			result = Orientation.Vertical;
			break;
		case System.Web.UI.WebControls.Orientation.Horizontal:
			result = Orientation.Horizontal;
			break;
		}
		return result;
	}

	internal static System.Web.UI.WebControls.Orientation ConvertToAspPartOrientation(Orientation orientation)
	{
		System.Web.UI.WebControls.Orientation result = System.Web.UI.WebControls.Orientation.Vertical;
		switch (orientation)
		{
		case Orientation.Vertical:
			result = System.Web.UI.WebControls.Orientation.Vertical;
			break;
		case Orientation.Horizontal:
			result = System.Web.UI.WebControls.Orientation.Horizontal;
			break;
		}
		return result;
	}

	internal static Unit ConvertStringToUnit(string value)
	{
		UnitConverter unitConverter = new UnitConverter();
		return (Unit)unitConverter.ConvertFromString(null, CultureInfo.InvariantCulture, value);
	}

	internal static string GetEffectiveTitle(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		return GetEffectiveTitle(part, bForToolTip: false, designTimeHtml: false, null);
	}

	internal static string GetEffectiveTitle(System.Web.UI.WebControls.WebParts.WebPart part, bool designTimeHtml)
	{
		return GetEffectiveTitle(part, bForToolTip: false, designTimeHtml, null);
	}

	internal static string GetEffectiveTitle(System.Web.UI.WebControls.WebParts.WebPart part, bool bForToolTip, bool designTimeHtml, SPWebPartManager manager)
	{
		string text = GetEffectiveTitleUnencoded(part, bForToolTip, designTimeHtml, manager);
		if (text == null)
		{
			text = string.Empty;
		}
		return SPHttpUtility.HtmlEncode(text);
	}

	internal static string GetEffectiveTitleUnencoded(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		return GetEffectiveTitleUnencoded(part, bForToolTip: false, designTimeHtml: false, null);
	}

	internal static string GetEffectiveTitleUnencoded(System.Web.UI.WebControls.WebParts.WebPart aspPart, bool bForToolTip, SPWebPartManager manager)
	{
		return GetEffectiveTitleUnencoded(aspPart, bForToolTip, designTimeHtml: false, manager);
	}

	internal static string GetEffectiveTitleUnencoded(System.Web.UI.WebControls.WebParts.WebPart aspPart, bool bForToolTip, bool designTimeHtml, SPWebPartManager manager)
	{
		if (aspPart != null)
		{
			if (designTimeHtml)
			{
				return SPWebPartManager.CreateDisplayTitle(aspPart.Title, aspPart, 0, bForToolTip);
			}
			if (!aspPart.IsStandalone)
			{
				if (!bForToolTip)
				{
					return aspPart.DisplayTitle;
				}
				if (manager != null)
				{
					return manager.GetDisplayTitleForToolTip(aspPart);
				}
				return aspPart.Title;
			}
			return aspPart.Title;
		}
		ULS.ShipAssertTag(943287142u, ULSCat.msoulscat_WSS_WebParts, false, "Trying to Get Title for a null part");
		return null;
	}
}
