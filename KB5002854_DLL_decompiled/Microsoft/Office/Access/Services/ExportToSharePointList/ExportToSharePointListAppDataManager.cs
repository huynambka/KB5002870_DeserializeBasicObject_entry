using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ExportToSharePointListAppDataManager : IDisposable
{
	internal delegate List<DataTableIdentifier> ParseDataTableAsList(DataTable dataTable);

	internal delegate Dictionary<string, DataRow> ParseDataTable_AsDataRowDictionary(DataTable dataTable, string keyColumn);

	private const string sqlQueryGetTableName = "SELECT * FROM [INFORMATION_SCHEMA].TABLES WHERE TABLE_TYPE='BASE TABLE'";

	private const string sqlQueryGetAccessUserTableName = "SELECT * FROM [INFORMATION_SCHEMA].TABLES WHERE TABLE_TYPE='BASE TABLE' and TABLE_SCHEMA='Access'";

	private const string sqlQueryFormatGetColumnSchema = "SELECT * FROM [INFORMATION_SCHEMA].COLUMNS where TABLE_SCHEMA = {0} and TABLE_NAME ={1}";

	private const string sqlQueryFormatGetFieldSchemaCache = "SELECT * FROM [AccessSystem].[FieldSchemaCache] INNER JOIN [AccessSystem].[Objects] ON [AccessSystem].[FieldSchemaCache].[ObjectId] = [AccessSystem].[Objects].[ID] where [AccessSystem].[Objects].[ObjectName] = {0}";

	private const string sqlQueryFormatGetTableData = "SELECT * FROM {0}.{1}";

	private const string sqlQueryFormatGetColumnConstraints = "SELECT KCU.table_name, KCU.column_name, TC.constraint_type, RC.delete_rule FROM [INFORMATION_SCHEMA].[KEY_COLUMN_USAGE] KCU LEFT JOIN [INFORMATION_SCHEMA].[TABLE_CONSTRAINTS] TC ON KCU.table_name = TC.table_name AND KCU.table_schema = TC.table_schema AND KCU.table_catalog = TC.table_catalog AND KCU.constraint_catalog = TC.constraint_catalog AND KCU.constraint_name = TC.constraint_name LEFT JOIN [INFORMATION_SCHEMA].[REFERENTIAL_CONSTRAINTS] RC ON RC.constraint_schema = TC.constraint_schema AND RC.constraint_catalog = TC.constraint_catalog AND RC.constraint_name = TC.constraint_name WHERE KCU.TABLE_SCHEMA = {0} AND KCU.TABLE_NAME = {1} AND KCU.column_name = {2} AND TC.constraint_type = 'FOREIGN KEY'";

	private const string sqlQueryFormatGetIdentityColumn = "SELECT [obj].[Name] TableName, [col].[Name] ColumnName from [sys].[objects] obj inner join [sys].[columns] col on [obj].[object_id] = [col].[object_id] where [col].[is_identity] = 1 and [obj].[object_id] = OBJECT_ID('{0}.{1}')";

	private const string sqlQueryFormatGetCalculatedColumn = "SELECT [obj].[Name] TableName, [col].[Name] ColumnName from [sys].[objects] obj inner join [sys].[columns] col on [obj].[object_id] = [col].[object_id] where [col].[is_computed] = 1 and [obj].[object_id] = OBJECT_ID('{0}.{1}')";

	private SqlDatabase m_appDatabase;

	private List<DataTableIdentifier> m_allTableIdentifiers;

	private List<DataTableIdentifier> m_userTableIdentifiers;

	private List<DataTableIdentifier> m_exportableTableIdentifiers;

	private Dictionary<string, Table> m_appTables = new Dictionary<string, Table>();

	private Dictionary<SqlString, DataTable> m_dataTableCache = new Dictionary<SqlString, DataTable>();

	internal bool DatabaseLoaded { get; private set; }

	internal SqlDatabase AppDatabase => m_appDatabase;

	internal SPAppInstance AppInstance { get; private set; }

	internal List<DataTableIdentifier> TableIdentifiers
	{
		get
		{
			if (m_allTableIdentifiers == null)
			{
				ULS.SendTraceTag(20837889u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.TableIdentifiers: Query All Table names.");
				m_allTableIdentifiers = GetDataTableIdentifierListFromSqlDatabaseTable(SqlString.Constant("SELECT * FROM [INFORMATION_SCHEMA].TABLES WHERE TABLE_TYPE='BASE TABLE'"), ParseDataTable_TableNames);
			}
			return m_allTableIdentifiers;
		}
	}

	internal List<DataTableIdentifier> AccessTableIdentifiers
	{
		get
		{
			if (m_userTableIdentifiers == null)
			{
				ULS.SendTraceTag(20837890u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.AccessTableIdentifiers: Query Access Table names.");
				m_userTableIdentifiers = GetDataTableIdentifierListFromSqlDatabaseTable(SqlString.Constant("SELECT * FROM [INFORMATION_SCHEMA].TABLES WHERE TABLE_TYPE='BASE TABLE' and TABLE_SCHEMA='Access'"), ParseDataTable_TableNames);
			}
			return m_userTableIdentifiers;
		}
	}

	internal List<DataTableIdentifier> ExportableTableIdentifiers
	{
		get
		{
			if (m_exportableTableIdentifiers == null)
			{
				m_exportableTableIdentifiers = new List<DataTableIdentifier>();
				foreach (DataTableIdentifier accessTableIdentifier in AccessTableIdentifiers)
				{
					if (IsTableMarkedAsAccessInternal(accessTableIdentifier))
					{
						ULS.SendTraceTag(21095329u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.ExportableTableIdentifiers: Table '{0}' is for Access Internal.", accessTableIdentifier.TableName);
					}
					else if (IsTableForExport(accessTableIdentifier))
					{
						ULS.SendTraceTag(21062602u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.ExportableTableIdentifiers: Table '{0}' is exportable.", accessTableIdentifier.TableName);
						m_exportableTableIdentifiers.Add(accessTableIdentifier);
					}
					else
					{
						ULS.SendTraceTag(21062603u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.ExportableTableIdentifiers: Table '{0}' is not for export.", accessTableIdentifier.TableName);
					}
				}
			}
			return m_exportableTableIdentifiers;
		}
	}

	internal ExportToSharePointListAppDataManager(ExportToSharePointListWorkItemManager workItemManager)
	{
		ULS.SendTraceTag(20837858u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager ctor: Loading Database object.");
		workItemManager.ExportPayload.LogPayload("ExportToSharePointListAppDataManager ctor");
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ExportToSharePointList-AccessAppDatabaseManager-LoadDatabase", TaggingUtilities.ReserveTag(21549338u), TaggingUtilities.ReserveTag(21549339u), TaggingUtilities.ReserveTag(21549340u), (SPLogType)0);
		DatabaseLoaded = LoadDatabase(workItemManager);
		if (DatabaseLoaded)
		{
			ULS.SendTraceTag(20837859u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager ctor: Database loaded.");
			LogDatabaseConfiguration(workItemManager);
			sPReliabilityMonitor.Success(workItemManager.MonitorProperties);
		}
		else
		{
			ULS.SendTraceTag(20837888u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListAppDataManager ctor: Failed to load database.");
			sPReliabilityMonitor.UnexpectedFailure("Unable to load Access Web App Database", workItemManager.MonitorProperties);
		}
	}

	public void Dispose()
	{
		if (m_appDatabase != null)
		{
			m_appDatabase.Dispose();
		}
	}

	private static bool IsTableMarkedAsAccessInternal(DataTableIdentifier tableIdentifier)
	{
		if (!tableIdentifier.TableName.Contains("?") && !tableIdentifier.TableSchema.Equals("AccessSystem", StringComparison.OrdinalIgnoreCase))
		{
			return string.Compare(tableIdentifier.TableName, ApplicationDatabase.TraceTableName, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return true;
	}

	private bool IsTableForExport(DataTableIdentifier tableIdentifier)
	{
		if (tableIdentifier.TableSchema.Equals("Access", StringComparison.OrdinalIgnoreCase))
		{
			if (!IsTableAccessObjectAvailable(tableIdentifier))
			{
				return !IsTableForAccessImages(tableIdentifier);
			}
			return true;
		}
		return false;
	}

	private static bool IsTableForAccessImages(DataTableIdentifier tableIdentifier)
	{
		return ImageDataProvider.IsImageTable(tableIdentifier.TableName);
	}

	internal Table GetTableAsAccessObject(DataTableIdentifier tableIdentifier)
	{
		return GetTableAsAccessObject(tableIdentifier.TableName);
	}

	internal Table GetTableAsAccessObject(string tableName)
	{
		if (!m_appTables.ContainsKey(tableName))
		{
			ULS.SendTraceTag(21062604u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.GetTable: Try to load Table '{0}' as Access Object.", tableName);
			Table value = null;
			try
			{
				Table table = new Table();
				table.Name = tableName;
				table.RefreshObjectFromSqlData(AppDatabase.ConnectionScope);
				ULS.SendTraceTag(21062605u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.GetTable: Access Object for Table '{0}' is loaded and available.", tableName);
				value = table;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21062606u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListAppDataManager.GetTable: Access Object for Table '{0}' is not available with Exception '{1}'.", tableName, ex.Message);
			}
			m_appTables[tableName] = value;
		}
		return m_appTables[tableName];
	}

	private bool IsTableAccessObjectAvailable(DataTableIdentifier tableIdentifier)
	{
		Table tableAsAccessObject = GetTableAsAccessObject(tableIdentifier);
		return tableAsAccessObject != null;
	}

	internal Dictionary<string, DataRow> GetFieldSchemaCache(DataTableIdentifier tableIdentifier)
	{
		return GetFieldSchemaCache(tableIdentifier.TableName);
	}

	internal Dictionary<string, DataRow> GetFieldSchemaCache(string tableName)
	{
		SqlString sqlQuery = SqlString.Format(SqlString.Constant("SELECT * FROM [AccessSystem].[FieldSchemaCache] INNER JOIN [AccessSystem].[Objects] ON [AccessSystem].[FieldSchemaCache].[ObjectId] = [AccessSystem].[Objects].[ID] where [AccessSystem].[Objects].[ObjectName] = {0}"), SqlString.Value(tableName));
		return GetDataRowDictionaryFromSqlDatabaseTable(sqlQuery, ParseDataTable_DataRowDictionaryForColumn, "Name");
	}

	internal Dictionary<string, DataRow> GetColumnSchema(DataTableIdentifier tableIdentifier)
	{
		return GetColumnSchema(tableIdentifier.TableSchema, tableIdentifier.TableName);
	}

	internal Dictionary<string, DataRow> GetColumnSchema(string tableSchema, string tableName)
	{
		SqlString sqlQuery = SqlString.Format(SqlString.Constant("SELECT * FROM [INFORMATION_SCHEMA].COLUMNS where TABLE_SCHEMA = {0} and TABLE_NAME ={1}"), SqlString.Value(tableSchema), SqlString.Value(tableName));
		return GetDataRowDictionaryFromSqlDatabaseTable(sqlQuery, ParseDataTable_DataRowDictionaryForColumn, "COLUMN_NAME");
	}

	internal DataTable GetTableData(DataTableIdentifier tableIdentifier)
	{
		return GetTableData(tableIdentifier.TableSchema, tableIdentifier.TableName);
	}

	internal DataTable GetTableData(string tableSchema, string tableName)
	{
		SqlString sqlString = SqlString.Format(SqlString.Constant("SELECT * FROM {0}.{1}"), SqlString.Identifier(tableSchema), SqlString.Identifier(tableName));
		ULS.SendTraceTag(20837891u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.GetTableData: Performing query '{0}' to gather data for Table '{1}.{2}'.", sqlString, tableSchema, tableName);
		return GetDataTableFromSqlDatabaseTable(sqlString);
	}

	internal bool ExistAccessTable(string tableName)
	{
		return AccessTableIdentifiers.Exists((DataTableIdentifier x) => x.TableName == tableName);
	}

	internal DataTable GetImageTableData(DataTableIdentifier tableIdentifier)
	{
		string imageTableName = ImageDataProvider.GetImageTableName(tableIdentifier.TableName);
		if (!ExistAccessTable(imageTableName))
		{
			ULS.SendTraceTag(21095330u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.GetImageTableData: ImageTable '{0}' doesn't exist for Table '{1}'.", imageTableName, tableIdentifier.TableName);
			return null;
		}
		return GetTableData(tableIdentifier.TableSchema, imageTableName);
	}

	internal DataTable GetColumnForeignKeyConstraints(DataTableIdentifier tableIdentifier, string columnName)
	{
		return GetColumnForeignKeyConstraints(tableIdentifier.TableSchema, tableIdentifier.TableName, columnName);
	}

	internal DataTable GetColumnForeignKeyConstraints(string tableSchema, string tableName, string columnName)
	{
		SqlString sqlString = SqlString.Format(SqlString.Constant("SELECT KCU.table_name, KCU.column_name, TC.constraint_type, RC.delete_rule FROM [INFORMATION_SCHEMA].[KEY_COLUMN_USAGE] KCU LEFT JOIN [INFORMATION_SCHEMA].[TABLE_CONSTRAINTS] TC ON KCU.table_name = TC.table_name AND KCU.table_schema = TC.table_schema AND KCU.table_catalog = TC.table_catalog AND KCU.constraint_catalog = TC.constraint_catalog AND KCU.constraint_name = TC.constraint_name LEFT JOIN [INFORMATION_SCHEMA].[REFERENTIAL_CONSTRAINTS] RC ON RC.constraint_schema = TC.constraint_schema AND RC.constraint_catalog = TC.constraint_catalog AND RC.constraint_name = TC.constraint_name WHERE KCU.TABLE_SCHEMA = {0} AND KCU.TABLE_NAME = {1} AND KCU.column_name = {2} AND TC.constraint_type = 'FOREIGN KEY'"), SqlString.Value(tableSchema), SqlString.Value(tableName), SqlString.Value(columnName));
		ULS.SendTraceTag(21284953u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.GetColumnForeignKeyConstraints: Performing query '{0}' to gather column foreign key constraints for Table '{1}.{2}', Column '{3}'.", sqlString, tableSchema, tableName, columnName);
		return GetDataTableFromSqlDatabaseTable(sqlString);
	}

	private bool LoadDatabase(ExportToSharePointListWorkItemManager workItemManager)
	{
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		SPWorkItem workItem = workItemManager.WorkItem;
		Guid siteId = workItem.SiteId;
		Guid itemGuid = workItem.ItemGuid;
		Guid id = workItem.Id;
		ULS.SendTraceTag(20837892u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.LoadDatabase: SiteId='{0}'; AppInstanceId='{1}'; WorkItemId='{2}'. Start", siteId, itemGuid, id);
		workItemManager.ExportPayload.LogPayload("ExportToSharePointListAppDataManager.LoadDatabase");
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.LoadAccessWebApp))
		{
			monitoredScopeToLogResponseData.UsageData.DatabaseName = workItemManager.ExportPayload.DatabaseName;
			monitoredScopeToLogResponseData.AppendNote("WorkItemId", id.ToString());
			monitoredScopeToLogResponseData.AppendNote("SiteId", siteId.ToString());
			monitoredScopeToLogResponseData.AppendNote("WebIdFromPayload", workItemManager.ExportPayload.WebId.ToString());
			monitoredScopeToLogResponseData.AppendNote("AppInstanceId", itemGuid.ToString());
			monitoredScopeToLogResponseData.AppendNote("SubsiteName", workItemManager.ExportPayload.SubsiteName);
			try
			{
				SharePointHelperMethods.TryGetSite(siteId, out var site);
				if (site == null)
				{
					ULS.SendTraceTag(20837893u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListAppDataManager.LoadDatabase: Site Doesn't exist for SiteId='{0}'; AppInstanceId='{1}'; WorkItemId='{2}'.", siteId, itemGuid, id);
					monitoredScopeToLogResponseData.AppendNote("FailedLoadSiteId", siteId.ToString());
					return false;
				}
				using (site)
				{
					SPServiceContextScope val = new SPServiceContextScope(site.GetContext());
					try
					{
						using (new RequestCache())
						{
							site.TryGetAppInstance(itemGuid, out var appInstance);
							if (appInstance == null)
							{
								ULS.SendTraceTag(20837894u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListAppDataManager.LoadDatabase: Unable to find the App. AppInstanceId='{0}'; SiteId='{1}'; WorkItemId='{2}'.", itemGuid, siteId, id);
								monitoredScopeToLogResponseData.AppendNote("FailedLoadAppInstanceId", itemGuid.ToString());
								return false;
							}
							AppInstance = appInstance;
							ULS.SendTraceTag(21804247u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.LoadDatabase: Loaded the App. AppInstanceId='{0}'; Title='{1}'; SiteId='{2}'; WorkItemId='{3}'.", AppInstance.Id, AppInstance.Title, AppInstance.SiteId, id);
							string text = string.Empty;
							Guid guid = Guid.Empty;
							int localeId = 0;
							site.TryGetWeb(appInstance, out var web);
							Guid appDatabaseServerReferenceId;
							if (web == null)
							{
								ULS.SendTraceTag(20837895u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListAppDataManager.LoadDatabase: Unable to load the web for the App. Trying webId. AppInstanceId='{0}'; AppWebId='{1}'; SiteId='{2}'; WorkItemId='{3}'.", itemGuid, workItemManager.ExportPayload.WebId, siteId, id);
								monitoredScopeToLogResponseData.AppendNote("FailedLoadAppWebAppInstanceId", itemGuid.ToString());
								SPWeb sPWebFromWebCollection = ExportToSharePointListSPObjectManager.GetSPWebFromWebCollection(site.AllWebs, workItemManager.ExportPayload.WebId);
								if (sPWebFromWebCollection == null)
								{
									ULS.SendTraceTag(22382688u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListAppDataManager.LoadDatabase: Web for App, ID '{0}' isn't found from SiteId='{1}'; AppInstanceId='{2}'; WorkItemId='{3}'.", workItemManager.ExportPayload.WebId, siteId, itemGuid, id);
									monitoredScopeToLogResponseData.AppendNote("FailedLoadAppWebId", workItemManager.ExportPayload.WebId.ToString());
									return false;
								}
								SPWeb val2 = sPWebFromWebCollection;
								try
								{
									guid = sPWebFromWebCollection.ID;
									text = sPWebFromWebCollection.AppDatabaseName;
									appDatabaseServerReferenceId = sPWebFromWebCollection.AppDatabaseServerReferenceId;
									localeId = sPWebFromWebCollection.Locale.LCID;
								}
								finally
								{
									((IDisposable)val2)?.Dispose();
								}
							}
							else
							{
								using (web)
								{
									guid = web.ID;
									text = web.AppDatabaseName;
									appDatabaseServerReferenceId = web.AppDatabaseServerReferenceId;
									localeId = web.LocaleId;
								}
							}
							if (text != workItemManager.ExportPayload.DatabaseName)
							{
								ULS.SendTraceTag(20837896u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "Database name doesn't match. Web.AppDatabaseName '{0}' vs Payload.DatabaseName '{1}'", text, workItemManager.ExportPayload.DatabaseName);
								monitoredScopeToLogResponseData.AppendNote("MismatchDatabaseNameAppInstanceId", itemGuid.ToString());
								monitoredScopeToLogResponseData.AppendNote("MismatchDatabaseNameWebDatabaseName", text);
								monitoredScopeToLogResponseData.AppendNote("MismatchDatabaseNamePayloadDatabaseName", workItemManager.ExportPayload.DatabaseName);
								return false;
							}
							if (guid != workItemManager.ExportPayload.WebId)
							{
								ULS.SendTraceTag(22382689u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "Web Id name doesn't match. Web.ID '{0}' vs Payload.WebId '{1}'", guid, workItemManager.ExportPayload.WebId);
								monitoredScopeToLogResponseData.AppendNote("MismatchWebIdAppInstanceId", itemGuid.ToString());
								monitoredScopeToLogResponseData.AppendNote("MismatchWebIdWebId", guid.ToString());
								monitoredScopeToLogResponseData.AppendNote("MismatchWebIdPayloadWebId", workItemManager.ExportPayload.WebId.ToString());
								return false;
							}
							monitoredScopeToLogResponseData.AppendNote("AppWebId", guid.ToString());
							monitoredScopeToLogResponseData.UsageData.DatabaseName = text;
							ULS.SendTraceTag(20837897u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.LoadDatabase: Creating server configuration object with Server reference id '{0}' for AppInstanceId='{1}'; SiteId='{2}'; WorkItemId='{3}'.", appDatabaseServerReferenceId, itemGuid, siteId, id);
							IDatabaseServerConfiguration databaseServerConfiguration = new DatabaseServerConfiguration(appDatabaseServerReferenceId);
							IServer server = ServerFactory.Create(databaseServerConfiguration);
							ULS.SendTraceTag(20837898u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.LoadDatabase: Creating Database object with name '{0}' for AppInstanceId='{1}'; SiteId='{2}'; WorkItemId='{3}'.", text, itemGuid, siteId, id);
							DatabaseConfiguration databaseConfiguration = new DatabaseConfiguration(databaseServerConfiguration, text, localeId);
							SqlDatabase appDatabase = (SqlDatabase)server.Databases.Get(databaseConfiguration);
							ULS.SendTraceTag(20837899u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.LoadDatabase: Complete creating Database object with name '{0}' for AppInstanceId='{1}'; SiteId='{2}'; WorkItemId='{3}'.", text, itemGuid, siteId, id);
							m_appDatabase = appDatabase;
							monitoredScopeToLogResponseData.AppendNote("ServerName", m_appDatabase.ServerName);
							return true;
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(20837900u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListAppDataManager.LoadDatabase: AppInstanceId='{0}'; SiteId='{1}'; WorkItemId='{2}'.", itemGuid, siteId, id);
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
			}
		}
		return false;
	}

	private void LogDatabaseConfiguration(ExportToSharePointListWorkItemManager workItemManager)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.LoadAccessWebApp, "DatabaseStatistics");
		try
		{
			monitoredScopeToLogResponseData.UsageData.DatabaseName = workItemManager.ExportPayload.DatabaseName;
			monitoredScopeToLogResponseData.AppendNote("AppInstanceId", workItemManager.ExportPayload.AppInstanceId.ToString());
			monitoredScopeToLogResponseData.AppendNote("SubsiteName", workItemManager.ExportPayload.SubsiteName);
			monitoredScopeToLogResponseData.AppendNote("ServerName", m_appDatabase.ServerName);
			monitoredScopeToLogResponseData.AppendNote("NumberOfTotalTables", TableIdentifiers.Count);
			monitoredScopeToLogResponseData.AppendNote("NumberOfAccessTables", AccessTableIdentifiers.Count);
			monitoredScopeToLogResponseData.AppendNote("NumberOfExportableTables", ExportableTableIdentifiers.Count);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20837901u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListAppDataManager.LogDatabaseConfiguration: Fails with Exception. AppInstanceId='{0}'; SiteId='{1}'; DatabaseName='{2}'.", workItemManager.ExportPayload.AppInstanceId.ToString(), workItemManager.ExportPayload.SiteId, workItemManager.ExportPayload.DatabaseName);
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
		}
	}

	private bool ExecuteSqlQuery(SqlString sqlQuery, ref DataTable dataTable)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.LoadAccessWebApp, "ExecuteSqlQuery");
		monitoredScopeToLogResponseData.UsageData.DatabaseName = m_appDatabase.Name;
		try
		{
			ULS.SendTraceTag(20837902u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.ExecuteSqlQuery: Executing SQL Query '{0}' for Server='{1}'; DatabaseName='{2}'.", sqlQuery, m_appDatabase.ServerName, m_appDatabase.Name);
			SecureSqlConnection connection = m_appDatabase.Connection;
			using SecureSqlCommand secureSqlCommand = connection.CreateCommand();
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = sqlQuery;
			ULS.SendTraceTag(20837903u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "ExportToSharePointListAppDataManager.ExecuteSqlQuery: Command object created to execute SQL Query '{0}' for Server='{1}'; DatabaseName='{2}'.", sqlQuery, m_appDatabase.ServerName, m_appDatabase.Name);
			using SqlDataReader reader = secureSqlCommand.ExecuteReaderLogged();
			ULS.SendTraceTag(20837904u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.ExecuteSqlQuery: Executed SQL Query '{0}' for Server='{1}'; DatabaseName='{2}'.", sqlQuery, m_appDatabase.ServerName, m_appDatabase.Name);
			dataTable.Load(reader);
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20837905u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListAppDataManager.ExecuteSqlQuery: Failed to execute command '{0}' for Server='{1}'; DatabaseName='{2}'.", sqlQuery, m_appDatabase.ServerName, m_appDatabase.Name);
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
		}
		monitoredScopeToLogResponseData.AppendNote("FailedQueryTableName", dataTable.TableName);
		monitoredScopeToLogResponseData.AppendNote("FailedQuery", sqlQuery.ToString());
		return false;
	}

	private DataTable GetDataTableFromSqlDatabaseTable(SqlString sqlQuery)
	{
		ULS.SendTraceTag(21062607u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "ExportToSharePointListAppDataManager.GetDataTableFromSqlDatabaseTable: Start to query and parse results of SQL Query '{0}' for Server='{1}'; DatabaseName='{2}'.", sqlQuery, m_appDatabase.ServerName, m_appDatabase.Name);
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		if (ExecuteSqlQuery(sqlQuery, ref dataTable))
		{
			ULS.SendTraceTag(21062608u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "ExportToSharePointListAppDataManager.GetDataTableFromSqlDatabaseTable: Returning DataTable for SQL Query '{0}' for Server='{1}'; DatabaseName='{2}'.", sqlQuery, m_appDatabase.ServerName, m_appDatabase.Name);
			return dataTable;
		}
		ULS.SendTraceTag(21062609u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListAppDataManager.GetDataTableFromSqlDatabaseTable: ExecuteSqlQuery call fails to execute SQL Query '{0}' for Server='{1}'; DatabaseName='{2}'.", sqlQuery, m_appDatabase.ServerName, m_appDatabase.Name);
		return null;
	}

	private DataTable GetCachedDataTableFromSqlDatabaseTable(SqlString sqlQuery)
	{
		if (!m_dataTableCache.ContainsKey(sqlQuery))
		{
			m_dataTableCache[sqlQuery] = GetDataTableFromSqlDatabaseTable(sqlQuery);
		}
		return m_dataTableCache[sqlQuery];
	}

	private List<DataTableIdentifier> GetDataTableIdentifierListFromSqlDatabaseTable(SqlString sqlQuery, ParseDataTableAsList parseOperation)
	{
		ULS.SendTraceTag(20837906u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "ExportToSharePointListAppDataManager.GetHashtableListFromSqlDatabaseTable: Start to query and parse results of SQL Query '{0}' for Server='{1}'; DatabaseName='{2}'.", sqlQuery, m_appDatabase.ServerName, m_appDatabase.Name);
		DataTable dataTableFromSqlDatabaseTable = GetDataTableFromSqlDatabaseTable(sqlQuery);
		ULS.SendTraceTag(20837907u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "ExportToSharePointListAppDataManager.GetHashtableListFromSqlDatabaseTable: Start to parse the DataTable from SQL Query '{0}' for Server='{1}'; DatabaseName='{2}'.", sqlQuery, m_appDatabase.ServerName, m_appDatabase.Name);
		List<DataTableIdentifier> list = parseOperation(dataTableFromSqlDatabaseTable);
		if (list != null)
		{
			ULS.SendTraceTag(20837908u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.GetHashtableListFromSqlDatabaseTable: Get '{0}' results of SQL Query '{1}' for Server='{2}'; DatabaseName='{3}'.", list.Count, sqlQuery, m_appDatabase.ServerName, m_appDatabase.Name);
		}
		else
		{
			ULS.SendTraceTag(21062610u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListAppDataManager.GetHashtableListFromSqlDatabaseTable: Null result returned for the parsing result of SQL Query '{0}' for Server='{1}'; DatabaseName='{2}'.", sqlQuery, m_appDatabase.ServerName, m_appDatabase.Name);
		}
		return list;
	}

	private List<DataTableIdentifier> ParseDataTable_TableNames(DataTable dataTable)
	{
		List<DataTableIdentifier> list = new List<DataTableIdentifier>();
		if (dataTable == null)
		{
			ULS.SendTraceTag(21062611u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListAppDataManager.ParseDataTable_TableNames: No DataTable object is passed into for the list of tables on Server '{0}', Database '{1}'", m_appDatabase.ServerName, m_appDatabase.Name);
			return list;
		}
		ULS.SendTraceTag(20837911u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.ParseDataTable_TableNames: Start to parse names for '{0}' tables on Server '{1}', Database '{2}'", dataTable.Rows, m_appDatabase.ServerName, m_appDatabase.Name);
		foreach (DataRow row in dataTable.Rows)
		{
			try
			{
				string tableSchema = (string)row[1];
				string tableName = (string)row[2];
				DataTableIdentifier item = new DataTableIdentifier(tableSchema, tableName, m_appDatabase.Name, m_appDatabase.ServerName);
				list.Add(item);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(21062612u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListAppDataManager.ParseDataTable_TableNames: Failed to parse table name and schema for Server='{0}'; DatabaseName='{1}'.", m_appDatabase.ServerName, m_appDatabase.Name);
			}
		}
		ULS.SendTraceTag(20837912u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.ParseDataTable_TableNames: Parsed '{0}' names for tables on Server '{1}', Database '{2}'", list.Count, m_appDatabase.ServerName, m_appDatabase.Name);
		return list;
	}

	private Dictionary<string, DataRow> GetDataRowDictionaryFromSqlDatabaseTable(SqlString sqlQuery, ParseDataTable_AsDataRowDictionary parseOperation, string keyColumn)
	{
		ULS.SendTraceTag(21062613u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "ExportToSharePointListAppDataManager.GetDataRowDictionaryFromSqlDatabaseTable: Start to query and parse results of SQL Query '{0}' for Server='{1}'; DatabaseName='{2}'.", sqlQuery, m_appDatabase.ServerName, m_appDatabase.Name);
		DataTable dataTableFromSqlDatabaseTable = GetDataTableFromSqlDatabaseTable(sqlQuery);
		ULS.SendTraceTag(21062614u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "ExportToSharePointListAppDataManager.GetDataRowDictionaryFromSqlDatabaseTable: Start to parse the query results of SQL Query '{0}' for Server='{1}'; DatabaseName='{2}'.", sqlQuery, m_appDatabase.ServerName, m_appDatabase.Name);
		Dictionary<string, DataRow> dictionary = parseOperation(dataTableFromSqlDatabaseTable, keyColumn);
		ULS.SendTraceTag(21062615u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.GetDataRowDictionaryFromSqlDatabaseTable: Get '{0}' results of SQL Query '{1}' for Server='{2}'; DatabaseName='{3}'.", dictionary.Count, sqlQuery, m_appDatabase.ServerName, m_appDatabase.Name);
		return dictionary;
	}

	private Dictionary<string, DataRow> ParseDataTable_DataRowDictionaryForColumn(DataTable dataTable, string keyColumnName)
	{
		Dictionary<string, DataRow> dictionary = new Dictionary<string, DataRow>();
		if (dataTable == null)
		{
			ULS.SendTraceTag(21062616u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListAppDataManager.ParseDataTable_DataRowDictionaryForColumn: No DataTable object is passed into to parse query results for Server '{0}', Database '{1}'", m_appDatabase.ServerName, m_appDatabase.Name);
			return dictionary;
		}
		if (!dataTable.Columns.Contains(keyColumnName))
		{
			ULS.SendTraceTag(21062617u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListAppDataManager.ParseDataTable_DataRowDictionaryForColumn: DataTable object doesn't have column name '{0}'. Server '{1}', Database '{2}'", keyColumnName, m_appDatabase.ServerName, m_appDatabase.Name);
			return dictionary;
		}
		ULS.SendTraceTag(21062618u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.ParseDataTable_DataRowDictionaryForColumn: Start to process '{0}' data rows for datatable. Server '{1}', Database '{2}'", dataTable.Rows.Count, m_appDatabase.ServerName, m_appDatabase.Name);
		foreach (DataRow row in dataTable.Rows)
		{
			if (row[keyColumnName].GetType() == typeof(DBNull))
			{
				ULS.SendTraceTag(21062619u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListAppDataManager.ParseDataTable_DataRowDictionaryForColumn: DataRow doesn't have value of column '{0}'. Server '{1}', Database '{2}'", keyColumnName, m_appDatabase.ServerName, m_appDatabase.Name);
				continue;
			}
			string text = (string)row[keyColumnName];
			if (dictionary.ContainsKey(text))
			{
				ULS.SendTraceTag(21062620u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListAppDataManager.ParseDataTable_DataRowDictionaryForColumn: Column '{0}' is not unique with value '{1}'. Server '{2}', Database '{3}'", keyColumnName, text, m_appDatabase.ServerName, m_appDatabase.Name);
			}
			dictionary.Add(text, row);
		}
		ULS.SendTraceTag(21062621u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.ParseDataTable_DataRowPerColumn: Collected '{0}' data rows with Key column '{1}' for a table on Server '{2}', Database '{3}'", dictionary.Count, keyColumnName, m_appDatabase.ServerName, m_appDatabase.Name);
		return dictionary;
	}

	internal static bool IsIndexColumn(DataColumn dataColumn)
	{
		if (dataColumn.AutoIncrement)
		{
			return !dataColumn.AllowDBNull;
		}
		return false;
	}

	internal bool IsIdentityColumn(DataTableIdentifier tableIdentifier, DataColumn dataColumn)
	{
		DataTable listOfIdentityColumns = GetListOfIdentityColumns(tableIdentifier);
		if (listOfIdentityColumns == null || listOfIdentityColumns.Rows.Count == 0)
		{
			ULS.SendTraceTag(21284954u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.IsIdentityColumn: There's no list of Index Columns on table '{0}'", tableIdentifier.TableName);
			return false;
		}
		IEnumerable<DataRow> source = from DataRow row in listOfIdentityColumns.Rows
			where string.Compare((string)row[0], tableIdentifier.TableName, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare((string)row[1], dataColumn.ColumnName, StringComparison.OrdinalIgnoreCase) == 0
			select row;
		if (source.Count() == 0)
		{
			return false;
		}
		if (source.Count() > 1)
		{
			ULS.SendTraceTag(21284955u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListAppDataManager.IsIdentityColumn: Found '{0}' rows, which is more than one, from the identity column list for Table '{1}', Column '{2}'.", source.Count(), tableIdentifier.TableName, dataColumn.ColumnName);
		}
		return true;
	}

	internal DataTable GetListOfIdentityColumns(DataTableIdentifier tableIdentifier)
	{
		SqlString sqlString = SqlString.Format(SqlString.Constant("SELECT [obj].[Name] TableName, [col].[Name] ColumnName from [sys].[objects] obj inner join [sys].[columns] col on [obj].[object_id] = [col].[object_id] where [col].[is_identity] = 1 and [obj].[object_id] = OBJECT_ID('{0}.{1}')"), SqlString.Identifier(tableIdentifier.TableSchema), SqlString.Identifier(tableIdentifier.TableName));
		ULS.SendTraceTag(21284956u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.GetListOfIdentityColumns: Query Cache or Performing query '{0}' to get the list of ID Columns for table '{1}'", sqlString, tableIdentifier.TableName);
		return GetCachedDataTableFromSqlDatabaseTable(sqlString);
	}

	internal bool IsComputedColumn(DataTableIdentifier tableIdentifier, DataColumn dataColumn)
	{
		DataTable listOfComputedColumns = GetListOfComputedColumns(tableIdentifier);
		if (listOfComputedColumns == null || listOfComputedColumns.Rows.Count == 0)
		{
			ULS.SendTraceTag(21337183u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.IsComputedColumn: There's no Calculated Columns for table '{0}'", tableIdentifier.TableName);
			return false;
		}
		IEnumerable<DataRow> source = from DataRow row in listOfComputedColumns.Rows
			where string.Compare((string)row[0], tableIdentifier.TableName, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare((string)row[1], dataColumn.ColumnName, StringComparison.OrdinalIgnoreCase) == 0
			select row;
		if (source.Count() == 0)
		{
			return false;
		}
		if (source.Count() > 1)
		{
			ULS.SendTraceTag(21337184u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListAppDataManager.IsComputedColumn: Found '{0}' rows, which is more than one, from the computed column list for Table '{1}', Column '{2}'.", source.Count(), tableIdentifier.TableName, dataColumn.ColumnName);
		}
		return true;
	}

	internal DataTable GetListOfComputedColumns(DataTableIdentifier tableIdentifier)
	{
		SqlString sqlString = SqlString.Format(SqlString.Constant("SELECT [obj].[Name] TableName, [col].[Name] ColumnName from [sys].[objects] obj inner join [sys].[columns] col on [obj].[object_id] = [col].[object_id] where [col].[is_computed] = 1 and [obj].[object_id] = OBJECT_ID('{0}.{1}')"), SqlString.Identifier(tableIdentifier.TableSchema), SqlString.Identifier(tableIdentifier.TableName));
		ULS.SendTraceTag(21337185u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListAppDataManager.GetListOfCalculatedColumns: Query Cache or Performing query '{0}' to get the list of calculated column for table '{1}'", sqlString, tableIdentifier.TableName);
		return GetCachedDataTableFromSqlDatabaseTable(sqlString);
	}
}
