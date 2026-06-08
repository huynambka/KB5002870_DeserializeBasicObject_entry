namespace Microsoft.SharePoint.WebPartPages;

internal class SPIfNewFieldRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		return navigator.IsNewItem(fieldInfo);
	}
}
