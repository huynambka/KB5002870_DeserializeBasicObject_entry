using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D48 RID: 11592
	internal class SPUrlEncodeRenderWorker : SPFieldRefRenderWorker
	{
		// Token: 0x0601C22B RID: 115243 RVA: 0x00995DDA File Offset: 0x00993FDA
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			return SPEncode.UrlEncode(base.RenderField(fieldInfo, navigator));
		}
	}
}
