using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D48 RID: 3400
	internal class WebControlUtility
	{
		// Token: 0x06009208 RID: 37384 RVA: 0x003EF2DE File Offset: 0x003ED4DE
		internal static string GetImageUrl(string strImageFileName)
		{
			return "/" + SPUtility.ContextLayoutsFolder + "/images/" + strImageFileName;
		}

		// Token: 0x06009209 RID: 37385 RVA: 0x003EF2F5 File Offset: 0x003ED4F5
		internal static void RenderBlankImage(HtmlTextWriter writer, int width, int height)
		{
			writer.Write("<img src='{0}' width='{1}' height='{2}' alt='' />", SPHttpUtility.NoEncode(AdminPageNames.BlankImage), SPHttpUtility.NoEncode(width.ToString(NumberFormatInfo.InvariantInfo)), SPHttpUtility.NoEncode(height.ToString(NumberFormatInfo.InvariantInfo)));
		}

		// Token: 0x0600920A RID: 37386 RVA: 0x003EF32E File Offset: 0x003ED52E
		internal static void RenderBlankImageBlock(HtmlTextWriter writer, int width, int height)
		{
			writer.Write("<img src='{0}' width='{1}' height='{2}' alt='' style='display: block' />", SPHttpUtility.NoEncode(AdminPageNames.BlankImage), SPHttpUtility.NoEncode(width.ToString(NumberFormatInfo.InvariantInfo)), SPHttpUtility.NoEncode(height.ToString(NumberFormatInfo.InvariantInfo)));
		}

		// Token: 0x0600920B RID: 37387 RVA: 0x003EF368 File Offset: 0x003ED568
		internal static string GetValidatorText(string errorImageUrl, string errorMessage, bool breakBefore, bool breakAfter)
		{
			string text = (breakBefore ? "<br/>" : string.Empty);
			if (string.IsNullOrEmpty(errorImageUrl) || !SPUrlUtility.IsProtocolAllowed(errorImageUrl))
			{
				text = text + "<span role='alert' >" + SPHttpUtility.HtmlEncode(errorMessage) + "</span>";
			}
			else
			{
				string text2 = text;
				text = string.Concat(new string[]
				{
					text2,
					"<img alt='' src='",
					SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(errorImageUrl)),
					"'><span role='alert' >",
					SPHttpUtility.HtmlEncode(errorMessage),
					"</span>"
				});
			}
			if (breakAfter)
			{
				text += "<br/>";
			}
			return text;
		}

		// Token: 0x0400517B RID: 20859
		internal const int SmallIndentSize = 3;

		// Token: 0x0400517C RID: 20860
		internal const int NormalIndentSize = 11;

		// Token: 0x0400517D RID: 20861
		internal const string DefaultErrorImageUrl = "";

		// Token: 0x0400517E RID: 20862
		internal const string AuthoringControlCssClass = "ms-authoringcontrols";

		// Token: 0x0400517F RID: 20863
		internal const string MultiLineTextBoxSupportSrcipt = "\r\n                function GetEffectTiveTextLengthInControl(ThisControl, SelectedText)\r\n                {\r\n                    var  EffectTiveTextLengthInControl = ThisControl.innerText.length;\r\n\r\n                    if (SelectedText != null && SelectedText.parentElement() == ThisControl)\r\n                    {\r\n                        EffectTiveTextLengthInControl -= SelectedText.text.length;\r\n                    }\r\n                    return EffectTiveTextLengthInControl;\r\n                }\r\n\r\n                function MultiLineTextBoxOnKeyPress(ThisControl, MaxLength)\r\n                {\r\n                    if (ThisControl.isMultiLine && MaxLength > 0) \r\n                    {\r\n                        var  SelectedText = document.selection.createRange();\r\n                        var  EffectTiveTextLengthInControl = GetEffectTiveTextLengthInControl(ThisControl, SelectedText);\r\n\r\n                        if (EffectTiveTextLengthInControl >= MaxLength)\r\n                        {\r\n                            event.returnValue = false;\r\n                        }\r\n                    }\r\n                }\r\n\r\n                function MultiLineTextBoxOnPaste(ThisControl, MaxLength)\r\n                {\r\n                    if (ThisControl.isMultiLine && MaxLength > 0)\r\n                    {\r\n                        var  SelectedText = document.selection.createRange();\r\n                        var  EffectTiveTextLengthInControl = GetEffectTiveTextLengthInControl(ThisControl, SelectedText);\r\n\r\n                        var  CanPasteLength = MaxLength - EffectTiveTextLengthInControl;\r\n\r\n                        if (CanPasteLength <= 0) \r\n                        {\r\n                            event.returnValue = false;\r\n                        }\r\n                        else \r\n                        {\r\n                            var TextToPaste = window.clipboardData.getData('Text');\r\n\r\n                            if (TextToPaste != null && TextToPaste.length > CanPasteLength)\r\n                            {\r\n                                TextToPaste = TextToPaste.substr(0, CanPasteLength);\r\n                                SelectedText.text = TextToPaste;\r\n                                event.returnValue = false;\r\n                            }\r\n                        }\r\n                    }\r\n                }\r\n";
	}
}
