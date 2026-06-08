using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

[Serializable]
internal class NewListItemStackEntry : ListItemStackEntry
{
	private Dictionary<string, object> m_fieldsDictionary;

	public NewListItemStackEntry(SPList list, int itemId, string alias, StringComparer comparer, KeyValuePair[] oldValues, KeyValuePair[] newValues)
		: base(list, itemId, alias, comparer)
	{
		m_fieldsDictionary = new Dictionary<string, object>(oldValues.Length, comparer);
		PopulateFieldsDictionary(list, oldValues);
		PopulateFieldsDictionary(list, newValues);
	}

	public NewListItemStackEntry(SPList list, int itemId, string alias, StringComparer comparer, KeyValuePair[] newValues)
		: base(list, itemId, alias, comparer)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		m_fieldsDictionary = new Dictionary<string, object>(((SPBaseCollection)list.Fields).Count, comparer);
		string text = null;
		foreach (SPField item in (SPBaseCollection)list.Fields)
		{
			SPField val = item;
			if (ListItemStackEntry.IsFieldIDField(val))
			{
				text = val.Title;
			}
			AddFieldToDictionary(val.Title, val.DefaultValueTyped);
		}
		PopulateFieldsDictionary(list, newValues);
		if (text != null)
		{
			m_fieldsDictionary[text] = itemId;
			return;
		}
		ULS.SendTraceTag(1731684452u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Expected ID field on the list: List '{0}'", list.Title);
	}

	public override void SetFieldValue(string fieldName, object value)
	{
		m_fieldsDictionary.Remove(fieldName);
		base.SetFieldValue(fieldName, value);
	}

	internal override bool TryGetFieldValue(SPWeb web, string fieldName, out object result)
	{
		bool flag = false;
		result = null;
		flag = m_fieldsDictionary.TryGetValue(fieldName, out result);
		if (!flag)
		{
			flag = base.TryGetFieldValue(web, fieldName, out result);
		}
		return flag;
	}

	internal override void UnlockForEdit()
	{
		base.UnlockForEdit();
		m_fieldsDictionary.Clear();
	}

	private void PopulateFieldsDictionary(SPList list, KeyValuePair[] values)
	{
		for (int i = 0; i < values.Length; i++)
		{
			KeyValuePair keyValuePair = values[i];
			string title = list.Fields.GetFieldByInternalName((string)keyValuePair.Key).Title;
			AddFieldToDictionary(title, keyValuePair.Value);
		}
	}

	private void AddFieldToDictionary(string fieldDisplayName, object value)
	{
		m_fieldsDictionary[fieldDisplayName] = value;
	}
}
