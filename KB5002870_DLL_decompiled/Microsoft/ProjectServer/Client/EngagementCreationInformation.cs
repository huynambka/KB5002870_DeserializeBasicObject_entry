using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.EngagementCreationInformation", ValueObject = true, ServerTypeId = "{52253f4e-712f-40c2-a9a3-a4f429affdf0}")]
public class EngagementCreationInformation : ClientValueObject
{
	private string m_description;

	private DateTime m_finish;

	private Guid m_id;

	private double m_maxUnits;

	private DateTime m_start;

	private IEnumerable<EngagementTimephasedPeriodCreationInformation> m_timephasedPeriodData;

	private string m_work;

	private TimeSpan m_workTimeSpan;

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
	public DateTime Finish
	{
		get
		{
			return m_finish;
		}
		set
		{
			m_finish = value;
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
	public double MaxUnits
	{
		get
		{
			return m_maxUnits;
		}
		set
		{
			m_maxUnits = value;
		}
	}

	[Remote]
	public DateTime Start
	{
		get
		{
			return m_start;
		}
		set
		{
			m_start = value;
		}
	}

	[Remote]
	public IEnumerable<EngagementTimephasedPeriodCreationInformation> TimephasedPeriodData
	{
		get
		{
			return m_timephasedPeriodData;
		}
		set
		{
			m_timephasedPeriodData = value;
		}
	}

	[Remote]
	public string Work
	{
		get
		{
			return m_work;
		}
		set
		{
			m_work = value;
		}
	}

	[Remote]
	public TimeSpan WorkTimeSpan
	{
		get
		{
			return m_workTimeSpan;
		}
		set
		{
			m_workTimeSpan = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{52253f4e-712f-40c2-a9a3-a4f429affdf0}";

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
		writer.WriteAttributeString("Name", "Description");
		DataConvert.WriteValueToXmlElement(writer, (object)Description, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Finish");
		DataConvert.WriteValueToXmlElement(writer, (object)Finish, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Id");
		DataConvert.WriteValueToXmlElement(writer, (object)Id, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "MaxUnits");
		DataConvert.WriteValueToXmlElement(writer, (object)MaxUnits, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Start");
		DataConvert.WriteValueToXmlElement(writer, (object)Start, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "TimephasedPeriodData");
		DataConvert.WriteValueToXmlElement(writer, (object)TimephasedPeriodData, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Work");
		DataConvert.WriteValueToXmlElement(writer, (object)Work, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "WorkTimeSpan");
		DataConvert.WriteValueToXmlElement(writer, (object)WorkTimeSpan, serializationContext);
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
		case "Description":
			flag = true;
			reader.ReadName();
			m_description = reader.ReadString();
			break;
		case "Finish":
			flag = true;
			reader.ReadName();
			m_finish = reader.ReadDateTime();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			m_id = reader.ReadGuid();
			break;
		case "MaxUnits":
			flag = true;
			reader.ReadName();
			m_maxUnits = reader.ReadDouble();
			break;
		case "Start":
			flag = true;
			reader.ReadName();
			m_start = reader.ReadDateTime();
			break;
		case "TimephasedPeriodData":
			flag = true;
			reader.ReadName();
			m_timephasedPeriodData = reader.ReadList<EngagementTimephasedPeriodCreationInformation>();
			break;
		case "Work":
			flag = true;
			reader.ReadName();
			m_work = reader.ReadString();
			break;
		case "WorkTimeSpan":
			flag = true;
			reader.ReadName();
			m_workTimeSpan = reader.ReadTimeSpan();
			break;
		}
		return flag;
	}
}
