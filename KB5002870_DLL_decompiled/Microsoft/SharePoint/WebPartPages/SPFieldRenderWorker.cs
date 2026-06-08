using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPFieldRenderWorker
{
	protected SPField _field;

	protected SPField GetField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		if (_field != null)
		{
			return _field;
		}
		SPField spField = fieldInfo.spField;
		if (spField == null)
		{
			SPListItem sPListItem = navigator._listItems[navigator._rowIndex];
			string text = fieldInfo.fieldName;
			if (fieldInfo.virtualField == VirtualFieldType.OriginalValue)
			{
				text = text.Substring(0, text.Length - 1);
			}
			_field = sPListItem.Fields.GetFieldByInternalName(text);
		}
		else
		{
			_field = spField;
		}
		_field.IsXLVWPRendering = true;
		return _field;
	}

	protected string GetServerRelativeUrl(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		string text = navigator.GetRowValue(fieldInfo) as string;
		int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
		if (num > 0)
		{
			text = text.Substring(num + 2);
		}
		if (!string.IsNullOrEmpty(text) && text[0] != '/')
		{
			text = "/" + text;
		}
		return text;
	}

	protected string GetProgId(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		if (fieldInfo.fieldIndex4 != -1)
		{
			return navigator.GetRowValue(fieldInfo.fieldIndex4) as string;
		}
		return string.Empty;
	}

	protected string GetHTMLFileType(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		return navigator.GetRowValue(fieldInfo.fieldIndex2) as string;
	}

	protected Guid GetUniqueId(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		if (fieldInfo.fieldIndex3 != -1)
		{
			return new Guid((string)navigator.GetRowValue(fieldInfo.fieldIndex3));
		}
		return Guid.Empty;
	}

	protected bool GetNoExecute(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		if (fieldInfo.fieldIndex5 != -1)
		{
			return string.Equals((string)navigator.GetRowValue(fieldInfo.fieldIndex5), "1");
		}
		return false;
	}

	public virtual string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		object rowValue = navigator.GetRowValue(fieldInfo);
		string text = (rowValue as string) ?? Convert.ToString(rowValue, CultureInfo.InvariantCulture);
		if (!string.IsNullOrEmpty(text) && navigator.ListItems.List.ReadOnlyUI && fieldInfo.fieldName == "PermMask")
		{
			ulong num = SPUtility.StringToUInt64(text);
			SPBasePermissions sPBasePermissions = (SPBasePermissions)num;
			sPBasePermissions = (SPBasePermissions)((ulong)sPBasePermissions & 0xFFFFFFFFFFFFFE61uL);
			ulong num2 = (ulong)sPBasePermissions;
			text = "0x" + num2.ToString("x", CultureInfo.InvariantCulture);
		}
		return text;
	}
}
