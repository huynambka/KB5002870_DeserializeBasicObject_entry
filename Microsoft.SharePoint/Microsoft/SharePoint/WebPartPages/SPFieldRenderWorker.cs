using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D39 RID: 11577
	internal class SPFieldRenderWorker
	{
		// Token: 0x0601C208 RID: 115208 RVA: 0x00995500 File Offset: 0x00993700
		protected SPField GetField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			if (this._field != null)
			{
				return this._field;
			}
			SPField spField = fieldInfo.spField;
			if (spField == null)
			{
				SPListItem splistItem = navigator._listItems[navigator._rowIndex];
				string text = fieldInfo.fieldName;
				if (fieldInfo.virtualField == VirtualFieldType.OriginalValue)
				{
					text = text.Substring(0, text.Length - 1);
				}
				this._field = splistItem.Fields.GetFieldByInternalName(text);
			}
			else
			{
				this._field = spField;
			}
			this._field.IsXLVWPRendering = true;
			return this._field;
		}

		// Token: 0x0601C209 RID: 115209 RVA: 0x00995588 File Offset: 0x00993788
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

		// Token: 0x0601C20A RID: 115210 RVA: 0x009955DC File Offset: 0x009937DC
		protected string GetProgId(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			if (fieldInfo.fieldIndex4 != -1)
			{
				return navigator.GetRowValue(fieldInfo.fieldIndex4) as string;
			}
			return string.Empty;
		}

		// Token: 0x0601C20B RID: 115211 RVA: 0x009955FE File Offset: 0x009937FE
		protected string GetHTMLFileType(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			return navigator.GetRowValue(fieldInfo.fieldIndex2) as string;
		}

		// Token: 0x0601C20C RID: 115212 RVA: 0x00995611 File Offset: 0x00993811
		protected Guid GetUniqueId(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			if (fieldInfo.fieldIndex3 != -1)
			{
				return new Guid((string)navigator.GetRowValue(fieldInfo.fieldIndex3));
			}
			return Guid.Empty;
		}

		// Token: 0x0601C20D RID: 115213 RVA: 0x00995638 File Offset: 0x00993838
		protected bool GetNoExecute(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			return fieldInfo.fieldIndex5 != -1 && string.Equals((string)navigator.GetRowValue(fieldInfo.fieldIndex5), "1");
		}

		// Token: 0x0601C20E RID: 115214 RVA: 0x00995660 File Offset: 0x00993860
		public virtual string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			object rowValue = navigator.GetRowValue(fieldInfo);
			string text = (rowValue as string) ?? Convert.ToString(rowValue, CultureInfo.InvariantCulture);
			if (!string.IsNullOrEmpty(text) && navigator.ListItems.List.ReadOnlyUI && fieldInfo.fieldName == "PermMask")
			{
				ulong num = SPUtility.StringToUInt64(text);
				SPBasePermissions spbasePermissions = (SPBasePermissions)num;
				spbasePermissions &= ~(SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.ApproveItems | SPBasePermissions.DeleteVersions | SPBasePermissions.CancelCheckout);
				string text2 = "0x";
				ulong num2 = (ulong)spbasePermissions;
				text = text2 + num2.ToString("x", CultureInfo.InvariantCulture);
			}
			return text;
		}

		// Token: 0x0401776C RID: 96108
		protected SPField _field;
	}
}
