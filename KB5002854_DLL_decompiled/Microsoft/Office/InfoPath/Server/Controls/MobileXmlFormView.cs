using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Controls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public sealed class MobileXmlFormView : MobileControl, INamingContainer
{
	internal delegate Document NewEditingSessionHandler(SPSite contextSite, FormServerPageQueryParameters queryParameters);

	[Flags]
	private enum ControlStage
	{
		None = 0,
		BeforeInit = 1,
		BeforeDataBind = 2,
		BeforeRender = 4,
		AfterRender = 8
	}

	private const string _idPrefix = "_IPF";

	private const string _infoPathDetectionResultFieldID = "ipDetectionID";

	private const string _infoPathDetectionResultFound = "ipfound";

	private const string _infoPathDetectionResultMissing = "ipmissing";

	internal const string ViewItemId = "V1_I1";

	internal EventLog _mobileEventLog;

	internal Event _commandEvent;

	internal bool _renderCloseMessage;

	private Document _documentRenderCloseMessage;

	private Document _document;

	private bool _propertiesChanged;

	private string _xsnLocation;

	private string _xmlLocation;

	private Uri _dataConnectionBaseUri;

	private string _saveLocation;

	private bool _saveLocationChanged;

	private List<string> _options;

	private string _rawOptions;

	private bool _optionsChanged;

	private XmlDocument _xmlDocument;

	private ErrorPageRenderer _errorPageRenderer;

	private string _error;

	private EventLogStart _eventLogStart;

	private bool _disableControl;

	private FormServerPageQueryParameters _queryParameters;

	private SPSite _contextSite;

	internal bool _dataBindCalled;

	private ControlStage _controlStage;

	private string InfoPathContinueLoadingId => FormID + "_InfoPathContinueLoading";

	internal FormServerPageQueryParameters QueryParameters
	{
		get
		{
			return _queryParameters;
		}
		set
		{
			MobilePage mobilePage = (MobilePage)Page;
			if (!mobilePage.HiddenVariables.Contains("__EventLogStart"))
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
				if (_queryParameters.Options.Count > 0)
				{
					OptionsInternal = new List<string>(_queryParameters.Options);
				}
			}
		}
	}

	internal string XsnLocation
	{
		get
		{
			if (string.IsNullOrEmpty(_xsnLocation) && EventLogStartEvent != null)
			{
				return EventLogStartEvent.XsnLocation;
			}
			if (_xsnLocation != null)
			{
				return _xsnLocation;
			}
			return string.Empty;
		}
		set
		{
			if (base.DesignMode)
			{
				_xsnLocation = value;
				return;
			}
			IsDocumentInStageProperty(ControlStage.BeforeInit | ControlStage.BeforeDataBind, "XsnLocation");
			_propertiesChanged = _propertiesChanged || XsnLocation != value;
			_xsnLocation = value;
		}
	}

	internal Uri DataConnectionBaseUrl
	{
		get
		{
			return _dataConnectionBaseUri;
		}
		set
		{
			IsDocumentInStageProperty(ControlStage.BeforeInit | ControlStage.BeforeDataBind, "DataConnectionBaseUrl");
			if ((value != null && !value.IsAbsoluteUri) || value.IsFile || value.IsUnc)
			{
				string errorMessage = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.RelativeQueryBaseUriMustBeAbsolute));
				throw new InfoPathException(errorMessage);
			}
			_dataConnectionBaseUri = value;
		}
	}

	internal string XmlLocation
	{
		get
		{
			if (string.IsNullOrEmpty(_xmlLocation) && EventLogStartEvent != null)
			{
				return EventLogStartEvent.XmlLocation;
			}
			if (_xmlLocation != null)
			{
				return _xmlLocation;
			}
			return string.Empty;
		}
		set
		{
			if (base.DesignMode)
			{
				_xmlLocation = value;
				return;
			}
			IsDocumentInStageProperty(ControlStage.BeforeInit | ControlStage.BeforeDataBind, "XmlLocation");
			_propertiesChanged = _propertiesChanged || _xmlLocation != value;
			_xmlLocation = value;
		}
	}

	[Browsable(false)]
	public XmlForm XmlForm
	{
		get
		{
			if (base.DesignMode)
			{
				return null;
			}
			if (_document == null)
			{
				return Document.XmlForm;
			}
			return (XmlForm)(object)_document.XmlFormHost;
		}
	}

	internal string SaveLocation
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
			if (base.DesignMode)
			{
				_saveLocation = value;
				return;
			}
			IsDocumentInStageProperty(ControlStage.BeforeInit | ControlStage.BeforeDataBind, "SaveLocation");
			_saveLocation = value;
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

	internal string Options
	{
		get
		{
			return _rawOptions;
		}
		set
		{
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
			IsDocumentInStageProperty(ControlStage.BeforeInit | ControlStage.BeforeDataBind, "Options");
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

	private EventLogStart EventLogStartEvent
	{
		get
		{
			if (_eventLogStart == null)
			{
				object obj = ((MobilePage)Page).HiddenVariables["__EventLogStart"];
				if (obj != null)
				{
					using (new GlobalStorageContext(FormID))
					{
						_eventLogStart = EventLogStart.ParseStartEventLogEntry(obj.ToString());
					}
				}
			}
			return _eventLogStart;
		}
	}

	internal bool DocumentLoaded => _document != null;

	internal string FormID => UniqueID;

	internal Document Document => _document;

	internal event NewEditingSessionHandler NewEditingSession;

	public MobileXmlFormView()
	{
		_controlStage = ControlStage.BeforeInit;
		_options = new List<string>();
		_xsnLocation = string.Empty;
		_xmlLocation = string.Empty;
		_saveLocation = string.Empty;
		_contextSite = SiteAndWebCache.Fetch().EnsureRequestSite();
	}

	internal void DisableControl()
	{
		_disableControl = true;
		Visible = false;
	}

	internal void EnableControl()
	{
		_disableControl = false;
		Visible = true;
	}

	internal void SetXmlDocument(XmlDocument xmlDocument)
	{
		_propertiesChanged = true;
		_xmlDocument = xmlDocument;
	}

	protected override void OnUnload(EventArgs e)
	{
		if (_document != null)
		{
			using (new GlobalStorageContext(FormID))
			{
				_document.ShutdownGlobalState();
			}
		}
		base.OnUnload(e);
	}

	protected override void OnInit(EventArgs e)
	{
		if (!base.DesignMode)
		{
			ValidateFormServerProperlyConfigured();
			base.OnInit(e);
		}
	}

	protected override void CreateChildControls()
	{
		using (new GlobalStorageContext(FormID))
		{
			ULS.SendTraceTag(1831874928u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "MobileXmlFormView: Entering CreateChildControls");
			base.CreateChildControls();
			if (base.DesignMode)
			{
				return;
			}
			try
			{
				EventLogStart eventLogStartEvent = EventLogStartEvent;
				if (EventLogStartEvent != null && DocumentSessionStateManager.IsAbandoned(Context, EventLogStartEvent))
				{
					DocumentSessionStateManager.Remove(Context, EventLogStartEvent.EditingId);
				}
				EnsureDocument(eventLogStartEvent);
			}
			catch (SessionClosedException ex)
			{
				_error = ex.Message;
				ULS.SendTraceTag(1831874930u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Mobile render failed - session was already closed: {0}", ex.Message);
			}
			catch (InfoPathQuiescedException ex2)
			{
				_error = ex2.Message;
				ULS.SendTraceTag(1831874931u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Mobile render failed - form was quiesced: {0}", ex2.Message);
			}
			catch (Microsoft.Office.InfoPath.Server.Util.ViewStateException ex3)
			{
				_error = ex3.Message;
				ULS.SendTraceTag(1831874932u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Mobile render failed - view state failure: {0}", ex3.Message);
			}
			catch (InfoPathLocalizedException ex4)
			{
				_error = ex4.Message;
				ULS.SendTraceTag(1831874933u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Mobile render failed: {0}", ex4.Message);
				if (EventLogStartEvent != null)
				{
					if (DocumentSessionStateManager.HasSessionState(Context, EventLogStartEvent.EditingId))
					{
						DocumentSessionStateManager.Remove(Context, EventLogStartEvent.EditingId);
					}
					MobilePage mobilePage = (MobilePage)Page;
					if (mobilePage.HiddenVariables.Contains("__EventLogStart"))
					{
						mobilePage.HiddenVariables.Remove("__EventLogStart");
					}
				}
			}
			if (_error == null && _document != null)
			{
				Controls.Clear();
				if (_document.UserMessages.HasDisplayMessages)
				{
					_document.UserMessages.RenderMobile(this, renderButton: true);
				}
				else
				{
					_document.RenderMobileResult(this);
				}
			}
			else if (_error != null)
			{
				SetEditingError(_error);
			}
			base.ChildControlsCreated = true;
			ULS.SendTraceTag(1831874934u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "MobileXmlFormView: Leaving CreateChildControls");
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (!SiteAndWebCache.Fetch().IsUserLicensedForIPFS())
		{
			SetEditingError(XmlFormView.RequiredUserLicenseMissingMessage);
		}
		if (_errorPageRenderer != null)
		{
			Controls.Clear();
			_errorPageRenderer.UserMessages.RenderMobile(this, renderButton: true);
		}
		else if (_document != null)
		{
			_document.RunAndHandleExceptions(delegate
			{
				if (_mobileEventLog != null || _commandEvent != null)
				{
					if (_commandEvent != null)
					{
						EnsureEventLog();
						_mobileEventLog.Add(_commandEvent);
						_commandEvent = null;
					}
					using (new GlobalStorageContext(FormID))
					{
						_document.PlayEventLog(_mobileEventLog, partialPostback: true);
					}
					_mobileEventLog = null;
				}
			});
			PlayServerMessages(EventLogStartEvent);
			if (_renderCloseMessage)
			{
				Controls.Clear();
				if (_documentRenderCloseMessage != null && _documentRenderCloseMessage.UserMessages.HasDisplayMessages)
				{
					Document documentRenderCloseMessage = _documentRenderCloseMessage;
					_documentRenderCloseMessage = null;
					documentRenderCloseMessage.UserMessages.RenderMobile(this, renderButton: false);
				}
				Label label = new Label();
				label.Text = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.XmlFormCloseMessage);
				label.ForeColor = Color.Black;
				Controls.Add(label);
			}
			else if (_document != null)
			{
				base.ChildControlsCreated = false;
				EnsureChildControls();
				MobilePage mobilePage = (MobilePage)Page;
				if (mobilePage.HiddenVariables.Contains("__EventLogStart"))
				{
					mobilePage.HiddenVariables.Remove("__EventLogStart");
				}
				else
				{
					_document.OriginalRequestUrl = Page.Request.Url.ToString();
				}
				string viewState;
				using (new GlobalStorageContext(FormID))
				{
					viewState = _document.PersistState(Context, sessionStateTransitionPermitted: true);
				}
				string value = EventLogStart.CreateEventLogStart(_document, viewState, isDocumentClosed: false);
				mobilePage.HiddenVariables.Add("__EventLogStart", value);
			}
		}
		base.OnPreRender(e);
	}

	protected override object SaveControlState()
	{
		return null;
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
			}
		}
	}

	private void CloseDocument(EventLogStart eventLogStart)
	{
		EnsureDocument(eventLogStart);
		if (_document != null)
		{
			Document document = _document;
			bool flag = false;
			_document.AbandonCurrentSession(shouldCloseimmediately: true);
			string urlToNavigateOnClose = _document.HostInformation.UrlToNavigateOnClose;
			_document = null;
			if (!string.IsNullOrEmpty(urlToNavigateOnClose))
			{
				DisableControl();
				flag = SPUtility.Redirect(urlToNavigateOnClose, (SPRedirectFlags)96, Context);
			}
			if (!flag)
			{
				EnableControl();
				_documentRenderCloseMessage = document;
				_renderCloseMessage = true;
			}
		}
	}

	private void EnsureDocument(EventLogStart eventLogStart)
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
			using (new RoundTripTimeMonitoredScope(RoundTripType.FormLoad))
			{
				FormInvocation formInvocation = new FormInvocation();
				if (StateMatchesEventLog(eventLogStart))
				{
					solutionIdentity = eventLogStart.SolutionId;
				}
				else if (IsAlreadyOpened())
				{
					bool isClientOnlyCrossServer = false;
					if (formInvocation.TryCreateSolutionMetaInformationByUrl(SiteAndWebCache.Fetch().EnsureRequestSite(), XsnLocation, out var solutionMetaInformation, out var _, out var _, out isClientOnlyCrossServer) && !isClientOnlyCrossServer)
					{
						solutionIdentity = solutionMetaInformation.SolutionId;
					}
					else if (isClientOnlyCrossServer)
					{
						throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCrossServer);
					}
				}
				if (solutionIdentity == null)
				{
					StartNewEditingSession();
					return;
				}
				Solution solutionById = SolutionCache.GetSolutionById(_contextSite, solutionIdentity);
				if (solutionById != null)
				{
					using (new GlobalStorageContext(FormID))
					{
						_document = Document.LoadFromSession(Context, _contextSite, eventLogStart, solutionById);
					}
					PostDocumentLoadProcessing();
				}
			}
		}
	}

	private void PostDocumentLoadProcessing()
	{
		if (_saveLocationChanged)
		{
			_document.SaveLocation = _saveLocation;
		}
		if (_optionsChanged)
		{
			_document.SetOptions(_options);
		}
		_document.AddDocumentMode(DocumentMode.HostRestricted);
	}

	private bool IsAlreadyOpened()
	{
		if (EventLogStartEvent != null && !string.IsNullOrEmpty(EventLogStartEvent.EditingId))
		{
			return true;
		}
		return false;
	}

	public void LoadDocument()
	{
		IsDocumentInStage(ControlStage.BeforeDataBind | ControlStage.BeforeRender, InfoPathResourceManager.Ids.XmlFormViewLoadDocumentCannotBeCalled);
		StartNewEditingSession();
	}

	private void IsDocumentInStage(ControlStage stage, InfoPathResourceManager.Ids exceptionID)
	{
		if ((_controlStage & stage) == 0)
		{
			throw new InfoPathException(InfoPathResourceManager.GetString(exceptionID));
		}
	}

	private void IsDocumentInStageProperty(ControlStage stage, string propertyName)
	{
		if ((_controlStage & stage) == 0)
		{
			string errorMessage = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.XmlFormViewPropertyCannotBeModified), new object[1] { propertyName });
			throw new InfoPathException(errorMessage);
		}
	}

	private void CheckSourceLocation()
	{
		string source = _queryParameters.Source;
		if (string.IsNullOrEmpty(source))
		{
			return;
		}
		string absoluteLocation = "";
		SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite(InfoPathResourceManager.Ids.ErrorRequestSiteMissing);
		using (new GlobalStorageContext(FormID))
		{
			if (!SiteAndWebCache.TryCreateAbsoluteUrl(val, source, SiteAndWebCache.UrlSyntaxType.PrefixSyntax, out absoluteLocation))
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.UrlMustBeAbsoluteOrSiteRelative, source);
			}
			if (!SiteAndWebCache.VerifyCrossSiteCollection(val, absoluteLocation))
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCrossSiteCollectionError, source);
			}
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSINVOCNAVIGATEONCLOSETOSOURCE);
		}
	}

	private void StartNewEditingSession()
	{
		try
		{
			CheckSourceLocation();
			if (_document != null)
			{
				_document.AbandonCurrentSession(shouldCloseimmediately: true);
				_document = null;
			}
			if (this.NewEditingSession != null)
			{
				_document = this.NewEditingSession(_contextSite, _queryParameters);
			}
			else
			{
				InfoPathXmlDocument infoPathXmlDocument = null;
				if (_xmlDocument != null)
				{
					infoPathXmlDocument = new InfoPathXmlDocument();
					using StringReader input = new StringReader(_xmlDocument.OuterXml);
					XmlTextReader xmlTextReader = new XmlTextReader(input);
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					infoPathXmlDocument.Load(xmlTextReader);
				}
				using (new RoundTripTimeMonitoredScope(RoundTripType.FormLoad))
				{
					FormInvocation formInvocation = new FormInvocation();
					bool isClientOnlyCrossServer = false;
					if (!formInvocation.TryFetchMetaInformation(_contextSite, _xmlLocation, _saveLocation, XsnLocation, infoPathXmlDocument, out var documentMetaInformation, out var solutionMetaInformation, out var absoluteSolutionLocation, out var error, out isClientOnlyCrossServer))
					{
						if (isClientOnlyCrossServer)
						{
							error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCrossServer);
						}
						if (!SetEditingError(error))
						{
							throw error;
						}
					}
					else if (!isClientOnlyCrossServer)
					{
						if (!DataBindInternal(solutionMetaInformation, documentMetaInformation, absoluteSolutionLocation, out _document))
						{
							return;
						}
					}
					else
					{
						error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCrossServer);
						if (!SetEditingError(error))
						{
							throw error;
						}
					}
				}
			}
			bool flag = false;
			if (_document != null)
			{
				FormsService formsService = FormsService.TryGetLocal();
				if ((SPPersistedObject)(object)formsService != (SPPersistedObject)null && _document.Solution.Information.SolutionId.Model == SolutionDeploymentModel.Admin)
				{
					FormTemplate formTemplate = formsService.FormTemplates.Item(_document.Solution.Information.SolutionId.Id);
					if ((SPPersistedObject)(object)formTemplate != (SPPersistedObject)null && formTemplate.SolutionVersions.TryGetValue(_document.Solution.Information.Version, out var value) && value != null)
					{
						flag = value.IsMobileEnabled;
					}
				}
			}
			if (_document != null && !flag)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.MobileErrorMobileRenderingNotEnabled);
			}
			if (_document != null)
			{
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSMOBILECOUNTSESSIONS);
				if (!string.IsNullOrEmpty(_queryParameters.Source))
				{
					SetUrlToNavigateOnClose(_queryParameters.Source, failInsteadOfIgnoreCrossSiteCall: true);
				}
				else if (!string.IsNullOrEmpty(Context.Request.Headers["Referer"]))
				{
					SetUrlToNavigateOnClose(Context.Request.Headers["Referer"], failInsteadOfIgnoreCrossSiteCall: false);
				}
				HostInformation hostInformation = _document.HostInformation;
				hostInformation.HasCloseHandler = false;
				hostInformation.LoadedFromXmlDocument = _xmlDocument != null;
				hostInformation.XmlLocation = XmlLocation;
				hostInformation.XsnLocation = XsnLocation;
				hostInformation.SaveLocation = SaveLocation;
				hostInformation.DataConnectionBaseUri = DataConnectionBaseUrl;
				PostDocumentLoadProcessing();
			}
		}
		catch (InfoPathVersionUpgradeException ex)
		{
			if (_document != null)
			{
				_document.AbandonCurrentSession(shouldCloseimmediately: true);
				_document = null;
			}
			SetEditingError(InfoPathResourceManager.Ids.VersionUpgradeTryOpenDocument);
			ULS.ShipAssertTag(1831875120u, ULSCat.msoulscat_formservices_runtime, false, "Mobile render failure: {0}", ex.Message);
		}
	}

	internal bool DataBindInternal(SolutionMetaInformation solutionMetaInformation, DocumentMetaInformation documentMetaInformation, string absoluteSolutionLocation, out Document document)
	{
		document = null;
		if (solutionMetaInformation == null)
		{
			SetEditingError(InfoPathResourceManager.Ids.XmlFormMissingSolution);
			return false;
		}
		Solution solutionById = SolutionCache.GetSolutionById(_contextSite, solutionMetaInformation.SolutionId);
		if (solutionById == null)
		{
			SetEditingError(InfoPathResourceManager.Ids.XmlFormMissingSolution);
			return false;
		}
		Document.OpenParameters openParameters = new Document.OpenParameters();
		string text = Page.Request.Form[InfoPathContinueLoadingId];
		openParameters.CheckVersionUpgrade = text == null || !text.Equals("1");
		openParameters.ContinueWithVersionUpgrade = text?.Equals("1") ?? false;
		openParameters.FormID = FormID;
		if (documentMetaInformation != null)
		{
			documentMetaInformation.AbsoluteSolutionLocation = absoluteSolutionLocation;
			documentMetaInformation.SaveLocation = SaveLocation;
			document = Document.OpenDocumentWithSolution(Context, _contextSite, solutionById, documentMetaInformation, OnInitialize, openParameters);
			return true;
		}
		InfoPathXmlDocument document2 = solutionById.Files.InstantiateTemplateFile();
		documentMetaInformation = new DocumentMetaInformation(document2);
		documentMetaInformation.AbsoluteSolutionLocation = absoluteSolutionLocation;
		documentMetaInformation.SaveLocation = SaveLocation;
		using (new GlobalStorageContext(FormID))
		{
			document = Document.NewFromSolution(Context, _contextSite, solutionById, documentMetaInformation, disableFirstRequestOptization: true, OnInitialize, openParameters);
		}
		return true;
	}

	private void OnInitialize(Document document, Dictionary<string, string> intputParameters)
	{
	}

	internal void SetEditingError(InfoPathResourceManager.Ids errorMessage)
	{
		_errorPageRenderer = ErrorPageRenderer.GetRendererForInfoPathResource(Context, errorMessage);
	}

	internal void SetEditingError(string errorMessage)
	{
		_errorPageRenderer = ErrorPageRenderer.GetRendererForErrorMessage(Context, errorMessage);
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
		if (eventLogStart.XmlLocation != XmlLocation)
		{
			return false;
		}
		return true;
	}

	internal void SetUrlToNavigateOnClose(string urlToNavigateOnClose, bool failInsteadOfIgnoreCrossSiteCall)
	{
		ErrorPageRenderer errorPageRenderer = _document.SetUrlToNavigateOnClose(_contextSite, Context, urlToNavigateOnClose, failInsteadOfIgnoreCrossSiteCall);
		if (errorPageRenderer != null)
		{
			_errorPageRenderer = errorPageRenderer;
		}
	}

	private static void ValidateFormServerProperlyConfigured()
	{
		if (!StateManager.CanIssueNewSession)
		{
			ULS.SendTraceTag(1831875121u, ULSCat.msoulscat_formservices_runtime_stateservice, ULSTraceLevel.High, "The FormServer is not configured properly: The StateService cannot issue a new session, either because no StateServiceApplicationProxy is bound to the current webapp, or because no online and unpaused databases could be found.");
			Monitoring.LogEventTag(1831875122u, MonitoringEvent.IpfsStateServiceMisconfigured);
			throw new InfoPathException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormServerConfigurationNoSessionState));
		}
	}

	internal void EnsureEventLog()
	{
		if (_mobileEventLog == null)
		{
			_mobileEventLog = new EventLog();
			_mobileEventLog.Add(EventLogStartEvent);
		}
	}

	internal void OnSectionZoomIn(object sender, EventArgs e)
	{
		if (_document != null)
		{
			Command command = (Command)sender;
			string mobileViewPosition = command.ID.ToString().Substring("Zoom_Item_".ToString().Length);
			_document.MobileViewPosition = mobileViewPosition;
		}
	}

	internal void OnAddItem(object sender, EventArgs e)
	{
		if (_document != null)
		{
			Command command = (Command)sender;
			string containerId = command.ID.ToString().Substring("Add_Item_".ToString().Length);
			_commandEvent = new EventXCollectionInsertAfter(containerId, "", "new");
		}
	}

	internal void OnDeleteItem(object sender, EventArgs e)
	{
		if (_document != null)
		{
			Command command = (Command)sender;
			string controlId = command.ID.ToString().Substring("Delete_Item_".ToString().Length);
			_commandEvent = new EventXCollectionRemove(controlId);
			ZoomOutSection();
		}
	}

	internal void OnSwitchItem(object sender, EventArgs args)
	{
		if (_document != null)
		{
			Command command = (Command)sender;
			string id = command.ID.ToString().Substring("Go_".ToString().Length);
			SelectionList selectionList = (SelectionList)FindControl(id);
			MobileListItem mobileListItem = (MobileListItem)selectionList.Selection.DataItem;
			_document.MobileViewPosition = mobileListItem.Value;
		}
	}

	internal void OnOK(object sender, EventArgs e)
	{
		if (_document != null && _document.MobileViewPosition.Length > "V1_I1".Length)
		{
			ZoomOutSection();
		}
	}

	internal void ZoomOutSection()
	{
		int length = _document.MobileViewPosition.LastIndexOf("_", StringComparison.Ordinal);
		_document.MobileViewPosition = _document.MobileViewPosition.Substring(0, length);
		length = _document.MobileViewPosition.LastIndexOf("_", StringComparison.Ordinal);
		_document.MobileViewPosition = _document.MobileViewPosition.Substring(0, length);
		if (_document.MobileViewPosition.Length < "V1_I1".Length)
		{
			_document.MobileViewPosition = "V1_I1";
		}
	}

	internal void OnSubmit(object source, EventArgs e)
	{
		EnsureEventLog();
		_commandEvent = EventLog.CreateEvent(EventType.Submit);
	}

	internal void OnClose(object source, EventArgs e)
	{
		if (DocumentLoaded)
		{
			_commandEvent = new EventClose(EventClose.SaveStatus.DoNotSave);
		}
	}

	internal void OnTextBoxChanged(object source, EventArgs e)
	{
		EnsureEventLog();
		System.Web.UI.MobileControls.TextBox textBox = (System.Web.UI.MobileControls.TextBox)source;
		_mobileEventLog.Add(new EventChange(textBox.ID, textBox.Text));
	}

	internal void OnListBoxChanged(object source, EventArgs e)
	{
		EnsureEventLog();
		SelectionList selectionList = (SelectionList)source;
		MobileListItem selection = selectionList.Selection;
		if (selection != null)
		{
			string value;
			if (selection.DataItem != null)
			{
				MobileListItem mobileListItem = (MobileListItem)selection.DataItem;
				value = mobileListItem.Value;
			}
			else
			{
				value = selection.Value;
			}
			_mobileEventLog.Add(new EventChange(selectionList.ID, value));
		}
	}

	internal void OnCheckBoxChanged(object source, EventArgs e)
	{
		EnsureEventLog();
		SelectionList selectionList = (SelectionList)source;
		MobileListItem mobileListItem = selectionList.Items[0];
		_mobileEventLog.Add(new EventChange(selectionList.ID, mobileListItem.Selected ? CheckBox.MobileGetCheckBoxItemOnValue(mobileListItem.Value) : CheckBox.MobileGetCheckBoxItemOffValue(mobileListItem.Value)));
	}

	internal void OnButtonClicked(object source, EventArgs e)
	{
		EnsureEventLog();
		Command command = (Command)source;
		_commandEvent = new EventClick(command.ID, _document.MobileViewPosition);
	}

	internal void OnSwitchView(object source, EventArgs args)
	{
		SelectionList selectionList = (SelectionList)FindControl("Views");
		MobileListItem mobileListItem = (MobileListItem)selectionList.Selection.DataItem;
		if (DocumentLoaded)
		{
			EnsureEventLog();
			EventSwitchView eventSwitchView = new EventSwitchView();
			int num = Convert.ToInt32(mobileListItem.Value, CultureInfo.InvariantCulture);
			if (num >= 0 && num < Document.Solution.Views.Count)
			{
				eventSwitchView.ViewName = Document.Solution.Views[num].Name;
				_mobileEventLog.Add(eventSwitchView);
				_document.MobileViewPosition = "V1_I1";
			}
		}
	}

	internal void OnUpdate(object source, EventArgs args)
	{
	}

	internal void OnStartOver(object source, EventArgs args)
	{
		StartNewEditingSession();
	}
}
