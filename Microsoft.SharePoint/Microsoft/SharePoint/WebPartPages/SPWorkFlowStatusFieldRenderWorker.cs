using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D42 RID: 11586
	internal class SPWorkFlowStatusFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C21E RID: 115230 RVA: 0x00995A00 File Offset: 0x00993C00
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			SPField field = base.GetField(fieldInfo, navigator);
			SPFieldWorkflowStatus spfieldWorkflowStatus = field as SPFieldWorkflowStatus;
			return spfieldWorkflowStatus.GetFieldAsHtml((string)navigator.GetRowValue(fieldInfo), navigator.ListItems.List);
		}
	}
}
