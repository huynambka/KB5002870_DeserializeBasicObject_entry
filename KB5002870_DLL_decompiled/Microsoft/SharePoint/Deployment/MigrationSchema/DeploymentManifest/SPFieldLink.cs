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
public class SPFieldLink
{
	private string nameField;

	private string idField;

	private string customizationField;

	private string defaultField;

	private string colNameField;

	private string colName2Field;

	private int rowOrdinalField;

	private bool rowOrdinalFieldSpecified;

	private int rowOrdinal2Field;

	private bool rowOrdinal2FieldSpecified;

	private TRUEFALSE hiddenField;

	private bool hiddenFieldSpecified;

	private TRUEFALSE requiredField;

	private bool requiredFieldSpecified;

	private string explicitField;

	private string showInNewFormField;

	private string showInEditFormField;

	private string displayNameField;

	private string nodeField;

	private XmlAttribute[] anyAttrField;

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
	public string Customization
	{
		get
		{
			return customizationField;
		}
		set
		{
			customizationField = value;
		}
	}

	[XmlAttribute]
	public string Default
	{
		get
		{
			return defaultField;
		}
		set
		{
			defaultField = value;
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
	public TRUEFALSE Hidden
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

	[XmlIgnore]
	public bool HiddenSpecified
	{
		get
		{
			return hiddenFieldSpecified;
		}
		set
		{
			hiddenFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public TRUEFALSE Required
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

	[XmlIgnore]
	public bool RequiredSpecified
	{
		get
		{
			return requiredFieldSpecified;
		}
		set
		{
			requiredFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string Explicit
	{
		get
		{
			return explicitField;
		}
		set
		{
			explicitField = value;
		}
	}

	[XmlAttribute]
	public string ShowInNewForm
	{
		get
		{
			return showInNewFormField;
		}
		set
		{
			showInNewFormField = value;
		}
	}

	[XmlAttribute]
	public string ShowInEditForm
	{
		get
		{
			return showInEditFormField;
		}
		set
		{
			showInEditFormField = value;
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
	public string Node
	{
		get
		{
			return nodeField;
		}
		set
		{
			nodeField = value;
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
