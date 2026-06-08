using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.PlanAssignmentCreationInformation", ValueObject = true, ServerTypeId = "{defe6814-d00e-4ebf-b8ba-61b42701fba4}")]
public class PlanAssignmentCreationInformation : ClientValueObject
{
	private BookingType m_bookingType;

	private Guid m_id;

	private IEnumerable<PlanAssignmentIntervalCreationInformation> m_intervals;

	private Guid m_resourceId;

	[Remote]
	public BookingType BookingType
	{
		get
		{
			return m_bookingType;
		}
		set
		{
			m_bookingType = value;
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
	public IEnumerable<PlanAssignmentIntervalCreationInformation> Intervals
	{
		get
		{
			return m_intervals;
		}
		set
		{
			m_intervals = value;
		}
	}

	[Remote]
	public Guid ResourceId
	{
		get
		{
			return m_resourceId;
		}
		set
		{
			m_resourceId = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{defe6814-d00e-4ebf-b8ba-61b42701fba4}";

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
		writer.WriteAttributeString("Name", "BookingType");
		DataConvert.WriteValueToXmlElement(writer, (object)BookingType, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Id");
		DataConvert.WriteValueToXmlElement(writer, (object)Id, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Intervals");
		DataConvert.WriteValueToXmlElement(writer, (object)Intervals, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ResourceId");
		DataConvert.WriteValueToXmlElement(writer, (object)ResourceId, serializationContext);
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
		case "BookingType":
			flag = true;
			reader.ReadName();
			m_bookingType = reader.ReadEnum<BookingType>();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			m_id = reader.ReadGuid();
			break;
		case "Intervals":
			flag = true;
			reader.ReadName();
			m_intervals = reader.ReadList<PlanAssignmentIntervalCreationInformation>();
			break;
		case "ResourceId":
			flag = true;
			reader.ReadName();
			m_resourceId = reader.ReadGuid();
			break;
		}
		return flag;
	}
}
