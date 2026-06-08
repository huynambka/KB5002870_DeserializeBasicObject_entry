using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslApplyTemplates : XslInstruction
{
	internal const string ElementName = "apply-templates";

	private string _selectXPath;

	private XmlQualifiedName _mode;

	private List<XslSort> _sortOrder;

	private List<XslWithParam> _parameters;

	private XslTemplate _matchingTemplate;

	private RecursionState _resursionState;

	internal override XslInstructionType InstructionType => XslInstructionType.ApplyTemplates;

	internal XmlQualifiedName Mode => _mode;

	internal string SelectXPath => _selectXPath;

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

	internal List<XslSort> SortOrder => _sortOrder;

	internal List<XslWithParam> Parameters => _parameters;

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

	internal XslApplyTemplates(XmlParsable parentNode)
		: base(ParseChildFilter.HandleElements, parentNode)
	{
		_resursionState = RecursionState.Unknown;
		_selectXPath = ".";
		_mode = XmlQualifiedName.Empty;
		_sortOrder = new List<XslSort>();
		_parameters = new List<XslWithParam>();
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "apply-templates";
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length != 0)
		{
			base.ParseAttribute(reader);
			return;
		}
		switch (reader.LocalName)
		{
		case "select":
			_selectXPath = reader.Value;
			break;
		case "mode":
			_mode = XslParser.ParseQualifiedName(reader, this);
			break;
		default:
			base.ParseAttribute(reader);
			break;
		}
	}

	internal override void ParseChild(XmlReader reader)
	{
		if (reader.NamespaceURI != "http://www.w3.org/1999/XSL/Transform")
		{
			base.ParseChild(reader);
			return;
		}
		switch (reader.LocalName)
		{
		case "sort":
		{
			XslSort xslSort = new XslSort(this);
			xslSort.Parse(reader);
			_sortOrder.Add(xslSort);
			break;
		}
		case "with-param":
		{
			XslWithParam xslWithParam = new XslWithParam(this);
			xslWithParam.Parse(reader);
			break;
		}
		default:
			base.ParseChild(reader);
			break;
		}
	}
}
