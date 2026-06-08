using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.NavigationNodeCreationInformation", ValueObject = true, ServerTypeId = "{7aaaa605-79a9-4fda-ae1e-db952e5083e0}")]
public class NavigationNodeCreationInformation : ClientValueObject
{
	private bool m_asLastNode;

	private bool m_isExternal;

	private NavigationNode m_previousNode;

	private string m_title;

	private string m_url;

	[Remote]
	public bool AsLastNode
	{
		get
		{
			return m_asLastNode;
		}
		set
		{
			m_asLastNode = value;
		}
	}

	[Remote]
	public bool IsExternal
	{
		get
		{
			return m_isExternal;
		}
		set
		{
			m_isExternal = value;
		}
	}

	[Remote]
	public NavigationNode PreviousNode
	{
		get
		{
			return m_previousNode;
		}
		set
		{
			m_previousNode = value;
		}
	}

	[Remote]
	public string Title
	{
		get
		{
			return m_title;
		}
		set
		{
			m_title = value;
		}
	}

	[Remote]
	public string Url
	{
		get
		{
			return m_url;
		}
		set
		{
			m_url = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{7aaaa605-79a9-4fda-ae1e-db952e5083e0}";

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override void WriteToXml(XmlWriter writer, SerializationContext serializationContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (serializationContext == null)
		{
			throw new ArgumentNullException("serializationContext");
		}
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "AsLastNode");
		DataConvert.WriteValueToXmlElement(writer, (object)AsLastNode, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsExternal");
		DataConvert.WriteValueToXmlElement(writer, (object)IsExternal, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "PreviousNode");
		DataConvert.WriteValueToXmlElement(writer, (object)PreviousNode, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Title");
		DataConvert.WriteValueToXmlElement(writer, (object)Title, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Url");
		DataConvert.WriteValueToXmlElement(writer, (object)Url, serializationContext);
		writer.WriteEndElement();
		((ClientValueObject)this).WriteToXml(writer, serializationContext);
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientValueObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "AsLastNode":
			flag = true;
			reader.ReadName();
			m_asLastNode = reader.ReadBoolean();
			break;
		case "IsExternal":
			flag = true;
			reader.ReadName();
			m_isExternal = reader.ReadBoolean();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			m_title = reader.ReadString();
			break;
		case "Url":
			flag = true;
			reader.ReadName();
			m_url = reader.ReadString();
			break;
		}
		return flag;
	}
}
