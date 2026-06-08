using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.CustomFieldCreationInformation", ValueObject = true, ServerTypeId = "{e98c4be3-a6b6-4801-ba6a-9394a5c25177}")]
public class CustomFieldCreationInformation : ClientValueObject
{
	private string m_description;

	private EntityType m_entityType;

	private CustomFieldType m_fieldType;

	private string m_formula;

	private string m_graphicalIndicatorNonSummary;

	private string m_graphicalIndicatorProjectSummary;

	private string m_graphicalIndicatorSummary;

	private Guid m_id;

	private bool m_isEditableInVisibility;

	private bool m_isMultilineText;

	private bool m_isRequired;

	private bool m_isWorkflowControlled;

	private bool m_lookupAllowMultiSelect;

	private Guid m_lookupDefaultValue;

	private LookupTable m_lookupTable;

	private string m_name;

	private bool m_showToolTip;

	[Remote]
	public string Description
	{
		get
		{
			return m_description;
		}
		set
		{
			m_description = value;
		}
	}

	[Remote]
	public EntityType EntityType
	{
		get
		{
			return m_entityType;
		}
		set
		{
			m_entityType = value;
		}
	}

	[Remote]
	public CustomFieldType FieldType
	{
		get
		{
			return m_fieldType;
		}
		set
		{
			m_fieldType = value;
		}
	}

	[Remote]
	public string Formula
	{
		get
		{
			return m_formula;
		}
		set
		{
			m_formula = value;
		}
	}

	[Remote]
	public string GraphicalIndicatorNonSummary
	{
		get
		{
			return m_graphicalIndicatorNonSummary;
		}
		set
		{
			m_graphicalIndicatorNonSummary = value;
		}
	}

	[Remote]
	public string GraphicalIndicatorProjectSummary
	{
		get
		{
			return m_graphicalIndicatorProjectSummary;
		}
		set
		{
			m_graphicalIndicatorProjectSummary = value;
		}
	}

	[Remote]
	public string GraphicalIndicatorSummary
	{
		get
		{
			return m_graphicalIndicatorSummary;
		}
		set
		{
			m_graphicalIndicatorSummary = value;
		}
	}

	[Remote]
	public Guid Id
	{
		get
		{
			return m_id;
		}
		set
		{
			m_id = value;
		}
	}

	[Remote]
	public bool IsEditableInVisibility
	{
		get
		{
			return m_isEditableInVisibility;
		}
		set
		{
			m_isEditableInVisibility = value;
		}
	}

	[Remote]
	public bool IsMultilineText
	{
		get
		{
			return m_isMultilineText;
		}
		set
		{
			m_isMultilineText = value;
		}
	}

	[Remote]
	public bool IsRequired
	{
		get
		{
			return m_isRequired;
		}
		set
		{
			m_isRequired = value;
		}
	}

	[Remote]
	public bool IsWorkflowControlled
	{
		get
		{
			return m_isWorkflowControlled;
		}
		set
		{
			m_isWorkflowControlled = value;
		}
	}

	[Remote]
	public bool LookupAllowMultiSelect
	{
		get
		{
			return m_lookupAllowMultiSelect;
		}
		set
		{
			m_lookupAllowMultiSelect = value;
		}
	}

	[Remote]
	public Guid LookupDefaultValue
	{
		get
		{
			return m_lookupDefaultValue;
		}
		set
		{
			m_lookupDefaultValue = value;
		}
	}

	[Remote]
	public LookupTable LookupTable
	{
		get
		{
			return m_lookupTable;
		}
		set
		{
			m_lookupTable = value;
		}
	}

	[Remote]
	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	[Remote]
	public bool ShowToolTip
	{
		get
		{
			return m_showToolTip;
		}
		set
		{
			m_showToolTip = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{e98c4be3-a6b6-4801-ba6a-9394a5c25177}";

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
		writer.WriteAttributeString("Name", "Description");
		DataConvert.WriteValueToXmlElement(writer, (object)Description, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "EntityType");
		DataConvert.WriteValueToXmlElement(writer, (object)EntityType, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "FieldType");
		DataConvert.WriteValueToXmlElement(writer, (object)FieldType, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Formula");
		DataConvert.WriteValueToXmlElement(writer, (object)Formula, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "GraphicalIndicatorNonSummary");
		DataConvert.WriteValueToXmlElement(writer, (object)GraphicalIndicatorNonSummary, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "GraphicalIndicatorProjectSummary");
		DataConvert.WriteValueToXmlElement(writer, (object)GraphicalIndicatorProjectSummary, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "GraphicalIndicatorSummary");
		DataConvert.WriteValueToXmlElement(writer, (object)GraphicalIndicatorSummary, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Id");
		DataConvert.WriteValueToXmlElement(writer, (object)Id, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsEditableInVisibility");
		DataConvert.WriteValueToXmlElement(writer, (object)IsEditableInVisibility, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsMultilineText");
		DataConvert.WriteValueToXmlElement(writer, (object)IsMultilineText, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsRequired");
		DataConvert.WriteValueToXmlElement(writer, (object)IsRequired, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsWorkflowControlled");
		DataConvert.WriteValueToXmlElement(writer, (object)IsWorkflowControlled, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "LookupAllowMultiSelect");
		DataConvert.WriteValueToXmlElement(writer, (object)LookupAllowMultiSelect, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "LookupDefaultValue");
		DataConvert.WriteValueToXmlElement(writer, (object)LookupDefaultValue, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "LookupTable");
		DataConvert.WriteValueToXmlElement(writer, (object)LookupTable, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Name");
		DataConvert.WriteValueToXmlElement(writer, (object)Name, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ShowToolTip");
		DataConvert.WriteValueToXmlElement(writer, (object)ShowToolTip, serializationContext);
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
		case "Description":
			flag = true;
			reader.ReadName();
			m_description = reader.ReadString();
			break;
		case "FieldType":
			flag = true;
			reader.ReadName();
			m_fieldType = reader.ReadEnum<CustomFieldType>();
			break;
		case "Formula":
			flag = true;
			reader.ReadName();
			m_formula = reader.ReadString();
			break;
		case "GraphicalIndicatorNonSummary":
			flag = true;
			reader.ReadName();
			m_graphicalIndicatorNonSummary = reader.ReadString();
			break;
		case "GraphicalIndicatorProjectSummary":
			flag = true;
			reader.ReadName();
			m_graphicalIndicatorProjectSummary = reader.ReadString();
			break;
		case "GraphicalIndicatorSummary":
			flag = true;
			reader.ReadName();
			m_graphicalIndicatorSummary = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			m_id = reader.ReadGuid();
			break;
		case "IsEditableInVisibility":
			flag = true;
			reader.ReadName();
			m_isEditableInVisibility = reader.ReadBoolean();
			break;
		case "IsMultilineText":
			flag = true;
			reader.ReadName();
			m_isMultilineText = reader.ReadBoolean();
			break;
		case "IsRequired":
			flag = true;
			reader.ReadName();
			m_isRequired = reader.ReadBoolean();
			break;
		case "IsWorkflowControlled":
			flag = true;
			reader.ReadName();
			m_isWorkflowControlled = reader.ReadBoolean();
			break;
		case "LookupAllowMultiSelect":
			flag = true;
			reader.ReadName();
			m_lookupAllowMultiSelect = reader.ReadBoolean();
			break;
		case "LookupDefaultValue":
			flag = true;
			reader.ReadName();
			m_lookupDefaultValue = reader.ReadGuid();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			m_name = reader.ReadString();
			break;
		case "ShowToolTip":
			flag = true;
			reader.ReadName();
			m_showToolTip = reader.ReadBoolean();
			break;
		}
		return flag;
	}
}
