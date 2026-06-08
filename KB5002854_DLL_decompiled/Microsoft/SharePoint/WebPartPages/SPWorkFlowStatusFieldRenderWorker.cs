namespace Microsoft.SharePoint.WebPartPages;

internal class SPWorkFlowStatusFieldRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		SPField field = GetField(fieldInfo, navigator);
		SPFieldWorkflowStatus sPFieldWorkflowStatus = field as SPFieldWorkflowStatus;
		return sPFieldWorkflowStatus.GetFieldAsHtml((string)navigator.GetRowValue(fieldInfo), navigator.ListItems.List);
	}
}
