using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F17 RID: 12055
	internal class SPMenuOption : HtcMenuOption
	{
		// Token: 0x0601D251 RID: 119377 RVA: 0x009F9495 File Offset: 0x009F7695
		private SPMenuOption()
		{
		}

		// Token: 0x0601D252 RID: 119378 RVA: 0x009F949D File Offset: 0x009F769D
		internal static void RenderAsNavigation(string displayText, string popupText, string onClickText, string linkID, HtmlTextWriter output)
		{
			SPMenuOption.RenderAsNavigation(displayText, popupText, onClickText, linkID, output, true);
		}

		// Token: 0x0601D253 RID: 119379 RVA: 0x009F94AC File Offset: 0x009F76AC
		internal static void RenderAsNavigation(string displayText, string popupText, string onClickText, string linkID, HtmlTextWriter output, bool needsEncoding)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGenericBulletItem", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Align, "absmiddle", false);
			output.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/bullet.gif")), false);
			output.RenderBeginTag(HtmlTextWriterTag.Img);
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/blank.gif")), false);
			output.AddStyleAttribute("width", "4");
			output.RenderBeginTag(HtmlTextWriterTag.Img);
			output.RenderEndTag();
			if (popupText != null)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Title, needsEncoding ? SPHttpUtility.HtmlEncode(popupText) : popupText, false);
			}
			if (linkID != null && linkID.Length > 0)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Id, needsEncoding ? SPHttpUtility.HtmlEncode(linkID) : linkID, false);
			}
			if (onClickText != null && onClickText.Length > 0)
			{
				if (!onClickText.ToLower(CultureInfo.CurrentUICulture).StartsWith("javascript:"))
				{
					onClickText = "javascript:" + onClickText;
				}
				output.AddAttribute(HtmlTextWriterAttribute.Href, "#", false);
				output.AddAttribute(HtmlTextWriterAttribute.Onclick, needsEncoding ? SPHttpUtility.EcmaScriptStringLiteralEncode(onClickText) : onClickText, false);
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

		// Token: 0x0601D254 RID: 119380 RVA: 0x009F9610 File Offset: 0x009F7810
		internal static void RenderAdministrativeAsNavigation(string displayText, string popupText, string onClickText, HtmlTextWriter output, bool Checked, string id)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(popupText), false);
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute("valign", "top", false);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.AddAttribute(HtmlTextWriterAttribute.Type, "radio", false);
			output.AddAttribute(HtmlTextWriterAttribute.Name, "MSOAdmin_RadioButton", false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOAdmin_" + id, false);
			output.AddAttribute(HtmlTextWriterAttribute.Onclick, SPHttpUtility.HtmlEncode(onClickText), false);
			if (Checked)
			{
				output.AddAttribute("checked", "true", false);
			}
			output.RenderBeginTag(HtmlTextWriterTag.Input);
			output.RenderEndTag();
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Width, "100%", false);
			if (Utility.IsBidiWeb())
			{
				output.AddAttribute(HtmlTextWriterAttribute.Align, "right", false);
			}
			else
			{
				output.AddAttribute(HtmlTextWriterAttribute.Align, "left", false);
			}
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.Write(SPHttpUtility.NoEncode(displayText));
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x040187BC RID: 100284
		private const string _adminQualifier = "MSOAdmin_";

		// Token: 0x040187BD RID: 100285
		private const string _adminRadioButtonName = "MSOAdmin_RadioButton";
	}
}
