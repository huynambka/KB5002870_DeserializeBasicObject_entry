namespace Microsoft.SharePoint.WebPartPages;

internal class SPBooleanFieldRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		object rowValue = navigator.GetRowValue(fieldInfo);
		if (rowValue == null)
		{
			return string.Empty;
		}
		bool flag = false;
		flag = ((!(rowValue is bool)) ? SPField.GetBoolValueFromString((string)rowValue, (int)navigator.ListItems.List.ParentWeb.RegionalSettings.LocaleId) : ((bool)rowValue));
		if (fieldInfo.virtualField == VirtualFieldType.OriginalValue)
		{
			if (!flag)
			{
				return "0";
			}
			return "1";
		}
		return SPFieldBoolean.GetFieldValueAsText(flag);
	}
}
