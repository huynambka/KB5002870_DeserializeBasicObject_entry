using System;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D4A RID: 11594
	internal class SPUrlEncodeAsUrlRenderWorker : SPFieldRefRenderWorker
	{
		// Token: 0x0601C230 RID: 115248 RVA: 0x00995E3C File Offset: 0x0099403C
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			string text = base.RenderField(fieldInfo, navigator);
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SPUrlEncodeAsUrlRenderWorker.SupportPoundPercent, "1/30/2017", "Support PoundPercent for DataPipe"))
			{
				return SPHttpUtility.UrlPathEncode(text, false, false);
			}
			return SPEncode.UrlEncodeAsUrl(text);
		}

		// Token: 0x04017777 RID: 96119
		private static readonly Guid SupportPoundPercent = new Guid("A474A873-3E21-4259-8BC7-1EA86EC5A497");
	}
}
