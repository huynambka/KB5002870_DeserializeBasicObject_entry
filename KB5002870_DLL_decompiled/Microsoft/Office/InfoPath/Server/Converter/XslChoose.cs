using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslChoose : XslInstruction
{
	internal const string ElementName = "choose";

	internal List<XslWhen> _conditions;

	internal XslOtherwise _otherwise;

	internal override XslInstructionType InstructionType => XslInstructionType.Choose;

	internal List<XslWhen> Conditions => _conditions;

	internal XslOtherwise Otherwise
	{
		get
		{
			return _otherwise;
		}
		set
		{
			_otherwise = value;
		}
	}

	internal XslChoose(XmlParsable parentNode)
		: base(ParseChildFilter.HandleElements, parentNode)
	{
		_conditions = new List<XslWhen>();
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "choose";
		}
		return false;
	}

	internal override void ParseChild(XmlReader reader)
	{
		if (reader.NamespaceURI == "http://www.w3.org/1999/XSL/Transform")
		{
			switch (reader.LocalName)
			{
			case "when":
				if (_otherwise != null)
				{
					base.Log.Add(ConverterLogId.ConverterXslParseWhenAfterOtherwise, base.LogLocation);
					reader.Skip();
				}
				else
				{
					XslWhen xslWhen = new XslWhen(this);
					xslWhen.Parse(reader);
					_conditions.Add(xslWhen);
				}
				break;
			case "otherwise":
				if (_otherwise != null)
				{
					base.Log.Add(ConverterLogId.ConverterXslParseMultipleOtherwise, base.LogLocation);
					reader.Skip();
					break;
				}
				if (_conditions.Count == 0)
				{
					base.Log.Add(ConverterLogId.ConverterXslParseNoXslWhen, base.LogLocation);
				}
				_otherwise = new XslOtherwise(this);
				_otherwise.Parse(reader);
				break;
			default:
				base.ParseChild(reader);
				break;
			}
		}
		else
		{
			base.ParseChild(reader);
		}
	}
}
