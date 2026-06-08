using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.SharedClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Data;

internal sealed class AccessObjectSchemaStore : IDisposable
{
	internal static SqlString s_ObjectSchemaCommandWithDefinition = SqlString.Format("SELECT\r\n\t\t\t\t\t\t\t\t\t@id = {0}.[ObjectSelect].[ID], \r\n\t\t\t\t\t\t\t\t\t@typeDescription = {0}.[ObjectSelect].[TypeDescription], \r\n\t\t\t\t\t\t\t\t\t@orderBy = {0}.[ObjectSelect].[OrderBy],\r\n\t\t\t\t\t\t\t\t\t@definition = {0}.[ObjectSelect].[Definition]\r\n\t\t\t\t\t\t\t\tFROM\r\n\t\t\t\t\t\t\t\t\t{0}.[ObjectSelect]\r\n\t\t\t\t\t\t\t\tWHERE\r\n\t\t\t\t\t\t\t\t\t[ObjectName] = @objectName AND\r\n\t\t\t\t\t\t\t\t\t[ObjectTypeNumber] IN ({1}, {2});", SqlString.Identifier("AccessSystem"), SqlString.Constant("100"), SqlString.Constant("101"));

	private Application m_currentApplication;

	private CurrentUser m_currentUser;

	private ConcurrentDictionary<string, IDictionary<string, FieldSchema>> m_fieldSchemaStore;

	private ConcurrentDictionary<string, AccessObjectSchema> m_objectSchemaStore;

	internal IDictionary<string, AccessObjectSchema> ObjectSchemaDictionary => m_objectSchemaStore;

	internal static DataSet GetObjectSchemaDataSet(SecureSqlCommand command, string[] sources)
	{
		IList<SqlString> list = new List<SqlString>(sources.Length);
		foreach (string value in sources)
		{
			list.Add(SqlString.Value(value));
		}
		string text = "DECLARE @id int, @typeDescription nvarchar(2), \r\n\t\t\t\t\t\t\t\t\t\t\t\t\t\t@orderBy nvarchar(max), \r\n\t\t\t\t\t\t\t\t\t\t\t\t\t\t@objectName nvarchar (128),\r\n\t\t\t\t\t\t\t\t\t\t\t\t\t\t@definition nvarchar (max)";
		command.CommandText = SqlString.Format(text + "SELECT * FROM {0}.[GetRemotingSchemaCache] WHERE [DependentObjectName] IN ({1}); SELECT * FROM {0}.[GetFieldSchemaCache] WHERE [ObjectName] IN ({1}); ", SqlString.Identifier("AccessSystem"), list.SeparateBy(","));
		foreach (SqlString item in list)
		{
			command.CommandText += GetCommandTextToFetchObjectSchemaWithDefinition(item);
		}
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		command.FillLogged(dataSet);
		return dataSet;
	}

	private static SqlString GetCommandTextToFetchObjectSchemaWithDefinition(SqlString dataSource)
	{
		SqlString empty = SqlString.Empty;
		empty += SqlString.Format("SET @id = NULL; SET @typeDescription = NULL; SET @orderBy = NULL; SET @objectName  = {0}; SET @definition = NULL; ", dataSource);
		empty += s_ObjectSchemaCommandWithDefinition;
		empty += SqlString.Constant(" SELECT\t@id as N'@id', @typeDescription as N'@typeDescription', @orderBy as N'@orderBy', @definition as N'@definition';");
		return empty + SqlString.LineBreak;
	}

	public AccessObjectSchemaStore(Application app, CurrentUser user)
	{
		m_currentApplication = app;
		m_currentUser = user;
		m_objectSchemaStore = new ConcurrentDictionary<string, AccessObjectSchema>();
		m_fieldSchemaStore = new ConcurrentDictionary<string, IDictionary<string, FieldSchema>>();
	}

	public void Dispose()
	{
		foreach (AccessObjectSchema value in m_objectSchemaStore.Values)
		{
			value.Dispose();
		}
	}

	internal AccessObjectSchema GetObjectSchema(string sourceName)
	{
		return GetObjectSchemaWithCommand(sourceName, null);
	}

	internal AccessObjectSchema GetObjectSchemaWithCommand(string sourceName, SecureSqlCommand activeCommand)
	{
		if (m_objectSchemaStore.ContainsKey(sourceName))
		{
			return m_objectSchemaStore[sourceName];
		}
		AccessObjectSchema objectSchemaFromSQL = GetObjectSchemaFromSQL(sourceName, activeCommand);
		m_objectSchemaStore[sourceName] = objectSchemaFromSQL;
		objectSchemaFromSQL.GetLookupExternalLinks();
		return objectSchemaFromSQL;
	}

	internal void AddObjectSchema(string sourceName, AccessObjectSchema schema)
	{
		if (!m_objectSchemaStore.ContainsKey(sourceName))
		{
			m_objectSchemaStore[sourceName] = schema;
		}
	}

	internal IDictionary<string, IDictionary<string, FieldSchema>> GetMultipleFieldSchemas(IEnumerable<SourceInfo> sourceInfos)
	{
		IDictionary<string, IDictionary<string, FieldSchema>> dictionary = new Dictionary<string, IDictionary<string, FieldSchema>>();
		Queue<string> objectSchemaRequests = new Queue<string>();
		List<string> list = new List<string>();
		foreach (SourceInfo sourceInfo in sourceInfos)
		{
			EnqueueObjectSchemaRequest(objectSchemaRequests, sourceInfo.SourceName);
			if (sourceInfo.EvaluateDefaultValues)
			{
				list.Add(sourceInfo.SourceName);
			}
		}
		FulfillEnqueuedObjectSchemaRequests(objectSchemaRequests);
		List<AccessObjectSchema> list2 = new List<AccessObjectSchema>();
		foreach (string item in list)
		{
			m_objectSchemaStore.TryGetValue(item, out var value);
			list2.Add(value);
		}
		EvaluateDefaultValues(list2, m_currentApplication.GetCommandScope(m_currentUser, UserPrivileges.ReadMetadata).CreateCommand());
		foreach (SourceInfo sourceInfo2 in sourceInfos)
		{
			if (!dictionary.ContainsKey(sourceInfo2.SourceName))
			{
				dictionary.Add(sourceInfo2.SourceName, GetFieldSchema(sourceInfo2.SourceName));
			}
		}
		return dictionary;
	}

	internal IDictionary<string, FieldSchema> GetFieldSchema(string sourceName)
	{
		m_fieldSchemaStore.GetOrAdd(sourceName, GetFieldSchemasFromObjectSchema);
		return m_fieldSchemaStore[sourceName];
	}

	internal FieldSchema GetField(string dataSourceName, string fieldName)
	{
		try
		{
			IDictionary<string, FieldSchema> fieldSchema = GetFieldSchema(dataSourceName);
			return fieldSchema[fieldName];
		}
		catch (Exception ex)
		{
			if (!(ex is ArgumentNullException) && !(ex is KeyNotFoundException))
			{
				ULS.SendExceptionTag(2220934u, ULSCat.msoulscat_ACCSRV_UI, ex, "AccessPortal.GetField - an unhandled internal exception has occurred");
			}
		}
		return null;
	}

	private AccessObjectSchema GetObjectSchemaFromSQL(string sourceName, SecureSqlCommand activeCommand)
	{
		AccessObjectSchema accessObjectSchema = new AccessObjectSchema(m_currentApplication, m_currentUser, sourceName, activeCommand, null, evaluateDefaultValues: true, validateColumnProperties: true, this);
		List<AccessObjectSchema> list = new List<AccessObjectSchema>(1);
		list.Add(accessObjectSchema);
		EvaluateDefaultValues(list, m_currentApplication.GetCommandScope(m_currentUser, UserPrivileges.ReadMetadata).CreateCommand());
		return accessObjectSchema;
	}

	private IDictionary<string, FieldSchema> GetFieldSchemasFromObjectSchema(string sourceName)
	{
		AccessObjectSchema objectSchema = GetObjectSchema(sourceName);
		IDictionary<string, FieldSchema> dictionary = new Dictionary<string, FieldSchema>();
		List<FieldSchema> list = new List<FieldSchema>();
		List<FieldSchema> list2 = new List<FieldSchema>();
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		List<int> list3 = new List<int>();
		objectSchema.PopulateFormatInfoForLookupFields();
		foreach (Column value in objectSchema.Columns.Values)
		{
			if (value.SqlType != SqlDbType.VarBinary)
			{
				list.Add(new FieldSchema(value));
			}
			else
			{
				list2.Add(new FieldSchema(value));
			}
		}
		list.AddRange(list2);
		int num = 0;
		foreach (FieldSchema item in list)
		{
			dictionary2.Add(item.ColumnName, num++);
		}
		bool flag = m_currentUser.HasPrivileges(m_currentApplication, UserPrivileges.Insert) | m_currentUser.HasPrivileges(m_currentApplication, UserPrivileges.Write);
		foreach (FieldSchema item2 in list)
		{
			list3.Clear();
			if (objectSchema.DependentColumns.ContainsKey(item2.ColumnName))
			{
				foreach (QueryColumn item3 in objectSchema.DependentColumns[item2.ColumnName])
				{
					list3.Add(dictionary2[item3.Name]);
				}
				item2.DependentFields = list3.ToArray();
			}
			item2.ReadOnly |= !flag;
		}
		foreach (FieldSchema item4 in list)
		{
			dictionary.Add(item4.ColumnName, item4);
		}
		return dictionary;
	}

	private void FulfillEnqueuedObjectSchemaRequests(Queue<string> objectSchemaRequests)
	{
		if (objectSchemaRequests.Count == 0)
		{
			return;
		}
		ULS.SendTraceTag(2201503u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessObjectSchemaStore.FulfillEnqueuedObjectSchemaRequests: Started");
		SecureSqlCommand command = ContextScope.Current.Application.GetCommandScope(UserPrivileges.ReadMetadata).CreateCommand();
		using (DataSet dataSet = GetObjectSchemaDataSet(command, objectSchemaRequests.ToArray()))
		{
			DataSet dataSet2 = new DataSet();
			dataSet2.Locale = CultureInfo.InvariantCulture;
			DataTable dataTable = dataSet.Tables[0];
			DataTable dataTable2 = dataSet.Tables[1];
			dataSet.Tables.Remove(dataTable);
			dataSet.Tables.Remove(dataTable2);
			while (dataSet.Tables.Count > 0)
			{
				string text = objectSchemaRequests.Dequeue();
				DataTable dataTable3 = dataTable.Clone();
				DataRow[] array = dataTable.Select(string.Format(CultureInfo.InvariantCulture, " DependentObjectName = '{0}' ", new object[1] { StringUtilities.EscapeApostrophe(text) }));
				foreach (DataRow dataRow in array)
				{
					dataTable3.Rows.Add(dataRow.ItemArray);
				}
				DataTable dataTable4 = dataTable2.Clone();
				DataRow[] array2 = dataTable2.Select(string.Format(CultureInfo.InvariantCulture, " ObjectName = '{0}' ", new object[1] { StringUtilities.EscapeApostrophe(text) }));
				foreach (DataRow dataRow2 in array2)
				{
					dataTable4.Rows.Add(dataRow2.ItemArray);
				}
				dataSet2.Tables.Add(dataTable3);
				dataSet2.Tables.Add(dataTable4);
				DataTable table = dataSet.Tables[0];
				dataSet.Tables.Remove(table);
				dataSet2.Tables.Add(table);
				GetObjectSchema(text, dataSet2);
				dataSet2.Tables.Clear();
				ULS.SendTraceTag(2201504u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessObjectSchemaStore.FulfillEnqueuedObjectSchemaRequests: Created AccessObjectSchema request for source {0}", text);
			}
		}
		ULS.SendTraceTag(2201506u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessObjectSchemaStore.FulfillEnqueuedObjectSchemaRequests: Ended");
		objectSchemaRequests.Clear();
	}

	private void EnqueueObjectSchemaRequest(Queue<string> objectSchemaRequests, string dataSourceName)
	{
		ULS.SendTraceTag(2201507u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessObjectSchemaStore.EnqueueObjectSchemaRequest: Enqueuing objectschema request for source {0}", dataSourceName);
		if (!objectSchemaRequests.Contains(dataSourceName) && !m_objectSchemaStore.ContainsKey(dataSourceName))
		{
			objectSchemaRequests.Enqueue(dataSourceName);
		}
	}

	private AccessObjectSchema GetObjectSchema(string sourceName, DataSet resultset)
	{
		return m_objectSchemaStore.GetOrAdd(sourceName, new AccessObjectSchema(m_currentApplication, m_currentUser, sourceName, null, resultset, evaluateDefaultValues: true, validateColumnProperties: true, this));
	}

	private static void EvaluateDefaultValues(List<AccessObjectSchema> objectSchemaList, SecureSqlCommand command)
	{
		ULS.SendTraceTag(2201537u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessObjectSchemaStore.EvaluateDefaultValues: Started");
		command.CommandText = SqlString.Empty;
		Queue<Column> queue = new Queue<Column>();
		foreach (AccessObjectSchema objectSchema in objectSchemaList)
		{
			foreach (Column value in objectSchema.Columns.Values)
			{
				if (value.DefaultValue != null && value.DefaultValue.Value == null && !SqlString.IsNullOrEmpty(value.DefaultValue.SqlExpression))
				{
					command.CommandText += SqlScript.SelectClause(value.DefaultValue.SqlExpression) + SqlString.LineBreak;
					queue.Enqueue(value);
				}
			}
		}
		if (queue.Count > 0)
		{
			using DataSet dataSet = new DataSet();
			dataSet.Locale = CultureInfo.InvariantCulture;
			command.FillLogged(dataSet);
			while (dataSet.Tables.Count > 0)
			{
				DataTable dataTable = dataSet.Tables[0];
				queue.Dequeue().DefaultValue.Value = dataTable.Rows[0][0];
				dataSet.Tables.Remove(dataTable);
			}
		}
		ULS.SendTraceTag(2201539u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessObjectSchemaStore.EvaluateDefaultValues: Ended");
	}
}
