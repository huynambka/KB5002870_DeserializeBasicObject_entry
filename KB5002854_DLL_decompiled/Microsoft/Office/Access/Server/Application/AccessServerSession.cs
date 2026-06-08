using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Net;
using System.ServiceModel;
using System.Web;
using System.Xml;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Host;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Server.Application;

internal class AccessServerSession : ServerSession
{
	private static AccessServerLoadBalancer s_adsLoadBalancer;

	private static AccessServicesHost s_accessServerHost;

	internal static AccessServicesHost Host => s_accessServerHost;

	internal static LoadBalancer AdsLoadBalancer => s_adsLoadBalancer;

	internal new static UlsEvents StaticProxyEvents => AccessServerLoadBalancer.StaticProxyEvents;

	internal new static string StaticUserName => ((IExcelServerHost)Host).CurrentUserName;

	internal override LoadBalancer LoadBalancer => AdsLoadBalancer;

	internal string SessionId => GetSessionId();

	internal override string UserName => StaticUserName;

	internal override IExcelServerHost ServerHost => s_accessServerHost;

	internal override EncryptedConnectionMode RequireEncryptedUserConnection => s_accessServerHost.Settings.RequireEncryptedUserConnection.Value;

	protected internal override UlsEvents ProxyEvents => StaticProxyEvents;

	static AccessServerSession()
	{
		try
		{
			s_accessServerHost = AccessServicesHost.CurrentHost;
			s_adsLoadBalancer = new AccessServerLoadBalancer();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946549358u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "AccessServerSession static constructor exception: {0} [callstack: {1}].", ex.Message, ex.StackTrace.ToString());
			throw;
		}
	}

	internal AccessServerSession(ServerInfo serverInfo)
		: this(serverInfo, null)
	{
	}

	internal AccessServerSession(ServerInfo serverInfo, SessionId ecsSessionId)
		: this(serverInfo, ecsSessionId, failover: false, null)
	{
	}

	internal AccessServerSession(ServerInfo serverInfo, SessionId ecsSessionId, bool failover, string previousServerId)
		: base(serverInfo, ecsSessionId, failover, previousServerId)
	{
	}

	internal static ServerSession GetServerBySessionId(string sessionId)
	{
		return ServerSession.GetServerBySessionId(sessionId, AdsLoadBalancer);
	}

	internal void GetHealthScoreCallback(object state)
	{
		if (!base.ServerInfo.NeedAdsHealthCheck)
		{
			ULS.SendTraceTag(16783328u, UlsInformation.Wfe, ULSTraceLevel.Medium, "AccessServerSession.GetHealthScoreCallback: Healthscore for server {0} is recent. No need to request it again.", base.ServerInfo);
			return;
		}
		if (!base.ServerInfo.AcquireHealthCheckPriviliges())
		{
			ULS.SendTraceTag(16783329u, UlsInformation.Wfe, ULSTraceLevel.High, "AccessServerSession.GetHealthScoreCallback: Cannot acquire health check priviliges for server {0} [id: {1}] . Ignored.", base.LogServerUrl, base.ServerId);
			return;
		}
		try
		{
			if (!Microsoft.Office.Access.Server.Host.MossHost.HasConfigurationFile)
			{
				ULS.SendTraceTag(16783330u, UlsInformation.Wfe, ULSTraceLevel.Medium, "AccessServerSession.GetHealthScoreCallback: Client configuration not initialized.");
				return;
			}
			if (DebugManager.IsBehaviorOverridden(DebugManager.BehaviorChange.DisableAdsHealthChecks))
			{
				base.ServerInfo.StampLastReceivedResponse();
				return;
			}
			ULS.SendTraceTag(16783331u, UlsInformation.Wfe, ULSTraceLevel.Medium, "AccessServerSession.GetHealthScoreCallback: Going to get healthscore for server {0}.", base.ServerInfo);
			CommandResult commandResult = ExecuteWithSecurityContext((CommandParameter _) => GetAdsHealthScore(), null);
			ULS.SendTraceTag(16783360u, UlsInformation.Wfe, ULSTraceLevel.Medium, "AccessServerSession.GetHealthScoreCallback: Successfully obtained healthscore results '{0}' for server {1}.", commandResult, base.ServerInfo);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16783361u, UlsInformation.Wfe, ULSTraceLevel.Unexpected, "AccessServerSession.GetHealthScoreCallback: Failed to get health score for server {0} [id: {1}] due to the following unexpected exception {{{2}}}", base.LogServerUrl, base.ServerId, ex);
		}
		finally
		{
			base.ServerInfo.ReleaseHealthCheckPriviliges();
		}
	}

	public CommandResult GetAdsHealthScore()
	{
		CommandResult commandResult = null;
		TimeSpan timeSpan = TimeSpan.FromSeconds(300.0);
		IClientChannel clientChannel = null;
		try
		{
			IAccessServiceSoap accessServiceSoap = CreateAccessService(base.ServerInfo.ServerUrl);
			clientChannel = (IClientChannel)accessServiceSoap;
			clientChannel.OperationTimeout = timeSpan;
			using (Host.ProxyHost.CreateNonUserServiceContextScope())
			{
				ULS.SendTraceTag(16783362u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "AccessServerSession.GetAdsHealthScore: About to send a GetHealthScore call to server {0} [id: {1}].", base.ServerInfo.ServerUrl, base.ServerInfo.ServerId);
				commandResult = accessServiceSoap.GetHealthScore();
				ULS.SendTraceTag(16783363u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Verbose, "AccessServerSession.GetAdsHealthScore: Successfully received GetHealthScore result from server {0} [id: {1}].", base.ServerInfo.ServerUrl, base.ServerInfo.ServerId);
				return commandResult;
			}
		}
		finally
		{
			if (clientChannel != null)
			{
				ServerSession.SafeCloseChannel(clientChannel, timeSpan);
			}
		}
	}

	internal static AccessServerSession CreateNewSession()
	{
		LoadBalancer.CreateServerSessionMethod createServerSessionMethod = (ServerInfo currentServerInfo) => new AccessServerSession(currentServerInfo);
		LoadBalancer.CoreNewSessionMethod newSessionMethod = delegate(ServerSession ecsServerSessionDelegate)
		{
			AccessServerSession accessServerSession = ecsServerSessionDelegate as AccessServerSession;
			accessServerSession.OpenSession();
		};
		ServerSession serverSession = AdsLoadBalancer.ExecuteNewSessionMethod(createServerSessionMethod, newSessionMethod);
		return serverSession as AccessServerSession;
	}

	internal static AccessServerSession OpenExistingSession(string sessionId)
	{
		ServerSession serverBySessionId = ServerSession.GetServerBySessionId(sessionId, AdsLoadBalancer);
		return new AccessServerSession(serverBySessionId.ServerInfo, serverBySessionId.EcsSessionId);
	}

	internal static KeyValuePair[] CreateArrayFromDictionary(IDictionary dictionary)
	{
		int num = 0;
		KeyValuePair[] array = new KeyValuePair[dictionary.Keys.Count];
		foreach (DictionaryEntry item in dictionary)
		{
			array[num].Key = item.Key;
			array[num++].Value = item.Value;
		}
		return array;
	}

	internal CommandResult CloseSession()
	{
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.CloseSession(parameterDelegate, ApplicationCookie.GenerateCorrelationId()));
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.CloseSession, parameter, coreWebMethod);
		ULSUtilities.LogSessionId(null);
		return result;
	}

	internal CommandResult KeepAlive()
	{
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.KeepAlive(parameterDelegate, ApplicationCookie.GenerateCorrelationId()));
		return ExecuteWebMethod(WebMethodType.KeepAlive, new CommandParameter(string.Empty), coreWebMethod);
	}

	internal CommandResult OpenResultSet(string source, string restriction, IDictionary queryParameters, string sortExpression, string filterExpression, string[] aggregateExpressions, string moniker, int startRowIndex, int maximumRows, bool autoResync, out DataTable table, out object[] aggregateValues, out int totalRowCount)
	{
		string tableXml = null;
		object[] tempAggregateValues = null;
		int tempRowCount = 0;
		KeyValuePair[] queryParameterEntries = CreateArrayFromDictionary(queryParameters);
		CoreWebMethod coreWebMethod = delegate(CommandParameter parameterDelegate)
		{
			SPWeb web = SPControl.GetContextWeb(HttpContext.Current);
			ULS.SendTraceTag(897087354u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AccessServerSession.OpenResultSet: Begin: Opening Result Set: {{{0}}}.", source);
			CommandResult result2 = WithAccessService((IAccessServiceSoap accessService) => accessService.OpenResultSet(parameterDelegate, web.Url, source, restriction, queryParameterEntries, sortExpression, filterExpression, aggregateExpressions, moniker, startRowIndex, maximumRows, autoResync, out tableXml, out tempAggregateValues, out tempRowCount, ApplicationCookie.GenerateCorrelationId()));
			ULS.SendTraceTag(897087536u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AccessServerSession.OpenResultSet: End: Opening Result Set: {{{0}}}.", source);
			return result2;
		};
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.OpenResultSet, parameter, coreWebMethod);
		table = DeserializeDataTable(tableXml);
		aggregateValues = tempAggregateValues;
		totalRowCount = tempRowCount;
		return result;
	}

	internal CommandResult GetData(string moniker, int startRowIndex, int maximumRows, CacheCommands cacheCommands, string sort, string filter, out DataTable table, out object[] aggregateValues, out int totalRowCount)
	{
		string tableXml = null;
		object[] tempAggregateValues = null;
		int tempRowCount = 0;
		CoreWebMethod coreWebMethod = delegate(CommandParameter parameterDelegate)
		{
			SPWeb web = SPControl.GetContextWeb(HttpContext.Current);
			return WithAccessService((IAccessServiceSoap accessService) => accessService.GetData(parameterDelegate, web.Url, moniker, startRowIndex, maximumRows, cacheCommands, sort, filter, out tableXml, out tempAggregateValues, out tempRowCount, ApplicationCookie.GenerateCorrelationId()));
		};
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.GetData, parameter, coreWebMethod);
		table = DeserializeDataTable(tableXml);
		aggregateValues = tempAggregateValues;
		totalRowCount = tempRowCount;
		return result;
	}

	internal CommandResult InsertData(string moniker, string listName, IDictionary values, out int recordsInserted, out string macroInstanceId)
	{
		int tempRecordsInserted = 0;
		string tempDataMacroId = null;
		KeyValuePair[] valueArray = CreateArrayFromDictionary(values);
		CoreWebMethod coreWebMethod = delegate(CommandParameter parameterDelegate)
		{
			SPWeb web = SPControl.GetContextWeb(HttpContext.Current);
			return WithAccessService((IAccessServiceSoap accessService) => accessService.InsertData(parameterDelegate, web.Url, moniker, listName, valueArray, out tempRecordsInserted, out tempDataMacroId, ApplicationCookie.GenerateCorrelationId()));
		};
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.InsertData, parameter, coreWebMethod);
		recordsInserted = tempRecordsInserted;
		macroInstanceId = tempDataMacroId;
		return result;
	}

	internal CommandResult UpdateData(string moniker, string listName, IDictionary keys, IDictionary values, IDictionary oldValues, out int recordsUpdated, out string macroInstanceId)
	{
		int tempRecordsUpdated = 0;
		string tempDataMacroId = null;
		KeyValuePair[] keyArray = CreateArrayFromDictionary(keys);
		KeyValuePair[] valueArray = CreateArrayFromDictionary(values);
		KeyValuePair[] oldValueArray = CreateArrayFromDictionary(oldValues);
		CoreWebMethod coreWebMethod = delegate(CommandParameter parameterDelegate)
		{
			SPWeb web = SPControl.GetContextWeb(HttpContext.Current);
			return WithAccessService((IAccessServiceSoap accessService) => accessService.UpdateData(parameterDelegate, web.Url, moniker, listName, keyArray, valueArray, oldValueArray, out tempRecordsUpdated, out tempDataMacroId, ApplicationCookie.GenerateCorrelationId()));
		};
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.UpdateData, parameter, coreWebMethod);
		recordsUpdated = tempRecordsUpdated;
		macroInstanceId = tempDataMacroId;
		return result;
	}

	internal CommandResult DeleteData(string moniker, string listName, IDictionary keys, IDictionary oldValues, out int recordsDeleted, out string macroInstanceId)
	{
		int tempRecordsDeleted = 0;
		string tempDataMacroId = null;
		KeyValuePair[] keyArray = CreateArrayFromDictionary(keys);
		KeyValuePair[] oldValueArray = CreateArrayFromDictionary(oldValues);
		CoreWebMethod coreWebMethod = delegate(CommandParameter parameterDelegate)
		{
			SPWeb web = SPControl.GetContextWeb(HttpContext.Current);
			return WithAccessService((IAccessServiceSoap accessService) => accessService.DeleteData(parameterDelegate, web.Url, moniker, listName, keyArray, oldValueArray, out tempRecordsDeleted, out tempDataMacroId, ApplicationCookie.GenerateCorrelationId()));
		};
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.DeleteData, parameter, coreWebMethod);
		recordsDeleted = tempRecordsDeleted;
		macroInstanceId = tempDataMacroId;
		return result;
	}

	internal CommandResult UpdateCache(string moniker, int key, IDictionary values)
	{
		KeyValuePair[] valueArray = CreateArrayFromDictionary(values);
		CoreWebMethod coreWebMethod = delegate(CommandParameter parameterDelegate)
		{
			SPWeb web = SPControl.GetContextWeb(HttpContext.Current);
			return WithAccessService((IAccessServiceSoap accessService) => accessService.UpdateCache(parameterDelegate, web.Url, moniker, key, valueArray, ApplicationCookie.GenerateCorrelationId()));
		};
		return ExecuteWebMethod(WebMethodType.UpdateCache, new CommandParameter(string.Empty), coreWebMethod);
	}

	internal CommandResult FixupRow(string moniker, IDictionary keys, IDictionary values, out DataTable table)
	{
		string tableXml = null;
		KeyValuePair[] keyArray = CreateArrayFromDictionary(keys);
		KeyValuePair[] valueArray = CreateArrayFromDictionary(values);
		object[] aggregateValues;
		int totalRowCount;
		CoreWebMethod coreWebMethod = delegate(CommandParameter parameterDelegate)
		{
			SPWeb web = SPControl.GetContextWeb(HttpContext.Current);
			return WithAccessService((IAccessServiceSoap accessService) => accessService.FixupRow(parameterDelegate, web.Url, moniker, keyArray, valueArray, out tableXml, out aggregateValues, out totalRowCount, ApplicationCookie.GenerateCorrelationId()));
		};
		CommandResult result = ExecuteWebMethod(WebMethodType.FixupRow, new CommandParameter(string.Empty), coreWebMethod);
		table = DeserializeDataTable(tableXml);
		return result;
	}

	internal CommandResult GetDistinctValues(string moniker, string columnName, int maximumRows, out DataTable table)
	{
		string tableXml = null;
		CoreWebMethod coreWebMethod = delegate(CommandParameter parameterDelegate)
		{
			SPControl.GetContextWeb(HttpContext.Current);
			return WithAccessService((IAccessServiceSoap accessService) => accessService.GetDistinctValues(parameterDelegate, moniker, columnName, maximumRows, out tableXml, ApplicationCookie.GenerateCorrelationId()));
		};
		CommandResult result = ExecuteWebMethod(WebMethodType.GetDistinctValues, new CommandParameter(string.Empty), coreWebMethod);
		table = DeserializeDataTable(tableXml);
		return result;
	}

	internal CommandResult GetMacroState(string macroInstanceId, out DataMacroInstanceState instance)
	{
		DataMacroInstanceState tempInstance = null;
		CommandResult commandResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetMacroState(parameterDelegate, macroInstanceId, out tempInstance, ApplicationCookie.GenerateCorrelationId()));
		commandResult = ExecuteWebMethod(WebMethodType.GetMacroState, new CommandParameter(string.Empty), coreWebMethod);
		instance = tempInstance;
		return commandResult;
	}

	internal CommandResult RunDataMacro(string webUrl, string listName, string macroName, int itemID, KeyValuePair[] oldItemFields, KeyValuePair[] newItemFields, KeyValuePair[] macroParameters, string macroInstanceId)
	{
		CommandResult commandResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.RunDataMacro(parameterDelegate, webUrl, listName, macroName, itemID, oldItemFields, newItemFields, macroParameters, macroInstanceId, ApplicationCookie.GenerateCorrelationId()));
		return ExecuteWebMethod(WebMethodType.RunDataMacro, new CommandParameter(string.Empty), coreWebMethod);
	}

	protected override Exception ProcessFaultException(FaultException faultEx, string ecsSessionId, string webMethodTypeName, string logUserName)
	{
		if (!(faultEx is FaultException<AccessServerMessage> { Detail: var detail }))
		{
			return base.ProcessFaultException(faultEx, ecsSessionId, webMethodTypeName, logUserName);
		}
		if (detail.Id == AccessServerMessageId.RetryError)
		{
			ULS.SendTraceTag(1700933752u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Medium, "AccessServerSession.ProcessServerSessionException: received a RetryError alert from server id {0} for session id {1}", base.ServerId, ecsSessionId);
			return new RetryException(AccessServerSessionException.MakeAdsException(detail));
		}
		if (detail.Id == AccessServerMessageId.NewWorkbookSessionTimeout)
		{
			ULS.SendTraceTag(1634612835u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Medium, "AccessServerSession.ProcessSoapException session expired.");
		}
		if (detail.Id == AccessServerMessageId.GetRecordsPermissionsFailure || detail.Id == AccessServerMessageId.WriteRecordsPermissionsFailure)
		{
			return new AccessServerSessionException(detail, new UnauthorizedAccessException(faultEx.Message, faultEx));
		}
		return AccessServerSessionException.MakeAdsException(detail);
	}

	private static IAccessServiceSoap CreateAccessService(Uri serverUrl)
	{
		try
		{
			ServicePointManager.DefaultConnectionLimit = 1000;
			return Host.ProxyHost.CreateServiceChannel<IAccessServiceSoap>(serverUrl, delegateUser: true);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1664185962u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "An unexpected exception during AccessServerSession.CreateAccessService has occurred for server url: {0}, exception: {1}.", serverUrl.OriginalString, ex);
			throw new AccessServerSessionException(new AccessServerMessage(AccessServerMessageId.InternalError), ex);
		}
	}

	private static DataTable DeserializeDataTable(string tableXml)
	{
		using (new RequestMonitoredScope(AccessServicesSubsystem.Proxy, "DeserializeDataTable"))
		{
			StringReader input = new StringReader(tableXml);
			XmlReader xmlReader = XmlReader.Create(input);
			DataTable dataTable = new DataTable();
			xmlReader.Read();
			dataTable.ReadXmlSchema(xmlReader);
			dataTable.ReadXml(xmlReader);
			xmlReader.Read();
			return dataTable;
		}
	}

	private CommandResult WithAccessService(Func<IAccessServiceSoap, CommandResult> method)
	{
		using (new AutoThreadCulture(AutoThreadCulture.CultureSource.WebRegionalSettings))
		{
			IAccessServiceSoap accessServiceSoap = CreateAccessService(base.ServerInfo.ServerUrl);
			try
			{
				return method(accessServiceSoap);
			}
			finally
			{
				ServerSession.SafeCloseChannel((IClientChannel)accessServiceSoap, TimeSpan.FromMilliseconds(10000.0));
			}
		}
	}

	private CommandResult OpenSession()
	{
		CommandResult commandResult = null;
		string sessionId = null;
		CoreWebMethod coreWebMethod = delegate(CommandParameter parameterDelegate)
		{
			CommandResult commandResult2 = null;
			ExcelServerRegionalSettings currentRegionalSettings = Host.GetCurrentRegionalSettings();
			CultureCommandParameter cultureParameter = new CultureCommandParameter(currentRegionalSettings.UICulture.Name, currentRegionalSettings.DataCulture.Name, currentRegionalSettings.TimeZone);
			commandResult2 = WithAccessService((IAccessServiceSoap accessService) => accessService.OpenSession(parameterDelegate, cultureParameter, out sessionId, ApplicationCookie.GenerateCorrelationId()));
			parameterDelegate.WorkbookId = sessionId;
			return commandResult2;
		};
		CommandParameter parameter = new CommandParameter(string.Empty);
		commandResult = ExecuteWebMethod(WebMethodType.OpenWorkbook, parameter, coreWebMethod);
		ULSUtilities.LogSessionId(sessionId);
		TrySetEcsSessionId(sessionId);
		return commandResult;
	}
}
