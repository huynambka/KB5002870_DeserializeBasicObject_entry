using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.CustomActionElement", ValueObject = true, ServerTypeId = "{7295eb25-e721-42b6-aac9-cbb6c39afc54}")]
public class CustomActionElement : ClientValueObject
{
	private Guid m_clientSideComponentId;

	private string m_clientSideComponentProperties;

	private string m_commandUIExtension;

	private string m_enabledScript;

	private string m_imageUrl;

	private string m_location;

	private string m_registrationId;

	private UserCustomActionRegistrationType m_registrationType;

	private bool m_requireSiteAdministrator;

	private BasePermissions m_rights;

	private string m_title;

	private string m_urlAction;

	[Remote]
	public Guid ClientSideComponentId => m_clientSideComponentId;

	[Remote]
	public string ClientSideComponentProperties => m_clientSideComponentProperties;

	[Remote]
	public string CommandUIExtension => m_commandUIExtension;

	[Remote]
	public string EnabledScript => m_enabledScript;

	[Remote]
	public string ImageUrl => m_imageUrl;

	[Remote]
	public string Location => m_location;

	[Remote]
	public string RegistrationId => m_registrationId;

	[Remote]
	public UserCustomActionRegistrationType RegistrationType => m_registrationType;

	[Remote]
	public bool RequireSiteAdministrator => m_requireSiteAdministrator;

	[Remote]
	public BasePermissions Rights => m_rights;

	[Remote]
	public string Title => m_title;

	[Remote]
	public string UrlAction => m_urlAction;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{7295eb25-e721-42b6-aac9-cbb6c39afc54}";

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
		writer.WriteAttributeString("Name", "ClientSideComponentId");
		DataConvert.WriteValueToXmlElement(writer, (object)ClientSideComponentId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ClientSideComponentProperties");
		DataConvert.WriteValueToXmlElement(writer, (object)ClientSideComponentProperties, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "CommandUIExtension");
		DataConvert.WriteValueToXmlElement(writer, (object)CommandUIExtension, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "EnabledScript");
		DataConvert.WriteValueToXmlElement(writer, (object)EnabledScript, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ImageUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)ImageUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Location");
		DataConvert.WriteValueToXmlElement(writer, (object)Location, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RegistrationId");
		DataConvert.WriteValueToXmlElement(writer, (object)RegistrationId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RegistrationType");
		DataConvert.WriteValueToXmlElement(writer, (object)RegistrationType, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RequireSiteAdministrator");
		DataConvert.WriteValueToXmlElement(writer, (object)RequireSiteAdministrator, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Rights");
		DataConvert.WriteValueToXmlElement(writer, (object)Rights, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Title");
		DataConvert.WriteValueToXmlElement(writer, (object)Title, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "UrlAction");
		DataConvert.WriteValueToXmlElement(writer, (object)UrlAction, serializationContext);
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
		case "ClientSideComponentId":
			flag = true;
			reader.ReadName();
			m_clientSideComponentId = reader.ReadGuid();
			break;
		case "ClientSideComponentProperties":
			flag = true;
			reader.ReadName();
			m_clientSideComponentProperties = reader.ReadString();
			break;
		case "CommandUIExtension":
			flag = true;
			reader.ReadName();
			m_commandUIExtension = reader.ReadString();
			break;
		case "EnabledScript":
			flag = true;
			reader.ReadName();
			m_enabledScript = reader.ReadString();
			break;
		case "ImageUrl":
			flag = true;
			reader.ReadName();
			m_imageUrl = reader.ReadString();
			break;
		case "Location":
			flag = true;
			reader.ReadName();
			m_location = reader.ReadString();
			break;
		case "RegistrationId":
			flag = true;
			reader.ReadName();
			m_registrationId = reader.ReadString();
			break;
		case "RegistrationType":
			flag = true;
			reader.ReadName();
			m_registrationType = reader.ReadEnum<UserCustomActionRegistrationType>();
			break;
		case "RequireSiteAdministrator":
			flag = true;
			reader.ReadName();
			m_requireSiteAdministrator = reader.ReadBoolean();
			break;
		case "Rights":
			flag = true;
			reader.ReadName();
			m_rights = reader.Read<BasePermissions>();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			m_title = reader.ReadString();
			break;
		case "UrlAction":
			flag = true;
			reader.ReadName();
			m_urlAction = reader.ReadString();
			break;
		}
		return flag;
	}
}
