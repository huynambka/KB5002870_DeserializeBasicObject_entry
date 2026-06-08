using System;
using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D57 RID: 11607
	internal class SPEncodeFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C24C RID: 115276 RVA: 0x00996454 File Offset: 0x00994654
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			string text = HttpUtility.HtmlDecode(base.RenderField(fieldInfo, navigator));
			return SPHttpUtility.EcmaScriptStringLiteralEncode(text);
		}
	}
}
