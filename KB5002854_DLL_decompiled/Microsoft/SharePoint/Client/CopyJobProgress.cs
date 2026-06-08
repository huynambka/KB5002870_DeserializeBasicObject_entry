using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.CopyJobProgress", ValueObject = true, ServerTypeId = "{bc64b0db-1450-44be-9add-f15b09e8cfca}")]
public class CopyJobProgress : ClientValueObject
{
	private MigrationJobState m_jobState;

	private IList<string> m_logs;

	[Remote]
	public MigrationJobState JobState
	{
		get
		{
			return m_jobState;
		}
		set
		{
			m_jobState = value;
		}
	}

	[Remote]
	public IList<string> Logs
	{
		get
		{
			return m_logs;
		}
		set
		{
			m_logs = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{bc64b0db-1450-44be-9add-f15b09e8cfca}";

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
		writer.WriteAttributeString("Name", "JobState");
		DataConvert.WriteValueToXmlElement(writer, (object)JobState, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Logs");
		DataConvert.WriteValueToXmlElement(writer, (object)Logs, serializationContext);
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
		case "JobState":
			flag = true;
			reader.ReadName();
			m_jobState = reader.ReadEnum<MigrationJobState>();
			break;
		case "Logs":
			flag = true;
			reader.ReadName();
			m_logs = reader.ReadList<string>();
			break;
		}
		return flag;
	}
}
