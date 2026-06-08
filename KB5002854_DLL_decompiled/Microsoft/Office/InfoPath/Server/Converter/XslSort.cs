using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslSort : XslInstruction
{
	internal enum SortCaseOrder
	{
		UpperFirst,
		LowerFirst,
		CultureSpecific
	}

	internal enum SortOrder
	{
		Ascending,
		Descending
	}

	internal const string ElementName = "sort";

	private string _select;

	private string _lang;

	private string _dataType;

	private SortOrder _order;

	private SortCaseOrder _caseOrder;

	internal override XslInstructionType InstructionType => XslInstructionType.Sort;

	internal string Select => _select;

	internal string DataType => _dataType;

	internal string Lang => _lang;

	internal SortOrder Order => _order;

	internal SortCaseOrder CaseOrder => _caseOrder;

	internal XslSort(XmlParsable parentNode)
		: base(ParseChildFilter.NoChildNodes, parentNode)
	{
		_order = SortOrder.Ascending;
		_caseOrder = SortCaseOrder.CultureSpecific;
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "sort";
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
				_select = reader.Value;
				break;
			case "lang":
				_lang = reader.Value;
				break;
			case "data-type":
				_dataType = reader.Value;
				break;
			case "order":
				switch (reader.Value)
				{
				case "ascending":
					_order = SortOrder.Ascending;
					break;
				case "descending":
					_order = SortOrder.Descending;
					break;
				default:
					base.Log.Add(ConverterLogId.ConverterXslParseIllegalSortOrder, base.LogLocation, reader.Value);
					_order = SortOrder.Ascending;
					break;
				}
				break;
			case "case-order":
				switch (reader.Value)
				{
				case "upper-first":
					_caseOrder = SortCaseOrder.UpperFirst;
					break;
				case "lower-first":
					_caseOrder = SortCaseOrder.LowerFirst;
					break;
				default:
					base.Log.Add(ConverterLogId.ConverterXslParseIllegalSortCaseOrder, base.LogLocation, reader.Value);
					_caseOrder = SortCaseOrder.CultureSpecific;
					break;
				}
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
}
