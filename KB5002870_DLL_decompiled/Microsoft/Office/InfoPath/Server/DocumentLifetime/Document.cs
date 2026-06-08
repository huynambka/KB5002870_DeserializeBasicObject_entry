using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using System.Web;
using System.Web.UI.MobileControls;
using System.Xml;
using System.Xml.XPath;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Dialogs;
using Microsoft.Office.InfoPath.Server.DocumentLifetime.PartToPartScript;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class Document : DocumentSessionState, IRenderContext
{
	internal delegate void AfterFormIDLoadedHandler(string formID);

	[Serializable]
	internal class OpenParameters
	{
		private bool _checkVersionUpgrade;

		private bool _continueWithVersionUpgrade;

		private bool _ignoreQuiescingStatus;

		private bool _isNewFromSolution;

		private bool _listItemEditingMode;

		private bool _listItemDisplayPage;

		private bool _listIsFullPageForm;

		private string _defaultView;

		private string _formId;

		[NonSerialized]
		private Microsoft.Office.InfoPath.Server.DocumentLifetime.PartToPartScript.PartToPartScript _postLoadScript;

		internal bool CheckVersionUpgrade
		{
			get
			{
				return _checkVersionUpgrade;
			}
			set
			{
				_checkVersionUpgrade = value;
			}
		}

		internal bool ContinueWithVersionUpgrade
		{
			get
			{
				return _continueWithVersionUpgrade;
			}
			set
			{
				_continueWithVersionUpgrade = value;
			}
		}

		internal bool IgnoreQuiescingStatus => _ignoreQuiescingStatus;

		internal bool IsNewFromSolution
		{
			get
			{
				return _isNewFromSolution;
			}
			set
			{
				_isNewFromSolution = value;
			}
		}

		internal bool ListItemEditingMode => _listItemEditingMode;

		internal bool ListItemDisplayPage => _listItemDisplayPage;

		internal bool IsFullPageForm => _listIsFullPageForm;

		internal bool ReadOnlyRendering { get; set; }

		internal Microsoft.Office.InfoPath.Server.DocumentLifetime.PartToPartScript.PartToPartScript PostLoadScript
		{
			get
			{
				return _postLoadScript;
			}
			set
			{
				_postLoadScript = value;
			}
		}

		internal string DefaultView
		{
			get
			{
				return _defaultView;
			}
			set
			{
				_defaultView = value;
			}
		}

		internal string FormID
		{
			get
			{
				return _formId;
			}
			set
			{
				_formId = value;
			}
		}

		internal OpenParameters()
		{
			_checkVersionUpgrade = true;
		}

		internal void SetIgnoreQuiescing()
		{
			_ignoreQuiescingStatus = true;
		}

		internal void SetListItemEditing(bool isDisplayPage, bool listIsFullPageForm)
		{
			_listItemEditingMode = true;
			_listItemDisplayPage = isDisplayPage;
			_listIsFullPageForm = listIsFullPageForm;
		}
	}

	internal enum VersionUpgradePromptReason
	{
		DocumentVersionGreater,
		ContinueXslUpgradeForSignedDocument
	}

	internal enum CustomControlsCache
	{
		ConverterCache,
		RenderCache
	}

	internal enum LoadingStatus
	{
		BeforeLoadingEvent,
		AfterLoadingEvent
	}

	private sealed class LiveCountHolder
	{
		private static int _count;

		private static FormServerPerfmonManager _perfmonManager = FormServer.PerfmonManager;

		internal LiveCountHolder()
		{
			Interlocked.Increment(ref _count);
			ULS.PerfmonInstanceSet(_perfmonManager.TotalsHandle, PCID.IpfsInstanceLiveDocumentObjects, _count);
		}

		~LiveCountHolder()
		{
			Interlocked.Decrement(ref _count);
			ULS.PerfmonInstanceSet(_perfmonManager.TotalsHandle, PCID.IpfsInstanceLiveDocumentObjects, _count);
		}
	}

	internal delegate void OnInitializeCallback(Document document, Dictionary<string, string> intputParameters);

	internal class AddDocumentModeWrapper : IDisposable
	{
		private bool _documentModeAdded;

		private DocumentMode _documentMode;

		private Document _document;

		internal AddDocumentModeWrapper(Document document, DocumentMode mode)
		{
			_documentMode = mode;
			_document = document;
			if (!_document.IsDocumentInMode(_documentMode))
			{
				_documentModeAdded = true;
				_document.AddDocumentMode(_documentMode);
			}
		}

		public void Dispose()
		{
			if (_documentModeAdded)
			{
				_document.RemoveDocumentMode(_documentMode);
				_documentModeAdded = false;
			}
		}
	}

	internal class RemoveDocumentModeWrapper : IDisposable
	{
		private bool _documentModeRemoved;

		private DocumentMode _documentMode;

		private Document _document;

		internal RemoveDocumentModeWrapper(Document document, DocumentMode mode)
		{
			_documentMode = mode;
			_document = document;
			if (_document.IsDocumentInMode(_documentMode))
			{
				_document.RemoveDocumentMode(_documentMode);
				_documentModeRemoved = true;
			}
		}

		public void Dispose()
		{
			if (_documentModeRemoved)
			{
				_document.AddDocumentMode(_documentMode);
			}
		}
	}

	private class AllowReturnFakeBase64Data : IDisposable
	{
		private Document _document;

		private bool _originalValue;

		private bool _valueChanged;

		internal AllowReturnFakeBase64Data(Document document, bool allowFakeData)
		{
			_document = document;
			if (allowFakeData != _document.AllowedReturnFakeBase64Data)
			{
				_originalValue = _document.AllowedReturnFakeBase64Data;
				_valueChanged = true;
				_document.AllowedReturnFakeBase64Data = allowFakeData;
			}
		}

		void IDisposable.Dispose()
		{
			if (_valueChanged)
			{
				_document.AllowedReturnFakeBase64Data = _originalValue;
			}
		}
	}

	internal enum SaveType
	{
		Save,
		Draft,
		Disabled
	}

	internal const string WSSAccessibilityFeature = "WSS_AccessibilityFeature";

	private const string EditingSessionId_Conversion = "StateKey_ConversionTime";

	private const string OptionDisableSave = "DisableSave";

	private string _dataSourceControlID;

	internal AfterFormIDLoadedHandler AfterFormIDLoadedCallback;

	private List<InfoPathDataBoundControl> _boundControlList;

	private LiveCountHolder _liveCountHolder = new LiveCountHolder();

	private Solution _solution;

	private XmlNotificationManager _xmlEventNotifier;

	private Browser _currentBrowser;

	private int _currentBrowserRmj;

	private bool _focusFirstInvalidControl;

	private string _webUrl;

	private string _serverUrl;

	private string _listUrl;

	private bool _optimizedForFirstRequest;

	private bool _viewSwitched;

	private bool _wasSavedOrSubmitted;

	private bool _roundtripFromWebPartConnection;

	private PostSubmitAction _postSubmitAction;

	private UserMessages _userMessages;

	private CalculationsState _calculationsState;

	private MultipleBindingState _multipleBindingState;

	private RulesState _rulesState;

	private bool _renderPrintView;

	private bool _canaryCheckPassed;

	private string _canaryValue;

	private SPSite _contextSite;

	private PerformanceAgent _performanceAgent;

	private bool _rulesDBMode;

	private bool _allowOnInitCalculations = true;

	private bool _rulesSubmitInProgress;

	private bool _isPostBack;

	private bool _currentRequestTerminated;

	private bool _currentSessionTerminated;

	private bool _restoredFromPTC;

	private bool _allowReturnFakeBase64Data;

	private List<XPathNavigator> _dataSetReadOnlyExclusionFields;

	private XmlFormHost _xmlFormHost;

	private OnAfterSubmit _onAfterSubmit;

	private DocumentReliability _reliability;

	private ProcessorObject _processorObject;

	private string _editingSessionId;

	private DocumentMode _doumentMode;

	private StopWatch _stopWatch;

	private bool _isAccessibleModeEnabled;

	private bool _loadingActionsPending;

	private string _selectingControlId = string.Empty;

	private static SqmBucketData<SQMDP>[] SessionStateSizeSqmBucket = new SqmBucketData<SQMDP>[17]
	{
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSTATESIZE0TO7000B, 0uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSTATESIZE7000BTO10KB, 7000uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSTATESIZE10TO20KB, 10240uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSTATESIZE20TO30KB, 20480uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSTATESIZE30TO40KB, 30720uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSTATESIZE40TO50KB, 40960uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSTATESIZE50TO60KB, 51200uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSTATESIZE60TO70KB, 61440uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSTATESIZE70TO100KB, 71680uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSTATESIZE100TO200KB, 102400uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSTATESIZE200TO500KB, 204800uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSTATESIZE500TO1000KB, 512000uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSTATESIZE1000TO2000KB, 1024000uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSTATESIZE2000TO5000KB, 2048000uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSTATESIZE5000TO10000KB, 5120000uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSTATESIZE10000TO50000KB, 10240000uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSTATESIZEGREATERTHAN50000KB, 51200000uL)
	};

	private bool _allowXmlEventPropagation;

	private int _calculationTimeoutMs;

	private ExpFeatureId[] _flightedFeatures;

	internal string DataSourceControlID
	{
		get
		{
			return _dataSourceControlID;
		}
		set
		{
			_dataSourceControlID = value;
		}
	}

	internal List<InfoPathDataBoundControl> DataBoundControlList
	{
		get
		{
			return _boundControlList;
		}
		set
		{
			_boundControlList = value;
		}
	}

	internal override string SaveLocation
	{
		set
		{
			string absoluteLocation = "";
			if (!string.IsNullOrEmpty(value))
			{
				if (!SiteAndWebCache.TryCreateAbsoluteUrl(ContextSite, value, SiteAndWebCache.UrlSyntaxType.PrefixSyntax, out absoluteLocation))
				{
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.SaveAsBadSaveLocation, value);
				}
				if (!SiteAndWebCache.VerifyCrossSiteCollection(ContextSite, absoluteLocation))
				{
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCrossSiteCollectionError, value);
				}
			}
			base.SaveLocation = absoluteLocation;
		}
	}

	internal override XmlNamespaceManager UserNamespaceManager
	{
		get
		{
			if (base.UserNamespaceManager == null)
			{
				XmlNamespaceManager xsfBasedNamespaceManager = Solution.XPathManager.XsfBasedNamespaceManager;
				base.UserNamespaceManager = new XmlNamespaceManager(new NameTable());
				foreach (KeyValuePair<string, string> item in xsfBasedNamespaceManager.GetNamespacesInScope(XmlNamespaceScope.Local))
				{
					base.UserNamespaceManager.AddNamespace(item.Key, item.Value);
				}
			}
			return base.UserNamespaceManager;
		}
	}

	internal override string MobileViewPosition
	{
		get
		{
			if (base.MobileViewPosition == null)
			{
				return "V1_I1";
			}
			return base.MobileViewPosition;
		}
	}

	internal OnAfterSubmit OnAfterSubmit
	{
		get
		{
			return _onAfterSubmit;
		}
		set
		{
			_onAfterSubmit = value;
		}
	}

	internal DocumentMode DocumentMode => _doumentMode;

	internal bool IsPostback
	{
		get
		{
			return _isPostBack;
		}
		set
		{
			_isPostBack = value;
		}
	}

	internal bool CanaryCheckPassed => _canaryCheckPassed;

	internal string CanaryValue
	{
		get
		{
			return _canaryValue;
		}
		set
		{
			_canaryValue = value;
		}
	}

	internal bool OnInitCalculationsAllowed
	{
		get
		{
			return _allowOnInitCalculations;
		}
		set
		{
			_allowOnInitCalculations = value;
		}
	}

	internal bool RulesDBMode
	{
		get
		{
			return _rulesDBMode;
		}
		set
		{
			_rulesDBMode = value;
		}
	}

	internal bool RulesSubmitInProgress => _rulesSubmitInProgress;

	internal static string Direction => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.Direction);

	internal StopWatch StopWatch
	{
		get
		{
			if (_stopWatch == null)
			{
				_stopWatch = new StopWatch();
			}
			return _stopWatch;
		}
	}

	public bool CurrentSessionTerminated => _currentSessionTerminated;

	internal bool AllowXmlEventPropagation
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return _allowXmlEventPropagation;
			}
			return XmlEventPropagationAllowed();
		}
		set
		{
			_allowXmlEventPropagation = value;
		}
	}

	internal int CalculationTimeoutMs
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return _calculationTimeoutMs;
			}
			return ComputeCalculationTimeoutMs();
		}
		set
		{
			_calculationTimeoutMs = value;
		}
	}

	internal XmlDocument MainXml => base.DataObjects[string.Empty].Xml;

	public Solution Solution => _solution;

	public Browser Browser => _currentBrowser;

	public int BrowserRmj => _currentBrowserRmj;

	internal PostSubmitAction PostSubmitAction => _postSubmitAction;

	internal bool ViewSwitched => _viewSwitched;

	internal bool WasSavedOrSubmitted
	{
		get
		{
			return _wasSavedOrSubmitted;
		}
		set
		{
			_wasSavedOrSubmitted = value;
		}
	}

	internal bool RoundtripFromWebPartConnection
	{
		get
		{
			return _roundtripFromWebPartConnection;
		}
		set
		{
			_roundtripFromWebPartConnection = value;
		}
	}

	internal CalculationsState CalculationsState => _calculationsState;

	public MultipleBindingState MultipleBindingState => _multipleBindingState;

	internal RulesState RulesState => _rulesState;

	internal DocumentReliability Reliability => _reliability;

	internal XmlNotificationManager XmlEventsNotifier => _xmlEventNotifier;

	internal string WebUrl => _webUrl;

	internal string ServerUrl => _serverUrl;

	internal string ListUrl
	{
		get
		{
			if (_listUrl == null)
			{
				_listUrl = GenerateListUrl();
			}
			return _listUrl;
		}
	}

	internal XmlFormHost XmlFormHost
	{
		get
		{
			return _xmlFormHost;
		}
		set
		{
			_xmlFormHost = value;
		}
	}

	internal ProcessorObject ProcessorObject => _processorObject;

	internal new static FormStateBag FormBag => GlobalStorage.GetItem<FormStateBag>(GlobalItems.FormState);

	internal static XmlForm XmlForm => GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm);

	internal bool RenderPrintView
	{
		get
		{
			return _renderPrintView;
		}
		set
		{
			if (_renderPrintView != value)
			{
				_renderPrintView = value;
				base.CustomControlsState.MapCustomControls();
			}
		}
	}

	public Microsoft.Office.InfoPath.Server.SolutionLifetime.View CurrentView
	{
		get
		{
			Microsoft.Office.InfoPath.Server.SolutionLifetime.View view = _solution.Views[base.CurrentViewName];
			if ((base.HostInformation.ReadOnlyRendering || RenderPrintView) && !string.IsNullOrEmpty(view.PrintViewName) && Solution.Views.TryGetValue(view.PrintViewName, out var value))
			{
				return value;
			}
			return view;
		}
		set
		{
			base.CurrentViewName = value.Name;
			base.CustomControlsState.MapCustomControls();
			_viewSwitched = true;
		}
	}

	public Microsoft.Office.InfoPath.Server.SolutionLifetime.View DefaultView
	{
		get
		{
			if (base.DefaultViewName != null)
			{
				return _solution.Views[base.DefaultViewName];
			}
			return _solution.Views.DefaultView;
		}
		set
		{
			base.DefaultViewName = value.Name;
		}
	}

	internal UserMessages UserMessages => _userMessages;

	internal string EditingSessionId => _editingSessionId;

	internal SPSite ContextSite => _contextSite;

	public bool IsAccessibleModeEnabled => _isAccessibleModeEnabled;

	internal bool OptimizedForFirstRequest => _optimizedForFirstRequest;

	internal bool AllowedReturnFakeBase64Data
	{
		get
		{
			return _allowReturnFakeBase64Data;
		}
		private set
		{
			_allowReturnFakeBase64Data = value;
		}
	}

	internal bool LoadingActionsPending => _loadingActionsPending;

	internal string SelectingControlId
	{
		get
		{
			return _selectingControlId;
		}
		set
		{
			_selectingControlId = value;
		}
	}

	internal bool HasSignature => Solution.SignatureDefinitions.Count > 0;

	Solution IRenderContext.Solution => Solution;

	Microsoft.Office.InfoPath.Server.SolutionLifetime.View IRenderContext.CurrentView => CurrentView;

	bool IRenderContext.RenderReadOnly => false;

	ErrorBoard IRenderContext.ErrorBoard => base.ErrorBoard;

	MultipleBindingState IRenderContext.MultipleBindingState => MultipleBindingState;

	Browser IRenderContext.Browser => Browser;

	List<int> IRenderContext.ConditionalFormattings => base.ConditionalFormattings;

	CustomControlsState IRenderContext.CustomControls => base.CustomControlsState;

	DataAdapters IRenderContext.DataAdapters => base.DataAdapters;

	TemplateType IRenderContext.TemplateType
	{
		get
		{
			if (base.HostInformation.ReadOnlyRendering || RenderPrintView)
			{
				return TemplateType.Print;
			}
			return TemplateType.Editing;
		}
	}

	bool IRenderContext.IsPostBack => _isPostBack;

	bool IRenderContext.IsAccessibleModeEnabled => IsAccessibleModeEnabled;

	internal SaveType SaveFeature
	{
		get
		{
			if (!FormServer.IsPremium || base.SaveDisabled || HasOption("DisableSave") || GetUniqueStringForCurrentUser() == null)
			{
				return SaveType.Disabled;
			}
			if (base.XmlLocation.Length == 0 && string.IsNullOrEmpty(SaveLocation))
			{
				return SaveType.Draft;
			}
			return SaveType.Save;
		}
	}

	private Document(string editingSessionId)
	{
		ULS.SendTraceTag(1831888998u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Creating document with editingSessionId: {0}", editingSessionId);
		_editingSessionId = editingSessionId;
		_userMessages = new UserMessages();
		_calculationsState = new CalculationsState();
		_multipleBindingState = new MultipleBindingState();
		_rulesState = new RulesState();
		base.HostInformation = new HostInformation();
		base.ConditionalFormattings = new List<int>();
		base.CustomControlsState = new CustomControlsState(this);
		base.Options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		base.ReportedLogEvents = new BitArray(3);
		base.XmlLocation = string.Empty;
		base.TimeLastModified = string.Empty;
		base.Base64DataStorage = new Base64DataStorage(this);
		base.ChildStateKeys = new Dictionary<string, DocumentChildState.StateInfo>(StringComparer.Ordinal);
		base.EditingSessionDateTimeCreation = DateTime.MaxValue;
	}

	private static Document CreateDocument(HttpContext context, SPSite contextSite, string editingSessionId, Solution solution, string webUrl)
	{
		if (context != null)
		{
			GlobalStorage.SetItem(GlobalItems.EditingSessionId, editingSessionId);
			if (string.Compare(context.Request.UserAgent, "InfoPathDA", StringComparison.OrdinalIgnoreCase) == 0)
			{
				throw new InfoPathException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterCannotAccessXsnError));
			}
		}
		Document document = new Document(editingSessionId);
		document.NowAsOfLoad = DateFormattingInfo.AdjustUtcToSPLocalTime(DateTime.UtcNow).ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
		document.TodayAsOfLoad = DateFormattingInfo.AdjustUtcToSPLocalTime(DateTime.UtcNow).Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
		document.DateTimeOfCreation = DateTime.UtcNow;
		if (!string.IsNullOrEmpty(webUrl))
		{
			document._serverUrl = GenerateServerUrl(webUrl);
		}
		if (solution.ExtensionFunctionWithExpensiveLookupExists)
		{
			document.CachedUserName = UserHost.GetCurrentUserAccountName();
		}
		else
		{
			document.CachedUserName = string.Empty;
		}
		document._contextSite = contextSite;
		document.NumberOfPostbacks = 0;
		document.UserMessages.OverrideErrorOnSubmit = false;
		document._webUrl = webUrl;
		document._solution = solution;
		document.SolutionVersion = solution.Information.Version;
		document.SolutionId = solution.Information.SolutionId;
		document._onAfterSubmit = solution.DataAdapters.OnAfterSubmit;
		document._performanceAgent = new PerformanceAgent(PerformanceAgent.AgentType.Job, solution);
		if (context != null)
		{
			HttpCookie httpCookie = context.Request.Cookies["WSS_AccessibilityFeature"];
			if (httpCookie != null && httpCookie.Value == "true")
			{
				document._isAccessibleModeEnabled = true;
			}
		}
		return document;
	}

	internal static string GetNewEditingSessionId()
	{
		if (GlobalStorage.GetItem<bool>(GlobalItems.IsConversionInProgress))
		{
			return "FirstRequestOptimization_Key";
		}
		string text = StateKey.GenerateKey().ToString();
		ULS.SendTraceTag(1831888999u, ULSCat.msoulscat_formservices_runtime_stateservice, ULSTraceLevel.Verbose, "KEY: " + text);
		return text;
	}

	internal static string GetCurrentEditingSessionId()
	{
		if (GlobalStorage.HasFormId && GlobalStorage.ContainsItem(GlobalItems.EditingSessionId))
		{
			return GlobalStorage.GetItem<string>(GlobalItems.EditingSessionId);
		}
		return null;
	}

	private static void VerifyFarmWideNewSessionsAllowed()
	{
		SessionStateService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SessionStateService>(string.Empty);
		if (value.QuiesceState != SessionStateService.QuiesceMode.Normal)
		{
			throw new InfoPathQuiescedException(InfoPathResourceManager.Ids.ErrorFarmQuiesced);
		}
	}

	private static void VerifyFarmWideExistingSessionsAllowed()
	{
		SessionStateService service = SessionStateService.GetService(SPFarm.Local);
		if (service.QuiesceState == SessionStateService.QuiesceMode.Quiesced)
		{
			throw new InfoPathQuiescedException(InfoPathResourceManager.Ids.ErrorFarmQuiesced);
		}
	}

	private void VerifyActiveSessionExpirationTime()
	{
		if ((DateTime.Now - base.EditingSessionDateTimeCreation).TotalMinutes > (double)FormsServiceHelper.ActiveSessionsTimeout)
		{
			AbandonCurrentSession(shouldCloseimmediately: true);
			throw new SessionClosedException(InfoPathResourceManager.Ids.ActiveSessionsTimeout);
		}
	}

	private static void VerifySolutionNewSessionsAllowed(Solution solution)
	{
		FormsService formsService = FormsService.TryGetLocal();
		if ((SPPersistedObject)(object)formsService != (SPPersistedObject)null && solution.Information.SolutionId.Model == SolutionDeploymentModel.Admin)
		{
			FormTemplate formTemplate = formsService.FormTemplates.Item(solution.Information.SolutionId.Id);
			if ((SPPersistedObject)(object)formTemplate != (SPPersistedObject)null && formTemplate.QuiesceStatus != FormTemplate.QuiesceMode.Normal)
			{
				string text = ((solution.Information.Caption != null) ? solution.Information.Caption : solution.Information.Name.ToString());
				throw new InfoPathQuiescedException(InfoPathResourceManager.Ids.ErrorSolutionQuiesced, text);
			}
		}
	}

	private static void VerifySolutionExistingSessionsAllowed(Solution solution)
	{
		if (solution.Information.SolutionId.Model == SolutionDeploymentModel.Admin)
		{
			FormsService local = FormsService.GetLocal();
			FormTemplate formTemplate = local.FormTemplates.Item(solution.Information.SolutionId.Id);
			if ((SPPersistedObject)(object)formTemplate != (SPPersistedObject)null && formTemplate.QuiesceStatus == FormTemplate.QuiesceMode.Quiesced)
			{
				string text = ((solution.Information.Caption != null) ? solution.Information.Caption : solution.Information.Name.ToString());
				throw new InfoPathQuiescedException(InfoPathResourceManager.Ids.ErrorSolutionQuiesced, text);
			}
		}
	}

	internal static Document LoadFromSession(HttpContext context, SPSite contextSite, EventLogStart eventLogStart, Solution solution)
	{
		Document document = null;
		StateOriginType stateOriginType = StateOriginType.Unknown;
		bool flag = ViewState.IsViewStatePermitted();
		Canary.VerifyCanary(solution, contextSite, eventLogStart.UnverifiedCanaryValue);
		VerifyFarmWideExistingSessionsAllowed();
		VerifySolutionExistingSessionsAllowed(solution);
		using (new AttachResolveHandlerHelper(solution))
		{
			byte[] serializedSessionState;
			byte[] serializedVersionState;
			if (eventLogStart.OptimizedForFirstRequest && !DocumentSessionStateManager.HasSessionState(context, eventLogStart.EditingId))
			{
				solution.RuntimeOptimizations.GetSessionState(out serializedSessionState, out serializedVersionState);
				stateOriginType = StateOriginType.FirstRequestState;
				eventLogStart.OptimizedForFirstRequest = false;
			}
			else if (!string.IsNullOrEmpty(eventLogStart.SessionState))
			{
				if (eventLogStart.SessionState == "0")
				{
					throw new SessionClosedException(InfoPathResourceManager.Ids.EditingSessionAbandoned);
				}
				if (!flag)
				{
					InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSPOSTBACKSSQLONLYALL);
					throw new ViewStateException(InfoPathResourceManager.Ids.ErrorViewStateNotPermitted);
				}
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSPOSTBACKSVIEWSTATEALLOWEDVIEW);
				ViewState.DeserializeFromViewStateString(eventLogStart.SessionState, out serializedSessionState, out serializedVersionState);
				stateOriginType = StateOriginType.ViewState;
			}
			else
			{
				if (flag)
				{
					InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSPOSTBACKSVIEWSTATEALLOWEDSQL);
				}
				else
				{
					InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSPOSTBACKSSQLONLYALL);
				}
				DocumentSessionStateManager.GetSessionState(context, eventLogStart.EditingId, out serializedSessionState, out serializedVersionState);
				stateOriginType = StateOriginType.StateService;
			}
			document = CreateDocument(context, contextSite, eventLogStart.EditingId, solution, eventLogStart.WebLocation);
			document.LoadFromSessionInternal(serializedSessionState, serializedVersionState, solution, stateOriginType);
			if (document.StateOrigin == StateOriginType.FirstRequestState)
			{
				document.UpdateAfterCaching(document.HostInformation.SaveLocation, eventLogStart, contextSite);
			}
			if (string.CompareOrdinal(solution.Information.SolutionId.ClientSideId, document.SolutionId.ClientSideId) != 0)
			{
				throw new InfoPathException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SessionInvalidForThisUser));
			}
			document.VerifyActiveSessionExpirationTime();
			Browser.DetectBrowserAndVersion(context, 4, out document._currentBrowser, out document._currentBrowserRmj);
			document._canaryCheckPassed = true;
			document._onAfterSubmit = eventLogStart.OnAfterSubmit;
			if (eventLogStart.PostbackReason == PostbackReason.PartToPartRule)
			{
				document.RoundtripFromWebPartConnection = true;
			}
			string uniqueStringForCurrentUser = GetUniqueStringForCurrentUser();
			if (document.UsernameForSessionCheck != uniqueStringForCurrentUser || document.SiteCollectionHashForSessionCheck != GetSiteCollectionRootUrlMark(contextSite))
			{
				document.ShutdownGlobalState();
				throw new InfoPathException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SessionInvalidForThisSolution));
			}
			return document;
		}
	}

	internal static string WebUrlFromContext(HttpContext context)
	{
		if (context == null)
		{
			return string.Empty;
		}
		return SiteAndWebCache.Fetch().EnsureRequestWeb().Url;
	}

	internal static Document NewFromSolution(HttpContext context, SPSite contextSite, Solution solution, DocumentMetaInformation documentMetaInformation, bool disableFirstRequestOptization, OnInitializeCallback onInitializeCallback, OpenParameters openParameters)
	{
		VerifyFarmWideNewSessionsAllowed();
		VerifySolutionNewSessionsAllowed(solution);
		Document document;
		if (!disableFirstRequestOptization && solution.RuntimeOptimizations.CanOptimizeFirstRequest)
		{
			PerformanceAgent.RecordStart(PerformanceAgent.AgentType.Session, PerformanceAgent.ComputeInstanceName(solution));
			document = CreateDocument(context, contextSite, GetNewEditingSessionId(), solution, WebUrlFromContext(context));
			document.New = true;
			document._optimizedForFirstRequest = true;
			document.CurrentView = solution.Views.DefaultView;
			document.DefaultView = solution.Views.DefaultView;
			document.InitializeRequestLanguage();
			SPWeb val = SiteAndWebCache.Fetch().EnsureRequestWeb();
			Browser.DetectBrowserAndVersion(context, val.UIVersion, out document._currentBrowser, out document._currentBrowserRmj);
			document.HostInformation.AbsoluteSolutionLocation = documentMetaInformation.AbsoluteSolutionLocation;
			document.IsFileAttachmentPresent = solution.Files.TemplateFileHasFileAttachmentPI;
		}
		else
		{
			openParameters.IsNewFromSolution = true;
			document = OpenDocumentWithSolution(context, contextSite, solution, documentMetaInformation, onInitializeCallback, openParameters);
		}
		return document;
	}

	internal static Document OpenDocumentWithSolution(HttpContext context, SPSite contextSite, Solution solution, DocumentMetaInformation documentMetaInformation, OnInitializeCallback onInitializeCallback, OpenParameters openParameters)
	{
		Document document = null;
		PerformanceAgent.RecordStart(PerformanceAgent.AgentType.Session, PerformanceAgent.ComputeInstanceName(solution));
		try
		{
			if (!openParameters.IgnoreQuiescingStatus)
			{
				VerifyFarmWideNewSessionsAllowed();
				VerifySolutionNewSessionsAllowed(solution);
			}
			if (!string.IsNullOrEmpty(documentMetaInformation.AbsoluteDocumentLocation))
			{
				SiteAndWebCache.VerifyCrossSiteCollection(contextSite, documentMetaInformation.AbsoluteDocumentLocation);
			}
			string newEditingSessionId = GetNewEditingSessionId();
			document = CreateDocument(context, contextSite, newEditingSessionId, solution, WebUrlFromContext(context));
			document.New = openParameters.IsNewFromSolution;
			document.UsernameForSessionCheck = GetUniqueStringForCurrentUser();
			document.SiteCollectionHashForSessionCheck = GetSiteCollectionRootUrlMark(contextSite);
			if (openParameters.ListItemEditingMode)
			{
				document.HostInformation.SetListItemEditing(openParameters.ListItemDisplayPage, openParameters.IsFullPageForm);
			}
			document.HostInformation.ReadOnlyRendering = openParameters.ReadOnlyRendering;
			document.HostInformation.FormID = openParameters.FormID;
			document._canaryCheckPassed = true;
			document.LoadSolutionAndDocument(context, solution, documentMetaInformation, onInitializeCallback, openParameters);
			return document;
		}
		catch (Exception exception)
		{
			Monitoring.LogExceptionTag(1831889006u, MonitoringEvent.IpfsSolutionLoadFailure, solution, exception);
			if (document != null)
			{
				document.ShutdownGlobalState();
			}
			else
			{
				SiteAndWebCache.Clear();
			}
			throw;
		}
	}

	internal static Document LoadFromRemoteContext(bool firstOpened, string editingSessionId, Solution solution, byte[] serializedState, byte[] serializedVersionState, Dictionary<string, string> inputParams, OpenParameters openParameters, bool allowXmlEventPropagation, int calculationTimeoutMs, ExpFeatureId[] flightedFeatures)
	{
		Document document = CreateDocument(null, SiteAndWebCache.Fetch().EnsureRequestSite(), editingSessionId, solution, SiteAndWebCache.Fetch().EnsureRequestWeb().Url);
		document.AllowXmlEventPropagation = allowXmlEventPropagation;
		document.CalculationTimeoutMs = calculationTimeoutMs;
		document.LoadFromSessionInternal(serializedState, serializedVersionState, solution, StateOriginType.PartialTrustInPTC);
		document.InitXmlEventsListeners();
		document._flightedFeatures = flightedFeatures;
		if (firstOpened)
		{
			if (openParameters != null && openParameters.CheckVersionUpgrade)
			{
				DocumentPIData.TryParse(document.MainXml, out var piData);
				if (document.PerformOnVersionUpgrade(solution, openParameters, piData))
				{
					DocumentPIData.TryParse(document.MainXml, out piData);
				}
			}
			document.InitializeValidationComponents();
			document.ExecuteInitOnLoadForDataObjects();
			document.TriggerXmlEventNotifierValidationOnLoad();
			document.PerformOnLoadEvent(inputParams);
			document.AcceptChanges();
			ViewSwitchedEventArgsHost args = new ViewSwitchedEventArgsHost();
			((FormEventsHost)(object)((EventManager)document.Solution.EventsManager).FormEvents).FireViewSwitchedEvent(document, (ViewSwitchedEventArgs)(object)args);
		}
		document._canaryCheckPassed = true;
		document._currentBrowser = Browser.Browsers[BrowserType.None];
		return document;
	}

	internal static Document RestoreFromRemoteContext(Document originalDocument, RemoteExecutionResult remoteResult, string webLocation)
	{
		Document document = CreateDocument(null, originalDocument.ContextSite, originalDocument.EditingSessionId, originalDocument.Solution, webLocation);
		document._loadingActionsPending = originalDocument.LoadingActionsPending;
		document._restoredFromPTC = true;
		StateOriginType stateOriginType = originalDocument.StateOrigin;
		if (stateOriginType == StateOriginType.Unknown || stateOriginType == StateOriginType.NewlyCreated)
		{
			stateOriginType = StateOriginType.PartialTrustNewlyCreated;
		}
		document.LoadFromSessionInternal(remoteResult.SerializedState, remoteResult.SerializedVersionState, originalDocument.Solution, stateOriginType);
		ChildStateData.UpdateStateInfoFromPTC(document, remoteResult.StateDataItems);
		foreach (string item in remoteResult.DataAdaptersChanged)
		{
			document.DataAdapters[item].DataChangedThisPostback = true;
		}
		document._userMessages = originalDocument.UserMessages;
		if (remoteResult.UserMessages != null)
		{
			foreach (UserMessages.UserMessage message in remoteResult.UserMessages.Messages)
			{
				document._userMessages.Messages.Add(message);
			}
		}
		document.SelectingControlId = remoteResult.SelectedControlId;
		document.RoundtripFromWebPartConnection = remoteResult.RoundtripFromWebPartConnection;
		document.VerifyActiveSessionExpirationTime();
		document._currentBrowser = originalDocument.Browser;
		document._currentBrowserRmj = originalDocument.BrowserRmj;
		document._canaryCheckPassed = originalDocument.CanaryCheckPassed;
		document.UsernameForSessionCheck = originalDocument.UsernameForSessionCheck;
		document.SiteCollectionHashForSessionCheck = originalDocument.SiteCollectionHashForSessionCheck;
		document.HostInformation.SetListItemEditing(originalDocument.HostInformation);
		document._loadingActionsPending = false;
		document.Solution.SignatureDefinitions.ProcessDocumentSignatures(document, firstLoad: false);
		return document;
	}

	internal void FireOnLoadRules()
	{
		FireRulesHelper(onLoadRules: true);
	}

	internal void FireOnSubmitRules()
	{
		FireRulesHelper(onLoadRules: false);
	}

	private void FireRulesHelper(bool onLoadRules)
	{
		int i = 0;
		RulesState.CurrentStackDepth = 0;
		for (; i < _solution.Rules.RuleSets.Count; i++)
		{
			RulesRuleSet rulesRuleSet = _solution.Rules.RuleSets[i];
			bool flag = (onLoadRules ? rulesRuleSet.OnLoadRuleSet : rulesRuleSet.OnSubmitRuleSet);
			if (RulesState.ExceededMaximumStackDepth && !RulesState.AddedWarning)
			{
				UserMessages.AddWarningMessage(UserMessages.GenericWarningMessage, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataActionsMaxDepthExceeded));
				RulesState.AddedWarning = true;
				break;
			}
			if (flag)
			{
				rulesRuleSet.EvaluateExpression(this, MainXml.DocumentElement.CreateNavigator());
			}
		}
	}

	internal void SetOptions(IList<string> options)
	{
		base.Options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (string option in options)
		{
			if (!base.Options.ContainsKey(option))
			{
				base.Options.Add(option, string.Empty);
			}
		}
	}

	internal bool HasOption(string option)
	{
		return base.Options.ContainsKey(option);
	}

	internal IDisposable BlockOnInitCalculations()
	{
		return new TemporaryChangeValue<bool>(value: false, _allowOnInitCalculations, delegate(bool value)
		{
			_allowOnInitCalculations = value;
		});
	}

	internal void AddDocumentMode(DocumentMode newMode)
	{
		_doumentMode |= newMode;
	}

	internal void RemoveDocumentMode(DocumentMode modeToRemove)
	{
		_doumentMode &= (DocumentMode)(byte)(~(int)modeToRemove);
	}

	internal bool IsDocumentInOnlyInMode(DocumentMode mode)
	{
		return (_doumentMode ^ mode) == DocumentMode.Initialize;
	}

	internal bool IsDocumentInMode(DocumentMode mode)
	{
		return (_doumentMode & mode) != 0;
	}

	internal void EnsureDocumentIsNotInMode(DocumentMode mode, InfoPathResourceManager.Ids exceptionMessageId, params object[] resourceParameters)
	{
		if (IsDocumentInMode(mode))
		{
			string empty = string.Empty;
			if (resourceParameters != null)
			{
				string format = InfoPathResourceManager.GetString(exceptionMessageId, InfoPathResourceManager.Conversion.ConvertToManaged);
				empty = string.Format(CultureInfo.InvariantCulture, format, resourceParameters);
			}
			else
			{
				empty = InfoPathResourceManager.GetString(exceptionMessageId, InfoPathResourceManager.Conversion.ConvertToManaged);
			}
			throw new InfoPathLocalizedException(empty);
		}
	}

	internal void PlayEventLog(EventLog eventLog, bool partialPostback)
	{
		Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentViewBeforeExecuteLog = null;
		if (_optimizedForFirstRequest)
		{
			return;
		}
		if (!base.ReportedLogEvents[2] && EventLogThrottle.CompareThresholdAndLog(Solution, EventLogThrottle.ThresholdType.ActionsPerPostback, eventLog.Events.Count, base.IsFileAttachmentPresent))
		{
			base.ReportedLogEvents[2] = true;
			throw new SessionClosedException(InfoPathResourceManager.Ids.ExceededAvailableResources);
		}
		BindingServices bindingServices = new BindingServices(MainXml, Solution.XPathManager);
		InitXmlEventsListeners();
		EventLogProcessor eventLogProcessor;
		RunAndHandleExceptions(delegate
		{
			InfoPathControlNotFoundException ex = null;
			currentViewBeforeExecuteLog = CurrentView;
			_viewSwitched = false;
			_wasSavedOrSubmitted = false;
			eventLogProcessor = new EventLogProcessor(this, eventLog, bindingServices);
			try
			{
				eventLogProcessor.ExecuteLog(base.LastEventLogProcessed);
			}
			catch (InfoPathControlNotFoundException ex2)
			{
				ex = ex2;
			}
			if (eventLogProcessor.ValidSoFar)
			{
				RunAndHandleExceptions(delegate
				{
					base.LastEventLogProcessed++;
					if (currentViewBeforeExecuteLog != CurrentView)
					{
						if (partialPostback)
						{
							_userMessages.AddFormSubmitEvent();
						}
						ViewSwitchedEventArgsHost args = new ViewSwitchedEventArgsHost();
						((FormEventsHost)(object)((EventManager)Solution.EventsManager).FormEvents).FireViewSwitchedEvent(this, (ViewSwitchedEventArgs)(object)args);
					}
				});
			}
			else
			{
				Monitoring.LogEventTag(1831889012u, MonitoringEvent.IpfsInvalidEventLog, Solution);
			}
			if (ex != null)
			{
				throw ex;
			}
		});
		bindingServices.OnDocumentEditingEnd();
		PerformPostSubmitActions();
	}

	private void LogDataAdapterException(InfoPathLocalizedException localizedException)
	{
		ULS.CorrelationGet();
		if (!(localizedException is DataAdapterException ex))
		{
			Monitoring.LogExceptionTag(1831889013u, MonitoringEvent.IpfsExceptionAsError, localizedException);
			return;
		}
		if (UserMessages != null)
		{
			_userMessages.ULSCat = ((localizedException.ULSCat == null) ? ULSCat.msoulscat_formservices_runtime_dataconnections : localizedException.ULSCat);
		}
		if (ex.Type != DataAdapterExceptionType.UserReadable)
		{
			Monitoring.WriteLogEvent(ex.LogId, _solution, ex, ex.AdapterName);
		}
	}

	internal void RenderResult(TextWriter writer, string viewState)
	{
		using ScriptWriter scriptWriter = new ScriptWriter(writer);
		scriptWriter.WriteStartArray();
		if (_optimizedForFirstRequest)
		{
			Solution.RuntimeOptimizations.WriteUserMessages(scriptWriter);
			Solution.RuntimeOptimizations.WriteViewDataTree(scriptWriter);
		}
		else
		{
			_userMessages.Render(scriptWriter);
			CurrentView.ViewControl.RenderClientViewData(MainXml.CreateNavigator(), this, scriptWriter);
		}
		scriptWriter.WriteValue(base.LastEventLogProcessed);
		scriptWriter.WriteValue(_editingSessionId);
		scriptWriter.WriteValue(Solution.Information.SolutionId.ClientSideId);
		scriptWriter.WriteValue(CultureInfo.CurrentCulture.LCID);
		scriptWriter.WriteValue(base.NowAsOfLoad);
		scriptWriter.WriteValue(base.TodayAsOfLoad);
		base.HostInformation.Render(scriptWriter);
		scriptWriter.WriteValue(CurrentView.Name);
		scriptWriter.WriteValue(Solution.DataAdapters.RefreshViewBeforeSubmit ? 1 : 0);
		scriptWriter.WriteValue(_focusFirstInvalidControl);
		scriptWriter.WriteValue(GetDocumentTitle());
		scriptWriter.WriteValue(base.New ? 1 : 0);
		scriptWriter.WriteValue(viewState);
		scriptWriter.WriteValue(SPHttpUtility.UrlPathEncode(ContextSite.Url, false, true));
		scriptWriter.WriteValue(Direction);
		scriptWriter.WriteValue(SPHttpUtility.UrlPathEncode(WebUrl, false, true));
		scriptWriter.WriteValue(base.DateTimeOfCreation.Ticks);
		scriptWriter.WriteValue(GenericUtils.GetServerTimeZone());
		scriptWriter.WriteValue(base.CachedUserName);
		scriptWriter.WriteValue(base.IsFileAttachmentPresent);
		CultureUtils.AssertCultureSetForRequest();
		scriptWriter.WriteValue(CultureInfo.CurrentUICulture.LCID);
		scriptWriter.WriteValue(GenerateServerUrl(ContextSite.Url));
		base.CustomControlsState.Render(scriptWriter);
		scriptWriter.WriteValue(Solution.Information.IsListItemForm);
		scriptWriter.WriteValue(Browser.RenderType == RenderType.Strict);
		if (Solution.DataAdapters.MainQueryAdapter is IListItemDataProvider listItemDataProvider)
		{
			scriptWriter.WriteValue(listItemDataProvider.GetListItemQueryParameterString(this));
		}
		else
		{
			scriptWriter.WriteValue(string.Empty);
		}
		scriptWriter.WriteValue(_selectingControlId);
		scriptWriter.WriteValue(((int)OnAfterSubmit).ToString(CultureInfo.InvariantCulture));
		scriptWriter.WriteValue(HasSignature);
		if (Solution.ExtensionFunctionWithExpensiveLookupExists)
		{
			scriptWriter.WriteValue(SPHttpUtility.UrlPathEncode(ListUrl, false, true));
		}
		else
		{
			scriptWriter.WriteValue("");
		}
		scriptWriter.WriteValue(OptimizedForFirstRequest);
		scriptWriter.WriteValue(DateFormattingInfo.GetCurrentTimeZoneId());
		if (HasSignature)
		{
			Dictionary<string, string> digitalSignatureActiveXVersions = FormsServiceHelper.DigitalSignatureActiveXVersions;
			scriptWriter.WriteValue(digitalSignatureActiveXVersions["dsigctrl.dll"]);
			scriptWriter.WriteValue(digitalSignatureActiveXVersions["dsigres.dll"]);
			scriptWriter.WriteValue(InDocSign.GetUnicodeIdnDomain(this));
		}
		else
		{
			scriptWriter.WriteValue(string.Empty);
			scriptWriter.WriteValue(string.Empty);
			scriptWriter.WriteValue(string.Empty);
		}
		scriptWriter.WriteValue(CanaryValue);
		scriptWriter.WriteEndArray();
	}

	private static string GenerateServerUrl(string fullUrl)
	{
		Uri uri = new Uri(fullUrl);
		if (uri.IsDefaultPort)
		{
			return uri.Scheme + "://" + uri.Host;
		}
		return uri.Scheme + "://" + uri.Host + ":" + uri.Port;
	}

	private string GenerateListUrl()
	{
		string result = string.Empty;
		string absoluteSolutionLocation = base.HostInformation.AbsoluteSolutionLocation;
		if (string.IsNullOrEmpty(absoluteSolutionLocation))
		{
			return string.Empty;
		}
		try
		{
			string absoluteLocation = string.Empty;
			SPFile file = null;
			SPFolder folder = null;
			SPList list = null;
			FormInvocation.GetListFromLocation(absoluteSolutionLocation, out absoluteLocation, out file, out folder, out list);
			if (list != null)
			{
				string url = SPUtility.ConcatUrls(WebUrl, list.RootFolder.Url);
				Uri uri = new Uri(UrlUtils.EnsureTrailingSlash(url));
				result = uri.AbsoluteUri;
			}
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(1831889018u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Could not generate a List Url as the XSN path is not located in a SharePoint List: {0}", absoluteSolutionLocation);
		}
		catch (SPException)
		{
			ULS.SendTraceTag(1831889201u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Could not generate a List Url as the XSN path is not located in a SharePoint List: {0}", absoluteSolutionLocation);
		}
		return result;
	}

	internal void RenderMobileResult(MobileControl control)
	{
		CurrentView.RenderMobileClientViewControls(MainXml.CreateNavigator(), this, MobileViewPosition, MobileViewPosition, control);
	}

	private void PerformPostSubmitActions()
	{
		if (PostSubmitAction != PostSubmitAction.None)
		{
			uint num = 0u;
			foreach (KeyValuePair<string, List<Signature>> signatureItem in base.Signatures.SignatureItems)
			{
				num += (uint)signatureItem.Value.Count;
			}
			InfoPathSqm.AddToAvg(SQMDP.DATAID_IPFSNUMOFPARTIALSIGSONFORMSONSUBMIT, num);
		}
		switch (PostSubmitAction)
		{
		case PostSubmitAction.ShowSuccessAlert:
			_userMessages.AddAlert(_solution.DataAdapters.SubmitSuccessMessage);
			break;
		case PostSubmitAction.RedirectBlank:
			_userMessages.AddStartBlankFormMessage(this);
			break;
		case PostSubmitAction.RedirectBlank_ShowSuccessAlert:
			_userMessages.AddAlert(_solution.DataAdapters.SubmitSuccessMessage);
			_userMessages.AddStartBlankFormMessage(this);
			break;
		case PostSubmitAction.RedirectToCustomMessagePage:
			_userMessages.AddAlert(_solution.DataAdapters.SubmitSuccessMessage);
			break;
		case PostSubmitAction.RedirectToStandardMessagePage:
			_userMessages.AddInlineMessage(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapters.StandardSubmitSuccessMessage);
			break;
		case PostSubmitAction.None:
			break;
		}
	}

	internal string PersistState(HttpContext context, bool sessionStateTransitionPermitted)
	{
		using (new AllowReturnFakeBase64Data(this, allowFakeData: true))
		{
			string result = string.Empty;
			if (!_optimizedForFirstRequest)
			{
				if (IsListItemDisplayFormMode(context) && !Solution.RequireStateForDisplayForm)
				{
					for (int i = 0; i < base.DataObjects.Count; i++)
					{
						if (base.DataObjects[i].DelayQuery == DataObject.DelayQueryStatus.NeedQuery)
						{
							base.DataObjects[i].DelayQuery = DataObject.DelayQueryStatus.QueryBlockedAfterSerialization;
						}
					}
				}
				else if (_currentRequestTerminated)
				{
					result = "0";
				}
				else
				{
					byte[] serializedSessionState = null;
					byte[] serializedVersionState = null;
					WriteSerializedState(out serializedSessionState, out serializedVersionState);
					InfoPathSqm.IncrementBucketCounter(SessionStateSizeSqmBucket, (ulong)(serializedSessionState.Length + serializedVersionState.Length + 200));
					bool flag = base.StateOrigin == StateOriginType.ViewState;
					if (!base.IsFileAttachmentPresent && base.Base64DataStorage.IsEmpty && !DocumentChildState.HasChildState(this) && (sessionStateTransitionPermitted ? ViewState.ShouldSaveAsViewState(serializedSessionState, serializedVersionState, flag) : flag))
					{
						if (base.StateOrigin == StateOriginType.StateService)
						{
							InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSPOSTBACKSSESSIONSTATETRANSITIONSQLTOVIEW);
							DocumentSessionStateManager.Remove(context, _editingSessionId);
						}
						result = ViewState.SerializeIntoViewStateString(Solution, serializedSessionState, serializedVersionState);
					}
					else
					{
						if (base.StateOrigin == StateOriginType.ViewState)
						{
							InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSPOSTBACKSSESSIONSTATETRANSITIONVIEWTOSQL);
						}
						DocumentSessionStateManager.SaveSessionState(context, _editingSessionId, Solution, this, serializedSessionState, serializedVersionState);
					}
				}
			}
			if (string.IsNullOrEmpty(_canaryValue))
			{
				_canaryValue = Canary.CreateCanary(Solution, _contextSite);
			}
			DocumentChildState.RefreshAllChildState(this);
			if (_performanceAgent != null)
			{
				_performanceAgent.Dispose();
			}
			return result;
		}
	}

	internal bool IsListItemDisplayFormMode(HttpContext context)
	{
		if (context == null)
		{
			return false;
		}
		if (base.HostInformation.IsListItemPage && base.HostInformation.ListIsDisplayPage && base.HostInformation.IsFullPageForm)
		{
			return true;
		}
		return false;
	}

	internal void AbandonCurrentSession(bool shouldCloseimmediately)
	{
		if (!_currentSessionTerminated && ((!base.HostInformation.NeedPostback && !PartialTrustExecutorHelper.IsPartialTrustAppDomain) || shouldCloseimmediately))
		{
			ULS.SendTraceTag(1831889209u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Abandoning state for request. Form Template: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
			HttpContext current = HttpContext.Current;
			DocumentChildState.DeleteAllChildState(this);
			if (base.StateOrigin == StateOriginType.StateService)
			{
				DocumentSessionStateManager.Abandon(current, _editingSessionId);
			}
			AbandonCurentRequest();
			_currentSessionTerminated = true;
			if (_performanceAgent != null)
			{
				_performanceAgent.Dispose();
			}
		}
	}

	private void AbandonCurentRequest()
	{
		ULS.SendTraceTag(1831889250u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Not persisting state for request due to previous errors. Form Template: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
		_currentRequestTerminated = true;
	}

	private void LoadSolutionAndDocument(HttpContext context, Solution solution, DocumentMetaInformation documentMetaInformation, OnInitializeCallback onInitializeCallback, OpenParameters openParameters)
	{
		if (context != null && solution.Information.IsPartialTrustEnabled)
		{
			SPSite site = SiteAndWebCache.Fetch().EnsureRequestSite();
			PartialTrustExecutorHelper.EnsureUserCodeServiceAvailability(site);
		}
		_reliability = new DocumentReliability(solution);
		_processorObject = _solution.XPathManager.CloneProcessorObject();
		if (_solution.Information.IsPartialTrustEnabled && !PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			_loadingActionsPending = true;
		}
		MarkAsNewlyCreatedDocument();
		InitializeRequestLanguage();
		if (IsDocumentIrmProtected(documentMetaInformation.Document))
		{
			InfoPathLocalizedException ex = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantRenderIrmProtected);
			ex.OverrideTopLevelMessage = true;
			ex.BypassWatson = true;
			throw ex;
		}
		base.DataObjects = new DataObjects(this, documentMetaInformation.Document);
		base.DataAdapters = new DataAdapters(this);
		if (documentMetaInformation.LastModifiedDateTime != DateTime.MinValue)
		{
			base.TimeLastModified = documentMetaInformation.LastModifiedDateTime.ToFileTime().ToString(CultureInfo.InvariantCulture);
		}
		base.XmlLocation = documentMetaInformation.AbsoluteDocumentLocation;
		base.HostInformation.SaveLocation = documentMetaInformation.SaveLocation;
		base.HostInformation.AbsoluteSolutionLocation = documentMetaInformation.AbsoluteSolutionLocation;
		if (!_solution.Information.IsPartialTrustEnabled || PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			InitXmlEventsListeners();
		}
		MainXml.Schemas = Solution.SchemaValidation.SchemaSet;
		CreateXmlFormInGlobalStorage();
		PartialTrustOptimizer partialTrustOptimizer = new PartialTrustOptimizer(this);
		bool flag = partialTrustOptimizer.RequiresPTCProcessing(null);
		if (_solution.Information.IsPartialTrustEnabled && !flag)
		{
			InitXmlEventsListeners();
		}
		base.Signatures = new Signatures(this);
		if (DocumentPIData.TryParse(MainXml, out var piData))
		{
			base.IsFileAttachmentPresent = piData.IsFileAttachmentPresent;
		}
		InitBusinessLogicState();
		if (openParameters != null && openParameters.CheckVersionUpgrade && !flag && PerformOnVersionUpgrade(solution, openParameters, piData))
		{
			DocumentPIData.TryParse(MainXml, out piData);
		}
		InitializeValidationComponents();
		if (!flag)
		{
			ExecuteInitOnLoadForDataObjects();
		}
		base.SaveDisabled = documentMetaInformation.SaveDisabled;
		_solution.SignatureDefinitions.ProcessDocumentSignatures(this, firstLoad: true);
		SetInitialView(piData, openParameters);
		PerformPIFixup(documentMetaInformation.AbsoluteSolutionLocation, piData, !flag);
		Dictionary<string, string> intputParameters = new Dictionary<string, string>(StringComparer.Ordinal);
		onInitializeCallback?.Invoke(this, intputParameters);
		if (!PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			ExecuteBDCSolutionQuery(intputParameters);
		}
		if (!flag || PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			TriggerXmlEventNotifierValidationOnLoad();
		}
		base.DataSetAutoIncrementMaxOrMinValues = new Dictionary<string, int>(StringComparer.Ordinal);
		if (_solution.DataSetValidation != null)
		{
			_solution.DataSetValidation.EnsureNoMultipleDataSets(MainXml, null);
			_solution.DataSetValidation.InitializeAutoIncrementMaxOrMinValue(this);
		}
		if (openParameters != null && openParameters.PostLoadScript != null)
		{
			openParameters.PostLoadScript.Execute(this);
		}
		if (!flag)
		{
			PerformOnLoadEvent(intputParameters);
			_loadingActionsPending = false;
		}
		if (!ViewSwitched)
		{
			DocumentPIData.TryParse(MainXml, out piData);
			SetInitialView(piData, openParameters);
		}
		if (!flag || PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			ViewSwitchedEventArgsHost args = new ViewSwitchedEventArgsHost();
			((FormEventsHost)(object)((EventManager)Solution.EventsManager).FormEvents).FireViewSwitchedEvent(this, (ViewSwitchedEventArgs)(object)args);
			AcceptChanges();
		}
		if (HttpContext.Current == null && string.IsNullOrEmpty(WebUrl))
		{
			_currentBrowser = Browser.Browsers[BrowserType.None];
		}
		else
		{
			SiteAndWebCache siteAndWebCache = SiteAndWebCache.Fetch();
			SPWeb val = ((HttpContext.Current != null) ? siteAndWebCache.EnsureRequestWeb() : siteAndWebCache.EnsureWeb(WebUrl));
			if (context != null)
			{
				Browser.DetectBrowserAndVersion(context, val.UIVersion, out _currentBrowser, out _currentBrowserRmj);
			}
			else
			{
				_currentBrowser = Browser.Browsers[BrowserType.None];
				_currentBrowserRmj = -1;
			}
		}
		RegisterSqmOnDocumentLoad(solution);
	}

	public bool IsFeatureFlighted(ExpFeatureId featureId)
	{
		if (_flightedFeatures == null)
		{
			_flightedFeatures = FeatureFlightingStatusRetriever.GetFlightedFeatures();
		}
		return _flightedFeatures.Contains(featureId);
	}

	private static bool XmlEventPropagationAllowed()
	{
		bool result = true;
		FormsService formsService = FormsService.TryGetLocal();
		if ((SPPersistedObject)(object)formsService != (SPPersistedObject)null)
		{
			result = formsService.AllowXmlEventPropagation;
		}
		return result;
	}

	private static int ComputeCalculationTimeoutMs()
	{
		int result = int.MaxValue;
		FormsService formsService = FormsService.TryGetLocal();
		if ((SPPersistedObject)(object)formsService != (SPPersistedObject)null)
		{
			result = formsService.CalculationTimeoutMs;
		}
		return result;
	}

	private void TriggerXmlEventNotifierValidationOnLoad()
	{
		_xmlEventNotifier.ValidateOnLoad(MainXml);
		OnInitCalculationsAllowed = true;
	}

	private static bool IsDocumentIrmProtected(XmlDocument document)
	{
		if (document.DocumentElement != null)
		{
			XmlElement documentElement = document.DocumentElement;
			if (string.Compare(documentElement.NamespaceURI, "http://schemas.microsoft.com/office/infopath/2004/irm", StringComparison.Ordinal) == 0 && string.Compare(documentElement.LocalName, "storage", StringComparison.Ordinal) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private bool PerformOnVersionUpgrade(Solution solution, OpenParameters openParameters, DocumentPIData documentPIData)
	{
		if (documentPIData == null || !documentPIData.TryGetValue(DocumentPIAttribute.SolutionVersion, out var value))
		{
			return false;
		}
		switch (VersionUpgrade.CompareDocumentSolutionVersion(value, solution.Information.Version))
		{
		case VersionComparisonResult.Error:
		case VersionComparisonResult.Same:
			return false;
		case VersionComparisonResult.LessThen:
			return DocumentVersionUpgrade(solution, openParameters, value);
		default:
			PromptUserIfWeShouldLoadDocument(VersionUpgradePromptReason.DocumentVersionGreater);
			return false;
		}
	}

	private static void PromptUserIfWeShouldLoadDocument(VersionUpgradePromptReason reason)
	{
		throw new InfoPathVersionUpgradeException(reason);
	}

	private bool DocumentVersionUpgrade(Solution solution, OpenParameters openParameters, string documentVersion)
	{
		if (solution.VersionUpgrade.DocumentVersionUpgradeDefined)
		{
			if (solution.VersionUpgrade.UseScriptHandler)
			{
				FireDocumentVersionUpgrade(solution, documentVersion);
				return true;
			}
			if (!string.IsNullOrEmpty(solution.VersionUpgrade.UpgradeXsl))
			{
				return ApplyDocumentVersionUpgradeXsl(solution, openParameters, documentVersion);
			}
			return false;
		}
		return false;
	}

	private void FireDocumentVersionUpgrade(Solution solution, string documentVersion)
	{
		VersionUpgradeEventArgsHost args = new VersionUpgradeEventArgsHost(documentVersion, solution.Information.Version);
		((FormEventsHost)(object)((EventManager)solution.EventsManager).FormEvents).FireVersionUpgrade(this, (VersionUpgradeEventArgs)(object)args);
	}

	private bool ApplyDocumentVersionUpgradeXsl(Solution solution, OpenParameters openParameters, string documentVersion)
	{
		if (!ShouldWeApplyDocumentVersionUpgradeXsl(solution, documentVersion))
		{
			return false;
		}
		if (!solution.Files.TryGetValue(solution.VersionUpgrade.UpgradeXsl, out var value))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.MissingUpgradeXsl);
		}
		if (!openParameters.ContinueWithVersionUpgrade)
		{
			_solution.SignatureDefinitions.ProcessDocumentSignatures(this, firstLoad: true);
			bool flag = base.Signatures.SignatureItems.Count > 0;
			base.Signatures.SignatureItems.Clear();
			if (flag)
			{
				PromptUserIfWeShouldLoadDocument(VersionUpgradePromptReason.ContinueXslUpgradeForSignedDocument);
			}
		}
		XslTransform xslTransform = new XslTransform();
		using (XmlReader reader = XmlReader.Create(value.ReadFile()))
		{
			xslTransform.Load(reader);
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (StringReader input = new StringReader(MainXml.OuterXml))
		{
			XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		MemoryStream memoryStream = new MemoryStream();
		XmlWriter output = XmlWriter.Create(memoryStream);
		xslTransform.Transform(xmlDocument, null, output);
		memoryStream.Position = 0L;
		XmlTextReader xmlTextReader2 = new XmlTextReader(new MemoryStream(memoryStream.ToArray()));
		xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
		MainXml.Load(xmlTextReader2);
		return true;
	}

	private static bool ShouldWeApplyDocumentVersionUpgradeXsl(Solution solution, string stringDocumentVersion)
	{
		try
		{
			Version version = new Version(stringDocumentVersion);
			if (!string.IsNullOrEmpty(solution.VersionUpgrade.MinVersionToUpgrade))
			{
				Version value = new Version(solution.VersionUpgrade.MinVersionToUpgrade);
				if (version.CompareTo(value) < 0)
				{
					return false;
				}
			}
			if (!string.IsNullOrEmpty(solution.VersionUpgrade.MaxVersionToUpgrade))
			{
				Version value2 = new Version(solution.VersionUpgrade.MaxVersionToUpgrade);
				if (version.CompareTo(value2) > 0)
				{
					return false;
				}
			}
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(1831889252u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Invalid version format when checking for version upgrade Xsl");
		}
		return true;
	}

	private void PerformOnLoadEvent(Dictionary<string, string> intputParameters)
	{
		using (new AddDocumentModeWrapper(this, DocumentMode.OnLoadEvent))
		{
			Microsoft.Office.InfoPath.Server.SolutionLifetime.View defaultView = DefaultView;
			((FormEventsHost)(object)((EventManager)Solution.EventsManager).FormEvents).FireLoadingEvent(this, intputParameters);
			if (DefaultView != defaultView)
			{
				CurrentView = DefaultView;
			}
			try
			{
				FireOnLoadRules();
			}
			catch (DataAdapterException ex)
			{
				ULS.SendTraceTag(1831889253u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Data adapter failed during OnLoad: {0}", ex.Message);
				LogDataAdapterException(ex);
				UserMessages.AddWarningMessage(UserMessages.GenericWarningMessage, ex.SafeUserMessage, ex.LogId);
			}
			catch (RulesException ex2)
			{
				if (ex2.InnerException is DataAdapterException localizedException)
				{
					LogDataAdapterException(localizedException);
				}
				else
				{
					UserMessages.ULSCat = ULSCat.msoulscat_formservices_runtime;
				}
				UserMessages.AddWarningMessage(UserMessages.GenericWarningMessage, ex2.SafeUserMessage, ex2.LogId);
			}
		}
	}

	private void PerformPIFixup(string absoluteSolutionLocation, DocumentPIData documentPIData, bool performVersionFixup)
	{
		if (XmlForm.Signed || documentPIData == null)
		{
			return;
		}
		using (new DomEvents.EventsEnabled(((InfoPathXmlDocument)MainXml).DomEvents, enable: false))
		{
			documentPIData.SetValue(DocumentPIAttribute.Url, absoluteSolutionLocation);
			if (Solution.Information.Name != null)
			{
				documentPIData.SetValue(DocumentPIAttribute.Urn, Solution.Information.Name.ToString());
			}
			if (performVersionFixup)
			{
				documentPIData.SetValue(DocumentPIAttribute.SolutionVersion, Solution.Information.Version);
			}
			SetDocumentLangSetting(MainXml, Solution, documentPIData);
			documentPIData.SetValue(DocumentPIAttribute.ProductVersion, FormServer.GetVersion().ToString());
			SetPIVersion(documentPIData);
			SetProgId(Solution.Information, documentPIData);
			if (Solution.Files.TemplateFileHasFileAttachmentPI != base.IsFileAttachmentPresent && (!Microsoft.Office.InfoPath.Server.Controls.FileAttachment.HasFileAttachmentData(MainXml.DocumentElement.CreateNavigator()) || base.IsFileAttachmentPresent))
			{
				base.IsFileAttachmentPresent = Solution.Files.TemplateFileHasFileAttachmentPI;
				documentPIData.IsFileAttachmentPresent = base.IsFileAttachmentPresent;
			}
			documentPIData.Write(MainXml);
			AcceptChanges();
		}
	}

	private static void SetPIVersion(DocumentPIData piData)
	{
		string value = "1.0.0.0";
		if (!piData.TryGetValue(DocumentPIAttribute.PIVersion, out var value2))
		{
			piData.SetValue(DocumentPIAttribute.PIVersion, value);
			return;
		}
		Version version = new Version(value2);
		Version version2 = new Version(1, 0);
		if (version < version2)
		{
			piData.SetValue(DocumentPIAttribute.PIVersion, value);
		}
	}

	private static void SetProgId(SolutionInformation solutionInformation, DocumentPIData piData)
	{
		if (solutionInformation.MinimalClientToOpen >= ClientVersion.InfoPath15)
		{
			piData.VersionProgId = "InfoPath.Document.4";
		}
		else if (solutionInformation.MinimalClientToOpen >= ClientVersion.InfoPath14)
		{
			piData.VersionProgId = "InfoPath.Document.3";
		}
		else if (solutionInformation.MinimalClientToOpen >= ClientVersion.InfoPath12)
		{
			piData.VersionProgId = "InfoPath.Document.2";
		}
	}

	internal static void SetDocumentLangSetting(XmlDocument document, Solution solution, DocumentPIData piData)
	{
		string name = CultureInfo.CurrentCulture.Name;
		XPathNavigator xPathNavigator = document.CreateNavigator();
		if (!xPathNavigator.MoveToFollowing(System.Xml.XPath.XPathNodeType.Element))
		{
			return;
		}
		bool flag = false;
		if (solution.SchemaValidation.AllowedToSetXmlLangAttribute)
		{
			if (xPathNavigator.MoveToAttribute("lang", "http://www.w3.org/XML/1998/namespace"))
			{
				xPathNavigator.SetValue(name);
				flag = true;
			}
			else
			{
				xPathNavigator.CreateAttribute("xml", "lang", "http://www.w3.org/XML/1998/namespace", name);
				flag = true;
			}
		}
		if (flag && piData.ContainsKey(DocumentPIAttribute.Language))
		{
			piData.Remove(DocumentPIAttribute.Language);
		}
		if (!flag)
		{
			piData.SetValue(DocumentPIAttribute.Language, name);
		}
	}

	private void SetInitialView(DocumentPIData documentPIData, OpenParameters openParameters)
	{
		CurrentView = Solution.Views.DefaultView;
		if (documentPIData != null && documentPIData.TryGetValue(DocumentPIAttribute.InitialView, out var value) && value != null && Solution.Views.TryGetValue(value, out var value2))
		{
			CurrentView = value2;
		}
		if (!string.IsNullOrEmpty(openParameters.DefaultView) && Solution.Views.TryGetValue(openParameters.DefaultView, out value2))
		{
			CurrentView = value2;
		}
		if (((XmlForm)_xmlFormHost).ViewInfos.Default.Name != Solution.Views.DefaultView.Name && Solution.Views.TryGetValue(((XmlForm)_xmlFormHost).ViewInfos.Default.Name, out value2))
		{
			CurrentView = value2;
		}
	}

	private static void RegisterSqmOnDocumentLoad(Solution solution)
	{
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSESSIONSCOMMENCED);
		if (solution.DataAdapters.Info.HasWebServiceSubmitAdapter)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSOPENSOLUTIONWITHWEBSERVICESUBMIT);
		}
		if (solution.DataAdapters.Info.HasWebServiceQueryAdapter)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSOPENSOLUTIONWITHMAINWEBSERVICEQUERY);
		}
		if (solution.DataAdapters.Info.HasEmailAdapter)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSOPENSOLUTIONWITHEMAILSUBMITADAPTERS);
		}
		if (solution.DataAdapters.Info.HasDataSetWebService)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSOPENSOLUTIONWITHDATASETWEBSERVICE);
		}
		if (solution.DataAdapters.Info.HasDatabaseAdapter)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSOPENSOLUTIONWITHMAINADOCONNECTION);
		}
		if (solution.DataAdapters.Info.HasSharepointListQueryAdapter)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSOPENSOLUTIONWITHSECONDARYSHAREPOINTQUERIES);
		}
		if (solution.DataAdapters.Info.HasXmlFileQueryAdapterWithXmlFileInSolution)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSESSIONSWITHQUERYUSINGXMLFILEINSOLUTION);
		}
		if (solution.DataAdapters.Info.HasXmlFileQueryAdapterWithLinkedXmlFile)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSESSIONSWITHQUERYUSINGLINKEDXMLFILE);
		}
		if (solution.DataAdapters.Info.HasSharePointSubmitAdapter)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSOPENSOLUTIONWITHSHAREPOINTSUBMITADAPTERS);
		}
		if (solution.DataAdapters.Info.HasHttpSubmitAdapter)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSOPENSOLUTIONWITHHTTPSUBMITADAPTERS);
		}
		if (solution.DataAdapters.OnSubmitMethod == OnSubmitMethod.FormCode)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSESSIONSWITHSUBMITUSINGCODE);
		}
		if (solution.DataAdapters.Info.HasRelativeDcl)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSOLUTIONOPENWITHDCL_RELATIVE);
		}
		if (solution.DataAdapters.Info.HasAbsoluteDcl)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSOLUTIONOPENWITHDCL_ABSOLUTE);
		}
		if (solution.DataAdapters.Info.HasRelativeWSQuery)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSOLUTIONOPENWITHRELATIVEWSQUERY);
		}
	}

	private void LoadFromSessionInternal(byte[] serializedSessionState, byte[] serializedVersionState, Solution solution, StateOriginType stateOrigin)
	{
		base.LoadFromSerializedState(serializedSessionState, serializedVersionState, solution, stateOrigin);
		_reliability = new DocumentReliability(solution);
		_processorObject = _solution.XPathManager.CloneProcessorObject();
		if (!_restoredFromPTC)
		{
			InitializeRequestLanguage();
		}
		base.DataObjects.FinishDeserialization(this);
		base.DataAdapters.FinishDeserialization(this);
		base.Signatures.FinishDeserialization(this);
		base.ErrorBoard.FinishDeserialization(this);
		base.CustomControlsState.FinishDeserialization(this);
		if (base.EditingSessionDateTimeCreation == DateTime.MaxValue)
		{
			base.EditingSessionDateTimeCreation = DateTime.Now;
		}
		((InfoPathXmlDocument)MainXml).DomChangeTracking.TrackChanges = true;
		MainXml.Schemas = Solution.SchemaValidation.SchemaSet;
		_focusFirstInvalidControl = false;
		base.Base64DataStorage.Document = this;
		InitBusinessLogicState();
	}

	internal void WriteSerializedState(out byte[] serializedSessionState, out byte[] serializedVersionState)
	{
		base.SolutionId = _solution.Information.SolutionId;
		base.FormBag = FormBag.State;
		if (_performanceAgent != null)
		{
			_performanceAgent.Dispose();
		}
		WriteSerializedState(out serializedSessionState, out serializedVersionState, base.StateOrigin);
	}

	internal void ShutdownGlobalState()
	{
		ShutdownGlobalState(clearSiteAndWebCache: true);
	}

	internal void ShutdownGlobalState(bool clearSiteAndWebCache)
	{
		if (!_optimizedForFirstRequest)
		{
			GlobalStorage.Remove(GlobalItems.FormState);
			GlobalStorage.Remove(GlobalItems.XmlForm);
		}
		if (_performanceAgent != null)
		{
			_performanceAgent.Dispose();
		}
		if (clearSiteAndWebCache)
		{
			SiteAndWebCache.Clear();
		}
	}

	internal void NormalizeForCaching()
	{
		base.NowAsOfLoad = null;
		base.TodayAsOfLoad = null;
		base.CachedUserName = null;
		base.TimeZoneId = 0;
		base.DateTimeOfCreation = DateTime.MinValue;
		base.NumberOfPostbacks = 0;
		base.HostInformation.SaveLocation = string.Empty;
		base.HostInformation.AbsoluteSolutionLocation = string.Empty;
		base.UsernameForSessionCheck = null;
		base.SiteCollectionHashForSessionCheck = 0;
		if (_performanceAgent != null)
		{
			_performanceAgent.Dispose();
		}
	}

	internal void UpdateAfterCaching(string saveLocation, EventLogStart eventLogStart, SPSite contextSite)
	{
		base.NowAsOfLoad = DateFormattingInfo.AdjustUtcToSPLocalTime(DateTime.UtcNow).ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
		base.TodayAsOfLoad = DateFormattingInfo.AdjustUtcToSPLocalTime(DateTime.UtcNow).Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
		base.CachedUserName = string.Empty;
		if (_solution.ExtensionFunctionWithExpensiveLookupExists)
		{
			base.CachedUserName = UserHost.GetCurrentUserAccountName();
		}
		base.DateTimeOfCreation = eventLogStart.TimeOfCreation;
		base.TimeZoneId = eventLogStart.TimeZoneID;
		base.NumberOfPostbacks = 0;
		base.UsernameForSessionCheck = GetUniqueStringForCurrentUser();
		base.SiteCollectionHashForSessionCheck = GetSiteCollectionRootUrlMark(contextSite);
		base.HostInformation.SaveLocation = saveLocation;
		base.HostInformation.UrlToNavigateOnClose = eventLogStart.UrlToNavigateOnClose;
		base.HostInformation.AbsoluteSolutionLocation = eventLogStart.AbsoluteSolutionLocation;
		base.HostInformation.IsFormServerHosted = eventLogStart.IsFormServerHosted;
		base.New = eventLogStart.IsNew;
		_onAfterSubmit = eventLogStart.OnAfterSubmit;
		DocumentPIData.TryParse(MainXml, out var piData);
		PerformPIFixup(eventLogStart.AbsoluteSolutionLocation, piData, performVersionFixup: true);
	}

	private void InitializeRequestLanguage()
	{
		if (!PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			CultureUtils.SetCultureForRequest(HttpContext.Current);
			return;
		}
		if (!GlobalStorage.GetItem<bool>(GlobalItems.IsConversionInProgress))
		{
			if (GlobalStorage.ContainsItem(GlobalItems.CultureData))
			{
				GlobalStorage.Remove(GlobalItems.CultureData);
			}
			GlobalPTCContext item = GlobalStorage.GetItem<GlobalPTCContext>(GlobalItems.GlobalPTCData);
			CultureUtils.SetCultureForPartialTrustRequest(item);
		}
		CultureUtils.AssertCultureSetForRequest();
	}

	private void InitializeValidationComponents()
	{
		base.ErrorBoard = new ErrorBoard(this);
		SchemaValidation.Validate(this);
		AcceptChanges();
	}

	private void ExecuteInitOnLoadForDataObjects()
	{
		if (_solution.DataObjects.Count == 0)
		{
			return;
		}
		foreach (Microsoft.Office.InfoPath.Server.SolutionLifetime.DataObject dataObject in _solution.DataObjects)
		{
			if (!dataObject.IsAuxDom || !dataObject.InitOnLoad || string.IsNullOrEmpty(dataObject.DataAdapterName) || !base.DataAdapters.ContainsKey(dataObject.DataAdapterName))
			{
				continue;
			}
			DataAdapter dataAdapter = base.DataAdapters[dataObject.DataAdapterName];
			DataObject documentDataObject = base.DataObjects[dataObject.Name];
			if (dataAdapter.SupportsDelayQuery())
			{
				using (new RoundTripTimeMonitoredScope(RoundTripType.DataConnection))
				{
					ConfigureForDelayQueryOnLoad(documentDataObject);
				}
			}
			else
			{
				QueryDataOnLoad(dataAdapter, documentDataObject);
			}
		}
	}

	private static void ConfigureForDelayQueryOnLoad(DataObject documentDataObject)
	{
		documentDataObject.DelayQuery = DataObject.DelayQueryStatus.NeedQuery;
		documentDataObject.DelayQuerySupported = true;
	}

	internal void QueryDataOnLoad(DataAdapter documentDataAdapter, DataObject documentDataObject)
	{
		documentDataObject.IsEventHookupDisable = true;
		if (!AllowXmlEventPropagation)
		{
			documentDataObject.UnhookupEvents();
		}
		try
		{
			documentDataAdapter.Execute();
			documentDataObject.Xml.DomChangeTracking.AcceptChanges();
		}
		catch (DataAdapterException ex)
		{
			ULS.SendTraceTag(1831889261u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Data adapter failed during OnLoad: {0}", ex.Message);
			LogDataAdapterException(ex);
			UserMessages.AddWarningMessage(ex.UserMessage, ex.SafeUserMessage, ex.LogId);
		}
		catch (InfoPathLocalizedException ex2)
		{
			LogDataAdapterException(ex2);
			UserMessages.ULSCat = ex2.ULSCat;
			UserMessages.AddWarningMessage(ex2.UserMessage, ex2.SafeUserMessage, ex2.LogId);
		}
		finally
		{
			documentDataObject.IsEventHookupDisable = false;
			documentDataObject.HookupEvents();
		}
	}

	internal ErrorPageRenderer SetUrlToNavigateOnClose(SPSite contextSite, HttpContext context, string urlToNavigateOnClose, bool failInsteadOfIgnoreCrossSiteCall)
	{
		ErrorPageRenderer result = null;
		string absoluteLocation = null;
		if (contextSite == null || (context == null && !PartialTrustExecutorHelper.IsPartialTrustAppDomain))
		{
			return null;
		}
		if (!SiteAndWebCache.TryCreateAbsoluteUrl(ContextSite, urlToNavigateOnClose, SiteAndWebCache.UrlSyntaxType.PrefixSyntax, out absoluteLocation) && !SiteAndWebCache.VerifyCrossSiteCollection(contextSite, absoluteLocation))
		{
			if (failInsteadOfIgnoreCrossSiteCall)
			{
				result = ErrorPageRenderer.GetRendererForErrorMessage(context, string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormInvocationCrossSiteCollectionError), new object[1] { urlToNavigateOnClose }));
			}
		}
		else if (string.IsNullOrEmpty(base.HostInformation.UrlToNavigateOnClose) && !string.IsNullOrWhiteSpace(absoluteLocation))
		{
			try
			{
				SPWeb val = SiteAndWebCache.Fetch().EnsureWeb(absoluteLocation);
				if (val != null && val.EnableMinimalDownload)
				{
					absoluteLocation = DeltaPage.ConvertRegularURLtoMDSURL(val, absoluteLocation);
				}
			}
			catch (ArgumentException)
			{
			}
			base.HostInformation.UrlToNavigateOnClose = absoluteLocation;
		}
		return result;
	}

	public List<Signature> GetSignatures(string dataDefinitionName)
	{
		if (base.Signatures.SignatureItems.TryGetValue(dataDefinitionName, out var value))
		{
			return value;
		}
		return null;
	}

	internal void InitBusinessLogicState()
	{
		CreateFormBagInGlobalStorage(base.FormBag);
		if (_xmlFormHost == null)
		{
			CreateXmlFormInGlobalStorage();
		}
	}

	internal void InitXmlEventsListeners()
	{
		if (_xmlEventNotifier == null)
		{
			_xmlEventNotifier = new XmlNotificationManager((XmlEventsHost)(object)((EventManager)Solution.EventsManager).XmlEvents, this);
		}
		foreach (DataObject dataObject in base.DataObjects)
		{
			dataObject.HookupEvents();
		}
	}

	internal void CloseBusinessLogic()
	{
		if (_xmlEventNotifier != null)
		{
			_xmlEventNotifier.Disconnect();
		}
	}

	internal void AcceptChanges()
	{
		((InfoPathXmlDocument)MainXml).DomChangeTracking.AcceptChanges();
		base.ErrorBoard.AcceptChanges();
	}

	internal void RejectChanges()
	{
		((InfoPathXmlDocument)MainXml).DomChangeTracking.RejectChanges();
		((InfoPathXmlDocument)MainXml).DomChangeTracking.AcceptChanges();
		base.ErrorBoard.RejectChanges();
	}

	internal void CreateFormBagInGlobalStorage(HybridDictionary restoredBagData)
	{
		FormStateBag value = new FormStateBag(restoredBagData, Solution);
		GlobalStorage.SetItem(GlobalItems.FormState, value);
	}

	private void CreateXmlFormInGlobalStorage()
	{
		GlobalStorage.SetItem(GlobalItems.XmlForm, new XmlFormHost(this));
	}

	internal DataAdapter GetDefaultQueryAdapter()
	{
		if (_solution.DataAdapters.MainQueryAdapter != null)
		{
			return base.DataAdapters[_solution.DataAdapters.MainQueryAdapter.Name];
		}
		return null;
	}

	internal void ExecuteDefaultSubmitAction()
	{
		bool flag = false;
		PostbackSQMData.OnSubmit(base.DateTimeOfCreation);
		PostbackSQMData.OnDocumentEditingSessionEnd(base.NumberOfPostbacks);
		PerformanceAgent.RecordEnd(PerformanceAgent.AgentType.Session, DateTime.UtcNow - base.DateTimeOfCreation, PerformanceAgent.ComputeInstanceName(Solution), success: true);
		base.NumberOfPostbacks = 0;
		FireOnSubmitRules();
		switch (Solution.DataAdapters.OnSubmitMethod)
		{
		case OnSubmitMethod.FormCode:
			try
			{
				EnsureDocumentIsNotInMode(DocumentMode.InSubmit, InfoPathResourceManager.Ids.CodeSubmitReentrancy);
				AddDocumentMode(DocumentMode.InSubmit);
				((FormEventsHost)(object)((EventManager)Solution.EventsManager).FormEvents).FireSubmitEvent(this);
			}
			catch (Exception exception)
			{
				Exception internalExceptionFromPublicException = OMExceptionManager.GetInternalExceptionFromPublicException(_userMessages, exception);
				if (internalExceptionFromPublicException is DataAdapterException ex4)
				{
					_focusFirstInvalidControl |= ex4.Cause == DataAdapterExceptionCause.ValidationErrorsExist;
				}
				InfoPathLocalizedException ex5 = internalExceptionFromPublicException as InfoPathLocalizedException;
				ex5.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterSubmitDefaultFailureMessage);
				if (ex5 != null)
				{
					flag = true;
					_userMessages.AddWarningMessage(internalExceptionFromPublicException);
					break;
				}
				if (UserMessages.IsFatalException(internalExceptionFromPublicException))
				{
					throw;
				}
				_userMessages.AddWarningMessage(internalExceptionFromPublicException);
				flag = true;
			}
			finally
			{
				RemoveDocumentMode(DocumentMode.InSubmit);
			}
			break;
		case OnSubmitMethod.Rules:
			foreach (RulesRuleSet ruleSet in _solution.Rules.RuleSets)
			{
				if (!(ruleSet.RulesSetName == _solution.SubmitRulesSetName))
				{
					continue;
				}
				_rulesSubmitInProgress = true;
				try
				{
					ruleSet.EvaluateExpression(this, MainXml.DocumentElement.CreateNavigator());
				}
				catch (CustomValidationException ex3)
				{
					ex3.FromSubmit = true;
					throw;
				}
				finally
				{
					_rulesSubmitInProgress = false;
				}
				break;
			}
			break;
		case OnSubmitMethod.SubmitAdapter:
		{
			if (_solution.DataAdapters.MainSubmitAdapter == null)
			{
				DataAdapterException ex = new DataAdapterExceptionNoInfo(DataAdapterExceptionType.Internal, string.Empty, DataAdapterKind.Submit, InfoPathResourceManager.Ids.DataAdapterBadSubmit);
				throw ex;
			}
			DataAdapter dataAdapter = base.DataAdapters[_solution.DataAdapters.MainSubmitAdapter.Name];
			try
			{
				dataAdapter.Execute();
			}
			catch (DataAdapterException ex2)
			{
				ULS.SendTraceTag(1831889269u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Data adapter failure during submit: {0}", ex2.Message);
				if (ex2 != null)
				{
					_focusFirstInvalidControl |= ex2.Cause == DataAdapterExceptionCause.ValidationErrorsExist;
				}
				throw;
			}
			break;
		}
		default:
			throw new NotImplementedException();
		}
		if (!flag)
		{
			base.SubmitStatus = XmlFormView.SubmitState.Success;
			switch (OnAfterSubmit)
			{
			case OnAfterSubmit.KeepOpen:
				if (_solution.DataAdapters.ShowSuccessDialogAfterSubmit)
				{
					_postSubmitAction = PostSubmitAction.ShowSuccessAlert;
				}
				break;
			case OnAfterSubmit.OpenNew:
				if (_solution.DataAdapters.ShowSuccessDialogAfterSubmit)
				{
					_postSubmitAction = PostSubmitAction.RedirectBlank_ShowSuccessAlert;
				}
				else
				{
					_postSubmitAction = PostSubmitAction.RedirectBlank;
				}
				break;
			case OnAfterSubmit.Close:
				_userMessages.AddCloseDocumentServerMessage(this);
				if (_solution.DataAdapters.ShowSuccessDialogAfterSubmit)
				{
					_postSubmitAction = PostSubmitAction.RedirectToCustomMessagePage;
				}
				else
				{
					_postSubmitAction = PostSubmitAction.RedirectToStandardMessagePage;
				}
				break;
			}
		}
		else
		{
			base.SubmitStatus = XmlFormView.SubmitState.Error;
		}
	}

	internal void Close()
	{
		PostbackSQMData.OnDocumentEditingSessionEnd(base.NumberOfPostbacks);
		base.NumberOfPostbacks = 0;
		PerformanceAgent.RecordEnd(PerformanceAgent.AgentType.Session, DateTime.UtcNow - base.DateTimeOfCreation, PerformanceAgent.ComputeInstanceName(Solution), success: true);
		AbandonCurrentSession(shouldCloseimmediately: false);
		UserMessages.AddCloseDocumentServerMessage(this);
	}

	internal string GetDocumentTitle()
	{
		if (base.HostInformation.IsFormServerHosted)
		{
			string text;
			if (base.New)
			{
				text = Solution.Information.Caption + " - " + InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.NewForm);
			}
			else
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(GetSuggestedFileName());
				text = Solution.Information.Caption + " - " + fileNameWithoutExtension;
			}
			return string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DocumentTitlePageFormatString), new object[3]
			{
				text,
				(!_optimizedForFirstRequest && ((XmlForm)XmlFormHost).ReadOnly) ? InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DocumentTitleReadOnly) : string.Empty,
				(!_optimizedForFirstRequest && ((XmlForm)XmlFormHost).Signed) ? InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DocumentTitleSigned) : string.Empty
			});
		}
		return string.Empty;
	}

	internal int GetDataSetAutoIncrementMaxOrMinValue(string nodeName)
	{
		return base.DataSetAutoIncrementMaxOrMinValues[nodeName];
	}

	internal void SetDataSetAutoIncrementMaxOrMinValue(string nodeName, int value)
	{
		if (base.DataSetAutoIncrementMaxOrMinValues == null)
		{
			base.DataSetAutoIncrementMaxOrMinValues = new Dictionary<string, int>(StringComparer.Ordinal);
		}
		if (base.DataSetAutoIncrementMaxOrMinValues.ContainsKey(nodeName))
		{
			base.DataSetAutoIncrementMaxOrMinValues.Remove(nodeName);
		}
		base.DataSetAutoIncrementMaxOrMinValues.Add(nodeName, value);
	}

	internal static string GetUniqueStringForCurrentUser()
	{
		HttpContext current = HttpContext.Current;
		if (current == null || current.User.Identity == null || !current.User.Identity.IsAuthenticated)
		{
			return null;
		}
		IIdentity identity = current.User.Identity;
		string urlToEncode = identity.Name.ToUpperInvariant();
		return HttpEncodingUtility.UrlPathEncode(identity.AuthenticationType) + "&" + HttpEncodingUtility.UrlPathEncode(urlToEncode);
	}

	private static int GetSiteCollectionRootUrlMark(SPSite contextSite)
	{
		if (contextSite != null)
		{
			return StringComparer.InvariantCultureIgnoreCase.GetHashCode(contextSite.Url);
		}
		return 0;
	}

	internal void AddToReadOnlyExclusionFields(XPathNavigator field)
	{
		if (_dataSetReadOnlyExclusionFields == null)
		{
			_dataSetReadOnlyExclusionFields = new List<XPathNavigator>();
		}
		_dataSetReadOnlyExclusionFields.Add(field.Clone());
	}

	internal void RemoveFromReadOnlyExclusionFields(XPathNavigator field)
	{
		if (_dataSetReadOnlyExclusionFields == null)
		{
			return;
		}
		foreach (XPathNavigator dataSetReadOnlyExclusionField in _dataSetReadOnlyExclusionFields)
		{
			if (dataSetReadOnlyExclusionField.IsSamePosition(field))
			{
				_dataSetReadOnlyExclusionFields.Remove(dataSetReadOnlyExclusionField);
				break;
			}
		}
	}

	internal bool IsFieldReadOnlyExclusion(XPathNavigator field)
	{
		if (_dataSetReadOnlyExclusionFields != null)
		{
			foreach (XPathNavigator dataSetReadOnlyExclusionField in _dataSetReadOnlyExclusionFields)
			{
				if (dataSetReadOnlyExclusionField.IsSamePosition(field))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal void NotifyHost(string notification)
	{
		if (notification == null)
		{
			throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.NotifyHostArgumentError));
		}
		base.HostInformation.PendingNotifyHost.Add(notification);
		UserMessages.AddFormSubmitEvent();
	}

	internal void RunAndHandleExceptions(TryBlock tryblock)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		TryBlock val = (TryBlock)Delegate.CreateDelegate(typeof(TryBlock), tryblock.Target, tryblock.Method);
		UserMessages.ExceptionHandlerResult handlerResult;
		FirstChanceHandler.ExceptionFilter(false, val, (FilterBlock)delegate(Exception exception)
		{
			handlerResult = HandleExceptionInternal(exception);
			return !handlerResult.Rethrow;
		}, (CatchBlock)null, (FinallyBlock)null);
	}

	private UserMessages.ExceptionHandlerResult HandleExceptionInternal(Exception exception)
	{
		DataAdapterException ex = exception as DataAdapterException;
		if (ex == null && exception.InnerException != null)
		{
			ex = exception.InnerException as DataAdapterException;
		}
		if (ex != null)
		{
			LogDataAdapterException(ex);
		}
		else if (!(exception is InfoPathException) && !(exception is CustomValidationException))
		{
			Monitoring.LogExceptionTag(1831889456u, MonitoringEvent.IpfsPostbackFailure, _solution, exception);
		}
		UserMessages.ExceptionHandlerResult result = _userMessages.HandleException(exception, UserMessages.ExceptionContext.Postback, this);
		if (result.ShouldWatson)
		{
			ULS.SendExceptionTag(1831889457u, ULSCat.msoulscat_formservices_runtime, exception, "Unhandled exception when rendering form on postback", null);
		}
		switch (result.SessionAction)
		{
		case UserMessages.ExceptionHandlerSessionAction.RollbackRequest:
			if (HttpContext.Current != null)
			{
				AbandonCurentRequest();
			}
			_userMessages.ShowRetryMessage(exception);
			break;
		case UserMessages.ExceptionHandlerSessionAction.AbortSession:
			if (HttpContext.Current != null)
			{
				AbandonCurrentSession(shouldCloseimmediately: true);
			}
			_userMessages.AddCloseDocumentServerMessage(null);
			break;
		}
		return result;
	}

	public int GetStableId(XPathNavigator navigator)
	{
		int result = 1;
		InfoPathNodeMetadata metadata = ((IInfoPathNodeMetadata)navigator).Metadata;
		if (metadata != null)
		{
			result = metadata.EnsureStableId(this);
		}
		return result;
	}

	public int GetNextStableId()
	{
		return ++base.LatestStableId;
	}

	internal int GetEstimatedSessionSize()
	{
		return base.SerializedSize + DocumentChildState.GetTotalChildStateSize(this);
	}

	private void ExecuteBDCSolutionQuery(Dictionary<string, string> intputParameters)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		bool flag = false;
		Identity bDCConnectionInfo = null;
		if (intputParameters.TryGetValue("ID", out var value) && EntityInstanceIdEncoder.IsEncodedIdentifier(value))
		{
			object[] array = EntityInstanceIdEncoder.DecodeEntityInstanceId(value);
			bDCConnectionInfo = new Identity(array);
			flag = true;
		}
		if (!flag)
		{
			return;
		}
		for (int i = 0; i < base.DataAdapters.Count; i++)
		{
			if (base.DataAdapters[i] is DataAdapterBdcQuery dataAdapterBdcQuery)
			{
				dataAdapterBdcQuery.SetBDCConnectionInfo(bDCConnectionInfo);
				dataAdapterBdcQuery.Execute();
				break;
			}
		}
	}

	List<Signature> IRenderContext.GetSignatures(string dataDefinitionName)
	{
		return GetSignatures(dataDefinitionName);
	}

	int IRenderContext.GetStableId(XPathNavigator xPathNavigator)
	{
		return GetStableId(xPathNavigator);
	}

	int IRenderContext.GetNextStableId()
	{
		return GetNextStableId();
	}

	internal void Save(string userSuppliedFileName, bool forceSaveAs, bool overwrite)
	{
		string saveLocation = null;
		string text = userSuppliedFileName.Trim();
		PostbackSQMData.OnDocumentEditingSessionEnd(base.NumberOfPostbacks);
		base.NumberOfPostbacks = 0;
		PerformanceAgent.RecordEnd(PerformanceAgent.AgentType.Session, DateTime.UtcNow - base.DateTimeOfCreation, PerformanceAgent.ComputeInstanceName(Solution), success: true);
		if (text.Length == 0)
		{
			if (userSuppliedFileName.Length > 0)
			{
				forceSaveAs = true;
			}
			text = GetSuggestedFileName();
		}
		else if (!text.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
		{
			text += ".xml";
		}
		if (text.Length == 0 || forceSaveAs)
		{
			ShowSaveAsDialogHelper(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SaveAsEnterFileName), SaveAs.SaveMessageColor.Normal, text);
			return;
		}
		if (SaveLocation != null && SaveLocation.Length != 0)
		{
			bool flag = false;
			Uri uri = null;
			Uri uri2 = null;
			try
			{
				string absoluteLocation = "";
				if (SiteAndWebCache.TryCreateAbsoluteUrl(_contextSite, SaveLocation, SiteAndWebCache.UrlSyntaxType.PrefixSyntax, out absoluteLocation))
				{
					uri = new Uri(absoluteLocation);
				}
				else
				{
					flag = true;
				}
			}
			catch (InfoPathLocalizedException)
			{
				flag = true;
			}
			catch (UriFormatException)
			{
				flag = true;
			}
			catch (InfoPathException)
			{
				flag = true;
			}
			if (flag || !SiteAndWebCache.VerifyCrossSiteCollection(_contextSite, uri))
			{
				ShowInvalidSaveLocationError(SaveLocation, abortSave: true);
				return;
			}
			try
			{
				uri2 = new Uri(uri, text);
				saveLocation = uri2.AbsoluteUri;
			}
			catch (UriFormatException)
			{
				flag = true;
			}
			if (flag || !SiteAndWebCache.VerifyCrossSiteCollection(_contextSite, uri2))
			{
				ShowInvalidSaveLocationError(text, abortSave: false);
				return;
			}
			if (userSuppliedFileName.Length == 0 && FilePathUtils.GetFileNameFromUriNoEncoding(SaveLocation).Length == 0)
			{
				forceSaveAs = true;
			}
		}
		else
		{
			bool flag2 = false;
			Uri uri3 = null;
			Uri uri4 = null;
			if (string.IsNullOrEmpty(base.XmlLocation))
			{
				throw new InfoPathException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormServerConfigurationNoSessionState));
			}
			try
			{
				uri3 = new Uri(base.XmlLocation);
			}
			catch (UriFormatException)
			{
				flag2 = true;
			}
			if (flag2 || !SiteAndWebCache.VerifyCrossSiteCollection(_contextSite, uri3))
			{
				ShowInvalidSaveLocationError(uri3.AbsoluteUri, abortSave: false);
				return;
			}
			try
			{
				uri4 = new Uri(uri3, text);
			}
			catch (UriFormatException)
			{
				flag2 = true;
			}
			if (flag2 || !SiteAndWebCache.VerifyCrossSiteCollection(_contextSite, uri4))
			{
				ShowInvalidSaveLocationError(text, abortSave: false);
				return;
			}
			saveLocation = uri4.AbsoluteUri;
		}
		if (forceSaveAs)
		{
			ShowSaveAsDialogHelper(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SaveAsEnterFileName), SaveAs.SaveMessageColor.Normal, text);
		}
		else
		{
			SaveHelper(saveLocation, FilePathUtils.GetFileNameFromUri(text), userSuppliedFileName, overwrite);
		}
	}

	private void SaveHelper(string saveLocation, string fileName, string userSuppliedFileName, bool overwrite)
	{
		SPWeb val = SiteAndWebCache.Fetch().EnsureWeb(saveLocation);
		SPFile val2 = null;
		string text = string.Empty;
		string folderFromUri = FilePathUtils.GetFolderFromUri(saveLocation);
		using (Stream stream = new MemoryStream())
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831889525u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Recursion: Entering Xml document save. FormTemplate: {0}", (Solution != null) ? Solution.Information.Name.ToString() : string.Empty);
			}
			try
			{
				MainXml.Save(stream);
			}
			finally
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(1831889526u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Recursion: Leaving Xml document save. FormTemplate: {0}", (Solution != null) ? Solution.Information.Name.ToString() : string.Empty);
				}
			}
			stream.Seek(0L, SeekOrigin.Begin);
			try
			{
				val2 = val.GetFile(saveLocation);
			}
			catch (UriFormatException)
			{
			}
			catch (FileNotFoundException)
			{
			}
			catch (PathTooLongException ex3)
			{
				text = SPHttpUtility.HtmlEncode(ex3.Message);
				ULS.SendTraceTag(1831889527u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, text);
			}
			catch (ArgumentException)
			{
				text = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SaveAsInvalidCharacters), new object[1] { FilePathUtils.GetDisplayFormat(saveLocation) });
				ULS.SendTraceTag(1831889528u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, text);
			}
			if (val2 == null)
			{
				if (string.IsNullOrEmpty(text))
				{
					text = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SaveAsInvalidPath), new object[1] { FilePathUtils.GetDisplayFormat(folderFromUri) });
					ULS.SendTraceTag(1831889529u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, text);
				}
				ShowSaveAsDialogHelper(text, SaveAs.SaveMessageColor.Red, fileName);
				return;
			}
			bool flag = true;
			using (new AllowAccessDeniedException(allowAccessDenied: true))
			{
				try
				{
					SiteAndWebCache.CheckFileProperties(val2);
				}
				catch (FileNotFoundException)
				{
					flag = false;
				}
				catch (UnauthorizedAccessException)
				{
					text = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SaveAsAccessDenied), new object[1] { FilePathUtils.GetDisplayFormat(folderFromUri) });
					ULS.SendTraceTag(1831889530u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, text);
					ShowSaveAsDialogHelper(text, SaveAs.SaveMessageColor.Red, fileName);
					return;
				}
			}
			if (flag && (CheckedOut(val2, val, saveLocation, fileName) || MustAskForOverwrite(saveLocation, userSuppliedFileName, overwrite) || ConflictingUpdate(saveLocation, fileName, val2)))
			{
				return;
			}
			text = WriteFileToSharePoint(val, val2, stream, folderFromUri);
			if (!string.IsNullOrEmpty(text))
			{
				ShowSaveAsDialogHelper(text, SaveAs.SaveMessageColor.Red, fileName);
				return;
			}
		}
		base.TimeLastModified = val2.TimeLastModified.ToFileTime().ToString(CultureInfo.InvariantCulture);
		base.XmlLocation = saveLocation;
		SaveLocation = saveLocation;
		base.New = false;
		base.Dirty = false;
		if (base.Closing)
		{
			Close();
		}
	}

	private bool ConflictingUpdate(string saveLocation, string fileName, SPFile xmlFile)
	{
		if (string.Compare(base.XmlLocation, saveLocation, StringComparison.OrdinalIgnoreCase) == 0 && base.TimeLastModified != xmlFile.TimeLastModified.ToFileTime().ToString(CultureInfo.InvariantCulture))
		{
			string errorMessage = ((xmlFile.ModifiedBy == null) ? string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SaveAsFileModifiedUnknownUser), new object[1] { FilePathUtils.GetDisplayFormat(saveLocation) }) : string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SaveAsFileModified), new object[2]
			{
				FilePathUtils.GetDisplayFormat(saveLocation),
				FilePathUtils.GetDisplayFormat(((object)xmlFile.ModifiedBy).ToString())
			}));
			ShowSaveAsDialogHelper(errorMessage, SaveAs.SaveMessageColor.Red, fileName);
			return true;
		}
		return false;
	}

	private bool MustAskForOverwrite(string saveLocation, string userSuppliedFileName, bool overwrite)
	{
		if ((userSuppliedFileName.Length != 0 && !overwrite) || (userSuppliedFileName.Length == 0 && base.New && !overwrite))
		{
			saveLocation = FilePathUtils.GetDisplayFormat(saveLocation);
			string message = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SaveAsOverwritePrompt), new object[1] { saveLocation });
			Alert alert = new Alert(message, InfoPathResourceManager.Ids.SaveAsDialogTitle);
			string text = SPHttpUtility.EcmaScriptStringLiteralEncode(userSuppliedFileName);
			string code = string.Format(CultureInfo.InvariantCulture, "Dialog.Save('{0}',false,true);", new object[1] { text });
			alert.Buttons.Add(new DialogButton(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AlertButtonYes), code, terminating: false, defaultButton: false));
			alert.Buttons.Add(new DialogButton(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AlertButtonNo), "Dialog.Save('',true,false);", terminating: false, defaultButton: true));
			alert.Buttons.Add(new DialogButton(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AlertButtonCancel), "", terminating: true, defaultButton: false));
			UserMessages.AddShowDialogServerMessage(alert, sendData: true);
			return true;
		}
		return false;
	}

	private bool CheckedOut(SPFile xmlFile, SPWeb web, string saveLocation, string fileName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)xmlFile.CheckOutType != 2)
		{
			string errorMessage;
			if (xmlFile.CheckedOutBy != null)
			{
				if (((SPMember)xmlFile.CheckedOutBy).ID == ((SPMember)web.CurrentUser).ID)
				{
					return false;
				}
				errorMessage = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SaveAsFileLocked), new object[2]
				{
					FilePathUtils.GetDisplayFormat(saveLocation),
					FilePathUtils.GetDisplayFormat(((object)xmlFile.CheckedOutBy).ToString())
				});
			}
			else
			{
				errorMessage = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SaveAsFileLockedUnknownUser), new object[1] { FilePathUtils.GetDisplayFormat(saveLocation) });
			}
			ShowSaveAsDialogHelper(errorMessage, SaveAs.SaveMessageColor.Red, fileName);
			return true;
		}
		return false;
	}

	private string WriteFileToSharePoint(SPWeb web, SPFile xmlFile, Stream stream, string folderPath)
	{
		//IL_003b: Expected O, but got Unknown
		string text = string.Empty;
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			try
			{
				try
				{
					using (new AllowUnsafeUpdatesOnWeb(web, allowUnsafeUpdates: true))
					{
						xmlFile.SaveBinary(stream);
						_wasSavedOrSubmitted = true;
					}
				}
				catch
				{
					throw;
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				text = SPHttpUtility.HtmlEncode(((Exception)(object)ex2).Message);
				ULS.SendTraceTag(1831889712u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, text);
			}
			catch (DirectoryNotFoundException)
			{
				text = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SaveAsInvalidPath), new object[1] { FilePathUtils.GetDisplayFormat(folderPath) });
				ULS.SendTraceTag(1831889713u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, text);
			}
			catch (UnauthorizedAccessException)
			{
				text = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SaveAsAccessDenied), new object[1] { FilePathUtils.GetDisplayFormat(folderPath) });
				ULS.SendTraceTag(1831889714u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, text);
			}
			catch (PathTooLongException ex5)
			{
				text = SPHttpUtility.HtmlEncode(ex5.Message);
				ULS.SendTraceTag(1831889715u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, text);
			}
		}
		return text;
	}

	private string GetSuggestedFileName()
	{
		return FilePathUtils.GetFileNameFromUriNoEncoding(base.XmlLocation);
	}

	private static string GetFolderDisplayName(string folderPath)
	{
		string text = FilePathUtils.GetDisplayFormat(FilePathUtils.GetFolderFromUri(folderPath));
		if (!text.EndsWith("/", StringComparison.OrdinalIgnoreCase) && !text.EndsWith("\\", StringComparison.OrdinalIgnoreCase))
		{
			text += "/";
		}
		return text;
	}

	private void ShowSaveAsDialogHelper(string errorMessage, SaveAs.SaveMessageColor messageColor, string fileName)
	{
		string folderDisplayName;
		if (SaveLocation != null && SaveLocation.Length != 0)
		{
			folderDisplayName = GetFolderDisplayName(SaveLocation);
		}
		else
		{
			if (string.IsNullOrEmpty(base.XmlLocation))
			{
				throw new InfoPathException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormServerConfigurationNoSessionState));
			}
			folderDisplayName = GetFolderDisplayName(base.XmlLocation);
		}
		int num = errorMessage.LastIndexOf("&lt;/nativestack&gt;", StringComparison.Ordinal);
		if (num != -1)
		{
			num += "&lt;/nativestack&gt;".Length;
			errorMessage = errorMessage.Substring(num);
		}
		SaveAs dialog = new SaveAs(errorMessage, messageColor, folderDisplayName, fileName);
		UserMessages.AddShowDialogServerMessage(dialog, sendData: true);
	}

	private void ShowInvalidSaveLocationError(string saveLocation, bool abortSave)
	{
		string text = SPHttpUtility.HtmlEncode(saveLocation);
		string message = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SaveAsBadSaveLocation), new object[1] { text });
		Alert alert = new Alert(message, InfoPathResourceManager.Ids.SaveAsDialogTitle);
		alert.Buttons.Add(new DialogButton(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AlertButtonOK), abortSave ? string.Empty : "Dialog.Save('',true,false);", abortSave, defaultButton: true));
		UserMessages.AddShowDialogServerMessage(alert, sendData: true);
	}
}
