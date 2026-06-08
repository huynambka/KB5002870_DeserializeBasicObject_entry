using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Database;
using Microsoft.Office.Project.Server.Database.Upgrade;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Administration;

internal class TargetDatabaseObjectProvider : IDatabaseObjectProvider
{
	private IProjectServerSqlSession _session;

	private bool _initialized;

	private Dictionary<string, IDatabaseObject> _allObjectsFromDatabase = new Dictionary<string, IDatabaseObject>(StringComparer.OrdinalIgnoreCase);

	public IEnumerable<string> SprocAndFunctionNames { get; private set; }

	public IEnumerable<string> ViewNames { get; private set; }

	public IEnumerable<string> ViewIndexNames { get; private set; }

	private string UserTypeQuery => string.Format("select ss.name as schemaName, st.name as typeName, st.is_table_type\r\n                      from sys.types st \r\n                          inner join sys.schemas ss on st.schema_id = ss.schema_id\r\n                      where st.is_user_defined = 1 and st.is_table_type = 1 and ss.name in ('{0}')\r\n                      order by st.user_type_id;", string.Join("','", ProjectSchemas));

	private string TableTypeQuery => string.Format("select\r\n                    SCHEMA_NAME(stt.schema_id) as schemaName,\r\n                    stt.name as tableTypeName,\r\n                    sc.name as columnName,\r\n                    sc.is_nullable as isNullable,\r\n                    SCHEMA_NAME(st.schema_id) as columnTypeSchemaName,\r\n                    st.name as columnTypeName,\r\n                    sc.max_length as maxLength,\r\n                    sc.precision as precision,\r\n                    sc.scale as scale,\r\n                    dc.definition as defaultValue\r\n                from sys.table_types stt\r\n                    join sys.columns sc on sc.object_id = stt.type_table_object_id\r\n                    join sys.types st on sc.user_type_id = st.user_type_id\r\n                    left join sys.default_constraints dc on dc.parent_object_id = sc.object_id and dc.parent_column_id = sc.column_id\r\n                where SCHEMA_NAME(stt.schema_id) in ('{0}')\r\n                order by schemaName, stt.name, sc.column_id;", string.Join("','", ProjectSchemas));

	private string TableTypeConstraintsQuery => string.Format("select\r\n                    ss.name as schemaName,\r\n                    stt.name as tableTypeName,\r\n                    skc.type as constraintType,\r\n                    si.index_id as indexId,\r\n                    si.type as indexType\r\n                from sys.table_types stt\r\n                    inner join sys.schemas ss on stt.schema_id = ss.schema_id\r\n                    inner join sys.key_constraints skc on stt.type_table_object_id = skc.parent_object_id\r\n                    inner join sys.indexes si on si.name = skc.name\r\n                where ss.name in ('{0}');", string.Join("','", ProjectSchemas));

	private string TableTypeConstraintColumnsQuery => string.Format("select\r\n                    ss.name as schemaName,\r\n                    stt.name as tableTypeName,\r\n                    sc.name as columnName,\r\n                    si.index_id as indexId,\r\n                    sic.is_descending_key as isDescending\r\n                from sys.table_types stt\r\n                    inner join sys.schemas ss on stt.schema_id = ss.schema_id                \r\n                    inner join sys.key_constraints skc on stt.type_table_object_id = skc.parent_object_id\r\n                    inner join sys.indexes si on si.name = skc.name\r\n                    inner join sys.index_columns sic on sic.object_id = si.object_id and sic.index_id = si.index_id\r\n                    inner join sys.columns sc on sc.object_id = stt.type_table_object_id and sc.column_id = sic.column_id\r\n                where ss.name in ('{0}')\r\n                order by stt.name, si.index_id, sic.key_ordinal;", string.Join("','", ProjectSchemas));

	private string UserDefinedDataTypesQuery => string.Format("select ss.name as schemaName,\r\n                    st.name as typeName,\r\n                    st.is_nullable as isNullable,\r\n                    st.max_length as maxLength,\r\n                    st.precision as precision,\r\n                    st.scale as scale,\r\n                    st2ss.name as datatypeSchemaName,\r\n                    st2.name as datatypeName\r\n                from sys.types st\r\n                inner join sys.types st2 on st.system_type_id = st2.user_type_id\r\n                inner join sys.schemas st2ss on st2ss.schema_id = st2.schema_id\r\n                inner join sys.schemas ss on st.schema_id = ss.schema_id\r\n                where st.is_user_defined = 1 and st.is_table_type = 0 and ss.name in ('{0}')\r\n                order by st.user_type_id;", string.Join("','", ProjectSchemas));

	private string StoredProceduresQuery => string.Format("select\r\n                so.type as type,\r\n                ss.name as schemaName,\r\n                so.name as name,\r\n                sm.definition as definition\r\n                from sys.sql_modules sm\r\n                    inner join sys.objects so on so.object_id = sm.object_id\r\n                    inner join sys.schemas ss on ss.schema_id = so.schema_id\r\n                where ss.name in ('{0}')", string.Join("','", ProjectSchemas));

	private string ViewsQuery => string.Format("select\r\n                SCHEMA_NAME(schema_id) as schemaName,\r\n                v.name as name,\r\n                m.definition as definition\r\n                from sys.views v\r\n                inner join sys.sql_modules m on m.object_id = v.object_id\r\n                where SCHEMA_NAME(schema_id) in ('{0}')", string.Join("','", ProjectSchemas));

	private string ViewIndexColumnsQuery => string.Format("select\r\n                    si.object_id,\r\n                    si.index_id,\r\n                    sc.name as columnName, \r\n                    sic.is_descending_key,\r\n                    sic.is_included_column\r\n                from sys.indexes si\r\n                join sys.objects so on so.object_id = si.object_id\r\n                join sys.index_columns sic on sic.object_id = si.object_id and sic.index_id = si.index_id\r\n                join sys.columns sc on sc.object_id = si.object_id and sc.column_id = sic.column_id\r\n                where so.type = 'V' and SCHEMA_NAME(schema_id) in ('{0}')\r\n                order by sic.is_included_column, sic.key_ordinal", string.Join("','", ProjectSchemas));

	private string ViewIndexesQuery => string.Format("select\r\n                    si.object_id,\r\n                    si.index_id,\r\n                    ss.name as schemaName,\r\n                    si.name as indexName,\r\n                    so.name as viewName,\r\n                    si.type,\r\n                    si.is_primary_key,\r\n                    si.is_unique,\r\n                    si.filter_definition\r\n                from sys.indexes si\r\n                join sys.objects so on so.object_id = si.object_id\r\n                join sys.schemas ss on ss.schema_id = so.schema_id\r\n                where so.type = 'V' and ss.name in ('{0}')", string.Join("','", ProjectSchemas));

	private string StatisticsQuery => string.Format("select\r\n                    object_id,\r\n                    stats_id,\r\n                    auto_created,\r\n                    name as stats_name,\r\n                    OBJECT_SCHEMA_NAME(object_id) as schema_name,\r\n                    OBJECT_NAME(object_id) as target_name,\r\n                    filter_definition,\r\n                    no_recompute\r\n                from sys.stats\r\n                where OBJECT_SCHEMA_NAME(object_id) in ('{0}')\r\n                      and name not in (select name from sys.indexes where OBJECT_SCHEMA_NAME(object_id) in ('{0}') and name is not null)", string.Join("','", ProjectSchemas));

	private string StatisticsColumnsQuery => string.Format("select\r\n                    object_id, \r\n                    stats_id, \r\n                    COL_NAME(object_id, column_id) as column_name\r\n                from sys.stats_columns\r\n                where OBJECT_SCHEMA_NAME(object_id) in ('{0}')\r\n                order by object_id, stats_id, stats_column_id", string.Join("','", ProjectSchemas));

	private string DependenciesQuery => string.Format("select distinct\r\n                    so_referencing.type referencing_type,\r\n                    OBJECT_SCHEMA_NAME(so_referencing.object_id) referencing_schemaname,\r\n                    so_referencing.name referencing_name,\r\n                    so_referenced.type referenced_type,\r\n                    OBJECT_SCHEMA_NAME(so_referenced.object_id) referenced_schemaname,\r\n                    so_referenced.name referenced_name\r\n                from sys.sql_expression_dependencies sed\r\n                    join sys.objects so_referencing on sed.referencing_id = so_referencing.object_id\r\n                    join sys.objects so_referenced on sed.referenced_id = so_referenced.object_id\r\n                where\r\n                    so_referencing.type in ('P', 'FN', 'IF', 'TF', 'V') and\r\n                    so_referenced.type in ('P', 'FN', 'IF', 'TF', 'V') and\r\n                    OBJECT_SCHEMA_NAME(so_referenced.object_id) in ('{0}') and\r\n                    OBJECT_SCHEMA_NAME(so_referencing.object_id) in ('{0}')\r\n                ", string.Join("','", ProjectSchemas));

	private string UserTypeDependencyQuery => string.Format("( -- functions and procedures\r\n                select\r\n                  SCHEMA_NAME(o.schema_id) referencing_schemaname,\r\n                  o.name referencing_name,\r\n                  SCHEMA_NAME(t.schema_id) referenced_schemaname,\r\n                  d.referenced_entity_name referenced_name\r\n                from sys.sql_expression_dependencies d \r\n                join sys.objects o on d.referencing_id = o.object_id\r\n                join sys.types t on t.user_type_id = d.referenced_id\r\n                where d.referenced_class = 6 -- 6 = user type\r\n                  and o.type in ('FN','IF','TF', 'P')\r\n                  and t.is_user_defined = 1 and\r\n                      SCHEMA_NAME(o.schema_id) in ('{0}') and\r\n                      SCHEMA_NAME(t.schema_id) in ('{0}')\r\n                )\r\n                union\r\n                ( -- views\r\n                select\r\n                  SCHEMA_NAME(v.schema_id) referencing_schemaname, \r\n                  v.name referencing_name, \r\n                  SCHEMA_NAME(t.schema_id) referenced_schemaname, \r\n                  t.name referenced_name \r\n                from sys.views v \r\n                join sys.columns c on c.object_id = v.object_id\r\n                join sys.types t on t.user_type_id = c.user_type_id\r\n                where t.is_user_defined = 1 and\r\n                      SCHEMA_NAME(v.schema_id) in ('{0}') and\r\n                      SCHEMA_NAME(t.schema_id) in ('{0}')\r\n                )", string.Join("','", ProjectSchemas));

	private string[] ProjectSchemas => new string[6]
	{
		DataStoreEnum.DiagnosticStore.GetSchemaName(DatabaseType.Content),
		DataStoreEnum.PublishedStore.GetSchemaName(DatabaseType.Content),
		DataStoreEnum.ReportingStore.GetSchemaName(DatabaseType.Content),
		DataStoreEnum.TypeStore.GetSchemaName(DatabaseType.Content),
		DataStoreEnum.VersionsStore.GetSchemaName(DatabaseType.Content),
		DataStoreEnum.WorkingStore.GetSchemaName(DatabaseType.Content)
	};

	public TargetDatabaseObjectProvider(IProjectServerSqlSession session)
	{
		_session = session;
	}

	public void Initialize()
	{
		if (_initialized)
		{
			return;
		}
		Dictionary<string, UserType> userTypes = null;
		Dictionary<string, UserDefinedDataType> userDefinedDataTypes = null;
		Dictionary<string, StoredProcedure> storedProcedures = null;
		Dictionary<string, View> views = null;
		Dictionary<string, ViewIndex> viewIndexes = null;
		Dictionary<string, StatisticsDefinition> statistics = null;
		IEnumerable<Tuple<string, string>> dependencies = null;
		IEnumerable<Tuple<string, string>> typeDependencies = null;
		Guid correlationId = ULS.CorrelationGetVisibleID();
		Parallel.Invoke(delegate
		{
			ULS.CorrelationStart(correlationId);
			userTypes = GetUserTypesFromTargetDatabase();
			ULS.CorrelationEnd();
		}, delegate
		{
			ULS.CorrelationStart(correlationId);
			userDefinedDataTypes = GetUserDefinedDataTypesFromTargetDatabase();
			ULS.CorrelationEnd();
		}, delegate
		{
			ULS.CorrelationStart(correlationId);
			storedProcedures = GetStoredProceduresFromTargetDatabase();
			ULS.CorrelationEnd();
		}, delegate
		{
			ULS.CorrelationStart(correlationId);
			dependencies = GetDependenciesFromTargetDatabase();
			ULS.CorrelationEnd();
		}, delegate
		{
			ULS.CorrelationStart(correlationId);
			views = GetViewsFromTargetDatabase();
			ULS.CorrelationEnd();
		}, delegate
		{
			ULS.CorrelationStart(correlationId);
			typeDependencies = GetUserTypeDependenciesFromTargetDatabase();
			ULS.CorrelationEnd();
		}, delegate
		{
			ULS.CorrelationStart(correlationId);
			viewIndexes = GetViewIndexesFromTargetDatabase();
			ULS.CorrelationEnd();
		}, delegate
		{
			ULS.CorrelationStart(correlationId);
			statistics = GetStatisticsFromTargetDatabase();
			ULS.CorrelationEnd();
		});
		foreach (KeyValuePair<string, UserType> item2 in userTypes)
		{
			_allObjectsFromDatabase.Add(item2.Key, item2.Value);
		}
		foreach (KeyValuePair<string, UserDefinedDataType> item3 in userDefinedDataTypes)
		{
			_allObjectsFromDatabase.Add(item3.Key, item3.Value);
		}
		foreach (KeyValuePair<string, StoredProcedure> item4 in storedProcedures)
		{
			_allObjectsFromDatabase.Add(item4.Key, item4.Value);
		}
		foreach (KeyValuePair<string, View> item5 in views)
		{
			_allObjectsFromDatabase.Add(item5.Key, item5.Value);
		}
		foreach (KeyValuePair<string, ViewIndex> item6 in viewIndexes)
		{
			_allObjectsFromDatabase.Add(item6.Key, item6.Value);
		}
		foreach (KeyValuePair<string, StatisticsDefinition> item7 in statistics)
		{
			_allObjectsFromDatabase.Add(item7.Key, item7.Value);
		}
		SprocAndFunctionNames = storedProcedures.Keys;
		ViewNames = views.Keys;
		ViewIndexNames = viewIndexes.Keys;
		IDatabaseObject value;
		IDatabaseObject value2;
		foreach (Tuple<string, string> item8 in dependencies)
		{
			if (_allObjectsFromDatabase.TryGetValue(item8.Item2, out value))
			{
				if (_allObjectsFromDatabase.TryGetValue(item8.Item1, out value2))
				{
					value.AddReferencingEntity(value2);
					continue;
				}
				throw new InvalidOperationException("unknown referencing object in database: " + item8.Item1 + " is referencing object " + item8.Item2);
			}
			throw new InvalidOperationException("unknown referenced object in database: " + item8.Item2 + " is referenced by object " + item8.Item1);
		}
		foreach (Tuple<string, string> item9 in typeDependencies)
		{
			string item = item9.Item2;
			if (_allObjectsFromDatabase.TryGetValue(item, out value))
			{
				if (_allObjectsFromDatabase.TryGetValue(item9.Item1, out value2))
				{
					value.AddReferencingEntity(value2);
					continue;
				}
				throw new InvalidOperationException("unknown referencing object in database: " + item9.Item1);
			}
			throw new InvalidOperationException("unknown referenced object in database: " + item9.Item2);
		}
		_initialized = true;
	}

	public IDictionary<string, IDatabaseObject> GetDatabaseObjects()
	{
		if (!_initialized)
		{
			throw new InvalidOperationException("provider not initialized");
		}
		return _allObjectsFromDatabase;
	}

	protected virtual Dictionary<string, UserType> GetUserTypesFromTargetDatabase()
	{
		Dictionary<string, UserType> userTypeDictionary = new Dictionary<string, UserType>();
		string monitoredScopeName = "get user types from target database";
		ProcessSqlReader(monitoredScopeName, UserTypeQuery, delegate(IProjectServerDataReader reader)
		{
			string schemaName = (string)reader["schemaName"];
			string typeName = (string)reader["typeName"];
			UserType userType = new UserType(schemaName, typeName, null);
			userTypeDictionary.Add(userType.KeyName, userType);
		});
		monitoredScopeName = "get table type columns from target database";
		ProcessSqlReader(monitoredScopeName, TableTypeQuery, delegate(IProjectServerDataReader reader)
		{
			string text = (string)reader["schemaName"];
			string text2 = (string)reader["tableTypeName"];
			string columnIdentifier = (string)reader["columnName"];
			bool isNullable = Convert.ToBoolean(reader["isNullable"]);
			string columnTypeSchemaName = (string)reader["columnTypeSchemaName"];
			string columnTypeName = (string)reader["columnTypeName"];
			int maxLength = Convert.ToInt32(reader["maxLength"]);
			int precision = Convert.ToInt32(reader["precision"]);
			int scale = Convert.ToInt32(reader["scale"]);
			string defaultValue = StripEnclosingParentheses(reader["defaultValue"].ToString());
			string key = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { text, text2 });
			if (userTypeDictionary.TryGetValue(key, out var value))
			{
				Microsoft.Office.Project.Server.Database.Upgrade.ColumnDefinition columnDefinition = new Microsoft.Office.Project.Server.Database.Upgrade.ColumnDefinition(columnIdentifier, columnTypeSchemaName, columnTypeName, isNullable, maxLength, precision, scale, defaultValue);
				value.AddColumnDefinition(columnDefinition);
			}
		});
		monitoredScopeName = "get table type key constraints from target database";
		ProcessSqlReader(monitoredScopeName, TableTypeConstraintsQuery, delegate(IProjectServerDataReader reader)
		{
			string text = (string)reader["schemaName"];
			string text2 = (string)reader["tableTypeName"];
			string constraintType = (string)reader["constraintType"];
			int indexId = Convert.ToInt32(reader["indexId"]);
			int indexType = Convert.ToInt32(reader["indexType"]);
			string key = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { text, text2 });
			if (userTypeDictionary.TryGetValue(key, out var value))
			{
				value.AddConstraint(constraintType, indexId, indexType);
			}
		});
		monitoredScopeName = "get table type key constraint columns from target database";
		ProcessSqlReader(monitoredScopeName, TableTypeConstraintColumnsQuery, delegate(IProjectServerDataReader reader)
		{
			string text = (string)reader["schemaName"];
			string text2 = (string)reader["tableTypeName"];
			string constraintColumn = (string)reader["columnName"];
			int indexId = Convert.ToInt32(reader["indexId"]);
			bool flag = Convert.ToBoolean(reader["isDescending"]);
			string key = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { text, text2 });
			if (userTypeDictionary.TryGetValue(key, out var value))
			{
				value.AddConstraintColumn(indexId, constraintColumn, !flag);
			}
		});
		return userTypeDictionary;
	}

	private string StripEnclosingParentheses(string value)
	{
		if (string.IsNullOrEmpty(value) || !value.StartsWith("(", StringComparison.OrdinalIgnoreCase) || !value.EndsWith(")", StringComparison.OrdinalIgnoreCase))
		{
			return value;
		}
		return StripEnclosingParentheses(value.Substring(1, value.Length - 2));
	}

	protected virtual Dictionary<string, UserDefinedDataType> GetUserDefinedDataTypesFromTargetDatabase()
	{
		Dictionary<string, UserDefinedDataType> userDefinedDataTypeDictionary = new Dictionary<string, UserDefinedDataType>();
		ProcessSqlReader("get user defined data types from target database", UserDefinedDataTypesQuery, delegate(IProjectServerDataReader reader)
		{
			string schemaName = (string)reader["schemaName"];
			string typeName = (string)reader["typeName"];
			bool isNullable = Convert.ToBoolean(reader["isNullable"]);
			int maxLength = Convert.ToInt32(reader["maxLength"]);
			int precision = Convert.ToInt32(reader["precision"]);
			int scale = Convert.ToInt32(reader["scale"]);
			string datatypeSchemaName = (string)reader["datatypeSchemaName"];
			string datatypeName = (string)reader["datatypeName"];
			UserDefinedDataType userDefinedDataType = UserDefinedDataType.CreateInstance(schemaName, typeName, isNullable, maxLength, precision, scale, datatypeSchemaName, datatypeName);
			userDefinedDataTypeDictionary.Add(userDefinedDataType.KeyName, userDefinedDataType);
		});
		return userDefinedDataTypeDictionary;
	}

	protected virtual Dictionary<string, StoredProcedure> GetStoredProceduresFromTargetDatabase()
	{
		Dictionary<string, StoredProcedure> storedProcedureDictionary = new Dictionary<string, StoredProcedure>();
		string monitoredScopeName = "get stored procedures from target database";
		ProcessSqlReader(monitoredScopeName, StoredProceduresQuery, delegate(IProjectServerDataReader reader)
		{
			string text = ((string)reader["type"]).Trim();
			string schemaName = (string)reader["schemaName"];
			string storedProcedureName = (string)reader["name"];
			string body = (string)reader["definition"];
			switch (text)
			{
			case "P":
			{
				StoredProcedure storedProcedure2 = new StoredProcedure(schemaName, storedProcedureName, body, ProgrammabilityObjectType.StoredProcedure);
				storedProcedureDictionary.Add(storedProcedure2.KeyName, storedProcedure2);
				break;
			}
			case "FN":
			case "IF":
			case "TF":
			{
				StoredProcedure storedProcedure = new StoredProcedure(schemaName, storedProcedureName, body, ProgrammabilityObjectType.Function);
				storedProcedureDictionary.Add(storedProcedure.KeyName, storedProcedure);
				break;
			}
			}
		});
		return storedProcedureDictionary;
	}

	protected virtual Dictionary<string, View> GetViewsFromTargetDatabase()
	{
		Dictionary<string, View> viewsDictionary = new Dictionary<string, View>();
		string monitoredScopeName = "get views from target database";
		ProcessSqlReader(monitoredScopeName, ViewsQuery, delegate(IProjectServerDataReader reader)
		{
			string schemaName = (string)reader["schemaName"];
			string viewName = (string)reader["name"];
			string body = (string)reader["definition"];
			View view = new View(schemaName, viewName, body);
			viewsDictionary.Add(view.KeyName, view);
		});
		return viewsDictionary;
	}

	protected virtual Dictionary<string, ViewIndex> GetViewIndexesFromTargetDatabase()
	{
		Dictionary<string, ViewIndex> viewIndexesDictionary = new Dictionary<string, ViewIndex>();
		Dictionary<Tuple<int, int>, List<ViewIndexColumn>> indexColumnsByIndexId = new Dictionary<Tuple<int, int>, List<ViewIndexColumn>>();
		Dictionary<Tuple<int, int>, List<string>> includeColumnsByIndexId = new Dictionary<Tuple<int, int>, List<string>>();
		ProcessSqlReader("get view index columns from target database", ViewIndexColumnsQuery, delegate(IProjectServerDataReader reader)
		{
			int item = (int)reader["object_id"];
			int item2 = (int)reader["index_id"];
			string text = (string)reader["columnName"];
			bool flag = (bool)reader["is_descending_key"];
			bool flag2 = (bool)reader["is_included_column"];
			Tuple<int, int> key = Tuple.Create(item, item2);
			if (!flag2)
			{
				if (!indexColumnsByIndexId.TryGetValue(key, out var value))
				{
					value = (indexColumnsByIndexId[key] = new List<ViewIndexColumn>());
				}
				value.Add(new ViewIndexColumn
				{
					ColumnIdentifier = text,
					IsAscending = !flag
				});
			}
			else
			{
				if (!includeColumnsByIndexId.TryGetValue(key, out var value2))
				{
					value2 = (includeColumnsByIndexId[key] = new List<string>());
				}
				value2.Add(text);
			}
		});
		ProcessSqlReader("get view indexes from target database", ViewIndexesQuery, delegate(IProjectServerDataReader reader)
		{
			int item = (int)reader["object_id"];
			int item2 = (int)reader["index_id"];
			string schemaName = (string)reader["schemaName"];
			string indexName = (string)reader["indexName"];
			string viewName = (string)reader["viewName"];
			byte b = (byte)reader["type"];
			bool isPrimaryKey = (bool)reader["is_primary_key"];
			bool isUnique = (bool)reader["is_unique"];
			string filterDefinition = reader["filter_definition"] as string;
			Tuple<int, int> key = Tuple.Create(item, item2);
			indexColumnsByIndexId.TryGetValue(key, out var value);
			includeColumnsByIndexId.TryGetValue(key, out var value2);
			ViewIndex viewIndex = new ViewIndex(schemaName, indexName, viewName, b == 1, isPrimaryKey, isUnique, filterDefinition, value, value2, null);
			viewIndexesDictionary.Add(viewIndex.KeyName, viewIndex);
		});
		return viewIndexesDictionary;
	}

	protected virtual Dictionary<string, StatisticsDefinition> GetStatisticsFromTargetDatabase()
	{
		Dictionary<string, StatisticsDefinition> statisticsDictionary = new Dictionary<string, StatisticsDefinition>();
		string monitoredScopeName = "get statistics from target database";
		Dictionary<Tuple<int, int>, List<string>> statisticsColumnsByStatisticId = new Dictionary<Tuple<int, int>, List<string>>();
		ProcessSqlReader(monitoredScopeName, StatisticsColumnsQuery, delegate(IProjectServerDataReader reader)
		{
			int item = (int)reader["object_id"];
			int item2 = (int)reader["stats_id"];
			string item3 = (string)reader["column_name"];
			Tuple<int, int> key = Tuple.Create(item, item2);
			if (!statisticsColumnsByStatisticId.TryGetValue(key, out var value))
			{
				value = (statisticsColumnsByStatisticId[key] = new List<string>());
			}
			value.Add(item3);
		});
		ProcessSqlReader(monitoredScopeName, StatisticsQuery, delegate(IProjectServerDataReader reader)
		{
			int item = (int)reader["object_id"];
			int item2 = (int)reader["stats_id"];
			bool autoCreated = (bool)reader["auto_created"];
			string name = (string)reader["stats_name"];
			string text = (string)reader["schema_name"];
			string text2 = (string)reader["target_name"];
			string filter = reader["filter_definition"] as string;
			bool noRecompute = (bool)reader["no_recompute"];
			Tuple<int, int> key = Tuple.Create(item, item2);
			statisticsColumnsByStatisticId.TryGetValue(key, out var value);
			StatisticsDefinition statisticsDefinition = new StatisticsDefinition(name, null, value, text + "." + text2, filter, noRecompute, autoCreated);
			statisticsDictionary.Add(statisticsDefinition.KeyName, statisticsDefinition);
		});
		return statisticsDictionary;
	}

	protected virtual IEnumerable<Tuple<string, string>> GetDependenciesFromTargetDatabase()
	{
		List<Tuple<string, string>> dependencyList = new List<Tuple<string, string>>();
		string monitoredScopeName = "get dependencies from target database";
		ProcessSqlReader(monitoredScopeName, DependenciesQuery, delegate(IProjectServerDataReader reader)
		{
			string text = Convert.ToString(reader["referencing_schemaname"]);
			string text2 = Convert.ToString(reader["referencing_name"]);
			string item = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { text, text2 });
			string text3 = Convert.ToString(reader["referenced_schemaname"]);
			string text4 = Convert.ToString(reader["referenced_name"]);
			string item2 = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { text3, text4 });
			Tuple<string, string> item3 = new Tuple<string, string>(item, item2);
			dependencyList.Add(item3);
		});
		return dependencyList;
	}

	protected virtual IEnumerable<Tuple<string, string>> GetUserTypeDependenciesFromTargetDatabase()
	{
		List<Tuple<string, string>> userTypeDependencyList = new List<Tuple<string, string>>();
		string monitoredScopeName = "get user type dependencies from target database";
		ProcessSqlReader(monitoredScopeName, UserTypeDependencyQuery, delegate(IProjectServerDataReader reader)
		{
			string text = Convert.ToString(reader["referencing_schemaname"]);
			string text2 = Convert.ToString(reader["referencing_name"]);
			string item = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { text, text2 });
			string text3 = Convert.ToString(reader["referenced_schemaname"]);
			string text4 = Convert.ToString(reader["referenced_name"]);
			string item2 = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { text3, text4 });
			Tuple<string, string> item3 = new Tuple<string, string>(item, item2);
			userTypeDependencyList.Add(item3);
		});
		return userTypeDependencyList;
	}

	private void ProcessSqlReader(string monitoredScopeName, string sqlCommandText, Action<IProjectServerDataReader> processRowAction)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(monitoredScopeName);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandTimeout = 1800;
			sqlCommand.CommandText = sqlCommandText;
			using IProjectServerDataReader projectServerDataReader = _session.ExecuteCommandDataReader(sqlCommand, CommandBehavior.SingleResult);
			while (projectServerDataReader.Read())
			{
				processRowAction(projectServerDataReader);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
