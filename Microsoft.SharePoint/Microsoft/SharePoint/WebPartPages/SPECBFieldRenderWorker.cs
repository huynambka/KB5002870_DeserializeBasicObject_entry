using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D47 RID: 11591
	internal class SPECBFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C229 RID: 115241 RVA: 0x00995DCA File Offset: 0x00993FCA
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			return navigator.GetDispEx();
		}
	}
}
