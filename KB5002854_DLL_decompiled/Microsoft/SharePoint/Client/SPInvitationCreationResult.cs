using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.SPInvitationCreationResult", ValueObject = true, ServerTypeId = "{56593357-67a4-41f7-b6d8-cce2d1013afe}")]
public sealed class SPInvitationCreationResult : ClientValueObject
{
	private string m_email;

	private string m_invitationLink;

	private bool m_succeeded;

	[Remote]
	public string Email => m_email;

	[Remote]
	public string InvitationLink => m_invitationLink;

	[Remote]
	public bool Succeeded => m_succeeded;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{56593357-67a4-41f7-b6d8-cce2d1013afe}";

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
		writer.WriteAttributeString("Name", "Email");
		DataConvert.WriteValueToXmlElement(writer, (object)Email, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "InvitationLink");
		DataConvert.WriteValueToXmlElement(writer, (object)InvitationLink, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Succeeded");
		DataConvert.WriteValueToXmlElement(writer, (object)Succeeded, serializationContext);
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
		case "Email":
			flag = true;
			reader.ReadName();
			m_email = reader.ReadString();
			break;
		case "InvitationLink":
			flag = true;
			reader.ReadName();
			m_invitationLink = reader.ReadString();
			break;
		case "Succeeded":
			flag = true;
			reader.ReadName();
			m_succeeded = reader.ReadBoolean();
			break;
		}
		return flag;
	}
}
