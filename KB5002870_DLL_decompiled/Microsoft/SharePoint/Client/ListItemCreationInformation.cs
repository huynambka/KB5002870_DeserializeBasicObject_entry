using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ListItemCreationInformation", ValueObject = true, ServerTypeId = "{54cdbee5-0897-44ac-829f-411557fa11be}")]
public class ListItemCreationInformation : ClientValueObject
{
	private string m_folderUrl;

	private string m_leafName;

	private FileSystemObjectType m_underlyingObjectType;

	[Remote]
	public string FolderUrl
	{
		get
		{
			return m_folderUrl;
		}
		set
		{
			m_folderUrl = value;
		}
	}

	[Remote]
	public string LeafName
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
	public override string TypeId => "{54cdbee5-0897-44ac-829f-411557fa11be}";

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
		writer.WriteAttributeString("Name", "FolderUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)FolderUrl, serializationContext);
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
		case "FolderUrl":
			flag = true;
			reader.ReadName();
			m_folderUrl = reader.ReadString();
			break;
		case "LeafName":
			flag = true;
			reader.ReadName();
			m_leafName = reader.ReadString();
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
