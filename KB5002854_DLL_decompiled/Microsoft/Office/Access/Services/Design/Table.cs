using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.DataServer.WebService;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.DataMacros;
using Microsoft.Office.Access.Services.Design.Logic;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Design.Tables;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.SharedClient;
using Microsoft.Office.Access.SharedClient.Logic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design;

[DataContract]
public class Table : AccessObject
{
	internal const uint MaxNumberOfColumns = 255u;

	private Dictionary<string, AccessConstraint> m_constraints;

	private Dictionary<string, Column> m_columns;

	private Dictionary<string, string> m_mapCsdlToAxlColumn;

	private ExtendedAttributes m_extendedAttributes = new ExtendedAttributes();

	private IEnumerable<ObjectSourceInfo> m_supportingObjects;

	private IEnumerable<SqlString> m_nameFixupScripts;

	private string m_csdlName;

	private TableObjectSources m_sources = new TableObjectSources();

	internal Key PrimaryKey;

	public string CsdlName
	{
		get
		{
			if (string.IsNullOrEmpty(m_csdlName))
			{
				m_csdlName = AccessObject.MakeValidCsdlName(base.Name);
			}
			return m_csdlName;
		}
	}

	protected override IEnumerable<ObjectSourceInfo> SupportingObjects => m_supportingObjects;

	internal TableObjectSources Sources => m_sources;

	internal IDictionary<string, string> CsdlToAxlColumn => m_mapCsdlToAxlColumn;

	[DataMember]
	public IDictionary<string, Column> Columns
	{
		get
		{
			if (m_columns == null)
			{
				m_columns = new Dictionary<string, Column>(SqlIdentifierComparer.Comparer);
			}
			return m_columns;
		}
	}

	internal IDictionary<string, AccessConstraint> Constraints
	{
		get
		{
			if (m_constraints == null)
			{
				m_constraints = new Dictionary<string, AccessConstraint>();
			}
			return m_constraints;
		}
	}

	internal ExtendedAttributes ExtendedAttributes => m_extendedAttributes;

	public Table()
		: base(InternalType.SqlObject)
	{
		base.ObjectTypeDescription = SqlSourceType.Table;
		m_mapCsdlToAxlColumn = new Dictionary<string, string>(SqlIdentifierComparer.Comparer);
	}

	internal string GetCsdlColumnName(string baseName)
	{
		string text = AccessObject.MakeValidCsdlName(baseName);
		uint num = 0u;
		while (CsdlToAxlColumn.ContainsKey(text))
		{
			text = AccessObject.MakeValidCsdlName(baseName);
			string text2 = text;
			uint num2 = ++num;
			text = text2 + num2.ToString(CultureInfo.InvariantCulture);
		}
		return text;
	}

	internal static void AddDataMacroToTableDefinition(XElement tableDefinition, XElement macroDefinition)
	{
		DataMacroEventType eventTypeFromDataMacro = GetEventTypeFromDataMacro(macroDefinition);
		XElement eventDataMacro = GetEventDataMacro(tableDefinition, eventTypeFromDataMacro);
		if (eventDataMacro != null)
		{
			eventDataMacro.ReplaceWith(macroDefinition);
			return;
		}
		XElement xElement = tableDefinition.Descendants(TableDefinition.EntityTypeElement).Single();
		xElement.Add(new XElement(TableDefinition.AxlEventDataMacroElement, macroDefinition));
	}

	internal static void AddCheckConstraintToTableDefinition(XElement tableDefinition, XElement ruleStatement)
	{
		XElement xElement = tableDefinition.Descendants(TableDefinition.EntityTypeElement).Single();
		xElement.Add(ruleStatement);
	}

	internal static bool TryGetDataMacroDefinition(XElement tableDefinition, DataMacroEventType eventType, out XElement eventDataMacro)
	{
		eventDataMacro = GetEventDataMacro(tableDefinition, eventType);
		if (!IsEventDataMacroElementEmpty(eventDataMacro))
		{
			return true;
		}
		eventDataMacro = null;
		return false;
	}

	internal static void DeleteDataMacroDefinition(XElement tableDefinition, DataMacroEventType eventType)
	{
		XElement eventDataMacro = GetEventDataMacro(tableDefinition, eventType);
		if (!IsEventDataMacroElementEmpty(eventDataMacro))
		{
			XElement content = CreateEmptyEventDataMacroElement(eventType);
			eventDataMacro.ReplaceWith(content);
		}
	}

	internal void AddColumn(string name, Column column)
	{
		Columns.Add(name, column);
		CsdlToAxlColumn[column.GetCsdlName(this)] = column.Name;
	}

	internal List<Column> GetPrimaryKeyColumns()
	{
		List<Column> list = new List<Column>();
		foreach (string key in PrimaryKey.KeyColumns.Keys)
		{
			list.Add(Columns[key]);
		}
		return list;
	}

	internal static string ComposePrimaryKeyName(string tableName)
	{
		return "PK_" + tableName.Substring(0, Math.Min(tableName.Length, 61));
	}

	internal void CreateTableFromSqlData(SecureSqlConnection connection)
	{
		try
		{
			using DataSet dataSet = new DataSet();
			dataSet.Locale = CultureInfo.InvariantCulture;
			using (SecureSqlCommand secureSqlCommand = connection.CreateCommand())
			{
				secureSqlCommand.CommandType = CommandType.StoredProcedure;
				secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "GetUserTableSchema");
				secureSqlCommand.Parameters.Add("@tableName", SqlDbType.NVarChar, 128).Value = base.Name;
				secureSqlCommand.FillLogged(dataSet);
			}
			InitializePropertiesFromSqlDataRow(dataSet.Tables[0].Rows[0]);
			foreach (DataRow row in dataSet.Tables[1].Rows)
			{
				Column column = new Column(row, SqlSourceType.Table, validateProperties: true, new ValidateAccessCsdl());
				Columns.Add(column.Name, column);
				if (column.IsPrimaryKey)
				{
					if (PrimaryKey == null)
					{
						PrimaryKey = new Key(ComposePrimaryKeyName(base.Name));
						Constraints.Add(PrimaryKey.Name, PrimaryKey);
					}
					PrimaryKey.KeyColumns.Add(column.Name, column.Name);
				}
				if (string.IsNullOrEmpty(column.Properties.Format))
				{
					column.Properties.SetDefaultFormatFromSqlType(column.SqlType);
				}
			}
		}
		catch (Exception ex)
		{
			if (!(ex is SqlException))
			{
				ULS.SendExceptionTag(669896u, ULSCat.msoulscat_ACCSRV_Publish, ex);
			}
			throw;
		}
	}

	internal void UpdateDefinition(SecureSqlConnection connection, SqlTransaction transaction, params DataMacro[] changedEventDataMacros)
	{
		ULS.SendTraceTag(836686u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "Table.UpdateDefinition: Updating Table definition for {0}.", base.Name);
		CsdlWriter csdlWriter = new CsdlWriter();
		Definition = csdlWriter.GetTableDefinition(this);
		foreach (DataMacro dataMacro in changedEventDataMacros)
		{
			if (dataMacro != null && !string.IsNullOrEmpty(dataMacro.Definition))
			{
				Definition = CsdlWriter.UpdateDataMacroVersion(Definition, dataMacro.EventType.ToString(), dataMacro.GetUpdatedVersion(connection, transaction).ToString("o", CultureInfo.InvariantCulture));
			}
		}
	}

	internal SqlString ComposeInsertETagColumnScript()
	{
		string text = "ETag";
		string text2 = "ADD " + text + " timestamp";
		return SqlScript.Statement(SqlScript.AlterTableClause("Access", base.Name), SqlString.Constant(text2));
	}

	internal SqlString ComposeCreateTableScript()
	{
		List<SqlString> list = new List<SqlString>();
		list.Add(TsqlWriter.WriteTableTSql(this));
		foreach (AccessObject childObject in base.ChildObjects)
		{
			DataMacro dataMacro = (DataMacro)childObject;
			list.Add(dataMacro.CompileToTsql(isNew: true, this));
		}
		return SqlScriptBatcher.GetDynamicBatch(list);
	}

	internal override void Create()
	{
		ULS.SendTraceTag(266821u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.Create: Name='{0}'.", base.Name);
		bool dependentQueriesFound = false;
		CsdlCompiler csdlCompiler = new CsdlCompiler();
		csdlCompiler.CompileTableFromDefinition(this, Definition, new ValidateAccessCsdl());
		m_supportingObjects = from source in Sources.GetSourceNames()
			select new ObjectSourceInfo(source, DependencyType.Lookup);
		ApplicationCommandScope scope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "CreateTable");
			using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
			using SqlTransaction sqlTransaction = scope.Connection.BeginTransaction("CreateTable");
			secureSqlCommand.Transaction = sqlTransaction;
			try
			{
				secureSqlCommand.CommandType = CommandType.Text;
				secureSqlCommand.Parameters.Clear();
				secureSqlCommand.CommandText = ComposeCreateTableScript();
				secureSqlCommand.CommandText += SqlString.Format("SELECT COUNT(*) AS DependentQueryCount FROM {0} AS objDependencies INNER JOIN {1} AS obj\r\n\t\t\t\t\t\t\t\t\tON objDependencies.[Id] = obj.[Id]\r\n\t\t\t\t\t\t\t\t\tWHERE objDependencies.[SupportingObjectName] = {2} AND obj.[TypeDescription] = N'V'", SqlUtil.ObjectDependencies, SqlUtil.ObjectSelect, SqlString.Value(base.Name));
				monitoredScopeToLogResponseData.AppendNote(secureSqlCommand);
				using (SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged(scope))
				{
					sqlDataReader.Read();
					if (Convert.ToInt32(sqlDataReader["DependentQueryCount"], CultureInfo.InvariantCulture) > 0)
					{
						dependentQueriesFound = true;
					}
				}
				UpdateDefinition(scope.Connection, sqlTransaction, base.ChildObjects.Select((AccessObject obj) => obj as DataMacro).ToArray());
				InitializeInsertCommand(secureSqlCommand);
				try
				{
					secureSqlCommand.ExecuteNonQueryLogged(scope);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 2627)
					{
						ApplicationDesignException ex2 = new ApplicationDesignException(AccessServerMessageId.ObjectAlreadyExists);
						throw ex2;
					}
					throw;
				}
				base.ID = Convert.ToInt32(secureSqlCommand.Parameters["@id"].Value, CultureInfo.InvariantCulture);
				foreach (AccessObject childObject in base.ChildObjects)
				{
					childObject.ParentId = base.ID;
					childObject.InitializeInsertCommand(secureSqlCommand);
					secureSqlCommand.ExecuteNonQueryLogged(scope);
				}
				SqlString sqlString = TsqlWriter.AddColumnProperties(Columns.Values, base.ID) + TsqlWriter.AddTableProperties(this);
				if (!SqlString.IsNullOrEmpty(sqlString))
				{
					secureSqlCommand.CommandType = CommandType.Text;
					secureSqlCommand.Parameters.Clear();
					secureSqlCommand.CommandText = sqlString;
					secureSqlCommand.ExecuteNonQueryLogged(scope);
				}
				AccessObject.UpdateSchemaCaches(scope, secureSqlCommand, base.Name);
				sqlTransaction.Commit();
			}
			catch (ConnectionRetryException errorDetails)
			{
				monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
				throw;
			}
			catch (Exception ex3)
			{
				monitoredScopeToLogResponseData.SetErrorDetails(ex3);
				sqlTransaction.Rollback();
				if (!(ex3 is SqlException))
				{
					ULS.SendExceptionTag(266822u, ULSCat.msoulscat_ACCSRV_Design, ex3, "Table.Create: Failed to apply command '{0}' to Sql. Rolling back transaction.", secureSqlCommand.CommandText);
				}
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, scope);
		if (ContextScope.Current.Application.FullTextEnabled)
		{
			CreateFullTextIndex();
		}
		ULS.SendTraceTag(266823u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.Create: Finished. Name='{0}'.", base.Name);
		if (dependentQueriesFound)
		{
			Query.RefreshDependentQueries(base.Name);
		}
	}

	internal void CreateFullTextIndex()
	{
		ApplicationCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
		try
		{
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = TsqlWriter.WriteTableIndexTSql(this);
			secureSqlCommand.ExecuteNonQueryLogged(commandScope);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(1605655u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.High, "Table.Create: Failed to add full-text index. Exception thrown: {{{0}}}.", ex);
			throw;
		}
	}

	internal override void Rename(string newName)
	{
		ULS.SendTraceTag(804630u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.Rename: ID: '{0}'. Name: '{1}'. New Name: '{2}'.", base.ID, base.Name, newName);
		if (newName == base.Name)
		{
			ULS.SendTraceTag(804631u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "Table.Rename: No name change detected. Name: '{0}'.", base.Name);
			return;
		}
		string oldName = base.Name;
		string oldDefinition = Definition;
		m_supportingObjects = from source in Sources.GetSourceNames()
			select new ObjectSourceInfo(source, DependencyType.Lookup);
		ApplicationCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
			using SqlTransaction sqlTransaction = commandScope.Connection.BeginTransaction();
			secureSqlCommand.Transaction = sqlTransaction;
			try
			{
				try
				{
					secureSqlCommand.CommandType = CommandType.Text;
					secureSqlCommand.CommandText = TsqlWriter.WriteRenameTable(this, newName);
					secureSqlCommand.ExecuteNonQueryLogged(commandScope);
					string imageTableName = ImageDataProvider.GetImageTableName(base.Name);
					string imageTableName2 = ImageDataProvider.GetImageTableName(newName);
					secureSqlCommand.CommandText = SqlString.Format("IF EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = {0} and [schema_id] = SCHEMA_ID({1})) BEGIN {2} END", SqlString.Value(imageTableName), SqlString.Value("Access"), TsqlWriter.RenameObject(null, imageTableName, imageTableName2, "OBJECT"));
					secureSqlCommand.ExecuteNonQueryLogged(commandScope);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 2627)
					{
						throw new ApplicationDesignException(AccessServerMessageId.ObjectAlreadyExists);
					}
					throw;
				}
				secureSqlCommand.Parameters.Clear();
				UpdateTableDefinitionAndEDMsOnRename(newName, secureSqlCommand);
				NameFixup(commandScope, sqlTransaction, NameFixupType.ParentTableRecordSourceRename, oldName, newName);
				secureSqlCommand.Parameters.Clear();
				List<DependencyType> dependencyTypes = new List<DependencyType>
				{
					DependencyType.DataFlow,
					DependencyType.Lookup,
					DependencyType.Form
				};
				AccessObject.InitializeUpdateObjectDependenciesSupportingObjectNameCommand(secureSqlCommand, oldName, newName, dependencyTypes);
				secureSqlCommand.ExecuteNonQueryLogged(commandScope);
				AccessObject.UpdateSchemaCaches(commandScope, secureSqlCommand, base.Name);
				UpdateDependentObjects(commandScope, sqlTransaction, oldName, base.Name, base.ID);
				sqlTransaction.Commit();
			}
			catch (ConnectionRetryException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				sqlTransaction.Rollback();
				base.Name = oldName;
				Definition = oldDefinition;
				if (!(ex3 is SqlException))
				{
					ULS.SendExceptionTag(804632u, ULSCat.msoulscat_ACCSRV_Design, ex3, "Table.Rename: Failed to apply T-SQL command(s): '{0}'. Transaction rolled back.", secureSqlCommand.CommandText);
				}
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
		Query.RefreshDependentQueries(base.Name, oldName, nameFixup: true);
	}

	private static bool IsEventDataMacroElementEmpty(XElement eventDataMacro)
	{
		if (eventDataMacro != null)
		{
			return !eventDataMacro.HasElements;
		}
		return true;
	}

	private static XElement CreateEmptyEventDataMacroElement(DataMacroEventType eventType)
	{
		return new XElement(TableDefinition.AxlDataMacroElement, new XAttribute(TableDefinition.EventDataMacroAxlEventAttribute, eventType));
	}

	private static DataMacroEventType GetEventTypeFromDataMacro(XElement macroDefinition)
	{
		string value = (string)macroDefinition.Attribute(TableDefinition.EventDataMacroAxlEventAttribute);
		return (DataMacroEventType)Enum.Parse(typeof(DataMacroEventType), value);
	}

	private void UpdateTableDefinitionAndEDMsOnRename(string newName, SecureSqlCommand command)
	{
		base.Name = newName;
		PrimaryKey.Name = ComposePrimaryKeyName(newName);
		command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "UpdateObjectName");
		command.CommandType = CommandType.StoredProcedure;
		foreach (AccessObject childObject in base.ChildObjects)
		{
			childObject.Name = MacroCompilationUtility.GetEventMacroName(newName, ((DataMacro)childObject).EventType);
			command.Parameters.Clear();
			command.Parameters.Add("@objectName", SqlDbType.NVarChar, 128).Value = childObject.Name;
			command.Parameters.Add("@objectId", SqlDbType.Int).Value = childObject.ID;
			command.ExecuteNonQueryLogged();
		}
		CsdlWriter csdlWriter = new CsdlWriter();
		Definition = csdlWriter.GetTableDefinition(this);
	}

	internal SqlString ComposeUpdateTableScript(TableSchemaDiff diff)
	{
		List<SqlString> list = new List<SqlString>();
		list.AddRange(WriteAlterTable(diff));
		foreach (KeyValuePair<DataMacro, TableSchemaDiff.SqlAction> changedDataMacro in diff.ChangedDataMacros)
		{
			ULS.SendTraceTag(315657u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "Table.Update: Generate {0} TRIGGER statement for event {1}.", changedDataMacro.Value, changedDataMacro.Key.EventType);
			switch (changedDataMacro.Value)
			{
			case TableSchemaDiff.SqlAction.CREATE:
				list.Add(changedDataMacro.Key.CompileToTsql(isNew: true, this));
				break;
			case TableSchemaDiff.SqlAction.ALTER:
				list.Add(changedDataMacro.Key.CompileToTsql(isNew: false, this));
				break;
			case TableSchemaDiff.SqlAction.DROP:
				list.Add(SqlScript.DropTriggerClause("Access", changedDataMacro.Key.Name));
				break;
			}
		}
		return SqlScriptBatcher.GetDynamicBatch(list);
	}

	private static IEnumerable<SqlString> WriteAlterTable(TableSchemaDiff diff)
	{
		return TsqlWriter.WriteAlterTable(diff);
	}

	internal void RefreshObjectFromSqlData(ISqlConnectionFactory connectionFactory)
	{
		CreateTableFromSqlData(connectionFactory.Connection);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using SecureSqlCommand secureSqlCommand = connectionFactory.Connection.CreateCommand();
			using SqlTransaction sqlTransaction = connectionFactory.Connection.BeginTransaction("FillTraceDefinition");
			secureSqlCommand.Transaction = sqlTransaction;
			try
			{
				UpdateDefinition(connectionFactory.Connection, sqlTransaction, base.ChildObjects.Select((AccessObject obj) => obj as DataMacro).ToArray());
				secureSqlCommand.Parameters.Clear();
				secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ObjectsUpdate");
				secureSqlCommand.CommandType = CommandType.StoredProcedure;
				secureSqlCommand.Parameters.Add("@id", SqlDbType.Int).Value = base.ID;
				secureSqlCommand.Parameters.Add("@objectName", SqlDbType.NVarChar, 128).Value = base.Name;
				secureSqlCommand.Parameters.Add("@lastModified", SqlDbType.DateTime2, 6).Value = base.LastModified;
				secureSqlCommand.Parameters.Add("@modifiedBy", SqlDbType.NVarChar, 255).Value = DBNull.Value;
				secureSqlCommand.Parameters.Add("@description", SqlDbType.NVarChar, 350).Value = SqlUtil.ToNullableSqlValue(base.Description);
				secureSqlCommand.Parameters.Add("@definition", SqlDbType.NVarChar).Value = SqlUtil.ToNullableSqlValue(Definition);
				AccessObject.AddObjectNameListParameter(secureSqlCommand, "supportingObjects", SupportingObjects);
				secureSqlCommand.ExecuteNonQueryLogged();
				sqlTransaction.Commit();
			}
			catch (ConnectionRetryException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				sqlTransaction.Rollback();
				if (!(ex2 is SqlException))
				{
					ULS.SendExceptionTag(930056u, ULSCat.msoulscat_ACCSRV_Design, ex2, "Table.FillTraceDefinition: Failed to apply command '{0}' to Sql. Rolling back transaction.", secureSqlCommand.CommandText);
				}
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, connectionFactory);
	}

	internal override void Update(string newDescription, XmlNode newDefinition)
	{
		ULS.SendTraceTag(266824u, ULSCat.msoulscat_ACCSRV_Publish, ULSTraceLevel.Medium, "Table.Update: ID='{0}', Name='{1}'.", base.ID, base.Name);
		Table table = new Table();
		table.Name = base.Name;
		table.Description = newDescription;
		table.Definition = newDefinition.OuterXml;
		CsdlCompiler csdlCompiler = new CsdlCompiler();
		csdlCompiler.CompileTableFromDefinition(table, table.Definition, new ValidateAccessCsdl());
		UpdateTable(table);
	}

	internal void UpdateTable(Table newTable)
	{
		ULS.SendTraceTag(5628356u, ULSCat.msoulscat_ACCSRV_Publish, ULSTraceLevel.Medium, "Table.Update(newTable): ID='{0}', Name='{1}'.", base.ID, base.Name);
		TableSchemaDiff diff = new TableSchemaDiff(this, newTable);
		IList<KeyValuePair<string, string>> renamedColumnSequence = diff.GetRenameColumnSequenceForAllRenamedColumns();
		SqlString alterScript = newTable.ComposeUpdateTableScript(diff);
		newTable.m_supportingObjects = from source in newTable.Sources.GetSourceNames()
			select new ObjectSourceInfo(source, DependencyType.Lookup);
		if (SqlString.IsNullOrEmpty(alterScript) && diff.ColumnOrderingPreserved && ((base.Description != null) ? base.Description.Equals(newTable.Description) : string.IsNullOrEmpty(newTable.Description)))
		{
			ULS.SendTraceTag(266825u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.Update: No changes detected. Name='{0}'.", base.Name);
		}
		else
		{
			Application application = ContextScope.Current.Application;
			ApplicationCommandScope scope = application.GetCommandScope(UserPrivileges.Author);
			ExecuteCommandsForTableSchemaDiffIfFullTextEnabled(FtsCatalogManager.TryDropFulltextIndexes, diff);
			try
			{
				SqlRetryUtil.TransactionalSession session = delegate
				{
					using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
					using SqlTransaction sqlTransaction = scope.Connection.BeginTransaction("UpdateTable");
					secureSqlCommand.Transaction = sqlTransaction;
					try
					{
						if (!SqlString.IsNullOrEmpty(alterScript))
						{
							secureSqlCommand.CommandType = CommandType.Text;
							secureSqlCommand.Parameters.Clear();
							secureSqlCommand.CommandText = alterScript;
							secureSqlCommand.ExecuteNonQueryLogged(scope);
						}
						newTable.UpdateDefinition(scope.Connection, sqlTransaction, diff.ChangedDataMacros.Keys.ToArray());
						newTable.ID = base.ID;
						newTable.LastModified = base.LastModified;
						if (renamedColumnSequence.Count > 0)
						{
							newTable.NameFixup(scope, sqlTransaction, NameFixupType.ParentTableColumnRename, base.Name, renamedColumnSequence);
						}
						else
						{
							newTable.InitializeUpdateCommand(secureSqlCommand);
							secureSqlCommand.ExecuteNonQueryLogged(scope);
						}
						foreach (KeyValuePair<DataMacro, TableSchemaDiff.SqlAction> changedDataMacro in diff.ChangedDataMacros)
						{
							DataMacro key = changedDataMacro.Key;
							switch (changedDataMacro.Value)
							{
							case TableSchemaDiff.SqlAction.CREATE:
								key.ParentId = newTable.ID;
								key.InitializeInsertCommand(secureSqlCommand);
								break;
							case TableSchemaDiff.SqlAction.ALTER:
								key.InitializeUpdateCommand(secureSqlCommand);
								break;
							case TableSchemaDiff.SqlAction.DROP:
								key.InitializeDeleteCommand(secureSqlCommand);
								break;
							}
							secureSqlCommand.ExecuteNonQueryLogged(scope);
						}
						AccessObject.UpdateSchemaCaches(scope, secureSqlCommand, base.Name);
						List<string> list = new List<string>();
						if (diff.DropConstraints.Any((AccessConstraint c) => c is DefaultConstraint) || diff.AddConstraints.Any((AccessConstraint c) => c is DefaultConstraint))
						{
							list.Add("CreateRecord");
						}
						if (diff.RenamedColumns.Any((Column c) => c.IsPrimaryKey = true))
						{
							list.Add("ForEachRecord");
							list.Add("LookUpRecord");
						}
						if (list.Count > 0)
						{
							DataMacro.AlterDependentDataMacros(base.Name, list, secureSqlCommand, scope);
						}
						if (renamedColumnSequence.Count > 0)
						{
							UpdateDependentObjectsOnFieldRename(scope, sqlTransaction, renamedColumnSequence);
						}
						sqlTransaction.Commit();
					}
					catch (ConnectionRetryException)
					{
						throw;
					}
					catch (Exception ex2)
					{
						sqlTransaction.Rollback();
						if (!(ex2 is SqlException sqlException))
						{
							ULS.SendExceptionTag(266826u, ULSCat.msoulscat_ACCSRV_Design, ex2, "Table.Update: Failed to apply command '{0}' to Sql. Rolling back transaction.", secureSqlCommand.CommandText);
						}
						else
						{
							ThrowTableDesignerSpecificSqlException(sqlException);
						}
						throw;
					}
				};
				SqlRetryUtil.ExecuteTransactionalSession(session, scope);
			}
			catch
			{
				ExecuteCommandsForTableSchemaDiffIfFullTextEnabled(FtsCatalogManager.TryUndoDropFulltextIndexes, diff);
				throw;
			}
			ExecuteCommandsForTableSchemaDiffIfFullTextEnabled(FtsCatalogManager.TryAlterFulltextIndexes, diff);
		}
		ULS.SendTraceTag(266827u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.Update: Finished. Name='{0}'.", base.Name);
		if (renamedColumnSequence.Count > 0)
		{
			Query.RefreshDependentQueries(base.Name, null, nameFixup: true, renamedColumnSequence);
		}
		else
		{
			Query.RefreshDependentQueries(base.Name);
		}
	}

	internal static void ExecuteCommandsForTableSchemaDiffIfFullTextEnabled(Func<TableSchemaDiff, IEnumerable<SqlString>> commandGenerator, TableSchemaDiff diff)
	{
		if (!ContextScope.Current.Application.FullTextEnabled)
		{
			return;
		}
		SqlString sqlString = commandGenerator(diff).SeparateBy("\r\n");
		if (SqlString.IsNullOrEmpty(sqlString))
		{
			return;
		}
		ApplicationCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
		try
		{
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = sqlString;
			secureSqlCommand.ExecuteNonQueryLogged(commandScope);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(1605656u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.High, "Table.Update: Failed to drop full-text index. Exception thrown: {{{0}}}.", ex);
			throw;
		}
	}

	private static bool IsMultiValuesLookup(Column column)
	{
		if (column.HasColumnProperties() && column.Properties.AllowMultipleValues && column.Properties.Lookup != null && column.Properties.Lookup.LookupType != LookupType.None && !string.IsNullOrEmpty(column.Properties.Lookup.ReferencedTable))
		{
			return !string.IsNullOrEmpty(column.Properties.Lookup.BoundColumn);
		}
		return false;
	}

	private void TryCreateMultiValuesRelationship(Column column, SecureSqlCommand command)
	{
		if (IsMultiValuesLookup(column))
		{
			string name = base.Name;
			string name2 = column.Name;
			string value = "Access";
			string referencedTable = column.Properties.Lookup.ReferencedTable;
			string boundColumn = column.Properties.Lookup.BoundColumn;
			string text = name + "_J_" + Guid.NewGuid().ToString();
			text = text.Replace("-", "");
			command.Parameters.Clear();
			command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "CreateMultipleValueLookupMapping");
			command.CommandType = CommandType.StoredProcedure;
			command.Parameters.Add("@newTableName", SqlDbType.NChar).Value = text;
			command.Parameters.Add("@sourceName", SqlDbType.NChar).Value = name;
			command.Parameters.Add("@sourceColumnName", SqlDbType.NChar).Value = name2;
			command.Parameters.Add("@targetSchema", SqlDbType.NChar).Value = value;
			command.Parameters.Add("@targetColumnName", SqlDbType.NChar).Value = boundColumn;
			command.Parameters.Add("@targetName", SqlDbType.NChar).Value = referencedTable;
			command.ExecuteNonQueryLogged();
		}
	}

	internal static Table Create(string newName, TableSchema tableSchema, RuleSet ruleSet)
	{
		Table table = new Table();
		table.Name = newName;
		table.Description = string.Empty;
		table.ID = tableSchema.ID;
		table.Version = tableSchema.Version;
		table.Definition = GetCsdl(newName, tableSchema, ruleSet);
		return table;
	}

	internal static string GetCsdl(string newName, TableSchema tableSchema, RuleSet ruleSet)
	{
		AccessObjectFactory.ValidateObjectName(newName, AccessObjectType.Table);
		Table table = new Table();
		table.Name = newName;
		InitializeFromTableSchema(table, tableSchema);
		CsdlWriter csdlWriter = new UpdateCsdlWriter();
		string tableDefinition = csdlWriter.GetTableDefinition(table);
		return AddRuleSetToTableDefinition(tableDefinition, ruleSet);
	}

	internal static void InitializeFromTableSchema(Table table, TableSchema tableSchema)
	{
		table.Description = string.Empty;
		Key key = new Key(ComposePrimaryKeyName(table.Name));
		if (key.KeyColumns.ContainsKey(tableSchema.PrimaryKey))
		{
			throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
		}
		key.KeyColumns.Add(tableSchema.PrimaryKey, tableSchema.PrimaryKey);
		table.ID = tableSchema.ID;
		table.Version = tableSchema.Version;
		table.PrimaryKey = key;
		table.Constraints.Add(key.Name, key);
		for (int i = 0; i < tableSchema.Columns.Length; i++)
		{
			Column column = new Column(tableSchema.Columns[i]);
			table.AddColumn(column.Name, column);
		}
		for (int j = 0; j < tableSchema.Columns.Length; j++)
		{
			FieldSchema fieldSchema = tableSchema.Columns[j];
			if (!string.IsNullOrEmpty(fieldSchema.DefaultValue))
			{
				string text = ((!(fieldSchema.DataType == "Bit")) ? string.Format(CultureInfo.InvariantCulture, "<axl:DefaultConstraint xmlns:axl=\"http://schemas.microsoft.com/office/accessservices/2010/12/application\" axl:Name=\"DF_{0}_{1}\"><axl:PropertyRef Name=\"{2}\"/><axl:Expression><axl:Original>\"{3}\"</axl:Original><axl:StringLiteral Value=\"{3}\"/></axl:Expression></axl:DefaultConstraint>", table.Name, fieldSchema.ColumnName, fieldSchema.ColumnName, fieldSchema.DefaultValue) : string.Format(CultureInfo.InvariantCulture, "<axl:DefaultConstraint xmlns:axl=\"http://schemas.microsoft.com/office/accessservices/2010/12/application\" axl:Name=\"DF_{0}_{1}\"><axl:PropertyRef Name=\"{1}\"/>{2}</axl:DefaultConstraint>", new object[3] { table.Name, fieldSchema.ColumnName, fieldSchema.DefaultValue }));
				CsdlCompiler.CompileDefaultConstraint(XElement.Parse(text), table);
			}
		}
		AddCheckConstraintsForRequiredColumns(table);
	}

	private static void AddCheckConstraintsForRequiredColumns(Table newTable)
	{
		foreach (KeyValuePair<string, Column> column in newTable.Columns)
		{
			Column value = column.Value;
			if (!value.IsIdentity && !value.IsNullable && value.SqlType != SqlDbType.Bit)
			{
				string requiredConstraintNameForColumn = TableHelper.GetRequiredConstraintNameForColumn(newTable.Name, value.Name);
				string text = string.Format(CultureInfo.InvariantCulture, "<axl:CheckConstraint xmlns:axl=\"http://schemas.microsoft.com/office/accessservices/2010/12/application\" axl:CheckData =\"false\" axl:Name=\"{0}\"><axl:PropertyRef Name=\"{1}\"/><axl:Expression><axl:Original>[{1}] Not Null</axl:Original><axl:FunctionCall Name=\"Not\"><axl:FunctionCall Name=\"IsNull\" Index=\"0\"><axl:Identifier Name=\"{1}\" Index=\"0\"/></axl:FunctionCall></axl:FunctionCall></axl:Expression></axl:CheckConstraint>", new object[2] { requiredConstraintNameForColumn, value.Name });
				CsdlCompiler csdlCompiler = new UpdateCsdlCompiler();
				csdlCompiler.CompileCheckConstraint(XElement.Parse(text), newTable);
				if (newTable.Constraints[requiredConstraintNameForColumn] is CheckConstraint checkConstraint)
				{
					checkConstraint.IsEnforced = false;
					value.IsNullable = true;
				}
			}
		}
	}

	internal override void Delete()
	{
		ULS.SendTraceTag(266828u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.Delete: ID='{0}', Name='{1}'.", base.ID, base.Name);
		ApplicationCommandScope scope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
			using SqlTransaction sqlTransaction = scope.Connection.BeginTransaction("DeleteTable");
			secureSqlCommand.Transaction = sqlTransaction;
			try
			{
				secureSqlCommand.CommandText = SqlScript.DropTableClause("Access", base.Name);
				secureSqlCommand.ExecuteNonQueryLogged(scope);
				string imageTableName = ImageDataProvider.GetImageTableName(base.Name);
				secureSqlCommand.CommandText = SqlString.Format("IF EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = {0} and [schema_id] = SCHEMA_ID({1})) BEGIN DROP TABLE {2} END", SqlString.Value(imageTableName), SqlString.Value("Access"), SqlString.QualifiedIdentifier("Access", imageTableName));
				secureSqlCommand.ExecuteNonQueryLogged(scope);
				InitializeDeleteCommand(secureSqlCommand);
				secureSqlCommand.ExecuteNonQueryLogged(scope);
				sqlTransaction.Commit();
			}
			catch (ConnectionRetryException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				sqlTransaction.Rollback();
				if (!(ex2 is SqlException))
				{
					ULS.SendExceptionTag(307845u, ULSCat.msoulscat_ACCSRV_Design, ex2, "Table.Delete: Failed to apply command '{0}' to Sql. Rolling back transaction.", secureSqlCommand.CommandText);
				}
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, scope);
		ULS.SendTraceTag(549987u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "Table.Delete: Finished. Name='{0}'.", base.Name);
	}

	internal void ExtractSourceInfo(Column column)
	{
		if (column.Properties.Lookup.LookupType == LookupType.TableOrQuery && !string.IsNullOrWhiteSpace(column.Properties.Lookup.ReferencedTable) && !string.Equals(column.Properties.Lookup.ReferencedTable, base.Name))
		{
			TableObjectSource source = new TableObjectSource(column.Properties.Lookup.ReferencedTable);
			Sources.Add(source);
		}
	}

	internal override void UpdateDependentObjects(ApplicationCommandScope commandScope, SqlTransaction transaction, string oldName, string newName, int objectID)
	{
		ULS.SendTraceTag(2144462u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.UpdateDependentObjects: Source Name='{0}'.", newName);
		using (SecureSqlCommand secureSqlCommand = commandScope.CreateCommand())
		{
			secureSqlCommand.Transaction = transaction;
			try
			{
				IList<AccessObject> dependentObjectsForRenameFromSql = AccessObjectCollection.GetDependentObjectsForRenameFromSql(commandScope, secureSqlCommand, objectID, validateColumnInTableCsdl: false);
				if (dependentObjectsForRenameFromSql.Count == 0)
				{
					ULS.SendTraceTag(2486945u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.UpdateDependentObjects: Cannot find any dependent objects for '{0}'", objectID);
					return;
				}
				foreach (AccessObject item in dependentObjectsForRenameFromSql)
				{
					NameFixupType nameFixupType = NameFixupType.TableRecordSourceRename;
					if (item.ObjectType == AccessObjectType.Table)
					{
						nameFixupType = NameFixupType.ParentTableRecordSourceRename;
					}
					else
					{
						if (item.ObjectType != AccessObjectType.Form)
						{
							if (item.ObjectType == AccessObjectType.Query)
							{
								AccessObject.UpdateSchemaCaches(commandScope, secureSqlCommand, item.Name);
							}
							continue;
						}
						nameFixupType = NameFixupType.TableRecordSourceRename;
					}
					item.NameFixup(commandScope, transaction, nameFixupType, oldName, newName);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(2144465u, ULSCat.msoulscat_ACCSRV_Design, ex);
				throw;
			}
		}
		ULS.SendTraceTag(2144466u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.UpdateDependentObjects: Finished. Source Name='{0}'.", newName);
	}

	internal void UpdateObjectDefinition(ApplicationCommandScope scope, SqlTransaction transaction)
	{
		m_supportingObjects = from source in Sources.GetSourceNames()
			select new ObjectSourceInfo(source, DependencyType.Lookup);
		using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
		secureSqlCommand.Transaction = transaction;
		try
		{
			if (m_nameFixupScripts != null)
			{
				SqlClientExtensions.ExecuteMultipleNonQueryLogged(secureSqlCommand, scope, m_nameFixupScripts);
			}
			InitializeUpdateCommand(secureSqlCommand);
			secureSqlCommand.ExecuteNonQueryLogged(scope);
		}
		catch (ConnectionRetryException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			if (!(ex2 is SqlException))
			{
				ULS.SendExceptionTag(2144467u, ULSCat.msoulscat_ACCSRV_Design, ex2, "Table.FillTraceDefinition: Failed to apply command '{0}' to Sql. Rolling back transaction.", secureSqlCommand.CommandText);
			}
			throw;
		}
	}

	internal override void NameFixup(ApplicationCommandScope scope, SqlTransaction transaction, NameFixupType type, string oldName, string newName)
	{
		XElement xElement = XElement.Parse(Definition);
		switch (type)
		{
		case NameFixupType.ParentTableRecordSourceRename:
		case NameFixupType.ParentQueryRecordSourceRename:
		{
			ULS.SendTraceTag(2144468u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.NameFixup Begin");
			string text = AccessObject.MakeValidCsdlName(oldName);
			string text2 = AccessObject.MakeValidCsdlName(newName);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, null, TableDefinition.AxlReferencedTableAttribute, oldName, newName);
			XName descendentName = XName.Get("Principal", xElement.Name.NamespaceName);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, descendentName, TableDefinition.ReferentialRoleAttribute, text, text2);
			XName descendentName2 = XName.Get("Dependent", xElement.Name.NamespaceName);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, descendentName2, TableDefinition.ReferentialRoleAttribute, text, text2);
			XName descendentName3 = XName.Get("End", xElement.Name.NamespaceName);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, descendentName3, TableDefinition.EndEntitySetAttribute, text, text2);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, descendentName3, TableDefinition.AxlDisplayNameAttribute, oldName, newName);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, descendentName3, TableDefinition.EndRoleAttribute, text, text2);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, descendentName3, TableDefinition.EndTypeAttribute, string.Concat(TableDefinition.AccessStorePrefixDot, text), string.Concat(TableDefinition.AccessStorePrefixDot, text2));
			Definition = xElement.ToString();
			if (!string.Equals(base.Name, newName))
			{
				Sources.Update(oldName, newName);
			}
			m_nameFixupScripts = ComposeNameFixupScripts(oldName, newName);
			UpdateObjectDefinition(scope, transaction);
			using (SecureSqlCommand secureSqlCommand = scope.CreateCommand())
			{
				secureSqlCommand.Transaction = transaction;
				AccessObject.UpdateSchemaCaches(scope, secureSqlCommand, base.Name);
			}
			ULS.SendTraceTag(2144469u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.NameFixup End");
			break;
		}
		case NameFixupType.QueryRecordSourceRename:
			break;
		}
	}

	internal override void NameFixup(ApplicationCommandScope scope, SqlTransaction transaction, NameFixupType type, string parentObjectName, IList<KeyValuePair<string, string>> renamedColumnSequence, Dictionary<int, string> dependentQueries)
	{
		XElement xElement = XElement.Parse(Definition);
		if (type != NameFixupType.ParentTableColumnRename)
		{
			return;
		}
		ULS.SendTraceTag(2365585u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.NameFixup Begin");
		foreach (KeyValuePair<string, string> item in renamedColumnSequence)
		{
			string key = item.Key;
			string value = item.Value;
			XName descendentName = XName.Get("Property", xElement.Name.NamespaceName);
			IEnumerable<XElement> elementsWithGivenAttribute = XmlUtilities.GetElementsWithGivenAttribute(xElement, descendentName, TableDefinition.AxlReferencedTableAttribute);
			foreach (XElement item2 in elementsWithGivenAttribute)
			{
				if (string.Equals(item2.Attribute(TableDefinition.AxlReferencedTableAttribute).Value, parentObjectName, StringComparison.Ordinal) || dependentQueries.ContainsValue(item2.Attribute(TableDefinition.AxlReferencedTableAttribute).Value))
				{
					XmlUtilities.UpdateNodeAttribute(item2, TableDefinition.AxlDisplayColumnAttribute, key, value);
					XmlUtilities.UpdateNodeAttribute(item2, TableDefinition.AxlBoundColumnAttribute, key, value);
					if (string.Equals(parentObjectName, base.Name, StringComparison.Ordinal))
					{
						XmlUtilities.UpdateNodeAttribute(item2, TableDefinition.AxlDisplayNameAttribute, key, value);
					}
				}
			}
			XName descendentName2 = XName.Get("Principal", xElement.Name.NamespaceName);
			IEnumerable<XElement> elementsWithGivenAttribute2 = XmlUtilities.GetElementsWithGivenAttribute(xElement, descendentName2, TableDefinition.ReferentialRoleAttribute);
			foreach (XElement item3 in elementsWithGivenAttribute2)
			{
				if (string.Equals(item3.Attribute(TableDefinition.ReferentialRoleAttribute).Value, parentObjectName, StringComparison.Ordinal) || (item3.Attribute(TableDefinition.AxlReferencedTableAttribute) != null && dependentQueries.ContainsValue(item3.Attribute(TableDefinition.AxlReferencedTableAttribute).Value)))
				{
					XmlUtilities.UpdateAttributeOfAllDescendents(item3, TableDefinition.AxlPropertyRefElement, TableDefinition.NameAttribute, key, value);
					XmlUtilities.UpdateAttributeOfAllDescendents(item3, TableDefinition.PropertyRefElement, TableDefinition.NameAttribute, AccessObject.MakeValidCsdlName(key), AccessObject.MakeValidCsdlName(value));
				}
			}
		}
		Definition = xElement.ToString();
		m_nameFixupScripts = ComposeNameFixupColumnRenameScripts(renamedColumnSequence, parentObjectName, dependentQueries);
		UpdateObjectDefinition(scope, transaction);
		using (SecureSqlCommand secureSqlCommand = scope.CreateCommand())
		{
			secureSqlCommand.Transaction = transaction;
			AccessObject.UpdateSchemaCaches(scope, secureSqlCommand, base.Name);
			foreach (KeyValuePair<int, string> dependentQuery in dependentQueries)
			{
				secureSqlCommand.Parameters.Clear();
				AccessObject.UpdateSchemaCaches(scope, secureSqlCommand, dependentQuery.Value);
			}
		}
		ULS.SendTraceTag(2365586u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.NameFixup End");
	}

	internal IEnumerable<SqlString> ComposeNameFixupScripts(string oldName, string newName)
	{
		List<SqlString> list = new List<SqlString>();
		XElement rootNode = XElement.Parse(Definition);
		List<Column> list2 = new List<Column>();
		IEnumerable<XElement> elementsWithName = XmlUtilities.GetElementsWithName(rootNode, TableDefinition.DependentElement);
		foreach (XElement item in elementsWithName)
		{
			IEnumerable<XElement> elementsWithGivenAttribute = XmlUtilities.GetElementsWithGivenAttribute(item, TableDefinition.AxlPropertyRefElement, TableDefinition.NameAttribute);
			foreach (XElement item2 in elementsWithGivenAttribute)
			{
				if (item2.Attribute(TableDefinition.NameAttribute) != null)
				{
					string value = item2.Attribute(TableDefinition.NameAttribute).Value;
					GetAlteredColumnsWithReferencedTable(value, oldName, newName, list2);
				}
			}
		}
		IEnumerable<XElement> elementsWithGivenAttribute2 = XmlUtilities.GetElementsWithGivenAttribute(rootNode, TableDefinition.PropertyElement, TableDefinition.AxlReferencedTableAttribute);
		foreach (XElement item3 in elementsWithGivenAttribute2)
		{
			if (item3.Attribute(TableDefinition.AxlDisplayNameAttribute) != null)
			{
				string value2 = item3.Attribute(TableDefinition.AxlDisplayNameAttribute).Value;
				GetAlteredColumnsWithReferencedTable(value2, oldName, newName, list2);
			}
		}
		if (list2.Count() > 0)
		{
			list.Add(TsqlWriter.UpdateColumnProperties(list2, base.ID));
		}
		return list;
	}

	internal IEnumerable<SqlString> ComposeNameFixupColumnRenameScripts(IList<KeyValuePair<string, string>> renamedColumnSequence, string parentObjectName, Dictionary<int, string> dependentQueries)
	{
		List<SqlString> list = new List<SqlString>();
		XElement rootNode = XElement.Parse(Definition);
		if (Columns.Count > 0)
		{
			List<Column> list2 = new List<Column>();
			IEnumerable<XElement> elementsWithName = XmlUtilities.GetElementsWithName(rootNode, TableDefinition.DependentElement);
			foreach (XElement item in elementsWithName)
			{
				IEnumerable<XElement> elementsWithGivenAttribute = XmlUtilities.GetElementsWithGivenAttribute(item, TableDefinition.AxlPropertyRefElement, TableDefinition.NameAttribute);
				foreach (XElement item2 in elementsWithGivenAttribute)
				{
					if (item2.Attribute(TableDefinition.NameAttribute) != null)
					{
						string value = item2.Attribute(TableDefinition.NameAttribute).Value;
						GetAlteredColumnsWithRenamedFields(value, renamedColumnSequence, parentObjectName, dependentQueries, list2);
					}
				}
			}
			IEnumerable<XElement> elementsWithGivenAttribute2 = XmlUtilities.GetElementsWithGivenAttribute(rootNode, TableDefinition.PropertyElement, TableDefinition.AxlReferencedTableAttribute);
			foreach (XElement item3 in elementsWithGivenAttribute2)
			{
				if (item3.Attribute(TableDefinition.AxlDisplayNameAttribute) != null)
				{
					string value2 = item3.Attribute(TableDefinition.AxlDisplayNameAttribute).Value;
					GetAlteredColumnsWithRenamedFields(value2, renamedColumnSequence, parentObjectName, dependentQueries, list2);
				}
			}
			if (list2.Count() > 0)
			{
				list.Add(TsqlWriter.UpdateColumnProperties(list2, base.ID));
			}
		}
		return list;
	}

	internal static bool HasColumnsRenamed(XmlNode definition)
	{
		XElement xElement = Axl.Parse(definition.OuterXml);
		XElement xElement2 = xElement.Elements().Single((XElement e) => e.Name == TableDefinition.EntityTypeElement);
		if (xElement2 != null)
		{
			foreach (XElement item in xElement2.Descendants(TableDefinition.PropertyElement))
			{
				if (item.Attribute(TableDefinition.AxlDisplayNameAttribute) != null && item.Attribute(TableDefinition.AxlObjectIdAttribute) != null && !SqlIdentifierComparer.Comparer.Equals(item.Attribute(TableDefinition.AxlDisplayNameAttribute).Value, item.Attribute(TableDefinition.AxlObjectIdAttribute).Value))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static void SetDataMacroVersionInTable(XContainer tableDefinition, DataMacroEventType dataMacroEventType, DateTime timestamp)
	{
		XElement parent = GetEventDataMacro(tableDefinition, dataMacroEventType).Parent;
		parent.SetAttributeValue(TableDefinition.EventDataMacroAxlVersionAttribute, timestamp);
	}

	private static XElement GetEventDataMacro(XContainer tableDefinition, DataMacroEventType eventType)
	{
		foreach (XElement item in tableDefinition.Descendants(TableDefinition.AxlEventDataMacroElement))
		{
			XElement xElement = item.Element(TableDefinition.AxlDataMacroElement);
			if (xElement != null && (string)xElement.Attribute(TableDefinition.EventDataMacroAxlEventAttribute) == eventType.ToString())
			{
				return xElement;
			}
		}
		ULS.SendTraceTag(7177693u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Unexpected, "Table definition does not have DataMacro element for event type '{0}': {1}", eventType, tableDefinition);
		return null;
	}

	private static string AddRuleSetToTableDefinition(string definition, RuleSet ruleSet)
	{
		if (ruleSet == null)
		{
			return definition;
		}
		AccessObjectDefinitionUpdater accessObjectDefinitionUpdater = new AccessObjectDefinitionUpdater(XElement.Parse(definition));
		RuleManager.InsertRules(accessObjectDefinitionUpdater, RuleManager.AddIdsToRules(ruleSet.Rules));
		return accessObjectDefinitionUpdater.GetDefinition().ToString();
	}

	private void UpdateDependentObjectsOnFieldRename(ApplicationCommandScope commandScope, SqlTransaction transaction, IList<KeyValuePair<string, string>> renamedColumnSequence)
	{
		ULS.SendTraceTag(2365587u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.UpdateDependentObjectsForFieldRename: Started. Source Name='{0}'.", base.Name);
		using (SecureSqlCommand secureSqlCommand = commandScope.CreateCommand())
		{
			secureSqlCommand.Transaction = transaction;
			try
			{
				IList<AccessObject> dependentObjectsForRenameFromSql = AccessObjectCollection.GetDependentObjectsForRenameFromSql(commandScope, secureSqlCommand, base.ID, validateColumnInTableCsdl: false);
				if (dependentObjectsForRenameFromSql.Count == 0)
				{
					ULS.SendTraceTag(2365589u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.UpdateDependentObjects: Dependent query with ID '{0}' can't be found in the application and it is not refreshed.", base.ID);
					return;
				}
				Dictionary<int, string> dependentQueries = dependentObjectsForRenameFromSql.Where((AccessObject obj) => obj.ID != base.ID && (obj.ObjectTypeDescription == SqlSourceType.View || obj.ObjectTypeDescription == SqlSourceType.InlineTVF)).ToDictionary((AccessObject keyItem) => keyItem.ID, (AccessObject valueItem) => valueItem.Name);
				foreach (AccessObject item in dependentObjectsForRenameFromSql)
				{
					NameFixupType type = NameFixupType.ParentTableColumnRename;
					if (item.ObjectType == AccessObjectType.Table || item.ObjectType == AccessObjectType.Form)
					{
						item.NameFixup(commandScope, transaction, type, base.Name, renamedColumnSequence, dependentQueries);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(2365590u, ULSCat.msoulscat_ACCSRV_Design, ex);
				throw;
			}
		}
		ULS.SendTraceTag(2365591u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.UpdateDependentObjectsForFieldRename: Finished. Source Name='{0}'.", base.Name);
	}

	private void GetAlteredColumnsWithReferencedTable(string columnName, string oldName, string newName, IList<Column> alteredColumnList)
	{
		if (!string.IsNullOrEmpty(columnName) && Columns.ContainsKey(columnName) && SqlIdentifierComparer.Comparer.Equals(Columns[columnName].Properties.Lookup.ReferencedTable, oldName))
		{
			Columns[columnName].Properties.Lookup.ReferencedTable = newName;
			alteredColumnList.Add(Columns[columnName]);
		}
	}

	private void GetAlteredColumnsWithRenamedFields(string columnName, IList<KeyValuePair<string, string>> renamedColumnSequence, string parentObjectName, Dictionary<int, string> dependentQueries, IList<Column> alteredColumnList)
	{
		if (string.IsNullOrEmpty(columnName) || !Columns.ContainsKey(columnName) || (!SqlIdentifierComparer.Comparer.Equals(Columns[columnName].Properties.Lookup.ReferencedTable, parentObjectName) && !dependentQueries.ContainsValue(Columns[columnName].Properties.Lookup.ReferencedTable)))
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in renamedColumnSequence)
		{
			string key = item.Key;
			string value = item.Value;
			bool flag = false;
			if (SqlIdentifierComparer.Comparer.Equals(Columns[columnName].Properties.Lookup.DisplayColumn, key))
			{
				Columns[columnName].Properties.Lookup.DisplayColumn = value;
				flag = true;
			}
			if (SqlIdentifierComparer.Comparer.Equals(Columns[columnName].Properties.Lookup.BoundColumn, key))
			{
				Columns[columnName].Properties.Lookup.BoundColumn = value;
				flag = true;
			}
			if (flag)
			{
				alteredColumnList.Add(Columns[columnName]);
			}
		}
	}

	private static void ThrowTableDesignerSpecificSqlException(SqlException sqlException)
	{
		switch (sqlException.Number)
		{
		case 206:
			throw new ApplicationDesignException(AccessServerMessageId.AccessSqlException_IncompatibleTypeChange_TableSave);
		case 245:
			throw new ApplicationDesignException(AccessServerMessageId.AccessSqlException_IncompatibleDataChange_TableSave);
		}
	}

	public static void UpdateReadOnlyStatus(string objectName, bool isReadOnly)
	{
		ULS.SendTraceTag(4494435u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.UpdateReadOnlyStatus.");
		ApplicationCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		using SecureSqlCommand secureSqlCommand = commandScope.Connection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.StoredProcedure;
		secureSqlCommand.Parameters.Clear();
		secureSqlCommand.Parameters.Add("@isReadOnly", SqlDbType.Bit).Value = (isReadOnly ? 1 : 0);
		secureSqlCommand.Parameters.Add("@objectName", SqlDbType.NVarChar, 128).Value = objectName;
		secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ObjectReadOnlyStatusUpdate");
		if (secureSqlCommand.ExecuteNonQueryLogged(commandScope) == 0)
		{
			ULS.SendTraceTag(4494464u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.UpdateReadOnlyStatus: Object with name '{0}' was not found.", objectName);
			throw new ApplicationDesignException(AccessServerMessageId.WebService_ObjectNotFound);
		}
	}
}
