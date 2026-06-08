using System;
using System.Collections;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

public class Tuple : IEnumerable, IXmlSerializable
{
	private const string xmlTagMemberDictionary = "MemberDictionary";

	private SerializableDictionary memberDictionary = new SerializableDictionary();

	public int Count => memberDictionary.Count;

	public void Add(string hierarchy, string member)
	{
		if (string.IsNullOrEmpty(hierarchy))
		{
			throw new ArgumentNullException("hierarchy");
		}
		if (string.IsNullOrEmpty(member))
		{
			throw new ArgumentNullException("member");
		}
		if (memberDictionary.Contains(hierarchy))
		{
			throw new ArgumentException(Helper.GetString("QueryState_DuplicateHierarchy", Helper.GetCurrentUICulture()));
		}
		memberDictionary[hierarchy] = member;
	}

	public string Get(string hierarchy)
	{
		if (string.IsNullOrEmpty(hierarchy))
		{
			throw new ArgumentNullException("hierarchy");
		}
		if (memberDictionary.Contains(hierarchy))
		{
			return memberDictionary[hierarchy].ToString();
		}
		return null;
	}

	public string GetHierarchy(int index)
	{
		if (index < 0 || index >= Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		string[] array = new string[Count];
		memberDictionary.CopyTo(array, 0);
		return array[index];
	}

	public new string ToString()
	{
		string[] array = new string[Count];
		memberDictionary.CopyTo(array, 0);
		string text = "";
		for (int i = 0; i < Count; i++)
		{
			text = text + ((i == 0) ? "( " : ", ") + Get(array[i]);
		}
		return text + " )";
	}

	protected virtual void CopyFrom(Tuple element)
	{
		foreach (object key in element.memberDictionary.Keys)
		{
			memberDictionary.Add(key, element.memberDictionary[key]);
		}
	}

	public virtual object Clone()
	{
		Tuple tuple = new Tuple();
		tuple.CopyFrom(this);
		return tuple;
	}

	public IEnumerator GetEnumerator()
	{
		return memberDictionary.GetEnumerator();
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
			string name;
			if ((name = reader.Name) != null && name == "MemberDictionary")
			{
				reader.ReadStartElement(reader.Name);
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(SerializableDictionary));
				memberDictionary = (SerializableDictionary)xmlSerializer.Deserialize(reader);
				reader.ReadEndElement();
			}
			else
			{
				reader.Skip();
			}
		}
		reader.ReadEndElement();
	}

	public void WriteXml(XmlWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteStartElement("MemberDictionary");
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(SerializableDictionary));
		xmlSerializer.Serialize(writer, memberDictionary);
		writer.WriteEndElement();
	}
}
