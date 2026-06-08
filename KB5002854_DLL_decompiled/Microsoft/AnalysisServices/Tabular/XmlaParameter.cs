using System.Xml;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Tabular;

internal class XmlaParameter : IXmlaParameter
{
	private object value;

	public XmlaParameter(string name, object value)
		: base(name)
	{
		Utils.Verify(value != null);
		this.value = value;
	}

	public override void WriteValue(XmlWriter xmlWriter)
	{
		xmlWriter.WriteStartElement("Value");
		string xmlType = XmlaConstants.GetXmlType(value.GetType());
		Utils.Verify(xmlType != null);
		xmlWriter.WriteAttributeString("xsi", "type", null, xmlType);
		xmlWriter.WriteValue(value);
		xmlWriter.WriteEndElement();
	}

	public override XElement ValueAsXElement()
	{
		return new XElement(XmlaConstants.XNS.ana + "Value", value);
	}
}
