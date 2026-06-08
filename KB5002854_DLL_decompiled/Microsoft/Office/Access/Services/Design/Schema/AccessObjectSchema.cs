using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Queries.Converter;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Access.Services.Design.Tables;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Schema;

internal class AccessObjectSchema : IDisposable
{
	private string m_objectName;

	private Dictionary<string, Column> m_columns;

	private Dictionary<string, List<QueryColumn>> m_dependentColumns;

	private List<SqlParameter> m_parameters;

	private List<Column> m_keys;

	private SqlSourceType m_type;

	private Column m_identityColumn;

	private string m_orderBy;

	private string m_objectDefinition;

	private Dictionary<string, QueryColumn> m_columnExpressions;

	private DataSet m_resultSet;

	private DataTable m_remotedSchemaTable;

	private LookupParser m_lookupParser;

	private IEnumerable<FieldInfo> m_fieldInfos;

	private HashSet<FieldInfo> m_lookupSets;

	private Dictionary<string, FieldInfo> m_fieldInfoDictionary;

	private SecureSqlCommand m_activeCommand;

	private HashSet<string> m_readOnlyObjects;

	private AccessObjectSchemaStore ObjectSchemaStore { get; set; }

	public string ObjectName => m_objectName;

	public SqlSourceType Type => m_type;

	public IDictionary<string, Column> Columns => m_columns;

	public IDictionary<string, List<QueryColumn>> DependentColumns => m_dependentColumns;

	public IList<SqlParameter> Parameters => m_parameters;

	public IList<Column> Keys => m_keys;

	public Column IdentityColumn => m_identityColumn;

	public string OrderBy => m_orderBy;

	public string Definition => m_objectDefinition;

	public DataTable RemotedSchemaTable => m_remotedSchemaTable;

	internal HashSet<FieldInfo> LookupSets => m_lookupSets;

	internal AccessObjectSchema(Application app, CurrentUser user, string name)
		: this(app, user, name, null, evaluateDefaultValues: true, validateColumnProperties: true)
	{
	}

	internal AccessObjectSchema(Application app, CurrentUser user, string name, SecureSqlCommand activeCommand, bool evaluateDefaultValues, bool validateColumnProperties)
		: this(app, user, name, activeCommand, null, evaluateDefaultValues, validateColumnProperties, new AccessObjectSchemaStore(app, user))
	{
	}

	internal AccessObjectSchema(Application app, CurrentUser user, string name, SecureSqlCommand activeCommand, DataSet resultSet, bool evaluateDefaultValues, bool validateColumnProperties, AccessObjectSchemaStore objectSchemaStore)
	{
		ULS.SendTraceTag(3006874u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessObjectSchema: Creating new Access object schema for object {0}.", name);
		m_objectName = name;
		m_keys = new List<Column>();
		m_columns = new Dictionary<string, Column>(SqlIdentifierComparer.Comparer);
		m_dependentColumns = new Dictionary<string, List<QueryColumn>>();
		m_parameters = new List<SqlParameter>();
		m_resultSet = resultSet;
		m_remotedSchemaTable = new DataTable();
		m_remotedSchemaTable.Locale = CultureInfo.InvariantCulture;
		ObjectSchemaStore = objectSchemaStore;
		m_activeCommand = activeCommand;
		PopulateSchemaInfo(app, user, evaluateDefaultValues, validateColumnProperties);
	}

	internal AccessObjectSchema(Table table)
	{
		m_objectName = table.Name;
		m_columns = (Dictionary<string, Column>)table.Columns;
		m_keys = table.Columns.Values.Where((Column column) => column.IsPrimaryKey).ToList();
	}

	protected AccessObjectSchema(string name)
	{
		m_objectName = name;
		m_type = SqlSourceType.Table;
		m_columns = new Dictionary<string, Column>(SqlIdentifierComparer.Comparer);
	}

	internal AccessObjectSchema(string objectName, List<Column> keys, Dictionary<string, Column> columns, Dictionary<string, List<QueryColumn>> dependentColumns)
	{
		m_objectName = objectName;
		m_keys = keys;
		m_columns = columns;
		m_dependentColumns = dependentColumns;
	}

	public void Dispose()
	{
		if (m_resultSet != null)
		{
			m_resultSet.Dispose();
		}
		if (m_remotedSchemaTable != null)
		{
			m_remotedSchemaTable.Dispose();
		}
	}

	public SqlString GetTerminalFieldSqlString(string fieldName, bool aliasLookup)
	{
		if (fieldName == null)
		{
			return SqlString.Empty;
		}
		FieldInfo fieldInfoObject = GetFieldInfoObject(fieldName);
		if (fieldInfoObject != null)
		{
			return fieldInfoObject.GetFullyQualifiedDisplayField(aliasLookup);
		}
		return SqlString.Empty;
	}

	internal IEnumerable<FieldInfo> GetFieldInfos(IEnumerable<string> fieldNames)
	{
		if (fieldNames == null)
		{
			return null;
		}
		List<FieldInfo> list = new List<FieldInfo>();
		foreach (string fieldName in fieldNames)
		{
			FieldInfo fieldInfoObject = GetFieldInfoObject(fieldName);
			if (fieldInfoObject != null)
			{
				list.Add(fieldInfoObject);
				continue;
			}
			ULS.SendTraceTag(3006875u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessObjectSchema: FieldInfo for fieldName '{0}' not found", fieldName);
		}
		if (fieldNames.Count() != list.Count)
		{
			ULS.SendTraceTag(3006876u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessObjectSchema: Some of the fields are not found in the FieldInfos, check the names being passed");
		}
		return list;
	}

	internal FieldInfo GetFieldInfoObject(string fieldName)
	{
		if (m_fieldInfoDictionary == null)
		{
			IEnumerable<FieldInfo> source = GetAllFieldInfos().Concat(LookupSets);
			m_fieldInfoDictionary = (from field in source
				group field by field.FieldName into field
				select field.First()).ToDictionary((FieldInfo field) => field.FieldName, SqlIdentifierComparer.Comparer);
		}
		if (m_fieldInfoDictionary.ContainsKey(fieldName))
		{
			return m_fieldInfoDictionary[fieldName];
		}
		ULS.SendTraceTag(3006877u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessObjectSchema: FieldInfo for fieldName '{0}' not found", fieldName);
		return null;
	}

	private IEnumerable<FieldInfo> GetAllFieldInfos()
	{
		if (m_fieldInfos == null)
		{
			HashSet<FieldInfo> hashSet = new HashSet<FieldInfo>();
			m_lookupSets = new HashSet<FieldInfo>();
			foreach (Column value in Columns.Values)
			{
				hashSet.Add(FieldInfo.GetInformationForField(value.Name, this, ObjectSchemaStore, null));
				if (value.Properties.Lookup.LookupType == LookupType.TableOrQuery)
				{
					ColumnLookup lookup = value.Properties.Lookup;
					string fieldName = value.Name + ":" + lookup.ReferencedTable + ":" + lookup.BoundColumn + ":" + (lookup.DisplayColumn ?? lookup.BoundColumn);
					m_lookupSets.Add(FieldInfo.GetInformationForField(fieldName, this, ObjectSchemaStore, null));
				}
			}
			m_fieldInfos = hashSet;
			m_lookupParser = new LookupParser(m_lookupSets, ObjectSchemaStore);
			m_lookupSets.UnionWith(m_lookupParser.LookupSets);
			ModifyFormatInfoForLookupFields();
		}
		return m_fieldInfos;
	}

	public void PopulateFormatInfoForLookupFields()
	{
		GetAllFieldInfos();
	}

	private void ModifyFormatInfoForLookupFields()
	{
		foreach (FieldInfo lookupSet in m_lookupSets)
		{
			if (lookupSet.TerminalNodeObject != null)
			{
				string fieldName = lookupSet.FieldName;
				string[] array = fieldName.Split(':');
				if (Columns.ContainsKey(array[0]))
				{
					Column column = Columns[array[0]];
					column.Properties.Lookup.TerminalLookupFormatInfo = lookupSet.Format;
					column.Properties.Lookup.TerminalLookupCurrencySymbol = lookupSet.CurrencySymbol;
					column.Properties.Lookup.TerminalLookupDecimalPlacesToShow = lookupSet.DecimalPlaces;
				}
			}
		}
	}

	private void PopulateSchemaInfo(Application app, CurrentUser user, bool evaluateDefaultValues, bool validateColumnProperties)
	{
		long ticks = DateTime.Now.Ticks;
		try
		{
			SecureSqlCommand command = ((m_activeCommand != null) ? m_activeCommand : app.GetCommandScope(user, UserPrivileges.ReadMetadata).CreateCommand());
			QueryServerAndGetSchemaTables(command);
			if (m_readOnlyObjects == null)
			{
				m_readOnlyObjects = Application.GetReadOnlyObjects(command, includeExternalLinks: true);
			}
			bool isBaseTableReadOnly = IsReadOnlyTable(ObjectName);
			Table table = null;
			if (m_type == SqlSourceType.Table && Definition != null)
			{
				table = new Table();
				table.Name = ObjectName;
				CsdlCompiler csdlCompiler = new CsdlCompiler();
				csdlCompiler.CompileTableFromDefinition(table, Definition, new ValidateAccessCsdl(), m_activeCommand);
			}
			foreach (DataRow row in m_resultSet.Tables[1].Rows)
			{
				Column column = new QueryColumn(row, m_type, validateColumnProperties, new ValidateTableCsdlForHydrate());
				column.IsBaseTableReadOnly = isBaseTableReadOnly;
				Columns.Add(column.Name, column);
				if (column.IsIdentity)
				{
					m_identityColumn = column;
				}
				if (column.IsPrimaryKey)
				{
					m_keys.Add(column);
				}
				if (column.DefaultValue != null && evaluateDefaultValues)
				{
					column.DefaultValue.EvaluateDefaultValue(command);
				}
				if (table != null)
				{
					column.RequiredConstraintExist = TableHelper.IsRequiredColumnEnforcedThroughConstraintOnTable(table, column.Name);
				}
			}
			if (m_type == SqlSourceType.Procedure || m_type == SqlSourceType.InlineTVF || m_type == SqlSourceType.TVF)
			{
				PopulateSchemaInfoForTVFs(command);
			}
			if (m_type == SqlSourceType.InlineTVF)
			{
				PopulateSchemaInfoForQueries(m_resultSet, app, user);
			}
			if (m_type == SqlSourceType.View)
			{
				PopulateSchemaInfoForQueries(m_resultSet, app, user);
			}
			PerfmonUtilities.SetDurationTicks(PCID.AsDalGetObjectSchemaAverageDuration, PCID.AsDalGetObjectSchemaAverageDurationBase, ticks);
		}
		catch (SqlException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(140059u, ULSCat.msoulscat_ACCSRV_Design, ex2);
			throw;
		}
	}

	private void PopulateSchemaInfoForTVFs(SecureSqlCommand command)
	{
		ULS.SendTraceTag(2409997u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessObjectSchema.PopulateSchemaInfoForTVFs: Retrieving ParameterSchema for Object Name = '{0}', Type = '{1}'.", m_objectName, m_type);
		command.SetCommandText(SqlString.Format("SELECT * FROM {0} ({1})", SqlString.QualifiedIdentifier("AccessSystem", "GetParameterSchema"), SqlString.Value(m_objectName)), CommandType.Text);
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "PopulateSchemaInfoForTVFs"))
		{
			monitoredScopeToLogResponseData.AppendNote(command);
			using SqlDataReader reader = command.ExecuteReaderLogged();
			dataTable.Load(reader);
		}
		foreach (DataRow row in dataTable.Rows)
		{
			SqlParameter sqlParameter = new SqlParameter();
			sqlParameter.ParameterName = row["Name"].ToString();
			sqlParameter.SqlDbType = SqlUtil.GetSqlDbTypeFromString(row["Type"].ToString());
			sqlParameter.Size = DesignUtilities.GetUnicodeMaxLength(sqlParameter.SqlDbType, Convert.ToInt32(row["MaxLength"], CultureInfo.InvariantCulture));
			if (Convert.ToBoolean(row["IsOutput"], CultureInfo.InvariantCulture))
			{
				sqlParameter.Direction = ParameterDirection.Output;
			}
			else
			{
				sqlParameter.Direction = ParameterDirection.Input;
			}
			sqlParameter.Precision = (byte)row["Precision"];
			sqlParameter.Scale = (byte)row["Scale"];
			m_parameters.Add(sqlParameter);
		}
	}

	private void PopulateSchemaInfoForQueries(DataSet result, Application app, CurrentUser user)
	{
		DataRow[] array = result.Tables[1].Select(string.Format(CultureInfo.InvariantCulture, "QueryName = '{0}'", new object[1] { ObjectName }));
		if (array.Length == 0)
		{
			array = PopulateQueryColumnsAgain(ObjectName, app, user);
		}
		PopulateColumnExpressions(array);
		DataRow[] array2 = array;
		foreach (DataRow dataRow in array2)
		{
			QueryColumn queryColumn = m_columns[dataRow["QueryColumn"].ToString()] as QueryColumn;
			queryColumn.BaseTableName = dataRow["BaseTable"].ToString();
			queryColumn.BaseColumnName = dataRow["BaseColumn"].ToString();
			queryColumn.BaseAliasName = dataRow["BaseAlias"].ToString();
			queryColumn.ParentTableName = dataRow["ParentTable"].ToString();
			queryColumn.ParentColumnName = dataRow["ParentColumn"].ToString();
			if (string.IsNullOrEmpty(queryColumn.BaseTableName))
			{
				queryColumn.ComputedValue = new ComputedColumnValue(XElement.Parse(dataRow["Definition"].ToString()));
			}
			else
			{
				queryColumn.IsBaseTableReadOnly = IsReadOnlyTable(queryColumn.BaseTableName);
			}
			queryColumn.ParameterizedExpression = dataRow["SimpleDefinition"].ToString();
			queryColumn.IsDependent = !(bool)dataRow["IsUpdatable"];
			if (dataRow["Key"].ToString() == "FKEY")
			{
				queryColumn.IsForeignKey = true;
				string[] array3 = dataRow["FKeyDetails"].ToString().Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
				string[] array4 = array3;
				foreach (string item in array4)
				{
					queryColumn.ForeignKeyColumns.Add(item);
				}
			}
			if (dataRow["Key"].ToString() == "PKEY" && !m_keys.Contains(queryColumn))
			{
				queryColumn.IsPrimaryKey = true;
				m_keys.Add(queryColumn);
			}
			if (dataRow["DependentOn"] == null || string.IsNullOrEmpty(dataRow["DependentOn"].ToString()))
			{
				continue;
			}
			string[] array5 = dataRow["DependentOn"].ToString().Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array6 = array5;
			foreach (string key in array6)
			{
				string name = m_columnExpressions[key].Name;
				if (!m_dependentColumns.ContainsKey(name))
				{
					m_dependentColumns.Add(name, new List<QueryColumn>());
				}
				m_dependentColumns[name].Add(queryColumn);
			}
		}
	}

	private void PopulateColumnExpressions(DataRow[] rows)
	{
		m_columnExpressions = new Dictionary<string, QueryColumn>();
		foreach (DataRow dataRow in rows)
		{
			QueryColumn value = m_columns[dataRow["QueryColumn"].ToString()] as QueryColumn;
			m_columnExpressions[dataRow["SimpleDefinition"].ToString()] = value;
		}
	}

	private void QueryServerAndGetSchemaTables(SecureSqlCommand command)
	{
		if (m_resultSet == null)
		{
			m_resultSet = AccessObjectSchemaStore.GetObjectSchemaDataSet(command, new string[1] { ObjectName });
		}
		DataRow dataRow = m_resultSet.Tables[m_resultSet.Tables.Count - 1].Rows[0];
		if (dataRow["@id"] is DBNull)
		{
			throw new AccessException(AccessServerMessageId.AccessSqlException_CustomError50003, ObjectName);
		}
		GetTypeAndOrderByInformation(dataRow["@typeDescription"], dataRow["@orderBy"]);
		RetrieveObjectDefinitionFromSQLDataRow(dataRow["@definition"]);
		m_remotedSchemaTable = m_resultSet.Tables[0];
		if (m_remotedSchemaTable.Rows.Count == 1 && m_remotedSchemaTable.Select(string.Format(CultureInfo.InvariantCulture, " ObjectName = '{0}' ", new object[1] { StringUtilities.EscapeApostrophe(ObjectName) })).Length > 0)
		{
			m_type = SqlSourceType.LinkedTable;
		}
		ULS.SendTraceTag(304963u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "AccessObjectSchema.PopulateSchemaInfo: retrieved {0} data table(s). Object Name = '{1}', Type = '{2}'.", m_resultSet.Tables.Count, m_objectName, m_type);
	}

	private bool IsReadOnlyTable(string tableName)
	{
		if (!string.IsNullOrEmpty(tableName))
		{
			if (m_readOnlyObjects != null)
			{
				return m_readOnlyObjects.Contains(tableName);
			}
			return false;
		}
		return false;
	}

	private void GetTypeAndOrderByInformation(object type, object orderBy)
	{
		m_type = SqlUtil.GetSqlSourceType(type.ToString().Trim());
		if (!Convert.IsDBNull(orderBy))
		{
			m_orderBy = orderBy.ToString().Trim();
		}
	}

	private void RetrieveObjectDefinitionFromSQLDataRow(object definition)
	{
		if (!Convert.IsDBNull(definition))
		{
			m_objectDefinition = definition.ToString().Trim();
		}
	}

	private static DataRow[] PopulateQueryColumnsAgain(string ObjectName, Application app, CurrentUser user)
	{
		using DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		ApplicationCommandScope commandScope = app.GetCommandScope(user, UserPrivileges.ReadMetadata);
		using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlScript.SelectStatement(SqlString.Identifier("DEFINITION"), new string[2] { "AccessSystem", "OBJECTS" }, SqlString.Format("ObjectName = {0} AND ObjectTypeNumber = {1}", SqlString.Value(ObjectName), SqlString.Value(100)));
		secureSqlCommand.CommandText += SqlString.LineBreak;
		secureSqlCommand.CommandText += SqlString.Constant("SELECT * FROM [AccessSystem].[QueryColumns]") + SqlString.LineBreak + SqlString.Constant("SELECT TABLE_NAME, COLUMN_NAME FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS K INNER JOIN SYS.KEY_CONSTRAINTS AS C ON K.CONSTRAINT_NAME = C.NAME WHERE (C.TYPE = 'PK') ");
		secureSqlCommand.FillLogged(dataSet, commandScope);
		string definition = (string)dataSet.Tables[0].Rows[0]["DEFINITION"];
		Query query = new Query();
		QueryObject queryObject = query.CompileFromDefinition(ObjectName, string.Empty, definition);
		QueryColumnsPopulator queryColumnsPopulator = new QueryColumnsPopulator(secureSqlCommand);
		queryColumnsPopulator.QueryColumns = dataSet.Tables[1];
		queryColumnsPopulator.KeyColumns = dataSet.Tables[2];
		queryColumnsPopulator.PopulateQueryColumns(queryObject);
		queryColumnsPopulator.CreateOrUpdateShimQuery(SqlSourceType.View, create: true);
		return queryColumnsPopulator.GetQueryColumns();
	}

	internal void GetLookupExternalLinks()
	{
		if (m_type != SqlSourceType.Table && m_type != SqlSourceType.View && m_type != SqlSourceType.InlineTVF)
		{
			return;
		}
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		List<string> list = new List<string>();
		foreach (Column value in m_columns.Values)
		{
			if (value.Properties.Lookup.LookupType == LookupType.TableOrQuery && !list.Contains(value.Properties.Lookup.ReferencedTable) && ObjectName != value.Properties.Lookup.ReferencedTable)
			{
				list.Add(value.Properties.Lookup.ReferencedTable);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		IList<SqlString> list2 = new List<SqlString>(list.Count);
		foreach (string item in list)
		{
			AccessObjectSchema objectSchemaWithCommand = ObjectSchemaStore.GetObjectSchemaWithCommand(item, m_activeCommand);
			if (objectSchemaWithCommand != null)
			{
				foreach (DataRow row in objectSchemaWithCommand.RemotedSchemaTable.Rows)
				{
					m_remotedSchemaTable.Rows.Add(row.ItemArray);
				}
			}
			else
			{
				list2.Add(SqlString.Value(item));
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		m_activeCommand.SetCommandText(SqlString.Format("\r\n\t\t\t\t\t\t\t\t\t\t\t\tSELECT * FROM {0} WHERE DependentObjectName IN ({1})", SqlString.QualifiedIdentifier("AccessSystem", "GetRemotingSchemaCache"), list2.SeparateBy(",")), CommandType.Text);
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ADS, SqlOperation.ExecuteReader, "AccessObjectSchema:GetRemotingSchemaCache"))
		{
			monitoredScopeToLogResponseData.AppendNote(m_activeCommand);
			using SqlDataReader reader = m_activeCommand.ExecuteReaderLogged();
			dataTable.Load(reader);
		}
		foreach (DataRow row2 in dataTable.Rows)
		{
			m_remotedSchemaTable.Rows.Add(row2.ItemArray);
		}
	}
}
