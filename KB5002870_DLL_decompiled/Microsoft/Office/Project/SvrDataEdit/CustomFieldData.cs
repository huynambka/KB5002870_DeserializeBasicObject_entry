using System;
using System.Collections.Generic;
using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.SvrDataEdit;

[Serializable]
internal class CustomFieldData : ICustomFieldData
{
	private Dictionary<Guid, object> _customFieldValues;

	private Dictionary<Guid, string> _customFieldNames;

	public bool HasCustomFields
	{
		get
		{
			if (_customFieldValues != null)
			{
				return _customFieldValues.Count > 0;
			}
			return false;
		}
	}

	public object GetCustomFieldValue(Guid propertyID)
	{
		if (_customFieldValues != null && _customFieldValues.ContainsKey(propertyID))
		{
			object obj = _customFieldValues[propertyID];
			if (obj is List<LookupTableValueData>)
			{
				obj = ((List<LookupTableValueData>)obj).ToArray();
			}
			return obj;
		}
		return null;
	}

	private object GetCustomFieldValueCore(Guid propertyID)
	{
		if (_customFieldValues != null && _customFieldValues.ContainsKey(propertyID))
		{
			return _customFieldValues[propertyID];
		}
		return null;
	}

	public void SetCustomFieldValue(Guid propertyID, object value, bool multivalued)
	{
		if (multivalued)
		{
			object customFieldValueCore = GetCustomFieldValueCore(propertyID);
			value = CommonFunc.GetMultiValueList(propertyID, value, customFieldValueCore);
		}
		EnsureCustomFieldValuesTable()[propertyID] = value;
	}

	public void CopyCustomFieldValuesTo(Dictionary<Guid, object> table)
	{
		Dictionary<Guid, object> dictionary = EnsureCustomFieldValuesTable();
		foreach (KeyValuePair<Guid, object> item in dictionary)
		{
			table[item.Key] = item.Value;
		}
	}

	public string GetCustomFieldName(Guid propertyID)
	{
		if (_customFieldNames != null && _customFieldNames.ContainsKey(propertyID))
		{
			return _customFieldNames[propertyID];
		}
		return null;
	}

	public void SetCustomFieldName(Guid propertyID, string propertyName)
	{
		EnsureCustomFieldNamesTable()[propertyID] = propertyName;
	}

	public void CopyCustomFieldNamesTo(Dictionary<Guid, string> table)
	{
		Dictionary<Guid, string> dictionary = EnsureCustomFieldNamesTable();
		foreach (KeyValuePair<Guid, string> item in dictionary)
		{
			table[item.Key] = item.Value;
		}
	}

	private Dictionary<Guid, object> EnsureCustomFieldValuesTable()
	{
		if (_customFieldValues == null)
		{
			_customFieldValues = new Dictionary<Guid, object>();
		}
		return _customFieldValues;
	}

	private Dictionary<Guid, string> EnsureCustomFieldNamesTable()
	{
		if (_customFieldNames == null)
		{
			_customFieldNames = new Dictionary<Guid, string>();
		}
		return _customFieldNames;
	}
}
