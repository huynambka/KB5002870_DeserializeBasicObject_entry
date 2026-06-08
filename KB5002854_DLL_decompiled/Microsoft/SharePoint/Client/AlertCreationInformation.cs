using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.AlertCreationInformation", ValueObject = true, ServerTypeId = "{f0c12e8e-54f5-4e31-b015-f4f824eea024}")]
public class AlertCreationInformation : ClientValueObject
{
	private AlertFrequency m_alertFrequency;

	private string m_alertTemplateName;

	private DateTime m_alertTime;

	private AlertType m_alertType;

	private bool m_alwaysNotify;

	private AlertDeliveryChannel m_deliveryChannels;

	private AlertEventType m_eventType;

	private int m_eventTypeBitmask;

	private string m_filter;

	private ListItem m_item;

	private List m_list;

	private IDictionary<string, string> m_properties;

	private AlertStatus m_status;

	private string m_title;

	private User m_user;

	[Remote]
	public AlertFrequency AlertFrequency
	{
		get
		{
			return m_alertFrequency;
		}
		set
		{
			m_alertFrequency = value;
		}
	}

	[Remote]
	public string AlertTemplateName
	{
		get
		{
			return m_alertTemplateName;
		}
		set
		{
			m_alertTemplateName = value;
		}
	}

	[Remote]
	public DateTime AlertTime
	{
		get
		{
			return m_alertTime;
		}
		set
		{
			m_alertTime = value;
		}
	}

	[Remote]
	public AlertType AlertType
	{
		get
		{
			return m_alertType;
		}
		set
		{
			m_alertType = value;
		}
	}

	[Remote]
	public bool AlwaysNotify
	{
		get
		{
			return m_alwaysNotify;
		}
		set
		{
			m_alwaysNotify = value;
		}
	}

	[Remote]
	public AlertDeliveryChannel DeliveryChannels
	{
		get
		{
			return m_deliveryChannels;
		}
		set
		{
			m_deliveryChannels = value;
		}
	}

	[Remote]
	public AlertEventType EventType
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
	public int EventTypeBitmask
	{
		get
		{
			return m_eventTypeBitmask;
		}
		set
		{
			m_eventTypeBitmask = value;
		}
	}

	[Remote]
	public string Filter
	{
		get
		{
			return m_filter;
		}
		set
		{
			m_filter = value;
		}
	}

	[Remote]
	public ListItem Item
	{
		get
		{
			return m_item;
		}
		set
		{
			m_item = value;
		}
	}

	[Remote]
	public List List
	{
		get
		{
			return m_list;
		}
		set
		{
			m_list = value;
		}
	}

	[Remote]
	public IDictionary<string, string> Properties
	{
		get
		{
			return m_properties;
		}
		set
		{
			m_properties = value;
		}
	}

	[Remote]
	public AlertStatus Status
	{
		get
		{
			return m_status;
		}
		set
		{
			m_status = value;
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
	public User User
	{
		get
		{
			return m_user;
		}
		set
		{
			m_user = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{f0c12e8e-54f5-4e31-b015-f4f824eea024}";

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
		writer.WriteAttributeString("Name", "AlertFrequency");
		DataConvert.WriteValueToXmlElement(writer, (object)AlertFrequency, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "AlertTemplateName");
		DataConvert.WriteValueToXmlElement(writer, (object)AlertTemplateName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "AlertTime");
		DataConvert.WriteValueToXmlElement(writer, (object)AlertTime, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "AlertType");
		DataConvert.WriteValueToXmlElement(writer, (object)AlertType, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "AlwaysNotify");
		DataConvert.WriteValueToXmlElement(writer, (object)AlwaysNotify, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "DeliveryChannels");
		DataConvert.WriteValueToXmlElement(writer, (object)DeliveryChannels, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "EventType");
		DataConvert.WriteValueToXmlElement(writer, (object)EventType, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "EventTypeBitmask");
		DataConvert.WriteValueToXmlElement(writer, (object)EventTypeBitmask, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Filter");
		DataConvert.WriteValueToXmlElement(writer, (object)Filter, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Item");
		DataConvert.WriteValueToXmlElement(writer, (object)Item, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "List");
		DataConvert.WriteValueToXmlElement(writer, (object)List, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Properties");
		DataConvert.WriteValueToXmlElement(writer, (object)Properties, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Status");
		DataConvert.WriteValueToXmlElement(writer, (object)Status, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Title");
		DataConvert.WriteValueToXmlElement(writer, (object)Title, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "User");
		DataConvert.WriteValueToXmlElement(writer, (object)User, serializationContext);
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
		case "AlertFrequency":
			flag = true;
			reader.ReadName();
			m_alertFrequency = reader.ReadEnum<AlertFrequency>();
			break;
		case "AlertTemplateName":
			flag = true;
			reader.ReadName();
			m_alertTemplateName = reader.ReadString();
			break;
		case "AlertTime":
			flag = true;
			reader.ReadName();
			m_alertTime = reader.ReadDateTime();
			break;
		case "AlertType":
			flag = true;
			reader.ReadName();
			m_alertType = reader.ReadEnum<AlertType>();
			break;
		case "AlwaysNotify":
			flag = true;
			reader.ReadName();
			m_alwaysNotify = reader.ReadBoolean();
			break;
		case "DeliveryChannels":
			flag = true;
			reader.ReadName();
			m_deliveryChannels = reader.ReadEnum<AlertDeliveryChannel>();
			break;
		case "EventType":
			flag = true;
			reader.ReadName();
			m_eventType = reader.ReadEnum<AlertEventType>();
			break;
		case "EventTypeBitmask":
			flag = true;
			reader.ReadName();
			m_eventTypeBitmask = reader.ReadInt32();
			break;
		case "Filter":
			flag = true;
			reader.ReadName();
			m_filter = reader.ReadString();
			break;
		case "Properties":
			flag = true;
			reader.ReadName();
			m_properties = reader.ReadDictionary<string>();
			break;
		case "Status":
			flag = true;
			reader.ReadName();
			m_status = reader.ReadEnum<AlertStatus>();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			m_title = reader.ReadString();
			break;
		}
		return flag;
	}
}
