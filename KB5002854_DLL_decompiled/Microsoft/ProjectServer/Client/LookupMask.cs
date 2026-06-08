using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.LookupMask", ValueObject = true, ServerTypeId = "{2aeb3d46-6e78-4035-b908-9e0a55f5c56d}")]
public class LookupMask : ClientValueObject
{
	private int m_length;

	private LookupTableMaskSequence m_maskType;

	private string m_separator;

	[Remote]
	public int Length
	{
		get
		{
			return m_length;
		}
		set
		{
			m_length = value;
		}
	}

	[Remote]
	public LookupTableMaskSequence MaskType
	{
		get
		{
			return m_maskType;
		}
		set
		{
			m_maskType = value;
		}
	}

	[Remote]
	public string Separator
	{
		get
		{
			return m_separator;
		}
		set
		{
			m_separator = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{2aeb3d46-6e78-4035-b908-9e0a55f5c56d}";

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
		writer.WriteAttributeString("Name", "Length");
		DataConvert.WriteValueToXmlElement(writer, (object)Length, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "MaskType");
		DataConvert.WriteValueToXmlElement(writer, (object)MaskType, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Separator");
		DataConvert.WriteValueToXmlElement(writer, (object)Separator, serializationContext);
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
		case "Length":
			flag = true;
			reader.ReadName();
			m_length = reader.ReadInt32();
			break;
		case "MaskType":
			flag = true;
			reader.ReadName();
			m_maskType = reader.ReadEnum<LookupTableMaskSequence>();
			break;
		case "Separator":
			flag = true;
			reader.ReadName();
			m_separator = reader.ReadString();
			break;
		}
		return flag;
	}
}
