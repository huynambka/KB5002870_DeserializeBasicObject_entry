namespace Microsoft.SharePoint.WebPartPages;

internal class SPNewGroupFieldRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		SPField field = GetField(fieldInfo, navigator);
		if (navigator.IsNewGroup(field.InternalName, fieldInfo))
		{
			return BaseXsltListWebPart.XslOneString;
		}
		return string.Empty;
	}
}
