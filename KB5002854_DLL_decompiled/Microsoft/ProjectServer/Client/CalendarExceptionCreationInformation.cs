using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.CalendarExceptionCreationInformation", ValueObject = true, ServerTypeId = "{15a86477-a9f6-4e4d-9da9-1603b15d95c8}")]
public class CalendarExceptionCreationInformation : ClientValueObject
{
	private DateTime m_finish;

	private string m_name;

	private CalendarRecurrenceDays m_recurrenceDays;

	private int m_recurrenceFrequency;

	private int m_recurrenceMonth;

	private int m_recurrenceMonthDay;

	private CalendarRecurrenceType m_recurrenceType;

	private CalendarRecurrenceWeek m_recurrenceWeek;

	private int m_shift1Finish;

	private int m_shift1Start;

	private int m_shift2Finish;

	private int m_shift2Start;

	private int m_shift3Finish;

	private int m_shift3Start;

	private int m_shift4Finish;

	private int m_shift4Start;

	private int m_shift5Finish;

	private int m_shift5Start;

	private DateTime m_start;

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
	public CalendarRecurrenceDays RecurrenceDays
	{
		get
		{
			return m_recurrenceDays;
		}
		set
		{
			m_recurrenceDays = value;
		}
	}

	[Remote]
	public int RecurrenceFrequency
	{
		get
		{
			return m_recurrenceFrequency;
		}
		set
		{
			m_recurrenceFrequency = value;
		}
	}

	[Remote]
	public int RecurrenceMonth
	{
		get
		{
			return m_recurrenceMonth;
		}
		set
		{
			m_recurrenceMonth = value;
		}
	}

	[Remote]
	public int RecurrenceMonthDay
	{
		get
		{
			return m_recurrenceMonthDay;
		}
		set
		{
			m_recurrenceMonthDay = value;
		}
	}

	[Remote]
	public CalendarRecurrenceType RecurrenceType
	{
		get
		{
			return m_recurrenceType;
		}
		set
		{
			m_recurrenceType = value;
		}
	}

	[Remote]
	public CalendarRecurrenceWeek RecurrenceWeek
	{
		get
		{
			return m_recurrenceWeek;
		}
		set
		{
			m_recurrenceWeek = value;
		}
	}

	[Remote]
	public int Shift1Finish
	{
		get
		{
			return m_shift1Finish;
		}
		set
		{
			m_shift1Finish = value;
		}
	}

	[Remote]
	public int Shift1Start
	{
		get
		{
			return m_shift1Start;
		}
		set
		{
			m_shift1Start = value;
		}
	}

	[Remote]
	public int Shift2Finish
	{
		get
		{
			return m_shift2Finish;
		}
		set
		{
			m_shift2Finish = value;
		}
	}

	[Remote]
	public int Shift2Start
	{
		get
		{
			return m_shift2Start;
		}
		set
		{
			m_shift2Start = value;
		}
	}

	[Remote]
	public int Shift3Finish
	{
		get
		{
			return m_shift3Finish;
		}
		set
		{
			m_shift3Finish = value;
		}
	}

	[Remote]
	public int Shift3Start
	{
		get
		{
			return m_shift3Start;
		}
		set
		{
			m_shift3Start = value;
		}
	}

	[Remote]
	public int Shift4Finish
	{
		get
		{
			return m_shift4Finish;
		}
		set
		{
			m_shift4Finish = value;
		}
	}

	[Remote]
	public int Shift4Start
	{
		get
		{
			return m_shift4Start;
		}
		set
		{
			m_shift4Start = value;
		}
	}

	[Remote]
	public int Shift5Finish
	{
		get
		{
			return m_shift5Finish;
		}
		set
		{
			m_shift5Finish = value;
		}
	}

	[Remote]
	public int Shift5Start
	{
		get
		{
			return m_shift5Start;
		}
		set
		{
			m_shift5Start = value;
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

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{15a86477-a9f6-4e4d-9da9-1603b15d95c8}";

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
		writer.WriteAttributeString("Name", "Finish");
		DataConvert.WriteValueToXmlElement(writer, (object)Finish, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Name");
		DataConvert.WriteValueToXmlElement(writer, (object)Name, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RecurrenceDays");
		DataConvert.WriteValueToXmlElement(writer, (object)RecurrenceDays, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RecurrenceFrequency");
		DataConvert.WriteValueToXmlElement(writer, (object)RecurrenceFrequency, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RecurrenceMonth");
		DataConvert.WriteValueToXmlElement(writer, (object)RecurrenceMonth, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RecurrenceMonthDay");
		DataConvert.WriteValueToXmlElement(writer, (object)RecurrenceMonthDay, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RecurrenceType");
		DataConvert.WriteValueToXmlElement(writer, (object)RecurrenceType, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RecurrenceWeek");
		DataConvert.WriteValueToXmlElement(writer, (object)RecurrenceWeek, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Shift1Finish");
		DataConvert.WriteValueToXmlElement(writer, (object)Shift1Finish, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Shift1Start");
		DataConvert.WriteValueToXmlElement(writer, (object)Shift1Start, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Shift2Finish");
		DataConvert.WriteValueToXmlElement(writer, (object)Shift2Finish, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Shift2Start");
		DataConvert.WriteValueToXmlElement(writer, (object)Shift2Start, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Shift3Finish");
		DataConvert.WriteValueToXmlElement(writer, (object)Shift3Finish, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Shift3Start");
		DataConvert.WriteValueToXmlElement(writer, (object)Shift3Start, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Shift4Finish");
		DataConvert.WriteValueToXmlElement(writer, (object)Shift4Finish, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Shift4Start");
		DataConvert.WriteValueToXmlElement(writer, (object)Shift4Start, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Shift5Finish");
		DataConvert.WriteValueToXmlElement(writer, (object)Shift5Finish, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Shift5Start");
		DataConvert.WriteValueToXmlElement(writer, (object)Shift5Start, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Start");
		DataConvert.WriteValueToXmlElement(writer, (object)Start, serializationContext);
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
		case "Finish":
			flag = true;
			reader.ReadName();
			m_finish = reader.ReadDateTime();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			m_name = reader.ReadString();
			break;
		case "RecurrenceDays":
			flag = true;
			reader.ReadName();
			m_recurrenceDays = reader.ReadEnum<CalendarRecurrenceDays>();
			break;
		case "RecurrenceFrequency":
			flag = true;
			reader.ReadName();
			m_recurrenceFrequency = reader.ReadInt32();
			break;
		case "RecurrenceMonth":
			flag = true;
			reader.ReadName();
			m_recurrenceMonth = reader.ReadInt32();
			break;
		case "RecurrenceMonthDay":
			flag = true;
			reader.ReadName();
			m_recurrenceMonthDay = reader.ReadInt32();
			break;
		case "RecurrenceType":
			flag = true;
			reader.ReadName();
			m_recurrenceType = reader.ReadEnum<CalendarRecurrenceType>();
			break;
		case "RecurrenceWeek":
			flag = true;
			reader.ReadName();
			m_recurrenceWeek = reader.ReadEnum<CalendarRecurrenceWeek>();
			break;
		case "Shift1Finish":
			flag = true;
			reader.ReadName();
			m_shift1Finish = reader.ReadInt32();
			break;
		case "Shift1Start":
			flag = true;
			reader.ReadName();
			m_shift1Start = reader.ReadInt32();
			break;
		case "Shift2Finish":
			flag = true;
			reader.ReadName();
			m_shift2Finish = reader.ReadInt32();
			break;
		case "Shift2Start":
			flag = true;
			reader.ReadName();
			m_shift2Start = reader.ReadInt32();
			break;
		case "Shift3Finish":
			flag = true;
			reader.ReadName();
			m_shift3Finish = reader.ReadInt32();
			break;
		case "Shift3Start":
			flag = true;
			reader.ReadName();
			m_shift3Start = reader.ReadInt32();
			break;
		case "Shift4Finish":
			flag = true;
			reader.ReadName();
			m_shift4Finish = reader.ReadInt32();
			break;
		case "Shift4Start":
			flag = true;
			reader.ReadName();
			m_shift4Start = reader.ReadInt32();
			break;
		case "Shift5Finish":
			flag = true;
			reader.ReadName();
			m_shift5Finish = reader.ReadInt32();
			break;
		case "Shift5Start":
			flag = true;
			reader.ReadName();
			m_shift5Start = reader.ReadInt32();
			break;
		case "Start":
			flag = true;
			reader.ReadName();
			m_start = reader.ReadDateTime();
			break;
		}
		return flag;
	}
}
