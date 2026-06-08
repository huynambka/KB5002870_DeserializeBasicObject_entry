using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D45 RID: 11589
	internal class SPFieldRefRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C224 RID: 115236 RVA: 0x00995C15 File Offset: 0x00993E15
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			return "/" + base.RenderField(fieldInfo, navigator);
		}
	}
}
