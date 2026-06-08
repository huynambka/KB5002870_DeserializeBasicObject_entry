using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public class SPWebTemplate
{
	private string descriptionField;

	private string idField;

	private string imageUrlField;

	private bool isCustomTemplateField;

	private bool isCustomTemplateFieldSpecified;

	private bool isHiddenField;

	private bool isHiddenFieldSpecified;

	private bool isUniqueField;

	private bool isUniqueFieldSpecified;

	private string nameField;

	private string titleField;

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
	public string Id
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
	public string ImageUrl
	{
		get
		{
			return imageUrlField;
		}
		set
		{
			imageUrlField = value;
		}
	}

	[XmlAttribute]
	public bool IsCustomTemplate
	{
		get
		{
			return isCustomTemplateField;
		}
		set
		{
			isCustomTemplateField = value;
		}
	}

	[XmlIgnore]
	public bool IsCustomTemplateSpecified
	{
		get
		{
			return isCustomTemplateFieldSpecified;
		}
		set
		{
			isCustomTemplateFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool IsHidden
	{
		get
		{
			return isHiddenField;
		}
		set
		{
			isHiddenField = value;
		}
	}

	[XmlIgnore]
	public bool IsHiddenSpecified
	{
		get
		{
			return isHiddenFieldSpecified;
		}
		set
		{
			isHiddenFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool IsUnique
	{
		get
		{
			return isUniqueField;
		}
		set
		{
			isUniqueField = value;
		}
	}

	[XmlIgnore]
	public bool IsUniqueSpecified
	{
		get
		{
			return isUniqueFieldSpecified;
		}
		set
		{
			isUniqueFieldSpecified = value;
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
}
