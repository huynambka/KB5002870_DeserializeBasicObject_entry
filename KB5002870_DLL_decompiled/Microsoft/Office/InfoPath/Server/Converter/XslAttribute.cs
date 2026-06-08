using System.Text;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslAttribute : XslInstruction
{
	internal const string ElementName = "attribute";

	private XmlQualifiedName _name;

	private string _namespace;

	internal override XslInstructionType InstructionType => XslInstructionType.Attribute;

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

	internal string Namespace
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

	internal XslAttribute(XmlParsable parentNode)
		: base(ParseChildFilter.HandleElementsAndText, parentNode)
	{
		_name = XmlQualifiedName.Empty;
		_namespace = string.Empty;
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "attribute";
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
			case "namespace":
				_namespace = reader.Value;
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

	internal override void ParseChild(XmlReader reader)
	{
		XslInstruction xslInstruction = XslParser.ParseCharTemplate(reader, this);
		if (xslInstruction != null)
		{
			base.ChildInstructions.Add(xslInstruction);
		}
		else
		{
			base.ParseChild(reader);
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

	internal void SetValue(string value)
	{
		XslText xslText = new XslText(base.Log);
		xslText.Value = value;
		base.ChildInstructions.Clear();
		base.ChildInstructions.Add(xslText);
	}
}
