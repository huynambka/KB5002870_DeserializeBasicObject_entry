namespace Microsoft.SharePoint.WebPartPages;

internal class SPContentTypeFieldRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		SPField field = GetField(fieldInfo, navigator);
		string empty = string.Empty;
		if (field != null)
		{
			empty = (string)navigator.GetRowValue(fieldInfo.fieldIndex2);
			SPContentTypeId sPContentTypeId = new SPContentTypeId(empty);
			SPContentTypeCollection contentTypes = field.ParentList.ContentTypes;
			foreach (SPContentType item in contentTypes)
			{
				if (item.Id == sPContentTypeId)
				{
					return item.Name;
				}
			}
			return field.ParentList.Title;
		}
		return "";
	}
}
