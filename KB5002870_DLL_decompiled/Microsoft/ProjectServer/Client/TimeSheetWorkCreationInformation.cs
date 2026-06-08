using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.TimeSheetWorkCreationInformation", ValueObject = true, ServerTypeId = "{af30dddc-cd0d-4c2f-a6cd-9b725e6d70d2}")]
public class TimeSheetWorkCreationInformation : ClientValueObject
{
	private string m_actualWork;

	private string m_comment;

	private DateTime m_end;

	private string m_nonBillableOvertimeWork;

	private string m_nonBillableWork;

	private string m_overtimeWork;

	private string m_plannedWork;

	private DateTime m_start;

	[Remote]
	public string ActualWork
	{
		get
		{
			return m_actualWork;
		}
		set
		{
			m_actualWork = value;
		}
	}

	[Remote]
	public string Comment
	{
		get
		{
			return m_comment;
		}
		set
		{
			m_comment = value;
		}
	}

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
	public string NonBillableOvertimeWork
	{
		get
		{
			return m_nonBillableOvertimeWork;
		}
		set
		{
			m_nonBillableOvertimeWork = value;
		}
	}

	[Remote]
	public string NonBillableWork
	{
		get
		{
			return m_nonBillableWork;
		}
		set
		{
			m_nonBillableWork = value;
		}
	}

	[Remote]
	public string OvertimeWork
	{
		get
		{
			return m_overtimeWork;
		}
		set
		{
			m_overtimeWork = value;
		}
	}

	[Remote]
	public string PlannedWork
	{
		get
		{
			return m_plannedWork;
		}
		set
		{
			m_plannedWork = value;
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
	public override string TypeId => "{af30dddc-cd0d-4c2f-a6cd-9b725e6d70d2}";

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
		writer.WriteAttributeString("Name", "ActualWork");
		DataConvert.WriteValueToXmlElement(writer, (object)ActualWork, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Comment");
		DataConvert.WriteValueToXmlElement(writer, (object)Comment, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "End");
		DataConvert.WriteValueToXmlElement(writer, (object)End, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "NonBillableOvertimeWork");
		DataConvert.WriteValueToXmlElement(writer, (object)NonBillableOvertimeWork, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "NonBillableWork");
		DataConvert.WriteValueToXmlElement(writer, (object)NonBillableWork, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "OvertimeWork");
		DataConvert.WriteValueToXmlElement(writer, (object)OvertimeWork, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "PlannedWork");
		DataConvert.WriteValueToXmlElement(writer, (object)PlannedWork, serializationContext);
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
		case "ActualWork":
			flag = true;
			reader.ReadName();
			m_actualWork = reader.ReadString();
			break;
		case "Comment":
			flag = true;
			reader.ReadName();
			m_comment = reader.ReadString();
			break;
		case "End":
			flag = true;
			reader.ReadName();
			m_end = reader.ReadDateTime();
			break;
		case "NonBillableOvertimeWork":
			flag = true;
			reader.ReadName();
			m_nonBillableOvertimeWork = reader.ReadString();
			break;
		case "NonBillableWork":
			flag = true;
			reader.ReadName();
			m_nonBillableWork = reader.ReadString();
			break;
		case "OvertimeWork":
			flag = true;
			reader.ReadName();
			m_overtimeWork = reader.ReadString();
			break;
		case "PlannedWork":
			flag = true;
			reader.ReadName();
			m_plannedWork = reader.ReadString();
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
