using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPLookupFieldRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		if (fieldInfo.virtualField == VirtualFieldType.OriginalValue)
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
		return SPListItem.StringFromSafeArrayObject(navigator.GetRowValue(fieldInfo), GetField(fieldInfo, navigator));
	}
}
