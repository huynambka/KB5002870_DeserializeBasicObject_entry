using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.ProjectDetailPageCreationInformation", ValueObject = true, ServerTypeId = "{6abc7861-5ad4-4354-94fb-3dda8cd47ae4}")]
public class ProjectDetailPageCreationInformation : ClientValueObject
{
	private Guid m_id;

	private bool m_isCreate;

	private int m_position;

	[Remote]
	public Guid Id
	{
		get
		{
			return m_id;
		}
		set
		{
			m_id = value;
		}
	}

	[Remote]
	public bool IsCreate
	{
		get
		{
			return m_isCreate;
		}
		set
		{
			m_isCreate = value;
		}
	}

	[Remote]
	public int Position
	{
		get
		{
			return m_position;
		}
		set
		{
			m_position = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{6abc7861-5ad4-4354-94fb-3dda8cd47ae4}";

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
		writer.WriteAttributeString("Name", "Id");
		DataConvert.WriteValueToXmlElement(writer, (object)Id, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsCreate");
		DataConvert.WriteValueToXmlElement(writer, (object)IsCreate, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Position");
		DataConvert.WriteValueToXmlElement(writer, (object)Position, serializationContext);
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
		case "Id":
			flag = true;
			reader.ReadName();
			m_id = reader.ReadGuid();
			break;
		case "IsCreate":
			flag = true;
			reader.ReadName();
			m_isCreate = reader.ReadBoolean();
			break;
		case "Position":
			flag = true;
			reader.ReadName();
			m_position = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
