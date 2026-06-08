namespace Microsoft.SharePoint.WebPartPages;

internal class SPECBFieldRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		return navigator.GetDispEx();
	}
}
