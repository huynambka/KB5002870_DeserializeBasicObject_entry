using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client.Sharing;

[ScriptType("SP.Sharing.UserSharingResult", ValueObject = true, ServerTypeId = "{782142b7-1bb8-495f-8a60-9940982de38e}")]
public class UserSharingResult : ClientValueObject
{
	private IEnumerable<Role> m_allowedRoles;

	private Role m_currentRole;

	private string m_displayName;

	private string m_email;

	private string m_invitationLink;

	private bool m_isUserKnown;

	private string m_message;

	private bool m_status;

	private string m_user;

	[Remote]
	public IEnumerable<Role> AllowedRoles => m_allowedRoles;

	[Remote]
	public Role CurrentRole => m_currentRole;

	[Remote]
	public string DisplayName => m_displayName;

	[Remote]
	public string Email => m_email;

	[Remote]
	public string InvitationLink => m_invitationLink;

	[Remote]
	public bool IsUserKnown => m_isUserKnown;

	[Remote]
	public string Message => m_message;

	[Remote]
	public bool Status => m_status;

	[Remote]
	public string User => m_user;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{782142b7-1bb8-495f-8a60-9940982de38e}";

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
		writer.WriteAttributeString("Name", "AllowedRoles");
		DataConvert.WriteValueToXmlElement(writer, (object)AllowedRoles, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "CurrentRole");
		DataConvert.WriteValueToXmlElement(writer, (object)CurrentRole, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "DisplayName");
		DataConvert.WriteValueToXmlElement(writer, (object)DisplayName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Email");
		DataConvert.WriteValueToXmlElement(writer, (object)Email, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "InvitationLink");
		DataConvert.WriteValueToXmlElement(writer, (object)InvitationLink, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsUserKnown");
		DataConvert.WriteValueToXmlElement(writer, (object)IsUserKnown, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Message");
		DataConvert.WriteValueToXmlElement(writer, (object)Message, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Status");
		DataConvert.WriteValueToXmlElement(writer, (object)Status, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "User");
		DataConvert.WriteValueToXmlElement(writer, (object)User, serializationContext);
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
		case "AllowedRoles":
			flag = true;
			reader.ReadName();
			m_allowedRoles = reader.ReadList<Role>();
			break;
		case "CurrentRole":
			flag = true;
			reader.ReadName();
			m_currentRole = reader.ReadEnum<Role>();
			break;
		case "DisplayName":
			flag = true;
			reader.ReadName();
			m_displayName = reader.ReadString();
			break;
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
		case "IsUserKnown":
			flag = true;
			reader.ReadName();
			m_isUserKnown = reader.ReadBoolean();
			break;
		case "Message":
			flag = true;
			reader.ReadName();
			m_message = reader.ReadString();
			break;
		case "Status":
			flag = true;
			reader.ReadName();
			m_status = reader.ReadBoolean();
			break;
		case "User":
			flag = true;
			reader.ReadName();
			m_user = reader.ReadString();
			break;
		}
		return flag;
	}
}
