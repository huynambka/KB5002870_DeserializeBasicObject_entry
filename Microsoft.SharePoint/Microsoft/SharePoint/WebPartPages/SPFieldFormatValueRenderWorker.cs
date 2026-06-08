using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D3C RID: 11580
	internal class SPFieldFormatValueRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C214 RID: 115220 RVA: 0x0099575C File Offset: 0x0099395C
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			SPListItem splistItem = navigator._listItems[navigator._rowIndex];
			if (splistItem == null)
			{
				return string.Empty;
			}
			if (!(base.GetField(fieldInfo, navigator) is SPFieldCurrency))
			{
				return splistItem.GetFormattedValue(fieldInfo.fieldName);
			}
			object obj = splistItem[fieldInfo.fieldName];
			if (obj == null)
			{
				return string.Empty;
			}
			return obj.ToString();
		}
	}
}
