using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client.Sharing;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.SharingLinkData", ValueObject = true, ServerTypeId = "{28a0779d-8bc1-4f12-8d19-23fd631bea10}")]
public class SharingLinkData : ClientValueObject
{
	private string m_expiration;

	private bool m_hasExternalGuestInvitees;

	private bool m_isAnonymous;

	private bool m_isFormsLink;

	private bool m_isOriginatedFromSharingFlow;

	private bool m_isReviewLink;

	private bool m_isSharingLink;

	private bool m_isWritable;

	private SharingLinkKind m_linkKind;

	private SharedObjectType m_objectType;

	private Guid m_objectUniqueId;

	private bool m_requiresPassword;

	private bool m_restrictedShareMembership;

	private Guid m_shareId;

	[Remote]
	public string Expiration
	{
		get
		{
			return m_expiration;
		}
		set
		{
			m_expiration = value;
		}
	}

	[Remote]
	public bool HasExternalGuestInvitees
	{
		get
		{
			return m_hasExternalGuestInvitees;
		}
		set
		{
			m_hasExternalGuestInvitees = value;
		}
	}

	[Remote]
	public bool IsAnonymous
	{
		get
		{
			return m_isAnonymous;
		}
		set
		{
			m_isAnonymous = value;
		}
	}

	[Remote]
	public bool IsFormsLink
	{
		get
		{
			return m_isFormsLink;
		}
		set
		{
			m_isFormsLink = value;
		}
	}

	[Remote]
	public bool IsOriginatedFromSharingFlow
	{
		get
		{
			return m_isOriginatedFromSharingFlow;
		}
		set
		{
			m_isOriginatedFromSharingFlow = value;
		}
	}

	[Remote]
	public bool IsReviewLink
	{
		get
		{
			return m_isReviewLink;
		}
		set
		{
			m_isReviewLink = value;
		}
	}

	[Remote]
	public bool IsSharingLink
	{
		get
		{
			return m_isSharingLink;
		}
		set
		{
			m_isSharingLink = value;
		}
	}

	[Remote]
	public bool IsWritable
	{
		get
		{
			return m_isWritable;
		}
		set
		{
			m_isWritable = value;
		}
	}

	[Remote]
	public SharingLinkKind LinkKind
	{
		get
		{
			return m_linkKind;
		}
		set
		{
			m_linkKind = value;
		}
	}

	[Remote]
	public SharedObjectType ObjectType
	{
		get
		{
			return m_objectType;
		}
		set
		{
			m_objectType = value;
		}
	}

	[Remote]
	public Guid ObjectUniqueId
	{
		get
		{
			return m_objectUniqueId;
		}
		set
		{
			m_objectUniqueId = value;
		}
	}

	[Remote]
	public bool RequiresPassword
	{
		get
		{
			return m_requiresPassword;
		}
		set
		{
			m_requiresPassword = value;
		}
	}

	[Remote]
	public bool RestrictedShareMembership
	{
		get
		{
			return m_restrictedShareMembership;
		}
		set
		{
			m_restrictedShareMembership = value;
		}
	}

	[Remote]
	public Guid ShareId
	{
		get
		{
			return m_shareId;
		}
		set
		{
			m_shareId = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{28a0779d-8bc1-4f12-8d19-23fd631bea10}";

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
		writer.WriteAttributeString("Name", "Expiration");
		DataConvert.WriteValueToXmlElement(writer, (object)Expiration, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "HasExternalGuestInvitees");
		DataConvert.WriteValueToXmlElement(writer, (object)HasExternalGuestInvitees, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsAnonymous");
		DataConvert.WriteValueToXmlElement(writer, (object)IsAnonymous, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsFormsLink");
		DataConvert.WriteValueToXmlElement(writer, (object)IsFormsLink, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsOriginatedFromSharingFlow");
		DataConvert.WriteValueToXmlElement(writer, (object)IsOriginatedFromSharingFlow, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsReviewLink");
		DataConvert.WriteValueToXmlElement(writer, (object)IsReviewLink, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsSharingLink");
		DataConvert.WriteValueToXmlElement(writer, (object)IsSharingLink, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsWritable");
		DataConvert.WriteValueToXmlElement(writer, (object)IsWritable, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "LinkKind");
		DataConvert.WriteValueToXmlElement(writer, (object)LinkKind, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ObjectType");
		DataConvert.WriteValueToXmlElement(writer, (object)ObjectType, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ObjectUniqueId");
		DataConvert.WriteValueToXmlElement(writer, (object)ObjectUniqueId, serializationContext);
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
		case "IsAnonymous":
			flag = true;
			reader.ReadName();
			m_isAnonymous = reader.ReadBoolean();
			break;
		case "IsFormsLink":
			flag = true;
			reader.ReadName();
			m_isFormsLink = reader.ReadBoolean();
			break;
		case "IsOriginatedFromSharingFlow":
			flag = true;
			reader.ReadName();
			m_isOriginatedFromSharingFlow = reader.ReadBoolean();
			break;
		case "IsReviewLink":
			flag = true;
			reader.ReadName();
			m_isReviewLink = reader.ReadBoolean();
			break;
		case "IsSharingLink":
			flag = true;
			reader.ReadName();
			m_isSharingLink = reader.ReadBoolean();
			break;
		case "IsWritable":
			flag = true;
			reader.ReadName();
			m_isWritable = reader.ReadBoolean();
			break;
		case "LinkKind":
			flag = true;
			reader.ReadName();
			m_linkKind = reader.ReadEnum<SharingLinkKind>();
			break;
		case "ObjectType":
			flag = true;
			reader.ReadName();
			m_objectType = reader.ReadEnum<SharedObjectType>();
			break;
		case "ObjectUniqueId":
			flag = true;
			reader.ReadName();
			m_objectUniqueId = reader.ReadGuid();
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
		}
		return flag;
	}
}
