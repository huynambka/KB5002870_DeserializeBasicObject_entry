using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ListItemCreationInformationUsingPath", ValueObject = true, ServerTypeId = "{b3776c4e-509d-4bed-983f-cddc43118e30}")]
public class ListItemCreationInformationUsingPath : ClientValueObject
{
	private ResourcePath m_folderPath;

	private ResourcePath m_leafName;

	private FileSystemObjectType m_underlyingObjectType;

	[Remote]
	public ResourcePath FolderPath
	{
		get
		{
			return m_folderPath;
		}
		set
		{
			m_folderPath = value;
		}
	}

	[Remote]
	public ResourcePath LeafName
	{
		get
		{
			return m_leafName;
		}
		set
		{
			m_leafName = value;
		}
	}

	[Remote]
	public FileSystemObjectType UnderlyingObjectType
	{
		get
		{
			return m_underlyingObjectType;
		}
		set
		{
			m_underlyingObjectType = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{b3776c4e-509d-4bed-983f-cddc43118e30}";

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
		writer.WriteAttributeString("Name", "FolderPath");
		DataConvert.WriteValueToXmlElement(writer, (object)FolderPath, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "LeafName");
		DataConvert.WriteValueToXmlElement(writer, (object)LeafName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "UnderlyingObjectType");
		DataConvert.WriteValueToXmlElement(writer, (object)UnderlyingObjectType, serializationContext);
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
		case "FolderPath":
			flag = true;
			reader.ReadName();
			m_folderPath = reader.Read<ResourcePath>();
			break;
		case "LeafName":
			flag = true;
			reader.ReadName();
			m_leafName = reader.Read<ResourcePath>();
			break;
		case "UnderlyingObjectType":
			flag = true;
			reader.ReadName();
			m_underlyingObjectType = reader.ReadEnum<FileSystemObjectType>();
			break;
		}
		return flag;
	}
}
