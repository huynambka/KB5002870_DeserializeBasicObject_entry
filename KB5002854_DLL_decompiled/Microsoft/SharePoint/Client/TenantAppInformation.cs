using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.TenantAppInformation", ValueObject = true, ServerTypeId = "{52e6bc7d-825f-45b5-9f39-7a11723319df}")]
public sealed class TenantAppInformation : ClientValueObject
{
	private string m_appPrincipalId;

	private string m_appWebFullUrl;

	private DateTime m_creationTime;

	private string m_iconAbsoluteUrl;

	private string m_iconFallbackAbsoluteUrl;

	private Guid m_id;

	private string m_launchUrl;

	private byte[] m_packageFingerprint;

	private Guid m_productId;

	private string m_remoteAppUrl;

	private AppInstanceStatus m_status;

	private string m_title;

	[Remote]
	public string AppPrincipalId => m_appPrincipalId;

	[Remote]
	public string AppWebFullUrl => m_appWebFullUrl;

	[Remote]
	public DateTime CreationTime => m_creationTime;

	[Remote]
	public string IconAbsoluteUrl => m_iconAbsoluteUrl;

	[Remote]
	public string IconFallbackAbsoluteUrl => m_iconFallbackAbsoluteUrl;

	[Remote]
	public Guid Id => m_id;

	[Remote]
	public string LaunchUrl => m_launchUrl;

	[Remote]
	public byte[] PackageFingerprint => m_packageFingerprint;

	[Remote]
	public Guid ProductId => m_productId;

	[Remote]
	public string RemoteAppUrl => m_remoteAppUrl;

	[Remote]
	public AppInstanceStatus Status => m_status;

	[Remote]
	public string Title => m_title;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{52e6bc7d-825f-45b5-9f39-7a11723319df}";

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
		writer.WriteAttributeString("Name", "AppPrincipalId");
		DataConvert.WriteValueToXmlElement(writer, (object)AppPrincipalId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "AppWebFullUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)AppWebFullUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "CreationTime");
		DataConvert.WriteValueToXmlElement(writer, (object)CreationTime, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IconAbsoluteUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)IconAbsoluteUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IconFallbackAbsoluteUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)IconFallbackAbsoluteUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Id");
		DataConvert.WriteValueToXmlElement(writer, (object)Id, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "LaunchUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)LaunchUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "PackageFingerprint");
		DataConvert.WriteValueToXmlElement(writer, (object)PackageFingerprint, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ProductId");
		DataConvert.WriteValueToXmlElement(writer, (object)ProductId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RemoteAppUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)RemoteAppUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Status");
		DataConvert.WriteValueToXmlElement(writer, (object)Status, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Title");
		DataConvert.WriteValueToXmlElement(writer, (object)Title, serializationContext);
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
		case "AppPrincipalId":
			flag = true;
			reader.ReadName();
			m_appPrincipalId = reader.ReadString();
			break;
		case "AppWebFullUrl":
			flag = true;
			reader.ReadName();
			m_appWebFullUrl = reader.ReadString();
			break;
		case "CreationTime":
			flag = true;
			reader.ReadName();
			m_creationTime = reader.ReadDateTime();
			break;
		case "IconAbsoluteUrl":
			flag = true;
			reader.ReadName();
			m_iconAbsoluteUrl = reader.ReadString();
			break;
		case "IconFallbackAbsoluteUrl":
			flag = true;
			reader.ReadName();
			m_iconFallbackAbsoluteUrl = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			m_id = reader.ReadGuid();
			break;
		case "LaunchUrl":
			flag = true;
			reader.ReadName();
			m_launchUrl = reader.ReadString();
			break;
		case "PackageFingerprint":
			flag = true;
			reader.ReadName();
			m_packageFingerprint = reader.ReadByteArray();
			break;
		case "ProductId":
			flag = true;
			reader.ReadName();
			m_productId = reader.ReadGuid();
			break;
		case "RemoteAppUrl":
			flag = true;
			reader.ReadName();
			m_remoteAppUrl = reader.ReadString();
			break;
		case "Status":
			flag = true;
			reader.ReadName();
			m_status = reader.ReadEnum<AppInstanceStatus>();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			m_title = reader.ReadString();
			break;
		}
		return flag;
	}
}
