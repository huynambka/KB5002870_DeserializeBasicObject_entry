namespace Microsoft.SharePoint.WebPartPages;

internal class SPUrlFieldRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		string text = base.RenderField(fieldInfo, navigator);
		string text2 = ((fieldInfo.fieldIndex2 < 0) ? "" : (navigator.GetRowValue(fieldInfo.fieldIndex2) as string));
		return text + ", " + text2;
	}
}
