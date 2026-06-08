using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.ServiceModel;
using System.Threading;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Access.Services.BackgroundTasks;
using Microsoft.Office.Access.Services.DataServer.Operations;
using Microsoft.Office.Access.Services.DataServer.WebService;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

public class ExcelServiceBase
{
	[Serializable]
	internal sealed class ExcelArgumentException : AccessServerMessageIdException
	{
		internal string ArgumentName => (base.InnerException as ArgumentException).ParamName;

		internal ExcelArgumentException(ArgumentException inner)
			: base(AccessServerMessageId.InternalError, inner)
		{
		}
	}

	protected const int WaitBetweenLowMemoryRetries = 7000;

	protected const int DisposeUserOperationTimeoutInMilliseconds = 60000;

	internal static readonly CorrelationMaker CorrelationMaker = new CorrelationMaker(new byte[8] { 0, 0, 0, 0, 80, 247, 176, 11 });

	private Request m_request;

	private AutoCounter m_requestlessCallRequestAutoCounter;

	private UserOperation m_userOperation;

	private string m_operationName;

	private int m_id;

	private EvictableItem.Wrapper<Session> m_sessionWrapper;

	private SessionSite m_sessionSite;

	private SessionId m_editOpenWorkbookSessionId;

	private bool m_editModeOpenWorkbook;

	private Uri m_openWorkbookUrl;

	private bool m_newWorkbook;

	private Thread m_originalCallThread;

	private AsyncCallback m_asyncCallback;

	private WebServiceAsyncResult m_webServiceAsyncResult;

	private CommandResult m_result;

	private WebMethodType m_webMethodType;

	private WebMethodBehaviorAttribute m_webMethodBehavior;

	private CultureLogState m_cultureLogState;

	private string m_collaborationUserId;

	private bool? m_openWorkbookUndoEnabled;

	private bool m_openWorkbookRecyclable;

	private Guid m_cidForRequest;

	private string m_subscriberId;

	private ManualResetEvent m_disposeUserOperationEvent = new ManualResetEvent(initialState: false);

	private bool m_forceSyncCloseWorkbook;

	private bool m_okayToDisposeUserOperationOnDepartedCall;

	private ExcelServerRegionalSettings m_regionalSettings;

	internal static ExcelServerApp ExcelApp => ExcelServerApp.Instance;

	internal Guid RequestCorrelationId => m_cidForRequest;

	internal int EcsRequestId => m_id;

	internal WebServiceAsyncResult AsyncResult
	{
		get
		{
			return m_webServiceAsyncResult;
		}
		set
		{
			m_webServiceAsyncResult = value;
		}
	}

	internal WebMethodType WebMethodType => m_webMethodType;

	internal WebMethodBehaviorAttribute WebMethodBehavior => m_webMethodBehavior;

	internal Request Request => m_request;

	internal UserOperation UserOperation => m_userOperation;

	internal SessionSite SessionSite => m_sessionSite;

	internal string CollaborationUserId => m_collaborationUserId;

	internal Session Session
	{
		get
		{
			if (m_sessionWrapper != null)
			{
				return m_sessionWrapper.Item;
			}
			return null;
		}
	}

	internal Uri OpenWorkbookUrl
	{
		get
		{
			return m_openWorkbookUrl;
		}
		set
		{
			m_openWorkbookUrl = value;
		}
	}

	internal CultureLogState CultureLogState
	{
		get
		{
			return m_cultureLogState;
		}
		set
		{
			m_cultureLogState = value;
		}
	}

	internal string SubscriberId
	{
		get
		{
			return m_subscriberId;
		}
		set
		{
			m_subscriberId = value;
		}
	}

	protected bool OpenWorkbookRecyclable
	{
		get
		{
			return m_openWorkbookRecyclable;
		}
		set
		{
			m_openWorkbookRecyclable = value;
		}
	}

	protected bool EditModeOpenWorkbook
	{
		get
		{
			return m_editModeOpenWorkbook;
		}
		set
		{
			m_editModeOpenWorkbook = value;
		}
	}

	protected bool NewWorkbook
	{
		get
		{
			return m_newWorkbook;
		}
		set
		{
			m_newWorkbook = value;
		}
	}

	protected bool? OpenWorkbookUndoEnabled
	{
		get
		{
			return m_openWorkbookUndoEnabled;
		}
		set
		{
			m_openWorkbookUndoEnabled = value;
		}
	}

	protected bool ForceSyncCloseWorkbook
	{
		get
		{
			return m_forceSyncCloseWorkbook;
		}
		set
		{
			m_forceSyncCloseWorkbook = value;
		}
	}

	protected Thread OriginalCallThread
	{
		get
		{
			return m_originalCallThread;
		}
		set
		{
			m_originalCallThread = value;
		}
	}

	protected AsyncCallback WebMethodAsyncCallback
	{
		get
		{
			return m_asyncCallback;
		}
		set
		{
			m_asyncCallback = value;
		}
	}

	public ExcelServiceBase()
	{
		m_cidForRequest = GetNextCorrelationId(out m_id);
	}

	internal static void SafeSetContext()
	{
		SafeSetContext(null, ExcelApp);
	}

	internal static Guid GetNextCorrelationId(out int id)
	{
		return CorrelationMaker.GetNextCorrelationId(out id);
	}

	internal static void VerifyArgumentNonNull(object argument, string argumentName)
	{
		if (argument == null)
		{
			throw NewArgumentNullException(argumentName);
		}
	}

	internal static void VerifyStringArgumentValid(string argument, string argumentName, bool allowEmpty)
	{
		VerifyStringArgumentValid(argument, argumentName, allowEmpty, 32768);
	}

	internal static Exception NewArgumentException(string message, string argumentName)
	{
		ArgumentException inner = new ArgumentException(message, argumentName);
		return new ExcelArgumentException(inner);
	}

	internal static void VerifyCommandParameter(WebMethodBehaviorAttribute webMethodBehavior, WebMethodType webMethodType, CommandParameter parameter)
	{
		try
		{
			if (webMethodBehavior.RequiresInMemorySessionSite)
			{
				VerifyArgumentNonNull(parameter, "parameter");
				if (!webMethodBehavior.ForcesOpenSession)
				{
					VerifyStringArgumentValid(parameter.WorkbookId, "WorkbookId");
				}
				VerifyArgumentNonNull(parameter.RequestSiteId, "RequestSiteId");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(78423u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelService.VerifyCommandParameter: an exception has occurred when checking command parameter for web method {0}. Exception is: {1}", webMethodType.ToString(), ex);
			throw;
		}
	}

	internal static void VerifyCultureCommandParameter(CultureCommandParameter cultureParameter)
	{
		VerifyArgumentNonNull(cultureParameter, "cultureParameter");
		VerifyStringArgumentValid(cultureParameter.UICultureName, "cultureParameter.UICultureName");
		VerifyStringArgumentValid(cultureParameter.DataCultureName, "cultureParameter.DataCultureName");
		VerifyStringArgumentValid(cultureParameter.SharePointDataCultureName, "cultureParameter.SharePointDataCultureName", allowEmpty: true);
		VerifyStringArgumentValid(cultureParameter.TimeZoneSerialization, "cultureParameter.TimeZoneSerialization");
	}

	internal static Exception NewArgumentException(string argumentName)
	{
		ArgumentException inner = new ArgumentException("", argumentName);
		return new ExcelArgumentException(inner);
	}

	internal static void VerifyStringArgumentValid(string argument, string argumentName, int maxAllowedLength)
	{
		VerifyStringArgumentValid(argument, argumentName, allowEmpty: false, maxAllowedLength);
	}

	internal static void VerifyStringArgumentValid(string argument, string argumentName, bool allowEmpty, int maxAllowedLength)
	{
		VerifyStringArgumentValid(argument, argumentName, allowEmpty, maxAllowedLength, allowNull: false);
	}

	internal static void VerifyEnumerationArgument<T>(T enumValue, string argumentName)
	{
		if (!ExceptionHelper.VerifyEnumerationValue(enumValue))
		{
			throw NewArgumentException(argumentName);
		}
	}

	internal static void VerifyStringArgumentValid(string argument, string argumentName)
	{
		VerifyStringArgumentValid(argument, argumentName, allowEmpty: false);
	}

	internal static bool ShouldKillWorkbook(Exception ex)
	{
		return ex is SEHException || ex is AccessViolationException;
	}

	internal static void SafeSetContext(Request request, ExcelServerApp excelServerApp)
	{
		ManagedContext managedContext = new ManagedContext(request, excelServerApp);
		try
		{
			ManagedContextBase.SetContext(managedContext);
		}
		catch (Exception e)
		{
			if (ExceptionHelper.IsUnrecoverable(e))
			{
				throw;
			}
			managedContext.Dispose();
			throw;
		}
	}

	internal static UserOperation GetOriginalOperation(UserOperation userOperation)
	{
		return userOperation;
	}

	internal static UserOperation CreateNewJoiningUserOperation(out WebMethodBehaviorAttribute webMethodBehavior)
	{
		WebMethodBehaviorAttribute webMethodBehaviorAttribute = new WebMethodBehaviorAttribute();
		webMethodBehavior = webMethodBehaviorAttribute;
		return null;
	}

	internal static CommandResult CreateHealthScoreCommandResult()
	{
		return PrepareMinimalCommandResult();
	}

	internal void CheckIfRequestCanBeProcessed(WebMethodBehaviorAttribute webMethodBehavior, SessionId sessionId)
	{
		int num = 0;
		while (ExcelApp.BackgroundTaskManager.Health >= TaskHealth.Critical && num++ < 5000)
		{
			ULS.SendTraceTag(78424u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelService.CheckIfRequestCanBeProcessed: background task manager is not healthy - checked when processing {0} request, trying again #{1}", WebMethodType, num);
			Thread.Sleep(20000);
		}
		if (num > 0 && ExcelApp.BackgroundTaskManager.Health >= TaskHealth.Critical)
		{
			ULS.SendTraceTag(78425u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ExcelService.CheckIfRequestCanBeProcessed: background task manager is not healthy - checked when processing {0} request, returning error", WebMethodType);
			ULS.ShipAssertTag(78426u, UlsInformation.CalculationServer, condition: false);
			throw new SessionException(AccessServerMessageId.RetryError);
		}
		if (webMethodBehavior.AllocatesOnlyTemporaryMemory || ExcelApp.MemoryManager.HasAvailableResources())
		{
			return;
		}
		Thread.Sleep(7000);
		if (!ExcelApp.MemoryManager.HasAvailableResources())
		{
			if (sessionId == null && Session != null)
			{
				sessionId = Session.Site.SessionId;
			}
			ULS.SendTraceTag(78427u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ExcelService.CheckIfRequestCanBeProcessed: Memory Manager does not have available resources to execute the {0} request", WebMethodType);
			ULSEvent.eventAccSrvMaxPrivateBytesExceeded_ss.Send((sessionId == null) ? string.Empty : sessionId.ToString(), UserPrincipal.CurrentIdentityNameForTrace);
			throw new SessionException(AccessServerMessageId.RetryError);
		}
	}

	internal static void LogRequest(WebMethodType webMethod)
	{
		ULS.SendTraceTag(78428u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelService.LogRequest: starting request of type {0}.", webMethod.ToString());
		if (!ULS.ShouldTrace(UlsInformation.CalculationServer, ULSTraceLevel.Verbose))
		{
			return;
		}
		try
		{
			if (OperationContext.Current != null)
			{
				string s = OperationContext.Current.RequestContext.RequestMessage.ToString();
				XPathDocument xPathDocument;
				using (XmlReader reader = XmlReader.Create(new StringReader(s)))
				{
					xPathDocument = new XPathDocument(reader);
				}
				XPathNavigator xPathNavigator = xPathDocument.CreateNavigator();
				XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode("/*");
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xPathNavigator.NameTable);
				xmlNamespaceManager.AddNamespace("s", xPathNavigator2.NamespaceURI);
				s = xPathNavigator2.SelectSingleNode("s:Body", xmlNamespaceManager).InnerXml;
				if (s.Length > 10240)
				{
					ULS.SendTraceTag(78429u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServiceBase.LogRequest: Method {0} was called with this SOAP call (Truncated): {1}", webMethod.ToString(), s.Substring(0, 10240));
				}
				else
				{
					ULS.SendTraceTag(78430u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServiceBase.LogRequest: Method {0} was called with this SOAP call: {1}", webMethod.ToString(), s);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(78431u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServiceBase.LogRequest: Could not log request. An error has occurred: {0}", ex);
		}
	}

	internal void PrepareForOperationExecution(UserOperation operation)
	{
		string text = WebMethodType.ToString();
		string text2 = null;
		CommandParameter commandParameter = operation.CommandParameter;
		VerifyCommandParameter(WebMethodBehavior, WebMethodType, commandParameter);
		ULS.SendTraceTag(78432u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelService.PrepareForOperationExecution: AsyncBegin web method called for {0}", text);
		if (m_request != null)
		{
			throw new InvalidOperationException("There is already a request present on an async call call to BeginXXX.");
		}
		PreProcessRequest(commandParameter);
		if (SessionSite != null)
		{
			text2 = SessionSite.SessionId.ToString();
		}
		if (m_request == null)
		{
			ULS.SendTraceTag(78433u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelService.PrepareForOperationExecution: Begin portion of the method {0} called with no request, sessionId={1}", text, text2);
		}
		else
		{
			ULS.SendTraceTag(78434u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelService.PrepareForOperationExecution: Begin portion of the method {0} called with request.Id = {1}, sessionId={2}", text, m_request.Id, text2);
		}
	}

	internal void PrepareCommandResultAsync(AsyncHandler<ReloadAsyncArgs> callback, WebMethodBehaviorAttribute webMethodBehavior)
	{
		bool flag = false;
		m_result = PrepareMinimalCommandResult();
		if (!flag)
		{
			callback(null);
		}
	}

	internal void AppendCultureLogMessageItems(CultureLogState logState)
	{
		if (logState == null)
		{
			return;
		}
		if (m_cultureLogState == null)
		{
			m_cultureLogState = new CultureLogState();
		}
		foreach (CultureMessageItem item in logState)
		{
			m_cultureLogState.AddItem(item);
		}
	}

	internal AsyncCallback SyncGetWebMethodAsyncCallback()
	{
		AsyncCallback asyncCallback = Interlocked.Exchange(ref m_asyncCallback, null);
		if (asyncCallback == null)
		{
			ULS.SendTraceTag(78464u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServiceBase.SyncGetWebMethodAsyncCallback: WCF WebService callback already returned - not returning it again.");
		}
		else
		{
			ULS.SendTraceTag(78465u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServiceBase.SyncGetWebMethodAsyncCallback: WCF WebService callback is now going to be returned.");
		}
		return asyncCallback;
	}

	internal CommandResult EndProcessOperation()
	{
		ULS.SendTraceTag(78466u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServiceBase.EndProcessOperation: Called. UserOperation was finished synchronously: {0}", AsyncResult.CompletedSynchronously);
		try
		{
			if (m_regionalSettings != null)
			{
				ExcelServerRegionalSettings.Current = m_regionalSettings;
			}
			CommandResult commandResult = null;
			if (!m_userOperation.HasBeenDepartedFrom)
			{
				HelperMethods.SafeDispose(ref m_userOperation);
				if (AsyncResult.Exception != null)
				{
					ULS.SendTraceTag(78468u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServiceBase.EndProcessOperation: Found an exception on the AsyncResult of an operation which has not been departed from. Exception is {0}", AsyncResult.Exception);
					throw AsyncResult.Exception;
				}
				commandResult = m_result;
			}
			else
			{
				try
				{
					commandResult = PrepareMinimalCommandResult();
					commandResult.RequestId = m_userOperation.RequestId;
					ULS.SendTraceTag(78471u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServiceBase.EndProcessOperation: UserOperation which is departed from. CommandResult={0}", commandResult);
				}
				finally
				{
					if (m_okayToDisposeUserOperationOnDepartedCall)
					{
						ULS.SendTraceTag(78472u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServiceBase.EndProcessOperation: Going to dispose the user operation since it's not needed anymore.");
						HelperMethods.SafeDispose(ref m_userOperation);
					}
					else
					{
						ULS.SendTraceTag(78473u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServiceBase.EndProcessOperation: Signalling the user operation dispose event, to let QueueOperationComplete dispose it.");
						m_disposeUserOperationEvent.Set();
					}
				}
			}
			return commandResult;
		}
		finally
		{
			IDisposable asyncResult = AsyncResult;
			asyncResult.Dispose();
		}
	}

	internal IAsyncResult BeginProcessOperation(CommandParameter parameter, WebMethodType webMethodType, AsyncCallback callback, object state, UserOperation operation)
	{
		WebMethodBehaviorAttribute webMethodBehavior = WebMethodBehaviorAttribute.GetWebMethodBehavior(webMethodType);
		return BeginProcessOperation(parameter, webMethodBehavior, webMethodType, callback, state, operation);
	}

	internal IAsyncResult BeginProcessOperation(CommandParameter parameter, WebMethodBehaviorAttribute webMethodBehavior, WebMethodType webMethodType, AsyncCallback callback, object state, UserOperation operation)
	{
		bool flag = false;
		SessionId result = null;
		Exception ex = null;
		bool flag2 = false;
		try
		{
			if (parameter != null && !string.IsNullOrEmpty(parameter.WorkbookId))
			{
				if (!SessionId.TryParse(parameter.WorkbookId, out result))
				{
					ULS.SendTraceTag(78474u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ExcelService.BeginProcessOperation: The session Id '{0}' is corrupt and cannot be trusted.", parameter.WorkbookId);
					throw new UnspecifiedRecoverableException(string.Format(CultureInfo.InvariantCulture, "The session id '{0}' is corrupt and cannot be trusted.", new object[1] { parameter.WorkbookId }));
				}
				ExcelServerRegionalSettings.Current = result.RegionalSettings;
			}
			m_regionalSettings = ExcelServerRegionalSettings.Current;
			SafeSetContext();
			SetCorrelationId();
			ULS.CorrelationAdd("ECS RequestId", m_id.ToString(CultureInfo.InvariantCulture));
			ULS.CorrelationAdd("Name", "WebMethod: " + webMethodType);
			if (parameter != null)
			{
				string.IsNullOrEmpty(parameter.WorkbookId);
			}
			ExcelApp.SessionManager.LastIncomingRequestTimeStamp.Stamp();
			if (m_id % 4 == 0)
			{
				ExcelServerThreadPool.LogThreadPoolThreadStatus();
			}
			try
			{
				string text = webMethodType.ToString();
				SetWebMethodInformation(webMethodType, webMethodBehavior);
				InitializeOperation(operation, parameter);
				m_operationName = operation.ToString();
				VerifyCommandParameter(WebMethodBehavior, webMethodType, parameter);
				ULS.SendTraceTag(78475u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelService.BeginProcessOperation: AsyncBegin web method called for {0}", text);
				LogRequest(webMethodType);
				if (!ApplicationHost.SessionHostInstance.IsLocalInstanceOnline())
				{
					ULS.SendTraceTag(78476u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServiceBase.BeginProcessOperation: A request was sent to an offline excel server instance. Request Url: {0}.", ApplicationHost.GetRequestUrl());
					throw new UnspecifiedRecoverableException("Can't process request; service status is Offline");
				}
				VerifyExcelApp();
				ProcessRequestIdentity(WebMethodBehavior, parameter);
				operation.OnUserPrincipalReady();
				CheckIfRequestCanBeProcessed(WebMethodBehavior, result);
				if (m_request != null)
				{
					throw new InvalidOperationException("There is already a request present on an async call call to BeginXXX.");
				}
				PreProcessSession(parameter, WebMethodBehavior, result);
				operation.SessionSite = m_sessionSite;
				operation.OnSessionReady();
				OperationQueue operationQueue = ExcelApp.GlobalOperationQueue;
				if (SessionSite != null)
				{
					operationQueue = SessionSite.OperationQueue;
				}
				SetCorrespondingOperation(operation);
				OriginalCallThread = Thread.CurrentThread;
				AsyncResult = new WebServiceAsyncResult();
				AsyncResult.SetAsyncState(state);
				WebMethodAsyncCallback = callback;
				try
				{
					operationQueue.QueueOperationAsync(QueueOperationComplete, null, operation, QueueOperationFlags.None, parameter?.CompleteResponseTimeout ?? 0);
					flag = true;
				}
				finally
				{
					OriginalCallThread = null;
				}
			}
			catch (Exception ex2)
			{
				flag2 = true;
				ULS.SendTraceTag(78477u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServiceBase.BeginProcessOperation: Caught an exception: {0}", ex2);
				ex = ex2;
				ManagedContextBase.ResetContext();
				if (!flag)
				{
					operation.Dispose();
				}
				if (AsyncResult != null)
				{
					AsyncResult.Dispose();
					AsyncResult = null;
				}
				throw;
			}
			finally
			{
				if (flag2)
				{
					PostProcessRequest(null, ex);
				}
				else
				{
					PostProcessBeginPart();
				}
			}
		}
		catch
		{
			ManagedContextBase.ResetContext();
			if (!flag)
			{
				operation.Dispose();
			}
			if (AsyncResult != null)
			{
				AsyncResult.Dispose();
				AsyncResult = null;
			}
			throw;
		}
		return AsyncResult;
	}

	internal static void ProcessRequestIdentity(WebMethodBehaviorAttribute webMethodBehavior, CommandParameter parameter)
	{
		string displayName = parameter?.UserFriendlyDisplayName ?? string.Empty;
		UserPrincipal dispose = null;
		try
		{
			IPrincipal currentPrincipal = Thread.CurrentPrincipal;
			IIdentity identity = currentPrincipal?.Identity;
			if ((identity == null || !identity.IsAuthenticated) && parameter != null && parameter.PartnerRequest)
			{
				ULS.SendTraceTag(128664u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelService.ProcessRequestIdentity: Skipping identity processing in ManagedServicesOnly mode.");
				return;
			}
			if (identity == null)
			{
				ULS.SendTraceTag(78481u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ExcelService.ProcessRequestIdentity: caller is not authenticated");
				throw new AuthorizationException(AccessServerMessageId.NotMemberOfRole);
			}
			dispose = currentPrincipal as UserPrincipal;
			if (dispose == null)
			{
				if (!ApplicationHost.SessionHost.IsClaimsIdentity(identity))
				{
					ULS.SendTraceTag(78482u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ExcelService.ProcessRequestIdentity: caller identity is neither Claims nor Windows");
					throw new AuthorizationException(AccessServerMessageId.NotMemberOfRole);
				}
				dispose = new UserPrincipal(currentPrincipal, displayName);
			}
			UserPrincipal.SetCurrentPrincipalForRequest(dispose);
			dispose = null;
		}
		finally
		{
			HelperMethods.SafeDispose(ref dispose);
		}
		ULS.CorrelationAdd("User", UserPrincipal.CurrentIdentityNameForTrace);
	}

	internal void PreProcessSession(CommandParameter parameter, WebMethodBehaviorAttribute webMethodBehavior, SessionId sessionId)
	{
		if (!ApplicationHost.SessionHostInstance.IsProductEnabled)
		{
			throw new SessionException(AccessServerMessageId.ProductExpired);
		}
		if ((parameter == null || !parameter.PartnerRequest) && ApplicationHost.SessionHostInstance.UseHttpsForWebServices)
		{
			ULSEvent.eventAccSrvEncryptionTooLowEcs_ss.Send((sessionId == null) ? string.Empty : sessionId.ToString(), UserPrincipal.CurrentIdentityNameForTrace);
			throw new AuthorizationException(AccessServerMessageId.InternalError);
		}
		if (sessionId != null)
		{
			ULS.CorrelationAdd("Session", sessionId.ToString());
		}
		if (webMethodBehavior.RequiresInMemorySessionSite)
		{
			bool flag = false;
			if (webMethodBehavior.RequiresInMemorySession)
			{
				flag = true;
			}
			else
			{
				m_sessionSite = ExcelApp.SessionManager.GetSessionSite(parameter);
				m_collaborationUserId = sessionId.CollaborationUserId;
			}
			if (flag)
			{
				m_sessionWrapper = ExcelApp.SessionManager.GetSessionAndMarkUsed(parameter, webMethodBehavior, m_editModeOpenWorkbook, m_openWorkbookUrl, m_newWorkbook, m_subscriberId, out m_editOpenWorkbookSessionId, out m_collaborationUserId);
				m_sessionSite = m_sessionWrapper.Item.Site;
				if (m_openWorkbookUndoEnabled.HasValue && !m_sessionSite.IsUndoEnabledInitialized)
				{
					m_sessionSite.SetUndoEnabled(m_openWorkbookUndoEnabled.Value);
				}
				if (m_openWorkbookRecyclable)
				{
					m_sessionWrapper.Item.SetRecyclable();
				}
			}
			if (m_sessionSite.IsEditMode && parameter != null && string.IsNullOrEmpty(parameter.RequestId))
			{
				m_sessionSite.IncrementCollaborationUserRequestCount(m_collaborationUserId);
			}
		}
		if (!webMethodBehavior.ForcesOpenSession && parameter != null && string.IsNullOrEmpty(parameter.RequestId) && webMethodBehavior.RequiresInMemorySessionSite)
		{
			m_subscriberId = m_sessionSite.SubscriberId;
		}
	}

	internal void SetWebMethodInformation(WebMethodType webMethodType)
	{
		WebMethodBehaviorAttribute webMethodBehavior = WebMethodBehaviorAttribute.GetWebMethodBehavior(webMethodType);
		SetWebMethodInformation(webMethodType, webMethodBehavior);
	}

	internal void SetWebMethodInformation(WebMethodType webMethodType, WebMethodBehaviorAttribute webMethodBehavior)
	{
		m_webMethodType = webMethodType;
		m_webMethodBehavior = webMethodBehavior;
	}

	internal void InitializeOperation(UserOperation userOperation, CommandParameter parameter)
	{
		userOperation.CommandParameter = parameter;
		userOperation.ExcelServiceBase = this;
		userOperation.SetOperationBehavior(Microsoft.Office.Access.Services.DataServer.Operations.OperationBehaviorAttribute.GetOperationBehavior(userOperation.ExcelServiceBase.WebMethodType));
	}

	internal void SetCorrespondingOperation(UserOperation operation)
	{
		m_userOperation = operation;
	}

	internal void QueueOperationComplete(OperationQueue.QueueOperationAsyncArgs args)
	{
		try
		{
			ULS.SendTraceTag(78499u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServiceBase.QueueOperationComplete: Called.");
			CommandResult result = null;
			if (!args.HasError)
			{
				result = m_result;
			}
			PostProcessRequest(result, args.Exception);
		}
		catch (Exception exception)
		{
			AsyncResult.Exception = exception;
		}
		bool flag = false;
		if (OriginalCallThread == Thread.CurrentThread)
		{
			AsyncResult.SetCompletedSynchronously(value: true);
		}
		AsyncCallback asyncCallback = SyncGetWebMethodAsyncCallback();
		if (asyncCallback != null)
		{
			asyncCallback(AsyncResult);
		}
		else
		{
			flag = true;
		}
		if (flag && m_userOperation.HasBeenDepartedFrom)
		{
			SessionManager.OngoingRequestInfo ongoingRequestInfo = new SessionManager.OngoingRequestInfo(m_userOperation);
			ongoingRequestInfo.CommandResult = m_result;
			ongoingRequestInfo.Exception = AsyncResult.Exception;
			AsyncResult.Exception = null;
			m_userOperation.SessionSite.ExcelApp.SessionManager.AddOngoingRequestInfo(m_userOperation.RequestId, ongoingRequestInfo);
			if (OriginalCallThread == Thread.CurrentThread)
			{
				m_okayToDisposeUserOperationOnDepartedCall = true;
			}
			else
			{
				if (!m_disposeUserOperationEvent.WaitOne(60000, exitContext: false))
				{
					throw new InvalidOperationException("Expecting the dispose user operation event to be signalled by now.");
				}
				HelperMethods.SafeDispose(ref m_userOperation);
			}
		}
		AsyncResult.SetComplete(value: true);
	}

	internal void PreProcessRequest(CommandParameter parameter)
	{
		CheckIfRequestCanBeProcessed(WebMethodBehavior, null);
		if (DebugManager.IsBehaviorOverridden(DebugManager.BehaviorChange.SleepOnPreprocess))
		{
			Thread.Sleep(10000);
		}
		Request request = null;
		try
		{
			if (WebMethodBehavior.CreatesRequest)
			{
				ULS.SendTraceTag(78530u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServerBase.PreProcessRequest: Preparing for operation that needs a Request object");
				request = new Request(Session, WebMethodBehavior, parameter.RequestSiteId);
				request.SetExcelServiceBase(this);
				ManagedContext.Current.SetRequest(request);
				ExcelApp.RequestManager.Add(request);
				request.CommandParameter = parameter;
				_ = WebMethodBehavior.RequiresReadyWorkbook;
				if (DebugManager.IsBehaviorOverridden(DebugManager.BehaviorChange.SleepAfterRequestExists))
				{
					Thread.Sleep(10000);
				}
			}
			else
			{
				ULS.SendTraceTag(78532u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServerSoap.PreProcessRequest: Preparing for operation that does not need a Request object");
				m_requestlessCallRequestAutoCounter = Request.CreateRequestAutoCounter();
			}
		}
		catch (Exception ex)
		{
			if (ExceptionHelper.IsUnrecoverable(ex))
			{
				throw;
			}
			ULS.SendTraceTag(78533u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ExcelService.PreProcessRequest: Failed the request creation phase/context setting phase. Error was: {0}", ex);
			if (ManagedContext.Current != null)
			{
				ManagedContextBase.ResetContext();
			}
			if (Session != null)
			{
				Session.EndRequest(WebMethodBehavior, parameter.IsProtocolClientId("ms-ewa"), Session.TrustedLocationSettings);
				Session.SetUnresponsive();
			}
			request?.Dispose();
			throw;
		}
		m_request = request;
	}

	protected static void VerifyStringArgumentValid(string argument, string argumentName, bool allowEmpty, int maxAllowedLength, bool allowNull)
	{
		if (argument == null)
		{
			if (!allowNull)
			{
				throw NewArgumentNullException(argumentName);
			}
		}
		else if (argument.Length > maxAllowedLength || (argument.Length == 0 && !allowEmpty))
		{
			throw NewInvalidStringArgumentException(argument, argumentName);
		}
	}

	protected static Exception NewArgumentNullException(string argumentName)
	{
		ArgumentException inner = new ArgumentNullException(argumentName);
		return new ExcelArgumentException(inner);
	}

	protected static Exception NewInvalidStringArgumentException(string argument, string argumentName)
	{
		Exception ex = null;
		if (argument == null)
		{
			return NewArgumentNullException(argumentName);
		}
		return NewArgumentException(argument, argumentName);
	}

	protected static void VerifyExcelApp()
	{
		if (ExcelApp == null)
		{
			throw new UnspecifiedRecoverableException();
		}
	}

	[PreJit]
	protected static void PostProcessBeginPart()
	{
		ULS.SendTraceTag(78534u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServiceBase.PostProcessBeginPart: PostProcessBeginPart called - resetting thread information after BeginXXX part of web-method has been called.");
		try
		{
			ManagedContextBase.ResetContext();
		}
		catch (Exception ex)
		{
			try
			{
				ULS.SendTraceTag(78536u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "ExcelServiceBase.PostProcessBeginPart: There was an exception when trying to post-process the begin part of a web-method. Error was: {0}", ex);
			}
			catch (OutOfMemoryException)
			{
			}
			throw new AccessServiceSoap.AdsFaultException();
		}
	}

	protected static CommandResult PrepareMinimalCommandResult()
	{
		CommandResult commandResult = new CommandResult();
		commandResult.HealthInformation = new ServerHealthInformation();
		commandResult.HealthInformation.HealthScore = ExcelServerApp.Instance.HealthScore;
		commandResult.HealthInformation.StateFlags = ExcelServerApp.Instance.ServerStateFlags;
		return commandResult;
	}

	protected void SetCorrelationId()
	{
		ManagedContext current = ManagedContext.Current;
		if (current != null)
		{
			current.SharedContext.CorrelationId = m_cidForRequest;
			current.SetCorrelationId();
		}
	}

	[PreJit]
	protected void PostProcessRequest(CommandResult result, Exception ex)
	{
		ULS.SendTraceTag(78538u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServiceBase.PostProcessRequest: Called with ex={0}", ex);
		if (ULS.CorrelationGet() != Guid.Empty)
		{
			if (ex == null)
			{
				ULS.CorrelationAdd("Result", "Success");
			}
			else
			{
				ULS.CorrelationAdd("Result", ex.ToString());
			}
		}
		WebMethodBehaviorAttribute webMethodBehavior = WebMethodBehavior;
		if (result != null)
		{
			ULS.SendTraceTag(78539u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServiceBase.PostProcessRequest: UserOp={0}, CommandResult={1}", m_operationName, result);
		}
		string @string = null;
		bool flag = true;
		if (DebugManager.IsBehaviorOverridden(DebugManager.BehaviorChange.SleepOnPostProcess))
		{
			Thread.Sleep(10000);
		}
		try
		{
			try
			{
				if (SessionSite != null)
				{
					@string = SessionSite.SessionId.ToString();
				}
				if (m_request != null)
				{
					Session session = m_request.Session;
					if (session != null && !session.IsResponsive)
					{
						throw new SessionException(AccessServerMessageId.NewWorkbookSessionTimeout);
					}
				}
				if (m_requestlessCallRequestAutoCounter != null)
				{
					m_requestlessCallRequestAutoCounter.Dispose();
					m_requestlessCallRequestAutoCounter = null;
				}
				if (ex != null)
				{
					Exception ex2 = ex;
					if (ex is AsyncThreadException)
					{
						ULS.SendTraceTag(78540u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelService.PostProcessRequest: Found AsyncThreadException. Extracting original exception from it. AsyncThreadException was: {0}", ex.ToString());
						ex = ex.InnerException;
					}
					ULS.SendTraceTag(78541u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelService.PostProcessRequest: web method: {0}, got exception {1}", WebMethodType.ToString(), ex.ToString());
					if (ex is ExcelArgumentException ex3)
					{
						ULS.SendTraceTag(78542u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelService.PostProcessRequest: Invalid argument {0} passed to WebMethod {1}.", ex3.ArgumentName, WebMethodType.ToString());
						throw ex2;
					}
					if (ex is OutOfMemoryException)
					{
						ExcelApp.MemoryManager.NotifyOutOfResources();
						string str = (UserPrincipal.IsCurrentIdentitySet ? UserPrincipal.CurrentIdentityNameForTrace : string.Empty);
						ULSEvent.eventAccSrvMemoryAllocationFailed_ss.Send(@string, StringUtilities.ToScrubString(str));
						throw SessionException.RetryErrorInstance;
					}
					if (ex is ThreadAbortException)
					{
						ULS.SendTraceTag(78543u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelService.PostProcessRequest: ThreadAbort exception thrown. Cancelling abort and translating to Timeout. Attempting to reset abort state.");
						throw new SessionException(AccessServerMessageId.MaxRequestDurationExceeded);
					}
					if (ex is EcsRecoverableException ex4)
					{
						ULS.SendTraceTag(78544u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelService.PostProcessRequest: Excel Server Recoverable Exception: {0}", ex4);
						PerfCounter.Increment(PerfCounter.PerfCounterId.EsEcsRequestsWithErrorsPerSecond);
						throw ex2;
					}
					if (ex is AccessServiceSoap.AdsFaultException)
					{
						ULS.SendTraceTag(78545u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelService.PostProcessRequest: Throwing a SOAP exception: {0}", ex);
						throw ex;
					}
					if (ex is SessionException)
					{
						ULS.SendTraceTag(78546u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelService.PostProcessRequest: Throwing a session exception: {0}", ex);
						throw ex2;
					}
					ULS.SendExceptionTag(78547u, UlsInformation.CalculationServer, ex2, "ExcelService.PostProcessRequest: Excel Server Exception: {0}", ex2);
					PerfCounter.Increment(PerfCounter.PerfCounterId.EsEcsRequestsWithErrorsPerSecond);
					throw ex2;
				}
			}
			catch (EcsRecoverableException source)
			{
				throw AccessServiceSoap.AdsFaultException.FromEcsRecoverableException(source);
			}
			catch (OutOfMemoryException)
			{
				throw SessionException.PublicRetryErrorInstance;
			}
			catch (Exception ex6)
			{
				if (ExceptionHelper.IsUnrecoverable(ex6))
				{
					flag = false;
					HelperMethods.HandleShutdown(ex6);
					throw;
				}
				throw;
			}
			finally
			{
				try
				{
					if (flag)
					{
						if (m_request != null && m_cultureLogState != null)
						{
							ServerCultureHelper.WriteToLogs(m_cultureLogState, m_request);
							m_cultureLogState = null;
						}
						if (SessionSite != null)
						{
							if ((webMethodBehavior.ForcesOpenSession && ex != null) || webMethodBehavior.ClosesSession)
							{
								try
								{
									HelperMethods.SafeDispose(ref m_sessionWrapper);
									SessionSite.CloseWorkbook(m_collaborationUserId, webMethodBehavior.ClosesSession, m_forceSyncCloseWorkbook);
								}
								catch (Exception ex7)
								{
									ULS.SendTraceTag(78548u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "ExcelService.PostProcessRequest: Was unable to properly close workbook. Will ignore this error since at worst case the session will be GCed later. Error was: {0}", ex7);
								}
							}
							else
							{
								_ = Session;
							}
						}
						if (m_request != null)
						{
							ExcelApp.RequestManager.Remove(m_request);
							SessionManager.EndRequest(m_request);
							m_request.Dispose();
							m_request = null;
							ULS.SendTraceTag(78550u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelService.PostProcessRequest: finished request of type {0}", WebMethodType.ToString());
						}
						m_sessionSite = null;
						HelperMethods.SafeDispose(ref m_sessionWrapper);
					}
				}
				catch (Exception ex8)
				{
					Exception ex9 = ex8;
					if (ex8 is AsyncThreadException)
					{
						ex9 = ex8.InnerException;
					}
					if (ExceptionHelper.IsUnrecoverable(ex9))
					{
						HelperMethods.HandleShutdown(ex9);
						throw;
					}
					if (ex9 is OutOfMemoryException)
					{
						ExcelApp.MemoryManager.NotifyOutOfResources();
						ULSEvent.eventAccSrvMemoryAllocationFailed_ss.Send(@string, UserPrincipal.CurrentIdentityNameForTrace);
						Exception ex10 = new SessionException(AccessServerMessageId.RetryError);
					}
					if (m_request != null)
					{
						m_request.Dispose();
						m_request = null;
					}
					throw;
				}
				finally
				{
					ULS.SendTraceTag(78551u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServiceBase.PostProcessRequest: Resetting context.");
					ManagedContextBase.ResetContext();
				}
			}
		}
		catch (Exception ex11)
		{
			if (ex11 is AccessServiceSoap.AdsFaultException)
			{
				throw;
			}
			try
			{
				Exception ex13 = ex11;
				if (ex11 is AsyncThreadException)
				{
					ex13 = ex11.InnerException;
				}
				ULS.SendExceptionTag(78553u, UlsInformation.CalculationServer, ex13, "ExcelService.PostProcessRequest: The server encountered a very serious error and will continue to function. Please log this as a bug. Exception was: {0}", ex13);
				if (ExceptionHelper.IsUnrecoverable(ex13))
				{
					HelperMethods.HandleShutdown(ex13);
					throw;
				}
			}
			catch (Exception ex14)
			{
				HelperMethods.HandleShutdown(ex14);
				throw;
			}
			throw AccessServiceSoap.AdsFaultException.FromEcsRecoverableException(new UnspecifiedRecoverableException());
		}
	}
}
