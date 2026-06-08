using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

[Serializable]
internal class NewFieldValueItemStackEntry : FieldValueItemStackEntry, IModifiableItemStackEntry
{
	private Dictionary<string, string> m_fieldsDictionary;

	[NonSerialized]
	private SPItemEventDataCollection m_fields;

	[NonSerialized]
	private SPList m_list;

	public NewFieldValueItemStackEntry(SPWeb web, string alias, Guid listID, SPListItem listItem, SPItemEventDataCollection fields)
		: base(web, alias, listID, listItem)
	{
		m_fields = fields;
		m_list = web.Lists[listID];
		m_fieldsDictionary = new Dictionary<string, string>(StringComparer.Create(web.Locale, ignoreCase: true));
		foreach (DictionaryEntry field in m_fields)
		{
			string text = field.Key.ToString();
			if (m_list.Fields.ContainsField(text))
			{
				m_fieldsDictionary.Add(m_list.Fields.GetFieldByInternalName(text).Title, text);
			}
		}
	}

	public void SetFieldValue(string fieldName, object value)
	{
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between Unknown and I4
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Invalid comparison between Unknown and I4
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Invalid comparison between Unknown and I4
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Invalid comparison between Unknown and I4
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Invalid comparison between Unknown and I4
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Invalid comparison between Unknown and I4
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Invalid comparison between Unknown and I4
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Invalid comparison between Unknown and I4
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Invalid comparison between Unknown and I4
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Invalid comparison between Unknown and I4
		ColumnValue value2 = null;
		string text = value as string;
		if (!base.Values.TryGetValue(fieldName, out value2))
		{
			throw new MacroException(AccessServerMessageId.MacroExecutionException_CannotFindField, fieldName);
		}
		SPField val = ItemStackEntryBase.EnsureValidFieldReference(m_list, fieldName, value2.Key);
		CultureInfo locale = new CultureInfo(val.ParentList.ParentWeb.GetAccessDataLCID());
		try
		{
			if (value == null || (text != null && string.IsNullOrEmpty(text)))
			{
				text = string.Empty;
			}
			else if ((int)val.Type == 11)
			{
				text = ((object)MacroExecutionHelper.ConvertToUrlValue(value, locale)).ToString();
			}
			else if ((int)val.Type == 4)
			{
				object obj = MacroExecutionHelper.CoerceValueToFieldType(locale, typeof(DateTime), val.Title, value);
				text = SPUtility.CreateISO8601DateTimeFromSystemDateTime((DateTime)obj);
			}
			else if ((int)val.Type == 1 || (int)val.Type == 7 || (int)val.Type == 5)
			{
				text = ((int)MacroExecutionHelper.CoerceValueToFieldType(locale, typeof(int), val.Title, value)).ToString(CultureInfo.InvariantCulture);
			}
			else if ((int)val.Type == 9 || (int)val.Type == 10)
			{
				text = ((double)MacroExecutionHelper.CoerceValueToFieldType(locale, typeof(double), val.Title, value)).ToString(CultureInfo.InvariantCulture);
			}
			else if ((int)val.Type == 8)
			{
				text = ((bool)MacroExecutionHelper.CoerceValueToFieldType(CultureInfo.InvariantCulture, typeof(bool), val.Title, value)).ToString();
			}
			else if ((int)val.Type == 2 || (int)val.Type == 3 || (int)val.Type == 6)
			{
				text = (string)MacroExecutionHelper.CoerceValueToFieldType(locale, typeof(string), val.Title, value);
			}
		}
		catch (Exception)
		{
			ULS.SendTraceTag(1731803251u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Failed to set a field in Before event. List '{0}', Field '{1}', FieldType '{2}', Value '{3}', ValueType '{4}'.", m_list.Title, val.Title, val.Type, (value != null) ? value : "<null>", (value != null) ? value.GetType().FullName : "<null>");
			throw;
		}
		m_fields[value2.Key] = text;
		m_fieldsDictionary[val.Title] = val.InternalName;
	}

	internal override bool TryGetFieldValue(SPWeb web, string fieldName, out object result)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Invalid comparison between Unknown and I4
		bool flag = true;
		ColumnValue value = null;
		if (!base.Values.TryGetValue(fieldName, out value))
		{
			flag = false;
			result = null;
		}
		ItemStackEntryBase.EnsureValidFieldReference(m_list, fieldName, value.Key);
		string value2 = null;
		if (m_fieldsDictionary.TryGetValue(fieldName, out value2))
		{
			object obj = m_fields[value2];
			string text = obj as string;
			if (obj == null || (text != null && string.IsNullOrEmpty(text)))
			{
				result = null;
			}
			else
			{
				string displayName;
				ColumnValue columnTitleAndValueAccordingToListType = GetColumnTitleAndValueAccordingToListType(m_list, value2, obj, out displayName);
				result = columnTitleAndValueAccordingToListType.Value;
			}
			return true;
		}
		SPField fieldByInternalName = m_list.Fields.GetFieldByInternalName(value.Key);
		if ((int)fieldByInternalName.Type == 17)
		{
			return EvaluateCalculatedField((SPFieldCalculated)(object)((fieldByInternalName is SPFieldCalculated) ? fieldByInternalName : null), DataUtilities.CollationLCIDFromWeb(web), out result);
		}
		return base.TryGetFieldValue(web, fieldName, out result);
	}

	protected static ColumnValue GetColumnTitleAndValueAccordingToListType(SPList list, string columnInternalName, object entryValue, out string displayName)
	{
		SPField fieldByInternalName = list.Fields.GetFieldByInternalName(columnInternalName);
		if (fieldByInternalName == null)
		{
			ULS.SendTraceTag(1714842484u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Field with internal column name {0} not found.", columnInternalName);
			throw MacroExecutionException.CreateMacroExecutionException(-20324, AccessServerMessageId.MacroExecutionException_ExecutionFailed);
		}
		object value = ItemStackEntryBase.AdjustFieldValue(fieldByInternalName, entryValue);
		displayName = fieldByInternalName.Title;
		return new ColumnValue(columnInternalName, value);
	}
}
