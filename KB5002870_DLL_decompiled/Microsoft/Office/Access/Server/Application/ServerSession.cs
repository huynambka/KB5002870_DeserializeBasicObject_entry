using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Principal;
using System.ServiceModel;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using Microsoft.Office.Access.Server.Host;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Application;

internal abstract class ServerSession
{
	internal delegate CommandResult CoreWebMethod(CommandParameter parameterDelegate);

	private enum EncodedSessionIndexes
	{
		ServerId,
		EcsSessionId,
		Count
	}

	internal sealed class CannotAcquireHealthCheckPriviligesException : Exception
	{
		internal CannotAcquireHealthCheckPriviligesException()
		{
		}
	}

	internal class RetryException : Exception
	{
		internal RetryException(BaseServerSessionException innerException)
			: base("RetryException", innerException)
		{
		}
	}

	private sealed class WrongEcsRetryException : RetryException
	{
		private string m_serverId;

		internal string ServerId => m_serverId;

		internal WrongEcsRetryException(string serverId, BaseServerSessionException innerException)
			: base(innerException)
		{
			m_serverId = serverId;
		}
	}

	private const string ExcelServiceDebugUriSuffix = "Debug";

	private const string ExcelServiceExtUriSuffix = "Ext";

	private static int s_totalActiveRequestsCount;

	private ServerInfo m_serverInfo;

	private SessionId m_ecsSessionId;

	private string m_sessionId;

	private string m_previousServerId;

	private bool m_failover;

	private bool m_editMode;

	internal static UlsEvents StaticProxyEvents => LoadBalancer.StaticProxyEvents;

	internal static string StaticUserName => AccessServicesHost.Host.CurrentUserName;

	internal string ServerId => ServerInfo.ServerId;

	internal SessionId EcsSessionId
	{
		get
		{
			return m_ecsSessionId;
		}
		set
		{
			m_ecsSessionId = value;
		}
	}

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

	internal abstract IExcelServerHost ServerHost { get; }

	internal abstract string UserName { get; }

	internal abstract LoadBalancer LoadBalancer { get; }

	internal AccessModel AccessModel => LoadBalancer.AccessModel;

	internal abstract EncryptedConnectionMode RequireEncryptedUserConnection { get; }

	protected internal abstract UlsEvents ProxyEvents { get; }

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

	private string PreviousServerId => m_previousServerId;

	private bool Failover => m_failover;

	private bool Unreachable => ServerInfo.Unreachable;

	private bool ServerIsShuttingDown => ServerInfo.IsShuttingDown;

	private Uri ServerUrl => ServerInfo.ServerUrl;

	protected string LogServerUrl => ServerInfo.LogServerUrl;

	private float HealthScore => ServerInfo.HealthScore;

	private bool HasEcsSessionId => m_ecsSessionId != null;

	protected ServerSession(ServerInfo serverInfo, SessionId ecsSessionId, bool failover, string previousServerId)
	{
		ServerInfo = serverInfo;
		m_ecsSessionId = ecsSessionId;
		m_previousServerId = previousServerId;
		m_failover = failover;
	}

	internal static ServerSession GetServerBySessionId(string sessionId, LoadBalancer loadBalancer)
	{
		DecodeSessionId(sessionId, out var serverId, out var ecsSessionId);
		ServerSession serverSession;
		if (!loadBalancer.TryGetServerByServerId(serverId, ecsSessionId.ToString(), out var serverInfo))
		{
			if (!ecsSessionId.EditMode)
			{
				throw new ServerSessionException(AccessServerMessageId.InternalError);
			}
			serverInfo = loadBalancer.GetFailoverServer(serverId);
			serverSession = loadBalancer.CreateNewSession(serverInfo, ecsSessionId, failover: true, serverId);
		}
		else
		{
			serverSession = loadBalancer.CreateNewSession(serverInfo, ecsSessionId);
		}
		serverSession.EditMode = ecsSessionId.EditMode;
		return serverSession;
	}

	internal static void DecodeSessionId(string sessionId, out string serverId, out SessionId ecsSessionId)
	{
		serverId = null;
		ecsSessionId = null;
		if (HelperMethods.TryDecodeLengthEncodedString(sessionId, 2, out var decodedElements) && SessionId.TryParse(decodedElements[1], out ecsSessionId))
		{
			serverId = decodedElements[0];
			return;
		}
		ULS.SendMappedEventTag(5273283u, StaticProxyEvents.WfeInvalidSessionsId, StaticUserName);
		throw new InvalidSessionIdException("Invalid composite session id");
	}

	internal static ExcelServerRegionalSettings GetRegionalSettingsFromSessionId(string encodedSessionId)
	{
		try
		{
			DecodeSessionId(encodedSessionId, out var _, out var ecsSessionId);
			return ecsSessionId.RegionalSettings;
		}
		catch (InvalidSessionIdException ex)
		{
			ULS.SendTraceTag(5273284u, UlsInformation.Management, ULSTraceLevel.High, "ServerSession.GetRegionalSettingsFromSessionId: Failed to get regional settings. The session ID was invalid: {0}", ex);
			throw;
		}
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
			ULS.SendTraceTag(5273285u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.SafeCloseChannel: Failed to close client channel. Exception was: {0}", ex);
			channel.Abort();
		}
	}

	internal bool RevertToSelf(bool requestAsProcessAccount)
	{
		if (AccessModel == AccessModel.Claims)
		{
			return false;
		}
		if (!requestAsProcessAccount)
		{
			return AccessModel == AccessModel.TrustedSubsystem;
		}
		return true;
	}

	internal CommandResult ExecuteWebMethod(WebMethodType webMethodType, CommandParameter parameter, CoreWebMethod coreWebMethod)
	{
		return ExecuteWebMethod(webMethodType, WebMethodBehaviorAttribute.GetWebMethodBehavior(webMethodType), parameter, coreWebMethod);
	}

	internal CommandResult ExecuteWebMethod(WebMethodType webMethodType, WebMethodBehaviorAttribute webMethodBehavior, CommandParameter parameter, CoreWebMethod coreWebMethod)
	{
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope(AccessServicesSubsystem.Proxy, webMethodType);
		ULS.CorrelationAdd("Name", "ProxyMethod: " + webMethodType);
		if (m_ecsSessionId != null)
		{
			string value = EcsSessionId.ToString();
			if (!string.IsNullOrEmpty(value))
			{
				ULS.CorrelationAdd("Session", value);
			}
		}
		bool hitWrongEcsRedirect = false;
		WrongEcsVersionException lastWrongVersionEx = null;
		ULS.CorrelationAdd("User", WindowsIdentity.GetCurrent().Name);
		int retryCount = 0;
		while (CanRetryRequest(retryCount))
		{
			try
			{
				try
				{
					ULS.SendTraceTag(5273286u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.ExecuteWebMethod: Sending request to server {0} [Version = {1}; State flags = {{{2}}}]", LogServerUrl, ServerInfo.ServerVersion, ServerInfo.ServerStateFlags);
					CommandResult commandResult = ExecuteWebMethodCore(webMethodType, webMethodBehavior, parameter, coreWebMethod);
					commandResult.StartValidatingOnAccess();
					ULS.CorrelationAdd("Result", "Success");
					return commandResult;
				}
				catch (Exception ex)
				{
					requestMonitoredScope.SetErrorDetails(ex);
					ULS.CorrelationAdd("Result", ex.ToString());
					throw;
				}
			}
			catch (RetryException re)
			{
				HandleRetryException(webMethodType, webMethodBehavior, parameter, ref hitWrongEcsRedirect, ref lastWrongVersionEx, ref retryCount, re);
			}
		}
		throw new ServerSessionException(AccessServerMessageId.InternalError);
	}

	private void HandleRetryException(WebMethodType webMethodType, WebMethodBehaviorAttribute webMethodBehavior, CommandParameter parameter, ref bool hitWrongEcsRedirect, ref WrongEcsVersionException lastWrongVersionEx, ref int retryCount, RetryException re)
	{
		parameter.RequestId = string.Empty;
		string workbookId = parameter.WorkbookId;
		ULS.SendTraceTag(5273288u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.HandleRetryException: Caught a retry exception from server {0} [id: {1}]. EcsSessionId: {2} RetryCount: {{{3}}}, WebMethodName: {4}", LogServerUrl, ServerId, workbookId, retryCount, webMethodType.ToString());
		WrongEcsVersionException ex = re as WrongEcsVersionException;
		if (ex == null)
		{
			retryCount++;
			if (!CanRetryRequest(retryCount))
			{
				ULS.SendTraceTag(5273290u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.HandleRetryException: Exhausted retries for server {0} [id: {1}]. SessionId: {2}, WebMethodName: {3}", LogServerUrl, ServerId, workbookId, webMethodType.ToString());
				throw re.InnerException;
			}
		}
		else
		{
			lastWrongVersionEx = ex;
		}
		bool flag = ServerHost.IsFeatureEnabled(ExcelServerFeature.DataCenterUpgrade);
		if (webMethodBehavior.ForcesOpenSession || EditMode)
		{
			string serverId = ServerId;
			ServerInfo serverInfo = null;
			if (re is WrongEcsRetryException ex2)
			{
				serverId = ex2.ServerId;
				if (!AllowECSRedirect(parameter, webMethodBehavior))
				{
					throw new ServerSessionException(AccessServerMessageId.InternalError);
				}
				if (!string.IsNullOrEmpty(ex2.ServerId))
				{
					if (!LoadBalancer.TryGetServerByServerId(ex2.ServerId, workbookId, out serverInfo))
					{
						ULS.SendTraceTag(5273292u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.HandleRetryException: Failed to failover on a received WrongEcs alert from server {0} [id: {1}] for EcsSession id {2} since the failover server {3} doesn't exist in the list of available servers", LogServerUrl, ServerId, workbookId, ex2.ServerId);
					}
					else
					{
						hitWrongEcsRedirect = true;
						SetFailoverState(state: false, null);
					}
				}
			}
			else
			{
				if (!Unreachable && (!flag || ((lastWrongVersionEx == null || hitWrongEcsRedirect) && !ServerIsShuttingDown)))
				{
					if (flag && lastWrongVersionEx != null && hitWrongEcsRedirect)
					{
						ULS.SendTraceTag(5273294u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.HandleRetryException: The server encountered a WrongEcsVersionException after a 'WrongEcs' error.");
						throw HandleWrongEcsVersionException(lastWrongVersionEx, webMethodBehavior);
					}
					throw re.InnerException;
				}
				if (webMethodBehavior.ForcesOpenSession)
				{
					ClearEcsSessionId();
				}
				else
				{
					if (!AllowECSRedirect(parameter, webMethodBehavior))
					{
						throw new ServerSessionException(AccessServerMessageId.InternalError);
					}
					serverId = ServerId;
				}
			}
			if (serverInfo == null)
			{
				serverInfo = RetryGetFailoverServer(serverId, lastWrongVersionEx, webMethodBehavior);
				if (flag && ex != null)
				{
					serverId = serverInfo.ServerId;
				}
				SetFailoverState(EditMode, serverId);
			}
			ServerInfo = serverInfo;
			ULS.SendTraceTag(5273296u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.HandleRetryException: About to retry on server {0} [id: {1}]. SessionId: {2}, RetryCount: {{{3}}}, WebMethodName: {4}", LogServerUrl, ServerId, workbookId, retryCount, webMethodType.ToString());
			return;
		}
		if (flag && (lastWrongVersionEx != null || ServerIsShuttingDown))
		{
			if (lastWrongVersionEx != null)
			{
				ULS.SendTraceTag(5273297u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.HandleRetryException: Unable to fulfill view session request for established session due to WrongEcsVersionException (Server version = {0}). Failing session.", lastWrongVersionEx.EcsVersion);
			}
			else
			{
				ULS.SendTraceTag(5273298u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.HandleRetryException: Unable to fulfill view session request for established session due to server shutting down. Failing session.");
			}
			throw NewFailSessionException();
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

	protected virtual Exception ProcessFaultException(FaultException faultEx, string ecsSessionId, string webMethodTypeName, string logUserName)
	{
		ServerSessionException serverSessionException = ((!(faultEx is FaultException<AccessServerMessage> { Detail: not null } ex)) ? new ServerSessionException(AccessServerMessageId.InternalError, faultEx) : ServerSessionException.MakeEcsException(ex.Detail));
		return ProcessServerSessionException(serverSessionException, ecsSessionId, webMethodTypeName, logUserName);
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
		if (!HelperMethods.IsProtocolClientId(parameter.ProtocolClientId, "ms-ewa"))
		{
			return webMethodBehavior.ForcesOpenSession;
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
			ULS.SendTraceTag(5273309u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ServerSession.LogCommandResult: Method {0} returned with this CommandResult: {1}", webMethod, text);
		}
		catch (Exception ex)
		{
			if (ex.InnerException is StringLimitExceededException)
			{
				ULS.SendTraceTag(5273310u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.LogCommandResult: The size of CommandResult is too large. Not logging it.");
				return;
			}
			ULS.SendTraceTag(5273311u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.LogCommandResult: There was an exception trying to log the command result. Error was: {0}", ex);
		}
	}

	private Exception ProcessServerSessionException(ServerSessionException serverSessionException, string ecsSessionId, string webMethodTypeName, string logUserName)
	{
		ULS.SendTraceTag(5273312u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ProcessServerSessionException: An exception during ExecuteWebMethod has occurred for server: {0}, method: {1}, ex: {2}.", LogServerUrl, webMethodTypeName, serverSessionException);
		if (serverSessionException.IsEcsException)
		{
			ULS.SendTraceTag(5273313u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.ProcessServerSessionException: received a health score of {0} for server {1} [id: {2}]", serverSessionException.AccessServerMessage.HealthInformation.HealthScore, LogServerUrl, ServerId);
			ServerInfo.UpdateHealthScore(serverSessionException.AccessServerMessage.HealthInformation);
			if (serverSessionException.AccessServerMessage.Id == AccessServerMessageId.RetryError)
			{
				ULS.SendTraceTag(5273314u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ProcessServerSessionException: received a RetryError alert from server id {0} for session id {1}", ServerId, ecsSessionId);
				return new RetryException(serverSessionException);
			}
			return serverSessionException;
		}
		ULS.SendTraceTag(5273344u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ProcessServerSessionException: An exception thrown during ExecuteWebMethod failed to convert to ECSException for server: {0}, method: {1}, ex: {2}.", LogServerUrl, webMethodTypeName, serverSessionException);
		ULS.SendMappedEventTag(5273345u, StaticProxyEvents.WfeSoapException, LogServerUrl, serverSessionException.Message, ecsSessionId, logUserName);
		return new RetryException(serverSessionException);
	}

	protected CommandResult ExecuteWithSecurityContext(CoreWebMethod coreWebMethod, CommandParameter parameter)
	{
		return ExecuteWithSecurityContext(forceRevert: false, coreWebMethod, parameter);
	}

	private CommandResult ExecuteWithSecurityContext(bool forceRevert, CoreWebMethod coreWebMethod, CommandParameter parameter)
	{
		CommandResult result = null;
		bool flag = RevertToSelf(forceRevert);
		CodeToRunElevated codeToRunElevated = delegate
		{
			ServerInfo.StampLastSentRequest();
			int workerThreads;
			int completionPortThreads;
			try
			{
				int num = Interlocked.Increment(ref s_totalActiveRequestsCount);
				int num2 = ServerInfo.InterlockedIncrementActiveRequestsCount();
				ThreadPool.GetAvailableThreads(out workerThreads, out completionPortThreads);
				ULS.SendTraceTag(5273346u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.ExecuteWithSecurityContext: Before issuing a new request to server {0} [id: {1}]. ServerRequestCount: {2}, AllServersRequestCount: {3}, workerThreads: {4}, completionPortThreads: {5}", LogServerUrl, ServerId, num2, num, workerThreads, completionPortThreads);
				result = coreWebMethod(parameter);
			}
			catch (FaultException<EcsVersion> ex)
			{
				ServerInfo.UpdateHealthScore(null);
				ServerInfo.StampLastReceivedResponse();
				string version = ex.Detail.Version;
				UpdateServerVersion(version);
				throw new WrongEcsVersionException(version, LoadBalancer.NewRetryErrorException());
			}
			catch (FaultException<AccessServerMessage> ex2)
			{
				ServerHealthInformation healthInformation = ex2.Detail.HealthInformation;
				if (healthInformation != null)
				{
					ULS.SendTraceTag(5273347u, UlsInformation.Wfe, ULSTraceLevel.Monitorable, "ServerSession.ExecuteWithSecurityContext: Access Server Fault exception contains a health score of {0} for server {1} [id: {2}]", healthInformation.HealthScore, LogServerUrl, ServerId);
					ServerInfo.UpdateHealthScore(healthInformation);
				}
				else
				{
					ULS.SendTraceTag(5273348u, UlsInformation.Wfe, ULSTraceLevel.Unexpected, "ServerSession.ExecuteWithSecurityContext: Access Server Fault exception does not contain server health info for server {0} [id: {1}]", LogServerUrl, ServerId);
					ServerInfo.UpdateHealthScore(null);
				}
				throw;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(5273349u, UlsInformation.Wfe, ULSTraceLevel.High, "ServerSession.ExecuteWithSecurityContext: Request to server {0} [id: {1}] returned {2}: {3}", LogServerUrl, ServerId, ex3.GetType(), ex3);
				ServerInfo.UpdateHealthScore(null);
				throw;
			}
			finally
			{
				int num = Interlocked.Decrement(ref s_totalActiveRequestsCount);
				int num2 = ServerInfo.InterlockedDecrementActiveRequestsCount();
				ThreadPool.GetAvailableThreads(out workerThreads, out completionPortThreads);
				ULS.SendTraceTag(5890056u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.ExecuteWithSecurityContext: After issuing the request to server {0} [id: {1}]. ServerRequestCount: {2}, AllServersRequestCount: {3}, workerThreads: {4}, completionPortThreads: {5}", LogServerUrl, ServerId, num2, num, workerThreads, completionPortThreads);
			}
			ULS.SendTraceTag(5273350u, UlsInformation.Wfe, ULSTraceLevel.Verbose, "ServerSession.ExecuteWithSecurityContext: Received a health score of {0} for server {1} [id: {2}]", result.HealthInformation.HealthScore, LogServerUrl, ServerId);
			ServerInfo.UpdateHealthScore(result.HealthInformation);
			if (ServerHost.IsFeatureEnabled(ExcelServerFeature.DataCenterUpgrade))
			{
				UpdateServerVersion(ServerHost.BuildVersion);
			}
		};
		if (flag)
		{
			ServerHost.RunWithElevatedPrivileges(codeToRunElevated);
		}
		else
		{
			codeToRunElevated();
		}
		return result;
	}

	private void ClearEcsSessionId()
	{
		m_ecsSessionId = null;
		m_sessionId = null;
	}

	private void UpdateServerVersion(string version)
	{
		string serverVersion = ServerInfo.UpdateServerVersion(version);
		if (ServerInfo.IsServerVersionOkOrUnknown(serverVersion) && !ServerInfo.IsServerVersionOkOrUnknown(version))
		{
			LoadBalancer.RemoveServerFromHealthBasedCandidatesList(ServerInfo);
		}
	}

	private CommandResult ExecuteWebMethodCore(WebMethodType webMethodType, WebMethodBehaviorAttribute webMethodBehavior, CommandParameter parameter, CoreWebMethod coreWebMethod)
	{
		string text = string.Empty;
		string text2 = webMethodType.ToString();
		using (new AutoCounter(PerfCounter.PerfCounterId.EsProxyAverageRequestTime, PerfCounter.PerfCounterId.EsProxyAverageRequestTimeBase, PerfCounter.PerfCounterId.EsProxyRequestsPerSecond, PerfCounter.PerfCounterId.EsProxyActiveRequests))
		{
			try
			{
				if (!LoadBalancer.EcsSettingsAvailable)
				{
					ULS.SendTraceTag(5273351u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ExecuteWebMethodCore: Failed to acces excel server settings during ExecuteWebMethodCore for server: {0}.", LogServerUrl);
					throw new ServerSessionException(AccessServerMessageId.InternalError);
				}
				CommandResult commandResult = null;
				PreProcessCommandParam(webMethodBehavior, parameter);
				text = parameter.WorkbookId;
				string serverVersion = ServerInfo.ServerVersion;
				if (ServerHost.IsFeatureEnabled(ExcelServerFeature.DataCenterUpgrade) && !ServerInfo.IsServerVersionOkOrUnknown(serverVersion))
				{
					throw new WrongEcsVersionException(serverVersion, LoadBalancer.NewRetryErrorException());
				}
				if (Unreachable)
				{
					ULS.SendTraceTag(5273352u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ExecuteWebMethodCore: Failing request of type {0} for the session {1} since the server {2} is on probation.", text2, text, LogServerUrl);
					BaseServerSessionException innerException = ((!HasEcsSessionId || EcsSessionId.EditMode || webMethodBehavior.ForcesOpenSession) ? LoadBalancer.NewRetryErrorException() : new ServerSessionException(AccessServerMessageId.InternalError));
					throw new RetryException(innerException);
				}
				if (RequireEncryptedUserConnection == EncryptedConnectionMode.Connection && !HttpContext.Current.Request.IsSecureConnection)
				{
					ULSEvent.eventAccSrv14EncryptionTooLowWfe_s.Send(text);
					throw new ServerSessionException(AccessServerMessageId.InternalError);
				}
				using (OpeningConnectionDisposableToken())
				{
					ULS.SendTraceTag(5273354u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ExecuteWebMethodCore: sending request of type {0}, to server={1}, session={2}, state id={3}, health score={4}", text2, LogServerUrl, text, parameter.StateId, HealthScore);
					commandResult = ExecuteWithSecurityContext(coreWebMethod, parameter);
					ULS.SendTraceTag(5273355u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ExecuteWebMethodCore: request of type {0} succeeded, from server={1}, session={2}, new state id={3}, health score={4}", text2, LogServerUrl, text, (commandResult == null) ? "null result" : commandResult.StateId.ToString(CultureInfo.InvariantCulture), HealthScore);
				}
				LogCommandResult(commandResult, text2);
				return commandResult;
			}
			catch (CommunicationException commEx)
			{
				throw ProcessCommunicationException(commEx, text, text2, UserName);
			}
			catch (ServerSessionException)
			{
				throw;
			}
			catch (RetryException)
			{
				throw;
			}
			catch (OutOfMemoryException ex3)
			{
				try
				{
					ULS.SendTraceTag(5273356u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ExecuteWebMethodCore: OutOfMemoryException exception caught during ExecuteWebMethodCore of type {0} has occurred for server: {1}, ex: {2}.", text2, LogServerUrl, ex3);
				}
				catch (OutOfMemoryException)
				{
				}
				throw LoadBalancer.NewRetryErrorException();
			}
			catch (Exception ex5)
			{
				if (!(ex5 is TimeoutException) && !(ex5 is ThreadAbortException))
				{
					ULS.SendExceptionTag(5273357u, UlsInformation.Wfe, ex5, "An unexpected exception during ExecuteWebMethodCore of type {0} has occurred for server: {1}, method called: {2}.", text2, LogServerUrl, text2);
				}
				ULS.SendTraceTag(5273358u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ExecuteWebMethodCore: An exception of type {0} during ExecuteWebMethodCore of type {1} has occurred for server: {2}, ex: {3}.", ex5.GetType(), text2, LogServerUrl, ex5);
				ULSEvent.eventAccSrv14WfeInternalErrorWithException_sss.Send(LogServerUrl, ex5.Message, text);
				throw LoadBalancer.NewRetryErrorException(ex5);
			}
		}
	}

	private Exception ProcessCommunicationException(CommunicationException commEx, string ecsSessionId, string webMethodTypeName, string logUserName)
	{
		return ProcessCommunicationException(commEx, ecsSessionId, webMethodTypeName, logUserName, raiseEventForWebException: true);
	}

	private Exception ProcessCommunicationException(CommunicationException commEx, string ecsSessionId, string webMethodTypeName, string logUserName, bool raiseEventForWebException)
	{
		if (commEx is FaultException faultEx)
		{
			return ProcessFaultException(faultEx, ecsSessionId, webMethodTypeName, logUserName);
		}
		if (commEx.InnerException is WebException webEx)
		{
			return ProcessWebException(webEx, ecsSessionId, webMethodTypeName, logUserName, raiseEventForWebException);
		}
		return ProcessServerSessionException(new ServerSessionException(AccessServerMessageId.InternalError, commEx), ecsSessionId, webMethodTypeName, logUserName);
	}

	private RetryException ProcessWebException(WebException webEx, string ecsSessionId, string webMethodTypeName, string logUserName, bool raiseEvent)
	{
		WebExceptionStatus status = webEx.Status;
		HttpWebResponse httpWebResponse = (HttpWebResponse)webEx.Response;
		HttpStatusCode httpStatusCode = (HttpStatusCode)0;
		if (httpWebResponse != null)
		{
			httpStatusCode = httpWebResponse.StatusCode;
		}
		if (status == WebExceptionStatus.CacheEntryNotFound || status == WebExceptionStatus.ConnectFailure || status == WebExceptionStatus.NameResolutionFailure || (status == WebExceptionStatus.ProtocolError && httpStatusCode == HttpStatusCode.ServiceUnavailable) || status == WebExceptionStatus.ProxyNameResolutionFailure || status == WebExceptionStatus.Timeout)
		{
			if (raiseEvent)
			{
				ULS.SendMappedEventTag(5273359u, ProxyEvents.WfeWebUnableToReachServer, webEx.Message, LogServerUrl, ecsSessionId, logUserName);
			}
			else
			{
				ULS.SendTraceTag(5273360u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ExecuteWebMethodCore: A web exception of type {0} during ExecuteWebMethodCore of type {1} has occurred for server: {2}, ex: {3}. Web exception status : {4}.", webEx.GetType(), webMethodTypeName, LogServerUrl, webEx, status);
			}
		}
		else if (raiseEvent)
		{
			ULS.SendMappedEventTag(5273361u, ProxyEvents.WfeWebException, LogServerUrl, webEx.Message, ecsSessionId, logUserName);
		}
		else
		{
			ULS.SendTraceTag(5273362u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ExecuteWebMethodCore: A web exception of type {0} during ExecuteWebMethodCore of type {1} has occurred for server: {2}, ex: {3}. Web exception status : {4}.", webEx.GetType(), webMethodTypeName, LogServerUrl, webEx, status);
		}
		ULS.SendTraceTag(5273363u, UlsInformation.Wfe, ULSTraceLevel.Medium, "ServerSession.ProcessWebException: A Web exception during ExecuteWebMethod has occurred for server: {0}, method: {1}, ex: {2}, response: '{3}', status {4}, user name: {5}.", LogServerUrl, webMethodTypeName, webEx, (httpWebResponse != null) ? httpWebResponse.ToString() : "", webEx.Status.ToString(), StringUtilities.ToScrubUserName(logUserName));
		BaseServerSessionException innerException = LoadBalancer.NewRetryErrorException(webEx);
		return new RetryException(innerException);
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
		commandParameter.RequestSiteId = ServerHost.RequestSiteId;
		commandParameter.WorkbookId = workbookId;
		if (AccessModel == AccessModel.TrustedSubsystem)
		{
			if (HttpContext.Current == null)
			{
				ULS.SendTraceTag(5273366u, UlsInformation.Wfe, ULSTraceLevel.High, "Trusted Subsystem mode only works within the context of a SharePoint application. Change the AccessModel by running 'stsadm.exe -o Set-EcsSecurity -Ssp SharePoi1 -AccessModel Delegation'.");
				throw new ServerSessionException(AccessServerMessageId.InternalError);
			}
			string currentUserSid = ServerHost.CurrentUserSid;
			if (commandParameter.WorkOnBehalfRequest == null)
			{
				commandParameter.WorkOnBehalfRequest = new WorkOnBehalf();
			}
			commandParameter.WorkOnBehalfRequest.UserName = UserName;
			commandParameter.WorkOnBehalfRequest.UserSid = currentUserSid;
			ServerHost.GetCurrentUserToken(out commandParameter.WorkOnBehalfRequest.UserToken, out commandParameter.WorkOnBehalfRequest.UserTokenTtl);
		}
		else
		{
			if (AccessModel == AccessModel.Delegation && !ServerHost.IsWindowsAuthenticationMode)
			{
				ULSEvent.eventESWfeUnableToDelegate.Send();
				throw new ServerSessionException(AccessServerMessageId.InternalError);
			}
			commandParameter.WorkOnBehalfRequest = null;
		}
		commandParameter.UserFriendlyDisplayName = AccessServicesHost.Host.UserFriendlyDisplayName;
		commandParameter.Zone = AccessServicesHost.Host.GetRequestZone(HttpContext.Current);
	}

	private Exception NewFailSessionException()
	{
		return new ServerSessionException(AccessServerMessageId.InternalError);
	}

	private Exception HandleWrongEcsVersionException(WrongEcsVersionException wrongVersionEx, WebMethodBehaviorAttribute webMethodBehavior)
	{
		if (webMethodBehavior.ForcesOpenSession)
		{
			ULS.SendTraceTag(5273370u, UlsInformation.Wfe, ULSTraceLevel.High, "ServerSession.HandleWrongEcsVersionException: Open workbook request not from landing page could not be fulfilled due to WrongEcsVersionException. Failing with invalid session with client refresh.");
			return new ServerSessionException(AccessServerMessageId.InternalError);
		}
		ULS.SendTraceTag(5273371u, UlsInformation.Wfe, ULSTraceLevel.High, "ServerSession.HandleWrongEcsVersionException: Request for established session could not be fulfilled due to WrongEcsVersionException. Failing session with client refresh.");
		return NewFailSessionException();
	}

	private ServerInfo RetryGetFailoverServer(string previousServerId, WrongEcsVersionException wrongVersionEx, WebMethodBehaviorAttribute webMethodBehavior)
	{
		try
		{
			return LoadBalancer.GetFailoverServer(previousServerId);
		}
		catch (BaseServerSessionException)
		{
			if (!ServerHost.IsFeatureEnabled(ExcelServerFeature.DataCenterUpgrade))
			{
				throw;
			}
			if (wrongVersionEx == null)
			{
				if (ServerIsShuttingDown)
				{
					ULS.SendTraceTag(5273372u, UlsInformation.Wfe, ULSTraceLevel.High, "ServerSession.RetryGetFailoverServer: Could not get failover server and the server we're failing over from is shutting down. Forcing client refresh.");
					throw NewFailSessionException();
				}
				throw;
			}
			ULS.SendTraceTag(5273373u, UlsInformation.Wfe, ULSTraceLevel.High, "ServerSession.RetryGetFailoverServer: Could not get failover server after WrongEcsVersionException. Server version = {0}.", wrongVersionEx.EcsVersion);
			throw HandleWrongEcsVersionException(wrongVersionEx, webMethodBehavior);
		}
	}

	private void SetFailoverState(bool state, string previousServerId)
	{
		if (state)
		{
			m_previousServerId = previousServerId;
		}
		else
		{
			m_previousServerId = null;
		}
		m_failover = state;
	}
}
