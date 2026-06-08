using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D6A RID: 11626
	internal class NonSubmitButton : Button
	{
		// Token: 0x0601C2EB RID: 115435 RVA: 0x0099A858 File Offset: 0x00998A58
		protected override void Render(HtmlTextWriter output)
		{
			string @string = WebPartPageResource.GetString("BuilderToolTip");
			output.AddAttribute(HtmlTextWriterAttribute.Type, "button", false);
			output.AddAttribute(HtmlTextWriterAttribute.Value, SPHttpUtility.HtmlEncode(base.Text), false);
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(@string), false);
			output.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0", false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID, false);
			output.AddAttribute("onclick", SPHttpUtility.HtmlEncode(base.Attributes["onclick"]), false);
			output.AddAttribute("onblur", SPHttpUtility.HtmlEncode(base.Attributes["onblur"]), false);
			output.AddAttribute("class", SPHttpUtility.HtmlEncode(this.CssClass), false);
			output.RenderBeginTag(HtmlTextWriterTag.Input);
			output.RenderEndTag();
		}
	}
}
