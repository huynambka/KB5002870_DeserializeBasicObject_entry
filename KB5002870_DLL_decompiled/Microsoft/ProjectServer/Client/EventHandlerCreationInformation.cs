using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.EventHandlerCreationInformation", ValueObject = true, ServerTypeId = "{5e2b3370-c655-4803-acd8-b3705905e433}")]
public class EventHandlerCreationInformation : ClientValueObject
{
	private string m_assemblyName;

	private string m_className;

	private string m_description;

	private string m_endpointUrl;

	private int m_eventId;

	private Guid m_id;

	private string m_name;

	private int m_order;

	[Remote]
	public string AssemblyName
	{
		get
		{
			return m_assemblyName;
		}
		set
		{
			m_assemblyName = value;
		}
	}

	[Remote]
	public string ClassName
	{
		get
		{
			return m_className;
		}
		set
		{
			m_className = value;
		}
	}

	[Remote]
	public string Description
	{
		get
		{
			return m_description;
		}
		set
		{
			m_description = value;
		}
	}

	[Remote]
	public string EndpointUrl
	{
		get
		{
			return m_endpointUrl;
		}
		set
		{
			m_endpointUrl = value;
		}
	}

	[Remote]
	public int EventId
	{
		get
		{
			return m_eventId;
		}
		set
		{
			m_eventId = value;
		}
	}

	[Remote]
	public Guid Id
	{
		get
		{
			return m_id;
		}
		set
		{
			m_id = value;
		}
	}

	[Remote]
	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	[Remote]
	public int Order
	{
		get
		{
			return m_order;
		}
		set
		{
			m_order = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{5e2b3370-c655-4803-acd8-b3705905e433}";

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
		writer.WriteAttributeString("Name", "AssemblyName");
		DataConvert.WriteValueToXmlElement(writer, (object)AssemblyName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ClassName");
		DataConvert.WriteValueToXmlElement(writer, (object)ClassName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Description");
		DataConvert.WriteValueToXmlElement(writer, (object)Description, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "EndpointUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)EndpointUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "EventId");
		DataConvert.WriteValueToXmlElement(writer, (object)EventId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Id");
		DataConvert.WriteValueToXmlElement(writer, (object)Id, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Name");
		DataConvert.WriteValueToXmlElement(writer, (object)Name, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Order");
		DataConvert.WriteValueToXmlElement(writer, (object)Order, serializationContext);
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
		case "AssemblyName":
			flag = true;
			reader.ReadName();
			m_assemblyName = reader.ReadString();
			break;
		case "ClassName":
			flag = true;
			reader.ReadName();
			m_className = reader.ReadString();
			break;
		case "Description":
			flag = true;
			reader.ReadName();
			m_description = reader.ReadString();
			break;
		case "EndpointUrl":
			flag = true;
			reader.ReadName();
			m_endpointUrl = reader.ReadString();
			break;
		case "EventId":
			flag = true;
			reader.ReadName();
			m_eventId = reader.ReadInt32();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			m_id = reader.ReadGuid();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			m_name = reader.ReadString();
			break;
		case "Order":
			flag = true;
			reader.ReadName();
			m_order = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
