using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client.SiteHealth;

[ScriptType("SP.SiteHealth.SiteHealthResult", ValueObject = true, ServerTypeId = "{3ba0823b-9b49-433b-a8a6-65a5139f06ec}")]
public sealed class SiteHealthResult : ClientValueObject
{
	private string m_messageAsText;

	private string m_ruleHelpLink;

	private Guid m_ruleId;

	private bool m_ruleIsRepairable;

	private string m_ruleName;

	private SiteHealthStatusType m_status;

	private DateTime m_timeStamp;

	[Remote]
	public string MessageAsText => m_messageAsText;

	[Remote]
	public string RuleHelpLink => m_ruleHelpLink;

	[Remote]
	public Guid RuleId => m_ruleId;

	[Remote]
	public bool RuleIsRepairable => m_ruleIsRepairable;

	[Remote]
	public string RuleName => m_ruleName;

	[Remote]
	public SiteHealthStatusType Status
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
	public DateTime TimeStamp
	{
		get
		{
			return m_timeStamp;
		}
		set
		{
			m_timeStamp = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{3ba0823b-9b49-433b-a8a6-65a5139f06ec}";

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
		writer.WriteAttributeString("Name", "MessageAsText");
		DataConvert.WriteValueToXmlElement(writer, (object)MessageAsText, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RuleHelpLink");
		DataConvert.WriteValueToXmlElement(writer, (object)RuleHelpLink, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RuleId");
		DataConvert.WriteValueToXmlElement(writer, (object)RuleId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RuleIsRepairable");
		DataConvert.WriteValueToXmlElement(writer, (object)RuleIsRepairable, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RuleName");
		DataConvert.WriteValueToXmlElement(writer, (object)RuleName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Status");
		DataConvert.WriteValueToXmlElement(writer, (object)Status, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "TimeStamp");
		DataConvert.WriteValueToXmlElement(writer, (object)TimeStamp, serializationContext);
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
		case "MessageAsText":
			flag = true;
			reader.ReadName();
			m_messageAsText = reader.ReadString();
			break;
		case "RuleHelpLink":
			flag = true;
			reader.ReadName();
			m_ruleHelpLink = reader.ReadString();
			break;
		case "RuleId":
			flag = true;
			reader.ReadName();
			m_ruleId = reader.ReadGuid();
			break;
		case "RuleIsRepairable":
			flag = true;
			reader.ReadName();
			m_ruleIsRepairable = reader.ReadBoolean();
			break;
		case "RuleName":
			flag = true;
			reader.ReadName();
			m_ruleName = reader.ReadString();
			break;
		case "Status":
			flag = true;
			reader.ReadName();
			m_status = reader.ReadEnum<SiteHealthStatusType>();
			break;
		case "TimeStamp":
			flag = true;
			reader.ReadName();
			m_timeStamp = reader.ReadDateTime();
			break;
		}
		return flag;
	}
}
