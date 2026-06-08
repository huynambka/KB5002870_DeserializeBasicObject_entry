using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200225B RID: 8795
	public class SuiteBarBrandingElement : WebControl
	{
		// Token: 0x0601587D RID: 88189 RVA: 0x008442E8 File Offset: 0x008424E8
		protected override void Render(HtmlTextWriter writer)
		{
			SPWebApplication context = SPWebApplication.Context;
			string text = ((context != null) ? context.SuiteBarBrandingElementHtml : null);
			if (text == null)
			{
				return;
			}
			writer.WriteLine(text);
		}
	}
}
