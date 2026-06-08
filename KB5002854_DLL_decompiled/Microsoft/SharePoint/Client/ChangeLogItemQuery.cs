using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ChangeLogItemQuery", ValueObject = true, ServerTypeId = "{820ed5a1-95f7-493b-88fa-266e9db920af}")]
public sealed class ChangeLogItemQuery : ClientValueObject
{
	private string m_changeToken;

	private string m_contains;

	private string m_query;

	private string m_queryOptions;

	private string m_rowLimit;

	private string m_viewFields;

	private string m_viewName;

	[Remote]
	public string ChangeToken
	{
		get
		{
			return m_changeToken;
		}
		set
		{
			m_changeToken = value;
		}
	}

	[Remote]
	public string Contains
	{
		get
		{
			return m_contains;
		}
		set
		{
			m_contains = value;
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
	public string QueryOptions
	{
		get
		{
			return m_queryOptions;
		}
		set
		{
			m_queryOptions = value;
		}
	}

	[Remote]
	public string RowLimit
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
	public string ViewFields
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
	public string ViewName
	{
		get
		{
			return m_viewName;
		}
		set
		{
			m_viewName = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{820ed5a1-95f7-493b-88fa-266e9db920af}";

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
		writer.WriteAttributeString("Name", "ChangeToken");
		DataConvert.WriteValueToXmlElement(writer, (object)ChangeToken, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Contains");
		DataConvert.WriteValueToXmlElement(writer, (object)Contains, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Query");
		DataConvert.WriteValueToXmlElement(writer, (object)Query, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "QueryOptions");
		DataConvert.WriteValueToXmlElement(writer, (object)QueryOptions, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RowLimit");
		DataConvert.WriteValueToXmlElement(writer, (object)RowLimit, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ViewFields");
		DataConvert.WriteValueToXmlElement(writer, (object)ViewFields, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ViewName");
		DataConvert.WriteValueToXmlElement(writer, (object)ViewName, serializationContext);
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
		case "ChangeToken":
			flag = true;
			reader.ReadName();
			m_changeToken = reader.ReadString();
			break;
		case "Contains":
			flag = true;
			reader.ReadName();
			m_contains = reader.ReadString();
			break;
		case "Query":
			flag = true;
			reader.ReadName();
			m_query = reader.ReadString();
			break;
		case "QueryOptions":
			flag = true;
			reader.ReadName();
			m_queryOptions = reader.ReadString();
			break;
		case "RowLimit":
			flag = true;
			reader.ReadName();
			m_rowLimit = reader.ReadString();
			break;
		case "ViewFields":
			flag = true;
			reader.ReadName();
			m_viewFields = reader.ReadString();
			break;
		case "ViewName":
			flag = true;
			reader.ReadName();
			m_viewName = reader.ReadString();
			break;
		}
		return flag;
	}
}
