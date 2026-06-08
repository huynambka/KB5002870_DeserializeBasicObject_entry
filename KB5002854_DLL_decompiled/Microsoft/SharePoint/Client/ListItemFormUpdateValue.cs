using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ListItemFormUpdateValue", ValueObject = true, ServerTypeId = "{03745a5a-2400-440e-92d6-dad4afee30a6}")]
public class ListItemFormUpdateValue : ClientValueObject
{
	private string m_errorMessage;

	private string m_fieldName;

	private string m_fieldValue;

	private bool m_hasException;

	private int m_itemId;

	[Remote]
	public string ErrorMessage
	{
		get
		{
			return m_errorMessage;
		}
		set
		{
			m_errorMessage = value;
		}
	}

	[Remote]
	public string FieldName
	{
		get
		{
			return m_fieldName;
		}
		set
		{
			m_fieldName = value;
		}
	}

	[Remote]
	public string FieldValue
	{
		get
		{
			return m_fieldValue;
		}
		set
		{
			m_fieldValue = value;
		}
	}

	[Remote]
	public bool HasException
	{
		get
		{
			return m_hasException;
		}
		set
		{
			m_hasException = value;
		}
	}

	[Remote]
	public int ItemId
	{
		get
		{
			return m_itemId;
		}
		set
		{
			m_itemId = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{03745a5a-2400-440e-92d6-dad4afee30a6}";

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
		writer.WriteAttributeString("Name", "ErrorMessage");
		DataConvert.WriteValueToXmlElement(writer, (object)ErrorMessage, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "FieldName");
		DataConvert.WriteValueToXmlElement(writer, (object)FieldName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "FieldValue");
		DataConvert.WriteValueToXmlElement(writer, (object)FieldValue, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "HasException");
		DataConvert.WriteValueToXmlElement(writer, (object)HasException, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ItemId");
		DataConvert.WriteValueToXmlElement(writer, (object)ItemId, serializationContext);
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
		case "ErrorMessage":
			flag = true;
			reader.ReadName();
			m_errorMessage = reader.ReadString();
			break;
		case "FieldName":
			flag = true;
			reader.ReadName();
			m_fieldName = reader.ReadString();
			break;
		case "FieldValue":
			flag = true;
			reader.ReadName();
			m_fieldValue = reader.ReadString();
			break;
		case "HasException":
			flag = true;
			reader.ReadName();
			m_hasException = reader.ReadBoolean();
			break;
		case "ItemId":
			flag = true;
			reader.ReadName();
			m_itemId = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
