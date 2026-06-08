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
[XmlRoot(Namespace = "http://microsoft.com/ProjectServer/FilterSchema.xsd", IsNullable = false)]
[XmlType(AnonymousType = true, Namespace = "http://microsoft.com/ProjectServer/FilterSchema.xsd")]
public class Filter
{
	public const string NamespaceName = "http://microsoft.com/ProjectServer/FilterSchema.xsd";

	private Fields fieldsField;

	private Criteria criteriaField;

	private Options optionsField;

	private Field defaultOrderFieldField;

	private string filterTableNameField;

	private string filterViewUIDField;

	public Fields Fields
	{
		get
		{
			return fieldsField;
		}
		set
		{
			fieldsField = value;
		}
	}

	public Criteria Criteria
	{
		get
		{
			return criteriaField;
		}
		set
		{
			criteriaField = value;
		}
	}

	public Options Options
	{
		get
		{
			return optionsField;
		}
		set
		{
			optionsField = value;
		}
	}

	public Field DefaultOrderField
	{
		get
		{
			return defaultOrderFieldField;
		}
		set
		{
			defaultOrderFieldField = value;
		}
	}

	[XmlAttribute]
	public string filterTableName
	{
		get
		{
			return filterTableNameField;
		}
		set
		{
			filterTableNameField = value;
		}
	}

	[XmlAttribute]
	public string filterViewUID
	{
		get
		{
			return filterViewUIDField;
		}
		set
		{
			filterViewUIDField = value;
		}
	}
}
