using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.Notifications;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.Proxy;
using Microsoft.Office.Access.Services.UI;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Access.SharedClient;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.DataServer.WebService;

[CLSCompliant(false)]
public sealed class AccessServiceSoap : IAccessServiceSoap
{
	internal delegate CommandResult AccessDataServerOperation();

	internal delegate void WarmupMethod();

	private enum DataServerOperationType
	{
		Default,
		ApplicationDesignOperation,
		RuntimeOperation,
		DatabaseProviderOperation
	}

	[Serializable]
	internal class AdsFaultException : FaultException<AccessServerMessage>
	{
		internal AdsFaultException()
			: this(AccessServerMessageId.InternalError)
		{
		}

		internal AdsFaultException(AccessServerMessageId exceptionMessageId, params object[] args)
			: this(new AccessServerMessage(exceptionMessageId, args))
		{
		}

		internal AdsFaultException(AccessServerMessage exceptionMessage)
			: base(exceptionMessage, exceptionMessage.Description)
		{
			exceptionMessage.HealthInformation = new ServerHealthInformation
			{
				HealthScore = ExcelServerApp.Instance.HealthScore,
				StateFlags = ExcelServerApp.Instance.ServerStateFlags
			};
		}

		internal AdsFaultException(int errorNumber, AccessServerMessage exceptionMessage)
			: this(exceptionMessage)
		{
			exceptionMessage.ErrorNumber = errorNumber;
		}

		protected AdsFaultException(SerializationInfo si, StreamingContext sc)
			: base(si, sc)
		{
		}

		internal static AdsFaultException FromEcsRecoverableException(Exception source)
		{
			if (source is AccessServerMessageIdException ex)
			{
				return new AdsFaultException(ex.ExceptionMessage);
			}
			return new AdsFaultException(AccessServerMessageId.InternalError);
		}
	}

	internal class CreateViewParams
	{
		internal ViewType ViewType { get; set; }

		internal string ViewName { get; set; }

		internal string ViewSourceName { get; set; }

		internal string DefinitionForDetails { get; set; }

		internal CreateViewParams(ViewType viewType, string viewName, string viewSourceName, string definitionForDetails = null)
		{
			ViewType = viewType;
			ViewName = viewName;
			ViewSourceName = viewSourceName;
			DefinitionForDetails = definitionForDetails;
		}
	}

	private static string DataTableName => "Data";

	static AccessServiceSoap()
	{
	}

	public CommandResult GetHealthScore()
	{
		TestLayerHelper.InitializeTestSubsystem();
		WarmupMethod warmupMethod = WarmupDefaultAppDomain;
		warmupMethod.BeginInvoke(null, null);
		ULS.SendTraceTag(1685074800u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "AccessServiceSoap.GetHealthScore: Retrieving health score for Access Data Server.");
		return GetExcelHealthScore();
	}

	private static void WarmupDefaultAppDomain()
	{
		ULS.SendTraceTag(17949522u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServiceSoap.WarmupDefaultAppDomain: Start");
		try
		{
			AppDomain defaultDomain = AppDomains.DefaultDomain;
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			AssemblyName assemblyName = null;
			AssemblyName[] referencedAssemblies = executingAssembly.GetReferencedAssemblies();
			foreach (AssemblyName assemblyName2 in referencedAssemblies)
			{
				ULS.SendTraceTag(17949523u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "Current Assembly name: {0}", assemblyName2.Name);
				if (assemblyName2.Name.Equals("Microsoft.Office.Access.Services"))
				{
					assemblyName = assemblyName2;
					break;
				}
			}
			defaultDomain.CreateInstance(assemblyName.FullName, "Microsoft.Office.Access.Services.Proxy.AppDomainInitializer");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17949524u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServiceSoap.WarmupDefaultAppDomain: Failed with Exception: {0}", ex);
		}
		ULS.SendTraceTag(17949525u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServiceSoap.WarmupDefaultAppDomain: End");
	}

	internal static void AsyncWorkCallback(IAsyncResult result)
	{
	}

	private static Exception NewArgumentException(string message, string argumentName)
	{
		return new ArgumentException(message, argumentName);
	}

	private static void WaitForAsyncOperation(IAsyncResult asyncResult)
	{
		if (!asyncResult.IsCompleted)
		{
			asyncResult.AsyncWaitHandle.WaitOne(-1, exitContext: false);
		}
	}

	[PreJit]
	private static Exception PostProcessRequestException(Exception ex, WebMethodType webMethodType, WebMethodBehaviorAttribute webMethodBehavior, DataServerOperationType operationType)
	{
		if (operationType == DataServerOperationType.DatabaseProviderOperation)
		{
			ServerHealthInformation serverHealthInformation = new ServerHealthInformation();
			serverHealthInformation.HealthScore = ExcelServerApp.Instance.HealthScore;
			serverHealthInformation.StateFlags = ExcelServerApp.Instance.ServerStateFlags;
			DatabaseProviderMessage databaseProviderMessage = new DatabaseProviderMessage(ex.Message, DatabaseProviderError.UndefinedError, ex.StackTrace, serverHealthInformation);
			if (ex is DatabaseProviderException ex2)
			{
				databaseProviderMessage.Error = ex2.Error;
			}
			else if (ex is ArgumentException)
			{
				databaseProviderMessage.Error = DatabaseProviderError.InvalidArgument;
			}
			else if (ex is NotSupportedException)
			{
				databaseProviderMessage.Error = DatabaseProviderError.NotSupported;
			}
			ULS.SendTraceTag(2154698u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "AccessServiceSoap.PostProcessRequestException: Exception found, transforming to DatabaseProviderMessage. Message: {0}. Error: {1}. OriginalStackTrace: {2}. HealthScore: {3}", databaseProviderMessage.Message, databaseProviderMessage.Error, databaseProviderMessage.OriginalStackTrace, databaseProviderMessage.HealthInformation.HealthScore);
			return new FaultException<DatabaseProviderMessage>(databaseProviderMessage);
		}
		if (webMethodType == WebMethodType.OpenSession && !(ex is OutOfMemoryException))
		{
			ULSEvent.eventAccSrvCannotCreateSessionCache_sss.Send(BrandStrings.AccessServices, ApplicationHost.GetRequestUrl().ToString(), ex.Message);
		}
		AdsFaultException ex5;
		if (ex is FaultException<AccessServerMessage> ex3)
		{
			AccessServerMessageIdException ex4 = new SessionException(ex3.Detail.Id, ex3.InnerException);
			ex5 = new AdsFaultException(ex4.ExceptionMessage);
		}
		else if (ex is SqlException)
		{
			ex5 = new AdsFaultException(new AccessSqlExceptionHandler(ex as SqlException, operationType == DataServerOperationType.ApplicationDesignOperation).AccessException.ExceptionMessage);
		}
		else if (ex is AccessServerMessageIdException)
		{
			ULS.SendTraceTag(3007455u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.PostProcessRequestException: AccessServerMessageIdException exception thrown. Message: {0}.", ex.Message);
			ex5 = new AdsFaultException((ex as AccessServerMessageIdException).ExceptionMessage);
		}
		else if (ex is ArgumentException)
		{
			if (ex is ArgumentNullException)
			{
				ULS.SendTraceTag(303756u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "AccessServiceSoap.PostProcessRequestException: ArgumentNullException caught {{{0}}}", ex);
				ex5 = new AdsFaultException(AccessServerMessageId.InternalError, ex);
			}
			else
			{
				ULS.SendTraceTag(1698182198u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.PostProcessRequestException: Invalid argument {0} passed to WebMethod {1}.", (ex as ArgumentException).ParamName, webMethodType.ToString());
				ex5 = new AdsFaultException(AccessServerMessageId.InternalError, ex);
			}
		}
		else if (ex is UnauthorizedAccessException)
		{
			ULS.SendTraceTag(3007456u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.PostProcessRequestException: UnAuthorizedException exception thrown. WebMethod: {0}, RequiresWritePermission: {1}.", webMethodType.ToString(), webMethodBehavior.RequiresWritePermission);
			AccessServerMessageId exceptionMessageId = (webMethodBehavior.RequiresWritePermission ? AccessServerMessageId.WriteRecordsPermissionsFailure : AccessServerMessageId.GetRecordsPermissionsFailure);
			ex5 = new AdsFaultException(exceptionMessageId, ex);
		}
		else
		{
			ULS.SendExceptionTag(1877208u, ULSCat.msoulscat_ACCSRV_Data, ex);
			if (ex is OutOfMemoryException)
			{
				ULSEvent.eventAccSrvOutOfMemoryOnADS_ss.Send(BrandStrings.AccessServices, ApplicationHost.GetRequestUrl().ToString());
			}
			else
			{
				ULSEvent.eventAccSrvUnexpectedError_ss.Send(BrandStrings.AccessServices, ex.Message);
			}
			ex5 = new AdsFaultException(AccessServerMessageId.DataException_GenericError);
		}
		AccessServerMessageId id = ex5.Detail.Id;
		if (!AllowedAccessServerMessagesAttribute.IsAllowedMessage(webMethodType, id))
		{
			return new AdsFaultException(AccessServerMessageId.InternalError);
		}
		return ex5;
	}

	private static CommandResult GetExcelHealthScore()
	{
		try
		{
			return ExcelServiceBase.CreateHealthScoreCommandResult();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1685075058u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "AccessServiceSoap.GetExcelHealthScore: Exception thrown trying to retrieve health score. {{{0}}}", ex);
			WebMethodType webMethodType = WebMethodType.GetHealthScore;
			throw PostProcessRequestException(ex, webMethodType, WebMethodBehaviorAttribute.GetBehavior(webMethodType), DataServerOperationType.Default);
		}
	}

	private static CommandResult SetSessionState(CommandParameter parameter, AccessSessionState state)
	{
		ExcelServiceSoap excelServiceSoap = new ExcelServiceSoap();
		AsyncCallback callback = AsyncWorkCallback;
		IAsyncResult asyncResult = excelServiceSoap.BeginSetSessionAttachedObject(parameter, typeof(AccessSessionState), state, callback, null);
		WaitForAsyncOperation(asyncResult);
		return excelServiceSoap.EndSetSessionAttachedObject(asyncResult);
	}

	private static AccessSessionState GetSessionState(CommandParameter parameter)
	{
		ExcelServiceSoap excelServiceSoap = new ExcelServiceSoap();
		AsyncCallback callback = AsyncWorkCallback;
		IAsyncResult asyncResult = excelServiceSoap.BeginGetSessionAttachedObject(parameter, typeof(AccessSessionState), callback, null);
		WaitForAsyncOperation(asyncResult);
		excelServiceSoap.EndGetSessionAttachedObject(asyncResult, out var result);
		if (!(result is AccessSessionState accessSessionState))
		{
			throw new InvalidCastException("Incorrect type for session attached object.");
		}
		InitializeSessionStateWithCurrentApplicationAndUser(accessSessionState);
		return accessSessionState;
	}

	private static void InitializeSessionStateWithCurrentApplicationAndUser(AccessSessionState state)
	{
		ULS.SendTraceTag(3700120u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.InitializeSessionStateWithCurrentApplicationAndUser: Initializing the current Application/User to the session.");
		if (state != null && ContextScope.Current != null)
		{
			state.CurrentApplication = ContextScope.Current.Application;
			state.CurrentUser = ContextScope.Current.User;
		}
		else
		{
			ULS.SendTraceTag(3700121u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.InitializeSessionStateWithCurrentApplicationAndUser: Cannot initialize the current Application/User because the context is null.");
		}
	}

	private static CommandResult CreateNewWorkbook(CommandParameter parameter, CultureCommandParameter cultureParameter, out string workbookId)
	{
		ExcelServiceSoap excelServiceSoap = new ExcelServiceSoap();
		AsyncCallback callback = AsyncWorkCallback;
		OpenWorkbookInParameters openWorkbookInParameters = new OpenWorkbookInParameters();
		openWorkbookInParameters.Url = "http://localhost";
		openWorkbookInParameters.Flags = OpenWorkbookFlags.NewWorkbook | OpenWorkbookFlags.Recyclable;
		openWorkbookInParameters.CultureCommandParameter = cultureParameter;
		openWorkbookInParameters.SubscriberId = Guid.Empty.ToString();
		IAsyncResult asyncResult = excelServiceSoap.BeginOpenWorkbook(parameter, openWorkbookInParameters, callback, null);
		WaitForAsyncOperation(asyncResult);
		OpenWorkbookOutFlags outFlags;
		OpenWorkbookOutParameters outParameters;
		return excelServiceSoap.EndOpenWorkbook(out workbookId, out outFlags, out outParameters, asyncResult);
	}

	private static CommandResult CloseWorkbook(CommandParameter parameter)
	{
		AccessSessionState sessionState = GetSessionState(parameter);
		sessionState.ClearResultSet();
		ExcelServiceSoap excelServiceSoap = new ExcelServiceSoap();
		AsyncCallback callback = AsyncWorkCallback;
		IAsyncResult asyncResult = excelServiceSoap.BeginCloseWorkbook(parameter, forceSync: false, callback, null);
		WaitForAsyncOperation(asyncResult);
		return excelServiceSoap.EndCloseWorkbook(asyncResult);
	}

	internal static bool GetNewImageStorageState()
	{
		if (ContextScope.Current != null && ContextScope.Current.Application != null)
		{
			return ContextScope.Current.Application.Properties.NewImageStorage;
		}
		return false;
	}

	private static CommandResult ExecuteDataServerOperation(CommandParameter parameter, AccessDataServerOperation op, WebMethodType webMethodType, PCID pcidTimeAvg, PCID pcidTimeAvgBase, Guid userCookieId, DataServerOperationType operationType)
	{
		try
		{
			PublishNotification("ServerApplication.ADSEntrypoint", parameter.RequestId, ULS.CorrelationGetVisibleID());
			using (new ContextScope(parameter.RequestContext))
			{
				return ExecuteDataServerOperationNoContext(parameter, op, webMethodType, pcidTimeAvg, pcidTimeAvgBase, userCookieId, operationType);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7475915u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.ExecuteDataServerOperation: Exception thrown trying to execute method: {0}. {{{1}}}", webMethodType.ToString(), ex);
			throw;
		}
	}

	private static CommandResult ExecuteDataServerOperationNoContext(CommandParameter parameter, AccessDataServerOperation op, WebMethodType webMethodType, PCID pcidTimeAvg, PCID pcidTimeAvgBase, Guid userCookieId, DataServerOperationType operationType)
	{
		long ticks = DateTime.Now.Ticks;
		CommandResult commandResult = null;
		AccessSessionState accessSessionState = null;
		WebMethodBehaviorAttribute behavior = WebMethodBehaviorAttribute.GetBehavior(webMethodType);
		string text = webMethodType.ToString();
		bool catchAccessDeniedException = true;
		bool locksSession = behavior.LocksSession;
		bool flag = true;
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ADS, webMethodType);
		using (new RequestCache())
		{
			using (new AttachableDisposeObject())
			{
				using (new AutoThreadCulture())
				{
					monitoredScopeToLogResponseData.AppendNote("CurrentUICulture", Thread.CurrentThread.CurrentUICulture.Name);
					monitoredScopeToLogResponseData.AppendNote("CurrentCulture", Thread.CurrentThread.CurrentCulture.Name);
					ULS.PerfmonIncrement(PCID.AsAdsActiveRequests, 1L);
					ULS.SendTraceTag(1069448u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.ExecuteDataServerOperation: Beginning operation for user cookie ID '{0}'.", userCookieId);
					if (parameter == null)
					{
						throw new ArgumentException("Invalid command parameter.", "parameter");
					}
					ULSUtilities.LogSessionId(parameter.WorkbookId);
					ULSUtilities.LogWebMethodName(text);
					try
					{
						ULS.SendTraceTag(1685075063u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.ExecuteDataServerOperation: {0}: Begin.", text);
						if (parameter.AppPrincipalIdentifier != null)
						{
							ApplicationHost.SetAppPrincipalIdentifier(parameter.AppPrincipalIdentifier);
						}
						ThreadPool.GetAvailableThreads(out var workerThreads, out var completionPortThreads);
						ULS.SendTraceTag(1685075064u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "ThreadPool: Available Threads: Worker: {0:D}, Completion: {1:D}.", workerThreads, completionPortThreads);
						catchAccessDeniedException = ApplicationHost.CatchAccessDeniedException;
						ApplicationHost.CatchAccessDeniedException = false;
						if (locksSession)
						{
							accessSessionState = GetSessionState(parameter);
							ULSUtilities.LogCurrentUserName();
							if (accessSessionState.IsClosePending)
							{
								throw AdsFaultException.FromEcsRecoverableException(new SessionException(AccessServerMessageId.NewWorkbookSessionTimeout));
							}
							AccessFeature accessFeature = new AccessFeature(AccessFeatureId.AccessADSNoCache);
							AccessFeature accessFeature2 = new AccessFeature(AccessFeatureId.AccessServerLockPerfFix);
							if (accessFeature2.IsFeatureFlighted() && accessFeature.IsFeatureFlighted() && accessSessionState.IsNewImageStorageEnabled)
							{
								flag = false;
							}
							if (flag)
							{
								using (new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ADS, "MonitorLock"))
								{
									Monitor.Enter(accessSessionState.ResultSetInfo);
								}
							}
						}
						using (new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ADS, "Operation"))
						{
							commandResult = op();
						}
						if (pcidTimeAvg != null && pcidTimeAvgBase != null)
						{
							PerfmonUtilities.SetDurationTicks(pcidTimeAvg, pcidTimeAvgBase, ticks);
						}
						PerfmonUtilities.SetDurationTicks(PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, ticks);
						ULS.SendTraceTag(1713811u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap: ExecuteDataServerOperation Finished ticks: {0}, ms: {1}.", DateTime.Now.Ticks - ticks, (DateTime.Now.Ticks - ticks) / 10000);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(3007070u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.ExecuteDataServerOperation: Exception thrown trying to execute method: {0}. {{{1}}}", text, ex);
						Exception ex2 = PostProcessRequestException(ex, webMethodType, behavior, operationType);
						monitoredScopeToLogResponseData.SetErrorDetails(ex, ex2);
						throw ex2;
					}
					finally
					{
						if (flag && accessSessionState != null)
						{
							Monitor.Exit(accessSessionState.ResultSetInfo);
						}
						ApplicationHost.CatchAccessDeniedException = catchAccessDeniedException;
						ULS.SendTraceTag(1685075065u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.ExecuteDataServerOperation: {0}: End.", text);
						ULS.CorrelationEnd();
						ULS.PerfmonIncrement(PCID.AsAdsActiveRequests, -1L);
						monitoredScopeToLogResponseData.UsageData.EndTime = DateTime.Now;
					}
					commandResult.StateId = 0;
					return commandResult;
				}
			}
		}
	}

	private static void PublishNotification(string id, params object[] data)
	{
		try
		{
			NotificationServiceProvider.GetNotificationService()?.Publish(new TestHelperNotification(id, data));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7475916u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.PublishNotification: Exception thrown trying to execute PublishNotification: {{{0}}}", ex);
		}
	}

	public CommandResult AddFirewallRule(CommandParameter commandParameter, AddFirewallRuleParameters parameters, out AddFirewallRuleResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.AddFirewallRule"))
		{
			AddFirewallRuleResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				ULS.SendTraceTag(1599131u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.AddFirewallRule. Adding Firewall Rule");
				ServiceError serviceError = null;
				string ruleName = null;
				try
				{
					ruleName = DataConnectivityUtilities.AddFirewallRule(ContextScope.Current.Application, parameters.StartIPAddress, parameters.EndIPAddress);
				}
				catch (DataConnectivityException ex)
				{
					ULS.SendTraceTag(1599132u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.AddFirewallRule: Failed. {{{0}}}", ex);
					serviceError = new ServiceError(ex);
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(1599133u, ULSCat.msoulscat_ACCSRV_Data, ex2, "AccessServiceSoap.AddFirewallRule: Failed due to Exception {{{0}}}", ex2);
					throw;
				}
				if (serviceError != null)
				{
					ULS.SendTraceTag(1599134u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Monitorable, "AccessServiceSoap.AddFirewallRule returned an error. Error message: '{0}'.", serviceError.Message);
				}
				tempResult = new AddFirewallRuleResult(ruleName, serviceError);
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.AddFirewallRule, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult OpenFirewallForUser(CommandParameter commandParameter, OpenFirewallForUserParameters parameters, out AddFirewallRuleResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.OpenFirewallForUser"))
		{
			AddFirewallRuleResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				ULS.SendTraceTag(3728260u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.CheckFirewallRuleOpened. Check adding Firewall Rule");
				ServiceError error = null;
				string ruleName = null;
				try
				{
					Application application = ContextScope.Current.Application;
					List<FirewallRule> firewallRules = DataConnectivityUtilities.GetFirewallRules(application);
					string userFirewallRuleName = DataConnectivityUtilities.GetUserFirewallRuleName(application);
					FirewallRule firewallRule = firewallRules.FirstOrDefault((FirewallRule fr) => fr.Name == userFirewallRuleName);
					if (firewallRule != null && firewallRule.StartIPAddress != parameters.UserIPAddress && firewallRule.EndIPAddress != parameters.UserIPAddress)
					{
						DataConnectivityUtilities.DeleteFirewallRules(application, firewallRule);
					}
					if (!DataConnectivityUtilities.FirewallRuleAdded(firewallRules, parameters.UserIPAddress, parameters.UserIPAddress))
					{
						if (!ContextScope.Current.User.IsAuthenticated || !ContextScope.Current.User.HasPrivileges(application, UserPrivileges.Read))
						{
							throw new UnauthorizedAccessException();
						}
						if (!application.Properties.UserConnectionAllowed)
						{
							throw new DataConnectivityException(AccessServerMessageId.DataConnectivity_NoUserConnectionAllowed);
						}
						DataConnectivityUtilities.CheckCanAddFirewallRule(application, firewallRules);
						ruleName = DataConnectivityUtilities.AddFirewallRule(application, parameters.UserIPAddress, parameters.UserIPAddress, userFirewallRuleName, checkCanAddFirewallRule: false);
					}
					else
					{
						ruleName = null;
					}
				}
				catch (DataConnectivityException ex)
				{
					ULS.SendTraceTag(3728261u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.OpenFirewallForUser: Failed. {{{0}}}", ex);
					error = new ServiceError(ex);
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(3728262u, ULSCat.msoulscat_ACCSRV_Data, ex2, "AccessServiceSoap.OpenFirewallForUser: Failed due to Exception {{{0}}}", ex2);
					throw;
				}
				tempResult = new AddFirewallRuleResult(ruleName, error);
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationRuntimeOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.OpenFirewallForUser, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult SetUserConnectionAllowed(CommandParameter commandParameter, SetUserConnectionAllowedParameters parameters, out SetUserConnectionAllowedResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.SetUserConnectionAllowed"))
		{
			SetUserConnectionAllowedResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				ULS.SendTraceTag(3728263u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.SetUserConnectionAllowed. Protocol Version: '{0}'. UserConnectionAllowed: '{1}'.", parameters.ProtocolVersion, parameters.UserConnectionAllowed);
				ContextScope.Current.Application.Properties.UserConnectionAllowed = parameters.UserConnectionAllowed;
				tempResult = new SetUserConnectionAllowedResult
				{
					IsUserConnectionAllowed = parameters.UserConnectionAllowed
				};
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.SetUserConnectionAllowed, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult CreateAccessObject(CommandParameter commandParameter, CreateParameters parameters, out CreateResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.CreateAccessObject"))
		{
			CreateResult tempResult = new CreateResult();
			AccessDataServerOperation op = delegate
			{
				foreach (ParameterObject parameterObject in parameters.ParameterObjects.ParameterObjects)
				{
					ULS.SendTraceTag(1599135u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.CreateAccessObject. Protocol Version: '{0}'. Name: '{1}'. Type: '{2}'. Description: '{3}'. Body: '{4}'.", parameters.ProtocolVersion, parameterObject.Name, parameterObject.ObjectType, parameterObject.Description, parameterObject.Body.OuterXml);
					ServiceError createError = null;
					List<AccessObject> collection = CreateAccessObjectImpl(parameterObject.Name, parameterObject.Description, parameterObject.ObjectType, parameterObject.Body, out createError);
					tempResult.Objects.AccessObjects.AddRange(collection);
					if (createError != null)
					{
						tempResult.Error = createError;
					}
					else
					{
						FixOldClientObjectCompatibilityIssues(parameters.ProtocolVersion, ContextScope.Current.Application.Properties.Select(ApplicationProperty.ProtocolVersion), ContextScope.Current.Application.DatabaseConfiguration);
					}
				}
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.CreateAccessObject, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult CreatePackage(CommandParameter commandParameter, CreatePackageParameters parameters, out CreatePackageResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.CreatePackage"))
		{
			CreatePackageResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				//IL_008a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0090: Expected O, but got Unknown
				Application application = ContextScope.Current.Application;
				ULS.SendTraceTag(1599136u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.CreatePackage. Protocol Version: '{0}'. Title: '{1}'. Data: '{2}'.", parameters.ProtocolVersion, parameters.Title, parameters.Data);
				bool flag = false;
				ULS.SendTraceTag(21869954u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.CreatePackage. Confirmed that SkipValidationBeforeCreatePackage feature enabled");
				try
				{
					SPSite val = new SPSite(application.SiteId);
					try
					{
						string text = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { "SkipValidation", application.DatabaseName });
						SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(val.SiteSubscription);
						if (settings == null || !settings.TryGetProperty(text, ref flag))
						{
							ULS.SendTraceTag(21869955u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.CreatePackage. Unable to query key [{0}] from Site Subscription Settings", text);
							flag = false;
						}
						else
						{
							ULS.SendTraceTag(21869956u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.CreatePackage. Loaded configuration Site Subscription Setting for Key:[{0}], Value:[{1}]", text, flag);
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(21869957u, ULSCat.msoulscat_ACCSRV_Data, ex, "AccessServiceSoap.CreatePackage. Unable to query Site Subscription Settings with exception");
				}
				if (flag)
				{
					ULS.SendTraceTag(21861919u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.CreatePackage. Skip performing ValidateApplicationDatabaseUserObjects");
				}
				else
				{
					application.ValidateApplicationDatabaseUserObjects();
				}
				ApplicationCommandScope commandScope = application.GetCommandScope(UserPrivileges.ReadMetadata);
				bool flag2 = AccessObject.IsObjectPresent(commandScope.Connection, "Access_OnDeploy", AccessObjectType.DataMacro);
				ULS.SendTraceTag(4470371u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.CreatePackage. 'Access_OnDeploy' data macro exists: {0}", flag2);
				TemplateState asyncTemplateState = TemplateManager.ExtractAsync(application, parameters.Data, parameters.Title, parameters.AppVersion, parameters.IsLocked, parameters.Option, commandParameter.WorkbookId, commandParameter.CorrelationId, WebMethodType.CreatePackage.ToString());
				AccessSessionState accessSessionState = null;
				accessSessionState = GetSessionState(commandParameter);
				accessSessionState.AsyncTemplateState = asyncTemplateState;
				tempResult = new CreatePackageResult();
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.CreatePackage, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult GetPackage(CommandParameter commandParameter, GetPackageParameters parameters, out GetPackageResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.GetPackage"))
		{
			GetPackageResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				ULS.SendTraceTag(2176030u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.GetPackage. Protocol Version: '{0}'. PackageId: '{1}'.", parameters.ProtocolVersion, parameters.PackageId);
				AccessSessionState accessSessionState = null;
				accessSessionState = GetSessionState(commandParameter);
				TemplateState asyncTemplateState = accessSessionState.AsyncTemplateState;
				lock (asyncTemplateState)
				{
					if (asyncTemplateState.LastError != null)
					{
						ULS.SendTraceTag(2176031u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.GetPackage. Package creation resulted in error '{0}'", asyncTemplateState.LastError.Message);
						throw asyncTemplateState.LastError;
					}
					if (asyncTemplateState.Loaded)
					{
						using Template template = TemplateManager.RetrieveTemplate(asyncTemplateState);
						string text = EncodeUtil.Base64FromStream(template.Stream);
						TemplateManager.ValidateBase64Size(text.Length);
						tempResult = new GetPackageResult(PackageStatus.Created, text);
					}
					else
					{
						ULS.SendTraceTag(2176032u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.GetPackage. Package is being created.");
						tempResult = new GetPackageResult(PackageStatus.Creating, "");
					}
				}
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.GetPackage, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult DeleteAccessObject(CommandParameter commandParameter, DeleteParameters parameters, out DeleteResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.DeleteAccessObject"))
		{
			DeleteResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.CustomerAction, "DeleteAccessObject");
				ULS.SendTraceTag(1599137u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.DeleteAccessObject. ID: '{0}'. Version: '{1}'.", parameters.ID, parameters.ObjectVersion);
				ServiceError serviceError = null;
				ICollection<AccessObject> objectAndItsChildren = ContextScope.Current.Application.GetObjectAndItsChildren(parameters.ID);
				if (objectAndItsChildren.Count == 0)
				{
					ULS.SendTraceTag(1898449u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.DeleteAccessObject: Object with ID '{0}' was not found.", parameters.ID);
					ApplicationDesignException ex = new ApplicationDesignException(AccessServerMessageId.WebService_ObjectNotFound);
					monitoredScopeToLogResponseData.SetErrorDetails(ex);
					throw ex;
				}
				AccessObject accessObject = null;
				AccessObject accessObject2 = objectAndItsChildren.First((AccessObject obj) => obj.ID == parameters.ID);
				monitoredScopeToLogResponseData.UsageData.Operation = CustomerActionsLoggingHelper.GetCustomerAction(CustomerActionsOperation.Delete, accessObject2.ObjectType);
				if (accessObject2.Version != parameters.ObjectVersion)
				{
					ULS.SendTraceTag(1861721u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.DeleteAccessObject: Delete Conflict. Server Version '{0}' different than Client Version '{1}'", accessObject2.Version, parameters.ObjectVersion);
					serviceError = new ServiceError(new ApplicationDesignException(AccessServerMessageId.WebService_ObjectSaveConflict, accessObject2.Name));
					monitoredScopeToLogResponseData.SetErrorDetails(serviceError);
					accessObject = accessObject2;
				}
				else
				{
					using (new UserObjectDesignLock(ContextScope.Current.Application.DatabaseConfiguration))
					{
						try
						{
							accessObject2.Delete();
						}
						catch (ApplicationDesignException ex2)
						{
							ULS.SendTraceTag(1599138u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.DeleteAccessObjects: Delete failed. {{{0}}}", ex2);
							serviceError = new ServiceError(ex2);
							monitoredScopeToLogResponseData.SetErrorDetails(ex2);
						}
						catch (SqlException errorDetails)
						{
							ULS.SendTraceTag(1599139u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.DeleteAccessObject: SQL Exception thrown during the operation.");
							monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
							throw;
						}
						catch (Exception ex3)
						{
							ULS.SendExceptionTag(1599168u, ULSCat.msoulscat_ACCSRV_Data, ex3, "ApplicationDesignService.DeleteAccessObject: Failed due to exception. {{{0}}}", ex3);
							monitoredScopeToLogResponseData.SetErrorDetails(ex3);
							throw;
						}
					}
				}
				if (serviceError != null)
				{
					ULS.SendTraceTag(1599169u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Monitorable, "ApplicationDesignService.DeleteAccessObject returned an error while deleting the object with ID '{0}'. Error message: '{1}'.", parameters.ID, serviceError.Message);
					monitoredScopeToLogResponseData.SetErrorDetails(serviceError);
				}
				tempResult = new DeleteResult(parameters.ID, serviceError, accessObject);
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.DeleteAccessObject, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult DeleteFirewallRules(CommandParameter commandParameter, DeleteFirewallRulesParameters parameters, out DeleteFirewallRulesResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.DeleteFirewallRules"))
		{
			DeleteFirewallRulesResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				ULS.SendTraceTag(1599170u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.DeleteFirewallRules. Deleting Firewall Rules");
				ServiceError serviceError = null;
				try
				{
					if (parameters.DeleteOption == DeleteFirewallRulesOption.All)
					{
						DataConnectivityUtilities.DeleteAllFirewallRules(ContextScope.Current.Application);
					}
					else if (parameters.DeleteOption == DeleteFirewallRulesOption.Specified)
					{
						DataConnectivityUtilities.DeleteFirewallRules(ContextScope.Current.Application, parameters.SpecifiedFirewallRules.RulesList.ToArray());
					}
				}
				catch (DataConnectivityException ex)
				{
					ULS.SendTraceTag(1599171u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.DeleteFirewallRules: Failed. {{{0}}}", ex);
					serviceError = new ServiceError(ex);
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(1599172u, ULSCat.msoulscat_ACCSRV_Data, ex2, "AccessServiceSoap.DeleteFirewallRules: Failed due to Exception {{{0}}}", ex2);
					throw;
				}
				if (serviceError != null)
				{
					ULS.SendTraceTag(1599173u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Monitorable, "AccessServiceSoap.DeleteFirewallRules returned an error. Error message: '{0}'.", serviceError.Message);
				}
				tempResult = new DeleteFirewallRulesResult(serviceError);
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.DeleteFirewallRules, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult GetAccessObject(CommandParameter commandParameter, GetParameters parameters, out GetResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.GetAccessObject"))
		{
			GetResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				ULS.SendTraceTag(1599174u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.GetAccessObject. Protocol Version: '{0}'. ID: '{1}'.", parameters.ProtocolVersion, parameters.ID);
				if (parameters.ID <= 0)
				{
					throw new AccessWebServiceException(AccessServerMessageId.WebService_InvalidId, "ID");
				}
				tempResult = new GetResult(ContextScope.Current.Application.GetObjectAndItsChildren(parameters.ID));
				if (tempResult.Objects.AccessObjects.Count == 0)
				{
					throw new AccessWebServiceException(AccessServerMessageId.WebService_ObjectNotFound);
				}
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.GetAccessObject, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult GetApplicationInformation(CommandParameter commandParameter, GetApplicationInformationParameters parameters, out GetAppInfoResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.GetApplicationInformation"))
		{
			GetAppInfoResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				if (parameters.KnownObjects == null || parameters.KnownObjects.ObjectIdentities == null)
				{
					parameters.KnownObjects = new ObjectIdentityList(new List<AccessObjectIdentity>());
				}
				ULS.SendTraceTag(1599175u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.GetApplicationInformation. Protocol Version Options: '[{0}]'. Known Object Count: '{1}'.", string.Join("; ", parameters.ProtocolVersionOptions.Versions), parameters.KnownObjects.ObjectIdentities.Count);
				Application application = ContextScope.Current.Application;
				application.Validate();
				tempResult = new GetAppInfoResult();
				tempResult.Culture = application.Culture.Name;
				tempResult.Collation = application.Collation;
				tempResult.Collation.MarkComparisonStylesAsSpecified();
				tempResult.ProtocolVersion = ProtocolVersionManager.GetBestCompatibleVersion(parameters.ProtocolVersionOptions.Versions).ToString();
				tempResult.Name = application.Name;
				tempResult.Title = application.Title;
				tempResult.DatabaseName = application.DatabaseName;
				tempResult.AlternateUrl = application.AlternateUrl.ToString();
				tempResult.DataServerName = application.DataServerName;
				tempResult.IsDataMacroTracingOn = application.Properties.DataMacroTracingOn;
				tempResult.IsFirewallRestricted = DataConnectivityUtilities.GetSqlServerAuthMode() == SqlServerAuthMode.SQLAuthentication && DataConnectivityUtilities.GetSqlServerSKU() == SqlServerSKU.SQLAzure;
				tempResult.IsDataConnectivitySupported = DataConnectivityUtilities.IsDataConnectivitySupported();
				tempResult.IsSendEmailSupported = true;
				IDictionary<string, string> properties = application.HostProperties.SelectAll();
				tempResult.PackageAppTitle = HostProperties.GetPropertyValue(properties, HostProperty.PackageTitle);
				tempResult.PackageAppVersion = HostProperties.GetPropertyValue(properties, HostProperty.PackageVersion);
				tempResult.PackageIsLocked = AppManifestManager.IsLockedAccessApp(HostProperties.GetPropertyValue(properties, HostProperty.PackageType));
				if (0 < parameters.KnownObjects.ObjectIdentities.Count)
				{
					List<AccessObject> newObjects = new List<AccessObject>();
					List<AccessObject> updatedObjects = new List<AccessObject>();
					List<int> deletedObjects = new List<int>();
					application.GetChangedObjects(parameters.KnownObjects.ObjectIdentities, out newObjects, out updatedObjects, out deletedObjects);
					tempResult.NewObjects = new AccessObjectList(newObjects);
					tempResult.UpdatedObjects = new AccessObjectList(updatedObjects);
					tempResult.DeletedObjects = new IDList(deletedObjects);
				}
				else
				{
					tempResult.NewObjects = new AccessObjectList(application.GetAllObjects());
					tempResult.UpdatedObjects = new AccessObjectList(new List<AccessObject>());
					tempResult.DeletedObjects = new IDList(new List<int>());
				}
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, null, op, WebMethodType.GetApplicationInformation, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult GetDataConnectivityStatus(CommandParameter commandParameter, GetDataConnectivityStatusParameters parameters, out GetDataConnectivityStatusResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.GetDataConnectivityStatus"))
		{
			GetDataConnectivityStatusResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				ULS.SendTraceTag(1599177u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.GetDataConnectivityStatus. Getting Data Connectivity status");
				List<ConnectivityStatusInformation> statusInformations = null;
				ServiceError serviceError = null;
				try
				{
					statusInformations = DataConnectivityUtilities.GetDataConnectivityStatus(ContextScope.Current.Application);
				}
				catch (DataConnectivityException ex)
				{
					ULS.SendTraceTag(1599178u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.GetDataConnectivityStatus: Failed. {{{0}}}", ex);
					serviceError = new ServiceError(ex);
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(1599179u, ULSCat.msoulscat_ACCSRV_Data, ex2, "AccessServiceSoap.GetDataConnectivityStatus: Failed due to Exception {{{0}}}", ex2);
					throw;
				}
				if (serviceError != null)
				{
					ULS.SendTraceTag(1599180u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Monitorable, "AccessServiceSoap.GetDataConnectivityStatus returned an error. Error message: '{0}'.", serviceError.Message);
				}
				tempResult = new GetDataConnectivityStatusResult(statusInformations, serviceError);
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.GetDataConnectivityStatus, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult GetDataConnectivity(CommandParameter commandParameter, GetDataConnectivityParameters parameters, out GetDataConnectivityResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.GetDataConnectivity"))
		{
			GetDataConnectivityResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				ULS.SendTraceTag(1599181u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.GetDataConnectivity. Getting Data Connectivity for {0} role", parameters.Permission.ToString());
				ServiceError serviceError = null;
				try
				{
					tempResult = DataConnectivityUtilities.GetDataConnectivity(ContextScope.Current.Application, parameters.Permission);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(1599182u, ULSCat.msoulscat_ACCSRV_Data, ex, "AccessServiceSoap.GetDataConnectivity: Failed due to Exception {{{0}}}", ex);
					throw;
				}
				if (serviceError != null)
				{
					ULS.SendTraceTag(1599183u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Monitorable, "AccessServiceSoap.GetDataConnectivity returned an error. Error message: '{0}'.", serviceError.Message);
				}
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.GetDataConnectivity, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult GetFirewallRules(CommandParameter commandParameter, GetFirewallRulesParameters parameters, out GetFirewallRulesResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.GetFirewallRules"))
		{
			GetFirewallRulesResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				ULS.SendTraceTag(1599190u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.GetFirewallRules. Protocol Version: '{0}'.", parameters.ProtocolVersion);
				List<FirewallRule> firewallrules = null;
				ServiceError serviceError = null;
				try
				{
					firewallrules = DataConnectivityUtilities.GetFirewallRules(ContextScope.Current.Application);
				}
				catch (DataConnectivityException ex)
				{
					ULS.SendTraceTag(1599191u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.GetFirewallRules: Failed. {{{0}}}", ex);
					serviceError = new ServiceError(ex);
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(1599192u, ULSCat.msoulscat_ACCSRV_Data, ex2, "AccessServiceSoap.GetFirewallRules: Failed due to Exception {{{0}}}", ex2);
					throw;
				}
				if (serviceError != null)
				{
					ULS.SendTraceTag(1599193u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Monitorable, "AccessServiceSoap.GetFirewallRules returned an error. Error message: '{0}'.", serviceError.Message);
				}
				tempResult = new GetFirewallRulesResult(firewallrules, serviceError);
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.GetFirewallRules, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult GetLinkedTableInformation(CommandParameter commandParameter, GetLinkedTableInformationParameters parameters, out GetLinkedTableInformationResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.GetLinkedTableInformation"))
		{
			GetLinkedTableInformationResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				ULS.SendTraceTag(1599194u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.GetLinkedTableInformation. Protocol Version: '{0}'. ListID: '{1}'. SiteUrl: '{2}'.", parameters.ProtocolVersion, parameters.ListID, parameters.SiteUrl);
				IListCsdlWriter listCsdlWriter = ApplicationHost.SessionHost.ListCsdlWriter;
				XmlDocument xmlDocument = new XmlDocument();
				string tableName;
				using (XmlReader reader = XmlReader.Create(new StringReader(listCsdlWriter.GetListCsdl(ContextScope.Current.Application, parameters.SiteUrl, parameters.ListID, out tableName))))
				{
					xmlDocument.Load(reader);
				}
				ServiceError createError = null;
				tempResult = new GetLinkedTableInformationResult(new CreateResult(CreateAccessObjectImpl(tableName, "Linked Table", AccessObjectType.LinkedTable, xmlDocument, out createError)).Objects.AccessObjects);
				if (createError == null)
				{
					FixOldClientObjectCompatibilityIssues(parameters.ProtocolVersion, ContextScope.Current.Application.Properties.Select(ApplicationProperty.ProtocolVersion), ContextScope.Current.Application.DatabaseConfiguration);
				}
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.GetLinkedTableInformation, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult ImportData(CommandParameter commandParameter, ImportDataParameters parameters, out ImportDataResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.ImportData"))
		{
			ImportDataResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				ULS.SendTraceTag(1599195u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.ImportData. Importing Data for ID: '{0}' Version: '{1}'.", parameters.TargetObjectID, parameters.Version);
				ServiceError serviceError = null;
				int rowsProcessed = 0;
				ICollection<AccessObject> objectAndItsChildren = ContextScope.Current.Application.GetObjectAndItsChildren(parameters.TargetObjectID);
				if (objectAndItsChildren.Count == 0)
				{
					throw new ApplicationDesignException(AccessServerMessageId.WebService_ObjectNotFound);
				}
				AccessObject accessObject = objectAndItsChildren.First((AccessObject obj) => obj.ID == parameters.TargetObjectID);
				if (accessObject.Version != parameters.Version)
				{
					ULS.SendTraceTag(1861722u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.ImportData: Save Conflict. Server Version '{0}' different than Client Version '{1}'", accessObject.Version, parameters.Version);
					serviceError = new ServiceError(new ApplicationDesignException(AccessServerMessageId.WebService_ObjectSaveConflict, accessObject.Name));
				}
				else
				{
					try
					{
						DataConnectivityUtilities dataConnectivityUtilities = new DataConnectivityUtilities();
						rowsProcessed = dataConnectivityUtilities.ProcessXmlAndInsertData(parameters.Body.OuterXml, accessObject.Name);
					}
					catch (DataConnectivityException ex)
					{
						ULS.SendTraceTag(1599196u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.ImportData: Importing data into Table {0} Failed. {{{1}}}", accessObject.Name, ex);
						serviceError = new ServiceError(ex);
					}
					catch (Exception ex2)
					{
						ULS.SendExceptionTag(1599197u, ULSCat.msoulscat_ACCSRV_Data, ex2, "AccessServiceSoap.ImportData: Importing data into Table {0} Failed due to exception {{{1}}}", accessObject.Name, ex2);
						throw;
					}
				}
				if (serviceError != null)
				{
					ULS.SendTraceTag(1599198u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Monitorable, "AccessServiceSoap.ImportData returned an error while importing data into object with ID '{0}'. Error message: '{1}'.", parameters.TargetObjectID, serviceError.Message);
				}
				tempResult = new ImportDataResult(rowsProcessed, serviceError);
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.ImportData, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult RefreshLinkedTableInformation(CommandParameter commandParameter, RefreshLinkedTableInformationParameters parameters, out RefreshLinkedTableInformationResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.RefreshLinkedTableInformation"))
		{
			RefreshLinkedTableInformationResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				ULS.SendTraceTag(1599199u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.RefreshLinkedTableInformation. Protocol Version: '{0}'. ID: '{1}'.", parameters.ProtocolVersion, parameters.ID);
				Application application = ContextScope.Current.Application;
				ICollection<AccessObject> objectAndItsChildren = application.GetObjectAndItsChildren(parameters.ID);
				if (objectAndItsChildren.Count == 0)
				{
					throw new ApplicationDesignException(AccessServerMessageId.WebService_ObjectNotFound);
				}
				AccessObject accessObject = objectAndItsChildren.Single((AccessObject obj) => obj.ID == parameters.ID);
				GetSiteURLandName(accessObject.Definition, out var webUrl, out var listInternalName);
				IListCsdlWriter listCsdlWriter = ApplicationHost.SessionHost.ListCsdlWriter;
				string name = accessObject.Name;
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlReader reader = XmlReader.Create(new StringReader(listCsdlWriter.GetListCsdlForRefresh(application, webUrl, listInternalName, name))))
				{
					xmlDocument.Load(reader);
				}
				UpdateParameters parameters2 = new UpdateParameters(ServerVersion.ServerProtocolVersion.ToString(), parameters.ID, accessObject.Version, "Linked Table", xmlDocument, null, null);
				tempResult = new RefreshLinkedTableInformationResult(UpdateAccessObjectImpl(parameters2).Objects.AccessObjects);
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.RefreshLinkedTableInformation, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult RenameAccessObject(CommandParameter commandParameter, RenameParameters parameters, out RenameResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.RenameAccessObject"))
		{
			RenameResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.CustomerAction, "RenameAccessObject");
				ULS.SendTraceTag(1599200u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.RenameAccessObject. ID: '{0}'. New Name: '{1}'.", parameters.ID, parameters.Name);
				if (!DesignUtilities.IsValidAxlName(parameters.Name))
				{
					throw new ApplicationDesignException(AccessServerMessageId.InvalidArgument, "Name");
				}
				ServiceError serviceError = CheckForOpenDependentObjects(parameters.ID, parameters.OpenObjects, AccessServerMessageId.OpenDependentObjects, StringManager.StringId.AccessRenameException_OpenDependentObjects);
				IList<AccessObject> objectAndItsChildren = ContextScope.Current.Application.GetObjectAndItsChildren(parameters.ID);
				if (objectAndItsChildren.Count == 0)
				{
					AccessWebServiceException ex = new AccessWebServiceException(AccessServerMessageId.WebService_ObjectNotFound);
					monitoredScopeToLogResponseData.SetErrorDetails(ex);
					throw ex;
				}
				AccessObject accessObject = objectAndItsChildren.First((AccessObject accessObject2) => parameters.ID == accessObject2.ID);
				monitoredScopeToLogResponseData.UsageData.Operation = CustomerActionsLoggingHelper.GetCustomerAction(CustomerActionsOperation.Rename, accessObject.ObjectType);
				if (serviceError == null)
				{
					if (string.Equals(parameters.Name, "Access_OnDeploy", StringComparison.OrdinalIgnoreCase))
					{
						ApplicationDesignException ex2 = new ApplicationDesignException(AccessServerMessageId.AccessRenameException_OnDeployNameTaken, parameters.Name);
						monitoredScopeToLogResponseData.SetErrorDetails(ex2);
						throw ex2;
					}
					if (parameters.KnownObjects == null || parameters.KnownObjects.ObjectIdentities == null)
					{
						parameters.KnownObjects = new ObjectIdentityList(new List<AccessObjectIdentity>());
					}
					if (accessObject.Version != parameters.ObjectVersion)
					{
						ULS.SendTraceTag(1861723u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.RenameAccessObject: Save Conflict. Server Version '{0}' different than Client Version '{1}'", accessObject.Version, parameters.ObjectVersion);
						ApplicationDesignException ex3 = new ApplicationDesignException(AccessServerMessageId.WebService_ObjectSaveConflict, accessObject.Name);
						serviceError = new ServiceError(ex3);
						monitoredScopeToLogResponseData.SetErrorDetails(ex3);
					}
					else
					{
						using (new UserObjectDesignLock(ContextScope.Current.Application.DatabaseConfiguration))
						{
							try
							{
								accessObject.Rename(parameters.Name);
							}
							catch (ApplicationDesignException ex4)
							{
								ULS.SendTraceTag(1599201u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.RenameAccessObject: Rename failed. {{{0}}}", ex4);
								serviceError = new ServiceError(ex4);
								monitoredScopeToLogResponseData.SetErrorDetails(ex4);
							}
							catch (SqlException errorDetails)
							{
								ULS.SendTraceTag(1599202u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.RenameAccessObject: SQL Exception thrown during the operation.");
								monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
								throw;
							}
							catch (Exception ex5)
							{
								ULS.SendExceptionTag(1599203u, ULSCat.msoulscat_ACCSRV_Data, ex5, "ApplicationDesignService.RenameAccessObject: Failed due to exception. {{{0}}}", ex5);
								monitoredScopeToLogResponseData.SetErrorDetails(ex5);
								throw;
							}
						}
					}
				}
				else
				{
					monitoredScopeToLogResponseData.SetErrorDetails(serviceError);
				}
				List<AccessObject> updatedObjects = new List<AccessObject>();
				Application application = ContextScope.Current.Application;
				application.Validate();
				if (serviceError == null)
				{
					application.GetChangedObjectsOnRename(parameters.ID, out updatedObjects);
				}
				tempResult = new RenameResult(application.GetObjectAndItsChildren(parameters.ID).First((AccessObject accessObject2) => parameters.ID == accessObject2.ID), new AccessObjectList(updatedObjects), serviceError);
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.RenameAccessObject, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult SetDataConnectivityStatus(CommandParameter commandParameter, SetDataConnectivityStatusParameters parameters, out SetDataConnectivityStatusResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.SetDataConnectivityStatus"))
		{
			SetDataConnectivityStatusResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				ULS.SendTraceTag(1599232u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.SetDataConnectivityStatus. Setting Data Connectivity status");
				ConnectivityStatusInformation connectivityStatusInformation = new ConnectivityStatusInformation();
				ServiceError serviceError = null;
				try
				{
					connectivityStatusInformation = DataConnectivityUtilities.SetDataConnectivityStatus(ContextScope.Current.Application, parameters.Permission, parameters.IsEnabled);
				}
				catch (DataConnectivityException ex)
				{
					ULS.SendTraceTag(1599233u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.SetDataConnectivityStatus: Failed. {{{0}}}", ex);
					serviceError = new ServiceError(ex);
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(1599234u, ULSCat.msoulscat_ACCSRV_Data, ex2, "AccessServiceSoap.SetDataConnectivityStatus: Failed. {{{0}}}", ex2);
					throw;
				}
				if (serviceError != null)
				{
					ULS.SendTraceTag(1599235u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Monitorable, "AccessServiceSoap.SetDataConnectivityStatus returned an error. Error message: '{0}'.", serviceError.Message);
				}
				tempResult = new SetDataConnectivityStatusResult(connectivityStatusInformation, serviceError);
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.SetDataConnectivityStatus, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult SetDataMacroTracing(CommandParameter commandParameter, SetDataMacroTracingParameters parameters, out SetDataMacroTracingResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.SetDataMacroTracing"))
		{
			SetDataMacroTracingResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				ULS.SendTraceTag(1599236u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.SetDataMacroTracing. Protocol Version: '{0}'. Turn Tracing On: '{1}'.", parameters.ProtocolVersion, parameters.TurnTracingOn);
				ContextScope.Current.Application.Properties.DataMacroTracingOn = parameters.TurnTracingOn;
				tempResult = new SetDataMacroTracingResult
				{
					IsTracingOn = parameters.TurnTracingOn
				};
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.SetDataMacroTracing, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult SetObjectReadOnly(CommandParameter commandParameter, SetObjectReadOnlyParameters parameters, out SetObjectReadOnlyResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.SetObjectReadOnly"))
		{
			SetObjectReadOnlyResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				ULS.SendTraceTag(4494466u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.SetObjectReadOnly. Protocol Version: '{0}'. Object Name: '{1}'. Mark as ReadOnly: '{2}'.", parameters.ProtocolVersion, parameters.ObjectName, parameters.MarkReadOnly);
				ServiceError serviceError = null;
				using (new UserObjectDesignLock(ContextScope.Current.Application.DatabaseConfiguration))
				{
					try
					{
						Table.UpdateReadOnlyStatus(parameters.ObjectName, parameters.MarkReadOnly);
					}
					catch (ApplicationDesignException ex)
					{
						ULS.SendTraceTag(4494467u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.SetObjectReadOnly: Failed to update IsReadOnly flag for table {0}. {{{1}}}", parameters.ObjectName, ex);
						serviceError = new ServiceError(ex);
					}
					catch (SqlException)
					{
						ULS.SendTraceTag(4494468u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.SetObjectReadOnly: SQL Exception thrown during the operation.");
						throw;
					}
					catch (Exception ex3)
					{
						ULS.SendExceptionTag(4494469u, ULSCat.msoulscat_ACCSRV_Data, ex3, "ApplicationDesignService.SetObjectReadOnly: Failed due to exception. {{{0}}}", ex3);
						throw;
					}
				}
				if (serviceError != null)
				{
					ULS.SendTraceTag(4494470u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Monitorable, "AccessServiceSoap.SetObjectReadOnly returned an error. Error message: '{0}'.", serviceError.Message);
				}
				tempResult = new SetObjectReadOnlyResult(parameters.MarkReadOnly, serviceError);
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.SetObjectReadOnly, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult UpdateAccessObject(CommandParameter commandParameter, UpdateParameters parameters, out UpdateResult result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.UpdateAccessObject"))
		{
			UpdateResult tempResult = null;
			AccessDataServerOperation op = delegate
			{
				ULS.SendTraceTag(1599237u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.UpdateAccessObject. Protocol Version: '{0}'. ID: '{1}'. Description: '{2}'. Version: '{3}'. Body: '{4}'.", parameters.ProtocolVersion, parameters.ID, parameters.Description, parameters.ObjectVersion, parameters.Body.OuterXml);
				tempResult = UpdateAccessObjectImpl(parameters);
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationDesignOperation(commandParameter, parameters.ProtocolVersion, op, WebMethodType.UpdateAccessObject, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	private static void ValidateRequiredParameter(object parameter, string parameterName)
	{
		if (parameter == null)
		{
			throw new AccessArgumentException(parameterName);
		}
	}

	private static void ValidateRequiredParameter(string parameter, string parameterName)
	{
		if (string.IsNullOrEmpty(parameter))
		{
			throw new AccessArgumentException(parameterName);
		}
	}

	internal static AccessObject FindAccessObject(string objectName, AccessObjectType accessObjectType)
	{
		AccessObject result = null;
		ApplicationCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(ContextScope.Current.User, UserPrivileges.ReadMetadata);
		Dictionary<string, int> dictionary = AccessObjectSprocHelper.FindObjectByIDAndType(commandScope, objectName, accessObjectType);
		if (dictionary.Count > 0)
		{
			int parentAccessObjectID = dictionary.First().Value;
			IList<AccessObject> objectAndItsChildren = ContextScope.Current.Application.GetObjectAndItsChildren(parentAccessObjectID, validateColumnsInTableCsdl: false);
			if (objectAndItsChildren.Count == 0)
			{
				throw new AccessWebServiceException(AccessServerMessageId.WebService_ObjectNotFound);
			}
			result = objectAndItsChildren.First((AccessObject obj) => obj.ID == parentAccessObjectID);
		}
		return result;
	}

	private static void GetSiteURLandName(string linkDefinition, out string webUrl, out string listInternalName)
	{
		XmlReader xmlReader = Axl.CreateAxlReader(linkDefinition, validate: true);
		XElement node = XElement.Load(xmlReader);
		XmlNameTable nameTable = xmlReader.NameTable;
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(nameTable);
		xmlNamespaceManager.AddNamespace("c", "http://schemas.microsoft.com/ado/2008/09/edm");
		xmlNamespaceManager.AddNamespace("a", "http://schemas.microsoft.com/office/accessservices/2010/12/application");
		IEnumerable source = (IEnumerable)node.XPathEvaluate("./c:EntityType/@a:InternalName", xmlNamespaceManager);
		listInternalName = source.Cast<XAttribute>().Single().Value;
		IEnumerable source2 = (IEnumerable)node.XPathEvaluate("./c:EntityType/@a:SiteURL", xmlNamespaceManager);
		webUrl = source2.Cast<XAttribute>().Single().Value;
	}

	private static List<AccessObject> CreateAccessObjectImpl(string name, string description, AccessObjectType objectType, XmlNode body, out ServiceError createError)
	{
		AccessObject accessObject = null;
		List<AccessObject> list = new List<AccessObject>();
		createError = null;
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.CustomerAction, CustomerActionsLoggingHelper.GetCustomerAction(CustomerActionsOperation.Create, objectType, body)))
		{
			using (new UserObjectDesignLock(ContextScope.Current.Application.DatabaseConfiguration))
			{
				try
				{
					accessObject = AccessObjectFactory.CreateAccessObject(name, objectType, body, null);
					accessObject.Description = description;
					accessObject.Create();
					list.AddRange(ContextScope.Current.Application.GetObjectAndItsChildren(accessObject.ID));
				}
				catch (ApplicationDesignException ex)
				{
					ULS.SendTraceTag(1651343u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.CreateAccessObjectImpl: Creation failed: {{{0}}}", ex);
					createError = new ServiceError(ex);
					monitoredScopeToLogResponseData.SetErrorDetails(ex);
				}
				catch (SqlException errorDetails)
				{
					ULS.SendTraceTag(1651344u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.CreateAccessObjectImpl: SqlException thrown during operation.");
					monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
					throw;
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(1651345u, ULSCat.msoulscat_ACCSRV_Data, ex2, "ApplicationDesignService.CreateAccessObjectImpl: Failed due to exception: {{{0}}}", ex2);
					monitoredScopeToLogResponseData.SetErrorDetails(ex2);
					throw;
				}
			}
		}
		return list;
	}

	private static UpdateResult UpdateAccessObjectImpl(List<AccessObject> alchemyObjects)
	{
		ServiceError serviceError = null;
		UpdateResult updateResult = null;
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.CustomerAction, "UpdateAccessObject");
		foreach (AccessObject accObject in alchemyObjects)
		{
			IList<AccessObject> objectAndItsChildren = ContextScope.Current.Application.GetObjectAndItsChildren(accObject.ID, validateColumnsInTableCsdl: false);
			if (objectAndItsChildren.Count == 0)
			{
				throw new AccessWebServiceException(AccessServerMessageId.WebService_ObjectNotFound);
			}
			AccessObject accessObject = objectAndItsChildren.First((AccessObject obj) => obj.ID == accObject.ID);
			monitoredScopeToLogResponseData.UsageData.Operation = CustomerActionsLoggingHelper.GetCustomerAction(CustomerActionsOperation.Update, accessObject.ObjectType);
			if (accObject.Version != accessObject.Version)
			{
				ULS.SendTraceTag(1861724u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.UpdateAccessObjectImpl: Save Conflict. Server Version '{0}' different than Client Version '{1}'", accessObject.Version, accObject.Version);
				ApplicationDesignException ex = new ApplicationDesignException(AccessServerMessageId.WebService_ObjectSaveConflict, accessObject.Name);
				serviceError = new ServiceError(ex);
				updateResult = new UpdateResult(objectAndItsChildren);
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
				break;
			}
			using (new UserObjectDesignLock(ContextScope.Current.Application.DatabaseConfiguration))
			{
				try
				{
					if (accObject.ObjectType == AccessObjectType.Table)
					{
						foreach (AccessObject childObject in accessObject.ChildObjects)
						{
							accObject.ChildObjects.Add(childObject);
						}
						((Table)accessObject).UpdateTable((Table)accObject);
					}
					else
					{
						accessObject.Update("Alchemy Update ", accObject.DefinitionNode);
					}
				}
				catch (ApplicationDesignException ex2)
				{
					ULS.SendTraceTag(1599238u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.UpdateAccessObjectImpl: Update failed. {{{0}}}", ex2);
					serviceError = new ServiceError(ex2);
					monitoredScopeToLogResponseData.SetErrorDetails(ex2);
					break;
				}
				catch (SqlException errorDetails)
				{
					ULS.SendTraceTag(1599239u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.UpdateAccessObjectImpl: SQL Exception thrown during the operation.");
					monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
					throw;
				}
				catch (Exception ex3)
				{
					ULS.SendExceptionTag(1599240u, ULSCat.msoulscat_ACCSRV_Data, ex3, "ApplicationDesignService.UpdateAccessObjectImpl: Failed due to exception. {{{0}}}", ex3);
					monitoredScopeToLogResponseData.SetErrorDetails(ex3);
					throw;
				}
			}
		}
		List<AccessObject> list = new List<AccessObject>();
		if (serviceError != null)
		{
			ULS.SendTraceTag(1599241u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.UpdateAccessObject returned an error. Error message: '{0}'.", serviceError.Message);
		}
		else
		{
			Application application = ContextScope.Current.Application;
			application.Validate();
			foreach (AccessObject alchemyObject in alchemyObjects)
			{
				list.AddRange(application.GetObjectAndItsChildren(alchemyObject.ID));
			}
		}
		return new UpdateResult(list, serviceError, refreshRequired: false);
	}

	internal static UpdateResult UpdateAccessObjectImpl(UpdateParameters parameters)
	{
		bool flag = false;
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.CustomerAction, "UpdateAccessObject");
		IList<AccessObject> objectAndItsChildren = ContextScope.Current.Application.GetObjectAndItsChildren(parameters.ID, validateColumnsInTableCsdl: false);
		if (objectAndItsChildren.Count == 0)
		{
			throw new AccessWebServiceException(AccessServerMessageId.WebService_ObjectNotFound);
		}
		ServiceError serviceError = CheckForOpenDependentObjects(parameters.ID, parameters.OpenObjects, AccessServerMessageId.OpenDependentObjectsForUpdate, StringManager.StringId.AccessUpdateException_OpenDependentObjects);
		AccessObject accessObject = objectAndItsChildren.First((AccessObject obj) => obj.ID == parameters.ID);
		monitoredScopeToLogResponseData.UsageData.Operation = CustomerActionsLoggingHelper.GetCustomerAction(CustomerActionsOperation.Update, accessObject.ObjectType);
		UpdateResult updateResult;
		if (serviceError == null)
		{
			if (parameters.KnownObjects == null || parameters.KnownObjects.ObjectIdentities == null)
			{
				parameters.KnownObjects = new ObjectIdentityList(new List<AccessObjectIdentity>());
			}
			if (accessObject.Version != parameters.ObjectVersion)
			{
				ULS.SendTraceTag(5769121u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.UpdateAccessObjectImpl: Save Conflict. Server Version '{0}' different than Client Version '{1}'", accessObject.Version, parameters.ObjectVersion);
				ApplicationDesignException ex = new ApplicationDesignException(AccessServerMessageId.WebService_ObjectSaveConflict, accessObject.Name);
				serviceError = new ServiceError(ex);
				updateResult = new UpdateResult(objectAndItsChildren);
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
			}
			else
			{
				using (new UserObjectDesignLock(ContextScope.Current.Application.DatabaseConfiguration))
				{
					try
					{
						if (accessObject.ObjectType == AccessObjectType.Table)
						{
							flag = Table.HasColumnsRenamed(parameters.Body);
						}
						accessObject.Update(parameters.Description, parameters.Body);
					}
					catch (ApplicationDesignException ex2)
					{
						ULS.SendTraceTag(5769122u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.UpdateAccessObjectImpl: Update failed. {{{0}}}", ex2);
						serviceError = new ServiceError(ex2);
						monitoredScopeToLogResponseData.SetErrorDetails(ex2);
					}
					catch (SqlException errorDetails)
					{
						ULS.SendTraceTag(5769123u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.UpdateAccessObjectImpl: SQL Exception thrown during the operation.");
						monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
						throw;
					}
					catch (Exception ex3)
					{
						ULS.SendExceptionTag(5769152u, ULSCat.msoulscat_ACCSRV_Data, ex3, "ApplicationDesignService.UpdateAccessObjectImpl: Failed due to exception. {{{0}}}", ex3);
						monitoredScopeToLogResponseData.SetErrorDetails(ex3);
						throw;
					}
				}
			}
		}
		else
		{
			monitoredScopeToLogResponseData.SetErrorDetails(serviceError);
		}
		Application application = ContextScope.Current.Application;
		application.Validate();
		List<AccessObject> objectAndItsChildren2 = application.GetObjectAndItsChildren(parameters.ID);
		if (serviceError == null && accessObject.ObjectType == AccessObjectType.Table && flag)
		{
			List<AccessObject> updatedObjects = new List<AccessObject>();
			application.GetChangedObjectsOnRename(parameters.ID, out updatedObjects);
			objectAndItsChildren2.AddRange(updatedObjects);
		}
		updateResult = new UpdateResult(objectAndItsChildren2, null, refreshRequired: false);
		if (serviceError != null)
		{
			ULS.SendTraceTag(5769153u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.UpdateAccessObject returned an error. Error message: '{0}'.", serviceError.Message);
		}
		updateResult.Error = serviceError;
		return updateResult;
	}

	private static void CreateOrUpdateNavBarSettings(NavBarSettings navBarSettings, out ServiceError error)
	{
		error = null;
		XmlNode xmlNode = AccessObjectSprocHelper.SerializeNavBarSettings(navBarSettings);
		if (navBarSettings.ID < 0)
		{
			CreateAccessObjectImpl("AlchemyNavBarSettings", "", AccessObjectType.NavBarSettings, xmlNode, out error);
			return;
		}
		AccessObject accessObject = new AccessObject();
		accessObject.Version = navBarSettings.Version;
		accessObject.Definition = xmlNode.OuterXml;
		accessObject.ID = navBarSettings.ID;
		List<AccessObject> list = new List<AccessObject>();
		list.Add(accessObject);
		UpdateResult updateResult = UpdateAccessObjectImpl(list);
		if (updateResult.Error != null)
		{
			error = updateResult.Error;
		}
	}

	private static CommandResult ExecuteApplicationDesignOperation(CommandParameter parameter, string protocolVersion, AccessDataServerOperation op, WebMethodType webMethodType, PCID pcidTimeAvg, PCID pcidTimeAvgBase, Guid userCookieId)
	{
		AccessDataServerOperation op2 = delegate
		{
			if (protocolVersion != null)
			{
				ProtocolVersionManager.EnsureApplicationSupportsVersion(protocolVersion);
			}
			if (!ContextScope.Current.User.HasPrivileges(ContextScope.Current.Application, UserPrivileges.Author))
			{
				throw new UnauthorizedAccessException();
			}
			if (!ApplicationHost.IsAccessServicesEnabled(ContextScope.Current.Application.Url.AbsoluteUri))
			{
				throw new ApplicationDesignException(AccessServerMessageId.AccessServicesDisabled);
			}
			return op();
		};
		return ExecuteDataServerOperation(parameter, op2, webMethodType, pcidTimeAvg, pcidTimeAvgBase, userCookieId, DataServerOperationType.ApplicationDesignOperation);
	}

	private static ServiceError CheckForOpenDependentObjects(int ID, ObjectIdentityList OpenObjects, AccessServerMessageId accessServerMessageId, StringManager.StringId errorMessageId)
	{
		ServiceError serviceError = null;
		if (OpenObjects != null && OpenObjects.ObjectIdentities != null && 0 < OpenObjects.ObjectIdentities.Count)
		{
			List<AccessObject> objectsForClosing = new List<AccessObject>();
			ContextScope.Current.Application.GetObjectsToBeClosedForRename(ID, OpenObjects.ObjectIdentities, out objectsForClosing);
			if (0 < objectsForClosing.Count())
			{
				string text = null;
				foreach (AccessObject item in objectsForClosing)
				{
					text = text + "<" + item.Name + ">";
				}
				ULS.SendTraceTag(2365592u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationDesignService.RenameAccessObject: Opened dependent objects on the client");
				serviceError = new ServiceError(new ApplicationDesignException(accessServerMessageId));
				serviceError.Message = StringManager.GetString(errorMessageId, text);
			}
		}
		return serviceError;
	}

	private static void FixOldClientObjectCompatibilityIssues(string clientProtocolVersion, string appProtocolVersion, IDatabaseConfiguration databaseConfiguration)
	{
		try
		{
			if (Version.TryParse(clientProtocolVersion, out var result) && Version.TryParse(appProtocolVersion, out var result2) && result < result2)
			{
				if (new AccessFeature(AccessFeatureId.AccessSchemaUpgraderV2).IsFeatureFlighted())
				{
					ProtocolUpgrader.ExecuteProtocolUpgradeActions(result, result2, databaseConfiguration);
				}
				else
				{
					ApplicationDatabaseUpgrader.ExecuteProtocolUpgradeActions(result, result2, databaseConfiguration);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2451650u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "ApplicationDesignService.FixOldClientObjectCompatibilityIssues: Exception while running the protocol upgraders. {{{0}}}", ex);
		}
	}

	private static CommandResult ExecuteRuleOperation(WebMethodType method, CommandParameter commandParameter, Guid userCookieId, AccessDataServerOperation operation)
	{
		return ExecuteApplicationDesignOperation(commandParameter, ServerVersion.ServerProtocolVersion.ToString(), operation, method, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
	}

	public CommandResult GetAvailableServer(CommandParameter commandParameter, out ServerContext serverContext, SqlAuthenticationMode authMode, PackageSource packageSource)
	{
		using (new MonitoredScope("AccessService.GetAvailableServer"))
		{
			ServerContext tempServerContext = null;
			AccessDataServerOperation op = delegate
			{
				tempServerContext = DatabaseProvider.GetAvailableServer(authMode, packageSource);
				return GetExcelHealthScore();
			};
			CommandResult result = ExecuteDataServerDatabaseProviderOperation(commandParameter, op, WebMethodType.GetAvailableServer, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase);
			serverContext = tempServerContext;
			return result;
		}
	}

	public CommandResult GetReservedDatabase(CommandParameter commandParameter, out DatabaseContext databaseContext, SqlAuthenticationMode authMode, PackageSource packageSource)
	{
		using (new MonitoredScope("AccessService.GetReservedDatabase"))
		{
			DatabaseContext tempDatabaseContext = null;
			AccessDataServerOperation op = delegate
			{
				tempDatabaseContext = DatabaseProvider.GetReservedDatabase(authMode, packageSource);
				return GetExcelHealthScore();
			};
			CommandResult result = ExecuteDataServerDatabaseProviderOperation(commandParameter, op, WebMethodType.GetReservedDatabase, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase);
			databaseContext = tempDatabaseContext;
			return result;
		}
	}

	public CommandResult GetServerName(CommandParameter commandParameter, out string serverName, Guid serverReferenceId)
	{
		using (new MonitoredScope("AccessService.GetServerName"))
		{
			string tempServerName = null;
			AccessDataServerOperation op = delegate
			{
				tempServerName = DatabaseProvider.GetServerName(serverReferenceId);
				return GetExcelHealthScore();
			};
			CommandResult result = ExecuteDataServerDatabaseProviderOperation(commandParameter, op, WebMethodType.GetServerName, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase);
			serverName = tempServerName;
			return result;
		}
	}

	public CommandResult ProvisionDatabase(CommandParameter commandParameter, out ProvisionedDatabaseContext provisionedDatabaseContext, DatabaseContext databaseContext, string encodedDac)
	{
		using (new MonitoredScope("AccessService.ProvisionDatabase"))
		{
			ProvisionedDatabaseContext tempProvisionedDatabaseContext = null;
			AccessDataServerOperation op = delegate
			{
				DatabaseProvider instance = DatabaseProvider.GetInstance(databaseContext);
				if (string.IsNullOrEmpty(encodedDac))
				{
					tempProvisionedDatabaseContext = instance.ProvisionDatabase(null);
				}
				else
				{
					using Stream dacStream = new MemoryStream(Convert.FromBase64String(encodedDac));
					tempProvisionedDatabaseContext = instance.ProvisionDatabase(dacStream);
				}
				return GetExcelHealthScore();
			};
			CommandResult result = ExecuteDataServerDatabaseProviderOperation(commandParameter, op, WebMethodType.ProvisionDatabase, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase);
			provisionedDatabaseContext = tempProvisionedDatabaseContext;
			return result;
		}
	}

	public CommandResult UnprovisionDatabase(CommandParameter commandParameter, DatabaseContext databaseContext, bool dropLogin, DateTime? cutoffDate)
	{
		using (new MonitoredScope("AccessService.UnprovisionDatabase"))
		{
			AccessDataServerOperation op = delegate
			{
				DatabaseProvider.GetInstance(databaseContext).UnprovisionDatabase(dropLogin, cutoffDate);
				return GetExcelHealthScore();
			};
			return ExecuteDataServerDatabaseProviderOperation(commandParameter, op, WebMethodType.UnprovisionDatabase, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase);
		}
	}

	public CommandResult RecycleDatabase(CommandParameter commandParameter, DatabaseContext databaseContext)
	{
		using (new MonitoredScope("AccessService.RecycleDatabase"))
		{
			AccessDataServerOperation op = delegate
			{
				DatabaseProvider.GetInstance(databaseContext).RecycleDatabase();
				return GetExcelHealthScore();
			};
			return ExecuteDataServerDatabaseProviderOperation(commandParameter, op, WebMethodType.RecycleDatabase, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase);
		}
	}

	public CommandResult RestoreDatabase(CommandParameter commandParameter, DatabaseContext databaseContext)
	{
		using (new MonitoredScope("AccessService.RestoreDatabase"))
		{
			AccessDataServerOperation op = delegate
			{
				DatabaseProvider.GetInstance(databaseContext).RestoreDatabase();
				return GetExcelHealthScore();
			};
			return ExecuteDataServerDatabaseProviderOperation(commandParameter, op, WebMethodType.RestoreDatabase, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase);
		}
	}

	public CommandResult ExecuteDacIncrementalUpgrade(CommandParameter commandParameter, DatabaseContext databaseContext, string loginName, string encodedDac)
	{
		using (new MonitoredScope("AccessService.ExecuteDacIncrementalUpgrade"))
		{
			AccessDataServerOperation op = delegate
			{
				DatabaseProvider instance = DatabaseProvider.GetInstance(databaseContext);
				if (string.IsNullOrEmpty(encodedDac))
				{
					instance.ExecuteDacIncrementalUpgrade(loginName, null);
				}
				else
				{
					using Stream dacStream = new MemoryStream(Convert.FromBase64String(encodedDac));
					instance.ExecuteDacIncrementalUpgrade(loginName, dacStream);
				}
				return GetExcelHealthScore();
			};
			return ExecuteDataServerDatabaseProviderOperation(commandParameter, op, WebMethodType.ExecuteDacIncrementalUpgrade, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase);
		}
	}

	public CommandResult CopyDatabase(CommandParameter commandParameter, out ProvisionedDatabaseContext provisionedDatabaseContext, DatabaseContext originalDatabaseContext, string copyDatabaseName)
	{
		using (new MonitoredScope("AccessService.CopyDatabase"))
		{
			ProvisionedDatabaseContext tempProvisionedDatabaseContext = null;
			AccessDataServerOperation op = delegate
			{
				tempProvisionedDatabaseContext = DatabaseProvider.GetInstance(originalDatabaseContext).CopyDatabase(copyDatabaseName);
				return GetExcelHealthScore();
			};
			CommandResult result = ExecuteDataServerDatabaseProviderOperation(commandParameter, op, WebMethodType.CopyDatabase, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase);
			provisionedDatabaseContext = tempProvisionedDatabaseContext;
			return result;
		}
	}

	public CommandResult CheckCopyStatus(CommandParameter commandParameter, out byte copyStatus, DatabaseContext originalDatabaseContext, DatabaseContext destinationDatabaseContext)
	{
		using (new MonitoredScope("AccessService.CheckCopyStatus"))
		{
			byte tempCopyStatus = 0;
			AccessDataServerOperation op = delegate
			{
				tempCopyStatus = DatabaseProvider.GetInstance(originalDatabaseContext).CheckCopyStatus(destinationDatabaseContext);
				return GetExcelHealthScore();
			};
			CommandResult result = ExecuteDataServerDatabaseProviderOperation(commandParameter, op, WebMethodType.CheckCopyStatus, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase);
			copyStatus = tempCopyStatus;
			return result;
		}
	}

	public CommandResult RenameDatabase(CommandParameter commandParameter, DatabaseContext databaseContext, string newDatabaseName)
	{
		using (new MonitoredScope("AccessService.RenameDatabase"))
		{
			AccessDataServerOperation op = delegate
			{
				DatabaseProvider.GetInstance(databaseContext).RenameDatabase(newDatabaseName);
				return GetExcelHealthScore();
			};
			return ExecuteDataServerDatabaseProviderOperation(commandParameter, op, WebMethodType.RenameDatabase, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase);
		}
	}

	public CommandResult DatabaseExists(CommandParameter commandParameter, out bool databaseExists, DatabaseContext databaseContext)
	{
		using (new MonitoredScope("AccessService.DatabaseExists"))
		{
			bool tempDatabaseExists = false;
			AccessDataServerOperation op = delegate
			{
				tempDatabaseExists = DatabaseProvider.GetInstance(databaseContext).DatabaseExists();
				return GetExcelHealthScore();
			};
			CommandResult result = ExecuteDataServerDatabaseProviderOperation(commandParameter, op, WebMethodType.DatabaseExists, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase);
			databaseExists = tempDatabaseExists;
			return result;
		}
	}

	public CommandResult SetReadWrite(CommandParameter commandParameter, DatabaseContext databaseContext, DatabaseReadWriteState readWrite)
	{
		using (new MonitoredScope("AccessService.SetReadWrite"))
		{
			AccessDataServerOperation op = delegate
			{
				DatabaseProvider.GetInstance(databaseContext).SetReadWrite(readWrite);
				return GetExcelHealthScore();
			};
			return ExecuteDataServerDatabaseProviderOperation(commandParameter, op, WebMethodType.SetReadWrite, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase);
		}
	}

	public CommandResult SetEnableDisableDatabase(CommandParameter commandParameter, DatabaseContext databaseContext, DatabaseEnableDisableState enableDisable)
	{
		using (new MonitoredScope("AccessService.SetEnableDisableDatabase"))
		{
			AccessDataServerOperation op = delegate
			{
				DatabaseProvider.GetInstance(databaseContext).SetEnableDisableDatabase(enableDisable);
				return GetExcelHealthScore();
			};
			return ExecuteDataServerDatabaseProviderOperation(commandParameter, op, WebMethodType.SetEnableDisableDatabase, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase);
		}
	}

	public CommandResult UpdateDatabaseConfiguration(CommandParameter commandParameter, DatabaseContext databaseContext, string databaseSize)
	{
		using (new MonitoredScope("AccessService.UpdateDatabaseConfiguration"))
		{
			AccessDataServerOperation op = delegate
			{
				DatabaseProvider.GetInstance(databaseContext).UpdateDatabaseConfiguration(databaseSize);
				return GetExcelHealthScore();
			};
			return ExecuteDataServerDatabaseProviderOperation(commandParameter, op, WebMethodType.RenameDatabase, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase);
		}
	}

	private static CommandResult ExecuteDataServerDatabaseProviderOperation(CommandParameter parameter, AccessDataServerOperation op, WebMethodType webMethodType, PCID pcidTimeAvg, PCID pcidTimeAvgBase)
	{
		return ExecuteDataServerOperationNoContext(parameter, op, webMethodType, pcidTimeAvg, pcidTimeAvgBase, Guid.Empty, DataServerOperationType.DatabaseProviderOperation);
	}

	public CommandResult OpenSession(CommandParameter parameter, CultureCommandParameter cultureParameter, out string sessionId, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.OpenSession"))
		{
			string tempSessionId = string.Empty;
			AccessDataServerOperation op = delegate
			{
				ULS.SendTraceTag(1599242u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.OpenSession: Creating a new session.");
				CreateNewWorkbook(parameter, cultureParameter, out tempSessionId);
				ULSUtilities.LogCurrentUserName();
				AccessSessionState state = new AccessSessionState();
				return SetSessionState(parameter, state);
			};
			CommandResult result = ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.OpenSession, PCID.AsAdsOpenSessionTimeAvg, PCID.AsAdsOpenSessionTimeAvgBase, userCookieId);
			sessionId = tempSessionId;
			return result;
		}
	}

	public CommandResult CloseSession(CommandParameter parameter, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.CloseSession"))
		{
			AccessDataServerOperation op = () => CloseWorkbook(parameter);
			return ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.CloseSession, null, null, userCookieId);
		}
	}

	public CommandResult GetObjectSchema(CommandParameter parameter, string source, out FieldSchema[] fieldSchemas, Guid userCookieId)
	{
		AccessObjectSchema tempObjectSchema = null;
		List<FieldSchema> fieldsList = new List<FieldSchema>();
		bool hasWritePrivileges = false;
		AccessDataServerOperation op = delegate
		{
			if (string.IsNullOrEmpty(source))
			{
				ULS.SendTraceTag(1599243u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.GetObjectSchema: Invalid source provided.");
				throw NewArgumentException("Invalid source.", "source");
			}
			AccessSessionState sessionState = GetSessionState(parameter);
			hasWritePrivileges = sessionState.CurrentUser.HasPrivileges(sessionState.CurrentApplication, UserPrivileges.Insert) | sessionState.CurrentUser.HasPrivileges(sessionState.CurrentApplication, UserPrivileges.Write);
			tempObjectSchema = sessionState.ObjectSchemaStore.GetObjectSchema(source);
			List<FieldSchema> list = new List<FieldSchema>();
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			List<int> list2 = new List<int>();
			tempObjectSchema.PopulateFormatInfoForLookupFields();
			foreach (Column value in tempObjectSchema.Columns.Values)
			{
				if (value.SqlType != SqlDbType.VarBinary)
				{
					fieldsList.Add(new FieldSchema(value));
				}
				else
				{
					list.Add(new FieldSchema(value));
				}
			}
			fieldsList.AddRange(list);
			int num = 0;
			foreach (FieldSchema item in fieldsList)
			{
				dictionary.Add(item.ColumnName, num++);
			}
			foreach (FieldSchema item2 in fieldsList)
			{
				list2.Clear();
				if (tempObjectSchema.DependentColumns.ContainsKey(item2.ColumnName))
				{
					foreach (QueryColumn item3 in tempObjectSchema.DependentColumns[item2.ColumnName])
					{
						list2.Add(dictionary[item3.Name]);
					}
					item2.DependentFields = list2.ToArray();
				}
				item2.ReadOnly |= !hasWritePrivileges;
			}
			return GetHealthScore();
		};
		CommandResult result = ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.GetObjectSchema, null, null, userCookieId);
		fieldSchemas = fieldsList.ToArray();
		return result;
	}

	public CommandResult GetFormDefinitionAndRecordSet(CommandParameter parameter, string formName, string restriction, string sortExpression, bool includeDataSourceNames, ParameterValue[] parameterValues, out Recordset recordset, out string formDefinition, out SharedDataBaseInfo sharedDatabaseInfo, out string[] dataSourceNames, out bool newImageStorage, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.GetFormDefinitionAndRecordSet"))
		{
			FormXmlParser parser = null;
			string tempFormDefinition = null;
			SharedDataBaseInfo tempDataBaseInfo = null;
			Recordset tempRecordset = null;
			string[] tempDataSourceNames = null;
			bool tempNewImageStorage = true;
			AccessDataServerOperation op = delegate
			{
				DataBoundFormXmlParser dataBoundFormXmlParser = null;
				tempFormDefinition = Form.GetFormDefinition(ContextScope.Current.Application, formName);
				parser = FormXmlParserFactory.CreateFormXmlParser(tempFormDefinition);
				if (parser is DataBoundFormXmlParser dataBoundFormXmlParser2)
				{
					try
					{
						tempRecordset = GetFormDefinitionAndRecordSetInternal(parameter, dataBoundFormXmlParser2, restriction, sortExpression, includeDataSourceNames, parameterValues, out tempDataBaseInfo, out tempDataSourceNames, out tempNewImageStorage);
						if (dataBoundFormXmlParser2.FormAppForOfficeControlCount > 0)
						{
							StringBuilder stringBuilder = new StringBuilder();
							stringBuilder.Append("[");
							foreach (string appForOfficeId in dataBoundFormXmlParser2.AppForOfficeIds)
							{
								stringBuilder.Append(appForOfficeId).Append(" ");
							}
							stringBuilder.Append("]");
							ULS.SendTraceTag(4317731u, ULSCat.msoulscat_ACCSRV_WFE, ULSTraceLevel.Medium, "Loading Access form with {0} AppsForOffice: {1}", dataBoundFormXmlParser2.FormAppForOfficeControlCount, stringBuilder.ToString());
						}
					}
					catch (Exception ex)
					{
						tempRecordset = null;
						ULS.SendTraceTag(2201544u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "AccessServiceSoap.GetFormDefinitionAndRecordset: Unexpected exception was caught {{{0}}}", ex);
					}
				}
				else if (includeDataSourceNames)
				{
					try
					{
						AccessSessionState sessionState = GetSessionState(parameter);
						tempDataSourceNames = sessionState.GetDataSourceNames();
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(5628362u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "AccessServiceSoap.GetFormDefinitionAndRecordset: Unexpected exception was caught trying to get DataSourceNames {{{0}}}", ex2);
					}
				}
				return GetHealthScore();
			};
			CommandResult result = ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.GetFormDefinitionAndRecordSet, null, null, userCookieId);
			recordset = tempRecordset;
			sharedDatabaseInfo = tempDataBaseInfo;
			formDefinition = tempFormDefinition;
			dataSourceNames = tempDataSourceNames;
			newImageStorage = tempNewImageStorage;
			return result;
		}
	}

	public CommandResult GetHostProperties(CommandParameter parameter, out IDictionary<string, string> result, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.GetHostProperties"))
		{
			IDictionary<string, string> tempResult = null;
			AccessDataServerOperation op = delegate
			{
				Application application = ContextScope.Current.Application;
				application.Validate();
				tempResult = application.HostProperties.SelectAll();
				return GetHealthScore();
			};
			CommandResult result2 = ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.GetHostProperties, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId);
			result = tempResult;
			return result2;
		}
	}

	public CommandResult GetApplicationNotifications(CommandParameter parameter, HashSet<MessageSeverity> severities, out List<Microsoft.Office.Access.SharedClient.Notification> notifications)
	{
		List<Microsoft.Office.Access.SharedClient.Notification> temp = new List<Microsoft.Office.Access.SharedClient.Notification>();
		CommandResult result;
		using (new MonitoredScope("AccessService.GetApplicationNotifications"))
		{
			result = ExecuteApplicationRuntimeOperation(parameter, null, delegate
			{
				if (severities == null || severities.Count == 0)
				{
					severities = new HashSet<MessageSeverity>
					{
						MessageSeverity.Error,
						MessageSeverity.Info,
						MessageSeverity.Warn
					};
				}
				temp = ContextScope.Current.Application.GetApplicationNotifications(severities);
				return GetHealthScore();
			}, WebMethodType.GetApplicationNotifications, PCID.AsAdsOpenSessionTimeAvg, PCID.AsAdsOpenSessionTimeAvgBase, Guid.NewGuid());
		}
		notifications = temp;
		return result;
	}

	public CommandResult OpenResultSet(CommandParameter parameter, FieldList fields, string restriction, KeyValuePair[] queryParameters, string sortExpression, FilterInfo filter, string source, int startRowIndex, int maximumRows, bool retrieveExactRowCount, bool stateless, out string tableXml, out int totalRowCount, out string cacheId, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.OpenResultSet"))
		{
			DataTable tempTable = null;
			int tempTotalRowCount = 0;
			string tempCacheId = null;
			AccessDataServerOperation op = delegate
			{
				if (string.IsNullOrEmpty(source))
				{
					ULS.SendTraceTag(1599245u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.OpenResultSet: Invalid source provided.");
					throw NewArgumentException("Invalid source.", "source");
				}
				if (startRowIndex < 0)
				{
					ULS.SendTraceTag(1599246u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.OpenResultSet: Negative startRowIndex provided.");
					throw NewArgumentException("Invalid start row index.", "startRowIndex");
				}
				if (maximumRows < 0)
				{
					ULS.SendTraceTag(1599247u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.OpenResultSet: Negative maximumRows provided.");
					throw NewArgumentException("Invalid records wanted.", "maximumRows");
				}
				if (stateless)
				{
					GetDataStateless(parameter, fields, restriction, null, sortExpression, filter, source, startRowIndex, maximumRows, retrieveExactRowCount, out tempTable, out tempTotalRowCount);
				}
				else
				{
					OpenResultSetInternal(parameter, fields, restriction, queryParameters, sortExpression, filter, source, startRowIndex, maximumRows, retrieveExactRowCount, out tempTable, out tempTotalRowCount, out tempCacheId);
				}
				return GetHealthScore();
			};
			CommandResult result = ExecuteApplicationRuntimeOperation(parameter, source, op, WebMethodType.OpenResultSet, PCID.AsAdsOpenResultSetTimeAvg, PCID.AsAdsOpenResultSetTimeAvgBase, userCookieId);
			tableXml = SerializeDataTable(tempTable);
			totalRowCount = tempTotalRowCount;
			cacheId = tempCacheId;
			return result;
		}
	}

	public CommandResult GetData(CommandParameter parameter, string cacheId, int startRowIndex, int rowKey, int maximumRows, CacheCommands cacheCommands, string sortExpression, FilterInfo filter, out string tableXml, out object[] aggregateValues, out int totalRowCount, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.GetData"))
		{
			DataTable tempTable = null;
			object[] array = null;
			int tempTotalRowCount = 0;
			bool retrieveImage = false;
			AccessDataServerOperation op = delegate
			{
				AccessSessionState sessionState = GetSessionState(parameter);
				CachedResultSet resultSet = sessionState.GetResultSet(cacheId);
				CacheManager cacheManager = new CacheManager(sessionState);
				if (resultSet == null)
				{
					throw new DataException(AccessServerMessageId.DataException_CacheOperationInvalid, cacheId);
				}
				DataRow dataRow = null;
				if (startRowIndex < 0)
				{
					ULS.SendTraceTag(1599249u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.GetData: Negative startRowIndex provided.");
					throw NewArgumentException("Invalid start row index.", "startRowIndex");
				}
				if (maximumRows < 0)
				{
					ULS.SendTraceTag(1599250u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.GetData: Negative maximumRows provided.");
					throw NewArgumentException("Invalid records wanted.", "maximumRows");
				}
				if ((cacheCommands & (CacheCommands.ApplyFilter | CacheCommands.ClearFilter)) == (CacheCommands.ApplyFilter | CacheCommands.ClearFilter))
				{
					ULS.SendTraceTag(1599251u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.GetData: Invalid cacheCommands combination (ApplyFilter | ClearFilter) provided.");
					throw NewArgumentException("Invalid cacheCommands.", "cacheCommands");
				}
				if ((cacheCommands & CacheCommands.RefreshData) == CacheCommands.RefreshData)
				{
					if (cacheCommands != CacheCommands.RefreshData)
					{
						ULS.SendTraceTag(2406303u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.GetData: Invalid cacheCommands combination provided - CacheCommands.RefreshData has to be exclusive.");
						throw NewArgumentException("Invalid cacheCommands.", "cacheCommands");
					}
					if (rowKey < 0)
					{
						ULS.SendTraceTag(2406304u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.GetData: Negative rowKey provided.");
						throw NewArgumentException("Invalid row key.", "rowKey");
					}
				}
				ULS.SendTraceTag(1599252u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "AccessServiceSoap.GetData: source: {0}, Start Row Index: {1}, Maximum Records: {2}.", resultSet.Source, startRowIndex, maximumRows);
				bool refreshData = false;
				ULSUtilities.LogApplicationUrl(sessionState.CurrentApplication.Url);
				if ((cacheCommands & CacheCommands.RefreshData) != 0)
				{
					if (maximumRows != 1)
					{
						ULS.SendTraceTag(1599253u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.GetData: Trying to refresh more than one row at a time.");
						throw NewArgumentException("Invalid number of records to refresh.", "maximumRows");
					}
					dataRow = cacheManager.ResyncRow(sessionState.CurrentApplication, sessionState.CurrentUser, cacheId, rowKey);
				}
				if ((cacheCommands & CacheCommands.RetrieveImage) != 0)
				{
					if (maximumRows != 1)
					{
						ULS.SendTraceTag(1849109u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.GetData: Trying to Retrieve more than one image at a time.");
						throw NewArgumentException("Invalid number of Images to retrieve.", "maximumRows");
					}
					retrieveImage = true;
				}
				if ((cacheCommands & CacheCommands.ApplyFilter) != 0)
				{
					resultSet.Filter = ((filter != null) ? new FilterInfoEx(filter, resultSet.SourceObjectSchema) : null);
					refreshData = true;
				}
				else if ((cacheCommands & CacheCommands.ClearFilter) != 0)
				{
					resultSet.Filter = null;
					refreshData = true;
				}
				if ((cacheCommands & CacheCommands.ApplySort) != 0)
				{
					resultSet.SortExpression = sortExpression;
					refreshData = true;
				}
				if (dataRow != null)
				{
					tempTable = resultSet.DataTable.Clone();
					tempTable.BeginLoadData();
					tempTable.Rows.Add(dataRow.ItemArray);
					tempTable.EndLoadData();
					tempTable.TableName = "Data";
					tempTotalRowCount = 1;
				}
				else
				{
					tempTable = cacheManager.GetData(sessionState.CurrentApplication, sessionState.CurrentUser, cacheId, startRowIndex, startRowIndex + maximumRows - 1, refreshData, retrieveImage, out tempTotalRowCount);
				}
				return GetHealthScore();
			};
			CommandResult result = ExecuteApplicationRuntimeOperation(parameter, cacheId, op, WebMethodType.GetData, PCID.AsAdsGetCacheDataTimeAvg, PCID.AsAdsGetCacheDataTimeAvgBase, userCookieId);
			tableXml = SerializeDataTable(tempTable);
			aggregateValues = array;
			totalRowCount = tempTotalRowCount;
			return result;
		}
	}

	public CommandResult SelectDataNoCache(CommandParameter parameter, FieldList fields, string restriction, KeyValuePair[] queryParameters, string sortExpression, FilterInfo filter, string source, int startRowIndex, int maximumRows, bool refreshData, bool retrieveExactRowCount, out string tableXml, out int totalRowCount, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.OpenResultSet"))
		{
			DataTable tempTable = null;
			int tempTotalRowCount = 0;
			AccessDataServerOperation op = delegate
			{
				if (string.IsNullOrEmpty(source))
				{
					ULS.SendTraceTag(4764161u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.OpenResultSet: Invalid source provided.");
					throw NewArgumentException("Invalid source.", "source");
				}
				if (startRowIndex < 0)
				{
					ULS.SendTraceTag(4764162u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.OpenResultSet: Negative startRowIndex provided.");
					throw NewArgumentException("Invalid start row index.", "startRowIndex");
				}
				if (maximumRows < 0)
				{
					ULS.SendTraceTag(4764163u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.OpenResultSet: Negative maximumRows provided.");
					throw NewArgumentException("Invalid records wanted.", "maximumRows");
				}
				IDictionary<string, object> queryParameters2 = CreateNameValueDictionaryFromArray(queryParameters);
				if (refreshData)
				{
					AccessSessionState sessionState = GetSessionState(parameter);
					AccessObjectSchema objectSchema = sessionState.ObjectSchemaStore.GetObjectSchema(source);
					IEnumerable<Microsoft.Office.Access.Services.Data.FieldInfo> fieldsInfo = ((fields != null) ? objectSchema.GetFieldInfos(fields.List) : null);
					IDictionary conditions = new Dictionary<string, object> { 
					{
						(object)objectSchema.Columns.First((KeyValuePair<string, Column> c) => c.Value.IsPrimaryKey).Value.Name,
						(object)startRowIndex
					} };
					tempTable = DataProviderRedirector.ResyncRow(sessionState.CurrentApplication, sessionState.CurrentUser, objectSchema, fieldsInfo, conditions, queryParameters2);
					tempTable.TableName = DataTableName;
					tempTotalRowCount = tempTable.Rows.Count;
				}
				else
				{
					GetDataStateless(parameter, fields, restriction, queryParameters2, sortExpression, filter, source, startRowIndex, maximumRows, retrieveExactRowCount, out tempTable, out tempTotalRowCount);
				}
				return GetHealthScore();
			};
			CommandResult result = ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.OpenResultSet, PCID.AsAdsOpenResultSetTimeAvg, PCID.AsAdsOpenResultSetTimeAvgBase, userCookieId);
			tableXml = SerializeDataTable(tempTable);
			totalRowCount = tempTotalRowCount;
			return result;
		}
	}

	public CommandResult InsertData(CommandParameter parameter, string cacheId, KeyValuePair[][] values, out string insertedRowsXml, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.InsertData"))
		{
			CommandResult commandResult = null;
			DataTable tempDataTable = null;
			AccessDataServerOperation op = delegate
			{
				AccessSessionState sessionState = GetSessionState(parameter);
				CachedResultSet resultSet = sessionState.GetResultSet(cacheId);
				CacheManager cacheManager = new CacheManager(sessionState);
				ULSUtilities.LogApplicationUrl(sessionState.CurrentApplication.Url);
				List<IDictionary> list = new List<IDictionary>();
				if (values == null || values.Length == 0 || values[0].Length == 0)
				{
					values = new KeyValuePair[1][];
					values[0] = new KeyValuePair[1];
					KeyValuePair keyValuePair = default(KeyValuePair);
					foreach (Column value in resultSet.SourceObjectSchema.Columns.Values)
					{
						if (value.IsNullable && !value.IsPrimaryKey && !value.IsIdentity)
						{
							keyValuePair.Key = value.Name;
							break;
						}
					}
					keyValuePair.Value = null;
					values[0][0] = keyValuePair;
				}
				if (values == null || values.Length == 0)
				{
					throw NewArgumentException("Invalid values collection.", "values");
				}
				KeyValuePair[][] array = values;
				foreach (KeyValuePair[] array2 in array)
				{
					list.Add(CreateDictionaryFromArray(array2));
				}
				tempDataTable = cacheManager.InsertRows(sessionState.CurrentApplication, sessionState.CurrentUser, cacheId, list);
				CommandResult healthScore = GetHealthScore();
				ULS.SendTraceTag(1599255u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "AccessServiceSoap.InsertData: Rows inserted successfully for Source {0}", resultSet.SourceObjectSchema.ObjectName);
				return healthScore;
			};
			commandResult = ExecuteApplicationRuntimeOperation(parameter, cacheId, op, WebMethodType.InsertData, null, null, userCookieId);
			insertedRowsXml = SerializeDataTable(tempDataTable);
			return commandResult;
		}
	}

	public CommandResult InsertDataNoCache(CommandParameter parameter, string source, KeyValuePair[][] values, string[] fields, KeyValuePair[] queryParameters, out string insertedRowsXml, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.InsertData"))
		{
			CommandResult commandResult = null;
			DataTable tempDataTable = null;
			AccessDataServerOperation op = delegate
			{
				AccessSessionState sessionState = GetSessionState(parameter);
				AccessObjectSchema objectSchema = sessionState.ObjectSchemaStore.GetObjectSchema(source);
				ULSUtilities.LogApplicationUrl(sessionState.CurrentApplication.Url);
				if (values == null || values.Length == 0 || values[0].Length == 0)
				{
					values = new KeyValuePair[1][];
					values[0] = new KeyValuePair[1];
					KeyValuePair keyValuePair = default(KeyValuePair);
					foreach (Column value in objectSchema.Columns.Values)
					{
						if (value.IsNullable && !value.IsPrimaryKey && !value.IsIdentity)
						{
							keyValuePair.Key = value.Name;
							break;
						}
					}
					keyValuePair.Value = null;
					values[0][0] = keyValuePair;
				}
				if (values == null || values.Length == 0)
				{
					throw NewArgumentException("Invalid values collection.", "values");
				}
				string[] identifiers = values[0].Select((KeyValuePair item) => item.Key as string).ToArray();
				object[][] array = new object[values.Length][];
				for (int num = 0; num < values.Length; num++)
				{
					array[num] = values[num].Select((KeyValuePair v) => v.Value).ToArray();
				}
				IEnumerable<Microsoft.Office.Access.Services.Data.FieldInfo> source2 = from info in objectSchema.GetFieldInfos(fields)
					where info.IsLookupDisplayField
					select info;
				IDictionary<string, object> queryParameters2 = CreateNameValueDictionaryFromArray(queryParameters);
				DataTable originalTable = DataProviderRedirector.InsertNoCache(sessionState.CurrentApplication, sessionState.CurrentUser, objectSchema, identifiers, source2.ToArray(), array, queryParameters2);
				tempDataTable = CreateDataTableAsRequested(originalTable, objectSchema, fields);
				ULS.SendTraceTag(4764164u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "AccessServiceSoap.InsertData: Rows inserted successfully for Source {0}", objectSchema.ObjectName);
				return GetHealthScore();
			};
			commandResult = ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.InsertData, null, null, userCookieId);
			insertedRowsXml = SerializeDataTable(tempDataTable);
			return commandResult;
		}
	}

	public CommandResult UpdateData(CommandParameter parameter, string cacheId, KeyValuePair[] keys, KeyValuePair[] values, KeyValuePair[] oldValues, out string updatedTableXml, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.UpdateData"))
		{
			DataTable tempUpdatedTable = null;
			AccessDataServerOperation op = delegate
			{
				if (keys == null || keys.Length != 1)
				{
					throw NewArgumentException("Invalid keys collection.", "keys");
				}
				object key = keys[0].Key;
				if (key == null || !(key is int))
				{
					ULS.SendTraceTag(1599257u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.UpdateData: Bad key provided.");
					throw NewArgumentException("Invalid key value in collection.", "keys");
				}
				if (values == null)
				{
					throw NewArgumentException("Invalid values collection.", "values");
				}
				UpdateDataInternal(parameter, cacheId, keys, values, oldValues, out tempUpdatedTable);
				return GetHealthScore();
			};
			CommandResult result = ExecuteApplicationRuntimeOperation(parameter, cacheId, op, WebMethodType.UpdateData, null, null, userCookieId);
			updatedTableXml = SerializeDataTable(tempUpdatedTable);
			return result;
		}
	}

	public CommandResult UpdateImage(CommandParameter parameter, string recordSource, string fieldName, int imageId, byte[] newImageValue, out int newimageId, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.UpdateImage"))
		{
			int tempKey = -1;
			AccessDataServerOperation op = delegate
			{
				if (newImageValue == null)
				{
					throw NewArgumentException("Invalid values collection.", "values");
				}
				UpdateImageInternal(recordSource, fieldName, imageId, newImageValue, out tempKey);
				return GetHealthScore();
			};
			CommandResult result = ExecuteApplicationRuntimeOperation(parameter, "", op, WebMethodType.UpdateImage, null, null, userCookieId);
			newimageId = tempKey;
			return result;
		}
	}

	public CommandResult RetrieveImage(CommandParameter parameter, string recordSource, string fieldName, int imageId, out byte[] imageValue, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.RetrieveImage"))
		{
			byte[] tempImage = null;
			AccessDataServerOperation op = delegate
			{
				if (imageId < 0)
				{
					throw NewArgumentException("Invalid image ID", "imageId");
				}
				RetrieveImageInternal(recordSource, fieldName, imageId, out tempImage);
				return GetHealthScore();
			};
			CommandResult result = ExecuteApplicationRuntimeOperation(parameter, "", op, WebMethodType.RetrieveImage, null, null, userCookieId);
			imageValue = tempImage;
			return result;
		}
	}

	public CommandResult UpdateDataNoCache(CommandParameter parameter, string source, KeyValuePair[] keys, KeyValuePair[] values, KeyValuePair[] oldValues, string[] fields, KeyValuePair[] queryParameters, out string updatedTableXml, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.UpdateData"))
		{
			DataTable tempUpdatedTable = null;
			AccessDataServerOperation op = delegate
			{
				if (keys == null || keys.Length != 1)
				{
					throw NewArgumentException("Invalid keys collection.", "keys");
				}
				object key = keys[0].Key;
				if (key == null || !(key is int))
				{
					ULS.SendTraceTag(4764165u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.UpdateData: Bad key provided.");
					throw NewArgumentException("Invalid key value in collection.", "keys");
				}
				if (values == null)
				{
					throw NewArgumentException("Invalid values collection.", "values");
				}
				UpdateDataInternalNoCache(parameter, source, keys, values, oldValues, fields, queryParameters, out tempUpdatedTable);
				return GetHealthScore();
			};
			CommandResult result = ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.UpdateData, null, null, userCookieId);
			updatedTableXml = SerializeDataTable(tempUpdatedTable);
			return result;
		}
	}

	public CommandResult FixupRow(CommandParameter parameter, string cacheId, KeyValuePair[] keys, KeyValuePair[] values, out string tableXml, out int totalRowCount, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.FixupRow"))
		{
			int tempRecordsUpdated = 0;
			DataTable resultSet = null;
			int key2;
			AccessDataServerOperation op = delegate
			{
				if (keys == null || keys.Length != 1)
				{
					throw NewArgumentException("Invalid keys collection.", "keys");
				}
				object key = keys[0].Key;
				if (key == null || !(key is int))
				{
					ULS.SendTraceTag(1599259u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.FixupRow: Bad key provided.");
					throw NewArgumentException("Invalid key value in collection.", "keys");
				}
				key2 = (int)key;
				if (values == null)
				{
					throw NewArgumentException("Invalid values collection.", "values");
				}
				FixupRowInternal(parameter, cacheId, key2, values, out resultSet, out tempRecordsUpdated);
				return GetHealthScore();
			};
			CommandResult result = ExecuteApplicationRuntimeOperation(parameter, cacheId, op, WebMethodType.FixupRow, null, null, userCookieId);
			tableXml = SerializeDataTable(resultSet);
			totalRowCount = tempRecordsUpdated;
			return result;
		}
	}

	public CommandResult FixupRowNoCache(CommandParameter parameter, string source, KeyValuePair[] keys, KeyValuePair[] values, KeyValuePair[] queryParameters, out string tableXml, out int totalRowCount, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.FixupRow"))
		{
			int tempRecordsUpdated = 0;
			DataTable resultSet = null;
			int key2;
			AccessDataServerOperation op = delegate
			{
				if (keys == null || keys.Length != 1)
				{
					throw NewArgumentException("Invalid keys collection.", "keys");
				}
				object key = keys[0].Key;
				if (key == null || !(key is int))
				{
					ULS.SendTraceTag(4764166u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.FixupRow: Bad key provided.");
					throw NewArgumentException("Invalid key value in collection.", "keys");
				}
				key2 = (int)key;
				if (values == null)
				{
					throw NewArgumentException("Invalid values collection.", "values");
				}
				FixupRowInternalNoCache(parameter, source, key2, values, queryParameters, out resultSet, out tempRecordsUpdated);
				return GetHealthScore();
			};
			CommandResult result = ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.FixupRow, null, null, userCookieId);
			tableXml = SerializeDataTable(resultSet);
			totalRowCount = tempRecordsUpdated;
			return result;
		}
	}

	public CommandResult DeleteData(CommandParameter parameter, string cacheId, KeyValuePair[] keys, KeyValuePair[] oldValues, out int recordsDeleted, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.DeleteData"))
		{
			int tempRecordsDeleted = 0;
			AccessDataServerOperation op = delegate
			{
				if (keys == null || keys.Length == 0)
				{
					throw NewArgumentException("Invalid keys collection", "keys");
				}
				List<int> list = new List<int>();
				KeyValuePair[] array = keys;
				for (int i = 0; i < array.Length; i++)
				{
					KeyValuePair keyValuePair = array[i];
					object key = keyValuePair.Key;
					if (key == null || !(key is int))
					{
						ULS.SendTraceTag(1599261u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.DeleteData: Bad key provided.");
						throw NewArgumentException("Invalid key value in collection.", "keys");
					}
					list.Add((int)key);
				}
				if (oldValues == null || oldValues.Length == 0)
				{
					throw NewArgumentException("Invalid oldValues collection.", "oldValues");
				}
				DeleteDataInternal(parameter, cacheId, list, out tempRecordsDeleted);
				return GetHealthScore();
			};
			CommandResult result = ExecuteApplicationRuntimeOperation(parameter, cacheId, op, WebMethodType.DeleteData, null, null, userCookieId);
			recordsDeleted = tempRecordsDeleted;
			return result;
		}
	}

	public CommandResult DeleteDataNoCache(CommandParameter parameter, string source, KeyValuePair[] keys, KeyValuePair[] oldValues, out int recordsDeleted, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.DeleteData"))
		{
			int tempRecordsDeleted = 0;
			AccessDataServerOperation op = delegate
			{
				if (keys == null || keys.Length == 0)
				{
					throw NewArgumentException("Invalid keys collection", "keys");
				}
				List<int> list = new List<int>();
				KeyValuePair[] array = keys;
				for (int i = 0; i < array.Length; i++)
				{
					KeyValuePair keyValuePair = array[i];
					object key = keyValuePair.Key;
					if (key == null || !(key is int))
					{
						ULS.SendTraceTag(4764167u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.DeleteData: Bad key provided.");
						throw NewArgumentException("Invalid key value in collection.", "keys");
					}
					list.Add((int)key);
				}
				if (oldValues == null || oldValues.Length == 0)
				{
					throw NewArgumentException("Invalid oldValues collection.", "oldValues");
				}
				DeleteDataInternalNoCache(parameter, source, list, out tempRecordsDeleted);
				return GetHealthScore();
			};
			CommandResult result = ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.DeleteData, null, null, userCookieId);
			recordsDeleted = tempRecordsDeleted;
			return result;
		}
	}

	public CommandResult DeleteAllData(CommandParameter parameter, string source, out int recordsDeleted, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.DeleteAllData"))
		{
			int tempRecordsDeleted = 0;
			if (string.IsNullOrEmpty(source))
			{
				ULS.SendTraceTag(4255881u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.DeleteAllData: Invalid source provided.");
				throw NewArgumentException("Invalid source.", "source");
			}
			AccessSessionState sessionState = GetSessionState(parameter);
			AccessObjectSchema objectSchema = sessionState.ObjectSchemaStore.GetObjectSchema(source);
			AccessFeature ADSNoCache = new AccessFeature(AccessFeatureId.AccessADSNoCache);
			AccessDataServerOperation op = delegate
			{
				if (ADSNoCache.IsFeatureFlighted() && sessionState.IsNewImageStorageEnabled)
				{
					DeleteAllDataInternalNoCache(parameter, objectSchema, sessionState.ObjectSchemaStore, out tempRecordsDeleted);
				}
				else
				{
					DeleteAllDataInternal(parameter, objectSchema, sessionState.ObjectSchemaStore, out tempRecordsDeleted);
				}
				return GetHealthScore();
			};
			CommandResult result = ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.DeleteAllData, null, null, userCookieId);
			recordsDeleted = tempRecordsDeleted;
			return result;
		}
	}

	private static void DeleteAllDataInternal(CommandParameter parameter, AccessObjectSchema objectSchema, AccessObjectSchemaStore objectSchemaStore, out int recordsDeleted)
	{
		AccessSessionState sessionState = GetSessionState(parameter);
		ULSUtilities.LogApplicationUrl(sessionState.CurrentApplication.Url);
		recordsDeleted = CacheManager.DeleteAllRows(sessionState.CurrentApplication, sessionState.CurrentUser, objectSchema, objectSchemaStore);
	}

	private static void DeleteAllDataInternalNoCache(CommandParameter parameter, AccessObjectSchema objectSchema, AccessObjectSchemaStore objectSchemaStore, out int recordsDeleted)
	{
		AccessSessionState sessionState = GetSessionState(parameter);
		ULSUtilities.LogApplicationUrl(sessionState.CurrentApplication.Url);
		recordsDeleted = DataProviderRedirector.DeleteAllRows(sessionState.CurrentApplication, sessionState.CurrentUser, objectSchema, objectSchemaStore);
	}

	public CommandResult GetDistinctValues(CommandParameter parameter, string sourceName, string columnName, int maximumRows, FieldList fields, string restriction, string sortExpression, FilterInfo filter, KeyValuePair[] queryParameters, out string tableXml, Guid userCookieId)
	{
		DataTable dataTable = null;
		AccessDataServerOperation op = delegate
		{
			if (maximumRows < 0)
			{
				ULS.SendTraceTag(1599263u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.GetDistinctValues: Negative maximumRows provided.");
				throw NewArgumentException("Invalid records wanted.", "maximumRows");
			}
			AccessSessionState sessionState = GetSessionState(parameter);
			AccessObjectSchema objectSchema = sessionState.ObjectSchemaStore.GetObjectSchema(sourceName);
			IEnumerable<Microsoft.Office.Access.Services.Data.FieldInfo> fieldsInfo = ((fields != null) ? objectSchema.GetFieldInfos(fields.List) : null);
			FilterInfoEx filter2 = ((filter != null) ? new FilterInfoEx(filter, objectSchema) : null);
			IDictionary<string, object> queryParameters2 = CreateNameValueDictionaryFromArray(queryParameters);
			dataTable = DataProviderRedirector.GetDistinctValues(sessionState.CurrentApplication, sessionState.CurrentUser, objectSchema, fieldsInfo, columnName, restriction, filter2, queryParameters2, maximumRows);
			AccessFeature accessFeature = new AccessFeature(AccessFeatureId.AccessADSNoCache);
			if (accessFeature.IsFeatureFlighted() && sessionState.IsNewImageStorageEnabled)
			{
				dataTable.TableName = DataTableName;
			}
			else
			{
				dataTable.TableName = "Data";
			}
			return GetHealthScore();
		};
		CommandResult result = ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.GetDistinctValues, null, null, userCookieId);
		tableXml = SerializeDataTable(dataTable);
		return result;
	}

	public CommandResult GetAutoSumValues(CommandParameter parameter, string source, string[] autoSumFields, string[] autoSumFunctions, string restriction, out object[] values, Guid userCookieId)
	{
		object[] retValues = null;
		AccessDataServerOperation op = delegate
		{
			if (string.IsNullOrEmpty(source))
			{
				ULS.SendTraceTag(2097439u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.GetDistinctValues: Invalid source provided.");
				throw NewArgumentException("Invalid source.", "source");
			}
			AccessSessionState sessionState = GetSessionState(parameter);
			AccessObjectSchema objectSchema = sessionState.ObjectSchemaStore.GetObjectSchema(source);
			retValues = DataProviderRedirector.GetAutoSumValues(sessionState.CurrentApplication, sessionState.CurrentUser, objectSchema, autoSumFields, autoSumFunctions, restriction, null);
			return GetHealthScore();
		};
		CommandResult result = ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.GetAutoSumValues, null, null, userCookieId);
		values = retValues;
		return result;
	}

	public CommandResult GetSearchData(CommandParameter parameter, string source, string boundField, string primaryDisplayField, string secondaryDisplayField, string primaryLookupDisplayField, string secondaryLookupDisplayField, int maxResults, string userInput, out string tableXml, Guid userCookieId)
	{
		DataTable dataTable = null;
		AccessDataServerOperation op = delegate
		{
			if (string.IsNullOrEmpty(source))
			{
				ULS.SendTraceTag(2102672u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessService.GetSearchData: Invalid source provided.");
				throw NewArgumentException("Invalid source.", "source");
			}
			AccessSessionState sessionState = GetSessionState(parameter);
			AccessObjectSchema objectSchema = sessionState.ObjectSchemaStore.GetObjectSchema(source);
			dataTable = DataProviderRedirector.GetSearchData(sessionState.CurrentApplication, sessionState.CurrentUser, objectSchema, source, boundField, primaryDisplayField, secondaryDisplayField, primaryLookupDisplayField, secondaryLookupDisplayField, maxResults, userInput);
			return GetHealthScore();
		};
		CommandResult result = ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.GetSearchData, null, null, userCookieId);
		tableXml = SerializeDataTable(dataTable);
		return result;
	}

	public CommandResult RunDataMacro(CommandParameter parameter, string macroName, ParameterValue[] parameterValues, out DataMacroInstance dataMacroInstance, Guid userCookieId)
	{
		DataMacroInstance instance = null;
		AccessDataServerOperation op = delegate
		{
			instance = RunDataMacroInternal(parameter, macroName, parameterValues);
			return GetHealthScore();
		};
		CommandResult result = ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.RunDataMacro, null, null, userCookieId);
		dataMacroInstance = instance;
		return result;
	}

	public CommandResult GetUIMacroJavascript(CommandParameter parameter, string macroName, out byte[] macroJavascript, Guid userCookieId)
	{
		byte[] javascript = null;
		AccessDataServerOperation op = delegate
		{
			javascript = GetUIMacroJavascript(macroName);
			return GetHealthScore();
		};
		CommandResult result = ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.GetUIMacroJavascript, null, null, userCookieId);
		macroJavascript = javascript;
		return result;
	}

	public CommandResult CloseResultSet(CommandParameter parameter, string cacheId, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.CloseResultSet"))
		{
			AccessDataServerOperation op = delegate
			{
				if (string.IsNullOrEmpty(cacheId))
				{
					ULS.SendTraceTag(3006936u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServiceSoap.CloseView: Invalid cacheId provided.");
					throw new DataException(AccessServerMessageId.DataException_CacheOperationInvalid, cacheId);
				}
				AccessSessionState sessionState = GetSessionState(parameter);
				if (sessionState == null)
				{
					throw new InvalidOperationException("Session state is null");
				}
				sessionState.RemoveResultSet(cacheId);
				return GetHealthScore();
			};
			return ExecuteApplicationRuntimeOperation(parameter, cacheId, op, WebMethodType.CloseResultSet, null, null, userCookieId);
		}
	}

	private static NavBarSettings BuildNavBarSettingsFromAccessObject(NavBarSettingsObject settingsObject)
	{
		NavBarSettings navBarSettings = new NavBarSettings();
		bool hasOnStartMacro = false;
		DataSourceInfo[] array = null;
		if (settingsObject != null)
		{
			List<DataSourceInfo> infos = null;
			AccessObjectSprocHelper.ParseNavBarSettings(settingsObject.Definition, out infos, out hasOnStartMacro);
			array = infos.ToArray();
			navBarSettings.Version = settingsObject.Version;
			navBarSettings.ID = settingsObject.ID;
		}
		else
		{
			array = new DataSourceInfo[0];
			navBarSettings.Version = "";
			navBarSettings.ID = -1;
		}
		navBarSettings.DataSourceInfos = array;
		navBarSettings.HasOnStartMacro = hasOnStartMacro;
		return navBarSettings;
	}

	public CommandResult GetOfficeAppSettings(CommandParameter parameter, string formName, string officeAppId, out AppsForOfficeSettings appsForOfficeSettings, Guid userCookieId)
	{
		string tempOfficeAppSettings = null;
		AppsForOfficeSettings tempAppsForOfficeSettings = new AppsForOfficeSettings();
		AccessObject tempFormObject;
		AccessDataServerOperation op = delegate
		{
			tempFormObject = Form.GetFormObject(ContextScope.Current.Application, formName);
			if (tempFormObject != null)
			{
				string parentId = tempFormObject.ID.ToString(CultureInfo.InvariantCulture);
				SqlCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Read);
				tempOfficeAppSettings = AccessObjectSprocHelper.GetObjectDefinitionByIDAndTypeNumber(commandScope, officeAppId, 112, parentId);
				if (tempOfficeAppSettings != null)
				{
					AccessObjectSprocHelper.ParseOfficeAppSettings(tempOfficeAppSettings, tempAppsForOfficeSettings);
				}
			}
			return GetHealthScore();
		};
		CommandResult result = ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.GetOfficeAppSettings, null, null, userCookieId);
		appsForOfficeSettings = tempAppsForOfficeSettings;
		return result;
	}

	public CommandResult SetOfficeAppSettings(CommandParameter parameter, string formName, string officeAppId, AppsForOfficeSettings appsForOfficeSettings, Guid userCookieId)
	{
		string officeAppSettings = AccessObjectSprocHelper.SerializeAppsForOfficesettings(appsForOfficeSettings);
		if (officeAppSettings != null)
		{
			int byteCount = System.Text.Encoding.Unicode.GetByteCount(officeAppSettings);
			if (byteCount > 2097152)
			{
				ULS.SendTraceTag(4756379u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "App for Office: {0} failed to save settings because the xml exceeded 2 MBs", officeAppId);
				throw new InvalidOperationException("App for Office settings cannot exceed 2MB.");
			}
		}
		AccessObject tempFormObject;
		AccessDataServerOperation op = delegate
		{
			tempFormObject = Form.GetFormObject(ContextScope.Current.Application, formName);
			if (tempFormObject != null)
			{
				SqlCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
				AccessObjectSprocHelper.ExecuteOfficeAppSettingsUpdate(commandScope, officeAppId, officeAppSettings, tempFormObject.ID);
			}
			return GetHealthScore();
		};
		return ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.GetUIMacroJavascript, null, null, userCookieId);
	}

	public CommandResult InsertAppForOfficeInForm(CommandParameter parameter, string formName, InsertAppsForOfficeInfo insertAppsForOfficeInfo, out string formDefinition, Guid userCookieId)
	{
		string tempFormDefinition = null;
		AccessObject tempFormObject;
		AccessDataServerOperation op = delegate
		{
			tempFormObject = Form.GetFormObject(ContextScope.Current.Application, formName);
			if (tempFormObject != null)
			{
				ApplicationCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
				using SqlTransaction sqlTransaction = commandScope.Connection.BeginTransaction();
				tempFormDefinition = ((Form)tempFormObject).InsertAppForOfficeInForm(commandScope, sqlTransaction, insertAppsForOfficeInfo);
				sqlTransaction.Commit();
			}
			return GetHealthScore();
		};
		CommandResult result = ExecuteApplicationRuntimeOperation(parameter, null, op, WebMethodType.InsertAppForOfficeInForm, null, null, userCookieId);
		formDefinition = tempFormDefinition;
		return result;
	}

	private static bool IsViewValidForCreateView(ViewType viewType)
	{
		if (viewType != ViewType.ListView && viewType != ViewType.DataSheet)
		{
			return viewType == ViewType.PreviewDataSheet;
		}
		return true;
	}

	internal static void ValidateCreateViewObject(AccessObject accessObject, ViewType viewType)
	{
		if (!IsViewValidForCreateView(viewType))
		{
			throw new ApplicationDesignException("Cannot auto create views of type  " + viewType.ToString() + ". Auto create is currently valid ONLY for ListView, DataSheet & PreviewDataSheet");
		}
		if (!DesignUtilities.IsValidAxlName(accessObject.Name, accessObject.IsEmbedded))
		{
			throw new ApplicationDesignException(AccessServerMessageId.InvalidArgument, "Name");
		}
	}

	private static void GetDataStateless(CommandParameter parameter, FieldList fields, string restriction, IDictionary<string, object> queryParameters, string sortExpression, FilterInfo filter, string source, int startRowIndex, int maximumRows, bool retrieveExactRowCount, out DataTable tempTable, out int tempTotalRowCount)
	{
		AccessSessionState sessionState = GetSessionState(parameter);
		AccessObjectSchema objectSchema = sessionState.ObjectSchemaStore.GetObjectSchema(source);
		if (sessionState.ApproximateRowCounts == null)
		{
			sessionState.SetApproximateRowCountsForAllTables();
		}
		ULS.SendTraceTag(3700101u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.GetDataStateless: Begin: Source: {0}, Restriction: '{2}', Filter:'{3}', Sort:'{4}'", source, restriction, filter?.Expression, filter?.Text, filter?.Fields, sortExpression);
		int value = 0;
		sessionState.ApproximateRowCounts.TryGetValue(source, out value);
		IEnumerable<Microsoft.Office.Access.Services.Data.FieldInfo> fieldsInfo = ((fields != null) ? objectSchema.GetFieldInfos(fields.List) : null);
		FilterInfoEx filterInfoEx = ((filter != null) ? new FilterInfoEx(filter, objectSchema) : null);
		int endRow = startRowIndex + maximumRows - 1;
		AccessFeature accessFeature = new AccessFeature(AccessFeatureId.AccessADSNoCache);
		if (accessFeature.IsFeatureFlighted() && sessionState.IsNewImageStorageEnabled)
		{
			tempTable = DataProviderRedirector.RetrieveDataNoCache(sessionState.CurrentApplication, sessionState.CurrentUser, objectSchema, fieldsInfo, restriction, filterInfoEx, sortExpression, queryParameters, startRowIndex, endRow, retrieveExactRowCount, ref value);
		}
		else
		{
			tempTable = DataProviderRedirector.RetrieveData(sessionState.CurrentApplication, sessionState.CurrentUser, objectSchema, fieldsInfo, restriction, filterInfoEx, sortExpression, null, ref startRowIndex, ref endRow, maximumRows, retrieveExactRowCount, ref value);
		}
		if (string.IsNullOrEmpty(restriction) && filterInfoEx == null)
		{
			sessionState.ApproximateRowCounts[source] = value;
		}
		if (accessFeature.IsFeatureFlighted() && sessionState.IsNewImageStorageEnabled)
		{
			tempTable.TableName = DataTableName;
		}
		else
		{
			tempTable.TableName = "Data";
		}
		tempTotalRowCount = value;
		ULS.SendTraceTag(3700102u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.GetDataStateless: End: Source: {0}, Restriction: '{2}', Filter:'{3}', Sort:'{4}'", source, restriction, filter?.Expression, filter?.Text, filter?.Fields, sortExpression);
	}

	private static void OpenResultSetInternal(CommandParameter parameter, FieldList fields, string restriction, KeyValuePair[] queryParameters, string sortExpression, FilterInfo filter, string source, int startRowIndex, int maximumRows, bool retrieveExactRowCount, out DataTable tempTable, out int tempTotalRowCount, out string cacheId)
	{
		IDictionary<string, object> dictionary = new Dictionary<string, object>(queryParameters.Length, StringComparer.OrdinalIgnoreCase);
		for (int i = 0; i < queryParameters.Length; i++)
		{
			KeyValuePair keyValuePair = queryParameters[i];
			if (!(keyValuePair.Key is string key))
			{
				ULS.SendTraceTag(3700103u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.OpenResultSetInternal: Could not coerce parameter name to string.");
			}
			else
			{
				dictionary.Add(key, keyValuePair.Value);
			}
		}
		AccessSessionState sessionState = GetSessionState(parameter);
		CacheManager cacheManager = new CacheManager(sessionState);
		CachedResultSet cachedResultSet = new CachedResultSet(source, sessionState.ObjectSchemaStore);
		sessionState.AddResultSet(cachedResultSet, out cacheId);
		if (sessionState.ApproximateRowCounts == null)
		{
			sessionState.SetApproximateRowCountsForAllTables();
		}
		ULS.SendTraceTag(3700104u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.OpenResultSet: Begin: Source: {0}, Restriction: '{2}', Filter:'{3}', Sort:'{4}'", source, restriction, filter?.Expression, filter?.Text, filter?.Fields, sortExpression);
		if (fields != null && fields.List != null)
		{
			cachedResultSet.SetFields(fields.List);
		}
		else
		{
			cachedResultSet.SetFields(new List<string>(sessionState.ObjectSchemaStore.GetObjectSchema(cachedResultSet.Source).Columns.Keys));
		}
		cachedResultSet.Filter = ((filter != null) ? new FilterInfoEx(filter, cachedResultSet.SourceObjectSchema) : null);
		cachedResultSet.SortExpression = sortExpression;
		cachedResultSet.Restriction = restriction;
		cachedResultSet.QueryParameters = dictionary;
		cachedResultSet.ClientPageSize = maximumRows;
		cachedResultSet.RetrieveExactRowCount = retrieveExactRowCount;
		int endRow = startRowIndex + maximumRows - 1;
		tempTable = cacheManager.GetData(sessionState.CurrentApplication, sessionState.CurrentUser, cacheId, startRowIndex, endRow, refreshData: true, retrieveImage: false, out tempTotalRowCount);
		ULS.SendTraceTag(3700105u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.OpenResultSet: End: Source: {0}, Restriction: '{2}', Filter:'{3}', Sort:'{4}'", source, restriction, filter?.Expression, filter?.Text, filter?.Fields, sortExpression);
	}

	private static void UpdateDataInternal(CommandParameter parameter, string cacheId, KeyValuePair[] keys, KeyValuePair[] values, KeyValuePair[] oldValues, out DataTable tempDataTable)
	{
		ListDictionary newValues = CreateDictionaryFromArray(values);
		ListDictionary oldValues2 = CreateDictionaryFromArray(oldValues);
		AccessSessionState sessionState = GetSessionState(parameter);
		int num = (int)keys[0].Key;
		CacheManager cacheManager = new CacheManager(sessionState);
		ULSUtilities.LogApplicationUrl(sessionState.CurrentApplication.Url);
		tempDataTable = cacheManager.UpdateRow(sessionState.CurrentApplication, sessionState.CurrentUser, cacheId, num, newValues, oldValues2);
		ULS.SendTraceTag(3700106u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "AccessServiceSoap.UpdateData: Row updated successfully (Key={0}).", num);
	}

	private static void UpdateImageInternal(string recordSource, string fieldName, int imageId, byte[] newImageValue, out int newimageId)
	{
		newimageId = DataProviderRedirector.UpdateImage(ContextScope.Current.Application, ContextScope.Current.User, recordSource, fieldName, imageId, newImageValue);
		ULS.SendTraceTag(4580570u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "AccessServiceSoap.UpdateImageInternal: Image Updated Successfully (Key={0}).", newimageId);
	}

	private static void RetrieveImageInternal(string recordSource, string fieldName, int imageId, out byte[] imageValue)
	{
		imageValue = DataProviderRedirector.RetrieveImage(ContextScope.Current.Application, ContextScope.Current.User, recordSource, fieldName, imageId);
		ULS.SendTraceTag(4580571u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "AccessServiceSoap.RetrieveImageInternal: Image Retrieved Successfully (Key={0}).", imageId);
	}

	private static void UpdateDataInternalNoCache(CommandParameter parameter, string source, KeyValuePair[] keys, KeyValuePair[] values, KeyValuePair[] oldValues, string[] fields, KeyValuePair[] queryParameters, out DataTable tempDataTable)
	{
		ListDictionary listDictionary = CreateDictionaryFromArray(values);
		ListDictionary listDictionary2 = CreateDictionaryFromArray(oldValues);
		AccessSessionState sessionState = GetSessionState(parameter);
		AccessObjectSchema objectSchema = sessionState.ObjectSchemaStore.GetObjectSchema(source);
		int num = (int)keys[0].Key;
		ULSUtilities.LogApplicationUrl(sessionState.CurrentApplication.Url);
		string[] array = values.Select((KeyValuePair item) => item.Key as string).Union(oldValues.Select((KeyValuePair item) => item.Key as string)).ToArray();
		object[] array2 = new object[array.Count()];
		object[] array3 = new object[array.Count()];
		for (int num2 = 0; num2 < array.Count(); num2++)
		{
			if (listDictionary.Contains(array[num2]) && listDictionary[array[num2]] != null)
			{
				array2[num2] = listDictionary[array[num2]];
			}
			else
			{
				array2[num2] = DBNull.Value;
			}
			if (listDictionary2.Contains(array[num2]) && listDictionary2[array[num2]] != null)
			{
				array3[num2] = listDictionary2[array[num2]];
			}
			else
			{
				array3[num2] = DBNull.Value;
			}
		}
		IEnumerable<Microsoft.Office.Access.Services.Data.FieldInfo> source2 = from info in objectSchema.GetFieldInfos(fields)
			where info.IsLookupDisplayField
			select info;
		IDictionary<string, object> queryParameters2 = CreateNameValueDictionaryFromArray(queryParameters);
		DataTable originalTable = DataProviderRedirector.UpdateNoCache(sessionState.CurrentApplication, sessionState.CurrentUser, objectSchema, num, array, source2.ToArray(), array2, array3, queryParameters2);
		tempDataTable = CreateDataTableAsRequested(originalTable, objectSchema, fields);
		ULS.SendTraceTag(4764168u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "AccessServiceSoap.UpdateData: Row updated successfully (Key={0}).", num);
	}

	private static void FixupRowInternal(CommandParameter parameter, string cacheId, int key, KeyValuePair[] values, out DataTable tempTable, out int tempTotalRowCount)
	{
		AccessSessionState sessionState = GetSessionState(parameter);
		CacheManager cacheManager = new CacheManager(sessionState);
		ULSUtilities.LogApplicationUrl(sessionState.CurrentApplication.Url);
		IDictionary<string, object> whatIfValues = CreateNameValueDictionaryFromArray(values);
		DataTable dataTable = cacheManager.FixupRow(sessionState.CurrentApplication, sessionState.CurrentUser, cacheId, key, whatIfValues);
		ULS.SendTraceTag(3700107u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.FixupRowInternal: Row fixup succeeded (ID={0}).", key);
		dataTable.TableName = "Data";
		if (dataTable.Rows.Count != 1)
		{
			ULS.SendTraceTag(3700108u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "AccessServiceSoap.FixupRowInternal: IDataProvider.fixup succeeded, but updated {0} records.", dataTable.Rows.Count);
			throw new InvalidOperationException("More or less than one record updated.");
		}
		tempTable = dataTable;
		tempTotalRowCount = 1;
	}

	private static void FixupRowInternalNoCache(CommandParameter parameter, string source, int key, KeyValuePair[] values, KeyValuePair[] queryParameters, out DataTable tempTable, out int tempTotalRowCount)
	{
		AccessSessionState sessionState = GetSessionState(parameter);
		AccessObjectSchema objectSchema = sessionState.ObjectSchemaStore.GetObjectSchema(source);
		ULSUtilities.LogApplicationUrl(sessionState.CurrentApplication.Url);
		IDictionary<string, object> whatIfValues = CreateNameValueDictionaryFromArray(values);
		IDictionary<string, object> queryParameters2 = CreateNameValueDictionaryFromArray(queryParameters);
		DataTable dataTable = DataProviderRedirector.FixupRow(sessionState.CurrentApplication, sessionState.CurrentUser, objectSchema, key, queryParameters2, whatIfValues);
		ULS.SendTraceTag(4764169u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "AccessServiceSoap.FixupRow: Row fixup succeeded (ID={0}).", key);
		dataTable.TableName = DataTableName;
		if (dataTable.Rows.Count != 1)
		{
			throw new InvalidOperationException("More or less than one record updated.");
		}
		tempTable = dataTable;
		tempTotalRowCount = 1;
	}

	private static void DeleteDataInternal(CommandParameter parameter, string cacheId, List<int> keys, out int recordsDeleted)
	{
		AccessSessionState sessionState = GetSessionState(parameter);
		CacheManager cacheManager = new CacheManager(sessionState);
		ULSUtilities.LogApplicationUrl(sessionState.CurrentApplication.Url);
		recordsDeleted = cacheManager.DeleteRows(sessionState.CurrentApplication, sessionState.CurrentUser, cacheId, keys);
	}

	private static void DeleteDataInternalNoCache(CommandParameter parameter, string source, List<int> keys, out int recordsDeleted)
	{
		AccessSessionState sessionState = GetSessionState(parameter);
		AccessObjectSchema objectSchema = sessionState.ObjectSchemaStore.GetObjectSchema(source);
		ULSUtilities.LogApplicationUrl(sessionState.CurrentApplication.Url);
		List<IDictionary> list = new List<IDictionary>();
		string name = objectSchema.Columns.First((KeyValuePair<string, Column> c) => c.Value.IsPrimaryKey).Value.Name;
		foreach (int key in keys)
		{
			IDictionary dictionary = new Dictionary<string, object>();
			dictionary.Add(name, key);
			list.Add(dictionary);
		}
		recordsDeleted = DataProviderRedirector.DeleteRows(sessionState.CurrentApplication, sessionState.CurrentUser, objectSchema, sessionState.ObjectSchemaStore, list);
		if (recordsDeleted == 0)
		{
			throw new InvalidOperationException("No records were deleted.");
		}
	}

	private static DataMacroInstance RunDataMacroInternal(CommandParameter commandParameter, string macroName, ParameterValue[] parameterValues)
	{
		AccessSessionState sessionState = GetSessionState(commandParameter);
		AccessObjectSchema objectSchema = sessionState.ObjectSchemaStore.GetObjectSchema(macroName);
		if (objectSchema == null)
		{
			ULS.SendTraceTag(3700109u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.RunDataMacroInternal: Cannot get the object schema for object {0}", macroName);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Cannot get the object schema for object {0}", new object[1] { macroName }));
		}
		List<SqlParameter> list = RetrieveProcParameters(objectSchema, ParameterDirection.Input);
		UpdateInputSqlParameterValues(macroName, list, parameterValues);
		List<SqlParameter> list2 = RetrieveProcParameters(objectSchema, ParameterDirection.Output);
		DataMacroInstance dataMacroInstance = new DataMacroInstance();
		SqlCommandScope commandScope = sessionState.CurrentApplication.GetCommandScope(UserPrivileges.Write);
		using (SecureSqlCommand secureSqlCommand = commandScope.CreateCommand())
		{
			try
			{
				secureSqlCommand.CommandType = CommandType.StoredProcedure;
				secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("Access", macroName);
				AddParametersToCommand(secureSqlCommand, list);
				AddParametersToCommand(secureSqlCommand, list2);
				secureSqlCommand.ExecuteNonQueryLogged(commandScope);
				ActionEventManager.ProcessPendingActionEvents(sessionState.CurrentApplication, sessionState.CurrentUser);
				dataMacroInstance.ReturnVars = SaveProcReturnVars(macroName, secureSqlCommand, list2, list.Count, parameterValues);
			}
			catch (SqlException exception)
			{
				AccessServerMessageIdException accessException = new AccessSqlExceptionHandler(exception).AccessException;
				ULS.SendTraceTag(3700110u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.RunDataMacroInternal: Failed to run Named Data Macro '{0}' through UI Macro.", macroName);
				throw accessException;
			}
			catch (Exception ex)
			{
				if (ex is FormatException || ex is InvalidCastException)
				{
					ULS.SendTraceTag(3700111u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.RunDataMacroInternal: Failed to run Named Data Macro '{0}' through UI Macro due to data type mismatch. {{{1}}}", macroName, ex);
					AccessException ex2 = new AccessException(AccessServerMessageId.AccessSqlException_SqlError8114);
					throw ex2;
				}
				ULS.SendExceptionTag(3700112u, ULSCat.msoulscat_ACCSRV_Data, ex, "AccessServiceSoap.RunDataMacroInternal: Failed to apply command {0} to Sql. Rolling back transaction. DataMacro: {1}", secureSqlCommand.CommandText, macroName);
				throw;
			}
			finally
			{
				secureSqlCommand?.Parameters.Clear();
			}
		}
		list.Clear();
		list2.Clear();
		return dataMacroInstance;
	}

	private static string GetConnectionStringInternal(CommandParameter commandParameter)
	{
		AccessSessionState sessionState = GetSessionState(commandParameter);
		return DataHost.GetConnectionStringForApplication(new ApplicationConfiguration(sessionState.CurrentApplication));
	}

	private static void ProcessPendingActionEventsInternal(CommandParameter commandParameter)
	{
		AccessSessionState sessionState = GetSessionState(commandParameter);
		ActionEventManager.ProcessPendingActionEvents(sessionState.CurrentApplication, sessionState.CurrentUser);
	}

	private static Recordset GetFormDefinitionAndRecordSetInternal(CommandParameter parameter, DataBoundFormXmlParser viewParser, string restriction, string sortExpression, bool includeDataSourceNames, ParameterValue[] parameterValues, out SharedDataBaseInfo databaseInfo, out string[] dataSourceNames, out bool newImageStorage)
	{
		Recordset recordset = new Recordset();
		SharedDataBaseInfo sharedDataBaseInfo = null;
		AccessSessionState sessionState = null;
		string cacheId = null;
		dataSourceNames = null;
		using (new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ADS, "GetFormDefinitionAndRecordSetInternal"))
		{
			AccessFeature accessFeature = new AccessFeature(AccessFeatureId.AccessADSNoCache);
			try
			{
				string sortField = null;
				bool sortOrderAsc = false;
				List<string> list = null;
				bool retrieveExactRowCount = false;
				sessionState = GetSessionState(parameter);
				newImageStorage = sessionState.IsNewImageStorageEnabled;
				viewParser.ObjectSchemaStore = sessionState.ObjectSchemaStore;
				string text = DataBoundFormXmlParser.ExtractFormRecordSource(viewParser, out sortField, out sortOrderAsc);
				string text2 = null;
				if (!string.IsNullOrEmpty(sortField))
				{
					text2 = string.Format(CultureInfo.InvariantCulture, DataBoundFormXmlParser.SortingExpression, new object[1] { string.Format(CultureInfo.InvariantCulture, "<Order Name=\"{0}\" Direction=\"{1}\" />", new object[2]
					{
						sortField,
						sortOrderAsc ? "Ascending" : "Descending"
					}) });
				}
				if (string.IsNullOrEmpty(sortExpression))
				{
					sortExpression = text2;
				}
				if (includeDataSourceNames)
				{
					dataSourceNames = sessionState.GetDataSourceNames();
				}
				int pageSize = viewParser.GetPageSize();
				if (pageSize > 0 && !string.IsNullOrEmpty(text))
				{
					SharedDataBaseInfo sharedDataBaseInfo2 = new SharedDataBaseInfo();
					sharedDataBaseInfo2.InitialPage = "0";
					sharedDataBaseInfo2.SelectCommand = text;
					sharedDataBaseInfo2.FetchSchema = true;
					sharedDataBaseInfo = sharedDataBaseInfo2;
					sharedDataBaseInfo.NewImageStorage = sessionState.IsNewImageStorageEnabled;
					if (restriction != null)
					{
						sharedDataBaseInfo.Restriction = restriction;
					}
					if (parameterValues != null)
					{
						sharedDataBaseInfo.ParameterValues = parameterValues;
					}
					sharedDataBaseInfo.FormatInfos = viewParser.GetFormatInfos();
					PagingInfo pagingInfo = new PagingInfo();
					pagingInfo.FirstRow = 0;
					pagingInfo.PageSize = pageSize;
					pagingInfo.UseCache = false;
					pagingInfo.SortExpression = sortExpression;
					PagingInfo pagingInfo2 = pagingInfo;
					List<string> lookups = viewParser.GetLookups();
					recordset.RelatedFieldInfos = viewParser.GetRelatedFieldInfos();
					list = viewParser.GetAllFields();
					if (lookups != null && lookups.Count > 0)
					{
						list.AddRange(lookups);
					}
					sharedDataBaseInfo.FieldNames = list.ToArray();
					if (viewParser.IsFormDatasheet())
					{
						sharedDataBaseInfo.DoNotPrefetchImages = true;
						pagingInfo2.RetrieveExactRowCount = true;
						retrieveExactRowCount = true;
					}
					FormattingUtilities.GetField getFieldCallback = (string dataSourceName, string fieldName) => sessionState.ObjectSchemaStore.GetField(dataSourceName, fieldName);
					FormattingUtilities.FixupDBInfoFormats(viewParser.Schema, sharedDataBaseInfo, getFieldCallback);
					if (sessionState.ApproximateRowCounts == null)
					{
						sessionState.SetApproximateRowCountsForAllTables();
					}
					int value = 0;
					sessionState.ApproximateRowCounts.TryGetValue(text, out value);
					DataTable tempTable = null;
					if (accessFeature.IsFeatureFlighted() && sessionState.IsNewImageStorageEnabled)
					{
						IDictionary<string, object> queryParameters = CreateDictionaryFromParameterValueArray(parameterValues);
						GetDataStateless(parameter, new FieldList(list.ToArray()), restriction, queryParameters, sortExpression, null, text, pagingInfo2.FirstRow, pagingInfo2.PageSize, retrieveExactRowCount, out tempTable, out value);
					}
					else
					{
						CacheManager cacheManager = new CacheManager(sessionState);
						CachedResultSet cachedResultSet = new CachedResultSet(text, sessionState.ObjectSchemaStore);
						cachedResultSet.SetFields(list);
						cachedResultSet.Filter = null;
						cachedResultSet.SortExpression = sortExpression;
						cachedResultSet.Restriction = restriction;
						cachedResultSet.QueryParameters = CreateDictionaryFromParameterValueArray(parameterValues);
						cachedResultSet.ClientPageSize = pageSize;
						cachedResultSet.RetrieveExactRowCount = retrieveExactRowCount;
						cachedResultSet.DoNotPrefetchImages = sharedDataBaseInfo.DoNotPrefetchImages;
						sessionState.AddResultSet(cachedResultSet, out cacheId);
						sharedDataBaseInfo.CacheId = cacheId;
						pagingInfo2.CacheId = cacheId;
						tempTable = cacheManager.GetData(sessionState.CurrentApplication, sessionState.CurrentUser, cacheId, pagingInfo2.FirstRow, pagingInfo2.PageSize, refreshData: true, retrieveImage: false, out value);
					}
					pagingInfo2.TotalRows = value;
					AccessObjectSchema objectSchema = sessionState.ObjectSchemaStore.GetObjectSchema(text);
					if (sharedDataBaseInfo.DoNotPrefetchImages)
					{
						string[] fieldNames = sharedDataBaseInfo.FieldNames;
						foreach (string text3 in fieldNames)
						{
							if (objectSchema.Columns.ContainsKey(text3) && objectSchema.Columns[text3].SqlType == SqlDbType.VarBinary)
							{
								list.Remove(text3);
							}
						}
						sharedDataBaseInfo.FieldNames = list.ToArray();
					}
					RecordsetUtilities.GetRecordSetFromDataView(new DataView(tempTable), sharedDataBaseInfo, viewParser.Schema, recordset);
					pagingInfo2.DefaultFormSortExpression = text2;
					recordset.Paging = pagingInfo2;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3700113u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "An unexpected error happened in AccessServiceSoap.GetFormDefinitionAndRecordsetInternal: {{{0}}}", ex);
				databaseInfo = sharedDataBaseInfo;
				if (!accessFeature.IsFeatureFlighted() || !sessionState.IsNewImageStorageEnabled)
				{
					sessionState.RemoveResultSet(cacheId);
				}
				throw;
			}
		}
		databaseInfo = sharedDataBaseInfo;
		return recordset;
	}

	private static string SerializeDataTable(DataTable dataTable)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		foreach (DataColumn column in dataTable.Columns)
		{
			if (column.DataType == typeof(DateTime))
			{
				column.DateTimeMode = DataSetDateTime.Unspecified;
			}
		}
		xmlTextWriter.WriteStartElement("DataTable");
		dataTable.WriteXmlSchema(xmlTextWriter);
		dataTable.WriteXml(xmlTextWriter, XmlWriteMode.DiffGram);
		xmlTextWriter.WriteEndElement();
		return stringWriter.ToString();
	}

	private static byte[] GetUIMacroJavascript(string macroName)
	{
		byte[] result = null;
		SqlCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Read);
		using (SecureSqlCommand secureSqlCommand = commandScope.CreateCommand())
		{
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, WebMethodType.GetUIMacroJavascript);
			secureSqlCommand.CommandText = SqlString.Format("SELECT [Contents] FROM {0}.[ObjectStorage] WHERE ObjectID = ( SELECT ID FROM {0}.[Objects] WHERE [ObjectName] = {1} AND ObjectTypeNumber = 103)", SqlString.Identifier("AccessSystem"), SqlString.Value(macroName));
			monitoredScopeToLogResponseData.AppendNote(secureSqlCommand);
			using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				result = sqlDataReader.GetSqlBytes(0).Buffer;
			}
		}
		return result;
	}

	private static List<SqlParameter> RetrieveProcParameters(AccessObjectSchema schema, ParameterDirection direction)
	{
		List<SqlParameter> list = new List<SqlParameter>();
		if (schema != null)
		{
			foreach (SqlParameter item in schema.Parameters.Where((SqlParameter param) => param.Direction == direction))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static void UpdateInputSqlParameterValues(string macroName, List<SqlParameter> inputParams, ParameterValue[] providedParams)
	{
		if (inputParams.Count() <= 0)
		{
			return;
		}
		for (int i = 0; i < inputParams.Count(); i++)
		{
			bool flag = false;
			string text = inputParams[i].ParameterName.Remove(0, 1);
			if (providedParams != null)
			{
				foreach (ParameterValue parameterValue in providedParams)
				{
					if (SqlIdentifierComparer.Comparer.Equals(text, parameterValue.Name))
					{
						flag = true;
						inputParams[i].Value = SqlUtil.ToNullableSqlValue(parameterValue.Value);
						break;
					}
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(3700115u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.UpdateInputSqlParameterValues - the input parameter name or sequence doesn't match");
				throw new ApplicationDesignException(AccessServerMessageId.MacroCompilationException_MissingDataMacroParameter, macroName, text);
			}
		}
	}

	private static void AddParametersToCommand(SecureSqlCommand command, List<SqlParameter> allParams)
	{
		if (allParams == null)
		{
			return;
		}
		foreach (SqlParameter allParam in allParams)
		{
			command.Parameters.Add(allParam);
		}
	}

	private static KeyValuePair[] SaveProcReturnVars(string macroName, SecureSqlCommand command, List<SqlParameter> outputParams, int numOfInputParams, ParameterValue[] paramList)
	{
		KeyValuePair[] array = null;
		if (outputParams != null && outputParams.Count > 0)
		{
			array = new KeyValuePair[paramList.Count() - numOfInputParams];
			for (int i = numOfInputParams; i < paramList.Count(); i++)
			{
				string text = "@" + paramList[i].Name;
				if (command.Parameters.Contains(text))
				{
					SqlParameter sqlParameter = command.Parameters[text];
					KeyValuePair keyValuePair = new KeyValuePair
					{
						Key = paramList[i].Value,
						Value = GetJavaScriptValue(sqlParameter.SqlDbType, sqlParameter.Value)
					};
					array[i - numOfInputParams] = keyValuePair;
					continue;
				}
				ULS.SendTraceTag(3700116u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServiceSoap.SaveProcReturnVars - the specified output parameter '{0}' does not exist", text);
				throw new ApplicationDesignException(AccessServerMessageId.MacroCompilationException_MissingDataMacroParameter, macroName, paramList[i].Name);
			}
		}
		return array;
	}

	private static string GetJavaScriptValue(SqlDbType sqlType, object value)
	{
		if (value == DBNull.Value)
		{
			return "Access.NullLiteral.Instance";
		}
		string text;
		switch (sqlType)
		{
		case SqlDbType.Int:
			text = "Integer";
			break;
		case SqlDbType.Decimal:
		case SqlDbType.Float:
			text = "Float";
			break;
		case SqlDbType.Bit:
			text = "Bit";
			value = (((bool)value) ? "true" : "false");
			break;
		case SqlDbType.Time:
		{
			DateTime date = new DateTime(1900, 1, 1).Add((TimeSpan)value);
			return ScriptDecoder.FormatTime(date);
		}
		case SqlDbType.Date:
			return ScriptDecoder.FormatDate((DateTime)value);
		case SqlDbType.DateTime2:
			return ScriptDecoder.FormatDateTime((DateTime)value);
		default:
			text = "Text";
			value = StringUtilities.CreateJavaScriptStringLiteral(Convert.ToString(value, CultureInfo.InvariantCulture));
			break;
		}
		return string.Format(CultureInfo.InvariantCulture, "new Access.{0}({1})", new object[2] { text, value });
	}

	private static ListDictionary CreateDictionaryFromArray(KeyValuePair[] array)
	{
		ListDictionary listDictionary = new ListDictionary();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair keyValuePair = array[i];
			listDictionary.Add(keyValuePair.Key, keyValuePair.Value);
		}
		return listDictionary;
	}

	private static IDictionary<string, object> CreateNameValueDictionaryFromArray(KeyValuePair[] array)
	{
		IDictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair keyValuePair = array[i];
			if (!(keyValuePair.Key is string key))
			{
				throw new ArgumentException("key is not a string");
			}
			dictionary.Add(key, keyValuePair.Value);
		}
		return dictionary;
	}

	private static IDictionary<string, object> CreateDictionaryFromParameterValueArray(ParameterValue[] array)
	{
		if (array == null)
		{
			return null;
		}
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (ParameterValue parameterValue in array)
		{
			dictionary.Add(parameterValue.Name, parameterValue.Value);
		}
		return dictionary;
	}

	private static DataTable CreateDataTableAsRequested(DataTable originalTable, AccessObjectSchema objectSchema, string[] fields)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		List<string> list = new List<string>();
		foreach (string text in fields)
		{
			Microsoft.Office.Access.Services.Data.FieldInfo fieldInfoObject = objectSchema.GetFieldInfoObject(text);
			Type typeFromSqlType = SqlUtil.GetTypeFromSqlType(fieldInfoObject.FieldType);
			if (fieldInfoObject.IsImage)
			{
				list.Add(text);
			}
			dataTable.Columns.Add(text, typeFromSqlType);
		}
		foreach (DataRow row in originalTable.Rows)
		{
			DataRow dataRow2 = dataTable.NewRow();
			foreach (DataColumn column in dataTable.Columns)
			{
				if (originalTable.Columns.Contains(column.ColumnName))
				{
					if (list.Contains(column.ColumnName) && row[column.ColumnName] == DBNull.Value)
					{
						dataRow2[column] = -1;
					}
					else
					{
						dataRow2[column] = row[column.ColumnName];
					}
				}
			}
			dataTable.Rows.Add(dataRow2);
		}
		dataTable.TableName = DataTableName;
		return dataTable;
	}

	private static CommandResult ExecuteApplicationRuntimeOperation(CommandParameter parameter, string cacheId, AccessDataServerOperation op, WebMethodType webMethodType, PCID pcidTimeAvg, PCID pcidTimeAvgBase, Guid userCookieId)
	{
		ULSUtilities.LogCacheId(cacheId);
		return ExecuteDataServerOperation(parameter, op, webMethodType, pcidTimeAvg, pcidTimeAvgBase, userCookieId, DataServerOperationType.RuntimeOperation);
	}

	public CommandResult GetNewDatabaseCollation(CommandParameter commandParameter, CollationInfo collationInfo, out string collationName, Guid userCookieId)
	{
		using (new MonitoredScope("AccessService.GetNewDatabaseCollation"))
		{
			string tempCollationName = null;
			AccessDataServerOperation op = delegate
			{
				if (!ApplicationHost.IsAccessServicesEnabled(commandParameter.RequestContext.RequestUrl.AbsoluteUri))
				{
					throw new ApplicationDesignException(AccessServerMessageId.AccessServicesDisabled);
				}
				IDatabaseServerConfiguration newDatabaseServerConfiguration = ServiceDatabase.Current.GetNewDatabaseServerConfiguration(PackageSource.ObjectModel, SqlAuthenticationMode.SqlServerAuthOrWindowsAuth, loginConfigurationNeeded: true);
				tempCollationName = ServerCollationInfo.GetServerCollationInfo(newDatabaseServerConfiguration).GetCollationName(collationInfo);
				return GetHealthScore();
			};
			CommandResult result = ExecuteDataServerOperation(commandParameter, op, WebMethodType.GetNewDatabaseCollation, PCID.AsAdsRequestTimeAvg, PCID.AsAdsRequestTimeAvgBase, userCookieId, DataServerOperationType.ApplicationDesignOperation);
			collationName = tempCollationName;
			return result;
		}
	}

	private static CreateAppResult BuildCreateAppResult(Application app)
	{
		CreateAppResult createAppResult = new CreateAppResult();
		createAppResult.ApplicationUrl = app.Url.ToString();
		createAppResult.AlternateUrl = app.AlternateUrl.ToString();
		createAppResult.Culture = app.Culture.Name;
		createAppResult.ProtocolVersion = app.Properties.Select(ApplicationProperty.ProtocolVersion);
		createAppResult.DatabaseName = app.DatabaseName;
		createAppResult.DataServerName = app.DataServerName;
		createAppResult.IsFirewallRestricted = DataConnectivityUtilities.GetSqlServerAuthMode() == SqlServerAuthMode.SQLAuthentication && DataConnectivityUtilities.GetSqlServerSKU() == SqlServerSKU.SQLAzure;
		createAppResult.IsDataConnectivitySupported = DataConnectivityUtilities.IsDataConnectivitySupported();
		createAppResult.IsSendEmailSupported = true;
		return createAppResult;
	}
}
