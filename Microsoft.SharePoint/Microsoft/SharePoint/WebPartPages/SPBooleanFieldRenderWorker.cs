using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D40 RID: 11584
	internal class SPBooleanFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C21A RID: 115226 RVA: 0x009958D8 File Offset: 0x00993AD8
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			object rowValue = navigator.GetRowValue(fieldInfo);
			if (rowValue == null)
			{
				return string.Empty;
			}
			bool flag;
			if (rowValue is bool)
			{
				flag = (bool)rowValue;
			}
			else
			{
				flag = SPField.GetBoolValueFromString((string)rowValue, (int)navigator.ListItems.List.ParentWeb.RegionalSettings.LocaleId);
			}
			if (fieldInfo.virtualField != VirtualFieldType.OriginalValue)
			{
				return SPFieldBoolean.GetFieldValueAsText(flag);
			}
			if (!flag)
			{
				return "0";
			}
			return "1";
		}
	}
}
