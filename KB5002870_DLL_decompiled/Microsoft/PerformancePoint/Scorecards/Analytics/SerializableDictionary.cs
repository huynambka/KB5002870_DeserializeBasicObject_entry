using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class SerializableDictionary : OrderedDictionary, IXmlSerializable
{
	public SerializableDictionary()
	{
	}

	protected SerializableDictionary(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public XmlSchema GetSchema()
	{
		return null;
	}

	public void ReadXml(XmlReader reader)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		bool isEmptyElement = reader.IsEmptyElement;
		reader.Read();
		if (isEmptyElement)
		{
			return;
		}
		while (reader.NodeType != XmlNodeType.EndElement)
		{
			reader.ReadStartElement("Item");
			reader.ReadStartElement("Key");
			reader.ReadStartElement("string");
			string key = reader.ReadContentAsString();
			reader.ReadEndElement();
			reader.ReadEndElement();
			reader.ReadStartElement("Value");
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(DictionaryEntry));
			switch (reader.Name)
			{
			case "MemberSetFormula":
				xmlSerializer = new XmlSerializer(typeof(MemberSetFormula));
				break;
			case "MemberList":
				xmlSerializer = new XmlSerializer(typeof(MemberList));
				break;
			case "string":
				xmlSerializer = new XmlSerializer(typeof(string));
				break;
			}
			object value = xmlSerializer.Deserialize(reader);
			reader.ReadEndElement();
			Add(key, value);
			reader.ReadEndElement();
			reader.MoveToContent();
		}
		reader.ReadEndElement();
	}

	public void WriteXml(XmlWriter writer)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(string));
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		IDictionaryEnumerator dictionaryEnumerator = GetEnumerator();
		try
		{
			while (dictionaryEnumerator.MoveNext())
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)dictionaryEnumerator.Current;
				writer.WriteStartElement("Item");
				writer.WriteStartElement("Key");
				xmlSerializer.Serialize(writer, dictionaryEntry.Key);
				writer.WriteEndElement();
				writer.WriteStartElement("Value");
				object value = dictionaryEntry.Value;
				XmlSerializer xmlSerializer2 = new XmlSerializer(value.GetType());
				xmlSerializer2.Serialize(writer, value);
				writer.WriteEndElement();
				writer.WriteEndElement();
			}
		}
		finally
		{
			IDisposable disposable = dictionaryEnumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}

	public void CopyTo(string[] keys, int index)
	{
		base.Keys.CopyTo(keys, index);
	}
}
