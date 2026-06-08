namespace Microsoft.SharePoint.WebPartPages;

internal class SPFieldRefRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		return "/" + base.RenderField(fieldInfo, navigator);
	}
}
