using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D4E RID: 11598
	internal class SPIfNewFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C239 RID: 115257 RVA: 0x00995F1A File Offset: 0x0099411A
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			return navigator.IsNewItem(fieldInfo);
		}
	}
}
