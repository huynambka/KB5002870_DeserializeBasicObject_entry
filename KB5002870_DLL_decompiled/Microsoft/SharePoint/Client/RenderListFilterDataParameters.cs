using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RenderListFilterDataParameters", ValueObject = true, ServerTypeId = "{5932e072-c4e0-4809-b1c9-88077c4df471}")]
public class RenderListFilterDataParameters : ClientValueObject
{
	private bool m_excludeFieldFilteringHtml;

	private string m_fieldInternalName;

	private string m_overrideScope;

	private string m_processQStringToCAML;

	private string m_viewId;

	[Remote]
	public bool ExcludeFieldFilteringHtml
	{
		get
		{
			return m_excludeFieldFilteringHtml;
		}
		set
		{
			m_excludeFieldFilteringHtml = value;
		}
	}

	[Remote]
	public string FieldInternalName
	{
		get
		{
			return m_fieldInternalName;
		}
		set
		{
			m_fieldInternalName = value;
		}
	}

	[Remote]
	public string OverrideScope
	{
		get
		{
			return m_overrideScope;
		}
		set
		{
			m_overrideScope = value;
		}
	}

	[Remote]
	public string ProcessQStringToCAML
	{
		get
		{
			return m_processQStringToCAML;
		}
		set
		{
			m_processQStringToCAML = value;
		}
	}

	[Remote]
	public string ViewId
	{
		get
		{
			return m_viewId;
		}
		set
		{
			m_viewId = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{5932e072-c4e0-4809-b1c9-88077c4df471}";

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
		writer.WriteAttributeString("Name", "ExcludeFieldFilteringHtml");
		DataConvert.WriteValueToXmlElement(writer, (object)ExcludeFieldFilteringHtml, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "FieldInternalName");
		DataConvert.WriteValueToXmlElement(writer, (object)FieldInternalName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "OverrideScope");
		DataConvert.WriteValueToXmlElement(writer, (object)OverrideScope, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ProcessQStringToCAML");
		DataConvert.WriteValueToXmlElement(writer, (object)ProcessQStringToCAML, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ViewId");
		DataConvert.WriteValueToXmlElement(writer, (object)ViewId, serializationContext);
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
		case "ExcludeFieldFilteringHtml":
			flag = true;
			reader.ReadName();
			m_excludeFieldFilteringHtml = reader.ReadBoolean();
			break;
		case "FieldInternalName":
			flag = true;
			reader.ReadName();
			m_fieldInternalName = reader.ReadString();
			break;
		case "OverrideScope":
			flag = true;
			reader.ReadName();
			m_overrideScope = reader.ReadString();
			break;
		case "ProcessQStringToCAML":
			flag = true;
			reader.ReadName();
			m_processQStringToCAML = reader.ReadString();
			break;
		case "ViewId":
			flag = true;
			reader.ReadName();
			m_viewId = reader.ReadString();
			break;
		}
		return flag;
	}
}
