using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.HubSiteCreationInformation", ValueObject = true, ServerTypeId = "{3e543825-fbf3-483a-be67-55a70dd9b992}")]
public class HubSiteCreationInformation : ClientValueObject
{
	private string m_description;

	private string m_logoUrl;

	private Guid m_siteDesignId;

	private Guid m_siteId;

	private string m_siteUrl;

	private string m_targets;

	private Guid m_tenantInstanceId;

	private string m_title;

	[Remote]
	public string Description
	{
		get
		{
			return m_description;
		}
		set
		{
			m_description = value;
		}
	}

	[Remote]
	public string LogoUrl
	{
		get
		{
			return m_logoUrl;
		}
		set
		{
			m_logoUrl = value;
		}
	}

	[Remote]
	public Guid SiteDesignId
	{
		get
		{
			return m_siteDesignId;
		}
		set
		{
			m_siteDesignId = value;
		}
	}

	[Remote]
	public Guid SiteId
	{
		get
		{
			return m_siteId;
		}
		set
		{
			m_siteId = value;
		}
	}

	[Remote]
	public string SiteUrl
	{
		get
		{
			return m_siteUrl;
		}
		set
		{
			m_siteUrl = value;
		}
	}

	[Remote]
	public string Targets
	{
		get
		{
			return m_targets;
		}
		set
		{
			m_targets = value;
		}
	}

	[Remote]
	public Guid TenantInstanceId
	{
		get
		{
			return m_tenantInstanceId;
		}
		set
		{
			m_tenantInstanceId = value;
		}
	}

	[Remote]
	public string Title
	{
		get
		{
			return m_title;
		}
		set
		{
			m_title = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{3e543825-fbf3-483a-be67-55a70dd9b992}";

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
		writer.WriteAttributeString("Name", "Description");
		DataConvert.WriteValueToXmlElement(writer, (object)Description, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "LogoUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)LogoUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "SiteDesignId");
		DataConvert.WriteValueToXmlElement(writer, (object)SiteDesignId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "SiteId");
		DataConvert.WriteValueToXmlElement(writer, (object)SiteId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "SiteUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)SiteUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Targets");
		DataConvert.WriteValueToXmlElement(writer, (object)Targets, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "TenantInstanceId");
		DataConvert.WriteValueToXmlElement(writer, (object)TenantInstanceId, serializationContext);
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
		case "Description":
			flag = true;
			reader.ReadName();
			m_description = reader.ReadString();
			break;
		case "LogoUrl":
			flag = true;
			reader.ReadName();
			m_logoUrl = reader.ReadString();
			break;
		case "SiteDesignId":
			flag = true;
			reader.ReadName();
			m_siteDesignId = reader.ReadGuid();
			break;
		case "SiteId":
			flag = true;
			reader.ReadName();
			m_siteId = reader.ReadGuid();
			break;
		case "SiteUrl":
			flag = true;
			reader.ReadName();
			m_siteUrl = reader.ReadString();
			break;
		case "Targets":
			flag = true;
			reader.ReadName();
			m_targets = reader.ReadString();
			break;
		case "TenantInstanceId":
			flag = true;
			reader.ReadName();
			m_tenantInstanceId = reader.ReadGuid();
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
