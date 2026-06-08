using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class NonSubmitButton : Button
{
	protected override void Render(HtmlTextWriter output)
	{
		string valueToEncode = WebPartPageResource.GetString("BuilderToolTip");
		output.AddAttribute(HtmlTextWriterAttribute.Type, "button", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Value, SPHttpUtility.HtmlEncode(base.Text), fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(valueToEncode), fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Id, ClientID, fEncode: false);
		output.AddAttribute("onclick", SPHttpUtility.HtmlEncode(base.Attributes["onclick"]), fEndode: false);
		output.AddAttribute("onblur", SPHttpUtility.HtmlEncode(base.Attributes["onblur"]), fEndode: false);
		output.AddAttribute("class", SPHttpUtility.HtmlEncode(CssClass), fEndode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Input);
		output.RenderEndTag();
	}
}
