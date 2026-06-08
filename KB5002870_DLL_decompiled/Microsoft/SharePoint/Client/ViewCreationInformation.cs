using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ViewCreationInformation", ValueObject = true, ServerTypeId = "{a3547807-7266-42f3-b055-afa6e840e458}")]
public class ViewCreationInformation : ClientValueObject
{
	private int m_baseViewId;

	private bool m_paged;

	private bool m_personalView;

	private string m_query;

	private uint m_rowLimit = 30u;

	private bool m_setAsDefaultView;

	private string m_title;

	private string[] m_viewFields;

	private ViewType m_viewTypeKind;

	[Remote]
	public int baseViewId
	{
		get
		{
			return m_baseViewId;
		}
		set
		{
			m_baseViewId = value;
		}
	}

	[Remote]
	public bool Paged
	{
		get
		{
			return m_paged;
		}
		set
		{
			m_paged = value;
		}
	}

	[Remote]
	public bool PersonalView
	{
		get
		{
			return m_personalView;
		}
		set
		{
			m_personalView = value;
		}
	}

	[Remote]
	public string Query
	{
		get
		{
			return m_query;
		}
		set
		{
			m_query = value;
		}
	}

	[Remote]
	public uint RowLimit
	{
		get
		{
			return m_rowLimit;
		}
		set
		{
			m_rowLimit = value;
		}
	}

	[Remote]
	public bool SetAsDefaultView
	{
		get
		{
			return m_setAsDefaultView;
		}
		set
		{
			m_setAsDefaultView = value;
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

	[Remote]
	public string[] ViewFields
	{
		get
		{
			return m_viewFields;
		}
		set
		{
			m_viewFields = value;
		}
	}

	[Remote]
	public ViewType ViewTypeKind
	{
		get
		{
			return m_viewTypeKind;
		}
		set
		{
			m_viewTypeKind = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{a3547807-7266-42f3-b055-afa6e840e458}";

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
		writer.WriteAttributeString("Name", "baseViewId");
		DataConvert.WriteValueToXmlElement(writer, (object)baseViewId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Paged");
		DataConvert.WriteValueToXmlElement(writer, (object)Paged, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "PersonalView");
		DataConvert.WriteValueToXmlElement(writer, (object)PersonalView, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Query");
		DataConvert.WriteValueToXmlElement(writer, (object)Query, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RowLimit");
		DataConvert.WriteValueToXmlElement(writer, (object)RowLimit, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "SetAsDefaultView");
		DataConvert.WriteValueToXmlElement(writer, (object)SetAsDefaultView, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Title");
		DataConvert.WriteValueToXmlElement(writer, (object)Title, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ViewFields");
		DataConvert.WriteValueToXmlElement(writer, (object)ViewFields, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ViewTypeKind");
		DataConvert.WriteValueToXmlElement(writer, (object)ViewTypeKind, serializationContext);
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
		case "baseViewId":
			flag = true;
			reader.ReadName();
			m_baseViewId = reader.ReadInt32();
			break;
		case "Paged":
			flag = true;
			reader.ReadName();
			m_paged = reader.ReadBoolean();
			break;
		case "PersonalView":
			flag = true;
			reader.ReadName();
			m_personalView = reader.ReadBoolean();
			break;
		case "Query":
			flag = true;
			reader.ReadName();
			m_query = reader.ReadString();
			break;
		case "RowLimit":
			flag = true;
			reader.ReadName();
			m_rowLimit = reader.ReadUInt32();
			break;
		case "SetAsDefaultView":
			flag = true;
			reader.ReadName();
			m_setAsDefaultView = reader.ReadBoolean();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			m_title = reader.ReadString();
			break;
		case "ViewFields":
			flag = true;
			reader.ReadName();
			m_viewFields = reader.ReadStringArray();
			break;
		case "ViewTypeKind":
			flag = true;
			reader.ReadName();
			m_viewTypeKind = reader.ReadEnum<ViewType>();
			break;
		}
		return flag;
	}
}
