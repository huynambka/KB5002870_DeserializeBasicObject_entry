using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal abstract class XslInstruction : XmlParsable
{
	private List<XslInstruction> _childInstructions;

	private XmlNamespaceManager _namespaceManager;

	private XslAttributes _attributes;

	internal abstract XslInstructionType InstructionType { get; }

	internal List<XslInstruction> ChildInstructions => _childInstructions;

	internal XslAttributes Attributes => _attributes;

	internal XmlNamespaceManager NamespaceManager
	{
		get
		{
			return _namespaceManager;
		}
		set
		{
			_namespaceManager = value;
		}
	}

	internal XslInstruction(XmlParsable parentNode)
		: this(ParseChildFilter.HandleAll, parentNode)
	{
		_attributes = new XslAttributes(parentNode);
	}

	internal XslInstruction(ParseChildFilter parseChildFilter, XmlParsable parentNode)
		: base(parseChildFilter, parentNode)
	{
		_childInstructions = new List<XslInstruction>();
		_attributes = new XslAttributes(this);
	}

	internal XslInstruction(ParseChildFilter parseChildFilter, ConverterLog log)
		: base(parseChildFilter, log)
	{
		_childInstructions = new List<XslInstruction>();
		_attributes = new XslAttributes(this);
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

	internal XslAttribute GetAttribute(string name)
	{
		return GetAttribute(name, string.Empty);
	}

	internal XslAttribute GetAttribute(string name, string namespaceUri)
	{
		return GetAttribute(name, namespaceUri, 0);
	}

	internal XslAttribute GetAttribute(string name, string namespaceUri, int occuranceNum)
	{
		int num = 0;
		foreach (XslAttribute attribute in Attributes)
		{
			if (string.Compare(attribute.Name.Name, name, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(attribute.Name.Namespace, namespaceUri, StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (num == occuranceNum)
				{
					return attribute;
				}
				num++;
			}
		}
		return null;
	}

	internal XslAttribute GetAttribute(HtmlAttribute attr)
	{
		string attributeName = Html.GetAttributeName(attr);
		return GetAttribute(attributeName, string.Empty);
	}

	internal XslInstruction SelectChild(XslInstructionType instructionType)
	{
		foreach (XslInstruction childInstruction in _childInstructions)
		{
			if (childInstruction.InstructionType == instructionType)
			{
				return childInstruction;
			}
		}
		return null;
	}
}
