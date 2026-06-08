using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D3A RID: 11578
	internal class SPModStatFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C210 RID: 115216 RVA: 0x009956F1 File Offset: 0x009938F1
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			return base.GetField(fieldInfo, navigator).GetFieldValueAsText(navigator.GetRowValue(fieldInfo));
		}
	}
}
