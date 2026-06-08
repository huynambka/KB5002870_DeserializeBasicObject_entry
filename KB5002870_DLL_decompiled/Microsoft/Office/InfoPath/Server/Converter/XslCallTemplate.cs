using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslCallTemplate : XslInstruction
{
	internal const string ElementName = "call-template";

	private XmlQualifiedName _name;

	private XslTemplate _matchingTemplate;

	private List<XslWithParam> _parameters;

	private RecursionState _resursionState;

	internal override XslInstructionType InstructionType => XslInstructionType.CallTemplate;

	internal XmlQualifiedName Name => _name;

	internal XslTemplate MatchingTemplate
	{
		get
		{
			return _matchingTemplate;
		}
		set
		{
			_matchingTemplate = value;
		}
	}

	internal List<XslWithParam> Parameters
	{
		get
		{
			return _parameters;
		}
		set
		{
			_parameters = value;
		}
	}

	internal RecursionState ResursionState
	{
		get
		{
			return _resursionState;
		}
		set
		{
			_resursionState = value;
		}
	}

	internal XslCallTemplate(XmlParsable parentNode)
		: base(ParseChildFilter.HandleElements, parentNode)
	{
		_resursionState = RecursionState.Unknown;
		_name = XmlQualifiedName.Empty;
		_parameters = new List<XslWithParam>();
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "call-template";
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0 && reader.LocalName == "name")
		{
			_name = XslParser.ParseQualifiedName(reader, this);
		}
		else
		{
			base.ParseAttribute(reader);
		}
	}

	internal override void ParseChild(XmlReader reader)
	{
		if (reader.NamespaceURI == "http://www.w3.org/1999/XSL/Transform" && reader.LocalName == "with-param")
		{
			XslWithParam xslWithParam = new XslWithParam(this);
			xslWithParam.Parse(reader);
			_parameters.Add(xslWithParam);
		}
		else
		{
			base.ParseChild(reader);
		}
	}
}
