using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ListDataValidationFailure", ValueObject = true, ServerTypeId = "{6e0bc783-53a2-4506-827f-135040524794}")]
public class ListDataValidationFailure : ClientValueObject
{
	private string m_displayName;

	private string m_message;

	private string m_name;

	private ListDataValidationFailureReason m_reason;

	private ListDataValidationType m_validationType;

	[Remote]
	public string DisplayName => m_displayName;

	[Remote]
	public string Message => m_message;

	[Remote]
	public string Name => m_name;

	[Remote]
	public ListDataValidationFailureReason Reason => m_reason;

	[Remote]
	public ListDataValidationType ValidationType => m_validationType;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{6e0bc783-53a2-4506-827f-135040524794}";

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
		writer.WriteAttributeString("Name", "DisplayName");
		DataConvert.WriteValueToXmlElement(writer, (object)DisplayName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Message");
		DataConvert.WriteValueToXmlElement(writer, (object)Message, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Name");
		DataConvert.WriteValueToXmlElement(writer, (object)Name, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Reason");
		DataConvert.WriteValueToXmlElement(writer, (object)Reason, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ValidationType");
		DataConvert.WriteValueToXmlElement(writer, (object)ValidationType, serializationContext);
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
		case "DisplayName":
			flag = true;
			reader.ReadName();
			m_displayName = reader.ReadString();
			break;
		case "Message":
			flag = true;
			reader.ReadName();
			m_message = reader.ReadString();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			m_name = reader.ReadString();
			break;
		case "Reason":
			flag = true;
			reader.ReadName();
			m_reason = reader.ReadEnum<ListDataValidationFailureReason>();
			break;
		case "ValidationType":
			flag = true;
			reader.ReadName();
			m_validationType = reader.ReadEnum<ListDataValidationType>();
			break;
		}
		return flag;
	}
}
