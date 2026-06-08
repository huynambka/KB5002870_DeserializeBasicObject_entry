using System.Xml;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public class XmlaParameter : IXmlaParameter
{
	private object value;

	public XmlaParameter(string name, object value)
		: base(name)
	{
		Util.Verify(value != null);
		this.value = value;
	}

	public override void WriteValue(XmlWriter xmlWriter)
	{
		xmlWriter.WriteStartElement("Value");
		string xmlType = XmlaConstants.GetXmlType(value.GetType());
		Util.Verify(xmlType != null);
		xmlWriter.WriteAttributeString("xsi", "type", null, xmlType);
		xmlWriter.WriteValue(value);
		xmlWriter.WriteEndElement();
	}

	public override XElement ValueAsXElement()
	{
		return new XElement(XNS.ana + "Value", value);
	}
}
