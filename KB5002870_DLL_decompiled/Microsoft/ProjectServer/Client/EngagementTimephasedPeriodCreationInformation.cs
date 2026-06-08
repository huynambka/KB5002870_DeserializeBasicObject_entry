using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.EngagementTimephasedPeriodCreationInformation", ValueObject = true, ServerTypeId = "{af0665d0-6c93-4a50-bbaa-0e970a188754}")]
public class EngagementTimephasedPeriodCreationInformation : ClientValueObject
{
	private DateTime m_end;

	private double m_maxUnits;

	private DateTime m_start;

	private string m_work;

	private TimeSpan m_workTimeSpan;

	[Remote]
	public DateTime End
	{
		get
		{
			return m_end;
		}
		set
		{
			m_end = value;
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
	public override string TypeId => "{af0665d0-6c93-4a50-bbaa-0e970a188754}";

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
		writer.WriteAttributeString("Name", "End");
		DataConvert.WriteValueToXmlElement(writer, (object)End, serializationContext);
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
		case "End":
			flag = true;
			reader.ReadName();
			m_end = reader.ReadDateTime();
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
