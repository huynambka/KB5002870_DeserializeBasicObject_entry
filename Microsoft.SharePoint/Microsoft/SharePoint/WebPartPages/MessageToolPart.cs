using System;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DED RID: 11757
	internal sealed class MessageToolPart : ToolPart
	{
		// Token: 0x0601C81A RID: 116762 RVA: 0x009BCC40 File Offset: 0x009BAE40
		public MessageToolPart(string toolPartTitle, string messageToDisplay)
		{
			this.Title = toolPartTitle;
			this._messageToDisplay = messageToDisplay;
		}

		// Token: 0x0601C81B RID: 116763 RVA: 0x009BCC64 File Offset: 0x009BAE64
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			output.AddStyleAttribute("padding-top", "8px");
			output.AddStyleAttribute("padding-bottom", "8px");
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.Write(SPHttpUtility.HtmlEncode(this._messageToDisplay));
			output.RenderEndTag();
		}

		// Token: 0x0601C81C RID: 116764 RVA: 0x009BCCB0 File Offset: 0x009BAEB0
		public sealed override void ApplyChanges()
		{
		}

		// Token: 0x04017C47 RID: 97351
		private string _messageToDisplay = string.Empty;
	}
}
