using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPMenuOption : HtcMenuOption
{
	private const string _adminQualifier = "MSOAdmin_";

	private const string _adminRadioButtonName = "MSOAdmin_RadioButton";

	private SPMenuOption()
	{
	}

	internal static void RenderAsNavigation(string displayText, string popupText, string onClickText, string linkID, HtmlTextWriter output)
	{
		RenderAsNavigation(displayText, popupText, onClickText, linkID, output, needsEncoding: true);
	}

	internal static void RenderAsNavigation(string displayText, string popupText, string onClickText, string linkID, HtmlTextWriter output, bool needsEncoding)
	{
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGenericBulletItem", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Align, "absmiddle", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/bullet.gif")), fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Img);
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/blank.gif")), fEncode: false);
		output.AddStyleAttribute("width", "4");
		output.RenderBeginTag(HtmlTextWriterTag.Img);
		output.RenderEndTag();
		if (popupText != null)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Title, needsEncoding ? SPHttpUtility.HtmlEncode(popupText) : popupText, fEncode: false);
		}
		if (linkID != null && linkID.Length > 0)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Id, needsEncoding ? SPHttpUtility.HtmlEncode(linkID) : linkID, fEncode: false);
		}
		if (onClickText != null && onClickText.Length > 0)
		{
			if (!onClickText.ToLower(CultureInfo.CurrentUICulture).StartsWith("javascript:"))
			{
				onClickText = "javascript:" + onClickText;
			}
			output.AddAttribute(HtmlTextWriterAttribute.Href, "#", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Onclick, needsEncoding ? SPHttpUtility.EcmaScriptStringLiteralEncode(onClickText) : onClickText, fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.A);
		}
		else
		{
			output.RenderBeginTag(HtmlTextWriterTag.Span);
		}
		if (needsEncoding)
		{
			displayText = SPHttpUtility.HtmlEncode(displayText);
		}
		output.Write(SPHttpUtility.NoEncode(displayText));
		output.RenderEndTag();
		output.RenderEndTag();
	}

	internal static void RenderAdministrativeAsNavigation(string displayText, string popupText, string onClickText, HtmlTextWriter output, bool Checked, string id)
	{
		output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(popupText), fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.AddAttribute("valign", "top", fEndode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		output.AddAttribute(HtmlTextWriterAttribute.Type, "radio", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Name, "MSOAdmin_RadioButton", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOAdmin_" + id, fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Onclick, SPHttpUtility.HtmlEncode(onClickText), fEncode: false);
		if (Checked)
		{
			output.AddAttribute("checked", "true", fEndode: false);
		}
		output.RenderBeginTag(HtmlTextWriterTag.Input);
		output.RenderEndTag();
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Width, "100%", fEncode: false);
		if (Utility.IsBidiWeb())
		{
			output.AddAttribute(HtmlTextWriterAttribute.Align, "right", fEncode: false);
		}
		else
		{
			output.AddAttribute(HtmlTextWriterAttribute.Align, "left", fEncode: false);
		}
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		output.Write(SPHttpUtility.NoEncode(displayText));
		output.RenderEndTag();
		output.RenderEndTag();
	}
}
