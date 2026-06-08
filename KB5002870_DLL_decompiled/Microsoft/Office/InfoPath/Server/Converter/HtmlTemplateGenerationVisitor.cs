using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class HtmlTemplateGenerationVisitor : AspxDepthFirstWalkingVisitor
{
	private HtmlTemplateWriter _writer;

	private ConverterLog _converterLog;

	private int _currentInfopathControlCount;

	private bool _hasHtmlTemplateWritten;

	internal HtmlTemplateGenerationVisitor(ConverterLog converterLog, HtmlTemplateWriter writer)
	{
		_converterLog = converterLog;
		_writer = writer;
		_currentInfopathControlCount = -1;
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		if (_currentInfopathControlCount == -1)
		{
			_currentInfopathControlCount++;
			base.VisitInfoPathControl(control);
			return;
		}
		if (!_hasHtmlTemplateWritten)
		{
			_writer.WriteElementValue("");
		}
		_writer.WriteSpecialElementValue(_currentInfopathControlCount, HtmlEncodingType.NoEncoding);
		_currentInfopathControlCount++;
	}

	internal override void VisitHtmlControl(AspxHtmlControl control)
	{
		if (!Html.ElementKeyLookupTable.TryGetValue(control.Name, out var value))
		{
			_converterLog.Add(ConverterLogId.ConverterFixupDeprecatedRemovedTag, control.LogLocation, control.Name);
			base.VisitHtmlControl(control);
			return;
		}
		_hasHtmlTemplateWritten = true;
		_writer.WriteStartElement(value);
		WriteClasses(control);
		foreach (KeyValuePair<string, string> attribute in control.Attributes)
		{
			if (!Html.AttributeKeyLookupTable.TryGetValue(attribute.Key, out var value2))
			{
				_converterLog.Add(ConverterLogId.ConverterFixupDeprecatedRemovedAttribute, control.LogLocation, attribute.Key);
			}
			else if (!Html.GetAttributeInformation(value2).DropFromHtml)
			{
				_writer.WriteAttribute(value2, attribute.Value);
			}
		}
		base.VisitHtmlControl(control);
		_writer.WriteEndElement();
	}

	private string RenderStaticClassReferences(AspxHtmlControl control)
	{
		string result = string.Empty;
		switch (control.Name)
		{
		case "h1":
		case "h2":
		case "h3":
		case "h4":
		case "h5":
			result = " inheritFontFamily";
			break;
		}
		return result;
	}

	private void WriteClasses(AspxHtmlControl control)
	{
		List<RuleSet> list = control.CssClasses.ClassReferences[CssClassType.Normal];
		string text = string.Empty;
		if (list.Count > 0)
		{
			text = AspxControlCssClasses.RenderClasses(list);
		}
		text += RenderStaticClassReferences(control);
		if (!string.IsNullOrEmpty(text))
		{
			_writer.WriteAttribute(HtmlAttribute.Class, text);
		}
	}

	internal override void VisitText(AspxText text)
	{
		_writer.WriteElementValue(text.Value);
	}
}
