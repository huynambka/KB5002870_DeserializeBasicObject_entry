using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Access.Server.Query;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

[Serializable]
internal class CachedRowItemStackEntry : DataItemStackEntry, IDisposable
{
	private Dictionary<string, ColumnValue> m_changes;

	private SchemaFields m_fields;

	private bool m_disposed;

	private bool m_setFieldCalled;

	[NonSerialized]
	private AdsSessionManager m_sessionManager;

	[NonSerialized]
	private DataTable m_table;

	private string m_sessionMoniker;

	private string m_selectCommand;

	private string m_whereCondition;

	private string m_parameters;

	private DataRow Row
	{
		get
		{
			EnsureData();
			return m_table.Rows[base.CurrentItem];
		}
	}

	private Dictionary<string, ColumnValue> Changes
	{
		get
		{
			if (m_changes == null)
			{
				StringComparer comparer = StringComparer.Create(base.SiteCulture, ignoreCase: true);
				m_changes = new Dictionary<string, ColumnValue>(m_fields.Count, comparer);
			}
			return m_changes;
		}
	}

	public CachedRowItemStackEntry(SPWeb web, string query, string whereCondition, string parameters, DataTable table, string alias, AdsSessionManager sessionManager)
		: base(web.Locale, alias)
	{
		ISchemaProvider schemaProvider = new QueryManager(web, null);
		IObjectMetaData metaData = schemaProvider.GetMetaData(query, AccessServerObjectType.Unknown);
		m_fields = metaData.Fields;
		m_table = table;
		m_sessionManager = sessionManager;
		m_sessionMoniker = sessionManager.Moniker;
		m_selectCommand = sessionManager.SelectCommand;
		m_whereCondition = whereCondition;
		m_parameters = parameters;
	}

	~CachedRowItemStackEntry()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public override void SetFieldValue(string fieldName, object value)
	{
		EnsureData();
		SchemaField schemaField = m_fields.FindByDisplayName(fieldName);
		if (schemaField == null)
		{
			throw MacroExecutionException.CreateMacroExecutionException(-8987, AccessServerMessageId.MacroExecutionException_CannotFindField, fieldName);
		}
		object value2 = MacroExecutionHelper.CoerceValueToFieldType(base.SiteCulture, m_table.Columns[schemaField.DisplayName].DataType, schemaField.DisplayName, value);
		if (Changes.ContainsKey(fieldName))
		{
			Changes[fieldName].Value = value2;
		}
		else
		{
			ItemStackEntryBase.EnsureValidFieldReference(schemaField);
			Changes.Add(fieldName, new ColumnValue(schemaField.DisplayName, value2));
		}
		m_setFieldCalled = true;
	}

	internal override void EnsureInitialized(SPWeb web, MacroExecutionContext executionContext)
	{
		if (m_table != null)
		{
			return;
		}
		using (new DataMacroHttpContext(web, -1, null))
		{
			m_sessionManager = new AdsSessionManager(web, m_sessionMoniker);
			DataTable dataTable = m_sessionManager.ExecuteQuery(m_selectCommand, m_whereCondition, base.Alias, m_parameters, web, executionContext);
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				m_table = dataTable;
			}
			else
			{
				ULS.SendTraceTag(1718776370u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "CachedRowItemStackEntry.EnsureInitialized: Zero rows returned, list item(s) may have been deleted before workflow rehydration.");
			}
		}
	}

	internal override void UndoItem()
	{
		EnsureData();
		Changes.Clear();
	}

	internal override void MoveNext(SPWeb web, MacroExecutionContext executionContext)
	{
		base.MoveNext(web, executionContext);
		Changes.Clear();
	}

	internal override void ResyncEntry(SPWeb web, MacroExecutionContext executionContext)
	{
		EnsureData();
		using (new DataMacroHttpContext(web, executionContext.MacroLimit, executionContext.SessionId))
		{
			DataRow dataRow = m_sessionManager.ResyncRow(base.CurrentItem);
			m_table.Rows[base.CurrentItem].ItemArray = dataRow.ItemArray;
		}
		Changes.Clear();
	}

	internal override void UpdateItem(SPWeb web, MacroExecutionContext executionContext)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Invalid comparison between Unknown and I4
		if (Changes.Count <= 0)
		{
			return;
		}
		EnsureData();
		Dictionary<string, object> dictionary = new Dictionary<string, object>(m_changes.Count);
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>(m_changes.Count);
		foreach (ColumnValue value2 in Changes.Values)
		{
			if (value2.Value == null || value2.Value.GetType().Equals(typeof(DBNull)))
			{
				dictionary2.Add(value2.Key, null);
			}
			else
			{
				SchemaField schemaField = m_fields.FindByDisplayName(value2.Key);
				if ((int)schemaField.Type == 11)
				{
					string value = Convert.ToString(value2.Value, new CultureInfo(web.GetAccessDataLCID()));
					dictionary2.Add(value2.Key, ((object)DataUtilities.ConvertToUrlValue(value)).ToString());
				}
				else
				{
					dictionary2.Add(value2.Key, value2.Value);
				}
			}
			object obj = Row[value2.Key];
			if (obj.GetType().Equals(typeof(DBNull)))
			{
				dictionary.Add(value2.Key, null);
			}
			else
			{
				dictionary.Add(value2.Key, obj);
			}
		}
		MacroStartSettings currentSettings = MacroStartSettings.CurrentSettings;
		try
		{
			using (new DataMacroHttpContext(web, executionContext.MacroLimit, executionContext.SessionId))
			{
				try
				{
					m_sessionManager.ExecuteUpdate(m_table, base.CurrentItem, dictionary, dictionary2);
				}
				finally
				{
					DataMacrosHelper.ThrowExceptionFromContextIfPresent(m_selectCommand, "Update");
				}
			}
		}
		finally
		{
			if (currentSettings != null)
			{
				executionContext.MacroLimit = currentSettings.MacroLimit;
			}
		}
	}

	internal override bool TryGetFieldValue(SPWeb web, string fieldName, out object result)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		bool result2 = false;
		result = null;
		if (m_changes != null && m_changes.ContainsKey(fieldName))
		{
			result = m_changes[fieldName].Value;
			result2 = true;
		}
		else
		{
			SchemaField schemaField = m_fields.FindByDisplayName(fieldName);
			if (schemaField != null)
			{
				if ((int)schemaField.Type == 17 && m_setFieldCalled)
				{
					throw MacroExecutionException.CreateMacroExecutionException(-8425, AccessServerMessageId.MacroExecutionException_InvalidCalcColumnReference, fieldName);
				}
				ItemStackEntryBase.EnsureValidFieldReference(schemaField);
				result = ItemStackEntryBase.AdjustQueryResultValue(schemaField, Row[schemaField.DisplayName]);
				result2 = true;
			}
		}
		return result2;
	}

	internal override void DeleteItem(SPWeb web, MacroExecutionContext executionContext)
	{
		EnsureData();
		Dictionary<string, object> dictionary = new Dictionary<string, object>(Row.ItemArray.Length);
		string columnName = m_table.PrimaryKey[0].ColumnName;
		foreach (DataColumn column in m_table.Columns)
		{
			if (column.ColumnName != columnName)
			{
				dictionary.Add(column.ColumnName, Row[column.ColumnName]);
			}
		}
		MacroStartSettings currentSettings = MacroStartSettings.CurrentSettings;
		try
		{
			using (new DataMacroHttpContext(web, executionContext.MacroLimit, executionContext.SessionId))
			{
				try
				{
					m_sessionManager.ExecuteDelete(m_table, base.CurrentItem, dictionary);
				}
				finally
				{
					DataMacrosHelper.ThrowExceptionFromContextIfPresent(m_selectCommand, "Delete");
				}
			}
		}
		finally
		{
			if (currentSettings != null)
			{
				executionContext.MacroLimit = currentSettings.MacroLimit;
			}
		}
		Changes.Clear();
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!m_disposed && disposing && m_sessionManager != null)
		{
			m_sessionManager.Dispose();
			m_sessionManager = null;
		}
		m_disposed = true;
	}

	private void EnsureData()
	{
		if (m_table == null)
		{
			throw MacroExecutionException.CreateMacroExecutionException(-4003, AccessServerMessageId.MacroExecutionException_ListItemNotFound, null);
		}
	}
}
