using System;
using System.Collections.Generic;
using System.ServiceModel;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.SharedClient;

namespace Microsoft.Office.Access.Services.WebService;

[CLSCompliant(false)]
[ServiceContract(Namespace = "http://schemas.microsoft.com/office/Access/2010/11/Server/WebServices/AccessServerInternalService/")]
public interface IAccessServiceSoap
{
	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetHealthScore();

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult OpenSession(CommandParameter parameter, CultureCommandParameter cultureParameter, out string sessionId, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult CloseSession(CommandParameter parameter, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetObjectSchema(CommandParameter parameter, string source, out FieldSchema[] fieldSchemas, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetFormDefinitionAndRecordSet(CommandParameter parameter, string formName, string restriction, string sortExpression, bool includeDataSourceNames, ParameterValue[] parameterValues, out Recordset recordset, out string formDefinition, out SharedDataBaseInfo sharedDatabaseInfo, out string[] dataSourceNames, out bool newImageStorage, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetHostProperties(CommandParameter commandParameter, out IDictionary<string, string> properties, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetApplicationNotifications(CommandParameter param, HashSet<MessageSeverity> severities, out List<Notification> notifications);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult OpenResultSet(CommandParameter parameter, FieldList fields, string restriction, KeyValuePair[] queryParameters, string sortExpression, FilterInfo filter, string source, int startRowIndex, int maximumRows, bool retrieveExactRowCount, bool stateless, out string tableXml, out int totalRowCount, out string cacheId, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetData(CommandParameter parameter, string cacheId, int startRowIndex, int rowKey, int maximumRows, CacheCommands cacheCommands, string sortExpression, FilterInfo filter, out string tableXml, out object[] aggregateValues, out int totalRowCount, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult SelectDataNoCache(CommandParameter parameter, FieldList fields, string restriction, KeyValuePair[] queryParameters, string sortExpression, FilterInfo filter, string source, int startRowIndex, int maximumRows, bool refreshData, bool retrieveExactRowCount, out string tableXml, out int totalRowCount, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult InsertData(CommandParameter parameter, string cacheId, KeyValuePair[][] values, out string insertedRowsXml, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult InsertDataNoCache(CommandParameter parameter, string source, KeyValuePair[][] values, string[] fields, KeyValuePair[] queryParameters, out string insertedRowsXml, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult UpdateData(CommandParameter parameter, string cacheId, KeyValuePair[] keys, KeyValuePair[] values, KeyValuePair[] oldValues, out string updatedTableXml, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult UpdateImage(CommandParameter parameter, string recordSource, string fieldName, int imageId, byte[] newImageValue, out int newimageId, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult RetrieveImage(CommandParameter parameter, string recordSource, string fieldName, int imageId, out byte[] imageValue, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult UpdateDataNoCache(CommandParameter parameter, string source, KeyValuePair[] keys, KeyValuePair[] values, KeyValuePair[] oldValues, string[] fields, KeyValuePair[] queryParameters, out string updatedTableXml, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult FixupRow(CommandParameter parameter, string cacheId, KeyValuePair[] keys, KeyValuePair[] values, out string tableXml, out int totalRowCount, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult FixupRowNoCache(CommandParameter parameter, string source, KeyValuePair[] keys, KeyValuePair[] values, KeyValuePair[] queryParameters, out string tableXml, out int totalRowCount, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult DeleteData(CommandParameter parameter, string cacheId, KeyValuePair[] keys, KeyValuePair[] oldValues, out int recordsDeleted, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult DeleteDataNoCache(CommandParameter parameter, string source, KeyValuePair[] keys, KeyValuePair[] oldValues, out int recordsDeleted, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult DeleteAllData(CommandParameter parameter, string source, out int recordsDeleted, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetDistinctValues(CommandParameter parameter, string sourceName, string columnName, int maximumRows, FieldList fields, string restriction, string sortExpression, FilterInfo filter, KeyValuePair[] queryParameters, out string tableXml, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetAutoSumValues(CommandParameter parameter, string source, string[] autoSumFields, string[] autoSumFunctions, string restriction, out object[] values, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetSearchData(CommandParameter parameter, string source, string boundField, string primaryDisplayField, string secondaryDisplayField, string primaryLookupDisplayField, string secondaryLookupDisplayField, int maxResults, string userInput, out string tableXml, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult RunDataMacro(CommandParameter parameter, string macroName, ParameterValue[] parameterValues, out DataMacroInstance dataMacroInstance, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetUIMacroJavascript(CommandParameter parameter, string macroName, out byte[] javascript, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult CloseResultSet(CommandParameter parameter, string cacheId, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult SetOfficeAppSettings(CommandParameter parameter, string formName, string officeAppId, AppsForOfficeSettings newOfficeAppSettings, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetOfficeAppSettings(CommandParameter parameter, string formName, string officeAppIds, out AppsForOfficeSettings appsForOfficeSettings, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult InsertAppForOfficeInForm(CommandParameter parameter, string formName, InsertAppsForOfficeInfo insertAppsForOfficeInfo, out string formDefinition, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetNewDatabaseCollation(CommandParameter commandParameter, CollationInfo collation, out string collationName, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetApplicationInformation(CommandParameter commandParameter, GetApplicationInformationParameters parameters, out GetAppInfoResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetAccessObject(CommandParameter commandParameter, GetParameters parameters, out GetResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult CreateAccessObject(CommandParameter commandParameter, CreateParameters parameters, out CreateResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult RenameAccessObject(CommandParameter commandParameter, RenameParameters parameters, out RenameResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult UpdateAccessObject(CommandParameter commandParameter, UpdateParameters parameters, out UpdateResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult DeleteAccessObject(CommandParameter commandParameter, DeleteParameters parameters, out DeleteResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult SetDataMacroTracing(CommandParameter commandParameter, SetDataMacroTracingParameters parameters, out SetDataMacroTracingResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult SetObjectReadOnly(CommandParameter commandParameter, SetObjectReadOnlyParameters parameters, out SetObjectReadOnlyResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetLinkedTableInformation(CommandParameter commandParameter, GetLinkedTableInformationParameters parameters, out GetLinkedTableInformationResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult RefreshLinkedTableInformation(CommandParameter commandParameter, RefreshLinkedTableInformationParameters parameters, out RefreshLinkedTableInformationResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult ImportData(CommandParameter commandParameter, ImportDataParameters parameters, out ImportDataResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult SetDataConnectivityStatus(CommandParameter commandParameter, SetDataConnectivityStatusParameters parameters, out SetDataConnectivityStatusResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetDataConnectivityStatus(CommandParameter commandParameter, GetDataConnectivityStatusParameters parameters, out GetDataConnectivityStatusResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetDataConnectivity(CommandParameter commandParameter, GetDataConnectivityParameters parameters, out GetDataConnectivityResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetFirewallRules(CommandParameter commandParameter, GetFirewallRulesParameters parameters, out GetFirewallRulesResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult AddFirewallRule(CommandParameter commandParameter, AddFirewallRuleParameters parameters, out AddFirewallRuleResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult OpenFirewallForUser(CommandParameter commandParameter, OpenFirewallForUserParameters parameters, out AddFirewallRuleResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult DeleteFirewallRules(CommandParameter commandParameter, DeleteFirewallRulesParameters parameters, out DeleteFirewallRulesResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult CreatePackage(CommandParameter commandParameter, CreatePackageParameters parameters, out CreatePackageResult result, Guid userCookieId);

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetPackage(CommandParameter commandParameter, GetPackageParameters packageParams, out GetPackageResult result, Guid userCookieId);

	[FaultContract(typeof(DatabaseProviderMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetAvailableServer(CommandParameter commandParameter, out ServerContext serverContext, SqlAuthenticationMode authMode, PackageSource packageSource);

	[FaultContract(typeof(DatabaseProviderMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetReservedDatabase(CommandParameter commandParameter, out DatabaseContext databaseContext, SqlAuthenticationMode authMode, PackageSource packageSource);

	[FaultContract(typeof(DatabaseProviderMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult GetServerName(CommandParameter commandParameter, out string serverName, Guid serverReferenceId);

	[FaultContract(typeof(DatabaseProviderMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult ProvisionDatabase(CommandParameter commandParameter, out ProvisionedDatabaseContext provisionedDatabaseContext, DatabaseContext databaseContext, string encodedDac);

	[FaultContract(typeof(DatabaseProviderMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult UnprovisionDatabase(CommandParameter commandParameter, DatabaseContext databaseContext, bool dropLogin, DateTime? cutoffDate);

	[FaultContract(typeof(DatabaseProviderMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult RecycleDatabase(CommandParameter commandParameter, DatabaseContext databaseContext);

	[FaultContract(typeof(DatabaseProviderMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult RestoreDatabase(CommandParameter commandParameter, DatabaseContext databaseContext);

	[FaultContract(typeof(DatabaseProviderMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult ExecuteDacIncrementalUpgrade(CommandParameter commandParameter, DatabaseContext databaseContext, string loginName, string encodedDac);

	[FaultContract(typeof(DatabaseProviderMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult CopyDatabase(CommandParameter commandParameter, out ProvisionedDatabaseContext provisionedDatabaseContext, DatabaseContext originalDatabaseContext, string copyDatabaseName);

	[FaultContract(typeof(DatabaseProviderMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult CheckCopyStatus(CommandParameter commandParameter, out byte copyStatus, DatabaseContext sourceDatabase, DatabaseContext destinationDatabase);

	[FaultContract(typeof(DatabaseProviderMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult RenameDatabase(CommandParameter commandParameter, DatabaseContext databaseContext, string newDatabaseName);

	[FaultContract(typeof(DatabaseProviderMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult DatabaseExists(CommandParameter commandParameter, out bool exists, DatabaseContext databaseContext);

	[FaultContract(typeof(DatabaseProviderMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult SetReadWrite(CommandParameter commandParameter, DatabaseContext databaseContext, DatabaseReadWriteState readWrite);

	[FaultContract(typeof(DatabaseProviderMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult SetEnableDisableDatabase(CommandParameter commandParameter, DatabaseContext databaseContext, DatabaseEnableDisableState enableDisable);

	[FaultContract(typeof(DatabaseProviderMessage))]
	[OperationContract(AsyncPattern = false)]
	CommandResult UpdateDatabaseConfiguration(CommandParameter commandParameter, DatabaseContext databaseContext, string databaseSize);
}
