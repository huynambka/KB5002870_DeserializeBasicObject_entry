using System;
using System.Web.UI;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002251 RID: 8785
	internal sealed class ViewPortMetaTag : SPControl
	{
		// Token: 0x06015843 RID: 88131 RVA: 0x0084363D File Offset: 0x0084183D
		protected override void Render(HtmlTextWriter output)
		{
			output.Write("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0, maximum-scale= 1.0, minimum-scale=1.0, user-scalable=no\"/>");
		}
	}
}
