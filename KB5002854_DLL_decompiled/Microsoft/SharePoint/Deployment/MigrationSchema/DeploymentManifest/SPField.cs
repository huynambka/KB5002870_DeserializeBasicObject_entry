using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public class SPField
{
	private XmlElement[] anyField;

	private string idField;

	private string fieldIdField;

	private string nameField;

	private string valueField;

	private string displayNameField;

	private int rowOrdinalField;

	private bool rowOrdinalFieldSpecified;

	private int rowOrdinal2Field;

	private bool rowOrdinal2FieldSpecified;

	private string typeField;

	private string colNameField;

	private string colName2Field;

	private string titleField;

	private string descriptionField;

	private string defaultValueField;

	private string defaultFormulaField;

	private string fromBaseTypeField;

	private string sealedField;

	private string canToggleHiddenField;

	private string displaySizeField;

	private string requiredField;

	private string readOnlyField;

	private string hiddenField;

	private string directionField;

	private string iMEModeField;

	private string sortableBySchemaField;

	private string sortableField;

	private string filterableBySchemaField;

	private string filterableField;

	private string filterableNoRecurrenceBySchemaField;

	private string filterableNoRecurrenceField;

	private string reorderableField;

	private string formatField;

	private string fillInChoiceField;

	private string schemaXmlField;

	private string jSLinkField;

	private string cAMLRenderingField;

	private string serverRenderField;

	private string listItemMenuField;

	private string listItemMenuAllowedField;

	private string linkToItemField;

	private string linkToItemAllowedField;

	private string calloutMenuField;

	private string calloutMenuAllowedField;

	private XmlAttribute[] anyAttrField;

	[XmlAnyElement]
	public XmlElement[] Any
	{
		get
		{
			return anyField;
		}
		set
		{
			anyField = value;
		}
	}

	[XmlAttribute]
	public string ID
	{
		get
		{
			return idField;
		}
		set
		{
			idField = value;
		}
	}

	[XmlAttribute]
	public string FieldId
	{
		get
		{
			return fieldIdField;
		}
		set
		{
			fieldIdField = value;
		}
	}

	[XmlAttribute]
	public string Name
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}

	[XmlAttribute]
	public string Value
	{
		get
		{
			return valueField;
		}
		set
		{
			valueField = value;
		}
	}

	[XmlAttribute]
	public string DisplayName
	{
		get
		{
			return displayNameField;
		}
		set
		{
			displayNameField = value;
		}
	}

	[XmlAttribute]
	public int RowOrdinal
	{
		get
		{
			return rowOrdinalField;
		}
		set
		{
			rowOrdinalField = value;
		}
	}

	[XmlIgnore]
	public bool RowOrdinalSpecified
	{
		get
		{
			return rowOrdinalFieldSpecified;
		}
		set
		{
			rowOrdinalFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int RowOrdinal2
	{
		get
		{
			return rowOrdinal2Field;
		}
		set
		{
			rowOrdinal2Field = value;
		}
	}

	[XmlIgnore]
	public bool RowOrdinal2Specified
	{
		get
		{
			return rowOrdinal2FieldSpecified;
		}
		set
		{
			rowOrdinal2FieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string Type
	{
		get
		{
			return typeField;
		}
		set
		{
			typeField = value;
		}
	}

	[XmlAttribute]
	public string ColName
	{
		get
		{
			return colNameField;
		}
		set
		{
			colNameField = value;
		}
	}

	[XmlAttribute]
	public string ColName2
	{
		get
		{
			return colName2Field;
		}
		set
		{
			colName2Field = value;
		}
	}

	[XmlAttribute]
	public string Title
	{
		get
		{
			return titleField;
		}
		set
		{
			titleField = value;
		}
	}

	[XmlAttribute]
	public string Description
	{
		get
		{
			return descriptionField;
		}
		set
		{
			descriptionField = value;
		}
	}

	[XmlAttribute]
	public string DefaultValue
	{
		get
		{
			return defaultValueField;
		}
		set
		{
			defaultValueField = value;
		}
	}

	[XmlAttribute]
	public string DefaultFormula
	{
		get
		{
			return defaultFormulaField;
		}
		set
		{
			defaultFormulaField = value;
		}
	}

	[XmlAttribute]
	public string FromBaseType
	{
		get
		{
			return fromBaseTypeField;
		}
		set
		{
			fromBaseTypeField = value;
		}
	}

	[XmlAttribute]
	public string Sealed
	{
		get
		{
			return sealedField;
		}
		set
		{
			sealedField = value;
		}
	}

	[XmlAttribute]
	public string CanToggleHidden
	{
		get
		{
			return canToggleHiddenField;
		}
		set
		{
			canToggleHiddenField = value;
		}
	}

	[XmlAttribute]
	public string DisplaySize
	{
		get
		{
			return displaySizeField;
		}
		set
		{
			displaySizeField = value;
		}
	}

	[XmlAttribute]
	public string Required
	{
		get
		{
			return requiredField;
		}
		set
		{
			requiredField = value;
		}
	}

	[XmlAttribute]
	public string ReadOnly
	{
		get
		{
			return readOnlyField;
		}
		set
		{
			readOnlyField = value;
		}
	}

	[XmlAttribute]
	public string Hidden
	{
		get
		{
			return hiddenField;
		}
		set
		{
			hiddenField = value;
		}
	}

	[XmlAttribute]
	public string Direction
	{
		get
		{
			return directionField;
		}
		set
		{
			directionField = value;
		}
	}

	[XmlAttribute]
	public string IMEMode
	{
		get
		{
			return iMEModeField;
		}
		set
		{
			iMEModeField = value;
		}
	}

	[XmlAttribute]
	public string SortableBySchema
	{
		get
		{
			return sortableBySchemaField;
		}
		set
		{
			sortableBySchemaField = value;
		}
	}

	[XmlAttribute]
	public string Sortable
	{
		get
		{
			return sortableField;
		}
		set
		{
			sortableField = value;
		}
	}

	[XmlAttribute]
	public string FilterableBySchema
	{
		get
		{
			return filterableBySchemaField;
		}
		set
		{
			filterableBySchemaField = value;
		}
	}

	[XmlAttribute]
	public string Filterable
	{
		get
		{
			return filterableField;
		}
		set
		{
			filterableField = value;
		}
	}

	[XmlAttribute]
	public string FilterableNoRecurrenceBySchema
	{
		get
		{
			return filterableNoRecurrenceBySchemaField;
		}
		set
		{
			filterableNoRecurrenceBySchemaField = value;
		}
	}

	[XmlAttribute]
	public string FilterableNoRecurrence
	{
		get
		{
			return filterableNoRecurrenceField;
		}
		set
		{
			filterableNoRecurrenceField = value;
		}
	}

	[XmlAttribute]
	public string Reorderable
	{
		get
		{
			return reorderableField;
		}
		set
		{
			reorderableField = value;
		}
	}

	[XmlAttribute]
	public string Format
	{
		get
		{
			return formatField;
		}
		set
		{
			formatField = value;
		}
	}

	[XmlAttribute]
	public string FillInChoice
	{
		get
		{
			return fillInChoiceField;
		}
		set
		{
			fillInChoiceField = value;
		}
	}

	[XmlAttribute]
	public string SchemaXml
	{
		get
		{
			return schemaXmlField;
		}
		set
		{
			schemaXmlField = value;
		}
	}

	[XmlAttribute]
	public string JSLink
	{
		get
		{
			return jSLinkField;
		}
		set
		{
			jSLinkField = value;
		}
	}

	[XmlAttribute]
	public string CAMLRendering
	{
		get
		{
			return cAMLRenderingField;
		}
		set
		{
			cAMLRenderingField = value;
		}
	}

	[XmlAttribute]
	public string ServerRender
	{
		get
		{
			return serverRenderField;
		}
		set
		{
			serverRenderField = value;
		}
	}

	[XmlAttribute]
	public string ListItemMenu
	{
		get
		{
			return listItemMenuField;
		}
		set
		{
			listItemMenuField = value;
		}
	}

	[XmlAttribute]
	public string ListItemMenuAllowed
	{
		get
		{
			return listItemMenuAllowedField;
		}
		set
		{
			listItemMenuAllowedField = value;
		}
	}

	[XmlAttribute]
	public string LinkToItem
	{
		get
		{
			return linkToItemField;
		}
		set
		{
			linkToItemField = value;
		}
	}

	[XmlAttribute]
	public string LinkToItemAllowed
	{
		get
		{
			return linkToItemAllowedField;
		}
		set
		{
			linkToItemAllowedField = value;
		}
	}

	[XmlAttribute]
	public string CalloutMenu
	{
		get
		{
			return calloutMenuField;
		}
		set
		{
			calloutMenuField = value;
		}
	}

	[XmlAttribute]
	public string CalloutMenuAllowed
	{
		get
		{
			return calloutMenuAllowedField;
		}
		set
		{
			calloutMenuAllowedField = value;
		}
	}

	[XmlAnyAttribute]
	public XmlAttribute[] AnyAttr
	{
		get
		{
			return anyAttrField;
		}
		set
		{
			anyAttrField = value;
		}
	}
}
