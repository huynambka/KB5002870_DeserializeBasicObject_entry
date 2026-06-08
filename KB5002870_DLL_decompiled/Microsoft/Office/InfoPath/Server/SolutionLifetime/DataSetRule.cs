using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal abstract class DataSetRule : IBinarySerializable
{
	protected ParsedXPath _nodeXPath;

	protected string _nodeName;

	internal string NodeName => _nodeName;

	internal DataSetRule(XmlSchemaElement schemaElement, Solution solution, XmlNamespaceManager namespaceManager)
	{
		_nodeName = schemaElement.Name;
		string text = namespaceManager.LookupPrefix(schemaElement.QualifiedName.Namespace);
		string xPath = ".//" + (string.IsNullOrEmpty(text) ? string.Empty : (text + ":")) + _nodeName;
		_nodeXPath = solution.XPathManager.CreateXPath(xPath, namespaceManager, ConverterLogId.ConverterXPathParsingFailedDataAdapters, ConverterLogLocation.NoInformation());
	}

	internal DataSetRule()
	{
	}

	public virtual void Serialize(EnhancedBinaryWriter writer)
	{
		ParsedXPath.SerializationHelper.Serialize(writer, _nodeXPath);
		writer.WriteStringOrNull(_nodeName);
	}

	internal void Deserialize(EnhancedBinaryReader reader, Solution solution)
	{
		_nodeXPath = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
		_nodeName = reader.ReadStringOrNull();
	}
}
