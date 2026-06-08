using System;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Dialogs;

[Serializable]
internal class DialogButton
{
	internal enum SpecialValue
	{
		ButtonIndex,
		ButtonCaption,
		ButtonCode,
		ButtonAccessKey,
		ButtonType
	}

	private string _caption;

	private string _code;

	private string _accessKey;

	private bool _terminating;

	private bool _default;

	internal DialogButton(string caption, string code, bool terminating, bool defaultButton)
		: this(caption, code, "", terminating, defaultButton)
	{
	}

	internal DialogButton(string caption, string code, string accessKey, bool terminating, bool defaultButton)
	{
		_caption = caption;
		_code = code;
		_accessKey = accessKey;
		_terminating = terminating;
		_default = defaultButton;
	}

	internal static void RenderTemplate(DialogTemplateWriter writer)
	{
		writer.WriteStartElement(HtmlElement.Input);
		writer.WriteAttribute(HtmlAttribute.Class, "DialogButton");
		writer.WriteStartAttribute(HtmlAttribute.Type);
		writer.WriteSpecialAttributeValue(4);
		writer.WriteEndAttribute();
		writer.WriteStartAttribute(HtmlAttribute.Id);
		writer.WriteAttributeValue("DialogButton");
		writer.WriteSpecialAttributeValue(0);
		writer.WriteEndAttribute();
		writer.WriteStartAttribute(HtmlAttribute.OnClick, verifiedSafeValue: true);
		writer.WriteSpecialAttributeValue(2);
		writer.WriteEndAttribute();
		writer.WriteStartAttribute(HtmlAttribute.Accesskey);
		writer.WriteSpecialAttributeValue(3);
		writer.WriteEndAttribute();
		writer.WriteStartAttribute(HtmlAttribute.Value);
		writer.WriteSpecialAttributeValue(1);
		writer.WriteEndAttribute();
		writer.WriteEndElement();
	}

	internal void RenderData(ScriptWriter scriptWriter, int index)
	{
		scriptWriter.WriteStartArray();
		scriptWriter.WriteValue(index);
		scriptWriter.WriteValue(_caption);
		string text = _code;
		if (_terminating)
		{
			text = "Dialog.OnTerminateButton();" + text;
		}
		text += ";Util.StopEventProprogation(event);return false;";
		scriptWriter.WriteValue(text);
		scriptWriter.WriteValue(_accessKey);
		scriptWriter.WriteValue(_default ? "submit" : "button");
		scriptWriter.WriteEndArray();
	}

	internal static void RenderSeperatorTemplate(DialogTemplateWriter writer)
	{
		writer.WriteStartElement(HtmlElement.Span);
		writer.WriteAttribute(HtmlAttribute.Style, "margin-left:3px;margin-right:3px;");
		writer.WriteEndElement();
	}
}
