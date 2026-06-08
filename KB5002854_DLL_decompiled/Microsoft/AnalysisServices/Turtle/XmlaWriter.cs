using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.AnalysisServices.Turtle;

internal static class XmlaWriter
{
	internal static void WriteCommand(XmlWriter xmlWriter, Action<XmlWriter> writeCommand, IEnumerable<IXmlaParameter> parameters, IEnumerable<XmlaProperty> properties, string sessionId)
	{
		xmlWriter.WriteStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
		xmlWriter.WriteStartElement("Header");
		xmlWriter.WriteStartElement("Session", "urn:schemas-microsoft-com:xml-analysis");
		xmlWriter.WriteAttributeString("SessionId", sessionId);
		xmlWriter.WriteAttributeString("mustUnderstand", "1");
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteStartElement("Body");
		xmlWriter.WriteStartElement("Execute", "urn:schemas-microsoft-com:xml-analysis");
		xmlWriter.WriteStartElement("Command");
		writeCommand(xmlWriter);
		xmlWriter.WriteEndElement();
		xmlWriter.WriteStartElement("Properties");
		if (properties != null)
		{
			xmlWriter.WriteStartElement("PropertyList");
			foreach (XmlaProperty property in properties)
			{
				xmlWriter.WriteElementString(property.Name, property.Value);
			}
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
		WriteParameters(xmlWriter, parameters);
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
	}

	private static void WriteParameters(XmlWriter xmlWriter, IEnumerable<IXmlaParameter> parameters)
	{
		xmlWriter.WriteStartElement("Parameters");
		xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
		xmlWriter.WriteAttributeString("xmlns", "xsd", null, "http://www.w3.org/2001/XMLSchema");
		if (parameters != null)
		{
			foreach (IXmlaParameter parameter in parameters)
			{
				xmlWriter.WriteStartElement("Parameter");
				xmlWriter.WriteElementString("Name", parameter.Name);
				parameter.WriteValue(xmlWriter);
				xmlWriter.WriteEndElement();
			}
		}
		xmlWriter.WriteEndElement();
	}
}
