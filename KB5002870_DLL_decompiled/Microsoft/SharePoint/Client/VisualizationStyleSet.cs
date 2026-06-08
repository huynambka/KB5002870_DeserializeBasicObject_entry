using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.VisualizationStyleSet", ValueObject = true, ServerTypeId = "{ab366d26-be89-4814-b6e6-d9e45aff97bf}")]
public class VisualizationStyleSet : ClientValueObject
{
	private string m_aspectRatio;

	private string m_backgroundColor;

	private IList<VisualizationField> m_fields;

	private string m_minHeight;

	[Remote]
	public string AspectRatio
	{
		get
		{
			return m_aspectRatio;
		}
		set
		{
			m_aspectRatio = value;
		}
	}

	[Remote]
	public string BackgroundColor
	{
		get
		{
			return m_backgroundColor;
		}
		set
		{
			m_backgroundColor = value;
		}
	}

	[Remote]
	public IList<VisualizationField> Fields
	{
		get
		{
			return m_fields;
		}
		set
		{
			m_fields = value;
		}
	}

	[Remote]
	public string MinHeight
	{
		get
		{
			return m_minHeight;
		}
		set
		{
			m_minHeight = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{ab366d26-be89-4814-b6e6-d9e45aff97bf}";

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
		writer.WriteAttributeString("Name", "AspectRatio");
		DataConvert.WriteValueToXmlElement(writer, (object)AspectRatio, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "BackgroundColor");
		DataConvert.WriteValueToXmlElement(writer, (object)BackgroundColor, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Fields");
		DataConvert.WriteValueToXmlElement(writer, (object)Fields, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "MinHeight");
		DataConvert.WriteValueToXmlElement(writer, (object)MinHeight, serializationContext);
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
		case "AspectRatio":
			flag = true;
			reader.ReadName();
			m_aspectRatio = reader.ReadString();
			break;
		case "BackgroundColor":
			flag = true;
			reader.ReadName();
			m_backgroundColor = reader.ReadString();
			break;
		case "Fields":
			flag = true;
			reader.ReadName();
			m_fields = reader.ReadList<VisualizationField>();
			break;
		case "MinHeight":
			flag = true;
			reader.ReadName();
			m_minHeight = reader.ReadString();
			break;
		}
		return flag;
	}
}
