namespace Microsoft.Office.InfoPath.Server.Util;

internal class DialogTemplateWriter : HtmlTemplateWriter
{
	internal delegate void RenderTemplateDelegate(DialogTemplateWriter writer);

	internal DialogTemplateWriter(ScriptWriter scriptWriter)
		: base(scriptWriter)
	{
	}

	internal void WriteStartDialogMainTable(int compatibilityLevel)
	{
		WriteStartElement(HtmlElement.Table);
		WriteAttribute(HtmlAttribute.OnKeyPress, "Dialog.OnKeyPress(this, event);");
		WriteAttribute(HtmlAttribute.OnKeyDown, "Dialog.OnKeyPress(this, event);");
		WriteAttribute(HtmlAttribute.Cellpadding, "0px");
		WriteAttribute(HtmlAttribute.Cellspacing, "0px");
		WriteAttribute(HtmlAttribute.Role, "alertdialog");
		WriteAttribute(HtmlAttribute.Class, "StandardDialogMainTable");
		WriteStartAttribute(HtmlAttribute.Style);
		if (compatibilityLevel == 14)
		{
			WriteAttributeValue("height:262px;width:447px;border:1px solid #5c7da4;background-color:white;direction:");
		}
		else
		{
			WriteAttributeValue("width:447px;background-color:white;direction:");
		}
		WriteSpecialAttributeValue(3);
		WriteAttributeValue(";");
		WriteEndAttribute();
	}

	internal void WriteEndDialogMainTable()
	{
		WriteEndElement();
	}

	internal void WriteRepeatingContent(int specialValue, RenderTemplateDelegate RenderTemplate, RenderTemplateDelegate RenderSeperatorTemplate)
	{
		WriteElementValue(string.Empty);
		WriteCurrentHtmlFragment();
		_scriptWriter.WriteStartArray();
		_scriptWriter.WriteValue(specialValue);
		_scriptWriter.WriteStartArray();
		_scriptWriter.WriteStartArray();
		RenderTemplate(this);
		WriteCurrentHtmlFragment();
		_scriptWriter.WriteEndArray();
		_scriptWriter.WriteStartArray();
		RenderSeperatorTemplate(this);
		WriteCurrentHtmlFragment();
		_scriptWriter.WriteEndArray();
		_scriptWriter.WriteEndArray();
		_scriptWriter.WriteEndArray();
	}
}
