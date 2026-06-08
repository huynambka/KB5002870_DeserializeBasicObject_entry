using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslValueOf : XslInstruction
{
	internal const string ElementName = "value-of";

	private string _selectXPath;

	private bool _disableOutputEscaping;

	internal override XslInstructionType InstructionType => XslInstructionType.ValueOf;

	internal string SelectXPath => _selectXPath;

	internal bool DisableOutputEscaping => _disableOutputEscaping;

	internal XslValueOf(XmlParsable parentNode)
		: base(ParseChildFilter.HandleElementsAndText, parentNode)
	{
		_selectXPath = string.Empty;
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "value-of";
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0)
		{
			switch (reader.LocalName)
			{
			case "select":
				_selectXPath = reader.Value;
				break;
			case "disable-output-escaping":
				_disableOutputEscaping = XslParser.ParseYesNo(reader, this, defaultValue: false);
				break;
			default:
				base.ParseAttribute(reader);
				break;
			}
		}
		else
		{
			base.ParseAttribute(reader);
		}
	}

	internal override void ParseChild(XmlReader reader)
	{
		XslInstruction xslInstruction = XslParser.ParseTemplate(reader, this);
		if (xslInstruction != null)
		{
			base.ChildInstructions.Add(xslInstruction);
		}
		else
		{
			base.ParseChild(reader);
		}
	}
}
