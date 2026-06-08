using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class XslTemplate : XmlParsable
{
	internal const string ElementName = "template";

	private XmlQualifiedName _mode;

	private string _match;

	private XmlQualifiedName _name;

	private double? _priority;

	private List<XslInstruction> _childInstructions;

	private List<XslParam> _parameters;

	private bool _seenOtherChildThanXslParam;

	private XmlNamespaceManager _namespaceManager;

	internal XmlQualifiedName Mode
	{
		get
		{
			return _mode;
		}
		set
		{
			_mode = value;
		}
	}

	internal string Match
	{
		get
		{
			return _match;
		}
		set
		{
			_match = value;
		}
	}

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

	internal double? Priority
	{
		get
		{
			return _priority;
		}
		set
		{
			_priority = value;
		}
	}

	internal List<XslInstruction> ChildInstructions => _childInstructions;

	internal List<XslParam> Parameters => _parameters;

	internal XmlNamespaceManager NamespaceManager => _namespaceManager;

	internal XslTemplate(XmlParsable parentNode)
		: base(ParseChildFilter.HandleElementsAndText, parentNode)
	{
		_mode = XmlQualifiedName.Empty;
		_match = string.Empty;
		_name = XmlQualifiedName.Empty;
		_priority = null;
		_childInstructions = new List<XslInstruction>();
		_parameters = new List<XslParam>();
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "template";
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0)
		{
			switch (reader.LocalName)
			{
			case "match":
				Match = reader.Value;
				break;
			case "mode":
				Mode = XslParser.ParseQualifiedName(reader, this);
				break;
			case "name":
				Name = XslParser.ParseQualifiedName(reader, this);
				break;
			case "priority":
				Priority = XslParser.ParseDouble(reader, this, 0.5);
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

	internal override void Parse(XmlReader reader)
	{
		_namespaceManager = new XmlNamespaceManager(reader.NameTable);
		IXmlNamespaceResolver xmlNamespaceResolver = (IXmlNamespaceResolver)reader;
		foreach (KeyValuePair<string, string> item in xmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope.All))
		{
			if (item.Key != "xmlns" && item.Key != "xml")
			{
				_namespaceManager.AddNamespace(item.Key, item.Value);
			}
		}
		base.Parse(reader);
	}

	internal override void ParseChild(XmlReader reader)
	{
		if (reader.NamespaceURI == "http://www.w3.org/1999/XSL/Transform" && reader.LocalName == "param")
		{
			if (_seenOtherChildThanXslParam)
			{
				base.Log.Add(ConverterLogId.ConverterXslParseParameterNotAtTop, base.LogLocation);
				reader.Skip();
			}
			else
			{
				XslParam xslParam = new XslParam(this);
				xslParam.Parse(reader);
				Parameters.Add(xslParam);
			}
		}
		else
		{
			_seenOtherChildThanXslParam = true;
			XslInstruction xslInstruction = XslParser.ParseTemplate(reader, this);
			if (xslInstruction != null)
			{
				ChildInstructions.Add(xslInstruction);
			}
			else
			{
				base.ParseChild(reader);
			}
		}
	}

	internal override void ValidateOnClose(XmlReader reader)
	{
		if (Match.Length == 0 && Name == XmlQualifiedName.Empty)
		{
			base.Log.Add(ConverterLogId.ConverterXslParseNoMatchAndNoName, base.LogLocation);
		}
		if (Match.Length == 0 && Mode != XmlQualifiedName.Empty)
		{
			base.Log.Add(ConverterLogId.ConverterXslParseNoMatchThenNoMode, base.LogLocation);
		}
	}
}
