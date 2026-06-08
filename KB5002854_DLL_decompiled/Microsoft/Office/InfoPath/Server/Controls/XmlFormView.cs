using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Controls.WebUI;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.DocumentLifetime.PartToPartScript;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.InfoPath.Server.Controls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(XmlFormViewDesigner))]
[MdsCompliant(IsCompliant = false)]
[ParseChildren(true)]
[ToolboxData("<{0}:XmlFormView runat=\"server\" width=\"100%\" height=\"250px\"></{0}:XmlFormView>")]
public class XmlFormView : WebPart, INamingContainer
{
	public enum EditingState
	{
		Init,
		Editing,
		Closed
	}

	public enum SubmitState
	{
		None,
		Success,
		Error
	}

	private enum RenderErrorMode
	{
		Normal,
		IgnoreDocument
	}

	internal delegate Document NewEditingSessionHandler(SPSite contextSite, FormServerPageQueryParameters queryParameters, bool isFormServerProperlyConfigured, out bool renderSessionStateError);

	internal delegate void RenderWaitUIHandler(SPSite contextSite, string pageLanguage, string pageTitle);

	[Flags]
	private enum ControlStage
	{
		None = 0,
		BeforeInit = 1,
		BeforeDataBind = 2,
		BeforeRender = 4,
		AfterRender = 8
	}

	internal const string DefaultFormId = "FormControl";

	private const string _idPrefix = "_IPF";

	private const string _infoPathDetectionResultFieldID = "ipDetectionID";

	private const string _infoPathDetectionResultFound = "ipfound";

	private const string _infoPathDetectionResultMissing = "ipmissing";

	private const string _onloadScriptKey = "_InfoPathOnLoadOverall";

	private const string ScriptsAllLoaded = "_InfoPathAllScriptsLoaded";

	private const string ScriptsCoreLoaded = "_InfoPathCoreJs";

	private const string ScriptsIntlCoreLoaded = "_InfoPathIntlCoreJs";

	private Document _document;

	private bool _propertiesChanged;

	private string _xsnLocation;

	private string _xmlLocation;

	private string _defaultView;

	private SubmitBehavior _submitBehavior;

	private Uri _dataConnectionBaseUri;

	private bool _ignorePostBackDataOnInit;

	private string _saveLocation;

	private bool _saveLocationChanged;

	private List<string> _options;

	private string _rawOptions;

	private bool _optionsChanged;

	private EditingState _editingStatus;

	private bool _listItemEditingMode;

	private bool _listItemDisplayPage;

	private bool _listIsFullPageForm;

	private ErrorPageRenderer _errorPageRenderer;

	private bool _missingSessionState;

	private bool _cssRendered;

	private EventLogStart _eventLogStart;

	private UserMessages.ShowDialogServerMessage _showDialogServerMessage;

	private bool _showHeader = true;

	private bool _showHeaderChanged;

	private bool _showFooter = true;

	private bool _showFooterChanged;

	private bool _disableControl;

	private bool? _isUserLicensedForIPFS = null;

	private bool _moreThenOneControlOnPage;

	private bool _pendingClose;

	private bool _postbackFromCookieDetection;

	private FormServerPageQueryParameters _queryParameters;

	private SPSite _contextSite;

	private bool _printWindow;

	private bool _dataBindCalled;

	internal bool? _isHostedByNonIpfsAspxPage;

	private BrowserFormWebPart _parentWebPart;

	private Toolbar _toolbar;

	private string _formId;

	private bool _renderSessionsStateError;

	private PartToPartScript _postLoadScript;

	private IDictionary _postDataBindData;

	private Dictionary<string, string> _previouslySentData;

	private List<RowCallback> _postDataBindCallbacks;

	private ControlStage _controlStage;

	private static string _onloadScript = "\r\nfunction _InfoPath() {{}}\r\n_InfoPath.LayoutsRoot = \"{1}\";\r\n_InfoPath.iCurrentFormIndex = 0;\r\n_InfoPath.isLicensed = true;\r\n_InfoPath.arrForms = new Array();\r\nvar g_objSnippetTree = new Array();\r\nvar g_arrStructuralEditingContextMenu = new Array();\r\n\r\n_InfoPath.GetFirstControl = function()\r\n{{\r\n\treturn _InfoPath.arrForms[0];\r\n}}\r\n\r\n_InfoPath.OnUnLoad = function()\r\n{{\r\n\tvar intLength = _InfoPath.arrForms.length;\r\n\tfor(var i = 0; i < intLength; i++)\r\n\t{{\r\n\t\tvar objForm = _InfoPath.arrForms[i];\r\n\t\tif (objForm != null)\r\n\t\t{{\r\n\t\t\tobjForm.OnUnLoad(objForm.strFormId);\r\n\t\t}}\r\n\t}}\r\n}}\r\n\r\n_InfoPath.ScriptRegistered = function(strId)\r\n{{\r\n\tvar fUnloadedItems = false;\r\n\tvar intLength = _InfoPath.arrForms.length;\r\n\tfor(var i = 0; i < intLength; i++)\r\n\t{{\r\n\t\tvar objForm = _InfoPath.arrForms[i];\r\n\t\tif (objForm != null && objForm.strFormId == strId)\r\n\t\t{{\r\n\t\t\tobjForm.fJSLoaded = true;\r\n\t\t}}\r\n\t\telse if (objForm == null || objForm.fJSLoaded != true)\r\n\t\t{{\r\n\t\t\t// Not all of the JS for all of the forms has been loaded yet.\r\n\t\t\tfUnloadedItems = true;\r\n\t\t}}\r\n\t}}\r\n\r\n\tif (fUnloadedItems == false)\r\n\t{{\r\n\t\t_InfoPath.OnLoad();\r\n\t}}\r\n}}\r\n\r\n_InfoPath.SnippetLoaded = function(strId)\r\n{{\r\n\tvar fUnloadedItems = false;\r\n\tvar intLength = _InfoPath.arrForms.length;\r\n\tfor(var i = 0; i < intLength; i++)\r\n\t{{\r\n\t\tvar objForm = _InfoPath.arrForms[i];\r\n\t\tif (objForm != null && objForm.strFormId == strId)\r\n\t\t{{\r\n\t\t\tobjForm.fSnippetLoaded = true;\r\n\t\t}}\r\n\t\telse if (objForm == null || objForm.fSnippetLoaded != true)\r\n\t\t{{\r\n\t\t\t// Not all of the JS for all of the forms has been loaded yet.\r\n\t\t\tfUnloadedItems = true;\r\n\t\t}}\r\n\t}}\r\n\r\n\tvar strCurrentFormDataName = \"g_objCurrentFormData_\" + strId;\r\n\tExecuteOrDelayUntilScriptLoaded(function(){{_InfoPath.CurrentFormDataLoaded(strId);}}, strCurrentFormDataName);\r\n}}\r\n\r\n_InfoPath.CurrentFormDataLoaded = function(strId)\r\n{{\r\n\tvar fUnloadedItems = false;\r\n\tvar intLength = _InfoPath.arrForms.length;\r\n\tfor(var i = 0; i < intLength; i++)\r\n\t{{\r\n\t\tvar objForm = _InfoPath.arrForms[i];\r\n\t\tif (objForm != null && objForm.strFormId == strId)\r\n\t\t{{\r\n\t\t\tobjForm.fCurrentFormDataLoaded = true;\r\n\t\t}}\r\n\t\telse if (objForm == null || objForm.fCurrentFormDataLoaded != true)\r\n\t\t{{\r\n\t\t\t// Not all of the JS for all of the forms has been loaded yet.\r\n\t\t\tfUnloadedItems = true;\r\n\t\t}}\r\n\t}}\r\n\r\n\tif (fUnloadedItems == false)\r\n\t{{\r\n\t\tExecuteOrDelayUntilScriptLoaded(_InfoPath.LoadForms, \"{0}\");\r\n\t}}\r\n}}\r\n\r\n_InfoPath.LoadForms = function()\r\n{{\r\n\tvar intLength = _InfoPath.arrForms.length;\r\n\r\n\tfor (var i = 0; i < intLength; i++)\r\n\t{{\r\n\t\tvar objForm = _InfoPath.arrForms[i];\r\n\t\tif (objForm != null)\r\n\t\t{{\r\n\t\t\tGlobalFormData.Get(objForm.strFormId).intFormId = i;\r\n\t\t\tobjForm.InitializeData();\r\n\t\t}}\r\n\t}}\r\n\tfor (var i = 0; i < intLength; i++)\r\n\t{{\r\n\t\tvar objForm = _InfoPath.arrForms[i];\r\n\t\tif (objForm != null)\r\n\t\t{{\r\n\t\t\tif (!objForm.OnLoad())\r\n\t\t\t{{\r\n\t\t\t\t// We are navigating to a URL because we cannot detect the cookies in PostbackBody_VerifyCookiesEnabled.\r\n\t\t\t\treturn;\r\n\t\t\t}}\r\n\t\t}}\r\n\t}}\r\n\r\n\tView.PostbackComplete2();\r\n\tCanary.Initialize();\r\n}}\r\n\r\n_InfoPath.OnClick = function()\r\n{{\r\n\tif (_InfoPath.functionOldOnClick != null)\r\n\t{{\r\n\t\t_InfoPath.functionOldOnClick();\r\n\t}}\r\n\tBody.OnClick();\r\n}}\r\n\r\n\r\n_InfoPath.OnLoad = function() \r\n{{\r\n\tAttachEvent('click', _InfoPath.OnClick, document.body);\r\n\tAttachEvent('unload', _InfoPath.OnUnLoad, window);\r\n}}\r\n\r\n_InfoPath.PostbackBodyOnLoad = function(strFormId)\r\n{{\r\n\tvar spBodyOnLoadCalledBackup = _spBodyOnLoadCalled;\r\n\ttry\r\n\t{{\r\n\t\tif (!CurrentFormData.IsHosted(strFormId))\r\n\t\t{{\r\n\t\t\t_spBodyOnLoadCalled = true;\r\n\t\t}}\r\n\t\tPostbackBody.OnLoad(strFormId);\r\n\t}}\r\n\tfinally\r\n\t{{\r\n\t\t_spBodyOnLoadCalled = spBodyOnLoadCalledBackup;\r\n\t}}\r\n}};\r\n";

	private bool _appCompatModeChecked;

	internal static readonly Guid InfoPathTelemetryKillSwitch = new Guid("c8a5b837-fedd-4456-a056-00efab48c8c0");

	private string EditingStateFieldId => FormID + "__es";

	private string DefaultViewId => FormID + "__dv";

	private string InfoPathContinueLoadingId => FormID + "_InfoPathContinueLoading";

	private static string ContextControlCountId => "__ifctCount";

	private string XmlFormViewId => FormID + "__XmlFormView";

	private static string LastSelectionFieldID => "__LastSelection";

	private static string PerformSentinelDetection => "__PerformSentinelDetection";

	private static string CookieSentinel => "_InfoPath_Sentinel";

	private string ViewFormFieldId => FormID + "__ViewContainer";

	private string PostbackFieldId => FormID + "__PostbackCounter";

	internal string SerializationFieldID => FormID + "__EventLog";

	private static string PrintSerializationFieldID => "__EventLog";

	private string BrowserFormViewTopSpan => FormID + "__BrowserFormTopLevelSpan";

	private bool Designing
	{
		get
		{
			if (_parentWebPart != null)
			{
				if (!_parentWebPart.Designing)
				{
					return base.DesignMode;
				}
				return true;
			}
			return base.DesignMode;
		}
	}

	[InfoPathCategory(InfoPathResourceManager.Ids.XmlFormViewDesignCategoryFeatures)]
	[InfoPathDescription(InfoPathResourceManager.Ids.XmlFormViewDesignShowHeaderDescription)]
	[Personalizable]
	[WebBrowsable(true)]
	public bool ShowHeader
	{
		get
		{
			if (Designing)
			{
				return _showHeader;
			}
			if (_document != null)
			{
				_showHeader = _document.HostInformation.ShowHeader;
				return _showHeader;
			}
			return true;
		}
		set
		{
			if (Designing)
			{
				_showHeader = value;
				return;
			}
			IfDocumentNotInStageThrowInfoPathException(ControlStage.BeforeInit | ControlStage.BeforeDataBind, InfoPathResourceManager.Ids.ShowHeaderCannotBeModified);
			if (_document == null)
			{
				_showHeaderChanged = true;
				_showHeader = value;
			}
			else
			{
				_showHeaderChanged = false;
				_document.HostInformation.ShowHeader = value;
			}
		}
	}

	[InfoPathCategory(InfoPathResourceManager.Ids.XmlFormViewDesignCategoryFeatures)]
	[InfoPathDescription(InfoPathResourceManager.Ids.XmlFormViewDesignShowFooterDescription)]
	[Personalizable]
	[WebBrowsable(true)]
	public bool ShowFooter
	{
		get
		{
			if (Designing)
			{
				return _showFooter;
			}
			if (_document != null)
			{
				_showFooter = _document.HostInformation.ShowFooter;
				return _showFooter;
			}
			return true;
		}
		set
		{
			if (Designing)
			{
				_showFooter = value;
				return;
			}
			IfDocumentNotInStageThrowInfoPathException(ControlStage.BeforeInit | ControlStage.BeforeDataBind, InfoPathResourceManager.Ids.ShowFooterCannotBeModified);
			if (_document == null)
			{
				_showFooterChanged = true;
				_showFooter = value;
			}
			else
			{
				_showFooterChanged = false;
				_document.HostInformation.ShowFooter = value;
			}
		}
	}

	private SPSite ContextSite
	{
		get
		{
			if (_contextSite == null)
			{
				_contextSite = SiteAndWebCache.Fetch().EnsureRequestSite(InfoPathResourceManager.Ids.ErrorRequestSiteMissing);
			}
			return _contextSite;
		}
	}

	public bool PrintWindow
	{
		get
		{
			return _printWindow;
		}
		set
		{
			_printWindow = value;
		}
	}

	internal FormServerPageQueryParameters QueryParameters
	{
		get
		{
			return _queryParameters;
		}
		set
		{
			_queryParameters = value;
			if (!string.IsNullOrEmpty(_queryParameters.XmlLocation))
			{
				XmlLocation = _queryParameters.XmlLocation;
			}
			if (!string.IsNullOrEmpty(_queryParameters.XsnLocation))
			{
				XsnLocation = _queryParameters.XsnLocation;
			}
			if (!string.IsNullOrEmpty(_queryParameters.SaveLocation))
			{
				SaveLocation = _queryParameters.SaveLocation;
			}
			if (!string.IsNullOrEmpty(_queryParameters.DefaultView))
			{
				DefaultView = _queryParameters.DefaultView;
			}
			if (_queryParameters.Options.Count > 0)
			{
				OptionsInternal = _queryParameters.Options;
			}
			if (_queryParameters.ReadOnlyView)
			{
				_printWindow = true;
			}
		}
	}

	private bool IsHostedByNonIpfsAspxPage
	{
		get
		{
			if (!_isHostedByNonIpfsAspxPage.HasValue)
			{
				if (!(Page is IXmlFormViewHost))
				{
					_isHostedByNonIpfsAspxPage = true;
				}
				else
				{
					_isHostedByNonIpfsAspxPage = false;
				}
			}
			return _isHostedByNonIpfsAspxPage.Value;
		}
	}

	[InfoPathCategory(InfoPathResourceManager.Ids.XmlFormViewDesignCategoryFeatures)]
	[InfoPathDescription(InfoPathResourceManager.Ids.XmlFormViewDesignEditingStatusDescription)]
	[Personalizable]
	[WebBrowsable(true)]
	public EditingState EditingStatus
	{
		get
		{
			return _editingStatus;
		}
		set
		{
			IfDocumentNotInStageThrowInfoPathException(ControlStage.BeforeInit | ControlStage.BeforeDataBind, InfoPathResourceManager.Ids.EditingStatusCannotBeModified);
			if ((_controlStage & ControlStage.BeforeDataBind) != ControlStage.None && _editingStatus == EditingState.Editing && value != EditingState.Editing)
			{
				throw new InfoPathException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.XmlFormViewEditingStatusCannotBeModified));
			}
			_propertiesChanged = _propertiesChanged || _editingStatus != value;
			_editingStatus = value;
		}
	}

	[Browsable(false)]
	public SubmitState SubmitStatus
	{
		get
		{
			if (Designing)
			{
				return SubmitState.None;
			}
			IfDocumentNotInStageThrowInfoPathException(ControlStage.BeforeRender, InfoPathResourceManager.Ids.SubmitStatusCannotGet);
			if (_document == null)
			{
				return SubmitState.None;
			}
			return _document.SubmitStatus;
		}
	}

	[InfoPathCategory(InfoPathResourceManager.Ids.XmlFormViewDesignCategoryFeatures)]
	[InfoPathDescription(InfoPathResourceManager.Ids.XmlFormViewDesignXsnLocationDescription)]
	[Personalizable]
	[WebBrowsable(true)]
	public string XsnLocation
	{
		get
		{
			if (_xsnLocation != null)
			{
				return _xsnLocation;
			}
			return string.Empty;
		}
		set
		{
			if (Designing)
			{
				_xsnLocation = value;
				return;
			}
			IfDocumentNotInStageThrowInfoPathException(ControlStage.BeforeInit | ControlStage.BeforeDataBind, InfoPathResourceManager.Ids.XsnLocationCannotBeModified);
			_propertiesChanged = _propertiesChanged || XsnLocation != value;
			_xsnLocation = value;
		}
	}

	[InfoPathCategory(InfoPathResourceManager.Ids.XmlFormViewDesignCategoryFeatures)]
	[InfoPathDescription(InfoPathResourceManager.Ids.XmlFormViewDesignDefaultViewDescription)]
	[Personalizable]
	[WebBrowsable(true)]
	public string DefaultView
	{
		get
		{
			if (_defaultView != null)
			{
				return _defaultView;
			}
			return string.Empty;
		}
		set
		{
			if (Designing)
			{
				_defaultView = value;
				return;
			}
			IfDocumentNotInStageThrowInfoPathException(ControlStage.BeforeInit | ControlStage.BeforeDataBind, InfoPathResourceManager.Ids.DefaultViewCannotBeModified);
			_defaultView = value;
		}
	}

	internal SubmitBehavior SubmitBehavior
	{
		get
		{
			return _submitBehavior;
		}
		set
		{
			_submitBehavior = value;
			if (_document != null)
			{
				OverrideDocumentOnAfterSubmit(_document);
			}
		}
	}

	[Browsable(false)]
	public Uri DataConnectionBaseUrl
	{
		get
		{
			return _dataConnectionBaseUri;
		}
		set
		{
			IfDocumentNotInStageThrowInfoPathException(ControlStage.BeforeInit | ControlStage.BeforeDataBind, InfoPathResourceManager.Ids.DataConnectionBaseUriCannotBeModified);
			if ((value != null && !value.IsAbsoluteUri) || value.IsFile || value.IsUnc)
			{
				string errorMessage = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.RelativeQueryBaseUriMustBeAbsolute));
				throw new InfoPathException(errorMessage);
			}
			_dataConnectionBaseUri = value;
		}
	}

	[InfoPathCategory(InfoPathResourceManager.Ids.XmlFormViewDesignCategoryFeatures)]
	[InfoPathDescription(InfoPathResourceManager.Ids.XmlFormViewDesignXmlLocationDescription)]
	[Personalizable]
	[WebBrowsable(true)]
	public string XmlLocation
	{
		get
		{
			if (_xmlLocation != null)
			{
				return _xmlLocation;
			}
			return string.Empty;
		}
		set
		{
			if (Designing)
			{
				_xmlLocation = value;
				return;
			}
			IfDocumentNotInStageThrowInfoPathException(ControlStage.BeforeInit | ControlStage.BeforeDataBind, InfoPathResourceManager.Ids.XmlLocationCannotBeModified);
			_propertiesChanged = _propertiesChanged || _xmlLocation != value;
			_xmlLocation = value;
		}
	}

	[Browsable(false)]
	public XmlForm XmlForm
	{
		get
		{
			if (Designing || EditingStatus == EditingState.Init)
			{
				return null;
			}
			if (_document == null)
			{
				using (new GlobalStorageContext(FormID))
				{
					if (Document.XmlForm is XmlFormHost { Document: not null } xmlFormHost && xmlFormHost.Document.CurrentSessionTerminated)
					{
						return null;
					}
					return Document.XmlForm;
				}
			}
			if (_document.CurrentSessionTerminated)
			{
				return null;
			}
			return (XmlForm)(object)_document.XmlFormHost;
		}
	}

	[InfoPathCategory(InfoPathResourceManager.Ids.XmlFormViewDesignCategoryFeatures)]
	[InfoPathDescription(InfoPathResourceManager.Ids.XmlFormViewDesignSaveLocationDescription)]
	[Personalizable]
	[WebBrowsable(true)]
	public string SaveLocation
	{
		get
		{
			if (_saveLocation != null)
			{
				return _saveLocation;
			}
			return string.Empty;
		}
		set
		{
			if (Designing)
			{
				_saveLocation = value;
				return;
			}
			IfDocumentNotInStageThrowInfoPathException(ControlStage.BeforeInit | ControlStage.BeforeDataBind, InfoPathResourceManager.Ids.SaveLocationCannotBeModified);
			_saveLocation = value;
			if (!string.IsNullOrEmpty(_saveLocation) && !_saveLocation.EndsWith("/", StringComparison.CurrentCulture))
			{
				_saveLocation += "/";
			}
			if (_document != null)
			{
				_saveLocationChanged = false;
				_document.SaveLocation = value;
			}
			else
			{
				_saveLocationChanged = true;
			}
		}
	}

	[InfoPathCategory(InfoPathResourceManager.Ids.XmlFormViewDesignCategoryFeatures)]
	[InfoPathDescription(InfoPathResourceManager.Ids.XmlFormViewDesignOptionsDescription)]
	[Personalizable]
	[WebBrowsable(true)]
	public string Options
	{
		get
		{
			return _rawOptions;
		}
		set
		{
			IfDocumentNotInStageThrowInfoPathException(ControlStage.BeforeInit | ControlStage.BeforeDataBind, InfoPathResourceManager.Ids.OptionsCannotBeModified);
			_rawOptions = value;
			if (_rawOptions != null)
			{
				string[] collection = _rawOptions.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				List<string> list = new List<string>();
				list.AddRange(collection);
				OptionsInternal = list;
			}
		}
	}

	internal List<string> OptionsInternal
	{
		get
		{
			return _options;
		}
		set
		{
			_options = value;
			if (_document != null)
			{
				_optionsChanged = false;
				_document.SetOptions(value);
			}
			else
			{
				_optionsChanged = true;
			}
		}
	}

	internal string ResetFormSolutionLocation
	{
		get
		{
			EventLogStart eventLogStartEvent = EventLogStartEvent;
			if (eventLogStartEvent != null && IsDocumentAbandoned(eventLogStartEvent) && !string.IsNullOrEmpty(eventLogStartEvent.UrlToNavigateOnClose))
			{
				return eventLogStartEvent.AbsoluteSolutionLocation;
			}
			return string.Empty;
		}
	}

	internal bool IgnorePostBackDataOnInit
	{
		get
		{
			return _ignorePostBackDataOnInit;
		}
		set
		{
			_ignorePostBackDataOnInit = value;
		}
	}

	internal bool DataBindCalled => _dataBindCalled;

	internal static string RequiredUserLicenseMissingMessage => string.Format(CultureInfo.CurrentUICulture, SPUtility.GetLocalizedString("$Resources:core,RequiredUserLicenseMissing", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), new object[1] { InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ApplicationName) });

	internal static string RequiredUserLicenseMissingTitle => string.Format(CultureInfo.CurrentUICulture, SPUtility.GetLocalizedString("$Resources:core,RequiredUserLicenseMissingTitle", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), new object[1] { InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ApplicationName) });

	internal static string RequiredUserLicenseMissingDetails => SPUtility.GetLocalizedString("$Resources:core,RequiredUserLicenseMissingDetails", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	private bool IsInsideBrowserForm => Parent is BrowserFormWebPart;

	private bool ProvidesWebPartData
	{
		get
		{
			if (_parentWebPart != null)
			{
				return _parentWebPart.ProvidesWebPartData;
			}
			return false;
		}
	}

	private bool ConsumesWebPartParameterData
	{
		get
		{
			if (_parentWebPart != null)
			{
				return _parentWebPart.ConsumesWebPartParameterData;
			}
			return false;
		}
	}

	private bool WebPartDetailsForm
	{
		get
		{
			if (_parentWebPart != null)
			{
				return _parentWebPart.UsesMasterDetailsConsumerWebPartConnection;
			}
			return false;
		}
	}

	private bool IsFormServerProperlyConfigured => !_missingSessionState;

	private EventLogStart EventLogStartEvent
	{
		get
		{
			if (_eventLogStart == null)
			{
				if (_printWindow && !_listItemEditingMode)
				{
					_eventLogStart = EventLogStart.ParseStartEventLogEntry(GetEventLogText(PrintSerializationFieldID));
				}
				else
				{
					_eventLogStart = EventLogStart.ParseStartEventLogEntry(GetEventLogText(SerializationFieldID));
				}
			}
			return _eventLogStart;
		}
	}

	internal bool DocumentLoaded => _document != null;

	internal string FormID
	{
		get
		{
			if (string.IsNullOrEmpty(_formId))
			{
				if (Parent == null)
				{
					ULS.SendTraceTag(1831876457u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "FormID cannot be queried before the XmlFormView control is parented.");
				}
				_formId = UniqueID.Replace('$', '_');
			}
			return _formId;
		}
	}

	internal string RibbonID
	{
		get
		{
			if (_parentWebPart != null)
			{
				return _parentWebPart.RibbonID;
			}
			return ID;
		}
	}

	internal bool ListItemEditingMode => _listItemEditingMode;

	internal bool ListItemDisplayPage => _listItemDisplayPage;

	internal bool IsFullPageForm => _listIsFullPageForm;

	internal bool ReadOnlyRendering { get; set; }

	internal bool IsDialogMode => Context.Request.QueryString["IsDlg"] != null;

	internal event NewEditingSessionHandler NewEditingSession;

	internal event RenderWaitUIHandler RenderWaitUI;

	public event EventHandler<InitializeEventArgs> Initialize;

	public event EventHandler Close;

	public event EventHandler<SubmitToHostEventArgs> SubmitToHost;

	public event EventHandler<NotifyHostEventArgs> NotifyHost;

	public XmlFormView()
	{
		IncrementControlCount();
		_controlStage = ControlStage.BeforeInit;
		_editingStatus = EditingState.Editing;
		_options = new List<string>();
		_xsnLocation = string.Empty;
		_xmlLocation = string.Empty;
		_saveLocation = string.Empty;
		_defaultView = string.Empty;
		_submitBehavior = SubmitBehavior.FormDefault;
	}

	internal XmlFormView(Solution solution, RemoteExecutionContext remoteExecutionContext)
	{
		_saveLocation = remoteExecutionContext.SaveLocation;
		_document = Document.LoadFromRemoteContext(remoteExecutionContext.NewDocument, remoteExecutionContext.EditingSessionId, solution, remoteExecutionContext.SerializedState, remoteExecutionContext.SerializedVersionState, remoteExecutionContext.InputParams, remoteExecutionContext.OpenParameters, remoteExecutionContext.AllowXmlEventPropagation, remoteExecutionContext.CalculationTimeoutMs, remoteExecutionContext.GetFlightedFeatures());
	}

	public override void Dispose()
	{
		base.Dispose();
		DecrementControlCount();
	}

	private void RejectAppCompatMode()
	{
		if (!_appCompatModeChecked)
		{
			if ((bool)Page.GetType().InvokeMember("AspCompatMode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetProperty, null, Page, null, CultureInfo.InvariantCulture))
			{
				_document = null;
				_options = null;
				_contextSite = null;
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.UnsupportedUseOfAspCompatMode);
			}
			_appCompatModeChecked = true;
		}
	}

	internal void DisableControl()
	{
		_disableControl = true;
		Visible = false;
	}

	private void ActionOnAvailableDocument(Action<Document> action)
	{
		Document document = _document;
		if (document == null && Document.XmlForm is XmlFormHost xmlFormHost)
		{
			document = xmlFormHost.Document;
		}
		if (document != null)
		{
			action(document);
		}
	}

	internal void DisableOnInitCalculations()
	{
		ActionOnAvailableDocument(delegate(Document document)
		{
			document.OnInitCalculationsAllowed = false;
		});
	}

	internal void EnableOnInitCalculations()
	{
		ActionOnAvailableDocument(delegate(Document document)
		{
			document.OnInitCalculationsAllowed = true;
		});
	}

	private void IncrementControlCount()
	{
		if (HttpContext.Current != null)
		{
			int controlCountFromContext = GetControlCountFromContext();
			controlCountFromContext++;
			if (controlCountFromContext > 1)
			{
				_moreThenOneControlOnPage = true;
			}
			HttpContext.Current.Items[ContextControlCountId] = controlCountFromContext;
		}
	}

	private void DecrementControlCount()
	{
		if (HttpContext.Current != null)
		{
			int controlCountFromContext = GetControlCountFromContext();
			controlCountFromContext--;
			if (controlCountFromContext < 2)
			{
				_moreThenOneControlOnPage = false;
			}
			HttpContext.Current.Items[ContextControlCountId] = controlCountFromContext;
		}
	}

	private static int GetControlCountFromContext()
	{
		if (HttpContext.Current != null)
		{
			object obj = HttpContext.Current.Items[ContextControlCountId];
			if (obj == null || !(obj is int))
			{
				obj = 0;
			}
			return (int)obj;
		}
		return 0;
	}

	private bool IsUserLicensedToRenderIPFS(Solution solution)
	{
		if (ListItemDisplayPage)
		{
			return true;
		}
		if (solution != null && solution.Information.WorkflowEnabled)
		{
			return true;
		}
		if (!_isUserLicensedForIPFS.HasValue)
		{
			_isUserLicensedForIPFS = SiteAndWebCache.Fetch().IsUserLicensedForIPFS();
		}
		return _isUserLicensedForIPFS == true;
	}

	protected override void OnInit(EventArgs e)
	{
		using (new GlobalStorageContext(FormID))
		{
			base.OnInit(e);
			_parentWebPart = Parent as BrowserFormWebPart;
			_toolbar = new Toolbar(this);
			RejectAppCompatMode();
			if (Designing)
			{
				return;
			}
			Context.Response.Cookies.Add(new HttpCookie(CookieSentinel, "1"));
			GlobalStorage.SetItem(GlobalItems.IsConversionInProgress, value: false);
			ValidateFormServerProperlyConfigured();
			if (!IsFormServerProperlyConfigured)
			{
				return;
			}
			ULS.SendTraceTag(1831875955u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlFormView: Entering OnInit");
			if (_moreThenOneControlOnPage && !IsInsideBrowserForm)
			{
				ULS.SendTraceTag(1831875956u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlFormView: Leaving OnInit");
				return;
			}
			if (!IgnorePostBackDataOnInit)
			{
				LoadPostbackData();
			}
			_propertiesChanged = false;
			_saveLocationChanged = false;
			_optionsChanged = false;
			FormServer.InitializeStaticObjects(initalizeUls: true);
			_controlStage = ControlStage.BeforeDataBind;
		}
		ULS.SendTraceTag(1831875957u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlFormView: Leaving OnInit");
	}

	protected override void OnUnload(EventArgs e)
	{
		using (new GlobalStorageContext(FormID))
		{
			base.OnUnload(e);
			if (!Designing && IsFormServerProperlyConfigured)
			{
				if (Page.IsCallback && _document != null)
				{
					_document.ShutdownGlobalState();
				}
				GlobalStorage.RemoveAll(GlobalStorage.GlobalStorageItemType.DocumentGlobal);
			}
		}
	}

	internal void ShutdownDocumentState()
	{
		if (_document != null)
		{
			using (new GlobalStorageContext(FormID))
			{
				_document.ShutdownGlobalState(clearSiteAndWebCache: false);
			}
		}
	}

	private void LoadPostbackData()
	{
		LoadStateFromPostback();
		DetermineCookieDetectionStatus();
		LoadXmlFormDataFromEventLog();
	}

	private void LoadXmlFormDataFromEventLog()
	{
		EventLogStart eventLogStartEvent = EventLogStartEvent;
		if (eventLogStartEvent != null)
		{
			XsnLocation = eventLogStartEvent.XsnLocation;
			XmlLocation = eventLogStartEvent.XmlLocation;
			SaveLocation = eventLogStartEvent.SaveLocation;
		}
	}

	private void DetermineCookieDetectionStatus()
	{
		string strA = Page.Request.QueryString[CookieSentinel];
		if (string.Compare(strA, "1", StringComparison.Ordinal) == 0)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSPOSTBACKCAUSE_MISSINGSENTINELCOOKIE);
			_postbackFromCookieDetection = true;
		}
	}

	private void LoadStateFromPostback()
	{
		string text = Page.Request.Form[EditingStateFieldId];
		if (text != null && text.Length == 1)
		{
			switch (text)
			{
			case "0":
				_editingStatus = EditingState.Init;
				break;
			case "1":
				_editingStatus = EditingState.Editing;
				break;
			case "2":
				_editingStatus = EditingState.Closed;
				break;
			}
		}
		if (IsHostedByNonIpfsAspxPage)
		{
			EventLogStart eventLogStartEvent = EventLogStartEvent;
			if (eventLogStartEvent != null && IsDocumentAbandoned(eventLogStartEvent))
			{
				_editingStatus = EditingState.Closed;
			}
		}
		string text2 = Page.Request.Form[DefaultViewId];
		if (text2 != null)
		{
			_defaultView = text2;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		HtmlHead header = Page.Header;
		if (header != null)
		{
			ScriptIncludes.Initialize(header);
		}
		if (!_dataBindCalled)
		{
			if (Page.IsCallback)
			{
				ULS.SendTraceTag(1831875959u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlFormView: Entering DataBinding from AJAX Callback event");
				OnDataBindHelper();
				ULS.SendTraceTag(1831875960u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlFormView: Leaving DataBinding from AJAX Callback event");
			}
			else if (IsInsideBrowserForm)
			{
				OnDataBindHelper();
			}
		}
	}

	protected override void OnDataBinding(EventArgs e)
	{
		base.OnDataBinding(e);
		if (!Designing && IsFormServerProperlyConfigured)
		{
			ULS.SendTraceTag(1831875961u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlFormView: Entering OnDataBinding");
			OnDataBindHelper();
			ULS.SendTraceTag(1831875962u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlFormView: Leaving OnDataBinding");
		}
	}

	private void OnDataBindHelper()
	{
		//IL_0142: Expected O, but got Unknown
		bool allowAccessDenied = !SPSecurity.CatchAccessDeniedException;
		if (IsInsideBrowserForm)
		{
			allowAccessDenied = true;
		}
		if (_dataBindCalled)
		{
			return;
		}
		_previouslySentData = null;
		RejectAppCompatMode();
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope("XmlForm", "OnDataBindHelper");
		using (new AllowAccessDeniedException(allowAccessDenied))
		{
			using (new GlobalStorageContext(FormID))
			{
				EventLogStart eventLogStart = null;
				bool toolbarInitilized = false;
				_controlStage = ControlStage.BeforeRender;
				if (EditingStatus == EditingState.Editing && _errorPageRenderer == null)
				{
					try
					{
						eventLogStart = LoadDocumentAndPlayEventLog();
						if (eventLogStart != null && (!eventLogStart.IsDocumentClosed || eventLogStart.HasSolutionId))
						{
							FirePendingNotifyHost();
							CheckPendingSubmitToHost();
							CheckPendingClose();
							PlayServerMessages(eventLogStart);
						}
						Browser browser;
						if (_document != null)
						{
							browser = _document.Browser;
						}
						else
						{
							SPWeb val = SiteAndWebCache.Fetch().EnsureRequestWeb();
							browser = Browser.DetectBrowser(HttpContext.Current, val.UIVersion);
						}
						if (browser.Type == BrowserType.IE && !IsHostedByNonIpfsAspxPage)
						{
							SPWeb val2 = SiteAndWebCache.Fetch().EnsureRequestWeb();
							Browser.DetectBrowserAndVersion(HttpContext.Current, val2.UIVersion, out var _, out var majorVersion);
							AddIEMetaTag(majorVersion);
						}
						if (_document != null)
						{
							_toolbar.Initialize(_document);
							toolbarInitilized = true;
							_cssRendered = TryToAddCssLinksToHeader();
						}
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						requestMonitoredScope.SetErrorDetails((Exception)(object)ex2);
						if (_document.Solution.Information.IsWorkflowForm)
						{
							throw;
						}
						ULS.SendTraceTag(1831876145u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "Form databind failed, due to a WSS exception: {0}", ((Exception)(object)ex2).Message);
						_toolbar.InitializeForError();
						toolbarInitilized = true;
						_errorPageRenderer = ErrorPageRenderer.GetRendererForInfoPathResource(Context, InfoPathResourceManager.Ids.ServerGenericInvocationError);
					}
					catch (InfoPathLocalizedException ex3)
					{
						requestMonitoredScope.SetErrorDetails(ex3);
						ULS.ShipAssertTag(1831876146u, ULSCat.msoulscat_formservices_runtime, false, "Form databind failed: " + ex3.Message);
						_errorPageRenderer = ErrorPageRenderer.GetRendererForInfoPathException(Context, ex3);
					}
					catch (InfoPathQuiescedException ex4)
					{
						requestMonitoredScope.SetErrorDetails(ex4);
						ULS.ShipAssertTag(1831876147u, ULSCat.msoulscat_formservices_runtime, false, "Form databind failed, form was quiesced");
						_errorPageRenderer = ErrorPageRenderer.GetRendererForErrorMessage(Context, ex4.Message);
					}
					catch (Microsoft.Office.InfoPath.Server.Util.ViewStateException ex5)
					{
						requestMonitoredScope.SetErrorDetails(ex5);
						ULS.ShipAssertTag(1831876148u, ULSCat.msoulscat_formservices_runtime, false, "Form databind failed, due to view state corruption");
						_errorPageRenderer = ErrorPageRenderer.GetRendererForErrorMessage(Context, ex5.Message);
					}
					catch (StateServiceLocalizedException ex6)
					{
						requestMonitoredScope.SetErrorDetails(ex6);
						ULS.SendTraceTag(1831876149u, ULSCat.msoulscat_formservices_runtime_stateservice, ULSTraceLevel.Medium, "Form load failed with a state service error ({0}", ex6.Message);
						_errorPageRenderer = ErrorPageRenderer.GetRendererForErrorMessage(Context, ex6.Message);
					}
				}
				if (DocumentLoaded)
				{
					toolbarInitilized = OnDataBindHelperDocumentLoaded(eventLogStart, toolbarInitilized);
				}
				else if (_errorPageRenderer != null)
				{
					_toolbar.InitializeForError();
				}
				_dataBindCalled = true;
			}
		}
	}

	private bool OnDataBindHelperDocumentLoaded(EventLogStart eventLogStart, bool toolbarInitilized)
	{
		//IL_001a: Expected O, but got Unknown
		if (!toolbarInitilized)
		{
			try
			{
				_toolbar.Initialize(_document);
				toolbarInitilized = true;
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(1831876151u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "Form databind failed, due to a WSS exception: {0}", ((Exception)(object)ex2).Message);
				_toolbar.InitializeForError();
				toolbarInitilized = true;
				_errorPageRenderer = ErrorPageRenderer.GetRendererForInfoPathResource(Context, InfoPathResourceManager.Ids.ServerGenericInvocationError);
			}
		}
		if (eventLogStart == null && !_document.CurrentView.CustomControlsCollection.IsEmpty)
		{
			EnsureDataSourceControl(_document);
			CustomControlsState.AddNewDataBoundControlsToPage(this, _document, PrintWindow || ReadOnlyRendering);
		}
		CreateChildControls();
		if (!IsHostedByNonIpfsAspxPage)
		{
			_document.HostInformation.IsFormServerHosted = true;
			AssignUrlToNavigateOnClose(_queryParameters.Source);
		}
		else if (ListItemEditingMode)
		{
			SetNavigateOnCloseForListMode();
		}
		return toolbarInitilized;
	}

	private void SetNavigateOnCloseForListMode()
	{
		if (Context.Request.QueryString["source"] != null)
		{
			AssignUrlToNavigateOnClose(Context.Request.QueryString["source"]);
		}
		else if (_document.Solution.DataAdapters.MainQueryAdapter is IListItemDataProvider listItemDataProvider)
		{
			SPContext currentListItemContext = listItemDataProvider.GetCurrentListItemContext(_document);
			if (currentListItemContext != null && currentListItemContext.List != null)
			{
				AssignUrlToNavigateOnClose(currentListItemContext.List.RootFolder.ServerRelativeUrl);
			}
		}
	}

	private void AddIEMetaTag(int browserVersion)
	{
		HtmlHead header = Page.Header;
		if (header != null && _controlStage == ControlStage.BeforeRender)
		{
			SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
			StringBuilder stringBuilder = new StringBuilder();
			HtmlMeta htmlMeta = new HtmlMeta();
			htmlMeta.HttpEquiv = "X-UA-Compatible";
			stringBuilder.Append("IE=");
			if (val.CompatibilityLevel < 15)
			{
				stringBuilder.Append("8");
			}
			else
			{
				stringBuilder.Append(browserVersion);
			}
			htmlMeta.Content = stringBuilder.ToString();
			header.Controls.AddAt(0, htmlMeta);
		}
	}

	private string EnsureDataSourceControl(Document document)
	{
		if (document != null && document.CurrentView != null && document.CurrentView.CustomControlsCollection != null && !document.CurrentView.CustomControlsCollection.IsEmpty)
		{
			InfoPathDataSourceControl infoPathDataSourceControl = new InfoPathDataSourceControl();
			if (FindControl(infoPathDataSourceControl.ID) == null)
			{
				infoPathDataSourceControl.InitDataSourceView(document);
				Controls.Add(infoPathDataSourceControl);
			}
			if (document.DataSourceControlID == null)
			{
				document.DataBoundControlList = new List<InfoPathDataBoundControl>();
				document.DataSourceControlID = infoPathDataSourceControl.ID;
			}
			return infoPathDataSourceControl.ID;
		}
		return string.Empty;
	}

	private void NotifyDataBoundControls()
	{
		if (_document != null && _document.DataSourceControlID != null && FindControl(_document.DataSourceControlID) is InfoPathDataSourceControl infoPathDataSourceControl)
		{
			infoPathDataSourceControl.NotifyDataSourceChanged();
		}
	}

	private bool ValidateSourceParameter(string sourceQueryParameter, out string absoluteSourceQueryParameter, out InfoPathLocalizedException error)
	{
		bool result = false;
		error = null;
		absoluteSourceQueryParameter = string.Empty;
		if (!string.IsNullOrEmpty(sourceQueryParameter))
		{
			try
			{
				if (!SiteAndWebCache.TryCreateAbsoluteUrl(ContextSite, sourceQueryParameter, SiteAndWebCache.UrlSyntaxType.PrefixSyntax, out absoluteSourceQueryParameter))
				{
					error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.UrlMustBeAbsoluteOrSiteRelative, sourceQueryParameter);
				}
				else if (!SiteAndWebCache.VerifyCrossSiteCollection(ContextSite, absoluteSourceQueryParameter))
				{
					ULS.SendTraceTag(2479779u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Source parameter set to something not within this site collection: {0}", sourceQueryParameter);
					InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSINVOCNAVIGATEONCLOSENOTPOSSIBLE);
				}
				else
				{
					result = true;
				}
			}
			catch (InfoPathLocalizedException ex)
			{
				ULS.SendTraceTag(1831876197u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Form load failed: {0}", ex.Message);
				error = ex;
			}
		}
		return result;
	}

	private void AssignUrlToNavigateOnClose(string sourceQueryParameter)
	{
		if (!string.IsNullOrEmpty(sourceQueryParameter))
		{
			string absoluteSourceQueryParameter = string.Empty;
			InfoPathLocalizedException error = null;
			bool flag = ValidateSourceParameter(sourceQueryParameter, out absoluteSourceQueryParameter, out error);
			if (error != null)
			{
				error.BypassWatson = true;
				_errorPageRenderer = ErrorPageRenderer.GetRendererForInfoPathException(Context, error);
			}
			else if (flag)
			{
				SetUrlToNavigateOnClose(absoluteSourceQueryParameter, failInsteadOfIgnoreCrossSiteCall: true);
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSINVOCNAVIGATEONCLOSETOSOURCE);
			}
		}
		else
		{
			string text = Context.Request.Headers["Referer"];
			if (!string.IsNullOrEmpty(text) && !UrlManager.IsFormLoadingPage(ContextSite, text))
			{
				SetUrlToNavigateOnClose(text, failInsteadOfIgnoreCrossSiteCall: false);
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSINVOCNAVIGATEONCLOSETOREFERRER);
			}
			else
			{
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSINVOCNAVIGATEONCLOSENOTPOSSIBLE);
			}
		}
	}

	private bool TryToAddCssLinksToHeader()
	{
		if (Page.Header != null && _controlStage == ControlStage.BeforeRender)
		{
			ScriptIncludes.RenderCssLinksToHeader(this, (_errorPageRenderer != null) ? null : _document, _toolbar.RibbonEnabled, ListItemDisplayPage);
			return true;
		}
		return false;
	}

	private void CheckPendingSubmitToHost()
	{
		EnsureDocument(EventLogStartEvent);
		if (_document == null)
		{
			return;
		}
		foreach (string item in _document.HostInformation.PendingSubmitToHost)
		{
			if (_document.DataAdapters.ContainsKey(item) && _document.DataAdapters[item] is Microsoft.Office.InfoPath.Server.DocumentLifetime.AdapterSubmitToHost adapterSubmitToHost)
			{
				adapterSubmitToHost.Execute();
			}
		}
		_document.HostInformation.PendingSubmitToHost.Clear();
	}

	private void FirePendingNotifyHost()
	{
		EnsureDocument(EventLogStartEvent);
		if (_document == null)
		{
			return;
		}
		if (this.NotifyHost != null)
		{
			foreach (string item in _document.HostInformation.PendingNotifyHost)
			{
				this.NotifyHost(this, new NotifyHostEventArgs(item));
			}
		}
		_document.HostInformation.PendingNotifyHost.Clear();
	}

	private void CheckPendingClose()
	{
		if (_pendingClose)
		{
			EnsureDocument(EventLogStartEvent);
			if (_document != null)
			{
				_document.UserMessages.ServerMessages.Add(new UserMessages.GenericServerMessage(UserMessages.ServerMessageType.CloseDocument));
			}
		}
	}

	private void UpdateDocumentProperties()
	{
		if (_document != null)
		{
			_document.HostInformation.XmlLocation = XmlLocation;
			_document.HostInformation.XsnLocation = XsnLocation;
			_document.HostInformation.SaveLocation = SaveLocation;
			_document.HostInformation.FormID = FormID;
			_document.HostInformation.ProvidesWebPartData = ProvidesWebPartData;
			_document.HostInformation.WebPartDetailsForm = WebPartDetailsForm;
			_document.HostInformation.ShowHeader = ShowHeader;
			_document.HostInformation.ShowFooter = ShowFooter;
			_document.HostInformation.DataConnectionBaseUri = DataConnectionBaseUrl;
			if (_document.SaveLocation == null)
			{
				_document.SaveLocation = SaveLocation;
			}
			if (_document.AfterFormIDLoadedCallback != null)
			{
				_document.AfterFormIDLoadedCallback(FormID);
			}
			_document.SetOptions(OptionsInternal);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!Designing && IsFormServerProperlyConfigured)
		{
			if (IsHostedByNonIpfsAspxPage)
			{
				Microsoft.SharePoint.Utilities.SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(23978264u), "InfoPath form render", null, default(Guid), (SPLogType)0);
			}
			else
			{
				Microsoft.SharePoint.Utilities.SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(23978265u), "InfoPath form server page render", null, default(Guid), (SPLogType)0);
			}
			Page.Form.Enctype = "multipart/form-data";
			if (!_dataBindCalled)
			{
				OnDataBindHelper();
			}
			ScriptIncludes.RegisterScriptLinks(this, Page, _document, _toolbar.RibbonEnabled, ListItemEditingMode);
			if (_document != null && _errorPageRenderer == null)
			{
				ScriptIncludes.Render(Page, this, _document, !_cssRendered, _toolbar.RibbonEnabled, ListItemDisplayPage);
			}
			else
			{
				_cssRendered = TryToAddCssLinksToHeader();
				ScriptIncludes.RenderMinimalIncludes(Page, this, ContextSite, renderCssLinks: true);
			}
			if (!SPPageContentManager.IsStartupScriptRegistered(Page, "_InfoPathOnLoadOverall"))
			{
				string text = string.Format(_onloadScript, "_InfoPathAllScriptsLoaded", SiteAndWebCache.Fetch().EnsureLayoutsRoot());
				SPPageContentManager.RegisterStartupScript(Page, typeof(XmlFormView), "_InfoPathOnLoadOverall", text);
			}
			if (EditingStatus == EditingState.Editing)
			{
				InsertFormScripts();
				NotifyDataBoundControls();
				RunWebPartDataConnections();
			}
			else
			{
				ULS.SendTraceTag(1578962u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Attempted to render out a blank form.");
			}
		}
	}

	public override void RenderControl(HtmlTextWriter writer)
	{
		using (new GlobalStorageContext(FormID))
		{
			base.RenderControl(writer);
			if (Designing || (IsInsideBrowserForm && string.IsNullOrEmpty(XmlLocation) && string.IsNullOrEmpty(XsnLocation)) || _errorPageRenderer != null)
			{
				return;
			}
			EnsureDocument(EventLogStartEvent);
			if (_document != null)
			{
				if (!Visible)
				{
					Exception error;
					string viewState = PersistDocumentState(out error);
					string text = EventLogStart.CreateEventLogStart(_document, viewState, isDocumentClosed: false);
					SPPageContentManager.RegisterHiddenField(Page, SerializationFieldID, text);
					_document.ShutdownGlobalState();
					return;
				}
				IEnumerator enumerator = Controls.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (!(enumerator.Current is InfoPathDataSourceControl))
					{
						((WebControl)enumerator.Current).RenderControl(writer);
					}
				}
			}
			else if (_renderSessionsStateError)
			{
				RenderMessage(writer, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormServerConfigurationNoSessionState));
			}
		}
	}

	internal static void RenderNonLicensedInline(HtmlTextWriter output)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		WebPartError val = new WebPartError(RequiredUserLicenseMissingTitle, RequiredUserLicenseMissingDetails);
		try
		{
			((Control)(object)val).RenderControl(output);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		if (Designing || !IsFormServerProperlyConfigured)
		{
			return;
		}
		ULS.SendTraceTag(1831876200u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlFormView: Entering Render");
		if (FormsService.HasTimeBombDetonated)
		{
			ErrorUtility.RedirectToStandardErrorPage(InfoPathResourceManager.GetString(FormsService.TimeBombDetonationMessage));
			return;
		}
		if (_moreThenOneControlOnPage && !IsInsideBrowserForm)
		{
			writer.AddAttribute("style", "background-color:white;");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.Write(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OnlyOneInfoPathViewPerPage));
			writer.RenderEndTag();
			return;
		}
		if (!IsUserLicensedToRenderIPFS((_document != null) ? _document.Solution : null) && (IsHostedByNonIpfsAspxPage || IsInsideBrowserForm))
		{
			if (!ListItemEditingMode || ListItemDisplayPage)
			{
				RenderNonLicensedInline(writer);
				return;
			}
			_errorPageRenderer = ErrorPageRenderer.GetRendererForInfoPathException(HttpContext.Current, new InfoPathFailureNoRetryException(RequiredUserLicenseMissingMessage));
		}
		if (IsInsideBrowserForm)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Id, BrowserFormViewTopSpan);
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		RenderCssReferenceIfNeeded(writer);
		if (_document != null && _errorPageRenderer == null)
		{
			if (_document.CurrentView.RequiresRichTextScript)
			{
				_ = _document.Browser.RootBrowserType;
				_ = 1;
			}
			UserAgentInfo.Render(Page, _document);
		}
		else
		{
			ScriptIncludes.RenderMinimalIncludes(Page, this, ContextSite, renderCssLinks: false);
			SPWeb val = SiteAndWebCache.Fetch().EnsureRequestWeb();
			Browser.DetectBrowserAndVersion(HttpContext.Current, val.UIVersion, out var browser, out var majorVersion);
			UserAgentInfo.Render(Page, browser, majorVersion);
		}
		SPPageContentManager.RegisterHiddenField(Page, EditingStateFieldId, ((int)EditingStatus).ToString(CultureInfo.InvariantCulture));
		SPPageContentManager.RegisterHiddenField(Page, DefaultViewId, DefaultView);
		SPPageContentManager.RegisterHiddenField(Page, SerializationFieldID, "");
		SPPageContentManager.RegisterHiddenField(Page, InfoPathContinueLoadingId, "0");
		if (!GlobalStorage.IsDefined(GlobalItems.GlobalPageObjectsRendered) || !GlobalStorage.GetItem<bool>(GlobalItems.GlobalPageObjectsRendered))
		{
			SPSite val2 = SiteAndWebCache.Fetch().EnsureRequestSite();
			GlobalStorage.SetItem(GlobalItems.GlobalPageObjectsRendered, value: true);
			SPPageContentManager.RegisterHiddenField(Page, LastSelectionFieldID, RetreiveAndValidateLastSelection());
			if (val2.CompatibilityLevel < 15)
			{
				SPPageContentManager.RegisterHiddenField(Page, "__WasSubmitted", "");
			}
			SPPageContentManager.RegisterHiddenField(Page, PerformSentinelDetection, _postbackFromCookieDetection ? "2" : "");
		}
		WriteHiddenDiv(writer, PostbackFieldId);
		if (_errorPageRenderer != null)
		{
			RenderError(writer, _errorPageRenderer, RenderErrorMode.Normal);
		}
		else
		{
			switch (EditingStatus)
			{
			case EditingState.Closed:
				RenderClosed(writer);
				break;
			case EditingState.Editing:
				RenderForm(writer);
				break;
			}
		}
		writer.RenderEndTag();
		_controlStage = ControlStage.AfterRender;
		ULS.SendTraceTag(1831876203u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlFormView: Leaving Render");
	}

	private EventLogStart LoadDocumentAndPlayEventLog()
	{
		CatchBlock catchblock = delegate(Exception exception)
		{
			Monitoring.LogExceptionTag(1831876204u, UserMessages.IsFatalException(exception) ? MonitoringEvent.IpfsExceptionAsError : MonitoringEvent.IpfsExceptionAsWarning, (_document != null) ? _document.Solution : null, exception);
			Monitoring.TraceOnLoadException(exception);
		};
		EventLogStart eventLogStart = EventLogStartEvent;
		RequestMonitoredScope monitoredScope = new RequestMonitoredScope("XmlForm", "LoadDocumentAndPlayEventLog");
		try
		{
			if (ListItemEditingMode && ListItemDisplayPage)
			{
				Solution solution = null;
				if (eventLogStart != null && eventLogStart.SolutionId != null)
				{
					solution = SolutionCache.GetSolutionById(SiteAndWebCache.Fetch().EnsureRequestSite(), eventLogStart.SolutionId);
				}
				if (solution == null || !solution.RequireStateForDisplayForm)
				{
					_propertiesChanged = true;
				}
			}
			ErrorPageRenderer errorPageRenderer = ErrorPageRenderer.RunAndGetErrorRendererOnException(Context, eventLogStart, delegate
			{
				try
				{
					Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog eventLog = null;
					string eventLogText = GetEventLogText(SerializationFieldID);
					if (!string.IsNullOrEmpty(eventLogText))
					{
						InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSPOSTBACKTYPEASPNET);
						eventLog = new Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog();
						eventLog.LoadFromString(eventLogText);
					}
					if (eventLogStart != null && eventLogStart.IsDocumentClosed)
					{
						_pendingClose = true;
						_editingStatus = EditingState.Closed;
					}
					else
					{
						bool flag = false;
						EnsureDocument(eventLogStart);
						if (_document != null)
						{
							Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog mainProcessOnlyEvents = null;
							if (PartialTrustExecutionRequired(eventLog, out mainProcessOnlyEvents))
							{
								flag = true;
								Stopwatch stopwatch = Stopwatch.StartNew();
								PlayEventLogInPartialTrust(eventLogText, eventLog, eventLogStart);
								ULS.SendTraceTag(1831876205u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlForm.PlayEventLogInPartialTrust: {0} finished in:{1}.", Context.Request.Url, stopwatch.Elapsed);
								eventLog = mainProcessOnlyEvents;
							}
							EnsureDataSourceControl(_document);
							if (eventLog != null && !flag)
							{
								eventLog.AfterStartEventLogCallback = delegate
								{
									CustomControlsState.AddNewDataBoundControlsToPage(this, _document, PrintWindow || ReadOnlyRendering);
								};
								eventLog.AfterViewSwitchEventCallback = delegate
								{
									EnsureDataSourceControl(_document);
								};
							}
							if (CanPlayEventLog(eventLog))
							{
								Stopwatch stopwatch2 = Stopwatch.StartNew();
								_document.PlayEventLog(eventLog, partialPostback: false);
								ULS.SendTraceTag(1831876206u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlForm.PlayEventLog: {0} finished in:{1}.", Context.Request.Url, stopwatch2.Elapsed);
							}
							CustomControlsState.AddNewDataBoundControlsToPage(this, _document, PrintWindow || ReadOnlyRendering);
						}
					}
				}
				catch (UserCodeExecutionException ex)
				{
					monitoredScope.SetErrorDetails(ex);
					_errorPageRenderer = ErrorPageRenderer.GetRendererForErrorMessage(Context, ex.Message);
					ULS.SendTraceTag(1831876207u, ULSCat.msoulscat_formservices_runtime_businesslogic, ULSTraceLevel.Medium, "Executing the request in partial trust failed because of {0}", ex.Message);
				}
				catch (StateServiceLocalizedException ex2)
				{
					monitoredScope.SetErrorDetails(ex2);
					ULS.SendTraceTag(1831876208u, ULSCat.msoulscat_formservices_runtime_stateservice, ULSTraceLevel.Medium, "Form load failed with a state service error ({0}", ex2.Message);
					_errorPageRenderer = ErrorPageRenderer.GetRendererForErrorMessage(Context, ex2.Message);
				}
				catch (ValidationException ex3)
				{
					monitoredScope.SetErrorDetails(ex3);
					if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium))
					{
						ULS.SendTraceTag(1831876210u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Form load failed with a validation error - {0}", (ex3 is SchemaValidationException) ? ((SchemaValidationException)ex3).ErrorMessage : ex3.Message);
					}
					_errorPageRenderer = ErrorPageRenderer.GetRendererForErrorMessage(Context, ex3.Message);
				}
				catch (InfoPathQuiescedException ex4)
				{
					monitoredScope.SetErrorDetails(ex4);
					ULS.ShipAssertTag(1831876211u, ULSCat.msoulscat_formservices_runtime, false, "Loading event log failed, because the form was quiesced");
					_errorPageRenderer = ErrorPageRenderer.GetRendererForErrorMessage(Context, ex4.Message);
				}
				catch (Microsoft.Office.InfoPath.Server.Util.ViewStateException ex5)
				{
					monitoredScope.SetErrorDetails(ex5);
					ULS.ShipAssertTag(1831876212u, ULSCat.msoulscat_formservices_runtime, false, "Loading the event log failed, due to view state corruption");
					_errorPageRenderer = ErrorPageRenderer.GetRendererForErrorMessage(Context, ex5.Message);
				}
				catch (InfoPathFatalException errorDetails)
				{
					monitoredScope.SetErrorDetails(errorDetails);
					ULS.SendTraceTag(1831876213u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Loading the event log failed with InfoPathFatalException");
					throw;
				}
			}, catchblock);
			if (errorPageRenderer != null)
			{
				_errorPageRenderer = errorPageRenderer;
			}
		}
		finally
		{
			if (monitoredScope != null)
			{
				((IDisposable)monitoredScope).Dispose();
			}
		}
		return eventLogStart;
	}

	private bool CanPlayEventLog(Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog eventLog)
	{
		if (eventLog == null || eventLog.Events.Count == 0)
		{
			return false;
		}
		if (PrintWindow || ReadOnlyRendering)
		{
			if (ReadOnlyRendering && _document != null && _document.Solution.RequireStateForDisplayForm)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	private void PlayServerMessages(EventLogStart eventLogStart)
	{
		if (_document == null)
		{
			return;
		}
		foreach (UserMessages.ServerMessage serverMessage in _document.UserMessages.ServerMessages)
		{
			switch (serverMessage.MessageType)
			{
			case UserMessages.ServerMessageType.CloseDocument:
				CloseDocument(eventLogStart);
				break;
			case UserMessages.ServerMessageType.SubmitToHost:
				FireSubmitToHost(((UserMessages.SubmitToHostServerMessage)serverMessage).AdapterName);
				break;
			case UserMessages.ServerMessageType.ShowDialog:
				_showDialogServerMessage = (UserMessages.ShowDialogServerMessage)serverMessage;
				break;
			}
		}
	}

	private string GetEventLogText(string fieldID)
	{
		if (string.IsNullOrEmpty(fieldID))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		if (Page.IsCallback)
		{
			ULS.SendTraceTag(1831876216u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlFormView: Processing Page Callback in GetEventLogText");
			return null;
		}
		return Page.Request.Form[fieldID];
	}

	private void FireSubmitToHost(string adapterName)
	{
		if (this.SubmitToHost == null || _errorPageRenderer != null)
		{
			return;
		}
		SubmitToHostEventArgs e = new SubmitToHostEventArgs(adapterName);
		e.ReturnStatus = true;
		if (this.SubmitToHost != null)
		{
			this.SubmitToHost(this, e);
			if (!e.ReturnStatus)
			{
				_document.SubmitStatus = SubmitState.Error;
				string message = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterSubmitToHostError), new object[1] { string.IsNullOrEmpty(e.ErrorMessage) ? string.Empty : e.ErrorMessage });
				_document.UserMessages.AddAlert(message);
			}
			else
			{
				_document.SubmitStatus = SubmitState.Success;
			}
		}
	}

	private void CloseDocument(EventLogStart eventLogStart)
	{
		_editingStatus = EditingState.Closed;
		EnsureDocument(eventLogStart);
		try
		{
			if (_document != null && this.Close != null)
			{
				this.Close(this, new EventArgs());
			}
		}
		finally
		{
			if (_document != null)
			{
				_document.AbandonCurrentSession(shouldCloseimmediately: true);
			}
		}
	}

	private void EnsureDocument(EventLogStart eventLogStart)
	{
		if (FormsService.HasTimeBombDetonated)
		{
			ErrorUtility.RedirectToStandardErrorPage(InfoPathResourceManager.GetString(FormsService.TimeBombDetonationMessage));
		}
		else
		{
			if (_errorPageRenderer != null || _disableControl)
			{
				return;
			}
			if (_propertiesChanged)
			{
				_document = null;
				_propertiesChanged = false;
				StartNewEditingSession();
			}
			else
			{
				if (_document != null)
				{
					return;
				}
				SolutionIdentity solutionIdentity = null;
				if (StateMatchesEventLog(eventLogStart))
				{
					solutionIdentity = eventLogStart.SolutionId;
				}
				else if (IsAlreadyOpened())
				{
					using (new RoundTripTimeMonitoredScope(RoundTripType.FormLoad))
					{
						FormInvocation formInvocation = new FormInvocation();
						bool isClientOnlyCrossServer = false;
						if (formInvocation.TryCreateSolutionMetaInformationByUrl(ContextSite, _xsnLocation, out var solutionMetaInformation, out var _, out var _, out isClientOnlyCrossServer) && !isClientOnlyCrossServer)
						{
							solutionIdentity = solutionMetaInformation.SolutionId;
						}
						else if (isClientOnlyCrossServer)
						{
							throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCrossServer);
						}
					}
				}
				if (solutionIdentity == null)
				{
					StartNewEditingSession();
					return;
				}
				Solution solutionById = SolutionCache.GetSolutionById(ContextSite, solutionIdentity);
				if (solutionById == null)
				{
					return;
				}
				try
				{
					_document = Document.LoadFromSession(Context, ContextSite, eventLogStart, solutionById);
					if (_document != null)
					{
						PostDocumentLoadProcessing();
					}
				}
				catch (SessionClosedException)
				{
					StartNewEditingSession();
				}
			}
		}
	}

	private void PostDocumentLoadProcessing()
	{
		_document.RenderPrintView = PrintWindow;
		if (_saveLocationChanged && _document.New)
		{
			_document.SaveLocation = _saveLocation;
		}
		if (_optionsChanged)
		{
			_document.SetOptions(_options);
		}
		if (_showHeaderChanged)
		{
			_document.HostInformation.ShowHeader = _showHeader;
		}
		if (_showFooterChanged)
		{
			_document.HostInformation.ShowFooter = _showFooter;
		}
		_document.AddDocumentMode(DocumentMode.HostRestricted);
		UpdateDocumentProperties();
	}

	private bool IsAlreadyOpened()
	{
		if (EventLogStartEvent != null && !string.IsNullOrEmpty(EventLogStartEvent.EditingId) && DocumentSessionStateManager.HasSessionState(HttpContext.Current, EventLogStartEvent.EditingId))
		{
			return true;
		}
		return false;
	}

	private bool IsDocumentAbandoned(EventLogStart eventLogStart)
	{
		if (eventLogStart != null && !string.IsNullOrEmpty(eventLogStart.EditingId) && (DocumentSessionStateManager.IsAbandoned(HttpContext.Current, EventLogStartEvent) || eventLogStart.SessionState == "0"))
		{
			return true;
		}
		return false;
	}

	private bool IsDocumentNotInStage(ControlStage stage)
	{
		return (_controlStage & stage) == 0;
	}

	private void IfDocumentNotInStageThrowInfoPathException(ControlStage stage, InfoPathResourceManager.Ids exceptionID)
	{
		if (IsDocumentNotInStage(stage))
		{
			string text = InfoPathResourceManager.GetString(exceptionID);
			ULS.SendTraceTag(1831876402u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, text);
			throw new InfoPathException(text);
		}
	}

	private void StartNewEditingSession()
	{
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope("XmlForm", "StartNewEditingSession");
		try
		{
			if (_document != null)
			{
				_document.AbandonCurrentSession(shouldCloseimmediately: true);
				_document = null;
			}
			bool flag = this.Close != null;
			if (this.NewEditingSession != null)
			{
				_document = this.NewEditingSession(ContextSite, _queryParameters, IsFormServerProperlyConfigured, out _renderSessionsStateError);
			}
			else
			{
				InfoPathXmlDocument document = null;
				using (new RoundTripTimeMonitoredScope(RoundTripType.FormLoad))
				{
					FormInvocation formInvocation = new FormInvocation();
					bool isClientOnlyCrossServer = false;
					if (!formInvocation.TryFetchMetaInformation(ContextSite, _xmlLocation, _xsnLocation, _saveLocation, document, out var documentMetaInformation, out var solutionMetaInformation, out var absoluteSolutionLocation, out var error, out isClientOnlyCrossServer))
					{
						if (isClientOnlyCrossServer)
						{
							error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCrossServer);
							throw error;
						}
						error.BypassWatson = true;
						_errorPageRenderer = ErrorPageRenderer.GetRendererForInfoPathException(Context, error);
					}
					else
					{
						if (isClientOnlyCrossServer)
						{
							error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCrossServer);
							throw error;
						}
						if (!IsFormServerProperlyConfigured && solutionMetaInformation != null && solutionMetaInformation.DeploymentModel != SolutionDeploymentModel.None)
						{
							_renderSessionsStateError = true;
							return;
						}
						if (!DataBindInternal(solutionMetaInformation, documentMetaInformation, absoluteSolutionLocation, flag, out _document))
						{
							return;
						}
					}
				}
			}
			if (_document != null)
			{
				HostInformation hostInformation = _document.HostInformation;
				hostInformation.HasCloseHandler = flag;
				hostInformation.HasSubmitToHostHandler = this.SubmitToHost != null;
				hostInformation.LoadedFromXmlDocument = false;
				PostDocumentLoadProcessing();
				_editingStatus = EditingState.Editing;
				if (_document.HostInformation.IsFormServerHosted)
				{
					InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSEDITINGSESSION);
				}
				else
				{
					InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCUSTOMPAGEEDITINGSESSION);
				}
				if (flag)
				{
					InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCUSTOMPAGECLOSEEVENT);
				}
				if (this.Initialize != null)
				{
					InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCUSTOMPAGEINITIALIZEEVENT);
				}
				if (this.SubmitToHost != null)
				{
					InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCUSTOMPAGESUBMITTOHOSTEVENT);
				}
			}
		}
		catch (InfoPathLocalizedException ex)
		{
			requestMonitoredScope.SetErrorDetails(ex);
			ULS.SendTraceTag(1831876405u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, ex.Message);
			if (_document != null)
			{
				_document.AbandonCurrentSession(shouldCloseimmediately: true);
				_document = null;
			}
			_errorPageRenderer = ErrorPageRenderer.GetRendererForInfoPathException(Context, ex);
		}
		catch (InfoPathVersionUpgradeException ex2)
		{
			requestMonitoredScope.SetErrorDetails(ex2);
			ULS.SendTraceTag(1831876406u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Form load failed due to version upgrade exception: {0}", ex2.Message);
			if (_document != null)
			{
				_document.AbandonCurrentSession(shouldCloseimmediately: true);
				_document = null;
			}
			string errorMessage = string.Empty;
			if (ex2.PromptReason == Document.VersionUpgradePromptReason.DocumentVersionGreater)
			{
				errorMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.VersionUpgradeTryOpenDocument);
			}
			else if (ex2.PromptReason == Document.VersionUpgradePromptReason.ContinueXslUpgradeForSignedDocument)
			{
				errorMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.VersionUpgradeXslUpgradeForSignedDocument);
			}
			_errorPageRenderer = ErrorPageRenderer.GetRendererForWarningErrorMessage(Context, errorMessage);
		}
		catch (Exception errorDetails)
		{
			requestMonitoredScope.SetErrorDetails(errorDetails);
			throw;
		}
	}

	internal bool DataBindInternal(SolutionMetaInformation solutionMetaInformation, DocumentMetaInformation documentMetaInformation, string absoluteSolutionLocation, bool hasCloseHandler, out Document document)
	{
		using (new GlobalStorageContext(FormID))
		{
			document = null;
			if (FormsService.HasTimeBombDetonated)
			{
				ErrorUtility.RedirectToStandardErrorPage(InfoPathResourceManager.GetString(FormsService.TimeBombDetonationMessage));
				return false;
			}
			if (solutionMetaInformation == null)
			{
				DataBindInternalSolutionNotFound(absoluteSolutionLocation);
				return false;
			}
			Solution solutionById = SolutionCache.GetSolutionById(ContextSite, solutionMetaInformation.SolutionId);
			if (!IsInsideBrowserForm && !IsUserLicensedToRenderIPFS(solutionById))
			{
				_errorPageRenderer = ErrorPageRenderer.GetRendererForInfoPathException(HttpContext.Current, new InfoPathFailureNoRetryException(RequiredUserLicenseMissingMessage));
				return false;
			}
			if (solutionById == null)
			{
				DataBindInternalSolutionNotFound(absoluteSolutionLocation);
				return false;
			}
			string canaryValue = Canary.CreateCanary(solutionById, ContextSite);
			Canary.SetCookie(Context, canaryValue, solutionById.Information.SolutionId.ClientSideId);
			if (this.RenderWaitUI != null)
			{
				bool flag = true;
				FormsService formsService = FormsService.TryGetLocal();
				bool flag2 = (SPPersistedObject)(object)formsService != (SPPersistedObject)null && formsService.ShowProgressRolesManager;
				if (!Context.Response.Buffer || !Context.Response.IsClientConnected)
				{
					ULS.SendTraceTag(1831876408u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlFormView: Suppressing WaitUI, response was already sent to the browser");
					flag = false;
				}
				else if (!flag2 && Roles.Enabled && Roles.CacheRolesInCookie)
				{
					ULS.SendTraceTag(1831876409u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlFormView: Suppressing WaitUI, RolesManager is enabled and Farm settings specify to disable WaitUI in that state");
					flag = false;
				}
				else if (Page.IsCallback || !string.IsNullOrEmpty(Context.Request.Form["__CALLBACKPARAM"]))
				{
					flag = false;
				}
				if (flag)
				{
					CultureUtils.SetCultureForRequest(HttpContext.Current);
					this.RenderWaitUI(ContextSite, CultureInfo.CurrentUICulture.Name, GetPageTitle(solutionById, documentMetaInformation));
				}
			}
			Document.OpenParameters documentOpenParams = GetDocumentOpenParams();
			if (documentMetaInformation != null)
			{
				documentMetaInformation.AbsoluteSolutionLocation = absoluteSolutionLocation;
				documentMetaInformation.SaveLocation = SaveLocation;
				document = Document.OpenDocumentWithSolution(Context, ContextSite, solutionById, documentMetaInformation, OnInitialize, documentOpenParams);
			}
			else
			{
				InfoPathXmlDocument document2 = solutionById.Files.InstantiateTemplateFile();
				documentMetaInformation = new DocumentMetaInformation(document2);
				documentMetaInformation.AbsoluteSolutionLocation = absoluteSolutionLocation;
				documentMetaInformation.SaveLocation = SaveLocation;
				bool disableFirstRequestOptization = ShouldDisableFirstRequestOptimization(hasCloseHandler, solutionById);
				document = Document.NewFromSolution(Context, ContextSite, solutionById, documentMetaInformation, disableFirstRequestOptization, OnInitialize, documentOpenParams);
			}
			OverrideDocumentOnAfterSubmit(document);
			document.CanaryValue = canaryValue;
			return true;
		}
	}

	private bool ShouldDisableFirstRequestOptimization(bool hasCloseHandler, Solution solution)
	{
		bool flag = PrintWindow || hasCloseHandler || DataConnectionBaseUrl != null || this.Initialize != null || ProvidesWebPartData || ConsumesWebPartParameterData || (!string.IsNullOrEmpty(DefaultView) && DefaultView != solution.Views.DefaultView.Name);
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2402396u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlFormView: ShouldDisableFirstRequestOptimization for form:{0} first request optimized:{1} on page:{2} .", solution.Information.SolutionId.DisplayValue, !flag, HttpContext.Current.Request.RawUrl);
		}
		return flag;
	}

	private void DataBindInternalSolutionNotFound(string absoluteSolutionLocation)
	{
		if (!string.IsNullOrEmpty(absoluteSolutionLocation) && !SiteAndWebCache.VerifyCrossSiteCollection(ContextSite, absoluteSolutionLocation))
		{
			string errorMessage = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormInvocationCrossSiteCollectionError, InfoPathResourceManager.Conversion.None, InfoPathResourceManager.UICulture.AllowSiteFallback), new object[1] { absoluteSolutionLocation });
			_errorPageRenderer = ErrorPageRenderer.GetRendererForErrorMessage(Context, errorMessage);
		}
		else
		{
			_errorPageRenderer = ErrorPageRenderer.GetRendererForInfoPathResource(Context, InfoPathResourceManager.Ids.XmlFormMissingSolution);
		}
	}

	private void OverrideDocumentOnAfterSubmit(Document document)
	{
		if (document != null && document.Solution != null && document.Solution.DataAdapters != null)
		{
			OnAfterSubmit onAfterSubmit = OnAfterSubmit.KeepOpen;
			switch (SubmitBehavior)
			{
			case SubmitBehavior.Close:
				onAfterSubmit = OnAfterSubmit.Close;
				break;
			case SubmitBehavior.FormDefault:
				onAfterSubmit = document.Solution.DataAdapters.OnAfterSubmit;
				break;
			case SubmitBehavior.KeepOpen:
				onAfterSubmit = OnAfterSubmit.KeepOpen;
				break;
			case SubmitBehavior.OpenNew:
				onAfterSubmit = OnAfterSubmit.OpenNew;
				break;
			}
			document.OnAfterSubmit = onAfterSubmit;
		}
	}

	private void OnInitialize(Document document, Dictionary<string, string> intputParameters)
	{
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope("XmlForm", "OnInitialize");
		if (this.Initialize != null)
		{
			InitializeEventArgs e = new InitializeEventArgs(intputParameters);
			try
			{
				this.Initialize(this, e);
			}
			catch (Exception ex)
			{
				requestMonitoredScope.SetErrorDetails(ex);
				if (UserMessages.IsFatalException(ex))
				{
					throw;
				}
				ULS.SendTraceTag(1831876449u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "XmlFormView: OnInitialize for form:{0} on page:{1} failed with exception:{2}", document.Solution.Information.SolutionId.DisplayValue, HttpContext.Current.Request.RawUrl, ex.Message);
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericInvocationError, ex);
			}
		}
		else if (_queryParameters != null)
		{
			foreach (KeyValuePair<string, string> item in _queryParameters.BuildQueryParameterCollection())
			{
				intputParameters.Add(item.Key, item.Value);
			}
		}
		EnsureDataSourceControl(document);
	}

	internal bool SetEditingError(InfoPathException error)
	{
		_errorPageRenderer = ErrorPageRenderer.GetRendererForInfoPathException(Context, error);
		return _errorPageRenderer != null;
	}

	private bool StateMatchesEventLog(EventLogStart eventLogStart)
	{
		if (eventLogStart == null)
		{
			return false;
		}
		if (eventLogStart.LoadedFromXmlDocument)
		{
			return false;
		}
		if (eventLogStart.XsnLocation != XsnLocation)
		{
			return false;
		}
		if (eventLogStart.XmlLocation != XmlLocation)
		{
			return false;
		}
		if (!eventLogStart.HasSolutionId)
		{
			return false;
		}
		return true;
	}

	private void RenderClosed(HtmlTextWriter writer)
	{
		RenderMessage(writer, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.XmlFormCloseMessage));
	}

	private void RenderMessage(HtmlTextWriter writer, string message)
	{
		RenderCssReferenceIfNeeded(writer);
		string format = "<TABLE style='WIDTH: 100%; HEIGHT: 100%'><TBODY><TR><TD style='WIDTH: 35px'></TD><TD style='VERTICAL-ALIGN: middle; TEXT-ALIGN: center'>\r\n<SPAN style='POSITION: relative; display:inline-block;'>\r\n<DIV class=DialogContainer id={1}__DialogContainer style='DISPLAY: block; LEFT: 0px; POSITION: relative; TOP: 0px'>\r\n<DIV class=FinalMessageDialog id=DialogFinalMessage><DIV>\r\n{0}\r\n</DIV></DIV></DIV></SPAN></TD><TD style='WIDTH: 35px'></TD></TR></TBODY></TABLE>";
		string text = "if (typeof(PostbackBody.HideWaitUI) != \"undefined\" && PostbackBody.HideWaitUI != null)\r\n\t{\r\n\t\tPostbackBody.HideWaitUI();\r\n\t}";
		string value = string.Format(CultureInfo.InvariantCulture, format, new object[2] { message, FormID });
		SPPageContentManager.RegisterStartupScript(Page, typeof(XmlFormView), "_InfoPathHidePostbackScript", text);
		writer.Write(value);
	}

	private void RenderForm(HtmlTextWriter writer)
	{
		if (_document != null)
		{
			string text = null;
			Exception error = null;
			_document.IsPostback = Page.IsPostBack;
			text = PersistDocumentState(out error);
			if (error != null)
			{
				_errorPageRenderer = ErrorPageRenderer.GetRendererForErrorMessage(Context, error.Message);
				_toolbar.InitializeForError();
				RenderError(writer, _errorPageRenderer, RenderErrorMode.IgnoreDocument);
			}
			else
			{
				RenderInline(writer, text);
				_document.ShutdownGlobalState();
			}
		}
	}

	private string PersistDocumentState(out Exception error)
	{
		string result = string.Empty;
		error = null;
		if (_document != null)
		{
			using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope("XmlForm", "PersistDocumentState");
			try
			{
				result = _document.PersistState(Context, !PrintWindow);
			}
			catch (SessionClosedException ex)
			{
				ULS.ShipAssertTag(1831876450u, ULSCat.msoulscat_formservices_runtime, false, "Form render failed because the user's session was closed");
				error = ex;
			}
			catch (StateServiceLocalizedException ex2)
			{
				ULS.ShipAssertTag(1831876451u, ULSCat.msoulscat_formservices_runtime, false, "Form render failed because the user's session was closed");
				error = ex2;
			}
			catch (InfoPathQuiescedException ex3)
			{
				ULS.ShipAssertTag(1831876452u, ULSCat.msoulscat_formservices_runtime, false, "Form render failed because the form was quiesced");
				error = ex3;
			}
			catch (Microsoft.Office.InfoPath.Server.Util.ViewStateException ex4)
			{
				ULS.ShipAssertTag(1831876453u, ULSCat.msoulscat_formservices_runtime, false, "Form render failed due to view state corruption");
				error = ex4;
			}
			if (error != null)
			{
				requestMonitoredScope.SetErrorDetails(error);
			}
		}
		return result;
	}

	private void SetUrlToNavigateOnClose(string urlToNavigateOnClose, bool failInsteadOfIgnoreCrossSiteCall)
	{
		ErrorPageRenderer errorPageRenderer = _document.SetUrlToNavigateOnClose(ContextSite, Context, urlToNavigateOnClose, failInsteadOfIgnoreCrossSiteCall);
		if (errorPageRenderer != null)
		{
			_errorPageRenderer = errorPageRenderer;
		}
	}

	private void ValidateFormServerProperlyConfigured()
	{
		if (!StateManager.CanIssueNewSession)
		{
			_missingSessionState = true;
			ULS.SendTraceTag(1831876454u, ULSCat.msoulscat_formservices_runtime_stateservice, ULSTraceLevel.High, "The FormServer is not configured properly: The StateService cannot issue a new session, either because no StateServiceApplicationProxy is bound to the current webapp, or because no online and unpaused databases could be found.");
			Monitoring.LogEventTag(1831876455u, MonitoringEvent.IpfsStateServiceMisconfigured);
		}
	}

	private static void WriteHiddenDiv(HtmlTextWriter writer, string fieldId)
	{
		writer.Indent = 0;
		writer.Write("\n<div id='");
		writer.Write(fieldId);
		writer.Write("' style='display:none'></div>");
	}

	private void InsertFormScripts()
	{
		string text = "_InfoPathOnload" + FormID;
		string format = "function {0}() {{}}\r\n{0}.strFormId = \"{0}\";\r\n{0}.strPostbackCall = \"{1}\";\r\n{0}.strRibbonId = \"{6}\"\r\n{0}.strClientId = \"{7}\"\r\n{0}.fJSLoaded = false;\r\n{0}.blnInitialized = false;\r\n{0}.InitializeData = function()\r\n{{\r\n\tif (typeof(g_objCurrentFormData_{0}) != \"undefined\")\r\n\t{{\r\n\t\tCurrentFormData.g_objCurrentFormData[\"{0}\"] = g_objCurrentFormData_{0};\r\n\t}}\r\n\telse\r\n\t{{\r\n\t\tCurrentFormData.g_objCurrentFormData[\"{0}\"] = g_objCurrentFormData_Error;\r\n\t}}\r\n\tif (typeof(g_objSnippetTree_{4}_{5}) != \"undefined\" && typeof(g_arrStructuralEditingContextMenu_{4}_{5}) != \"undefined\")\r\n\t{{\r\n\t\tg_objSnippetTree[\"{0}\"] = g_objSnippetTree_{4}_{5};\r\n\t\tg_arrStructuralEditingContextMenu[\"{0}\"] = g_arrStructuralEditingContextMenu_{4}_{5};\r\n\t}}\r\n\r\n\t{0}.blnInitialized = true;\r\n}};\r\n{0}.OnLoad = function() \r\n{{\r\n\tif (LoadedScriptFiles.boolCoreLoaded)\r\n\t{{\r\n\t\tif (!PostbackBody.VerifyCookiesEnabled({0}.strFormId))\r\n\t\t{{\r\n\t\t\treturn false;\r\n\t\t}}\r\n\t\tif (!PostbackBody.VerifySessionStorageEnabled({0}.strFormId, \"{8}\"))\r\n\t\t{{\r\n\t\t\treturn false;\r\n\t\t}}\r\n\t}}\r\n\tif ({0}.blnInitialized && LoadedScriptFiles.DetectAllScriptsLoaded != null && LoadedScriptFiles.DetectAllScriptsLoaded(true, {0}.strFormId))\r\n\t{{\r\n\t\t{0}.OnUnLoad = PostbackBody.OnUnload;\r\n\t\t_InfoPath.PostbackBodyOnLoad({0}.strFormId);\r\n\t}}\r\n\telse\r\n\t{{\r\n\t\tdocument.getElementById('{2}').innerHTML = \"<span class='ErrorLargeText'>{3}</span>\";\r\n\t\ttry\r\n\t\t{{\r\n\t\t\tif (PostbackBody.HideWaitUI != null)\r\n\t\t\t{{\r\n\t\t\t\tPostbackBody.HideWaitUI();\r\n\t\t\t}}\r\n\t\t}}\r\n\t\tcatch (e)\r\n\t\t{{}}\r\n\t}}\r\n\r\n\treturn true;\r\n}};\r\n{0}.OnUnLoad = function(){{}}\r\n_InfoPath.arrForms[_InfoPath.iCurrentFormIndex] = {0};\r\n_InfoPath.iCurrentFormIndex++;\r\nNotifyScriptLoadedAndExecuteWaitingJobs(\"_InfoPathRegistered{0}\");\r\nExecuteOrDelayUntilScriptLoaded(function(){{_InfoPath.SnippetLoaded(\"{0}\");}}, \"g_objSnippetTree_{4}_{5}\");\r\n";
		string text2;
		if (_document != null)
		{
			int positionInViewsCollection = _document.CurrentView.GetPositionInViewsCollection();
			text2 = string.Format(CultureInfo.InvariantCulture, format, FormID, SPHttpUtility.EcmaScriptStringLiteralEncode(Page.ClientScript.GetPostBackEventReference(this, "")), ViewFormFieldId, SPHttpUtility.EcmaScriptStringLiteralEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MissingScriptFilesError)), positionInViewsCollection.ToString(CultureInfo.InvariantCulture), SolutionConverter.GetUniqueId(_document.Solution), RibbonID, ClientID, SPHttpUtility.EcmaScriptStringLiteralEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SessionStorageNotEnabledError)));
		}
		else
		{
			text2 = string.Format(CultureInfo.InvariantCulture, format, FormID, SPHttpUtility.EcmaScriptStringLiteralEncode(Page.ClientScript.GetPostBackEventReference(this, "")), ViewFormFieldId, SPHttpUtility.EcmaScriptStringLiteralEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MissingScriptFilesError)), string.Empty, string.Empty, RibbonID, ClientID, SPHttpUtility.EcmaScriptStringLiteralEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SessionStorageNotEnabledError)));
		}
		SPPageContentManager.RegisterStartupScript((Control)this, typeof(XmlFormView), text, text2);
	}

	private string RetreiveAndValidateLastSelection()
	{
		string text = Context.Request.Form[LastSelectionFieldID];
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		if (text.Length <= 2 || !text.StartsWith("[", StringComparison.Ordinal) || !text.EndsWith("]", StringComparison.Ordinal))
		{
			return string.Empty;
		}
		string text2 = text.Substring(1, text.Length - 2);
		string[] array = text2.Split(',');
		if (array.Length < 8)
		{
			return string.Empty;
		}
		if ((!(array[1] == "0") && !(array[1] == "1")) || (!(array[2] == "0") && !(array[2] == "1")) || (!(array[3] == "0") && !(array[3] == "1")) || (!(array[4] == "0") && !(array[4] == "1")) || (!(array[7] == "0") && !(array[7] == "1")))
		{
			return string.Empty;
		}
		if (!int.TryParse(array[5], out var result))
		{
			return string.Empty;
		}
		if (result < 0)
		{
			return string.Empty;
		}
		if (!int.TryParse(array[6], out var result2))
		{
			return string.Empty;
		}
		if (result2 < 0)
		{
			return string.Empty;
		}
		if (array[8].Length == 0)
		{
			return string.Empty;
		}
		for (int i = 9; i < array.Length; i++)
		{
			if (!int.TryParse(array[i], out var result3))
			{
				return string.Empty;
			}
			if (result3 < 0)
			{
				return string.Empty;
			}
		}
		return text;
	}

	private void SetErrorRendererContext(ErrorPageRenderer errorPageRenderer)
	{
		errorPageRenderer.UserMessages.InitialLoad = EventLogStartEvent == null || string.IsNullOrEmpty(EventLogStartEvent.EditingId);
		if (ListItemEditingMode)
		{
			errorPageRenderer.SetListItemEditing(ListItemDisplayPage, IsFullPageForm);
		}
		errorPageRenderer.ReadOnlyRendering = ReadOnlyRendering;
		if (_queryParameters != null && !string.IsNullOrEmpty(_queryParameters.Source))
		{
			bool flag;
			string absoluteLocation;
			try
			{
				flag = SiteAndWebCache.TryCreateAbsoluteUrl(ContextSite, _queryParameters.Source, SiteAndWebCache.UrlSyntaxType.PrefixSyntax, out absoluteLocation);
			}
			catch (InfoPathException)
			{
				flag = false;
				absoluteLocation = null;
			}
			if (flag && SiteAndWebCache.VerifyCrossSiteCollection(ContextSite, absoluteLocation))
			{
				errorPageRenderer.UrlToNavigateOnClose = _queryParameters.Source;
			}
		}
	}

	private void RenderError(HtmlTextWriter writer, ErrorPageRenderer errorPageRenderer, RenderErrorMode renderErrorMode)
	{
		SetErrorRendererContext(errorPageRenderer);
		UserAgentInfo.Render(Page, errorPageRenderer.Browser, errorPageRenderer.BrowserRmj);
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute("style", "padding-left: 17px; padding-right: 17px;");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute(HtmlTextWriterAttribute.Id, ViewFormFieldId);
		writer.AddAttribute("onload", "_InfoPath.PostbackBodyOnLoad();");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.RenderEndTag();
		writer.RenderEndTag();
		EventLogStart eventLogStart = null;
		Document document = null;
		InfoPathLocalizedException error = null;
		string absoluteSourceQueryParameter = string.Empty;
		if (renderErrorMode != RenderErrorMode.IgnoreDocument)
		{
			eventLogStart = new EventLogStart();
			string urlToNavigateOnClose = string.Empty;
			if (_document != null)
			{
				document = _document;
				if (_document.HostInformation != null)
				{
					urlToNavigateOnClose = _document.HostInformation.UrlToNavigateOnClose;
				}
				eventLogStart.SessionState = _document.PersistState(Context, sessionStateTransitionPermitted: true);
			}
			else if (_queryParameters != null && !string.IsNullOrEmpty(_queryParameters.Source) && ValidateSourceParameter(_queryParameters.Source, out absoluteSourceQueryParameter, out error))
			{
				urlToNavigateOnClose = absoluteSourceQueryParameter;
			}
			eventLogStart.InitializeForErrorPage(_xsnLocation, _xmlLocation, _saveLocation, !IsHostedByNonIpfsAspxPage, urlToNavigateOnClose, !string.IsNullOrEmpty(_xmlLocation), FormID);
		}
		using (StringWriter stringWriter = new StringWriter())
		{
			errorPageRenderer.RenderResult(stringWriter, document, eventLogStart);
			stringWriter.Write(string.Format("ExecuteOrDelayUntilScriptLoaded(function(){{_InfoPath.ScriptRegistered(\"{0}\");_InfoPath.SnippetLoaded(\"{0}\");NotifyScriptLoadedAndExecuteWaitingJobs(\"g_objCurrentFormData_{0}\")}}, \"_InfoPathRegistered{0}\");", FormID));
			SPPageContentManager.RegisterStartupScript((Control)this, typeof(XmlFormView), "_InfoPathErrorScript_" + FormID, stringWriter.ToString());
		}
		if (_document != null)
		{
			_document.ShutdownGlobalState();
		}
		else
		{
			SiteAndWebCache.Clear();
		}
		writer.RenderEndTag();
		Dialog.Render(writer, FormID, errorPageRenderer.Browser.RenderType);
	}

	private void RenderInline(HtmlTextWriter writer, string viewState)
	{
		RenderView(writer, viewState);
		Dialog.Render(writer, FormID, _document.Browser.RenderType);
	}

	internal void RenderCssReferenceIfNeeded(HtmlTextWriter writer)
	{
		if (!_cssRendered)
		{
			RenderCssReference(writer, Context, this, _document, _errorPageRenderer);
		}
	}

	internal static void RenderCssReference(HtmlTextWriter writer, HttpContext context, Control control, Document document, ErrorPageRenderer errorPageRenderer)
	{
		if (document != null)
		{
			Browser browser = ((document != null) ? document.Browser : Browser.DetectBrowser(context, 0));
			if (browser.RootBrowserType == BrowserType.IE && document.HostInformation.IsFormServerHosted)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Head);
				writer.RenderBeginTag(HtmlTextWriterTag.Title);
				writer.Write(document.GetDocumentTitle());
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			if (errorPageRenderer == null)
			{
				CssRegistration.Register(control, UrlManager.GetConverterGeneratedFilePath(ConverterGeneratedFile.ViewStyles, document));
			}
		}
		CssRegistration.Register(control, UrlManager.GetFilePath(LocalizedServerFile.MainStyles));
	}

	private void RenderView(HtmlTextWriter writer, string viewState)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Id, XmlFormViewId);
		CultureUtils.SetCultureForRequest(HttpContext.Current);
		writer.AddAttribute("lang", CultureUtils.DefaultCultureName);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("position:relative;zoom:100%;");
		if (_parentWebPart != null)
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(((WebPart)_parentWebPart).Width) && !((WebPart)_parentWebPart).Width.Equals("100%", StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder.Append("width:");
				stringBuilder.Append(((WebPart)_parentWebPart).Width);
				stringBuilder.Append(";");
				((WebPart)_parentWebPart).Width = string.Empty;
				flag = true;
			}
			if (!string.IsNullOrEmpty(((WebPart)_parentWebPart).Height) && !((WebPart)_parentWebPart).Height.Equals("100%", StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder.Append("height:");
				stringBuilder.Append(((WebPart)_parentWebPart).Height);
				stringBuilder.Append(";");
				((WebPart)_parentWebPart).Height = string.Empty;
				flag = true;
			}
			if (flag)
			{
				stringBuilder.Append("overflow:auto;");
			}
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Style, stringBuilder.ToString());
		bool flag2 = _document.CurrentView.ViewControl.Direction == Microsoft.Office.InfoPath.Server.Controls.Direction.RTL;
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		if (flag2)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "direction: rtl;");
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, "RTL_WRAP_TABLE");
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "direction: rtl;");
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		_toolbar.RenderHtml(writer, Toolbar.ToolbarPosition.Top);
		string value = string.Empty;
		string value2 = string.Empty;
		foreach (KeyValuePair<string, string> bodyAttribute in _document.CurrentView.ViewControl.BodyAttributes)
		{
			if (bodyAttribute.Key == "background")
			{
				value = "background-image:url('" + UrlManager.GetSolutionFilePath(bodyAttribute.Value, _document) + "');";
			}
			else if (bodyAttribute.Key == "style")
			{
				value2 = bodyAttribute.Value;
			}
			else if (bodyAttribute.Key.StartsWith("on", StringComparison.InvariantCultureIgnoreCase))
			{
				ULS.SendTraceTag(542511963u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlFormView.RenderView: Skipping disallowed body attribute '{0}'.", bodyAttribute.Key);
			}
			else
			{
				writer.AddAttribute(bodyAttribute.Key, bodyAttribute.Value);
			}
		}
		stringBuilder = new StringBuilder();
		if (_document.HostInformation.IsFormServerHosted)
		{
			stringBuilder.Append("padding-left:22px;padding-right:22px;");
		}
		stringBuilder.Append(value2);
		if (!string.IsNullOrEmpty(value))
		{
			stringBuilder.Append(";");
			stringBuilder.Append(value);
		}
		if ((!PrintWindow && !ReadOnlyRendering) || _document.Browser.RenderType == RenderType.Strict)
		{
			writer.AddAttribute("style", stringBuilder.ToString() + "; padding-top:16px;padding-bottom:16px;margin-top:1px;margin-bottom:1px;zoom:100%");
		}
		else
		{
			writer.AddAttribute("style", "padding-top:16px;padding-bottom:16px;margin-top:1px;margin-bottom:1px;");
		}
		if (IsInsideBrowserForm)
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Padding, "25px");
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		if ((PrintWindow || ReadOnlyRendering) && _document.Browser.RenderType != RenderType.Strict)
		{
			writer.AddAttribute("style", stringBuilder.ToString());
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Id, ViewFormFieldId);
		writer.AddAttribute("onkeypress", "return(KeyboardService.OnKeyPress('" + FormID + "', event));");
		writer.AddAttribute("onkeydown", "return(KeyboardService.OnKeyDown('" + FormID + "', event));");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		ScriptIncludes.RenderNoScript(writer, PrintWindow);
		writer.RenderEndTag();
		writer.RenderEndTag();
		using (StringWriter stringWriter = new StringWriter())
		{
			if (_showDialogServerMessage != null)
			{
				_showDialogServerMessage.Execute(stringWriter, _document.Browser.RootBrowserType, _document, onDemandRendering: true);
			}
			stringWriter.Write("var g_objHasFormPostedBack_" + FormID + "=" + ((Page.IsPostBack || _document.Solution.Information.IsWorkflowForm) ? "true" : "false") + ";");
			string text = "g_objCurrentFormData_" + FormID;
			stringWriter.Write("var " + text + " = ");
			_document.RenderResult(stringWriter, viewState);
			stringWriter.Write(";\n");
			stringWriter.Write("var g_objCurrentFormDataSelection = null;");
			_toolbar.RenderScriptData(stringWriter);
			if (!IsUserLicensedToRenderIPFS(_document.Solution))
			{
				stringWriter.Write("_InfoPath.isLicensed = false;");
			}
			stringWriter.Write(string.Format(CultureInfo.InvariantCulture, "ExecuteOrDelayUntilScriptLoaded(function(){{_InfoPath.ScriptRegistered(\"{0}\");}}, \"_InfoPathRegistered{0}\");", new object[1] { FormID }));
			stringWriter.Write(string.Format(CultureInfo.InvariantCulture, "NotifyScriptLoadedAndExecuteWaitingJobs(\"{0}\");", new object[1] { text }));
			SPPageContentManager.RegisterStartupScript((Control)this, typeof(XmlFormView), "_InfoPathLoadScripts_" + FormID, stringWriter.ToString());
		}
		PredownloadImages.Render(writer, _document);
		_toolbar.RenderHtml(writer, Toolbar.ToolbarPosition.Bottom);
		writer.RenderEndTag();
		if (flag2)
		{
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
		writer.RenderEndTag();
	}

	internal void SetListItemEditing(bool isDisplayPage, bool isFullPageForm)
	{
		_listItemEditingMode = true;
		_listItemDisplayPage = isDisplayPage;
		_listIsFullPageForm = isFullPageForm;
	}

	internal WebPartContextualInfo CreateWebPartContextualInfo(string ribbonID, bool isDisplayForm, bool isListItemForm)
	{
		if (_toolbar != null)
		{
			return _toolbar.CreateWebPartContextualInfo();
		}
		return Toolbar.CreateWebPartContextualInfo(isListItemForm, isDisplayForm, ribbonID);
	}

	internal object PlayEventLogInPartialTrust(RemoteExecutionContext context)
	{
		byte[] serializedSessionState = null;
		byte[] serializedVersionState = null;
		if (!string.IsNullOrEmpty(context.EventLogText))
		{
			Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog eventLog = new Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog();
			eventLog.LoadFromString(context.EventLogText);
			_document.PlayEventLog(eventLog, context.PartialPostback);
		}
		List<string> list = new List<string>();
		foreach (Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter dataAdapter in _document.DataAdapters)
		{
			if (dataAdapter.DataChangedThisPostback)
			{
				list.Add(dataAdapter.Name);
			}
		}
		_document.WriteSerializedState(out serializedSessionState, out serializedVersionState);
		Dictionary<string, ChildStateData> dirtyStateItems = ChildStateData.GetDirtyStateItems();
		return new RemoteExecutionResult(serializedSessionState, serializedVersionState, dirtyStateItems, list, _document.UserMessages, _document.SelectingControlId, _document.RoundtripFromWebPartConnection);
	}

	private void RunPostDataBindScript()
	{
		if (_postDataBindData == null || _document == null || _document.DataObjects == null)
		{
			return;
		}
		List<Exception> list = null;
		Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterListDataProvider dataAdapterListDataProvider = _document.Solution.DataAdapters.MainQueryAdapter as Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterListDataProvider;
		try
		{
			if (dataAdapterListDataProvider != null)
			{
				Dictionary<string, ListField> tempListFields = new Dictionary<string, ListField>(StringComparer.Ordinal);
				XPathNavigator xPathNavigator = _document.MainXml.CreateNavigator().SelectSingleNode("//*[local-name() = 'dataFields']");
				if (xPathNavigator == null)
				{
					return;
				}
				XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode("*[local-name()='SharePointListItem_RW']");
				if (xPathNavigator2 == null)
				{
					return;
				}
				list = RunPostDataBindScriptListBound(dataAdapterListDataProvider, tempListFields, xPathNavigator2);
			}
			else
			{
				list = RunPostDataBindScriptNonListBound();
			}
		}
		catch (ArgumentNullException item)
		{
			if (list == null)
			{
				list = new List<Exception>(1);
			}
			list.Add(item);
		}
		catch (InvalidOperationException item2)
		{
			if (list == null)
			{
				list = new List<Exception>(1);
			}
			list.Add(item2);
		}
		catch (NullReferenceException item3)
		{
			if (list == null)
			{
				list = new List<Exception>(1);
			}
			list.Add(item3);
		}
		if (list != null && list.Count != 0)
		{
			SetWebPartInlineErrorMessage(InfoPathResourceManager.Ids.BrowserFormWebPartPartToPartDataError);
		}
		_postDataBindData = null;
	}

	private List<Exception> RunPostDataBindScriptNonListBound()
	{
		List<Exception> exceptions = null;
		PartToPartScript partToPartScript = new PartToPartScript();
		Dictionary<string, WebPartPromotedField> inputFields = _document.Solution.WebPartFields.InputFields;
		XmlNamespaceManager xsfBasedNamespaceManager = _document.Solution.XPathManager.XsfBasedNamespaceManager;
		foreach (DictionaryEntry postDataBindDatum in _postDataBindData)
		{
			string key = postDataBindDatum.Key as string;
			if (inputFields.TryGetValue(key, out var value))
			{
				string text = postDataBindDatum.Value as string;
				if (text == null)
				{
					text = string.Empty;
				}
				partToPartScript.Add(new SetNodeValue(xsfBasedNamespaceManager, value.Node, text));
			}
		}
		partToPartScript.TryExecute(_document, out exceptions);
		return exceptions;
	}

	private List<Exception> RunPostDataBindScriptListBound(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterListDataProvider mainQueryAdapter, Dictionary<string, ListField> tempListFields, XPathNavigator fieldItem)
	{
		List<Exception> list = null;
		foreach (ListField listField in mainQueryAdapter.ListFields)
		{
			if (listField != null && !string.IsNullOrEmpty(listField.FieldInternalName))
			{
				ItemFieldConnector fieldConnector = ItemFieldConnector.GetFieldConnector(listField);
				if (fieldConnector.CanUseInInputP2P())
				{
					tempListFields.Add(listField.FieldInternalName, listField);
				}
			}
		}
		foreach (DictionaryEntry postDataBindDatum in _postDataBindData)
		{
			string key = postDataBindDatum.Key as string;
			string text = postDataBindDatum.Value as string;
			if (text == null)
			{
				text = string.Empty;
			}
			if (tempListFields.TryGetValue(key, out var value))
			{
				try
				{
					ItemFieldConnector fieldConnector2 = ItemFieldConnector.GetFieldConnector(value);
					fieldConnector2.SetValueByFieldInformation(value, text, fieldItem);
				}
				catch (InfoPathLocalizedException item)
				{
					if (list == null)
					{
						list = new List<Exception>();
					}
					list.Add(item);
				}
				catch (ArgumentNullException item2)
				{
					if (list == null)
					{
						list = new List<Exception>();
					}
					list.Add(item2);
				}
				catch (InvalidOperationException item3)
				{
					if (list == null)
					{
						list = new List<Exception>();
					}
					list.Add(item3);
				}
				catch (NullReferenceException item4)
				{
					if (list == null)
					{
						list = new List<Exception>();
					}
					list.Add(item4);
				}
			}
			else
			{
				if (list == null)
				{
					list = new List<Exception>();
				}
				list.Add(new InvalidOperationException());
			}
		}
		return list;
	}

	internal void SetPartToPartConnections(List<RowCallback> consumerCallbacks, IDictionary dataFromProvider)
	{
		if (_document != null)
		{
			_document.HostInformation.ProvidesWebPartData = ProvidesWebPartData;
			_document.HostInformation.WebPartDetailsForm = WebPartDetailsForm;
		}
		_postDataBindCallbacks = consumerCallbacks;
		_postDataBindData = dataFromProvider;
		if (_dataBindCalled)
		{
			RunWebPartDataConnections();
		}
	}

	internal DataRowView GenerateWebPartData()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		if (_document == null || _document.DataObjects == null || _document.MainXml == null)
		{
			return null;
		}
		try
		{
			if (_document.Solution.DataAdapters.MainQueryAdapter is Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterListDataProvider dataAdapterListDataProvider)
			{
				XPathNavigator xPathNavigator = _document.MainXml.CreateNavigator().SelectSingleNode("//*[local-name() = 'dataFields']");
				if (xPathNavigator == null)
				{
					SetWebPartInlineErrorMessage(InfoPathResourceManager.Ids.BrowserFormWebPartPartToPartDataError);
					return null;
				}
				XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode("*[local-name()='SharePointListItem_RW']");
				if (xPathNavigator2 == null)
				{
					SetWebPartInlineErrorMessage(InfoPathResourceManager.Ids.BrowserFormWebPartPartToPartDataError);
					return null;
				}
				foreach (ListField listField in dataAdapterListDataProvider.ListFields)
				{
					ItemFieldConnector fieldConnector = ItemFieldConnector.GetFieldConnector(listField);
					if (fieldConnector.CanUseInOutputP2P())
					{
						string valueByFieldInformation = fieldConnector.GetValueByFieldInformation(_document, listField, xPathNavigator2);
						dictionary[listField.FieldInternalName] = valueByFieldInformation;
					}
				}
			}
			else
			{
				Dictionary<string, WebPartPromotedField> outputFields = _document.Solution.WebPartFields.OutputFields;
				XmlNamespaceManager xsfBasedNamespaceManager = _document.Solution.XPathManager.XsfBasedNamespaceManager;
				XPathNavigator navigator = _document.MainXml.CreateNavigator();
				foreach (KeyValuePair<string, WebPartPromotedField> item in outputFields)
				{
					WebPartPromotedField value = item.Value;
					XPathNavigator node = SetNodeValue.GetNode(navigator, xsfBasedNamespaceManager, value.Node);
					if (node != null)
					{
						dictionary[value.Name] = node.Value;
					}
					else
					{
						dictionary[value.Name] = null;
					}
				}
			}
			DataTable providerTable = _parentWebPart.ProviderTable;
			bool flag = _previouslySentData == null;
			providerTable.Clear();
			DataRow dataRow = providerTable.NewRow();
			foreach (KeyValuePair<string, string> item2 in dictionary)
			{
				if (providerTable.Columns.Contains(item2.Key))
				{
					dataRow[item2.Key] = item2.Value;
					if (_previouslySentData != null && _previouslySentData.TryGetValue(item2.Key, out var value2) && !string.Equals(value2, item2.Value, StringComparison.Ordinal))
					{
						flag = true;
					}
				}
				else
				{
					SetWebPartInlineErrorMessage(InfoPathResourceManager.Ids.BrowserFormWebPartPartToPartDataError);
				}
			}
			providerTable.Rows.Add(dataRow);
			dataRow.AcceptChanges();
			providerTable.AcceptChanges();
			if (flag)
			{
				_previouslySentData = dictionary;
				return providerTable.DefaultView[0];
			}
			return null;
		}
		catch (InfoPathException)
		{
			SetWebPartInlineErrorMessage(InfoPathResourceManager.Ids.BrowserFormWebPartPartToPartDataError);
		}
		catch (ArgumentException)
		{
			SetWebPartInlineErrorMessage(InfoPathResourceManager.Ids.BrowserFormWebPartPartToPartDataError);
		}
		return null;
	}

	private void SetWebPartInlineErrorMessage(InfoPathResourceManager.Ids id)
	{
		if (_parentWebPart != null)
		{
			_parentWebPart.SetInlineErrorMessage(InfoPathResourceManager.GetString(id, InfoPathResourceManager.Conversion.None), fatalMessage: false);
		}
	}

	internal void RunWebPartDataConnections()
	{
		if (_parentWebPart == null || _document == null)
		{
			return;
		}
		using (new GlobalStorageContext(FormID))
		{
			RunPostDataBindScript();
			if (_parentWebPart.ProvidesCrossPageData)
			{
				string eventLogText = GetEventLogText(SerializationFieldID);
				Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog eventLog = null;
				if (!string.IsNullOrEmpty(eventLogText))
				{
					eventLog = new Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog();
					try
					{
						eventLog.LoadFromString(eventLogText);
					}
					catch (InfoPathLocalizedException ex)
					{
						ULS.SendTraceTag(1831876469u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlFormView: Unable to parse event log - " + ex.Message);
						eventLog = null;
					}
					catch (ArgumentException ex2)
					{
						ULS.SendTraceTag(1831876470u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlFormView: Unable to parse event log - " + ex2.Message);
						eventLog = null;
					}
				}
				if (eventLog == null || eventLog.Events == null || eventLog.Events.Count <= 1)
				{
					ULS.SendTraceTag(1831876471u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "XmlFormView: Blocking cross page connection from firing.");
					_document.RoundtripFromWebPartConnection = false;
					return;
				}
			}
			if ((!_document.RoundtripFromWebPartConnection && !_parentWebPart.SendDataOnPostback) || _postDataBindCallbacks == null)
			{
				return;
			}
			DataRowView dataRowView = GenerateWebPartData();
			if (dataRowView == null)
			{
				return;
			}
			foreach (RowCallback postDataBindCallback in _postDataBindCallbacks)
			{
				postDataBindCallback(dataRowView);
			}
		}
	}

	internal void SetPostLoadScript(PartToPartScript script)
	{
		_postLoadScript = script;
	}

	internal static string GetPageTitle(Solution solution, DocumentMetaInformation documentMetaInformation)
	{
		if (documentMetaInformation == null)
		{
			return solution.Information.Caption + " - " + InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.NewForm);
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(FilePathUtils.GetFileNameFromUriNoEncoding(documentMetaInformation.AbsoluteDocumentLocation));
		return solution.Information.Caption + " - " + fileNameWithoutExtension;
	}

	private Document.OpenParameters GetDocumentOpenParams()
	{
		Document.OpenParameters openParameters = new Document.OpenParameters();
		string text = Page.Request.Form[InfoPathContinueLoadingId];
		openParameters.CheckVersionUpgrade = text == null || !text.Equals("1");
		openParameters.ContinueWithVersionUpgrade = text?.Equals("1") ?? false;
		if (ListItemEditingMode)
		{
			openParameters.SetListItemEditing(ListItemDisplayPage, IsFullPageForm);
		}
		openParameters.ReadOnlyRendering = ReadOnlyRendering;
		openParameters.PostLoadScript = _postLoadScript;
		openParameters.DefaultView = DefaultView;
		openParameters.FormID = FormID;
		return openParameters;
	}

	private bool PartialTrustExecutionRequired(Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog eventLog, out Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog mainProcessOnlyEvents)
	{
		mainProcessOnlyEvents = null;
		if (_document.Solution.Information.IsPartialTrustEnabled)
		{
			SPSite site = SiteAndWebCache.Fetch().EnsureRequestSite();
			PartialTrustExecutorHelper.EnsureUserCodeServiceAvailability(site);
			if (_document.OptimizedForFirstRequest)
			{
				return false;
			}
			PartialTrustOptimizer partialTrustOptimizer = new PartialTrustOptimizer(_document);
			if (!partialTrustOptimizer.RequiresPTCProcessing(eventLog))
			{
				return false;
			}
			mainProcessOnlyEvents = Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog.GetNonPTCEventLog(eventLog);
			if (eventLog == null)
			{
				return _document.LoadingActionsPending;
			}
			if (mainProcessOnlyEvents != null && mainProcessOnlyEvents.Events.Count >= eventLog.Events.Count)
			{
				return partialTrustOptimizer.RequiresPTCProcessing(eventLog);
			}
			return true;
		}
		return false;
	}

	private void PlayEventLogInPartialTrust(string eventLogText, Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog eventLog, EventLogStart eventLogStart)
	{
		SPSite site = SiteAndWebCache.Fetch().EnsureRequestSite();
		PartialTrustExecutorHelper.EnsureUserCodeServiceAvailability(site);
		RemoteExecutionContext remoteExecutionContext = null;
		if (eventLog != null)
		{
			EnsureDataSourceControl(_document);
			CustomControlsState.AddNewDataBoundControlsToPage(this, _document, PrintWindow || ReadOnlyRendering);
		}
		List<InfoPathDataBoundControl> dataBoundControlList = _document.DataBoundControlList;
		if (eventLogStart != null && !_document.CanaryCheckPassed)
		{
			Canary.VerifyCanary(_document.Solution, ContextSite, eventLogStart.UnverifiedCanaryValue);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		if (_queryParameters != null)
		{
			foreach (KeyValuePair<string, string> item in _queryParameters.BuildQueryParameterCollection())
			{
				dictionary.Add(item.Key, item.Value);
			}
		}
		try
		{
			remoteExecutionContext = new RemoteExecutionContext(NonAdminSolution.GetPtcSolutionId(_document), null);
			remoteExecutionContext.PrepareDataForRemote(_document, (!_document.LoadingActionsPending) ? Document.LoadingStatus.AfterLoadingEvent : Document.LoadingStatus.BeforeLoadingEvent, partialPostback: false, FormID, eventLogText, SaveLocation, eventLog, dictionary, GetDocumentOpenParams());
			RemoteExecutionResult remoteResult = PartialTrustExecutorHelper.PlayEventLogInRemote(_document.Solution.Information, _document.Solution.TemplateFingerprint, remoteExecutionContext, ContextSite.ID);
			_document = Document.RestoreFromRemoteContext(_document, remoteResult, Document.WebUrlFromContext(Context));
			EnsureDataSourceControl(_document);
			_document.CustomControlsState.RebindWebControls(dataBoundControlList);
		}
		catch (UserCodeExecutionException ex)
		{
			if (remoteExecutionContext != null)
			{
				RemoteExecutionResult remoteResult2 = new RemoteExecutionResult(remoteExecutionContext.SerializedState, remoteExecutionContext.SerializedVersionState, new Dictionary<string, ChildStateData>(StringComparer.Ordinal), new List<string>(), _document.UserMessages, _document.SelectingControlId, _document.RoundtripFromWebPartConnection);
				_document = Document.RestoreFromRemoteContext(_document, remoteResult2, Document.WebUrlFromContext(Context));
				_document.UserMessages.AddWarningMessage(ex.Message);
				return;
			}
			throw;
		}
	}
}
