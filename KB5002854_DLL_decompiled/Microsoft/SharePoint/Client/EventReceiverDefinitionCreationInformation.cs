using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.EventReceiverDefinitionCreationInformation", ValueObject = true, ServerTypeId = "{2c15382f-b6e4-41f6-8616-4cbe0080a5de}")]
public class EventReceiverDefinitionCreationInformation : ClientValueObject
{
	private string m_receiverAssembly;

	private string m_receiverClass;

	private string m_receiverName;

	private int m_sequenceNumber;

	private EventReceiverSynchronization m_synchronization;

	private EventReceiverType m_eventType;

	private string m_receiverUrl;

	[Remote]
	public string ReceiverAssembly
	{
		get
		{
			return m_receiverAssembly;
		}
		set
		{
			m_receiverAssembly = value;
		}
	}

	[Remote]
	public string ReceiverClass
	{
		get
		{
			return m_receiverClass;
		}
		set
		{
			m_receiverClass = value;
		}
	}

	[Remote]
	public string ReceiverName
	{
		get
		{
			return m_receiverName;
		}
		set
		{
			m_receiverName = value;
		}
	}

	[Remote]
	public int SequenceNumber
	{
		get
		{
			return m_sequenceNumber;
		}
		set
		{
			m_sequenceNumber = value;
		}
	}

	[Remote]
	public EventReceiverSynchronization Synchronization
	{
		get
		{
			return m_synchronization;
		}
		set
		{
			m_synchronization = value;
		}
	}

	[Remote]
	public EventReceiverType EventType
	{
		get
		{
			return m_eventType;
		}
		set
		{
			m_eventType = value;
		}
	}

	[Remote]
	public string ReceiverUrl
	{
		get
		{
			return m_receiverUrl;
		}
		set
		{
			m_receiverUrl = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{2c15382f-b6e4-41f6-8616-4cbe0080a5de}";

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
		writer.WriteAttributeString("Name", "ReceiverAssembly");
		DataConvert.WriteValueToXmlElement(writer, (object)ReceiverAssembly, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ReceiverClass");
		DataConvert.WriteValueToXmlElement(writer, (object)ReceiverClass, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ReceiverName");
		DataConvert.WriteValueToXmlElement(writer, (object)ReceiverName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "SequenceNumber");
		DataConvert.WriteValueToXmlElement(writer, (object)SequenceNumber, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Synchronization");
		DataConvert.WriteValueToXmlElement(writer, (object)Synchronization, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "EventType");
		DataConvert.WriteValueToXmlElement(writer, (object)EventType, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ReceiverUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)ReceiverUrl, serializationContext);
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
		case "ReceiverAssembly":
			flag = true;
			reader.ReadName();
			m_receiverAssembly = reader.ReadString();
			break;
		case "ReceiverClass":
			flag = true;
			reader.ReadName();
			m_receiverClass = reader.ReadString();
			break;
		case "ReceiverName":
			flag = true;
			reader.ReadName();
			m_receiverName = reader.ReadString();
			break;
		case "SequenceNumber":
			flag = true;
			reader.ReadName();
			m_sequenceNumber = reader.ReadInt32();
			break;
		case "Synchronization":
			flag = true;
			reader.ReadName();
			m_synchronization = reader.ReadEnum<EventReceiverSynchronization>();
			break;
		case "EventType":
			flag = true;
			reader.ReadName();
			m_eventType = reader.ReadEnum<EventReceiverType>();
			break;
		case "ReceiverUrl":
			flag = true;
			reader.ReadName();
			m_receiverUrl = reader.ReadString();
			break;
		}
		return flag;
	}
}
