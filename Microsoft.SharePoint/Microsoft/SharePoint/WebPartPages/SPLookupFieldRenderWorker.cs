using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D41 RID: 11585
	internal class SPLookupFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C21C RID: 115228 RVA: 0x00995958 File Offset: 0x00993B58
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			bool flag = fieldInfo.virtualField == VirtualFieldType.OriginalValue;
			if (flag)
			{
				string text = (string)navigator.GetRowValue(fieldInfo);
				for (int i = 0; i < text.Length; i++)
				{
					if (text[i] == ',' || text[i] == ';')
					{
						return text.Substring(0, i);
					}
				}
				return text;
			}
			if (fieldInfo.spField is SPBusinessDataField && fieldInfo.spField.HasExternalDataSource)
			{
				object title = fieldInfo.spField.Title;
				return SPHttpUtility.HtmlEncode(title as string);
			}
			return SPListItem.StringFromSafeArrayObject(navigator.GetRowValue(fieldInfo), base.GetField(fieldInfo, navigator));
		}
	}
}
