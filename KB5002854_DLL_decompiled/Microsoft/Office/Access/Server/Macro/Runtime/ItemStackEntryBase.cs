using System;
using System.Globalization;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

[Serializable]
internal abstract class ItemStackEntryBase
{
	[Serializable]
	protected class ColumnValue
	{
		private string m_listColumnName;

		private object m_value;

		private bool m_valueProvided;

		public string Key => m_listColumnName;

		public bool ValueProvided => m_valueProvided;

		public object Value
		{
			get
			{
				if (!m_valueProvided)
				{
					throw new InvalidOperationException("Cannot obtain a value from an entry that does not have it provided.");
				}
				return m_value;
			}
			set
			{
				m_valueProvided = true;
				m_value = value;
			}
		}

		public ColumnValue(string listColumnName, object value)
		{
			m_listColumnName = listColumnName;
			m_value = value;
			m_valueProvided = true;
		}

		public ColumnValue(string listColumnName)
		{
			m_listColumnName = listColumnName;
		}
	}

	private class CalcFieldContext : IAbstractSyntaxTreeCalculationContext
	{
		private ItemStackEntryBase m_itemStackEntry;

		private SPFieldCalculated m_field;

		public bool RequestIndividualProperties => false;

		public bool RethrowPropertyFunctionValueException => true;

		public SPUser CurrentUser => null;

		public CalcFieldContext(SPFieldCalculated field, ItemStackEntryBase itemStackEntry)
		{
			m_field = field;
			m_itemStackEntry = itemStackEntry;
		}

		public object GetCollectionItem(string name)
		{
			return GetPropertyValue(name);
		}

		public object GetPropertyValue(string name)
		{
			object result = null;
			if (!m_itemStackEntry.TryGetFieldValue(((SPField)m_field).ParentList.ParentWeb, name, out result))
			{
				throw MacroExecutionException.CreateMacroExecutionException(-8084, AccessServerMessageId.MacroExecutionException_FailedToEvaluateExpression, m_field.Formula);
			}
			return result;
		}
	}

	internal const int NonExistingItemID = -1;

	private CultureInfo m_siteCulture;

	private string m_alias;

	private bool isOutermostForEachRecordEntry;

	internal string Alias => m_alias;

	internal bool OutermostForEachRecordEntry
	{
		get
		{
			return isOutermostForEachRecordEntry;
		}
		set
		{
			isOutermostForEachRecordEntry = value;
		}
	}

	protected CultureInfo SiteCulture => m_siteCulture;

	protected ItemStackEntryBase(CultureInfo culture, string alias)
	{
		m_siteCulture = culture;
		m_alias = alias;
	}

	internal virtual void EnsureInitialized(SPWeb web, MacroExecutionContext executionContext)
	{
	}

	internal abstract bool TryGetFieldValue(SPWeb web, string fieldName, out object result);

	protected static object GetFieldValue(SPListItem listItem, string fieldInternalName)
	{
		SPField fieldByInternalName = ((SPItem)listItem).Fields.GetFieldByInternalName(fieldInternalName);
		return AdjustFieldValue(fieldByInternalName, ((SPItem)listItem)[fieldInternalName]);
	}

	protected static SPField EnsureValidFieldReference(SPList list, string displayName, string internalName)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		SPField fieldByInternalName = list.Fields.GetFieldByInternalName(internalName);
		PreventMultiValueFieldReference(fieldByInternalName.Type, (int)fieldByInternalName.Type == 7 && ((SPFieldLookup)fieldByInternalName).AllowMultipleValues, displayName);
		return fieldByInternalName;
	}

	protected static void EnsureValidFieldReference(SchemaField schemaField)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		PreventMultiValueFieldReference(schemaField.Type, schemaField.AllowMultipleValues, schemaField.DisplayName);
	}

	protected static void PreventMultiValueFieldReference(SPFieldType type, bool fieldAllowsMultipleValues, string fieldName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)type == 19 || (int)type == 15 || ((int)type == 7 && fieldAllowsMultipleValues))
		{
			throw MacroExecutionException.CreateMacroExecutionException(-8423, AccessServerMessageId.MacroExecutionException_CannotReferenceMVOrAttachmentFields, fieldName);
		}
	}

	protected static object AdjustFieldValue(SPField field, object fieldValue)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		object obj = fieldValue;
		if (fieldValue is string text)
		{
			if ((int)field.Type == 17)
			{
				obj = MacroExecutionHelper.GetCalculatedFieldValue(text);
			}
			else
			{
				obj = field.GetFieldValue(text);
				SPFieldLookupValue val = (SPFieldLookupValue)((obj is SPFieldLookupValue) ? obj : null);
				if (val != null)
				{
					obj = val.LookupId;
				}
				else
				{
					SPFieldUrlValue val2 = (SPFieldUrlValue)((obj is SPFieldUrlValue) ? obj : null);
					if (val2 != null)
					{
						obj = DataUtilities.PatchUrl(((object)val2).ToString());
					}
				}
			}
		}
		return obj;
	}

	protected static object AdjustQueryResultValue(SchemaField schemaField, object value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)schemaField.Type == 11 && value is string sharePointUrl)
		{
			value = DataUtilities.PatchUrl(sharePointUrl);
		}
		return value;
	}

	protected bool EvaluateCalculatedField(SPFieldCalculated field, int lcidCollationLocale, out object value)
	{
		CalcAstEvaluateType type = CalcAstEvaluateType.CalcAstError;
		AbstractSyntaxTreeNode.EvaluateExpression(new CalcFieldContext(field, this), null, ((SPField)field).ParentList.ParentWeb.GetAccessDataLCID(), lcidCollationLocale, field.Formula, out type, out value);
		if (type == CalcAstEvaluateType.CalcAstError)
		{
			value = null;
		}
		return true;
	}
}
