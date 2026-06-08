using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D4B RID: 11595
	internal class SPUrlScriptEncodeAsUrlRenderWorker : SPFieldRefRenderWorker
	{
		// Token: 0x0601C233 RID: 115251 RVA: 0x00995E90 File Offset: 0x00994090
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			return SPHttpUtility.EcmaScriptStringLiteralEncode(base.RenderField(fieldInfo, navigator));
		}
	}
}
