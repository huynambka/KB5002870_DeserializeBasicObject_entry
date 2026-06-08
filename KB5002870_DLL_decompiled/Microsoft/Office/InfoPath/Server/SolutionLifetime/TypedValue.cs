using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class TypedValue : IBinarySerializable
{
	private string _valueType;

	private string _value;

	private ParsedXPath _expression;

	internal string ValueType
	{
		get
		{
			return _valueType;
		}
		set
		{
			_valueType = value;
		}
	}

	internal string Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
		}
	}

	internal ParsedXPath Expression => _expression;

	internal void SetValueFromNode(Solution solution, XPathNavigator xmlNode)
	{
		_value = xmlNode.GetAttribute("value", string.Empty);
		_valueType = xmlNode.GetAttribute("valueType", string.Empty);
		if (_valueType == "expression" && _value != null)
		{
			_expression = solution.XPathManager.CreateXPath(_value, XPathManager.GetNamespaceManagerFromNavigator(xmlNode), ConverterLogId.ConverterXPathParsingFailedGenericXsf, ConverterLogLocation.Manifest(xmlNode));
		}
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteStringOrNull(_value);
		writer.WriteStringOrNull(_valueType);
		if (_valueType == "expression")
		{
			ParsedXPath.SerializationHelper.Serialize(writer, _expression);
		}
	}

	public void Deserialize(EnhancedBinaryReader reader, Solution solution)
	{
		_value = reader.ReadStringOrNull();
		_valueType = reader.ReadStringOrNull();
		if (_valueType == "expression")
		{
			_expression = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
		}
	}
}
