using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslElement : XslInstruction
{
	internal const string ElementName = "element";

	private XmlQualifiedName _name;

	private string _namespace;

	private List<XmlQualifiedName> _useAttributeSets;

	internal override XslInstructionType InstructionType => XslInstructionType.Element;

	internal XmlQualifiedName Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	protected string Namespace
	{
		get
		{
			return _namespace;
		}
		set
		{
			_namespace = value;
		}
	}

	internal List<XmlQualifiedName> UseAttributeSets => _useAttributeSets;

	internal XslElement(XmlParsable parentNode)
		: base(ParseChildFilter.HandleElementsAndText, parentNode)
	{
		_name = XmlQualifiedName.Empty;
		_namespace = string.Empty;
		_useAttributeSets = new List<XmlQualifiedName>();
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "element";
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
				Name = XslParser.ParseQualifiedName(reader, this);
				break;
			case "namespace":
				Namespace = reader.Value;
				break;
			case "use-attribute-sets":
			{
				string[] array = reader.Value.Split(' ');
				foreach (string text in array)
				{
					if (text.Length > 0)
					{
						_useAttributeSets.Add(XslParser.ParseQualifiedName(reader, this, text));
					}
				}
				break;
			}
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

	internal bool IsHtmlControl(string htmlTag)
	{
		if (string.IsNullOrEmpty(Name.Namespace) || Name.Namespace == "http://www.w3.org/1999/xhtml")
		{
			return string.Compare(Name.Name, htmlTag, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return false;
	}

	internal override void ValidateOnClose(XmlReader reader)
	{
		if (!string.IsNullOrEmpty(_namespace))
		{
			_name = XslParser.CreateQualifiedName(_name.Name, _namespace);
			_namespace = null;
		}
		else
		{
			_name = XslParser.CreateQualifiedName(_name.Name, _name.Namespace);
			_namespace = null;
		}
	}

	internal string GetValue()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (XslInstruction childInstruction in base.ChildInstructions)
		{
			if (childInstruction.InstructionType == XslInstructionType.Text)
			{
				XslText xslText = (XslText)childInstruction;
				stringBuilder.Append(xslText.Value);
			}
		}
		return stringBuilder.ToString();
	}
}
