using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Library.FilterSchema;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.0.30319.17929")]
[Serializable]
[XmlType(Namespace = "http://microsoft.com/ProjectServer/FilterSchema.xsd")]
public class CustomField
{
	private string tableNameField;

	private string fieldNameField;

	private CustomFieldType customFieldTypeField;

	private SortOrderType sortOrderField;

	private bool sortOrderFieldSpecified;

	[XmlAttribute]
	public string tableName
	{
		get
		{
			return tableNameField;
		}
		set
		{
			tableNameField = value;
		}
	}

	[XmlAttribute]
	public string fieldName
	{
		get
		{
			return fieldNameField;
		}
		set
		{
			fieldNameField = value;
		}
	}

	[XmlAttribute]
	public CustomFieldType customFieldType
	{
		get
		{
			return customFieldTypeField;
		}
		set
		{
			customFieldTypeField = value;
		}
	}

	[XmlAttribute]
	public SortOrderType sortOrder
	{
		get
		{
			return sortOrderField;
		}
		set
		{
			sortOrderField = value;
		}
	}

	[XmlIgnore]
	public bool sortOrderSpecified
	{
		get
		{
			return sortOrderFieldSpecified;
		}
		set
		{
			sortOrderFieldSpecified = value;
		}
	}
}
