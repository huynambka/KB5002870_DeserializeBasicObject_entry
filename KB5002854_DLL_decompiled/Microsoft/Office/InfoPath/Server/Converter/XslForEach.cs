using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslForEach : XslInstruction
{
	internal const string ElementName = "for-each";

	private string _selectXPath;

	private List<XslSort> _sortOrder;

	private bool _seenNodeOtherThanXslSort;

	internal override XslInstructionType InstructionType => XslInstructionType.ForEach;

	internal string SelectXPath
	{
		get
		{
			return _selectXPath;
		}
		set
		{
			_selectXPath = value;
		}
	}

	internal List<XslSort> SortOrder => _sortOrder;

	internal XslForEach(XmlParsable parentNode)
		: base(ParseChildFilter.HandleElementsAndText, parentNode)
	{
		_selectXPath = string.Empty;
		_sortOrder = new List<XslSort>();
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "for-each";
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0 && reader.LocalName == "select")
		{
			_selectXPath = reader.Value;
		}
		else
		{
			base.ParseAttribute(reader);
		}
	}

	internal override void ParseChild(XmlReader reader)
	{
		if (reader.NamespaceURI == "http://www.w3.org/1999/XSL/Transform" && reader.Name == "sort")
		{
			if (_seenNodeOtherThanXslSort)
			{
				base.Log.Add(ConverterLogId.ConverterXslParseUnexpectedSortChild, base.LogLocation);
				reader.Skip();
			}
			else
			{
				XslSort xslSort = new XslSort(this);
				xslSort.Parse(reader);
				_sortOrder.Add(xslSort);
			}
		}
		else
		{
			_seenNodeOtherThanXslSort = true;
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
}
