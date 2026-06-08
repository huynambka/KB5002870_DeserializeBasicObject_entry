using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.SharingLinkInfo", ValueObject = true, ServerTypeId = "{43647532-53c0-489a-a800-b51f5a3804a2}")]
public class SharingLinkInfo : ClientValueObject
{
	private bool m_allowsAnonymousAccess;

	private string m_created;

	private string m_expiration;

	private bool m_hasExternalGuestInvitees;

	private bool m_isActive;

	private bool m_isEditLink;

	private bool m_isFormsLink;

	private bool m_isReviewLink;

	private bool m_isUnhealthy;

	private string m_lastModified;

	private SharingLinkKind m_linkKind;

	private bool m_requiresPassword;

	private bool m_restrictedShareMembership;

	private Guid m_shareId;

	private string m_url;

	[Remote]
	public bool AllowsAnonymousAccess => m_allowsAnonymousAccess;

	[Remote]
	public string Created => m_created;

	[Remote]
	public string Expiration => m_expiration;

	[Remote]
	public bool HasExternalGuestInvitees => m_hasExternalGuestInvitees;

	[Remote]
	public bool IsActive => m_isActive;

	[Remote]
	public bool IsEditLink => m_isEditLink;

	[Remote]
	public bool IsFormsLink => m_isFormsLink;

	[Remote]
	public bool IsReviewLink => m_isReviewLink;

	[Remote]
	public bool IsUnhealthy => m_isUnhealthy;

	[Remote]
	public string LastModified => m_lastModified;

	[Remote]
	public SharingLinkKind LinkKind => m_linkKind;

	[Remote]
	public bool RequiresPassword => m_requiresPassword;

	[Remote]
	public bool RestrictedShareMembership => m_restrictedShareMembership;

	[Remote]
	public Guid ShareId => m_shareId;

	[Remote]
	public string Url => m_url;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{43647532-53c0-489a-a800-b51f5a3804a2}";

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
		writer.WriteAttributeString("Name", "AllowsAnonymousAccess");
		DataConvert.WriteValueToXmlElement(writer, (object)AllowsAnonymousAccess, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Created");
		DataConvert.WriteValueToXmlElement(writer, (object)Created, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Expiration");
		DataConvert.WriteValueToXmlElement(writer, (object)Expiration, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "HasExternalGuestInvitees");
		DataConvert.WriteValueToXmlElement(writer, (object)HasExternalGuestInvitees, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsActive");
		DataConvert.WriteValueToXmlElement(writer, (object)IsActive, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsEditLink");
		DataConvert.WriteValueToXmlElement(writer, (object)IsEditLink, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsFormsLink");
		DataConvert.WriteValueToXmlElement(writer, (object)IsFormsLink, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsReviewLink");
		DataConvert.WriteValueToXmlElement(writer, (object)IsReviewLink, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsUnhealthy");
		DataConvert.WriteValueToXmlElement(writer, (object)IsUnhealthy, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "LastModified");
		DataConvert.WriteValueToXmlElement(writer, (object)LastModified, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "LinkKind");
		DataConvert.WriteValueToXmlElement(writer, (object)LinkKind, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RequiresPassword");
		DataConvert.WriteValueToXmlElement(writer, (object)RequiresPassword, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RestrictedShareMembership");
		DataConvert.WriteValueToXmlElement(writer, (object)RestrictedShareMembership, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ShareId");
		DataConvert.WriteValueToXmlElement(writer, (object)ShareId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Url");
		DataConvert.WriteValueToXmlElement(writer, (object)Url, serializationContext);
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
		case "AllowsAnonymousAccess":
			flag = true;
			reader.ReadName();
			m_allowsAnonymousAccess = reader.ReadBoolean();
			break;
		case "Created":
			flag = true;
			reader.ReadName();
			m_created = reader.ReadString();
			break;
		case "Expiration":
			flag = true;
			reader.ReadName();
			m_expiration = reader.ReadString();
			break;
		case "HasExternalGuestInvitees":
			flag = true;
			reader.ReadName();
			m_hasExternalGuestInvitees = reader.ReadBoolean();
			break;
		case "IsActive":
			flag = true;
			reader.ReadName();
			m_isActive = reader.ReadBoolean();
			break;
		case "IsEditLink":
			flag = true;
			reader.ReadName();
			m_isEditLink = reader.ReadBoolean();
			break;
		case "IsFormsLink":
			flag = true;
			reader.ReadName();
			m_isFormsLink = reader.ReadBoolean();
			break;
		case "IsReviewLink":
			flag = true;
			reader.ReadName();
			m_isReviewLink = reader.ReadBoolean();
			break;
		case "IsUnhealthy":
			flag = true;
			reader.ReadName();
			m_isUnhealthy = reader.ReadBoolean();
			break;
		case "LastModified":
			flag = true;
			reader.ReadName();
			m_lastModified = reader.ReadString();
			break;
		case "LinkKind":
			flag = true;
			reader.ReadName();
			m_linkKind = reader.ReadEnum<SharingLinkKind>();
			break;
		case "RequiresPassword":
			flag = true;
			reader.ReadName();
			m_requiresPassword = reader.ReadBoolean();
			break;
		case "RestrictedShareMembership":
			flag = true;
			reader.ReadName();
			m_restrictedShareMembership = reader.ReadBoolean();
			break;
		case "ShareId":
			flag = true;
			reader.ReadName();
			m_shareId = reader.ReadGuid();
			break;
		case "Url":
			flag = true;
			reader.ReadName();
			m_url = reader.ReadString();
			break;
		}
		return flag;
	}
}
