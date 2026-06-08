using System.Collections.Generic;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.MetaWeblog;

[XmlRoot("value", Namespace = "")]
public class Struct : IXmlSerializable
{
	public Dictionary<string, Value> members;

	public Struct()
	{
		members = new Dictionary<string, Value>();
	}

	public void AddMember(string name, object o)
	{
		members.Add(name, (o != null && o.GetType() == typeof(Value)) ? ((Value)o) : new Value(o));
	}

	public void WriteXml(XmlWriter writer)
	{
		if (writer == null)
		{
			return;
		}
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(Value));
		foreach (string key in members.Keys)
		{
			writer.WriteStartElement("member");
			writer.WriteElementString("name", key.ToString());
			xmlSerializer.Serialize(writer, members[key], Namespaces.Empty);
			writer.WriteEndElement();
		}
	}

	public void ReadXml(XmlReader reader)
	{
		if (reader != null)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(Value));
			reader.Read();
			while (reader.NodeType != XmlNodeType.EndElement)
			{
				reader.ReadStartElement("member");
				string key = reader.ReadElementString("name");
				Value value = (Value)xmlSerializer.Deserialize(reader);
				reader.ReadEndElement();
				reader.MoveToContent();
				members.Add(key, value);
			}
			reader.ReadEndElement();
		}
	}

	public XmlSchema GetSchema()
	{
		return null;
	}
}
