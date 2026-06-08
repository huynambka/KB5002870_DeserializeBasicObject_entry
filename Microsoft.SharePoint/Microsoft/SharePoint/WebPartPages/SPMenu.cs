using System;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F12 RID: 12050
	internal class SPMenu : HtcMenu
	{
		// Token: 0x0601D230 RID: 119344 RVA: 0x009F82C5 File Offset: 0x009F64C5
		private SPMenu()
		{
		}

		// Token: 0x0601D231 RID: 119345 RVA: 0x009F82CD File Offset: 0x009F64CD
		internal static void RenderNavigationBeginTag(HtmlTextWriter output)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
		}

		// Token: 0x0601D232 RID: 119346 RVA: 0x009F82E5 File Offset: 0x009F64E5
		internal static void RenderNavigationEndTag(HtmlTextWriter output)
		{
			output.RenderEndTag();
		}
	}
}
