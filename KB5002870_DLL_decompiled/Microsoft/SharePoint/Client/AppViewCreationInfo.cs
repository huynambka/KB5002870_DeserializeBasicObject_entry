using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.AppViewCreationInfo", ValueObject = true, ServerTypeId = "{52a8011d-98c5-466f-9cde-2e5ef9cc811b}")]
public class AppViewCreationInfo : ClientValueObject
{
	private Guid m_appId;

	private bool m_isPrivate;

	private string m_title;

	[Remote]
	public Guid AppId
	{
		get
		{
			return m_appId;
		}
		set
		{
			m_appId = value;
		}
	}

	[Remote]
	public bool IsPrivate
	{
		get
		{
			return m_isPrivate;
		}
		set
		{
			m_isPrivate = value;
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
	public override string TypeId => "{52a8011d-98c5-466f-9cde-2e5ef9cc811b}";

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
		writer.WriteAttributeString("Name", "AppId");
		DataConvert.WriteValueToXmlElement(writer, (object)AppId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsPrivate");
		DataConvert.WriteValueToXmlElement(writer, (object)IsPrivate, serializationContext);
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
		case "AppId":
			flag = true;
			reader.ReadName();
			m_appId = reader.ReadGuid();
			break;
		case "IsPrivate":
			flag = true;
			reader.ReadName();
			m_isPrivate = reader.ReadBoolean();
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
