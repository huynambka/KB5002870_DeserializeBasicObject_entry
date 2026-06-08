namespace Microsoft.SharePoint.WebPartPages;

internal class SPModStatFieldRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		return GetField(fieldInfo, navigator).GetFieldValueAsText(navigator.GetRowValue(fieldInfo));
	}
}
