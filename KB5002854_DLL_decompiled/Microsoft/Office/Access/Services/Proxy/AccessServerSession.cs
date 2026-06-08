using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.ServiceModel;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Access.SharedClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Proxy;

internal class AccessServerSession : ServerSession
{
	private static Lazy<LoadBalancer> s_adsLoadBalancer;

	private static Lazy<IAccessServicesHostInstance> s_accessServerHost;

	internal static IExcelServerProxyHost ProxyHost => ApplicationHost.SessionHost as IExcelServerProxyHost;

	internal static LoadBalancer AdsLoadBalancer => s_adsLoadBalancer.Value;

	internal override LoadBalancer LoadBalancer => AdsLoadBalancer;

	internal string SessionId => GetSessionId();

	internal bool NewImageStorage { get; set; }

	internal override string UserName => ServerSession.StaticUserName;

	internal override IAccessServicesHost ServerHost => ApplicationHost.SessionHost;

	internal override EncryptedConnectionMode RequireEncryptedUserConnection => s_accessServerHost.Value.Settings.RequireEncryptedUserConnection;

	public static AccessServerSession CreateNewSession()
	{
		return CreateSession(openSession: true);
	}

	public static AccessServerSession CreateNewStatelessSession()
	{
		return CreateSession(openSession: false);
	}

	public static AccessServerSession OpenExistingSession(string sessionId)
	{
		ServerSession serverBySessionId = ServerSession.GetServerBySessionId(sessionId, AdsLoadBalancer);
		return new AccessServerSession(serverBySessionId.ServerInfo, serverBySessionId.EcsSessionId);
	}

	public static AccessServerSession CreateOrOpenExistingSession()
	{
		string text = (string)HttpContext.Current.Items["AccSrv_sessionid"];
		AccessServerSession accessServerSession = (string.IsNullOrEmpty(text) ? CreateNewSession() : OpenExistingSession(text));
		if (string.IsNullOrEmpty(text) && accessServerSession != null)
		{
			HttpContext.Current.Items["AccSrv_sessionid"] = accessServerSession.SessionId;
		}
		return accessServerSession;
	}

	static AccessServerSession()
	{
		try
		{
			s_accessServerHost = new Lazy<IAccessServicesHostInstance>(() => ApplicationHost.SessionHostInstance, LazyThreadSafetyMode.PublicationOnly);
			s_adsLoadBalancer = new Lazy<LoadBalancer>(() => new LoadBalancer(ApplicationHost.SessionHost), LazyThreadSafetyMode.PublicationOnly);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1632338u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessServerSession static constructor exception: {0} [callstack: {1}].", ex.Message, ex.StackTrace.ToString());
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

	internal CommandResult CloseSession()
	{
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.CloseSession(parameterDelegate, ApplicationCookie.GetUserCookieId()));
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.CloseSession, parameter, coreWebMethod);
		ULSUtilities.LogSessionId(null);
		return result;
	}

	internal CommandResult GetObjectSchema(string source, out FieldSchema[] fieldSchemas)
	{
		FieldSchema[] tempFieldSchemaArray = null;
		CoreWebMethod coreWebMethod = delegate(CommandParameter parameterDelegate)
		{
			ULS.SendTraceTag(1632339u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "AccessServerSession.GetObjectSchema: Begin: Get Object Schema: {{{0}}}.", source);
			CommandResult result2 = WithAccessService((IAccessServiceSoap accessService) => accessService.GetObjectSchema(parameterDelegate, source, out tempFieldSchemaArray, ApplicationCookie.GetUserCookieId()));
			ULS.SendTraceTag(1632340u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "AccessServerSession.GetObjectSchema: End: Get Object Schema: {{{0}}}.", source);
			return result2;
		};
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.GetObjectSchema, parameter, coreWebMethod);
		fieldSchemas = tempFieldSchemaArray;
		return result;
	}

	internal CommandResult GetFormDefinitionAndRecordSet(string formName, string restriction, string sortExpression, bool includeDataSourceNames, ParameterValue[] parameterValues, out Recordset recordset, out string formDefinition, out SharedDataBaseInfo sharedDatabaseInfo, out string[] dataSourceNames, out bool newImageStorage)
	{
		Recordset tempRecordset = null;
		SharedDataBaseInfo tempDataBaseInfo = null;
		string tempFormDefinition = null;
		string[] tempDataSourceNames = null;
		bool tempNewImageStorage = true;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetFormDefinitionAndRecordSet(parameterDelegate, formName, restriction, sortExpression, includeDataSourceNames, parameterValues, out tempRecordset, out tempFormDefinition, out tempDataBaseInfo, out tempDataSourceNames, out tempNewImageStorage, ApplicationCookie.GetUserCookieId()));
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.GetFormDefinitionAndRecordSet, parameter, coreWebMethod);
		recordset = tempRecordset;
		formDefinition = tempFormDefinition;
		sharedDatabaseInfo = tempDataBaseInfo;
		dataSourceNames = tempDataSourceNames;
		newImageStorage = tempNewImageStorage;
		return result;
	}

	internal CommandResult GetApplicationNotifications(HashSet<MessageSeverity> severities, out List<Notification> notifications)
	{
		List<Notification> temp = new List<Notification>();
		CommandResult result = ExecuteWebMethod(WebMethodType.GetApplicationNotifications, new CommandParameter(), (CommandParameter param) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetApplicationNotifications(param, severities, out temp)));
		notifications = temp;
		return result;
	}

	internal CommandResult GetHostProperties(out IDictionary<string, string> properties)
	{
		IDictionary<string, string> hostProperties = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetHostProperties(parameterDelegate, out hostProperties, ApplicationCookie.GetUserCookieId()));
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.GetHostProperties, parameter, coreWebMethod);
		properties = hostProperties;
		return result;
	}

	internal CommandResult OpenResultSet(string[] fields, string restriction, IDictionary queryParameters, string sortExpression, FilterInfo filter, string source, int startRowIndex, int maximumRows, bool retrieveExactRowCount, bool stateless, out DataTable table, out int totalRowCount, out string cacheId)
	{
		string tableXml = null;
		int tempRowCount = 0;
		string tempCacheId = null;
		KeyValuePair[] queryParameterEntries = CreateArrayFromDictionary(queryParameters);
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.OpenResultSet(parameterDelegate, new FieldList(fields), restriction, queryParameterEntries, sortExpression, filter, source, startRowIndex, maximumRows, retrieveExactRowCount, stateless, out tableXml, out tempRowCount, out tempCacheId, ApplicationCookie.GetUserCookieId()));
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.OpenResultSet, parameter, coreWebMethod);
		table = DeserializeDataTable(tableXml, NewImageStorage);
		totalRowCount = tempRowCount;
		cacheId = tempCacheId;
		return result;
	}

	internal CommandResult CloseResultSet(string cacheId)
	{
		using (new MonitoredScope("AccessServerSession.CloseResultSet"))
		{
			CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.CloseResultSet(parameterDelegate, cacheId, ApplicationCookie.GetUserCookieId()));
			CommandParameter parameter = new CommandParameter(string.Empty);
			return ExecuteWebMethod(WebMethodType.PartnerMethod, parameter, coreWebMethod);
		}
	}

	internal CommandResult GetData(string cacheId, int startRowIndex, int rowKey, int maximumRows, CacheCommands cacheCommands, string sort, FilterInfo filter, out DataTable table, out object[] aggregateValues, out int totalRowCount)
	{
		string tableXml = null;
		object[] tempAggregateValues = null;
		int tempRowCount = 0;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetData(parameterDelegate, cacheId, startRowIndex, rowKey, maximumRows, cacheCommands, sort, filter, out tableXml, out tempAggregateValues, out tempRowCount, ApplicationCookie.GetUserCookieId()));
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.GetData, parameter, coreWebMethod);
		table = DeserializeDataTable(tableXml, NewImageStorage);
		aggregateValues = tempAggregateValues;
		totalRowCount = tempRowCount;
		return result;
	}

	internal CommandResult SelectDataNoCache(string[] fields, string restriction, IDictionary queryParameters, string sortExpression, FilterInfo filter, string source, int startRowIndex, int maximumRows, bool refreshData, bool retrieveExactRowCount, out DataTable table, out int totalRowCount)
	{
		string tableXml = null;
		int tempRowCount = 0;
		KeyValuePair[] queryParameterEntries = CreateArrayFromDictionary(queryParameters);
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.SelectDataNoCache(parameterDelegate, new FieldList(fields), restriction, queryParameterEntries, sortExpression, filter, source, startRowIndex, maximumRows, refreshData, retrieveExactRowCount, out tableXml, out tempRowCount, ApplicationCookie.GetUserCookieId()));
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.OpenResultSet, parameter, coreWebMethod);
		table = DeserializeDataTable(tableXml, NewImageStorage);
		totalRowCount = tempRowCount;
		return result;
	}

	internal CommandResult InsertData(string cacheId, List<IDictionary> values, out DataTable insertedRows)
	{
		KeyValuePair[][] valueArray = new KeyValuePair[values.Count][];
		string tempInsertedRowsXml = null;
		for (int i = 0; i < values.Count; i++)
		{
			valueArray[i] = CreateArrayFromDictionary(values[i]);
		}
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.InsertData(parameterDelegate, cacheId, valueArray, out tempInsertedRowsXml, ApplicationCookie.GetUserCookieId()));
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.InsertData, parameter, coreWebMethod);
		insertedRows = DeserializeDataTable(tempInsertedRowsXml, NewImageStorage);
		return result;
	}

	internal CommandResult InsertDataNoCache(string source, List<IDictionary> values, string[] fields, IDictionary queryParameters, out DataTable insertedRows)
	{
		KeyValuePair[][] valueArray = new KeyValuePair[values.Count][];
		string tempInsertedRowsXml = null;
		for (int i = 0; i < values.Count; i++)
		{
			valueArray[i] = CreateArrayFromDictionary(values[i]);
		}
		KeyValuePair[] queryParameterEntries = CreateArrayFromDictionary(queryParameters);
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.InsertDataNoCache(parameterDelegate, source, valueArray, fields, queryParameterEntries, out tempInsertedRowsXml, ApplicationCookie.GetUserCookieId()));
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.InsertData, parameter, coreWebMethod);
		insertedRows = DeserializeDataTable(tempInsertedRowsXml, NewImageStorage);
		return result;
	}

	internal CommandResult UpdateData(string cacheId, IDictionary keys, IDictionary values, IDictionary oldValues, out DataTable updatedTable)
	{
		KeyValuePair[] keyArray = CreateArrayFromDictionary(keys);
		KeyValuePair[] valueArray = CreateArrayFromDictionary(values);
		KeyValuePair[] oldValueArray = CreateArrayFromDictionary(oldValues);
		string updatedTableXml = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.UpdateData(parameterDelegate, cacheId, keyArray, valueArray, oldValueArray, out updatedTableXml, ApplicationCookie.GetUserCookieId()));
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.UpdateData, parameter, coreWebMethod);
		updatedTable = DeserializeDataTable(updatedTableXml, NewImageStorage);
		return result;
	}

	internal CommandResult UpdateImage(string recordSource, string fieldName, int imageId, byte[] newImageValue, out int newimageId)
	{
		int updatedImageId = -1;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.UpdateImage(parameterDelegate, recordSource, fieldName, imageId, newImageValue, out updatedImageId, ApplicationCookie.GetUserCookieId()));
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.UpdateImage, parameter, coreWebMethod);
		newimageId = updatedImageId;
		return result;
	}

	internal CommandResult RetrieveImage(string recordSource, string fieldName, int imageId, out byte[] imageValue)
	{
		byte[] tempImage = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.RetrieveImage(parameterDelegate, recordSource, fieldName, imageId, out tempImage, ApplicationCookie.GetUserCookieId()));
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.RetrieveImage, parameter, coreWebMethod);
		imageValue = tempImage;
		return result;
	}

	internal CommandResult UpdateDataNoCache(string source, IDictionary keys, IDictionary values, IDictionary oldValues, string[] fields, IDictionary queryParameters, out DataTable updatedTable)
	{
		KeyValuePair[] keyArray = CreateArrayFromDictionary(keys);
		KeyValuePair[] valueArray = CreateArrayFromDictionary(values);
		KeyValuePair[] oldValueArray = CreateArrayFromDictionary(oldValues);
		string updatedTableXml = null;
		KeyValuePair[] queryParameterEntries = CreateArrayFromDictionary(queryParameters);
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.UpdateDataNoCache(parameterDelegate, source, keyArray, valueArray, oldValueArray, fields, queryParameterEntries, out updatedTableXml, ApplicationCookie.GetUserCookieId()));
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.UpdateData, parameter, coreWebMethod);
		updatedTable = DeserializeDataTable(updatedTableXml, NewImageStorage);
		return result;
	}

	internal CommandResult DeleteData(string cacheId, IDictionary keys, IDictionary oldValues, out int recordsDeleted)
	{
		int tempRecordsDeleted = 0;
		KeyValuePair[] keyArray = CreateArrayFromDictionary(keys);
		KeyValuePair[] oldValueArray = CreateArrayFromDictionary(oldValues);
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.DeleteData(parameterDelegate, cacheId, keyArray, oldValueArray, out tempRecordsDeleted, ApplicationCookie.GetUserCookieId()));
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.DeleteData, parameter, coreWebMethod);
		recordsDeleted = tempRecordsDeleted;
		return result;
	}

	internal CommandResult DeleteDataNoCache(string source, IDictionary keys, IDictionary oldValues, out int recordsDeleted)
	{
		int tempRecordsDeleted = 0;
		KeyValuePair[] keyArray = CreateArrayFromDictionary(keys);
		KeyValuePair[] oldValueArray = CreateArrayFromDictionary(oldValues);
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.DeleteDataNoCache(parameterDelegate, source, keyArray, oldValueArray, out tempRecordsDeleted, ApplicationCookie.GetUserCookieId()));
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.DeleteData, parameter, coreWebMethod);
		recordsDeleted = tempRecordsDeleted;
		return result;
	}

	internal CommandResult DeleteAllData(string source, out int recordsDeleted)
	{
		int tempRecordsDeleted = 0;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.DeleteAllData(parameterDelegate, source, out tempRecordsDeleted, ApplicationCookie.GetUserCookieId()));
		CommandParameter parameter = new CommandParameter(string.Empty);
		CommandResult result = ExecuteWebMethod(WebMethodType.DeleteAllData, parameter, coreWebMethod);
		recordsDeleted = tempRecordsDeleted;
		return result;
	}

	internal CommandResult FixupRow(string cacheId, IDictionary keys, IDictionary values, out DataTable table)
	{
		string tableXml = null;
		KeyValuePair[] keyArray = CreateArrayFromDictionary(keys);
		KeyValuePair[] valueArray = CreateArrayFromDictionary(values);
		int totalRowCount;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.FixupRow(parameterDelegate, cacheId, keyArray, valueArray, out tableXml, out totalRowCount, ApplicationCookie.GetUserCookieId()));
		CommandResult result = ExecuteWebMethod(WebMethodType.FixupRow, new CommandParameter(string.Empty), coreWebMethod);
		table = DeserializeDataTable(tableXml, NewImageStorage);
		return result;
	}

	internal CommandResult FixupRowNoCache(string source, IDictionary keys, IDictionary values, IDictionary queryParameters, out DataTable table)
	{
		string tableXml = null;
		KeyValuePair[] keyArray = CreateArrayFromDictionary(keys);
		KeyValuePair[] valueArray = CreateArrayFromDictionary(values);
		KeyValuePair[] queryParametersArray = CreateArrayFromDictionary(queryParameters);
		int totalRowCount;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.FixupRowNoCache(parameterDelegate, source, keyArray, valueArray, queryParametersArray, out tableXml, out totalRowCount, ApplicationCookie.GetUserCookieId()));
		CommandResult result = ExecuteWebMethod(WebMethodType.FixupRow, new CommandParameter(string.Empty), coreWebMethod);
		table = DeserializeDataTable(tableXml, NewImageStorage);
		return result;
	}

	internal CommandResult GetDistinctValues(string sourceName, string columnName, int maximumRows, string[] fields, string restriction, string sortExpression, FilterInfo filter, IDictionary queryParameters, out DataTable table)
	{
		string tableXml = null;
		KeyValuePair[] queryParameterEntries = CreateArrayFromDictionary(queryParameters);
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetDistinctValues(parameterDelegate, sourceName, columnName, maximumRows, new FieldList(fields), restriction, sortExpression, filter, queryParameterEntries, out tableXml, ApplicationCookie.GetUserCookieId()));
		CommandResult result = ExecuteWebMethod(WebMethodType.GetDistinctValues, new CommandParameter(string.Empty), coreWebMethod);
		table = DeserializeDataTable(tableXml, NewImageStorage);
		return result;
	}

	internal CommandResult RunDataMacro(string macroName, ParameterValue[] parameterValues, out DataMacroInstance dataMacroInstance)
	{
		DataMacroInstance instance = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.RunDataMacro(parameterDelegate, macroName, parameterValues, out instance, ApplicationCookie.GetUserCookieId()));
		CommandResult result = ExecuteWebMethod(WebMethodType.RunDataMacro, new CommandParameter(string.Empty), coreWebMethod);
		dataMacroInstance = instance;
		return result;
	}

	internal CommandResult GetAutoSumValues(string sourceName, string[] autoSumFields, string[] autoSumFunctions, string restriction, out object[] values)
	{
		object[] retValues = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetAutoSumValues(parameterDelegate, sourceName, autoSumFields, autoSumFunctions, restriction, out retValues, ApplicationCookie.GetUserCookieId()));
		CommandResult result = ExecuteWebMethod(WebMethodType.GetAutoSumValues, new CommandParameter(string.Empty), coreWebMethod);
		values = retValues;
		return result;
	}

	internal CommandResult GetSearchData(string sourceName, string boundField, string primaryDisplayField, string secondaryDisplayField, string primaryLookupDisplayField, string secondaryLookupDisplayField, int maxResults, string userInput, out DataTable table)
	{
		string tableXml = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetSearchData(parameterDelegate, sourceName, boundField, primaryDisplayField, secondaryDisplayField, primaryLookupDisplayField, secondaryLookupDisplayField, maxResults, userInput, out tableXml, ApplicationCookie.GetUserCookieId()));
		CommandResult result = ExecuteWebMethod(WebMethodType.GetSearchData, new CommandParameter(string.Empty), coreWebMethod);
		table = DeserializeDataTable(tableXml, NewImageStorage);
		return result;
	}

	internal CommandResult GetUIMacroJavascript(string macroName, out byte[] javascript)
	{
		byte[] retJavascript = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetUIMacroJavascript(parameterDelegate, macroName, out retJavascript, ApplicationCookie.GetUserCookieId()));
		CommandResult result = ExecuteWebMethod(WebMethodType.GetUIMacroJavascript, new CommandParameter(string.Empty), coreWebMethod);
		javascript = retJavascript;
		return result;
	}

	internal CommandResult GetOfficeAppSettings(string formName, string officeAppId, out AppsForOfficeSettings appsForOfficeSettings)
	{
		AppsForOfficeSettings tempAppsForOfficeSettings = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetOfficeAppSettings(parameterDelegate, formName, officeAppId, out tempAppsForOfficeSettings, ApplicationCookie.GetUserCookieId()));
		CommandResult result = ExecuteWebMethod(WebMethodType.GetOfficeAppSettings, new CommandParameter(string.Empty), coreWebMethod);
		appsForOfficeSettings = tempAppsForOfficeSettings;
		return result;
	}

	internal CommandResult SetOfficeAppSettings(string formName, string officeAppId, AppsForOfficeSettings newOfficeAppSettings)
	{
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.SetOfficeAppSettings(parameterDelegate, formName, officeAppId, newOfficeAppSettings, ApplicationCookie.GetUserCookieId()));
		return ExecuteWebMethod(WebMethodType.SetOfficeAppSettings, new CommandParameter(string.Empty), coreWebMethod);
	}

	internal CommandResult InsertAppForOfficeInForm(string formName, InsertAppsForOfficeInfo insertAppsForOfficeInfo, out string formDefinition)
	{
		string tempFormDefinition = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.InsertAppForOfficeInForm(parameterDelegate, formName, insertAppsForOfficeInfo, out tempFormDefinition, ApplicationCookie.GetUserCookieId()));
		CommandResult result = ExecuteWebMethod(WebMethodType.InsertAppForOfficeInForm, new CommandParameter(string.Empty), coreWebMethod);
		formDefinition = tempFormDefinition;
		return result;
	}

	internal string GetNewDatabaseCollation(CollationInfo collationInfo)
	{
		string collationName = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetNewDatabaseCollation(parameterDelegate, collationInfo, out collationName, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.GetNewDatabaseCollation, new CommandParameter(string.Empty), coreWebMethod);
		return collationName;
	}

	internal GetAppInfoResult GetApplicationInformation(GetApplicationInformationParameters parameters)
	{
		GetAppInfoResult getAppInfoResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetApplicationInformation(parameterDelegate, parameters, out getAppInfoResult, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.GetApplicationInformation, new CommandParameter(string.Empty), coreWebMethod);
		return getAppInfoResult;
	}

	internal GetResult GetAccessObject(GetParameters parameters)
	{
		GetResult getResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetAccessObject(parameterDelegate, parameters, out getResult, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.GetAccessObject, new CommandParameter(string.Empty), coreWebMethod);
		return getResult;
	}

	public CreateResult CreateAccessObject(CreateParameters parameters)
	{
		CreateResult createResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.CreateAccessObject(parameterDelegate, parameters, out createResult, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.CreateAccessObject, new CommandParameter(string.Empty), coreWebMethod);
		return createResult;
	}

	public RenameResult RenameAccessObject(RenameParameters parameters)
	{
		RenameResult renameResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.RenameAccessObject(parameterDelegate, parameters, out renameResult, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.RenameAccessObject, new CommandParameter(string.Empty), coreWebMethod);
		return renameResult;
	}

	public UpdateResult UpdateAccessObject(UpdateParameters parameters)
	{
		UpdateResult updateResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.UpdateAccessObject(parameterDelegate, parameters, out updateResult, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.UpdateAccessObject, new CommandParameter(string.Empty), coreWebMethod);
		return updateResult;
	}

	public DeleteResult DeleteAccessObject(DeleteParameters parameters)
	{
		DeleteResult deleteResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.DeleteAccessObject(parameterDelegate, parameters, out deleteResult, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.DeleteAccessObject, new CommandParameter(string.Empty), coreWebMethod);
		return deleteResult;
	}

	public CreatePackageResult CreatePackage(CreatePackageParameters parameters)
	{
		CreatePackageResult createPackageResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.CreatePackage(parameterDelegate, parameters, out createPackageResult, ApplicationCookie.GetUserCookieId()));
		CommandParameter commandParameter = new CommandParameter(string.Empty);
		commandParameter.WorkbookId = SessionId;
		commandParameter.CorrelationId = ULS.CorrelationGetVisibleID();
		ExecuteWebMethod(WebMethodType.CreatePackage, commandParameter, coreWebMethod);
		return createPackageResult;
	}

	public GetPackageResult GetPackage(GetPackageParameters parameters)
	{
		GetPackageResult getPackageResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetPackage(parameterDelegate, parameters, out getPackageResult, ApplicationCookie.GetUserCookieId()));
		CommandParameter commandParameter = new CommandParameter(string.Empty);
		commandParameter.WorkbookId = SessionId;
		ExecuteWebMethod(WebMethodType.GetPackage, commandParameter, coreWebMethod);
		return getPackageResult;
	}

	public SetDataMacroTracingResult SetDataMacroTracing(SetDataMacroTracingParameters parameters)
	{
		SetDataMacroTracingResult setDataMacroTracingResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.SetDataMacroTracing(parameterDelegate, parameters, out setDataMacroTracingResult, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.SetDataMacroTracing, new CommandParameter(string.Empty), coreWebMethod);
		return setDataMacroTracingResult;
	}

	public SetObjectReadOnlyResult SetObjectReadOnly(SetObjectReadOnlyParameters parameters)
	{
		SetObjectReadOnlyResult SetObjectReadOnlyResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.SetObjectReadOnly(parameterDelegate, parameters, out SetObjectReadOnlyResult, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.SetObjectReadOnly, new CommandParameter(string.Empty), coreWebMethod);
		return SetObjectReadOnlyResult;
	}

	public GetLinkedTableInformationResult GetLinkedTableInformation(GetLinkedTableInformationParameters parameters)
	{
		GetLinkedTableInformationResult getLinkedTableInformationResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetLinkedTableInformation(parameterDelegate, parameters, out getLinkedTableInformationResult, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.GetLinkedTableInformation, new CommandParameter(string.Empty), coreWebMethod);
		return getLinkedTableInformationResult;
	}

	public RefreshLinkedTableInformationResult RefreshLinkedTableInformation(RefreshLinkedTableInformationParameters parameters)
	{
		RefreshLinkedTableInformationResult refreshLinkedTableInformationResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.RefreshLinkedTableInformation(parameterDelegate, parameters, out refreshLinkedTableInformationResult, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.RefreshLinkedTableInformation, new CommandParameter(string.Empty), coreWebMethod);
		return refreshLinkedTableInformationResult;
	}

	public ImportDataResult ImportData(ImportDataParameters parameters)
	{
		ImportDataResult importDataResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.ImportData(parameterDelegate, parameters, out importDataResult, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.ImportData, new CommandParameter(string.Empty), coreWebMethod);
		return importDataResult;
	}

	public SetDataConnectivityStatusResult SetDataConnectivityStatus(SetDataConnectivityStatusParameters parameters)
	{
		SetDataConnectivityStatusResult setDataConnectivityStatusResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.SetDataConnectivityStatus(parameterDelegate, parameters, out setDataConnectivityStatusResult, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.SetDataConnectivityStatus, new CommandParameter(string.Empty), coreWebMethod);
		return setDataConnectivityStatusResult;
	}

	public GetDataConnectivityStatusResult GetDataConnectivityStatus(GetDataConnectivityStatusParameters parameters)
	{
		GetDataConnectivityStatusResult getDataConnectivityStatus = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetDataConnectivityStatus(parameterDelegate, parameters, out getDataConnectivityStatus, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.GetDataConnectivityStatus, new CommandParameter(string.Empty), coreWebMethod);
		return getDataConnectivityStatus;
	}

	public GetDataConnectivityResult GetDataConnectivity(GetDataConnectivityParameters parameters)
	{
		GetDataConnectivityResult getDataConnectivityResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetDataConnectivity(parameterDelegate, parameters, out getDataConnectivityResult, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.GetDataConnectivity, new CommandParameter(string.Empty), coreWebMethod);
		return getDataConnectivityResult;
	}

	public GetFirewallRulesResult GetFirewallRules(GetFirewallRulesParameters parameters)
	{
		GetFirewallRulesResult getFirewallRulesResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetFirewallRules(parameterDelegate, parameters, out getFirewallRulesResult, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.GetFirewallRules, new CommandParameter(string.Empty), coreWebMethod);
		return getFirewallRulesResult;
	}

	public AddFirewallRuleResult AddFirewallRule(AddFirewallRuleParameters parameters)
	{
		AddFirewallRuleResult addFirewallRuleResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.AddFirewallRule(parameterDelegate, parameters, out addFirewallRuleResult, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.AddFirewallRule, new CommandParameter(string.Empty), coreWebMethod);
		return addFirewallRuleResult;
	}

	public DeleteFirewallRulesResult DeleteFirewallRules(DeleteFirewallRulesParameters parameters)
	{
		DeleteFirewallRulesResult deleteFirewallRulesResult = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.DeleteFirewallRules(parameterDelegate, parameters, out deleteFirewallRulesResult, ApplicationCookie.GetUserCookieId()));
		ExecuteWebMethod(WebMethodType.DeleteFirewallRules, new CommandParameter(string.Empty), coreWebMethod);
		return deleteFirewallRulesResult;
	}

	internal static ServerContext GetAvailableServer(SqlAuthenticationMode authMode, PackageSource packageSource)
	{
		ServerContext returnData = null;
		LoadBalancer.CoreNewSessionMethod newSessionMethod = delegate(ServerSession ecsServerSessionDelegate)
		{
			AccessServerSession accessServerSession = ecsServerSessionDelegate as AccessServerSession;
			returnData = accessServerSession.GetAvailableServerInstance(authMode, packageSource);
		};
		ExecuteDatabaseProviderOperation(newSessionMethod, "AccessServerSession.GetAvailableServer");
		return returnData;
	}

	private ServerContext GetAvailableServerInstance(SqlAuthenticationMode authMode, PackageSource packageSource)
	{
		ServerContext returnData = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetAvailableServer(parameterDelegate, out returnData, authMode, packageSource));
		ExecuteWebMethod(WebMethodType.GetAvailableServer, new CommandParameter(string.Empty), coreWebMethod);
		return returnData;
	}

	internal static DatabaseContext GetReservedDatabase(SqlAuthenticationMode authMode, PackageSource packageSource)
	{
		DatabaseContext returnData = null;
		LoadBalancer.CoreNewSessionMethod newSessionMethod = delegate(ServerSession ecsServerSessionDelegate)
		{
			AccessServerSession accessServerSession = ecsServerSessionDelegate as AccessServerSession;
			returnData = accessServerSession.GetReservedDatabaseInstance(authMode, packageSource);
		};
		ExecuteDatabaseProviderOperation(newSessionMethod, "AccessServerSession.GetReservedDatabase");
		return returnData;
	}

	private DatabaseContext GetReservedDatabaseInstance(SqlAuthenticationMode authMode, PackageSource packageSource)
	{
		DatabaseContext returnData = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetReservedDatabase(parameterDelegate, out returnData, authMode, packageSource));
		ExecuteWebMethod(WebMethodType.GetReservedDatabase, new CommandParameter(string.Empty), coreWebMethod);
		return returnData;
	}

	internal static string GetServerName(Guid serverReferenceId)
	{
		string returnData = null;
		LoadBalancer.CoreNewSessionMethod newSessionMethod = delegate(ServerSession ecsServerSessionDelegate)
		{
			AccessServerSession accessServerSession = ecsServerSessionDelegate as AccessServerSession;
			returnData = accessServerSession.GetServerNameInstance(serverReferenceId);
		};
		ExecuteDatabaseProviderOperation(newSessionMethod, "AccessServerSession.GetServerName");
		return returnData;
	}

	private string GetServerNameInstance(Guid serverReferenceId)
	{
		string returnData = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.GetServerName(parameterDelegate, out returnData, serverReferenceId));
		ExecuteWebMethod(WebMethodType.GetServerName, new CommandParameter(string.Empty), coreWebMethod);
		return returnData;
	}

	internal static ProvisionedDatabaseContext ProvisionDatabase(DatabaseContext databaseContext, Stream dacStream)
	{
		ProvisionedDatabaseContext returnData = null;
		LoadBalancer.CoreNewSessionMethod newSessionMethod = delegate(ServerSession ecsServerSessionDelegate)
		{
			AccessServerSession accessServerSession = ecsServerSessionDelegate as AccessServerSession;
			returnData = accessServerSession.ProvisionDatabaseInstance(databaseContext, dacStream);
		};
		ExecuteDatabaseProviderOperation(newSessionMethod, "AccessServerSession.ProvisionDatabase");
		if (returnData != null)
		{
			if (returnData.DboCredential != null)
			{
				returnData.DboCredential.Password = returnData.Password;
			}
			if (returnData.LoginCredential != null)
			{
				returnData.LoginCredential.Password = returnData.LoginPassword;
			}
		}
		return returnData;
	}

	private ProvisionedDatabaseContext ProvisionDatabaseInstance(DatabaseContext databaseContext, Stream dacStream)
	{
		ProvisionedDatabaseContext returnData = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.ProvisionDatabase(parameterDelegate, out returnData, databaseContext, EncodeDacFromStream(dacStream)));
		ExecuteWebMethod(WebMethodType.ProvisionDatabase, new CommandParameter(string.Empty), coreWebMethod);
		return returnData;
	}

	internal static void UnprovisionDatabase(DatabaseContext databaseContext, bool dropLogin, DateTime? cutoffDate)
	{
		LoadBalancer.CoreNewSessionMethod newSessionMethod = delegate(ServerSession ecsServerSessionDelegate)
		{
			AccessServerSession accessServerSession = ecsServerSessionDelegate as AccessServerSession;
			accessServerSession.UnprovisionDatabaseInstance(databaseContext, dropLogin, cutoffDate);
		};
		ExecuteDatabaseProviderOperation(newSessionMethod, "AccessServerSession.UnprovisionDatabase");
	}

	private void UnprovisionDatabaseInstance(DatabaseContext databaseContext, bool dropLogin, DateTime? cutoffDate)
	{
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.UnprovisionDatabase(parameterDelegate, databaseContext, dropLogin, cutoffDate));
		ExecuteWebMethod(WebMethodType.UnprovisionDatabase, new CommandParameter(string.Empty), coreWebMethod);
	}

	internal static void RecycleDatabase(DatabaseContext databaseContext)
	{
		LoadBalancer.CoreNewSessionMethod newSessionMethod = delegate(ServerSession ecsServerSessionDelegate)
		{
			AccessServerSession accessServerSession = ecsServerSessionDelegate as AccessServerSession;
			accessServerSession.RecycleDatabaseInstance(databaseContext);
		};
		ExecuteDatabaseProviderOperation(newSessionMethod, "AccessServerSession.RecycleDatabase");
	}

	private void RecycleDatabaseInstance(DatabaseContext databaseContext)
	{
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.RecycleDatabase(parameterDelegate, databaseContext));
		ExecuteWebMethod(WebMethodType.RecycleDatabase, new CommandParameter(string.Empty), coreWebMethod);
	}

	internal static void RestoreDatabase(DatabaseContext databaseContext)
	{
		LoadBalancer.CoreNewSessionMethod newSessionMethod = delegate(ServerSession ecsServerSessionDelegate)
		{
			AccessServerSession accessServerSession = ecsServerSessionDelegate as AccessServerSession;
			accessServerSession.RestoreDatabaseInstance(databaseContext);
		};
		ExecuteDatabaseProviderOperation(newSessionMethod, "AccessServerSession.RestoreDatabase");
	}

	private void RestoreDatabaseInstance(DatabaseContext databaseContext)
	{
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.RestoreDatabase(parameterDelegate, databaseContext));
		ExecuteWebMethod(WebMethodType.RestoreDatabase, new CommandParameter(string.Empty), coreWebMethod);
	}

	internal static void ExecuteDacIncrementalUpgrade(DatabaseContext databaseContext, string loginName, Stream dacStream)
	{
		LoadBalancer.CoreNewSessionMethod newSessionMethod = delegate(ServerSession ecsServerSessionDelegate)
		{
			AccessServerSession accessServerSession = ecsServerSessionDelegate as AccessServerSession;
			accessServerSession.ExecuteDacIncrementalUpgradeInstance(databaseContext, loginName, dacStream);
		};
		ExecuteDatabaseProviderOperation(newSessionMethod, "AccessServerSession.ExecuteDacIncrementalUpgrade");
	}

	private void ExecuteDacIncrementalUpgradeInstance(DatabaseContext databaseContext, string loginName, Stream dacStream)
	{
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.ExecuteDacIncrementalUpgrade(parameterDelegate, databaseContext, loginName, EncodeDacFromStream(dacStream)));
		ExecuteWebMethod(WebMethodType.ExecuteDacIncrementalUpgrade, new CommandParameter(string.Empty), coreWebMethod);
	}

	internal static ProvisionedDatabaseContext CopyDatabase(DatabaseContext originalDatabaseContext, string copyDatabaseName)
	{
		ProvisionedDatabaseContext returnData = null;
		LoadBalancer.CoreNewSessionMethod newSessionMethod = delegate(ServerSession ecsServerSessionDelegate)
		{
			AccessServerSession accessServerSession = ecsServerSessionDelegate as AccessServerSession;
			returnData = accessServerSession.CopyDatabaseInstance(originalDatabaseContext, copyDatabaseName);
		};
		ExecuteDatabaseProviderOperation(newSessionMethod, "AccessServerSession.CopyDatabase");
		return returnData;
	}

	private ProvisionedDatabaseContext CopyDatabaseInstance(DatabaseContext originalDatabaseContext, string copyDatabaseName)
	{
		ProvisionedDatabaseContext returnData = null;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.CopyDatabase(parameterDelegate, out returnData, originalDatabaseContext, copyDatabaseName));
		ExecuteWebMethod(WebMethodType.CopyDatabase, new CommandParameter(string.Empty), coreWebMethod);
		return returnData;
	}

	internal static byte CheckCopyStatus(DatabaseContext sourceDatabase, DatabaseContext destinationDatabase)
	{
		byte returnData = 0;
		LoadBalancer.CoreNewSessionMethod newSessionMethod = delegate(ServerSession ecsServerSessionDelegate)
		{
			AccessServerSession accessServerSession = ecsServerSessionDelegate as AccessServerSession;
			returnData = accessServerSession.CheckCopyStatusInstance(sourceDatabase, destinationDatabase);
		};
		ExecuteDatabaseProviderOperation(newSessionMethod, "AccessServerSession.CheckCopyStatus");
		return returnData;
	}

	private byte CheckCopyStatusInstance(DatabaseContext sourceDatabase, DatabaseContext destinationDatabase)
	{
		byte returnData = 0;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.CheckCopyStatus(parameterDelegate, out returnData, sourceDatabase, destinationDatabase));
		ExecuteWebMethod(WebMethodType.CheckCopyStatus, new CommandParameter(string.Empty), coreWebMethod);
		return returnData;
	}

	internal static void RenameDatabase(DatabaseContext databaseContext, string newDatabaseName)
	{
		LoadBalancer.CoreNewSessionMethod newSessionMethod = delegate(ServerSession ecsServerSessionDelegate)
		{
			AccessServerSession accessServerSession = ecsServerSessionDelegate as AccessServerSession;
			accessServerSession.RenameDatabaseInstance(databaseContext, newDatabaseName);
		};
		ExecuteDatabaseProviderOperation(newSessionMethod, "AccessServerSession.RenameDatabase");
	}

	private void RenameDatabaseInstance(DatabaseContext databaseContext, string newDatabaseName)
	{
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.RenameDatabase(parameterDelegate, databaseContext, newDatabaseName));
		ExecuteWebMethod(WebMethodType.RenameDatabase, new CommandParameter(string.Empty), coreWebMethod);
	}

	internal static bool DatabaseExists(DatabaseContext databaseContext)
	{
		bool returnData = false;
		LoadBalancer.CoreNewSessionMethod newSessionMethod = delegate(ServerSession ecsServerSessionDelegate)
		{
			AccessServerSession accessServerSession = ecsServerSessionDelegate as AccessServerSession;
			returnData = accessServerSession.DatabaseExistsInstance(databaseContext);
		};
		ExecuteDatabaseProviderOperation(newSessionMethod, "AccessServerSession.DatabaseExists");
		return returnData;
	}

	private bool DatabaseExistsInstance(DatabaseContext databaseContext)
	{
		bool returnData = false;
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.DatabaseExists(parameterDelegate, out returnData, databaseContext));
		ExecuteWebMethod(WebMethodType.DatabaseExists, new CommandParameter(string.Empty), coreWebMethod);
		return returnData;
	}

	internal static void SetReadWrite(DatabaseContext databaseContext, DatabaseReadWriteState readWrite)
	{
		LoadBalancer.CoreNewSessionMethod newSessionMethod = delegate(ServerSession ecsServerSessionDelegate)
		{
			AccessServerSession accessServerSession = ecsServerSessionDelegate as AccessServerSession;
			accessServerSession.SetReadWriteInstance(databaseContext, readWrite);
		};
		ExecuteDatabaseProviderOperation(newSessionMethod, "AccessServerSession.SetReadWrite");
	}

	private void SetReadWriteInstance(DatabaseContext databaseContext, DatabaseReadWriteState readWrite)
	{
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.SetReadWrite(parameterDelegate, databaseContext, readWrite));
		ExecuteWebMethod(WebMethodType.SetReadWrite, new CommandParameter(string.Empty), coreWebMethod);
	}

	internal static void SetEnableDisableDatabase(DatabaseContext databaseContext, DatabaseEnableDisableState enableDisable)
	{
		LoadBalancer.CoreNewSessionMethod newSessionMethod = delegate(ServerSession ecsServerSessionDelegate)
		{
			AccessServerSession accessServerSession = ecsServerSessionDelegate as AccessServerSession;
			accessServerSession.SetEnableDisableDatabaseInstance(databaseContext, enableDisable);
		};
		ExecuteDatabaseProviderOperation(newSessionMethod, "AccessServerSession.SetEnableDisableDatabase");
	}

	private void SetEnableDisableDatabaseInstance(DatabaseContext databaseContext, DatabaseEnableDisableState enableDisable)
	{
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.SetEnableDisableDatabase(parameterDelegate, databaseContext, enableDisable));
		ExecuteWebMethod(WebMethodType.SetEnableDisableDatabase, new CommandParameter(string.Empty), coreWebMethod);
	}

	internal static void UpdateDatabaseConfiguration(DatabaseContext databaseContext, string databaseSize)
	{
		LoadBalancer.CoreNewSessionMethod newSessionMethod = delegate(ServerSession ecsServerSessionDelegate)
		{
			AccessServerSession accessServerSession = ecsServerSessionDelegate as AccessServerSession;
			accessServerSession.UpdateDatabaseConfigurationInstance(databaseContext, databaseSize);
		};
		ExecuteDatabaseProviderOperation(newSessionMethod, "AccessServerSession.UpdateDatabaseConfiguration");
	}

	private void UpdateDatabaseConfigurationInstance(DatabaseContext databaseContext, string databaseSize)
	{
		CoreWebMethod coreWebMethod = (CommandParameter parameterDelegate) => WithAccessService((IAccessServiceSoap accessService) => accessService.UpdateDatabaseConfiguration(parameterDelegate, databaseContext, databaseSize));
		ExecuteWebMethod(WebMethodType.UpdateDatabaseConfiguration, new CommandParameter(string.Empty), coreWebMethod);
	}

	private static void ExecuteDatabaseProviderOperation(LoadBalancer.CoreNewSessionMethod newSessionMethod, string monitoredScopeName)
	{
		ULS.SendTraceTag(1632353u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServerSession.ExecuteDatabaseProviderOperation: Begin DatabaseProvider {0} operation through proxy.", monitoredScopeName);
		ExecuteNewSessionMethod(newSessionMethod);
		ULS.SendTraceTag(2176029u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServerSession.ExecuteDatabaseProviderOperation: Finished DatabaseProvider {0} operation through proxy.", monitoredScopeName);
	}

	private static string EncodeDacFromStream(Stream stream)
	{
		if (stream == null)
		{
			return null;
		}
		using MemoryStream memoryStream = new MemoryStream();
		stream.CopyTo(memoryStream);
		byte[] array = memoryStream.ToArray();
		ULS.SendTraceTag(1632354u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServerSession.EncodeDacFromStream: Encoded dac stream. Size: {0}", array.Length);
		return Convert.ToBase64String(array, 0, array.Length);
	}

	internal void GetHealthScoreCallback(object state)
	{
		if (!base.ServerInfo.NeedAdsHealthCheck)
		{
			ULS.SendTraceTag(6898581u, UlsInformation.Wfe, ULSTraceLevel.Medium, "AccessServerSession.GetHealthScoreCallback: Healthscore for server {0} is recent. No need to request it again.", base.ServerInfo);
			return;
		}
		if (!base.ServerInfo.AcquireHealthCheckPriviliges())
		{
			ULS.SendTraceTag(6898582u, UlsInformation.Wfe, ULSTraceLevel.High, "AccessServerSession.GetHealthScoreCallback: Cannot acquire health check priviliges for server {0} [id: {1}] . Ignored.", base.LogServerUrl, base.ServerId);
			return;
		}
		try
		{
			if (!ApplicationHost.SessionHost.HasConfigurationFile)
			{
				ULS.SendTraceTag(6898583u, UlsInformation.Wfe, ULSTraceLevel.Medium, "AccessServerSession.GetHealthScoreCallback: Client configuration not initialized.");
				return;
			}
			if (DebugManager.IsBehaviorOverridden(DebugManager.BehaviorChange.DisableAdsHealthChecks))
			{
				base.ServerInfo.StampLastReceivedResponse();
				return;
			}
			ULS.SendTraceTag(6898584u, UlsInformation.Wfe, ULSTraceLevel.Medium, "AccessServerSession.GetHealthScoreCallback: Going to get healthscore for server {0}.", base.ServerInfo);
			CommandResult commandResult = ExecuteWithSecurityContext((CommandParameter _) => GetAdsHealthScore(), null);
			ULS.SendTraceTag(6898585u, UlsInformation.Wfe, ULSTraceLevel.Medium, "AccessServerSession.GetHealthScoreCallback: Successfully obtained healthscore results '{0}' for server {1}.", commandResult, base.ServerInfo);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6898586u, UlsInformation.Wfe, ULSTraceLevel.Unexpected, "AccessServerSession.GetHealthScoreCallback: Failed to get health score for server {0} [id: {1}] due to the following unexpected exception {{{2}}}", base.LogServerUrl, base.ServerId, ex);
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
			using (ProxyHost.CreateNonUserServiceContextScope())
			{
				ULS.SendTraceTag(1632341u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Verbose, "AccessServerSession.GetAdsHealthScore: About to send a GetHealthScore call to server {0} [id: {1}].", base.ServerInfo.ServerUrl, base.ServerInfo.ServerId);
				commandResult = accessServiceSoap.GetHealthScore();
				ULS.SendTraceTag(1632342u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Verbose, "AccessServerSession.GetAdsHealthScore: Successfully received GetHealthScore result from server {0} [id: {1}].", base.ServerInfo.ServerUrl, base.ServerInfo.ServerId);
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

	private static AccessServerSession CreateSession(bool openSession)
	{
		LoadBalancer.CoreNewSessionMethod newSessionMethod = delegate(ServerSession ecsServerSession)
		{
			if (openSession)
			{
				AccessServerSession accessServerSession = ecsServerSession as AccessServerSession;
				accessServerSession.OpenSession();
			}
		};
		return ExecuteNewSessionMethod(newSessionMethod);
	}

	private static AccessServerSession ExecuteNewSessionMethod(LoadBalancer.CoreNewSessionMethod newSessionMethod)
	{
		ServerInfo nextServer = AdsLoadBalancer.GetNextServer();
		AccessServerSession accessServerSession = new AccessServerSession(nextServer);
		newSessionMethod(accessServerSession);
		return accessServerSession;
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

	private static IAccessServiceSoap CreateAccessService(Uri serverUrl)
	{
		try
		{
			ServicePointManager.DefaultConnectionLimit = 1000;
			return ProxyHost.CreateServiceChannel<IAccessServiceSoap>(serverUrl, delegateUser: true);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1632348u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "An unexpected exception during AccessServerSession.CreateAccessService has occurred for server url: {0}, exception: {1}.", serverUrl.OriginalString, ex);
			throw new AccessServerSessionException(new AccessServerMessage(AccessServerMessageId.InternalError), ex);
		}
	}

	private static DataTable DeserializeDataTable(string tableXml, bool newImageStorage)
	{
		using (new MonitoredScopeToLogResponseData(AccessServicesSubsystem.WFEProxy, "DeserializeDataTable"))
		{
			StringReader input = new StringReader(tableXml);
			XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
			{
				CheckCharacters = false
			});
			DataTable dataTable = new DataTable();
			try
			{
				xmlReader.Read();
				dataTable.ReadXmlSchema(xmlReader);
				dataTable.ReadXml(xmlReader);
				xmlReader.Read();
				AccessFeature accessFeature = new AccessFeature(AccessFeatureId.AccessADSNoCache);
				if (accessFeature.IsFeatureFlighted() && newImageStorage)
				{
					NormalizeDataTableNewlines(dataTable);
				}
				return dataTable;
			}
			catch (XmlException ex)
			{
				ULS.SendExceptionTag(4214873u, ULSCat.msoulscat_ACCSRV_Data, ex);
				throw new AccessServerSessionException(AccessServerMessageId.InternalError, ex);
			}
		}
	}

	private static void NormalizeDataTableNewlines(DataTable dataTable)
	{
		foreach (DataRow row in dataTable.Rows)
		{
			foreach (DataColumn column in dataTable.Columns)
			{
				if (column.DataType == typeof(string))
				{
					bool readOnly = column.ReadOnly;
					if (readOnly)
					{
						column.ReadOnly = false;
					}
					object obj = row[column.ColumnName];
					if (obj != null && !Convert.IsDBNull(obj))
					{
						row[column.ColumnName] = StringUtilities.NormalizeNewlines((string)obj);
					}
					column.ReadOnly = readOnly;
				}
			}
		}
	}

	private CommandResult WithAccessService(Func<IAccessServiceSoap, CommandResult> method)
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

	private CommandResult OpenSession()
	{
		CommandResult commandResult = null;
		string sessionId = null;
		CoreWebMethod coreWebMethod = delegate(CommandParameter parameterDelegate)
		{
			CommandResult commandResult2 = null;
			ExcelServerRegionalSettings currentRegionalSettings = s_accessServerHost.Value.GetCurrentRegionalSettings();
			CultureCommandParameter cultureParameter = new CultureCommandParameter(currentRegionalSettings.UICulture.Name, currentRegionalSettings.DataCulture.Name, currentRegionalSettings.TimeZone);
			try
			{
				commandResult2 = WithAccessService((IAccessServiceSoap accessService) => accessService.OpenSession(parameterDelegate, cultureParameter, out sessionId, ApplicationCookie.GetUserCookieId()));
			}
			catch (CommunicationException ex)
			{
				if (ex.Message.Contains("System.Globalization.GregorianCalendarHelper"))
				{
					throw new AccessServerSessionException(new AccessServerMessage(AccessServerMessageId.GregorianCalendarHelperException), ex.InnerException);
				}
				throw;
			}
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
