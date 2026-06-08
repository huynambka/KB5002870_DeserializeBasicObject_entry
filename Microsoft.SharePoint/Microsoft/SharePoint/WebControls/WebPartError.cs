using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200242F RID: 9263
	public class WebPartError : WebControl
	{
		// Token: 0x06016C4E RID: 93262 RVA: 0x008B1634 File Offset: 0x008AF834
		private WebPartError()
		{
		}

		// Token: 0x06016C4F RID: 93263 RVA: 0x008B163C File Offset: 0x008AF83C
		public WebPartError(string title, string description)
		{
			this.m_title = SPHttpUtility.HtmlEncode(title);
			this.m_description = SPHttpUtility.HtmlEncode(description);
		}

		// Token: 0x06016C50 RID: 93264 RVA: 0x008B165C File Offset: 0x008AF85C
		protected override void Render(HtmlTextWriter writer)
		{
			base.Render(writer);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-errorContainer");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-attractMode ms-webpart-errorTitle");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.WriteLine(this.m_title);
			writer.RenderEndTag();
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.WriteLine(this.m_description);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x0400E8AC RID: 59564
		private string m_title;

		// Token: 0x0400E8AD RID: 59565
		private string m_description;
	}
}
