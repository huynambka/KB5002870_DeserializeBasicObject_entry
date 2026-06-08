using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal abstract class XslVariableBase : XslInstruction
{
	private string _elementName;

	private string _select;

	private XmlQualifiedName _name;

	internal XmlQualifiedName Name => _name;

	internal string Select => _select;

	internal XslVariableBase(string elementName, XmlParsable parentNode)
		: base(ParseChildFilter.HandleElementsAndText, parentNode)
	{
		_name = XmlQualifiedName.Empty;
		_select = string.Empty;
		_elementName = elementName;
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == _elementName;
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0)
		{
			switch (reader.LocalName)
			{
			case "name":
				_name = XslParser.ParseQualifiedName(reader, this);
				break;
			case "select":
				_select = reader.Value;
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
		if (_select.Length == 0)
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
		else
		{
			base.Log.Add(ConverterLogId.ConverterXslParseVarChildAndSelect, base.LogLocation);
			reader.Skip();
		}
	}
}
