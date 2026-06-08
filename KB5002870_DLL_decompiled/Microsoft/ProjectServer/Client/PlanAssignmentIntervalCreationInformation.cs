using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.PlanAssignmentIntervalCreationInformation", ValueObject = true, ServerTypeId = "{0937cc31-9893-4f00-a3d8-d072304a785a}")]
public class PlanAssignmentIntervalCreationInformation : ClientValueObject
{
	private string m_duration;

	private DateTime m_interval;

	[Remote]
	public string Duration
	{
		get
		{
			return m_duration;
		}
		set
		{
			m_duration = value;
		}
	}

	[Remote]
	public DateTime Interval
	{
		get
		{
			return m_interval;
		}
		set
		{
			m_interval = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{0937cc31-9893-4f00-a3d8-d072304a785a}";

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
		writer.WriteAttributeString("Name", "Duration");
		DataConvert.WriteValueToXmlElement(writer, (object)Duration, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Interval");
		DataConvert.WriteValueToXmlElement(writer, (object)Interval, serializationContext);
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
		case "Duration":
			flag = true;
			reader.ReadName();
			m_duration = reader.ReadString();
			break;
		case "Interval":
			flag = true;
			reader.ReadName();
			m_interval = reader.ReadDateTime();
			break;
		}
		return flag;
	}
}
