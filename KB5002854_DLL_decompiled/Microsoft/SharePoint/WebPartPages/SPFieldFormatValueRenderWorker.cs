namespace Microsoft.SharePoint.WebPartPages;

internal class SPFieldFormatValueRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		SPListItem sPListItem = navigator._listItems[navigator._rowIndex];
		if (sPListItem != null)
		{
			if (GetField(fieldInfo, navigator) is SPFieldCurrency)
			{
				object obj = sPListItem[fieldInfo.fieldName];
				if (obj == null)
				{
					return string.Empty;
				}
				return obj.ToString();
			}
			return sPListItem.GetFormattedValue(fieldInfo.fieldName);
		}
		return string.Empty;
	}
}
