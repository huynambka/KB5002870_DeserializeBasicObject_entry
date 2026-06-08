using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.PerformancePoint.Scorecards.Script;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;
using Microsoft.PerformancePoint.Scorecards.ServerCommon.Extensions.Client;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public abstract class ClientWebPart : WebPart, ITransformableBIDataProvider, IClientConnectable, IScriptControl
{
	internal class PartScriptControlDescriptor : ScriptControlDescriptor
	{
		public PartScriptControlDescriptor(string type, string elementId)
			: base(type, elementId)
		{
		}

		public string GetCreateScript()
		{
			return GetScript();
		}
	}

	public enum ActionVerbAllowed
	{
		Hide,
		Enabled,
		Disabled
	}

	public const string BIDataProviderConsumer = "BIDataProvider";

	public const string MS_BI_WAIT = "ms-biwaitindicator-main";

	public const string MS_BI_NOWAIT = "ms-biwaitindicator-mainoff";

	public const string MS_BI_ERR_HNDLR = "ms-bicwebpart-errorhandler";

	public const string MS_BI_4PXLH = "ms-bicwebpart-sideborders";

	public const string MS_BI_AUTO_HGT = "ms-bicwebpart-height";

	public const string MS_BI_AUTO_WDT = "ms-bicwebpart-width";

	public const string MS_BI_OA = "ms-bicwebpart-overflow";

	public const string MS_BI_MINSIZE = "ms-bicwebpart-minsize";

	public const string MS_BI_FILLER = "ms-bicwebpart-filler";

	public const string ProgressIndicatorDivIdPrefix = "ProgressIndicatorDivFor_";

	public const string PPS = "PPS";

	private const string TitleClasses = "ms-attractMode ms-biUnlicensedMessageTitle";

	private const string ContainerClass = "ms-attractMode-Background ms-biUnlicensedMessageContainer";

	private string _ajaxClientId;

	private string _ajaxId;

	private bool _isAjaxRender;

	private bool _isSkipUIVersionRenderCheck;

	private bool _isLoadComplete;

	private WebPartManager _webPartManager;

	private readonly List<DataTable> _providerValues = new List<DataTable>();

	private List<BIProviderParameter> _providerParameters = new List<BIProviderParameter>();

	private readonly List<string> _inUseProviderParameters = new List<string>();

	private Unit _percentageOfPageHeight;

	private Unit _percentageOfPageWidth;

	private string _locationUrl;

	private RepositoryLocation _location;

	private ActionVerbAllowed _isAllowOpenNewWindow;

	private ActionVerbAllowed _isAllowResetView;

	private ActionVerbAllowed _isAllowExportToExcel;

	private ActionVerbAllowed _isAllowExportToPowerPoint;

	private readonly List<IBIDataProvider> _biDataProviders = new List<IBIDataProvider>();

	private List<BIConsumerParameter> _biConsumerParameters;

	private readonly List<IFilterValues> _filterValues = new List<IFilterValues>();

	private List<ConsumerParameter> _consumerParameters = new List<ConsumerParameter>();

	private readonly List<IWebPartParameters> _webPartParameters = new List<IWebPartParameters>();

	private PropertyDescriptorCollection _schema;

	private string _transformableDataProviderTitle = string.Empty;

	private string _transformableDataProviderConnectionPointName;

	private string _visibilityParameterName = string.Empty;

	private string _visibilityKeyColumn = string.Empty;

	private string _visibilityDisplayColumn = string.Empty;

	private BpmException _currentException;

	private MessagePanel _messagePanel;

	private ClientConnectionManagerRecord _clientConnectionManagerRecord;

	private Uri _dashboardLink;

	protected List<ScriptDescriptor> ScriptDescriptors { get; private set; }

	protected List<ScriptReference> ScriptReferences { get; private set; }

	[Browsable(true)]
	[Category("Appearance")]
	[DefaultValue("")]
	[Description("The percentage of the page height of the item.")]
	public int PercentageOfPageHeight
	{
		get
		{
			return (int)_percentageOfPageHeight.Value;
		}
		set
		{
			_percentageOfPageHeight = new Unit(value, UnitType.Percentage);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[DefaultValue("")]
	[Description("The percentage of the page width of the item.")]
	public int PercentageOfPageWidth
	{
		get
		{
			return (int)_percentageOfPageWidth.Value;
		}
		set
		{
			_percentageOfPageWidth = new Unit(value, UnitType.Percentage);
		}
	}

	protected RepositoryLocation Location
	{
		get
		{
			if (_location == null)
			{
				_location = RepositoryLocation.Empty();
			}
			return _location;
		}
	}

	[DefaultValue(null)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebDescription("The URL of the item.")]
	[WebDisplayName("LocationUrl")]
	public string LocationUrl
	{
		get
		{
			return _locationUrl;
		}
		set
		{
			try
			{
				_locationUrl = value;
				_location = RepositoryLocation.CreateFromUriString(_locationUrl);
				ClearExceptions();
				SetAllParameters();
			}
			catch (Exception ex)
			{
				UpdateException(InternalHelper.GetString("WebPart.Exception.FailedToSetLocation"), ex);
			}
		}
	}

	private bool IsWidthPercentage
	{
		get
		{
			if (Width.IsEmpty)
			{
				return !_percentageOfPageWidth.IsEmpty;
			}
			return false;
		}
	}

	private bool IsHeightPercentage
	{
		get
		{
			if (Height.IsEmpty)
			{
				return !_percentageOfPageHeight.IsEmpty;
			}
			return false;
		}
	}

	protected object Configuration { get; set; }

	protected Dictionary<string, string> ClientViewState { get; private set; }

	protected Dictionary<string, List<string>> ProviderParameterSelections { get; private set; }

	protected bool IsFilterWebPart { get; set; }

	[Personalizable(false)]
	[WebBrowsable(false)]
	public bool IsTitleLink { get; set; }

	[WebBrowsable(false)]
	public bool IsOpenInNewWindow { get; set; }

	protected Uri ResourcePath { get; private set; }

	private IList<BIData> FilterSelections { get; set; }

	protected IList<BIData> LegacyFilterSelections { get; private set; }

	public WebPartContext WebPartContext
	{
		get
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Expected O, but got Unknown
			if (FilterSelections.Count == 0 && ClientViewState.ContainsKey("FilterSelections"))
			{
				ReadOnlyCollection<BIData> readOnlyCollection = JsonExtensions.FromJson<ReadOnlyCollection<BIData>>(ClientViewState["FilterSelections"]);
				IListOfTExtensions.AddRange<BIData>(FilterSelections, (IList<BIData>)readOnlyCollection);
			}
			return new WebPartContext(FilterSelections, LegacyFilterSelections, InUseProviderParameterNames, ProviderParameterSelections, ClientViewState);
		}
	}

	[Personalizable(false)]
	[WebBrowsable(false)]
	public bool SkipUIVersionRenderCheck
	{
		get
		{
			return _isSkipUIVersionRenderCheck;
		}
		set
		{
			_isSkipUIVersionRenderCheck = value;
		}
	}

	protected abstract string ContentType { get; }

	protected abstract string ContentTypeImage { get; }

	public string AssemblyQualifiedName => GetType().AssemblyQualifiedName;

	public override string ClientID
	{
		get
		{
			if (!_isAjaxRender)
			{
				return base.ClientID;
			}
			return _ajaxClientId;
		}
	}

	public override string ID
	{
		get
		{
			if (!_isAjaxRender)
			{
				return base.ID;
			}
			return _ajaxId;
		}
		set
		{
			if (_isAjaxRender)
			{
				_ajaxId = value;
			}
			else
			{
				base.ID = value;
			}
		}
	}

	public override string UniqueID => ID;

	public List<string> InUseProviderParameterNames => _inUseProviderParameters;

	public virtual bool IsProviderSelectionsViewState => false;

	public string VisibilityParameterName
	{
		get
		{
			return _visibilityParameterName;
		}
		set
		{
			_visibilityParameterName = value ?? string.Empty;
		}
	}

	public string TransformableDataProviderTitle
	{
		get
		{
			return _transformableDataProviderTitle;
		}
		set
		{
			_transformableDataProviderTitle = value;
		}
	}

	public string TransformableDataProviderConnectionPointName
	{
		get
		{
			return _transformableDataProviderConnectionPointName;
		}
		set
		{
			_transformableDataProviderConnectionPointName = value;
		}
	}

	public ReadOnlyCollection<BIProviderParameter> ProviderParameters => new ReadOnlyCollection<BIProviderParameter>(_providerParameters);

	public virtual DataTable VisibilitySet => null;

	public virtual IList<string> VisibilitySelections
	{
		get
		{
			if (!ProviderParameterSelections.TryGetValue(VisibilityParameterName, out var value))
			{
				return null;
			}
			SetInUseProviderParameterNames(_visibilityParameterName);
			return value;
		}
	}

	public virtual bool IsVisibilityDefined => false;

	public string VisibilityKeyColumn
	{
		get
		{
			return _visibilityKeyColumn;
		}
		protected set
		{
			_visibilityKeyColumn = value;
		}
	}

	public string VisibilityDisplayColumn
	{
		get
		{
			return _visibilityDisplayColumn;
		}
		protected set
		{
			_visibilityDisplayColumn = value;
		}
	}

	private List<BIConsumerParameter> BiConsumerParameters
	{
		get
		{
			if (_biConsumerParameters == null)
			{
				_biConsumerParameters = new List<BIConsumerParameter>();
			}
			return _biConsumerParameters;
		}
	}

	protected abstract Func<RepositoryLocation, FirstClassElement> RetrieveItem { get; }

	public ActionVerbAllowed IsAllowOpenNewWindow
	{
		get
		{
			return _isAllowOpenNewWindow;
		}
		set
		{
			_isAllowOpenNewWindow = value;
		}
	}

	public ActionVerbAllowed IsAllowResetView
	{
		get
		{
			return _isAllowResetView;
		}
		set
		{
			_isAllowResetView = value;
		}
	}

	public ActionVerbAllowed IsAllowExportToExcel
	{
		get
		{
			return _isAllowExportToExcel;
		}
		set
		{
			_isAllowExportToExcel = value;
		}
	}

	public ActionVerbAllowed IsAllowExportToPowerPoint
	{
		get
		{
			return _isAllowExportToPowerPoint;
		}
		set
		{
			_isAllowExportToPowerPoint = value;
		}
	}

	protected virtual string DynamicViewLocation => string.Empty;

	protected virtual string WaitImageLocation => ServerUrl.LoadingImagePath;

	private static string OfficeExportLocation => ServerUrl.OfficeExportPage;

	public override WebPartVerbCollection Verbs
	{
		get
		{
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Expected O, but got Unknown
			WebPartVerbCollection result = WebPartVerbCollection.Empty;
			List<WebPartVerb> list = new List<WebPartVerb>();
			if (!RepositoryLocation.IsNullOrEmpty(Location) && _webPartManager != null && _webPartManager.DisplayMode == WebPartManager.BrowseDisplayMode)
			{
				if (IsAllowOpenNewWindow != ActionVerbAllowed.Hide)
				{
					WebPartVerb webPartVerb = new WebPartVerb("openNewWindow", string.Format(CultureInfo.InvariantCulture, "PPSMA.ClientConnectionManager.get_instance().openNewWindow('{0}')", new object[1] { ClientID }));
					webPartVerb.Text = InternalHelper.GetString("WebPart.Verb.OpenNewWindow");
					webPartVerb.Description = InternalHelper.GetString("WebPart.Verb.OpenNewWindow.Hover");
					if (_isAllowOpenNewWindow == ActionVerbAllowed.Disabled)
					{
						webPartVerb.Enabled = false;
					}
					list.Add(webPartVerb);
				}
				if (IsAllowResetView != ActionVerbAllowed.Hide)
				{
					WebPartVerb webPartVerb = new WebPartVerb("resetView", string.Format(CultureInfo.InvariantCulture, "PPSMA.ClientConnectionManager.get_instance().resetView('{0}')", new object[1] { ClientID }));
					webPartVerb.Text = InternalHelper.GetString("WebPart.Verb.ResetView");
					webPartVerb.Description = InternalHelper.GetString("WebPart.Verb.ResetView.Hover");
					if (_isAllowResetView == ActionVerbAllowed.Disabled)
					{
						webPartVerb.Enabled = false;
					}
					list.Add(webPartVerb);
				}
				if (this is IOfficeExportWebControl)
				{
					IOfficeExportWebControl val = (IOfficeExportWebControl)this;
					if (_isAllowExportToPowerPoint != ActionVerbAllowed.Hide)
					{
						if (!val.SupportsExportFormat((ExportFormat)1))
						{
							_isAllowExportToPowerPoint = ActionVerbAllowed.Disabled;
						}
						else
						{
							WebPartVerb webPartVerb = new WebPartVerb("exportToPowerPoint", string.Format(CultureInfo.InvariantCulture, "PPSMA.ClientConnectionManager.get_instance().exportToPowerPoint('{0}');", new object[1] { ClientID }));
							webPartVerb.Text = InternalHelper.GetString("WebPart.Verb.ExportPowerPoint");
							webPartVerb.Description = InternalHelper.GetString("WebPart.Verb.ExportPowerPoint.Hover");
							list.Add(webPartVerb);
						}
					}
					if (_isAllowExportToExcel != ActionVerbAllowed.Hide)
					{
						if (!val.SupportsExportFormat((ExportFormat)0))
						{
							_isAllowExportToExcel = ActionVerbAllowed.Disabled;
						}
						else
						{
							WebPartVerb webPartVerb = new WebPartVerb("exportToExcel", string.Format(CultureInfo.InvariantCulture, "PPSMA.ClientConnectionManager.get_instance().exportToExcel('{0}');", new object[1] { ClientID }));
							webPartVerb.Text = InternalHelper.GetString("WebPart.Verb.ExportExcel");
							webPartVerb.Description = InternalHelper.GetString("WebPart.Verb.ExportExcel.Hover");
							list.Add(webPartVerb);
						}
					}
				}
				result = new WebPartVerbCollection(list);
			}
			return result;
		}
	}

	public string PageTitle { get; set; }

	public Uri DashboardLink
	{
		get
		{
			return _dashboardLink;
		}
		set
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			if (value != null && value.Scheme != Uri.UriSchemeHttp && value.Scheme != Uri.UriSchemeHttps)
			{
				throw new BpmDevException("Invalid URI scheme");
			}
			_dashboardLink = value;
		}
	}

	protected ClientWebPart()
	{
		ScriptDescriptors = new List<ScriptDescriptor>();
		ScriptReferences = new List<ScriptReference>();
		ClientViewState = new Dictionary<string, string>();
		ProviderParameterSelections = new Dictionary<string, List<string>>();
		FilterSelections = new List<BIData>();
		LegacyFilterSelections = new List<BIData>();
	}

	private void ClearExceptions()
	{
		_currentException = null;
		if (_messagePanel != null)
		{
			Controls.Remove(_messagePanel);
			_messagePanel = new MessagePanel();
			_messagePanel.Width = Unit.Pixel(400);
			Controls.Add(_messagePanel);
		}
	}

	protected void SetWebPartContextUpdate(WebPartContextUpdate value)
	{
		if (value.ClientViewState != null)
		{
			ClientViewState = value.ClientViewState;
		}
		if (value.LegacyFilterSelections != null)
		{
			LegacyFilterSelections = value.LegacyFilterSelections;
		}
	}

	protected abstract void AddPageLevelDependencies();

	protected virtual void SetParameters()
	{
	}

	protected override void OnInit(EventArgs e)
	{
		SetThreadCultures();
		base.OnInit(e);
		ScriptManager current = ScriptManager.GetCurrent(Page);
		if (ServerUrl.CompatibilityLevel > 14 && current != null && !Page.IsPostBack)
		{
			current.EnableScriptGlobalization = true;
			current.EnableScriptLocalization = true;
		}
		try
		{
			if (HttpContext.Current != null)
			{
				Page.PreLoad += Page_PreLoad;
				HttpContext.Current.Response.Cache.SetNoServerCaching();
				ResourcePath = ServerUrl.ResourcesUri;
				DashboardLink = new Uri(SPAlternateUrl.ContextUri.AbsoluteUri, UriKind.Absolute);
			}
		}
		catch (Exception ex)
		{
			UpdateException(InternalHelper.GetString("WebPart.Exception.FailedToInit"), ex);
		}
	}

	protected void UpdateException(string errorMessage)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		EnsureChildControls();
		Exception ex;
		if (_currentException == null)
		{
			_currentException = new BpmException(errorMessage);
			ex = (Exception)(object)_currentException;
		}
		else
		{
			ex = (Exception)new BpmException(errorMessage);
		}
		Logger.Error((object)InternalHelper.GetString("WebControlExceptionAdminMessage"), ex, (ErrorCode)20700);
		_messagePanel.AddMessage(MessageKind.Error, htmlEncode: false, SPHttpUtility.HtmlEncode(errorMessage).Replace(Environment.NewLine, "<br />"));
	}

	protected void UpdateException(string errorMessage, Exception ex)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		if (ex == null)
		{
			throw new ArgumentNullException("ex");
		}
		EnsureChildControls();
		Exception ex2;
		if (_currentException == null)
		{
			_currentException = new BpmException(errorMessage, ex);
			ex2 = (Exception)(object)_currentException;
		}
		else
		{
			ex2 = (Exception)new BpmException(errorMessage, ex);
		}
		Logger.Error((object)InternalHelper.GetString("WebControlExceptionAdminMessage"), ex2, (ErrorCode)20700);
		_messagePanel.AddMessage(MessageKind.Error, htmlEncode: false, SPHttpUtility.HtmlEncode(errorMessage).Replace(Environment.NewLine, "<br />"), "<br />" + SPHttpUtility.HtmlEncode(ex.Message).Replace(Environment.NewLine, "<br />"));
	}

	protected void PartError(string errorMessage, string helpLinkText, string helpLinkUrl, HtmlTextWriter writer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		Exception ex = (Exception)new BpmException(errorMessage);
		Logger.Error((object)InternalHelper.GetString("WebControlExceptionAdminMessage"), ex, (ErrorCode)20700);
		RenderErrorMessage(errorMessage, helpLinkText, helpLinkUrl, writer);
	}

	private void Page_PreLoad(object sender, EventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		try
		{
			_webPartManager = WebPartManager.GetCurrentWebPartManager(Page);
			ServerConnectionManager.RegisterClientConnectable((SPWebPartManager)_webPartManager, (IClientConnectable)(object)this, _clientConnectionManagerRecord);
			if (Page.Controls.OfType<PageRenderMode>().Count() == 0)
			{
				ControlCollection controls = Page.Controls;
				PageRenderMode val = new PageRenderMode();
				val.RenderModeType = (PageRenderModeType)0;
				controls.Add((Control)(object)val);
			}
		}
		catch (Exception ex)
		{
			UpdateException(InternalHelper.GetString("WebPart.Exception.FailedToPrepare"), ex);
		}
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		_messagePanel = new MessagePanel();
		_messagePanel.Width = Unit.Pixel(400);
		Controls.Add(_messagePanel);
	}

	protected override void OnLoad(EventArgs e)
	{
		SetThreadCultures();
		base.OnLoad(e);
		try
		{
			string text = SPHttpUtility.UrlPathEncode(ServerUrl.WebSiteAbsoluteUri.LocalPath, true, true);
			string localPath = ServerUrl.WebSiteAbsoluteUri.LocalPath;
			string text2 = "var pps_encodedSiteRelativePath = '" + text + "';var pps_nonEncodedSiteRelativePath = '" + localPath + "';\r\nif (window.showModalDialog)\r\n{\r\n    window.showModalDialogEx = window.showModalDialog;\r\n    window.showModalDialog = function(url, args, features)\r\n    {\r\n        // this way we work for both IE and FF 3.x\r\n        var aspxFormUrl = document.getElementById('MSOConn_AspXformUrl');\r\n\r\n        if (aspxFormUrl != undefined && url.match(aspxFormUrl.value) != null && url.match('TransformableBIDataProvider') != null && args == null)\r\n        {\r\n            args = window.self;\r\n            var urlArray = url.split('&');\r\n            \r\n            var regEx = new RegExp(pps_nonEncodedSiteRelativePath, 'i');\r\n            if (urlArray[0] != undefined && urlArray[0].match(regEx) != null)\r\n            {\r\n                urlArray[0] = urlArray[0].replace(regEx, pps_encodedSiteRelativePath);\r\n            }\r\n\r\n            for (var urlArrayIndex = 0; urlArrayIndex < urlArray.length; urlArrayIndex++)\r\n            {\r\n                if (urlArray[urlArrayIndex].match('xFormInfo=') != null)\r\n                {\r\n                    var xFormInfo = urlArray[urlArrayIndex].substring(10, urlArray[urlArrayIndex].length);\r\n                    urlArray[urlArrayIndex] = 'xFormInfo=';\r\n                    args.xFormInfo = xFormInfo;\r\n                    break;\r\n                }\r\n            }\r\n            url = urlArray.join('&');\r\n        }\r\n\r\n        return window.showModalDialogEx(url, args, features);\r\n    };\r\n}\r\nelse if (window.open)\r\n{\r\n    window.openEx = window.open;\r\n    window.open = function(url, args, features)\r\n    {\r\n        var aspxFormUrl = document.getElementById('MSOConn_AspXformUrl');\r\n        if (aspxFormUrl != undefined && url.match('TransformableBIDataProvider') != null)\r\n        {\r\n            args = window.self;\r\n            var urlArray = url.split('&');\r\n            for (var urlArrayIndex = 0; urlArrayIndex < urlArray.length; urlArrayIndex++)\r\n            {\r\n                if (urlArray[urlArrayIndex].match('xFormInfo=') != null)\r\n                {\r\n                    var xFormInfo = urlArray[urlArrayIndex].substring(10, urlArray[urlArrayIndex].length);\r\n                    urlArray[urlArrayIndex] = 'xFormInfo=';\r\n                    args = xFormInfo;\r\n                    break;\r\n                }\r\n            }\r\n            url = urlArray.join('&');\r\n        }\r\n        return window.openEx(url, args, features);\r\n    };\r\n}\r\n";
			string text3 = "showModalOverride";
			if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, Page.GetType(), text3))
			{
				SPPageContentManager.RegisterClientScriptBlock(Page, Page.GetType(), text3, text2);
			}
		}
		catch (Exception ex)
		{
			UpdateException(InternalHelper.GetString("WebPart.Exception.FailedToLoad"), ex);
		}
		_isLoadComplete = true;
	}

	protected override void OnPreRender(EventArgs e)
	{
		SetThreadCultures();
		base.OnPreRender(e);
		try
		{
			ScriptManager.GetCurrent(Page).RegisterScriptControl(this);
			if (ServerUrl.CompatibilityLevel == 14)
			{
				InternalHelper.AddScript(Page, "Microsoft.PerformancePoint.Scorecards.Script.Resources.DashboardFramework.js", typeof(ScriptDependency).Assembly.FullName);
				InternalHelper.AddScript(Page, "/_layouts/silverlight.js", null);
			}
			InternalHelper.AddScript(Page, "Microsoft.PerformancePoint.Scorecards.Script.Resources.ScriptResources.js", typeof(ScriptDependency).Assembly.FullName);
			if (ServerUrl.CompatibilityLevel > 14)
			{
				ScriptLink.EnableScriptGlobalization = true;
				ScriptLink.Register(Page, "Silverlight.js", false);
				ScriptLink.RegisterOnDemand(Page, "DashboardFramework.js", false);
				ScriptLink.RegisterOnDemand(Page, "AnalyticReports.js", false);
				ScriptLink.RegisterOnDemand(Page, "AnalyticChart.js", false);
				ScriptLink.RegisterOnDemand(Page, "AnalyticGrid.js", false);
				ScriptLink.RegisterOnDemand(Page, "Parameters.js", false);
				ScriptLink.RegisterOnDemand(Page, "Scorecard.js", false);
				ServerConnectionManager.RegisterScriptDescriptor((PartScriptControlDescriptor)CreateScriptDescriptor());
			}
			AddCss("ppsDashboard.css");
			if (ServerUrl.CompatibilityLevel > 14)
			{
				AddCss("Themable/PerformancePoint.css");
			}
			if (RepositoryLocation.IsNullOrEmpty(Location))
			{
				return;
			}
			if (IsHeightPercentage || IsWidthPercentage)
			{
				base.Style.Add(HtmlTextWriterStyle.Display, "none");
			}
			RegisterGlobalSettings();
			if (_currentException == null)
			{
				if (ServerUrl.CompatibilityLevel == 14)
				{
					ScriptLink.RegisterScriptAfterUI(Page, "SP.js", false, true);
					ScriptLink.RegisterScriptAfterUI(Page, "SP.Core.js", false, true);
					ScriptLink.RegisterScriptAfterUI(Page, "CUI.js", false, true);
					ScriptLink.RegisterScriptAfterUI(Page, "SP.Runtime.js", false, true);
				}
				AddPageLevelDependencies();
				if (_currentException == null)
				{
					OnInitContent();
				}
				if (_currentException == null)
				{
					OnInitProvider();
				}
			}
			Page.PreRenderComplete += Page_PreRenderComplete;
		}
		catch (Exception ex)
		{
			UpdateException(InternalHelper.GetString("WebPart.Exception.FailedToPreRender"), ex);
		}
	}

	private void Page_PreRenderComplete(object sender, EventArgs e)
	{
		SetThreadCultures();
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Style.Clear();
		base.Style.Add(HtmlTextWriterStyle.Display, "none");
		SetThreadCultures();
		if (ServerUrl.CompatibilityLevel > 14 && !SPContext.Current.Site.WebApplication.IsUserLicensedForEntity("PPS"))
		{
			RenderLicensingError(writer);
			return;
		}
		try
		{
			if (_currentException == null)
			{
				SPWeb web = SPContext.Current.Web;
				if (!SkipUIVersionRenderCheck && web != null && web.UIVersion < 4)
				{
					PartError(InternalHelper.GetString("WebPart.Exception.FailedUIVersion"), InternalHelper.GetString("WebPart.Exception.FailedUIVersionMoreInfo"), "https://go.microsoft.com/fwlink/?LinkId=136312", writer);
				}
				else if (RepositoryLocation.IsNullOrEmpty(Location))
				{
					if (ServerUrl.CompatibilityLevel == 14)
					{
						HtmlTable htmlTable = CreateMessageTable();
						htmlTable.RenderControl(writer);
					}
					else
					{
						HtmlGenericControl htmlGenericControl = CreateMessageFragment();
						htmlGenericControl.RenderControl(writer);
					}
				}
				else
				{
					if (_webPartManager != null && (_webPartManager.DisplayMode == WebPartManager.DesignDisplayMode || _webPartManager.DisplayMode == WebPartManager.EditDisplayMode || _webPartManager.DisplayMode == WebPartManager.ConnectDisplayMode || !string.IsNullOrEmpty(TitleUrl)))
					{
						IsTitleLink = false;
					}
					if (ServerUrl.CompatibilityLevel == 14)
					{
						if (Height.IsEmpty || IsHeightPercentage)
						{
							base.Style.Add(HtmlTextWriterStyle.Height, "auto");
						}
						if (Width.IsEmpty || IsWidthPercentage)
						{
							base.Style.Add(HtmlTextWriterStyle.Width, "auto");
						}
						if (!IsFilterWebPart)
						{
							string text = string.Empty;
							if (Height.IsEmpty)
							{
								text += ";height:65px";
							}
							if (Width.IsEmpty)
							{
								text += ";width:200px";
							}
							if (text.Length > 0)
							{
								string text2 = "<div id=\"Throbber" + ClientID + "\" style=\"display:block" + text + "\"></div>";
								LiteralControl child = new LiteralControl(text2);
								Controls.Add(child);
							}
						}
					}
					else if (!IsFilterWebPart)
					{
						CssClass += "ms-bicwebpart-overflow ms-bicwebpart-minsize";
						if (Height.IsEmpty && !IsHeightPercentage)
						{
							base.Attributes.Add("rh", "auto");
							CssClass += " ms-bicwebpart-height";
						}
						if (Width.IsEmpty && !IsWidthPercentage)
						{
							base.Attributes.Add("rw", "auto");
							CssClass += " ms-bicwebpart-width";
						}
						Controls.Add(new LiteralControl(GetProgressIndicatorForLiteralControl(ClientID)));
					}
				}
			}
		}
		catch (Exception ex)
		{
			UpdateException(InternalHelper.GetString("WebPart.Exception.FailedToDisplay"), ex);
		}
		if (ServerUrl.CompatibilityLevel == 14)
		{
			ScriptDescriptors.Add(CreateScriptDescriptor());
			ScriptManager.GetCurrent(Page).RegisterScriptDescriptors(this);
		}
		if (_currentException != null)
		{
			base.Style.Remove(HtmlTextWriterStyle.Display);
		}
		writer.AddStyleAttribute(HtmlTextWriterStyle.Position, "relative");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		base.Render(writer);
		writer.RenderEndTag();
	}

	public static string GetProgressIndicatorForLiteralControl(string clientID)
	{
		return GetProgressIndicatorForLiteralControlHidden(clientID, hidden: false);
	}

	public static string GetProgressIndicatorForLiteralControlHidden(string clientID, bool hidden)
	{
		if (hidden)
		{
			return string.Format(CultureInfo.InvariantCulture, "<div id=\"{0}\" class=\"{1}\"></div>", new object[2]
			{
				"ProgressIndicatorDivFor_" + clientID,
				"ms-biwaitindicator-mainoff"
			});
		}
		return string.Format(CultureInfo.InvariantCulture, "<div id=\"{0}\" class=\"{1}\"></div>", new object[2]
		{
			"ProgressIndicatorDivFor_" + clientID,
			"ms-biwaitindicator-main"
		});
	}

	private ScriptControlDescriptor CreateScriptDescriptor()
	{
		ScriptControlDescriptor scriptControlDescriptor = null;
		scriptControlDescriptor = ((ServerUrl.CompatibilityLevel != 14) ? new PartScriptControlDescriptor("PPSMA.ClientWebPart", ClientID) : new ScriptControlDescriptor("PPSMA.ClientWebPart", ClientID));
		try
		{
			scriptControlDescriptor.AddScriptProperty("webPartTitle", string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(Title) }));
			if (base.Zone != null)
			{
				scriptControlDescriptor.AddScriptProperty("zoneId", string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(base.Zone.ClientID) }));
			}
			if (_currentException == null)
			{
				SPWeb web = SPContext.Current.Web;
				if (!SkipUIVersionRenderCheck && web != null && web.UIVersion < 4)
				{
					scriptControlDescriptor.AddScriptProperty("ignoreRender", "true");
				}
				else if (RepositoryLocation.IsNullOrEmpty(Location))
				{
					scriptControlDescriptor.AddScriptProperty("ignoreRender", "true");
				}
				else
				{
					if (_webPartManager != null && (_webPartManager.DisplayMode == WebPartManager.DesignDisplayMode || _webPartManager.DisplayMode == WebPartManager.EditDisplayMode || _webPartManager.DisplayMode == WebPartManager.ConnectDisplayMode || !string.IsNullOrEmpty(TitleUrl)))
					{
						IsTitleLink = false;
					}
					scriptControlDescriptor.AddScriptProperty("isFilterWebPart", IsFilterWebPart ? "true" : "false");
					string text = ((!string.IsNullOrEmpty(PageTitle)) ? PageTitle : Title);
					scriptControlDescriptor.AddScriptProperty("pageTitle", string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { SPHttpUtility.HtmlEncode(text) }));
					string text2 = ((DashboardLink != null) ? DashboardLink.OriginalString : string.Empty);
					scriptControlDescriptor.AddScriptProperty("dashboardLink", string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(text2) }));
					scriptControlDescriptor.AddScriptProperty("dynamicViewPage", string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { DynamicViewLocation }));
					if (ServerUrl.CompatibilityLevel > 14)
					{
						scriptControlDescriptor.AddScriptProperty("waitImageUri", string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { WaitImageLocation }));
					}
					scriptControlDescriptor.AddScriptProperty("officeExportPage", string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { OfficeExportLocation }));
					scriptControlDescriptor.AddScriptProperty("isTitleLink", IsTitleLink ? "true" : "false");
					scriptControlDescriptor.AddScriptProperty("isOpenInNewWindow", IsOpenInNewWindow ? "true" : "false");
					if (IsHeightPercentage)
					{
						scriptControlDescriptor.AddScriptProperty("heightMultiplier", (_percentageOfPageHeight.Value / 100.0).ToString(CultureInfo.InvariantCulture));
					}
					if (IsWidthPercentage)
					{
						scriptControlDescriptor.AddScriptProperty("widthMultiplier", (_percentageOfPageWidth.Value / 100.0).ToString(CultureInfo.InvariantCulture));
					}
				}
			}
			else
			{
				scriptControlDescriptor.AddScriptProperty("ignoreRender", "true");
			}
		}
		catch (Exception ex)
		{
			UpdateException(InternalHelper.GetString("WebPart.Exception.FailedToDisplay"), ex);
		}
		return scriptControlDescriptor;
	}

	protected void RenderErrorMessage(string errorMessage, string helpLinkText, string helpLinkUrl, HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		string value = ((ServerUrl.CompatibilityLevel == 14) ? string.Format(CultureInfo.InvariantCulture, "<div style=\"max-width:400px;\"><table class=\"ms-WPBody\" style=\"padding:0px;width:100%;\"><tr><td valign=\"top\" style=\"padding-left:4px;padding-right:4px;\"><img src=\"_layouts/{5}/images/FilterWarning.gif\" alt=\"{0}\" /></td><td width=\"100%\" style=\"padding-left:4px;padding-right:4px;\"><span>{1} <a href=\"{2}\" target=\"_blank\">{3}</a></span></td></tr></table></div>", InternalHelper.GetString("WebPart.Exception.FailedUIVersionErrorAltText"), errorMessage, helpLinkUrl, helpLinkText, ServerUrl.CompatibilityLevel) : string.Format(CultureInfo.InvariantCulture, "<div class=\"{4}\"><img src=\"_layouts/{6}/images/FilterWarning.gif\" alt=\"{0}\" class=\"{5}\"/><span class=\"{5}\">{1} <a href=\"{2}\" target=\"_blank\">{3}</a></span></div>", InternalHelper.GetString("WebPart.Exception.FailedUIVersionErrorAltText"), errorMessage, helpLinkUrl, helpLinkText, "ms-bicwebpart-errorhandler", "ms-bicwebpart-sideborders", ServerUrl.CompatibilityLevel));
		writer.Write(value);
	}

	protected void RenderLicensingError(HtmlTextWriter output)
	{
		uint num = 0u;
		num = SPContext.Current.Web.Language;
		if (num == 0)
		{
			num = 1033u;
		}
		string value = string.Format(CultureInfo.CurrentUICulture, SPUtility.GetLocalizedString("$Resources:core,RequiredUserLicenseMissingTitle;", (string)null, num), new object[1] { SPUtility.GetLocalizedString("$Resources:ppsma,SiteTemplate_PerformancePointServerName;", (string)null, num) });
		string localizedString = SPUtility.GetLocalizedString("$Resources:core,RequiredUserLicenseMissingDetails;", (string)null, num);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-attractMode-Background ms-biUnlicensedMessageContainer");
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-attractMode ms-biUnlicensedMessageTitle");
		output.AddAttribute(HtmlTextWriterAttribute.Title, value);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(value);
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Title, localizedString);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(localizedString);
		output.RenderEndTag();
		output.RenderEndTag();
	}

	private HtmlTable CreateMessageTable()
	{
		HtmlTable htmlTable = new HtmlTable();
		htmlTable.Height = "100%";
		htmlTable.Width = "100%";
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableCell.VAlign = "top";
		htmlTableCell.Attributes.Add("class", "ms-areaseparator");
		htmlTableCell.NoWrap = true;
		htmlTableCell.Controls.Add(CreateTitleTable());
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTable.Rows.Add(htmlTableRow);
		HtmlTableCell htmlTableCell2 = new HtmlTableCell();
		htmlTableCell2.Width = "100%";
		htmlTableCell2.VAlign = "top";
		htmlTableCell2.Style.Add(HtmlTextWriterStyle.Height, "2%");
		htmlTableCell2.Controls.Add(CreateDetailTable());
		HtmlTableRow htmlTableRow2 = new HtmlTableRow();
		htmlTableRow2.Cells.Add(htmlTableCell2);
		htmlTable.Rows.Add(htmlTableRow2);
		return htmlTable;
	}

	private HtmlGenericControl CreateMessageFragment()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		htmlGenericControl.Attributes["class"] = "ms-bicwebpart-filler";
		htmlGenericControl.Controls.Add(CreateTitleDiv());
		htmlGenericControl.Controls.Add(CreateTextDiv());
		return htmlGenericControl;
	}

	private HtmlTable CreateTitleTable()
	{
		HtmlTable htmlTable = new HtmlTable();
		htmlTable.CellPadding = 0;
		htmlTable.CellSpacing = 0;
		htmlTable.Border = 0;
		htmlTable.Style.Add(HtmlTextWriterStyle.BackgroundColor, "transparent");
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableCell.VAlign = "top";
		htmlTableCell.Attributes.Add("class", "ms-titlearea");
		htmlTableCell.InnerHtml = "&nbsp;";
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTable.Rows.Add(htmlTableRow);
		HtmlTableCell htmlTableCell2 = new HtmlTableCell();
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl();
		htmlGenericControl.Attributes.Add("class", "ms-pagetitle");
		htmlGenericControl.InnerHtml = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("ClientWebPart.SelectContentType"), new object[1] { ContentType });
		htmlTableCell2.Controls.Add(htmlGenericControl);
		HtmlTableRow htmlTableRow2 = new HtmlTableRow();
		htmlTableRow2.Cells.Add(htmlTableCell2);
		htmlTable.Rows.Add(htmlTableRow2);
		return htmlTable;
	}

	private HtmlGenericControl CreateTitleDiv()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl();
		htmlGenericControl2.Attributes.Add("class", "ms-pagetitle");
		htmlGenericControl2.InnerHtml = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("ClientWebPart.SelectContentType"), new object[1] { ContentType });
		htmlGenericControl.Controls.Add(htmlGenericControl2);
		return htmlGenericControl;
	}

	private HtmlTable CreateDetailTable()
	{
		HtmlTable htmlTable = new HtmlTable();
		htmlTable.Width = "100%";
		htmlTable.Border = 0;
		htmlTable.CellSpacing = 0;
		htmlTable.CellPadding = 0;
		htmlTable.Attributes.Add("class", "ms-propertysheet");
		HtmlTable htmlTable2 = new HtmlTable();
		htmlTable2.CellPadding = 0;
		htmlTable2.CellSpacing = 0;
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableCell.Align = "center";
		htmlTableCell.VAlign = "middle";
		htmlTableCell.Controls.Add(CreateTextTable());
		htmlTable2.Rows.Add(new HtmlTableRow());
		htmlTable2.Rows[0].Cells.Add(htmlTableCell);
		htmlTable.Rows.Add(new HtmlTableRow());
		HtmlTableCell htmlTableCell2 = new HtmlTableCell();
		htmlTableCell2.Controls.Add(htmlTable2);
		htmlTable.Rows[0].Cells.Add(htmlTableCell2);
		return htmlTable;
	}

	private HtmlTable CreateTextTable()
	{
		HtmlTable htmlTable = new HtmlTable();
		htmlTable.CellPadding = 0;
		htmlTable.CellSpacing = 0;
		htmlTable.Rows.Add(new HtmlTableRow());
		htmlTable.Rows.Add(new HtmlTableRow());
		htmlTable.Rows.Add(new HtmlTableRow());
		htmlTable.Rows.Add(new HtmlTableRow());
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableCell.Style.Add(HtmlTextWriterStyle.PaddingTop, "0px");
		htmlTableCell.Style.Add(HtmlTextWriterStyle.PaddingLeft, "20px");
		htmlTableCell.Style.Add(HtmlTextWriterStyle.PaddingRight, "20px");
		HtmlImage htmlImage = new HtmlImage();
		htmlImage.Src = ContentTypeImage;
		htmlImage.Alt = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("ClientWebPart.SelectContentType"), new object[1] { ContentType });
		htmlTableCell.Controls.Add(htmlImage);
		htmlTable.Rows[0].Cells.Add(htmlTableCell);
		HtmlTableCell htmlTableCell2 = new HtmlTableCell();
		htmlTableCell2.Style.Add(HtmlTextWriterStyle.TextAlign, "Left");
		htmlTableCell2.Controls.Add(CreateTextControl());
		htmlTableCell2.Controls.Add(CreateHyperlinkControl());
		htmlTable.Rows[0].Cells.Add(htmlTableCell2);
		htmlTable.Rows[1].Cells.Add(CreateBlankCell());
		htmlTable.Rows[2].Cells.Add(CreateSectionLineCell());
		htmlTable.Rows[3].Cells.Add(CreateBlankCell());
		return htmlTable;
	}

	private HtmlGenericControl CreateTextDiv()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		HtmlImage htmlImage = new HtmlImage();
		htmlImage.Src = ContentTypeImage;
		htmlImage.Alt = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("ClientWebPart.SelectContentType"), new object[1] { ContentType });
		htmlGenericControl.Controls.Add(htmlImage);
		htmlGenericControl.Controls.Add(CreateTextControl());
		htmlGenericControl.Controls.Add(CreateHyperlinkControl());
		return htmlGenericControl;
	}

	private HtmlGenericControl CreateTextControl()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
		htmlGenericControl.Attributes.Add("class", "ewr-dialog-font");
		string text = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("ClientWebPart.SelectContentTypeDescription1"), new object[1] { ContentType });
		string text2 = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("ClientWebPart.SelectContentTypeDescription2"), new object[1] { ContentType });
		htmlGenericControl.InnerHtml = string.Format(CultureInfo.InvariantCulture, "{0}<br /><br />{1}<br /><br />", new object[2] { text, text2 });
		return htmlGenericControl;
	}

	private HtmlGenericControl CreateHyperlinkControl()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
		htmlGenericControl.Attributes.Add("class", "ewr-dialog-font");
		HtmlAnchor htmlAnchor = new HtmlAnchor();
		htmlAnchor.HRef = "#";
		string value = string.Format(CultureInfo.InvariantCulture, "javascript:MSOTlPn_ShowToolPane2('Edit','{0}');", new object[1] { UniqueID });
		htmlAnchor.Attributes.Add("onclick", value);
		htmlAnchor.Attributes.Add("class", "hyperlink");
		htmlAnchor.InnerHtml = InternalHelper.GetString("ClientWebPart.OpenToolPane");
		htmlGenericControl.Controls.Add(htmlAnchor);
		return htmlGenericControl;
	}

	private static HtmlTableCell CreateBlankCell()
	{
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableCell.ColSpan = 2;
		htmlTableCell.Style.Add(HtmlTextWriterStyle.Height, "1px");
		HtmlImage htmlImage = new HtmlImage();
		htmlImage.Src = "/_layouts/images/blank.gif";
		htmlImage.Width = 1;
		htmlImage.Height = 8;
		htmlImage.Alt = "";
		htmlTableCell.Controls.Add(htmlImage);
		return htmlTableCell;
	}

	private static HtmlTableCell CreateSectionLineCell()
	{
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableCell.Attributes.Add("class", "ms-sectionline");
		htmlTableCell.ColSpan = 2;
		htmlTableCell.Style.Add(HtmlTextWriterStyle.Height, "1px");
		HtmlImage htmlImage = new HtmlImage();
		htmlImage.Src = "/_layouts/images/blank.gif";
		htmlImage.Width = 1;
		htmlImage.Height = 1;
		htmlImage.Alt = "";
		htmlTableCell.Controls.Add(htmlImage);
		return htmlTableCell;
	}

	public void Initialize(string id, string clientId, object configuration)
	{
		_isAjaxRender = true;
		_ajaxId = id;
		_ajaxClientId = clientId;
		LoadConfiguration(configuration);
	}

	public virtual void LoadConfiguration(object configuration)
	{
		Configuration = configuration;
		LocationUrl = (string)configuration;
	}

	private void SetAllParameters()
	{
		if (!_location.IsValid())
		{
			return;
		}
		try
		{
			SetParameters();
		}
		catch (Exception ex)
		{
			if (_isLoadComplete)
			{
				Logger.Error((object)"Failed to SetParameters", ex);
			}
		}
	}

	public virtual object SaveConfiguration()
	{
		Configuration = LocationUrl;
		return Configuration;
	}

	public virtual void LoadProviderSelections(Dictionary<string, List<string>> selections)
	{
		ProviderParameterSelections = selections;
	}

	public virtual Dictionary<string, List<string>> SaveProviderParameterSelections()
	{
		return ProviderParameterSelections;
	}

	public void LoadClientViewState(Dictionary<string, string> viewState)
	{
		ClientViewState = viewState;
	}

	public Dictionary<string, string> SaveClientViewState()
	{
		return ClientViewState;
	}

	public void LoadLegacyFilterSelections(string consumerInputs)
	{
		if (!string.IsNullOrEmpty(consumerInputs))
		{
			LegacyFilterSelections = JsonExtensions.FromJson<IList<BIData>>(consumerInputs);
		}
	}

	public string SerializeLegacyFilterSelectionsToJson()
	{
		return JsonExtensions.ToJson((object)LegacyFilterSelections);
	}

	public virtual void OnInitProvider()
	{
	}

	public virtual void OnInitContent()
	{
		if (_currentException == null)
		{
			GetDataRequest();
		}
	}

	public virtual void OnPreRenderContent()
	{
		if (IsHeightPercentage || IsWidthPercentage)
		{
			base.Style.Add(HtmlTextWriterStyle.Display, "none");
		}
	}

	public void RenderContent(HtmlTextWriter htmlTextWriter, StringWriter scriptStringWriter, Unit availableHeight, Unit availableWidth, out string htmlDomElementId)
	{
		htmlDomElementId = ClientID;
		if (_currentException == null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			HtmlTextWriter htmlTextWriter2 = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			try
			{
				RenderContentInternal(htmlTextWriter2, scriptStringWriter, availableHeight, availableWidth);
				htmlTextWriter.Write(stringBuilder.ToString());
				return;
			}
			catch (Exception ex)
			{
				UpdateException(ex.Message);
				_messagePanel.Page = new Page();
				_messagePanel.RenderControl(htmlTextWriter);
				return;
			}
		}
		_messagePanel.Page = new Page();
		_messagePanel.RenderControl(htmlTextWriter);
	}

	protected abstract void RenderContentInternal(HtmlTextWriter htmlTextWriter, StringWriter scriptStringWriter, Unit availableHeight, Unit availableWidth);

	public IEnumerable<ScriptDescriptor> GetScriptDescriptors()
	{
		return ScriptDescriptors;
	}

	public IEnumerable<ScriptReference> GetScriptReferences()
	{
		return ScriptReferences;
	}

	public void GetResultData(BIDataResultCallback callback, ReadOnlyCollection<BIDataRequest> dataRequest, bool isLegacyConnection)
	{
		List<BIDataResult> list = new List<BIDataResult>();
		foreach (BIDataRequest request in dataRequest)
		{
			List<BIProviderParameter> providerParameters = _providerParameters;
			Predicate<BIProviderParameter> match = (BIProviderParameter p) => p.Id == request.ProviderParameterName;
			if (providerParameters.Find(match) != null)
			{
				DataTable providerParameterSelectedValues = GetProviderParameterSelectedValues(request.ProviderParameterName);
				if (providerParameterSelectedValues != null)
				{
					DataTable dataTable = ProcessDataRequest(providerParameterSelectedValues, request);
					dataTable.TableName = request.ProviderParameterName;
					list.Add(new BIDataResult(request.MappingId, dataTable, dataValidated: true));
					SetInUseProviderParameterNames(request.ProviderParameterName);
				}
			}
		}
		callback(new ReadOnlyCollection<BIDataResult>(list));
	}

	protected virtual DataTable ProcessDataRequest(DataTable parameterValues, BIDataRequest request)
	{
		return parameterValues;
	}

	protected void SetProviderParameters(List<BIProviderParameter> providerParameters)
	{
		_providerParameters = providerParameters;
	}

	protected DataTable GetProviderParameterSelectedValues(string parameterName)
	{
		return _providerValues.Find((DataTable table) => table.TableName == parameterName);
	}

	protected void SetInUseProviderParameterNames(string parameterName)
	{
		if (!_inUseProviderParameters.Contains(parameterName))
		{
			_inUseProviderParameters.Add(parameterName);
		}
	}

	protected void SetProviderParameterSelectedValues(DataTable providerParameterSelectionsTable, string keyColumnName)
	{
		int num = _providerValues.FindIndex((DataTable table) => table.TableName == providerParameterSelectionsTable.TableName);
		if (num < 0)
		{
			_providerValues.Add(providerParameterSelectionsTable);
		}
		else
		{
			_providerValues[num] = providerParameterSelectionsTable;
		}
		UpdateProviderParameterSelections(providerParameterSelectionsTable, keyColumnName);
	}

	protected void UpdateProviderParameterSelections(DataTable providerParametersSelectionsTable, string keyColumnName)
	{
		List<string> list = new List<string>(providerParametersSelectionsTable.Rows.Count);
		int ordinal = providerParametersSelectionsTable.Columns[keyColumnName].Ordinal;
		for (int i = 0; i < providerParametersSelectionsTable.Rows.Count; i++)
		{
			list.Add(providerParametersSelectionsTable.Rows[i][ordinal].ToString());
		}
		ProviderParameterSelections[providerParametersSelectionsTable.TableName] = list;
	}

	private void GetDataRequest()
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		foreach (IBIDataProvider biDataProvider in _biDataProviders)
		{
			try
			{
				biDataProvider.GetData(BIDataProvider_GetData);
			}
			catch (Exception ex)
			{
				if (!(biDataProvider is TransformableBIDataProviderTransformer { Provider: not null } transformableBIDataProviderTransformer) || string.IsNullOrEmpty(transformableBIDataProviderTransformer.Provider.TransformableDataProviderTitle))
				{
					string errorMessage = InternalHelper.GetString("WebPart.Exception.FailedToGetUnspecifiedParameterValues");
					UpdateException(errorMessage, ex);
				}
				else
				{
					string errorMessage = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("WebPart.Exception.FailedToGetParameterValuesFrom"), new object[1] { transformableBIDataProviderTransformer.Provider.TransformableDataProviderTitle });
					UpdateException(errorMessage);
				}
			}
		}
		foreach (IFilterValues filterValue in _filterValues)
		{
			try
			{
				BIData val = new BIData(filterValue.ParameterName, filterValue.ParameterName, filterValue.ParameterName, true);
				if (filterValue.ParameterValues != null)
				{
					foreach (string parameterValue in filterValue.ParameterValues)
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary[filterValue.ParameterName] = parameterValue;
						val.ProviderValues.Add(dictionary);
					}
				}
				LegacyFilterSelections.Add(val);
			}
			catch (Exception ex2)
			{
				string errorMessage2 = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("WebPart.Exception.FailedToGetParameter"), new object[1] { filterValue.ParameterName });
				UpdateException(errorMessage2, ex2);
			}
		}
		foreach (IWebPartParameters webPartParameter in _webPartParameters)
		{
			try
			{
				webPartParameter.GetParametersData(WebPartParameters_GetData);
			}
			catch (Exception ex3)
			{
				UpdateException(InternalHelper.GetString("WebPart.Exception.FailedToRetrieveIWebPartParameters"), ex3);
				break;
			}
		}
	}

	protected void AddProvider(IBIDataProvider biDataProvider)
	{
		if (biDataProvider != null && !_biDataProviders.Contains(biDataProvider))
		{
			_biDataProviders.Add(biDataProvider);
			biDataProvider.SetConsumerParameters(new ReadOnlyCollection<BIConsumerParameter>(BiConsumerParameters));
		}
	}

	private void BIDataProvider_GetData(ReadOnlyCollection<BIData> dataCollection)
	{
		IListOfTExtensions.AddRange<BIData>(FilterSelections, (IList<BIData>)dataCollection);
		ClientViewState["FilterSelections"] = JsonExtensions.ToJson((object)dataCollection);
	}

	protected void SetConsumerParameters(List<BIConsumerParameter> consumerParameters)
	{
		_biConsumerParameters = consumerParameters;
	}

	[CLSCompliant(false)]
	protected void AddProvider(IFilterValues value)
	{
		if (value != null)
		{
			_filterValues.Add(value);
			value.SetConsumerParameters(new ReadOnlyCollection<ConsumerParameter>(_consumerParameters));
		}
	}

	[CLSCompliant(false)]
	protected void SetConsumerParameters(List<ConsumerParameter> consumerParameters)
	{
		_consumerParameters = consumerParameters;
	}

	protected void AddProvider(IWebPartParameters webPartParameter)
	{
		if (webPartParameter != null)
		{
			_webPartParameters.Add(webPartParameter);
			webPartParameter.SetConsumerSchema(_schema);
		}
	}

	protected void SetConsumerParameters(PropertyDescriptorCollection consumerParameters)
	{
		_schema = consumerParameters;
	}

	protected void WebPartParameters_GetData(IDictionary parametersData)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (parametersData == null)
		{
			return;
		}
		foreach (object key in parametersData.Keys)
		{
			string text = (string)key;
			BIData val = new BIData(text, text, text, true);
			if (parametersData[key] != null)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary[text] = parametersData[key];
				val.ProviderValues.Add(dictionary);
			}
			LegacyFilterSelections.Add(val);
		}
	}

	protected void AddCss(string cssRelativePath)
	{
		if (ServerUrl.CompatibilityLevel > 14)
		{
			CssRegistration.Register(cssRelativePath);
		}
		else
		{
			CssRegistration.Register(ServerUrl.WebSiteResourcesItemUri(cssRelativePath).OriginalString);
		}
	}

	protected void AddScript(ScriptDependency scriptDependency)
	{
		if (ServerUrl.CompatibilityLevel == 14)
		{
			InternalHelper.AddScript(Page, ((ScriptDependency)(ref scriptDependency)).ScriptLocation, typeof(ScriptDependency).Assembly.FullName);
		}
	}

	private void RegisterGlobalSettings()
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		if (ServerUrl.CompatibilityLevel == 14)
		{
			stringWriter.WriteLine(string.Concat("var g_resFolder=\"", ResourcePath, "\";"));
		}
		else
		{
			stringWriter.WriteLine("var g_resFolder=\"" + ServerUrl.Images + "\";");
			stringWriter.WriteLine("var g_ppsWebParts=\"" + ServerUrl.Resources + "\";");
		}
		stringWriter.WriteLine("var g_decompTreePage=\"" + ServerUrl.DecompTreePage + "\";");
		stringWriter.WriteLine("var g_drillThroughPage=\"" + ServerUrl.DrillThroughPage + "\";");
		stringWriter.WriteLine("var g_descriptionTag =\"" + InternalHelper.GetString("ScorecardCtrl.DescriptionTag") + "\";");
		stringWriter.WriteLine("var g_valueTag =\"" + InternalHelper.GetString("ScorecardCtrl.ValueTag") + "\";");
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "GlobalSettings", stringWriter.ToString());
	}

	protected virtual void SetThreadCultures()
	{
		ServerConnectionManager.SetThreadCultures();
	}

	public override EditorPartCollection CreateEditorParts()
	{
		List<EditorPart> list = new List<EditorPart>();
		EditorPart editorPart = new ClientEditorPart(ContentType, RetrieveItem);
		editorPart.ID = ID + "_clientEditorPart";
		list.Add(editorPart);
		EditorPartCollection existingEditorParts = base.CreateEditorParts();
		return new EditorPartCollection(existingEditorParts, list);
	}

	public void ApplyClientConnectionManagerRecord(ClientConnectionManagerRecord clientConnectionManagerRecord)
	{
		_clientConnectionManagerRecord = clientConnectionManagerRecord;
	}
}
