using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResUIDToDistinguishedNamePostEventArgs : PostEventArgs, IXmlSerializable
{
	private const string ItemElementName = "pair";

	private const string KeyElementName = "key";

	private const string ValueElementName = "value";

	[XmlSerializedField]
	private Dictionary<Guid, string> _ResUIDToDistinguishedNameLookup;

	public Dictionary<Guid, string> ResUIDToDistinguishedNameLookup => _ResUIDToDistinguishedNameLookup;

	public ResUIDToDistinguishedNamePostEventArgs()
	{
	}

	public ResUIDToDistinguishedNamePostEventArgs(Dictionary<Guid, string> ResUIDToDistinguishedNameLookup)
	{
		_ResUIDToDistinguishedNameLookup = ResUIDToDistinguishedNameLookup;
	}

	XmlSchema IXmlSerializable.GetSchema()
	{
		return null;
	}

	void IXmlSerializable.ReadXml(XmlReader reader)
	{
		_ResUIDToDistinguishedNameLookup = new Dictionary<Guid, string>();
		if (reader.IsEmptyElement)
		{
			reader.Read();
			return;
		}
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(Guid));
		XmlSerializer xmlSerializer2 = new XmlSerializer(typeof(string));
		reader.Read();
		while (reader.NodeType != XmlNodeType.EndElement)
		{
			reader.ReadStartElement("pair");
			reader.ReadStartElement("key");
			Guid key = (Guid)xmlSerializer.Deserialize(reader);
			reader.ReadEndElement();
			reader.ReadStartElement("value");
			string value = (string)xmlSerializer2.Deserialize(reader);
			reader.ReadEndElement();
			_ResUIDToDistinguishedNameLookup[key] = value;
			reader.ReadEndElement();
			reader.MoveToContent();
		}
		reader.ReadEndElement();
	}

	void IXmlSerializable.WriteXml(XmlWriter writer)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(Guid));
		XmlSerializer xmlSerializer2 = new XmlSerializer(typeof(string));
		foreach (KeyValuePair<Guid, string> item in _ResUIDToDistinguishedNameLookup)
		{
			writer.WriteStartElement("pair");
			writer.WriteStartElement("key");
			xmlSerializer.Serialize(writer, item.Key);
			writer.WriteEndElement();
			writer.WriteStartElement("value");
			xmlSerializer2.Serialize(writer, item.Value);
			writer.WriteEndElement();
			writer.WriteEndElement();
		}
	}
}
