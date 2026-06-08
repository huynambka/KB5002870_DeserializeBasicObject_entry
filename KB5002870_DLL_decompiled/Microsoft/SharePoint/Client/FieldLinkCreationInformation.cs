using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldLinkCreationInformation", ValueObject = true, ServerTypeId = "{63fb2c92-8f65-4bbb-a658-b6cd294403f4}")]
public class FieldLinkCreationInformation : ClientValueObject
{
	private Field m_field;

	[Remote]
	public Field Field
	{
		get
		{
			return m_field;
		}
		set
		{
			m_field = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{63fb2c92-8f65-4bbb-a658-b6cd294403f4}";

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
		writer.WriteAttributeString("Name", "Field");
		DataConvert.WriteValueToXmlElement(writer, (object)Field, serializationContext);
		writer.WriteEndElement();
		((ClientValueObject)this).WriteToXml(writer, serializationContext);
	}
}
