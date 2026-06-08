using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.VisualizationField", ValueObject = true, ServerTypeId = "{4f32c806-2dde-4142-9e2b-2e2e082fb9cf}")]
public class VisualizationField : ClientValueObject
{
	private string m_internalName;

	private string m_style;

	[Remote]
	public string InternalName
	{
		get
		{
			return m_internalName;
		}
		set
		{
			m_internalName = value;
		}
	}

	[Remote]
	public string Style
	{
		get
		{
			return m_style;
		}
		set
		{
			m_style = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{4f32c806-2dde-4142-9e2b-2e2e082fb9cf}";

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
		writer.WriteAttributeString("Name", "InternalName");
		DataConvert.WriteValueToXmlElement(writer, (object)InternalName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Style");
		DataConvert.WriteValueToXmlElement(writer, (object)Style, serializationContext);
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
		case "InternalName":
			flag = true;
			reader.ReadName();
			m_internalName = reader.ReadString();
			break;
		case "Style":
			flag = true;
			reader.ReadName();
			m_style = reader.ReadString();
			break;
		}
		return flag;
	}
}
