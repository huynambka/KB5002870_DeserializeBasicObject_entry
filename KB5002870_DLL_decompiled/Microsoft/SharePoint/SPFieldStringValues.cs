using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldStringValues", ServerTypeId = "542fa9df-ac22-4fdb-8ba3-dab6060c2de4", ExpandoFieldsPropertyName = "FieldNames", GetExpandoFieldValueMethodName = "GetFieldValue", SampleUrl = "{apiroot}/web/lists({listid})/items({itemid})/fieldvaluesashtml")]
internal class SPFieldStringValues
{
	private SPListItem m_item;

	private SPFieldValuesType m_type;

	internal string[] FieldNames => m_item.FieldNames;

	internal SPFieldStringValues(SPListItem item, SPFieldValuesType type)
	{
		m_item = item;
		m_type = type;
	}

	internal string GetFieldValue(string fieldName)
	{
		object obj = m_item.GetFieldValue(fieldName);
		SPField fieldByInternalName = m_item.Fields.GetFieldByInternalName(fieldName);
		SPFieldDateTime sPFieldDateTime = fieldByInternalName as SPFieldDateTime;
		if (obj != null && sPFieldDateTime != null)
		{
			bool flag = true;
			if (m_item.ListItems.QueryInternal != null && m_item.ListItems.QueryInternal.DatesInUtc)
			{
				flag = false;
			}
			if (flag)
			{
				DateTime dateTime = SPContext.Current.RegionalSettings.TimeZone.LocalTimeToUTC((DateTime)obj);
				obj = dateTime;
			}
		}
		string result = null;
		switch (m_type)
		{
		case SPFieldValuesType.FieldValueAsHtml:
			result = fieldByInternalName.GetFieldValueAsHtml(obj);
			break;
		case SPFieldValuesType.FieldValueAsText:
			result = fieldByInternalName.GetFieldValueAsText(obj);
			break;
		case SPFieldValuesType.FieldValueForEdit:
			result = fieldByInternalName.GetFieldValueForEdit(obj);
			break;
		}
		return result;
	}
}
