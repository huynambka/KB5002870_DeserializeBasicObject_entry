using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Principal;
using System.ServiceModel;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Proxy;

internal abstract class ServerSession
{
	internal delegate CommandResult CoreWebMethod(CommandParameter parameterDelegate);

	private enum EncodedSessionIndexes
	{
		ServerId,
		EcsSessionId,
		Count
	}

	[Serializable]
	internal class RetryException : Exception
	{
		internal RetryException(BaseServerSessionException innerException)
			: base("RetryException", innerException)
		{
		}
	}

	private static int s_totalActiveRequestsCount;

	private ServerInfo m_serverInfo;

	private SessionId m_ecsSessionId;

	private string m_sessionId;

	private bool m_editMode;

	internal static string StaticUserName => ApplicationHost.SessionHost.CurrentUserName;

	internal string ServerId => ServerInfo.ServerId;

	internal SessionId EcsSessionId => m_ecsSessionId;

	internal ServerInfo ServerInfo
	{
		get
		{
			return m_serverInfo;
		}
		set
		{
			m_serverInfo = value;
			m_sessionId = null;
		}
	}

	internal abstract IAccessServicesHost ServerHost { get; }

	internal abstract string UserName { get; }

	internal abstract LoadBalancer LoadBalancer { get; }

	internal abstract EncryptedConnectionMode RequireEncryptedUserConnection { get; }

	protected virtual bool EditMode
	{
		get
		{
			return m_editMode;
		}
		set
		{
			m_editMode = value;
		}
	}

	private bool Unreachable => ServerInfo.Unreachable;

	protected string LogServerUrl => ServerInfo.LogServerUrl;

	private bool HasEcsSessionId => m_ecsSessionId != null;

	public ServerSession(ServerInfo serverInfo, SessionId ecsSessionId, bool failover, string previousServerId)
	{
		ServerInfo = serverInfo;
		m_ecsSessionId = ecsSessionId;
	}

	internal static ServerSession GetServerBySessionId(string sessionId, LoadBalancer loadBalancer)
	{
		DecodeSessionId(sessionId, out var serverId, out var ecsSessionId);
		ServerSession serverSession;
		if (!loadBalancer.TryGetServerByServerId(serverId, out var serverInfo))
		{
			ULSEvent.eventAccSrvWfeAdsNotAvailable_sss.Send(serverId, ecsSessionId.ToString(), StaticUserName);
			ULS.SendTraceTag(3010581u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.GetServerBySessionId: No Ecs server is available to proccess the request for ecsSessionId: {0} with server: {1}", ecsSessionId, serverId);
			if (!ecsSessionId.EditMode)
			{
				throw new ServerSessionException(AccessServerMessageId.InternalError);
			}
			serverInfo = loadBalancer.GetFailoverServer(serverId);
			serverSession = LoadBalancer.CreateNewSession(serverInfo, ecsSessionId, failover: true, serverId);
		}
		else
		{
			serverSession = LoadBalancer.CreateNewSession(serverInfo, ecsSessionId);
		}
		serverSession.EditMode = ecsSessionId.EditMode;
		return serverSession;
	}

	private static void DecodeSessionId(string sessionId, out string serverId, out SessionId ecsSessionId)
	{
		serverId = null;
		ecsSessionId = null;
		if (HelperMethods.TryDecodeLengthEncodedString(sessionId, 2, out var decodedElements) && SessionId.TryParse(decodedElements[1], out ecsSessionId))
		{
			serverId = decodedElements[0];
			return;
		}
		ULSEvent.eventAccSrvWfeInvalidSessionID_s.Send(StaticUserName);
		throw new InvalidSessionIdException("Invalid composite session id " + sessionId);
	}

	internal static void SafeCloseChannel(IClientChannel channel, TimeSpan closeTimeout)
	{
		if (channel.State == CommunicationState.Faulted)
		{
			channel.Abort();
			return;
		}
		try
		{
			channel.Close(closeTimeout);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1632474u, UlsInformation.Wfe, ULSTraceLevel.Monitorable, "ServerSession.SafeCloseChannel: Failed to close client channel. Exception was: {0}", ex);
			channel.Abort();
		}
	}

	internal CommandResult ExecuteWebMethod(WebMethodType webMethodType, CommandParameter parameter, CoreWebMethod coreWebMethod)
	{
		return ExecuteWebMethod(webMethodType, WebMethodBehaviorAttribute.GetWebMethodBehavior(webMethodType), parameter, coreWebMethod);
	}

	private CommandResult ExecuteWebMethod(WebMethodType webMethodType, WebMethodBehaviorAttribute webMethodBehavior, CommandParameter parameter, CoreWebMethod coreWebMethod)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.WFEProxy, webMethodType);
		monitoredScopeToLogResponseData.AppendNote("CurrentUICulture", Thread.CurrentThread.CurrentUICulture.Name);
		monitoredScopeToLogResponseData.AppendNote("CurrentCulture", Thread.CurrentThread.CurrentCulture.Name);
		ULS.CorrelationAdd("Name", "ProxyMethod: " + webMethodType);
		if (m_ecsSessionId != null)
		{
			string value = EcsSessionId.ToString();
			if (!string.IsNullOrEmpty(value))
			{
				ULS.CorrelationAdd("Session", value);
			}
		}
		if (HttpContext.Current != null && HttpContext.Current.Request.Cookies["TestId"] != null)
		{
			string value2 = HttpContext.Current.Request.Cookies["TestId"].Value;
			if (string.IsNullOrEmpty(value2))
			{
				ULS.SendTraceTag(7454933u, UlsInformation.Wfe, ULSTraceLevel.Medium, "Missing TestId from test request.");
			}
			else
			{
				parameter.RequestId = HttpContext.Current.Request.Cookies["TestId"].Value;
			}
		}
		ULS.CorrelationAdd("User", WindowsIdentity.GetCurrent().Name);
		int retryCount = 0;
		while (CanRetryRequest(retryCount))
		{
			try
			{
				try
				{
					LogApplicationInfo();
					ULS.SendTraceTag(1632475u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.ExecuteWebMethod: Sending request to {0}", ServerInfo.ToString());
					CommandResult commandResult;
					using (new MonitoredScopeToLogResponseData(AccessServicesSubsystem.WFEProxy, "ExecuteWebMethodCore"))
					{
						commandResult = ExecuteWebMethodCore(webMethodType, webMethodBehavior, parameter, coreWebMethod, retryCount);
					}
					commandResult.StartValidatingOnAccess();
					if (retryCount > 0)
					{
						monitoredScopeToLogResponseData.AppendNote("Successful Attempt#", string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { retryCount }));
						monitoredScopeToLogResponseData.ClearError();
					}
					ULS.CorrelationAdd("Result", "Success");
					return commandResult;
				}
				catch (Exception ex)
				{
					ULS.CorrelationAdd("Result", ex.ToString());
					monitoredScopeToLogResponseData.SetErrorDetails(ex);
					throw;
				}
			}
			catch (RetryException re)
			{
				monitoredScopeToLogResponseData.AppendNote("Failed Attempt#", string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { retryCount }));
				HandleRetryException(webMethodType, webMethodBehavior, parameter, ref retryCount, re);
			}
		}
		throw new ServerSessionException(AccessServerMessageId.InternalError);
	}

	private void HandleRetryException(WebMethodType webMethodType, WebMethodBehaviorAttribute webMethodBehavior, CommandParameter parameter, ref int retryCount, RetryException re)
	{
		parameter.RequestId = string.Empty;
		string workbookId = parameter.WorkbookId;
		ULS.SendTraceTag(1632477u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.HandleRetryException: Caught a retry exception from server {0} [id: {1}]. EcsSessionId: {2} RetryCount: {3}, WebMethodName: {4}", LogServerUrl, ServerId, workbookId, retryCount, webMethodType.ToString());
		retryCount++;
		if (!CanRetryRequest(retryCount))
		{
			ULS.SendTraceTag(1632479u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.HandleRetryException: Exhausted retries for server {0} [id: {1}]. SessionId: {2}, WebMethodName: {3}", LogServerUrl, ServerId, workbookId, webMethodType.ToString());
			throw re.InnerException;
		}
		if (webMethodBehavior.ForcesOpenSession || EditMode)
		{
			if (webMethodBehavior.ForcesOpenSession)
			{
				ClearEcsSessionId();
			}
			else
			{
				if (!Unreachable)
				{
					throw re.InnerException;
				}
				if (!AllowECSRedirect(parameter, webMethodBehavior))
				{
					throw new ServerSessionException(AccessServerMessageId.ServerUnreachable);
				}
			}
			string serverId = ServerId;
			ServerInfo = LoadBalancer.GetFailoverServer(serverId);
			ULS.SendTraceTag(1632482u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.HandleRetryException: About to retry on server {0} [id: {1}]. SessionId: {2}, RetryCount: {{{3}}}, WebMethodName: {4}", LogServerUrl, ServerId, workbookId, retryCount, webMethodType.ToString());
			return;
		}
		throw re.InnerException;
	}

	internal string GetSessionId()
	{
		if (!HasEcsSessionId)
		{
			throw new ServerSessionException(AccessServerMessageId.InternalError);
		}
		if (string.IsNullOrEmpty(m_sessionId))
		{
			m_sessionId = EncodeSessionId(ServerId, EcsSessionId.ToString());
		}
		return m_sessionId;
	}

	internal bool TrySetEcsSessionId(string ecsSessionId)
	{
		ExceptionHelper.VerifyStringArgumentValid(ecsSessionId, "ecsSessionId");
		bool flag = SessionId.TryParse(ecsSessionId, out m_ecsSessionId);
		if (flag)
		{
			m_sessionId = null;
		}
		return flag;
	}

	protected virtual IDisposable OpeningConnectionDisposableToken()
	{
		return null;
	}

	private static string EncodeSessionId(string serverId, string ecsSessionId)
	{
		return HelperMethods.LengthEncodeStrings(new string[2] { serverId, ecsSessionId });
	}

	private static bool AllowECSRedirect(CommandParameter parameter, WebMethodBehaviorAttribute webMethodBehavior)
	{
		if (!HelperMethods.IsProtocolClientId(parameter.ProtocolClientId, "ms-ewa") && !webMethodBehavior.ForcesOpenSession)
		{
			return webMethodBehavior.AllowRetryFailover;
		}
		return true;
	}

	private static bool CanRetryRequest(int retryCount)
	{
		return retryCount < 3;
	}

	private static void LogCommandResult(CommandResult result, string webMethod)
	{
		try
		{
			if (!ULS.ShouldTrace(UlsInformation.Wfe, ULSTraceLevel.Verbose))
			{
				return;
			}
			XmlSerializer xmlSerializer = new XmlSerializer(result.GetType(), string.Empty);
			using MemoryStream stream = new MemoryStream();
			using LimitingStream stream2 = new LimitingStream(stream, 10240L);
			using StreamReader streamReader = new StreamReader(stream);
			string text = null;
			xmlSerializer.Serialize(stream2, result);
			streamReader.BaseStream.Seek(0L, SeekOrigin.Begin);
			text = streamReader.ReadToEnd();
			ULS.SendTraceTag(1634315u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.LogCommandResult: Method {0} returned with this CommandResult: {1}", webMethod, text);
		}
		catch (Exception ex)
		{
			if (ex.InnerException is StringLimitExceededException)
			{
				ULS.SendTraceTag(1634316u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.LogCommandResult: The size of CommandResult is too large. Not logging it.");
				return;
			}
			ULS.SendTraceTag(1634317u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.LogCommandResult: There was an exception trying to log the command result. Error was: {0}", ex);
		}
	}

	protected CommandResult ExecuteWithSecurityContext(CoreWebMethod coreWebMethod, CommandParameter parameter)
	{
		CommandResult commandResult = null;
		ServerInfo.StampLastSentRequest();
		int workerThreads;
		int completionPortThreads;
		try
		{
			int num = Interlocked.Increment(ref s_totalActiveRequestsCount);
			int num2 = ServerInfo.InterlockedIncrementActiveRequestsCount();
			ThreadPool.GetAvailableThreads(out workerThreads, out completionPortThreads);
			ULS.SendTraceTag(1634323u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.ExecuteWithSecurityContext: Before issuing a new request to server {0} [id: {1}]. ServerRequestCount: {2}, AllServersRequestCount: {3}, workerThreads: {4}, completionPortThreads: {5}", LogServerUrl, ServerId, num2, num, workerThreads, completionPortThreads);
			commandResult = coreWebMethod(parameter);
		}
		catch (FaultException<DatabaseProviderMessage> ex)
		{
			ServerHealthInformation healthInformation = ex.Detail.HealthInformation;
			if (healthInformation != null)
			{
				ULS.SendTraceTag(4985620u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ExecuteWithSecurityContext: DB Provider Fault exception contains a health score of {0} for server {1} [id: {2}]", healthInformation.HealthScore, LogServerUrl, ServerId);
				ServerInfo.UpdateHealthScore(healthInformation);
			}
			else
			{
				ULS.SendTraceTag(4985621u, UlsInformation.Wfe, ULSTraceLevel.Unexpected, "ServerSession.ExecuteWithSecurityContext: DB Provider Fault exception does not contain server health info for server {0} [id: {1}]", LogServerUrl, ServerId);
				ServerInfo.UpdateHealthScore(null);
			}
			throw;
		}
		catch (FaultException<AccessServerMessage> ex2)
		{
			ServerHealthInformation healthInformation2 = ex2.Detail.HealthInformation;
			if (healthInformation2 != null)
			{
				ULS.SendTraceTag(4985622u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ExecuteWithSecurityContext: Access Server Fault exception contains a health score of {0} for server {1} [id: {2}]", healthInformation2.HealthScore, LogServerUrl, ServerId);
				ServerInfo.UpdateHealthScore(healthInformation2);
			}
			else
			{
				ULS.SendTraceTag(4985623u, UlsInformation.Wfe, ULSTraceLevel.Unexpected, "ServerSession.ExecuteWithSecurityContext: Access Server Fault exception does not contain server health info for server {0} [id: {1}]", LogServerUrl, ServerId);
				ServerInfo.UpdateHealthScore(null);
			}
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1634324u, UlsInformation.Wfe, ULSTraceLevel.High, "ServerSession.ExecuteWithSecurityContext: Request to server {0} [id: {1}] returned {2}: {3}", LogServerUrl, ServerId, ex3.GetType(), ex3);
			ServerInfo.UpdateHealthScore(null);
			throw;
		}
		finally
		{
			int num = Interlocked.Decrement(ref s_totalActiveRequestsCount);
			int num2 = ServerInfo.InterlockedDecrementActiveRequestsCount();
			ThreadPool.GetAvailableThreads(out workerThreads, out completionPortThreads);
			ULS.SendTraceTag(5890057u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.ExecuteWithSecurityContext: After issuing the request to server {0} [id: {1}]. ServerRequestCount: {2}, AllServersRequestCount: {3}, workerThreads: {4}, completionPortThreads: {5}", LogServerUrl, ServerId, num2, num, workerThreads, completionPortThreads);
		}
		ULS.SendTraceTag(1634325u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.ExecuteWithSecurityContext: received a health score of {0} for server {1} [id: {2}]", commandResult.HealthInformation.HealthScore, LogServerUrl, ServerId);
		ServerInfo.UpdateHealthScore(commandResult.HealthInformation);
		return commandResult;
	}

	private void ClearEcsSessionId()
	{
		m_ecsSessionId = null;
		m_sessionId = null;
	}

	private CommandResult ExecuteWebMethodCore(WebMethodType webMethodType, WebMethodBehaviorAttribute webMethodBehavior, CommandParameter parameter, CoreWebMethod coreWebMethod, int retryCount)
	{
		string text = string.Empty;
		string text2 = webMethodType.ToString();
		using (new AutoCounter(PerfCounter.PerfCounterId.EsProxyAverageRequestTime, PerfCounter.PerfCounterId.EsProxyAverageRequestTimeBase, PerfCounter.PerfCounterId.EsProxyRequestsPerSecond, PerfCounter.PerfCounterId.EsProxyActiveRequests))
		{
			try
			{
				if (!LoadBalancer.EcsSettingsAvailable)
				{
					ULS.SendTraceTag(1634326u, UlsInformation.Wfe, ULSTraceLevel.Monitorable, "ServerSession.ExecuteWebMethodCore: Failed to acces excel server settings for server: {0}.", LogServerUrl);
					throw new ServerSessionException(AccessServerMessageId.InternalError);
				}
				PreProcessCommandParam(webMethodBehavior, parameter);
				text = parameter.WorkbookId;
				if (Unreachable)
				{
					ULS.SendTraceTag(1634327u, UlsInformation.Wfe, ULSTraceLevel.Monitorable, "ServerSession.ExecuteWebMethodCore: Failing request of type {0} for session {1} since server {2} is unreachable.", text2, text, LogServerUrl);
					BaseServerSessionException innerException = ((!HasEcsSessionId || EcsSessionId.EditMode || webMethodBehavior.ForcesOpenSession || webMethodBehavior.AllowRetryFailover) ? LoadBalancer.NewRetryErrorException() : new ServerSessionException(AccessServerMessageId.ServerUnreachable));
					throw new RetryException(innerException);
				}
				if (RequireEncryptedUserConnection == EncryptedConnectionMode.Connection && !HttpContext.Current.Request.IsSecureConnection)
				{
					ULSEvent.eventAccSrvEncryptionTooLowWfe_s.Send(text);
					throw new ServerSessionException(AccessServerMessageId.InternalError);
				}
				CommandResult commandResult = null;
				using (OpeningConnectionDisposableToken())
				{
					ULS.SendTraceTag(1634329u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ExecuteWebMethodCore: RetryCount={0}, Session={1}, StateId={2}. Sending {3} to {4}.", retryCount, text, parameter.StateId, text2, ServerInfo);
					commandResult = ExecuteWithSecurityContext(coreWebMethod, parameter);
					ULS.SendTraceTag(1634330u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ExecuteWebMethodCore: RetryCount={0}, Session={1}, New StateId={2}. Successfully received {3} from {4}.", retryCount, text, (commandResult == null) ? "null result" : commandResult.StateId.ToString(CultureInfo.InvariantCulture), text2, ServerInfo);
				}
				if (ULS.ShouldTrace(UlsInformation.Wfe, ULSTraceLevel.Verbose))
				{
					LogCommandResult(commandResult, text2);
				}
				return commandResult;
			}
			catch (Exception ex)
			{
				throw ProcessWebMethodCoreExceptions(ex, retryCount, text, text2, ServerInfo, UserName);
			}
		}
	}

	internal static Exception ProcessWebMethodCoreExceptions(Exception ex, int retryCount, string ecsSessionId, string webMethodTypeName, ServerInfo serverInfo, string userName)
	{
		if (ex is OutOfMemoryException)
		{
			try
			{
				ULS.SendTraceTag(1634331u, UlsInformation.Wfe, ULSTraceLevel.Monitorable, "ServerSession.ExecuteWebMethodCore: RetryCount: {0}, Session={1}. {2} failed on {3}. OutOfMemoryException: {4}", retryCount, ecsSessionId, webMethodTypeName, serverInfo, ex);
			}
			catch (OutOfMemoryException)
			{
			}
			return LoadBalancer.NewRetryErrorException();
		}
		if (ex is CommunicationException)
		{
			CommunicationException ex3 = ex as CommunicationException;
			ULS.SendTraceTag(5571726u, UlsInformation.Wfe, ULSTraceLevel.Monitorable, "ServerSession.ExecuteWebMethodCore: RetryCount: {0}, Session={1}. {2} failed on {3}. CommunicationException: {4}", retryCount, ecsSessionId, webMethodTypeName, serverInfo, ex3);
			return ProcessCommunicationException(ex3, ecsSessionId, webMethodTypeName, serverInfo, userName);
		}
		if (ex is ServerSessionException || ex is RetryException || ex is UnauthorizedAccessException)
		{
			ULS.SendTraceTag(5571727u, UlsInformation.Wfe, ULSTraceLevel.Monitorable, "ServerSession.ExecuteWebMethodCore: RetryCount: {0}, Session={1}. {2} failed on {3}. {4}: {5}", retryCount, ecsSessionId, webMethodTypeName, serverInfo, ex.GetType(), ex);
			return ex;
		}
		if (ex is TimeoutException || ex is ThreadAbortException)
		{
			ULS.SendTraceTag(5571728u, UlsInformation.Wfe, ULSTraceLevel.Monitorable, "ServerSession.ExecuteWebMethodCore: RetryCount: {0}, Session={1}. {2} failed on {3}. {4}: {5}", retryCount, ecsSessionId, webMethodTypeName, serverInfo, ex.GetType(), ex);
		}
		else
		{
			ULS.SendExceptionTag(1634332u, UlsInformation.Wfe, ex, "ServerSession.ExecuteWebMethodCore: RetryCount: {0}, Session={1}. {2} failed on {3}. Unexpected {4}: {5}", retryCount, ecsSessionId, webMethodTypeName, serverInfo, ex.GetType(), ex);
		}
		ULSEvent.eventAccSrvWfeInternalErrorWithException_sss.Send(serverInfo.LogServerUrl, ex.Message, ecsSessionId);
		return LoadBalancer.NewRetryErrorException(ex);
	}

	internal static Exception ProcessCommunicationException(CommunicationException commEx, string ecsSessionId, string webMethodTypeName, ServerInfo serverInfo, string userName)
	{
		ULS.SendTraceTag(3010583u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ProcessCommunicationException : Processing exception - {{{0}}}.", commEx);
		Exception ex2;
		if (commEx is FaultException<DatabaseProviderMessage> ex)
		{
			ex2 = new DatabaseProviderException(ex.Detail.Message, ex.Detail.Error, ex.Detail.OriginalStackTrace);
		}
		else if (commEx is FaultException<AccessServerMessage> { Detail: var detail } ex3)
		{
			switch (detail.Id)
			{
			case AccessServerMessageId.RetryError:
				ex2 = new RetryException(AccessServerSessionException.MakeAdsException(detail));
				break;
			case AccessServerMessageId.GetRecordsPermissionsFailure:
			case AccessServerMessageId.WriteRecordsPermissionsFailure:
				ex2 = new AccessServerSessionException(detail, new UnauthorizedAccessException(ex3.Message, ex3));
				break;
			default:
				ex2 = AccessServerSessionException.MakeAdsException(detail);
				break;
			}
		}
		else if (commEx is FaultException innerException)
		{
			ServerSessionException serverSessionException = new ServerSessionException(AccessServerMessageId.InternalError, innerException);
			ex2 = ProcessServerSessionException(serverSessionException, ecsSessionId, webMethodTypeName, userName, serverInfo.LogServerUrl);
		}
		else if (commEx.InnerException is WebException webEx)
		{
			ex2 = ProcessWebException(webEx, ecsSessionId, webMethodTypeName, userName, serverInfo.LogServerUrl);
		}
		else
		{
			ServerSessionException serverSessionException2 = new ServerSessionException(AccessServerMessageId.InternalError, commEx);
			ex2 = ProcessServerSessionException(serverSessionException2, ecsSessionId, webMethodTypeName, userName, serverInfo.LogServerUrl);
		}
		ULS.SendTraceTag(3010584u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ProcessCommunicationException: Returning exception - {{{0}}}.", ex2);
		return ex2;
	}

	private static RetryException ProcessWebException(WebException webEx, string ecsSessionId, string webMethodTypeName, string logUserName, string logServerUrl)
	{
		HttpWebResponse httpWebResponse = (HttpWebResponse)webEx.Response;
		HttpStatusCode httpStatusCode = httpWebResponse?.StatusCode ?? ((HttpStatusCode)0);
		WebExceptionStatus status = webEx.Status;
		if (status == WebExceptionStatus.CacheEntryNotFound || status == WebExceptionStatus.ConnectFailure || status == WebExceptionStatus.NameResolutionFailure || (status == WebExceptionStatus.ProtocolError && httpStatusCode == HttpStatusCode.ServiceUnavailable) || status == WebExceptionStatus.ProxyNameResolutionFailure || status == WebExceptionStatus.Timeout)
		{
			ULSEvent.eventAccSrvWfeUnableToReachAds_ssss.Send(logServerUrl, webEx.Message, ecsSessionId, logUserName);
		}
		else
		{
			ULSEvent.eventAccSrvWfeWebException_ssss.Send(logServerUrl, webEx.Message, ecsSessionId, logUserName);
		}
		ULS.SendTraceTag(1634336u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ProcessWebException: A Web exception during ExecuteWebMethod has occurred for server: {0}, method: {1}, ex: {2}, response: '{3}', status {4}, user name: {5}.", logServerUrl, webMethodTypeName, webEx, (httpWebResponse != null) ? httpWebResponse.ToString() : "", webEx.Status.ToString(), logUserName);
		BaseServerSessionException innerException = LoadBalancer.NewRetryErrorException(webEx);
		return new RetryException(innerException);
	}

	private static Exception ProcessServerSessionException(ServerSessionException serverSessionException, string ecsSessionId, string webMethodTypeName, string logUserName, string logServerUrl)
	{
		ULS.SendTraceTag(1634318u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ProcessServerSessionException: An exception during ExecuteWebMethod has occurred for server: {0}, method: {1}, ex: {2}.", logServerUrl, webMethodTypeName, serverSessionException);
		ULSEvent.eventAccSrvWfeSoapException_ssss.Send(logServerUrl, serverSessionException.Message, ecsSessionId, logUserName);
		return new RetryException(serverSessionException);
	}

	private void PreProcessCommandParam(WebMethodBehaviorAttribute webMethodBehavior, CommandParameter commandParameter)
	{
		string workbookId = null;
		if (webMethodBehavior.RequiresInMemorySessionSite)
		{
			if (!webMethodBehavior.ForcesOpenSession && !HasEcsSessionId)
			{
				throw new ServerSessionException(AccessServerMessageId.InternalError);
			}
			if (HasEcsSessionId)
			{
				workbookId = EcsSessionId.ToString();
			}
		}
		if (ServerHost.HasRequestSiteId)
		{
			commandParameter.RequestSiteId = ServerHost.RequestSiteId;
		}
		commandParameter.RequestContext = ((ContextScope.Current != null) ? ContextScope.Current.RequestContext : null);
		commandParameter.AppPrincipalIdentifier = ServerHost.AppPrincipalIdentifier;
		commandParameter.WorkbookId = workbookId;
		commandParameter.UserFriendlyDisplayName = ApplicationHost.SessionHost.UserFriendlyDisplayName;
		if (HttpContext.Current != null)
		{
			commandParameter.Zone = ApplicationHost.SessionHost.GetRequestZone(HttpContext.Current);
		}
	}

	private void LogApplicationInfo()
	{
		try
		{
			if (ContextScope.Current != null && ContextScope.Current.Application != null)
			{
				string databaseName = ContextScope.Current.Application.DatabaseName;
				string text = ContextScope.Current.Application.Url.ToString();
				string appPrincipalIdentifier = ServerHost.AppPrincipalIdentifier;
				string text2 = ContextScope.Current.Application.ID.ToString();
				ULS.SendTraceTag(2406426u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Application Information: Database Name: {0} Url: {1} AppID: {2} AppPrincipalIdentifier {3}", databaseName, text, text2, appPrincipalIdentifier);
			}
		}
		catch (InvalidOperationException)
		{
		}
		catch (ConfigurationException)
		{
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(2406427u, ULSCat.msoulscat_ACCSRV_Unknown, ULSTraceLevel.Medium, "Failed to retrieve Database Name for MonitoredScope: Caught an exception: {0}", ex3);
			throw;
		}
	}
}
