namespace Microsoft.SharePoint.WebPartPages;

internal class SPFileNameRenderWorker : SPLookupFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		string text = base.RenderField(fieldInfo, navigator);
		int num = text.LastIndexOf('.');
		if (num < 0)
		{
			return text;
		}
		return text.Substring(0, num);
	}
}
