using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D3B RID: 11579
	internal class SPUrlFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C212 RID: 115218 RVA: 0x00995710 File Offset: 0x00993910
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			string text = base.RenderField(fieldInfo, navigator);
			string text2 = ((fieldInfo.fieldIndex2 < 0) ? "" : (navigator.GetRowValue(fieldInfo.fieldIndex2) as string));
			return text + ", " + text2;
		}
	}
}
