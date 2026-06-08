using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Tabular;

internal class ObjectRowsetSchema : IObjectRowsetSchema
{
	private XElement xmlSchema;

	private XElement sequence;

	private List<string> orderedPropertyList;

	private List<string> skippedProperties;

	XElement IObjectRowsetSchema.XmlSchema => xmlSchema;

	IList<string> IObjectRowsetSchema.OrderedPropertyList => orderedPropertyList;

	public ObjectRowsetSchema()
	{
		XNamespace xsd = XmlaConstants.XNS.xsd;
		sequence = new XElement(xsd + "sequence");
		xmlSchema = new XElement(xsd + "schema", new XAttribute(XNamespace.Xmlns + "xs", "http://www.w3.org/2001/XMLSchema"), new XAttribute(XNamespace.Xmlns + "sql", "urn:schemas-microsoft-com:xml-sql"), new XElement(xsd + "element", new XElement(xsd + "complexType", new XElement(xsd + "sequence", new XElement(xsd + "element", new XAttribute("type", "row"))))), new XElement(xsd + "complexType", new XAttribute("name", "row"), sequence));
		orderedPropertyList = new List<string>();
		skippedProperties = new List<string>();
	}

	public void AddXmlSchemaField(string propertyName, string propertyType)
	{
		AddXmlSchemaField(sequence, propertyName, propertyType, 0);
		orderedPropertyList.Add(propertyName);
	}

	private static void AddXmlSchemaField(XElement seq, string name, string type)
	{
		AddXmlSchemaField(seq, name, type, 0);
	}

	private static void AddXmlSchemaField(XElement seq, string name, string type, int minOccurs)
	{
		seq.Add(new XElement(XmlaConstants.XNS.xsd + "element", new XAttribute("name", name), new XAttribute("type", type), new XAttribute(XmlaConstants.XNS.sql + "field", name), new XAttribute("minOccurs", minOccurs.ToString())));
	}
}
