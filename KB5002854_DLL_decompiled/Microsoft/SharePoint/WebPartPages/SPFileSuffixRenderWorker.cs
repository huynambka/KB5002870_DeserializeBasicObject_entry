namespace Microsoft.SharePoint.WebPartPages;

internal class SPFileSuffixRenderWorker : SPLookupFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		string text = base.RenderField(fieldInfo, navigator);
		int num = text.LastIndexOf('.');
		if (num < 0)
		{
			return string.Empty;
		}
		return text.Substring(num + 1);
	}
}
