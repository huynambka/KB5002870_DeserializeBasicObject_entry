using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

[Serializable]
internal class FieldValueItemStackEntry : ItemStackEntryBase
{
	private Dictionary<string, ColumnValue> m_values;

	[NonSerialized]
	private SPListItem m_listItem;

	protected SPListItem ListItem => m_listItem;

	protected Dictionary<string, ColumnValue> Values => m_values;

	public FieldValueItemStackEntry(SPWeb web, string alias, Guid listID, SPListItem listItem)
		: base(web.Locale, alias)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		m_listItem = listItem;
		SPList val = web.Lists[listID];
		StringComparer comparer = StringComparer.Create(base.SiteCulture, ignoreCase: true);
		m_values = new Dictionary<string, ColumnValue>(((SPBaseCollection)val.Fields).Count, comparer);
		if (m_listItem != null)
		{
			foreach (SPField item in (SPBaseCollection)((SPItem)m_listItem).Fields)
			{
				SPField val2 = item;
				if (!m_values.ContainsKey(val2.Title))
				{
					ColumnValue value = new ColumnValue(val2.InternalName);
					m_values.Add(val2.Title, value);
				}
			}
			return;
		}
		AddFieldsToValuesCache(val);
	}

	public FieldValueItemStackEntry(SPWeb web, string alias, Guid listID, StringComparer comparer)
		: base(web.Locale, alias)
	{
		SPList val = web.Lists[listID];
		m_values = new Dictionary<string, ColumnValue>(((SPBaseCollection)val.Fields).Count, comparer);
		AddFieldsToValuesCache(val, insertDefaults: false);
	}

	public FieldValueItemStackEntry(SPWeb web, string alias, DataTable schema)
		: base(web.Locale, alias)
	{
		StringComparer comparer = StringComparer.Create(base.SiteCulture, ignoreCase: true);
		m_values = new Dictionary<string, ColumnValue>(schema.Columns.Count, comparer);
		foreach (DataColumn column in schema.Columns)
		{
			ColumnValue value = new ColumnValue(column.Caption, null);
			m_values.Add(column.Caption, value);
		}
	}

	public FieldValueItemStackEntry(SPWeb web, WorkflowInitiationData initData, string alias, StringComparer comparer)
		: base(web.Locale, alias)
	{
		SPList val = web.Lists[initData.ListID];
		m_values = new Dictionary<string, ColumnValue>(((SPBaseCollection)val.Fields).Count, comparer);
		AddFieldsToValuesCache(val);
		KeyValuePair[] oldItemFields = initData.OldItemFields;
		for (int i = 0; i < oldItemFields.Length; i++)
		{
			KeyValuePair keyValuePair = oldItemFields[i];
			if (keyValuePair.Value != null)
			{
				SPField fieldByInternalName = val.Fields.GetFieldByInternalName((string)keyValuePair.Key);
				m_values[fieldByInternalName.Title].Value = keyValuePair.Value;
			}
		}
	}

	internal override bool TryGetFieldValue(SPWeb web, string fieldName, out object result)
	{
		result = null;
		bool result2 = false;
		if (m_values.ContainsKey(fieldName))
		{
			ColumnValue columnValue = m_values[fieldName];
			string key = columnValue.Key;
			if (m_listItem != null)
			{
				ItemStackEntryBase.EnsureValidFieldReference(m_listItem.ParentList, fieldName, key);
			}
			if (columnValue.ValueProvided)
			{
				result = columnValue.Value;
			}
			else
			{
				result = ItemStackEntryBase.GetFieldValue(m_listItem, key);
			}
			result2 = true;
		}
		return result2;
	}

	private void AddFieldsToValuesCache(SPList list)
	{
		AddFieldsToValuesCache(list, insertDefaults: true);
	}

	private void AddFieldsToValuesCache(SPList list, bool insertDefaults)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (SPField item in (SPBaseCollection)list.Fields)
		{
			SPField val = item;
			if (!m_values.ContainsKey(val.Title))
			{
				ColumnValue value = new ColumnValue(val.InternalName, insertDefaults ? val.DefaultValueTyped : null);
				m_values.Add(val.Title, value);
			}
		}
	}
}
