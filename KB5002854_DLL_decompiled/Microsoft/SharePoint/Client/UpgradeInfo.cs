using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.UpgradeInfo", ValueObject = true, ServerTypeId = "{a012e5fa-a28f-4232-9561-c4033f61c889}")]
public sealed class UpgradeInfo : ClientValueObject
{
	private string m_errorFile;

	private int m_errors;

	private DateTime m_lastUpdated;

	private string m_logFile;

	private DateTime m_requestDate;

	private int m_retryCount;

	private DateTime m_startTime;

	private UpgradeStatus m_status;

	private UpgradeType m_upgradeType;

	private int m_warnings;

	[Remote]
	public string ErrorFile => m_errorFile;

	[Remote]
	public int Errors => m_errors;

	[Remote]
	public DateTime LastUpdated => m_lastUpdated;

	[Remote]
	public string LogFile => m_logFile;

	[Remote]
	public DateTime RequestDate => m_requestDate;

	[Remote]
	public int RetryCount => m_retryCount;

	[Remote]
	public DateTime StartTime => m_startTime;

	[Remote]
	public UpgradeStatus Status => m_status;

	[Remote]
	public UpgradeType UpgradeType => m_upgradeType;

	[Remote]
	public int Warnings => m_warnings;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{a012e5fa-a28f-4232-9561-c4033f61c889}";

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
		writer.WriteAttributeString("Name", "ErrorFile");
		DataConvert.WriteValueToXmlElement(writer, (object)ErrorFile, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Errors");
		DataConvert.WriteValueToXmlElement(writer, (object)Errors, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "LastUpdated");
		DataConvert.WriteValueToXmlElement(writer, (object)LastUpdated, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "LogFile");
		DataConvert.WriteValueToXmlElement(writer, (object)LogFile, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RequestDate");
		DataConvert.WriteValueToXmlElement(writer, (object)RequestDate, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RetryCount");
		DataConvert.WriteValueToXmlElement(writer, (object)RetryCount, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "StartTime");
		DataConvert.WriteValueToXmlElement(writer, (object)StartTime, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Status");
		DataConvert.WriteValueToXmlElement(writer, (object)Status, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "UpgradeType");
		DataConvert.WriteValueToXmlElement(writer, (object)UpgradeType, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Warnings");
		DataConvert.WriteValueToXmlElement(writer, (object)Warnings, serializationContext);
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
		case "ErrorFile":
			flag = true;
			reader.ReadName();
			m_errorFile = reader.ReadString();
			break;
		case "Errors":
			flag = true;
			reader.ReadName();
			m_errors = reader.ReadInt32();
			break;
		case "LastUpdated":
			flag = true;
			reader.ReadName();
			m_lastUpdated = reader.ReadDateTime();
			break;
		case "LogFile":
			flag = true;
			reader.ReadName();
			m_logFile = reader.ReadString();
			break;
		case "RequestDate":
			flag = true;
			reader.ReadName();
			m_requestDate = reader.ReadDateTime();
			break;
		case "RetryCount":
			flag = true;
			reader.ReadName();
			m_retryCount = reader.ReadInt32();
			break;
		case "StartTime":
			flag = true;
			reader.ReadName();
			m_startTime = reader.ReadDateTime();
			break;
		case "Status":
			flag = true;
			reader.ReadName();
			m_status = reader.ReadEnum<UpgradeStatus>();
			break;
		case "UpgradeType":
			flag = true;
			reader.ReadName();
			m_upgradeType = reader.ReadEnum<UpgradeType>();
			break;
		case "Warnings":
			flag = true;
			reader.ReadName();
			m_warnings = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
