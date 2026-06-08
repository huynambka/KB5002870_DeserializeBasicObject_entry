using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Dialogs;

[Serializable]
internal abstract class BaseDialog
{
	internal enum SpecialValue
	{
		FocusRetainerTitle,
		DialogTitle,
		DialogButtons,
		Direction,
		ControlToFocus,
		TextAlignStyle
	}

	private const string DialogInfoVariableNamePrefix = "__dialogInfo_";

	private const string DialogTemplateVariableNamePrefix = "__dialogTemplate_";

	private const string GetDialogDataFunctionNamePrefix = "__GetDialogData_";

	protected string _title;

	private List<DialogButton> _buttons;

	internal static DialogManifest BaseDialogManifest = DialogManifest.GetDialogManifest("BaseDialog");

	internal virtual DialogManifest DialogManifest => BaseDialogManifest;

	internal virtual string Title
	{
		get
		{
			return _title;
		}
		set
		{
			_title = value;
		}
	}

	internal virtual string ControlToFocus => "";

	internal List<DialogButton> Buttons => _buttons;

	internal virtual uint Height => 0u;

	internal virtual uint Width => 500u;

	internal BaseDialog()
	{
		_title = string.Empty;
		_buttons = new List<DialogButton>();
	}

	internal virtual void RenderHtmlTemplate(DialogTemplateWriter writer, BrowserType browserType)
	{
		writer.WriteStartTemplate();
		RenderStandardDialog(writer, browserType);
		writer.WriteEndTemplate();
	}

	internal static string BuildWaitUIDialog(string pageLanguage, string pageTitle)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		SPWeb val = SiteAndWebCache.Fetch().EnsureRequestWeb();
		Browser browser = Browser.DetectBrowser(HttpContext.Current, val.UIVersion);
		if (browser.RenderType == RenderType.Strict)
		{
			if (browser.RootBrowserType == BrowserType.IE)
			{
				text = ((val.UIVersion < 15) ? "<meta http-equiv=\"X-UA-Compatible\" content=\"IE=8\"/>" : "<meta http-equiv=\"X-UA-Compatible\" content=\"IE=10\"/>");
			}
			text2 = "scroll=\"no\" class=\"v4master\" ";
		}
		string format = "\r\n<html lang='{3}'><head>{5}<title>{4}</title></head><body {6} style='margin: 0px;height:100%;'><div style='height:0px'><div id='_InfoPath_WaitUI' style='height:0px'>\r\n<div style='position:absolute;width:100%'><div style='width:100%;text-align:center;'><div style='height:100px;'></div><table style='margin:125px auto 75px;height:61px;width:300px;border:1px solid #dbdbdb;background-color:white;z-index:2500;{2}' cellpadding='0' cellspacing='0'>\r\n<tr>\r\n<td style=\"padding:16px;border:none;\">\r\n<img src='{0}' width='24' height='24' style='border:0px none white' alt='' />\r\n</td>\r\n<td style='padding:16px;'>\r\n<div role='alert' style='font:13px Tahoma;font-weight:normal;color:#676767'>{1}</div>\r\n</td>\r\n</tr>\r\n</table></div></div></div></div></body></html>";
		return string.Format(CultureInfo.InvariantCulture, format, UrlManager.GetFilePath(ServerFile.ActivityImage), SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.WaitUIText)), (Document.Direction == "rtl") ? "direction:rtl" : "", pageLanguage, SPHttpUtility.HtmlEncode(pageTitle), text, text2);
	}

	protected void RenderStandardDialog(DialogTemplateWriter writer, BrowserType browserType)
	{
		int num = SiteAndWebCache.Fetch().EnsureCompatibilityLevel();
		writer.WriteStartDialogMainTable(num);
		writer.WriteStartElement(HtmlElement.TR);
		writer.WriteStartElement(HtmlElement.TD);
		if (num == 14)
		{
			writer.WriteAttribute(HtmlAttribute.Style, "height:32px");
		}
		writer.WriteAttribute(HtmlAttribute.Class, "StandardDialogTitle");
		writer.WriteAttribute(HtmlAttribute.Id, "Dialog" + DialogManifest.DialogName);
		writer.WriteStartElement(HtmlElement.H3);
		writer.WriteAttribute(HtmlAttribute.Class, "StandardDialogTitleText");
		writer.WriteAttribute(HtmlAttribute.Style, "border:none;display:inline;");
		writer.WriteSpecialElementValue(1);
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.TR);
		writer.WriteStartElement(HtmlElement.TD);
		writer.WriteAttribute(HtmlAttribute.Class, "StandardDialogBody");
		writer.WriteStartElement(HtmlElement.Div);
		if (num < 15)
		{
			writer.WriteAttribute(HtmlAttribute.Style, "padding-top:17px;padding-bottom:17px");
		}
		RenderDialogBodyStyles(writer, browserType);
		RenderDialogBody(writer, browserType);
		RenderDialogBelowButtonsSection(writer, browserType);
		writer.WriteEndElement();
		WriteFocusableControl(writer);
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.TR);
		writer.WriteStartElement(HtmlElement.TD);
		writer.WriteAttribute(HtmlAttribute.Class, "StandardDialogButtonArea");
		writer.WriteStartAttribute(HtmlAttribute.Style);
		writer.WriteSpecialAttributeValue(5);
		writer.WriteEndAttribute();
		writer.WriteAttribute(HtmlAttribute.Id, "__DialogButtons");
		writer.WriteRepeatingContent(2, DialogButton.RenderTemplate, DialogButton.RenderSeperatorTemplate);
		writer.WriteStartElement(HtmlElement.A);
		writer.WriteAttribute(HtmlAttribute.Class, "ms-hidden");
		writer.WriteAttribute(HtmlAttribute.OnFocus, "Dialog.MaintainModalDialog();");
		writer.WriteAttribute(HtmlAttribute.Href, "#");
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndDialogMainTable();
	}

	internal static void WriteFocusableControl(DialogTemplateWriter writer)
	{
		writer.WriteStartElement(HtmlElement.Input);
		writer.WriteAttribute(HtmlAttribute.AutoComplete, "off");
		writer.WriteAttribute(HtmlAttribute.Type, "text");
		writer.WriteAttribute(HtmlAttribute.Tabindex, "-1");
		writer.WriteAttribute(HtmlAttribute.Style, "width:0px;height:0px;border:none;padding:0;border:0;position:absolute;");
		writer.WriteEndElement();
	}

	internal virtual void RenderDialogBody(DialogTemplateWriter writer, BrowserType browserType)
	{
	}

	internal virtual void RenderDialogBodyStyles(DialogTemplateWriter writer, BrowserType browserType)
	{
	}

	internal virtual void RenderDialogBelowButtonsSection(DialogTemplateWriter writer, BrowserType browserType)
	{
	}

	internal static void RenderDialogInfoScript(ScriptWriter scriptWriter, BaseDialog dialog)
	{
		scriptWriter.WriteStartVariableDeclaration("__dialogInfo_" + dialog.DialogManifest.DialogName);
		scriptWriter.WriteStartArray();
		scriptWriter.WriteValue(dialog.DialogManifest.DialogName);
		scriptWriter.WriteValue((int)dialog.DialogManifest.PageBackground);
		scriptWriter.WriteValue((int)dialog.DialogManifest.Template);
		scriptWriter.WriteValue((int)dialog.DialogManifest.Data);
		scriptWriter.WriteEndArray();
		scriptWriter.WriteEndVariableDeclaration();
	}

	internal static void RenderDialogTemplateScript(ScriptWriter scriptWriter, BaseDialog dialog, BrowserType browser, bool onDemandRendering)
	{
		DialogTemplateWriter writer = new DialogTemplateWriter(scriptWriter);
		string variableName = ((!onDemandRendering) ? ("__dialogTemplate_" + dialog.DialogManifest.DialogName) : "__dialogTemplate_");
		scriptWriter.WriteStartVariableDeclaration(variableName);
		dialog.RenderHtmlTemplate(writer, browser);
		scriptWriter.WriteEndVariableDeclaration();
	}

	internal static void RenderGetDialogDataFunctionScript(ScriptWriter scriptWriter, BaseDialog dialog, bool onDemandRendering)
	{
		string functionName = ((!onDemandRendering) ? ("__GetDialogData_" + dialog.DialogManifest.DialogName) : "__GetDialogData_");
		scriptWriter.WriteStartFunctionDeclaration(functionName);
		string functionBody = dialog.RenderGetDialogDataFunctionBody();
		scriptWriter.WriteUnsafeFunctionBody(functionBody);
		scriptWriter.WriteEndFunctionDeclaration();
	}

	internal string RenderGetDialogDataFunctionBody()
	{
		StringBuilder stringBuilder = new StringBuilder();
		RenderGetDialogDataFunctionBodyStart(stringBuilder);
		RenderSpecialValueStringDefinition(stringBuilder, 0, Title);
		RenderSpecialValueStringDefinition(stringBuilder, 1, Title);
		RenderSpecialValueCodeDefinition(stringBuilder, 3, "Dialog.GetDirection()");
		RenderSpecialValueStringDefinition(stringBuilder, 4, ControlToFocus);
		RenderSpecialValueCodeDefinition(stringBuilder, 5, "Dialog.TextAlignmentStyle()");
		RenderButtonData(stringBuilder, 2, Buttons);
		RenderGetDialogDataFunctionBodyContents(stringBuilder);
		RenderGetDialogDataFunctionBodyEnd(stringBuilder);
		return stringBuilder.ToString();
	}

	private static void RenderButtonData(StringBuilder stringBuilder, int specialValue, List<DialogButton> buttons)
	{
		int num = 0;
		TextWriter textWriter = new StringWriter(CultureInfo.InvariantCulture);
		using (ScriptWriter scriptWriter = new ScriptWriter(textWriter))
		{
			scriptWriter.WriteStartArray();
			foreach (DialogButton button in buttons)
			{
				button.RenderData(scriptWriter, num++);
			}
			scriptWriter.WriteEndArray();
		}
		RenderSpecialValueCodeDefinition(stringBuilder, specialValue, textWriter.ToString());
	}

	protected static void RenderGetDialogDataFunctionBodyStart(StringBuilder stringBuilder)
	{
		stringBuilder.Append("var arrData = new Array();");
	}

	protected static void RenderGetDialogDataFunctionBodyEnd(StringBuilder stringBuilder)
	{
		stringBuilder.Append("return arrData;");
	}

	protected abstract void RenderGetDialogDataFunctionBodyContents(StringBuilder stringBuilder);

	protected static void RenderSpecialValueCodeDefinition(StringBuilder stringBuilder, int specialValue, string codeValue)
	{
		RenderSpecialValueDefinition(stringBuilder, specialValue, codeValue);
	}

	protected static void RenderSpecialValueStringDefinition(StringBuilder stringBuilder, int specialValue, string stringValue)
	{
		RenderSpecialValueDefinition(stringBuilder, specialValue, "\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(stringValue) + "\"");
	}

	private static void RenderSpecialValueDefinition(StringBuilder stringBuilder, int specialValue, string value)
	{
		stringBuilder.Append("arrData[");
		stringBuilder.Append(specialValue);
		stringBuilder.Append("] = ");
		stringBuilder.Append(value);
		stringBuilder.Append(";");
	}
}
