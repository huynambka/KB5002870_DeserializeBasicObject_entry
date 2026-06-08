using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FileCollectionAddParameters", ValueObject = true, ServerTypeId = "{19eccee3-91d5-4335-9afc-cd7fe47e5493}")]
public sealed class FileCollectionAddParameters : ClientValueObject
{
	private bool m_ensureUniqueFileName;

	private bool m_overwrite;

	[Remote]
	public bool EnsureUniqueFileName
	{
		get
		{
			return m_ensureUniqueFileName;
		}
		set
		{
			m_ensureUniqueFileName = value;
		}
	}

	[Remote]
	public bool Overwrite
	{
		get
		{
			return m_overwrite;
		}
		set
		{
			m_overwrite = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{19eccee3-91d5-4335-9afc-cd7fe47e5493}";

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
		writer.WriteAttributeString("Name", "EnsureUniqueFileName");
		DataConvert.WriteValueToXmlElement(writer, (object)EnsureUniqueFileName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Overwrite");
		DataConvert.WriteValueToXmlElement(writer, (object)Overwrite, serializationContext);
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
		case "EnsureUniqueFileName":
			flag = true;
			reader.ReadName();
			m_ensureUniqueFileName = reader.ReadBoolean();
			break;
		case "Overwrite":
			flag = true;
			reader.ReadName();
			m_overwrite = reader.ReadBoolean();
			break;
		}
		return flag;
	}
}
