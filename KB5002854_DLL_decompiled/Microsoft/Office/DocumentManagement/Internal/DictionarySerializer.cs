using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.Office.DocumentManagement.Internal;

public sealed class DictionarySerializer : IXmlSerializable
{
	public IDictionary<int, ListLocation> dictionary;

	public DictionarySerializer()
	{
		dictionary = new SortedList<int, ListLocation>();
	}

	private DictionarySerializer(IDictionary<int, ListLocation> dictionary)
	{
		this.dictionary = dictionary;
	}

	public static void Serialize(IDictionary<int, ListLocation> dictionary, TextWriter tw)
	{
		DictionarySerializer o = new DictionarySerializer(dictionary);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(DictionarySerializer));
		xmlSerializer.Serialize(tw, o);
	}

	public static IDictionary<int, ListLocation> Deserialize(TextReader tr)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(DictionarySerializer));
		DictionarySerializer dictionarySerializer = (DictionarySerializer)xmlSerializer.Deserialize(tr);
		return dictionarySerializer.dictionary;
	}

	XmlSchema IXmlSerializable.GetSchema()
	{
		return null;
	}

	void IXmlSerializable.ReadXml(XmlReader reader)
	{
		reader.Read();
		reader.ReadStartElement("dictionary");
		while (reader.NodeType != XmlNodeType.EndElement)
		{
			reader.ReadStartElement("item");
			int key = int.Parse(reader.ReadElementString("key"), CultureInfo.InvariantCulture);
			ListLocation value = new ListLocation(new Guid(reader.ReadElementString("webGuid")), new Guid(reader.ReadElementString("listGuid")));
			reader.ReadEndElement();
			reader.MoveToContent();
			dictionary.Add(key, value);
		}
		reader.ReadEndElement();
	}

	void IXmlSerializable.WriteXml(XmlWriter writer)
	{
		writer.WriteStartElement("dictionary");
		foreach (int key in dictionary.Keys)
		{
			ListLocation listLocation = dictionary[key];
			writer.WriteStartElement("item");
			writer.WriteElementString("key", key.ToString(CultureInfo.InvariantCulture));
			writer.WriteElementString("webGuid", listLocation.m_webGuid.ToString());
			writer.WriteElementString("listGuid", listLocation.m_listGuid.ToString());
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
	}
}
