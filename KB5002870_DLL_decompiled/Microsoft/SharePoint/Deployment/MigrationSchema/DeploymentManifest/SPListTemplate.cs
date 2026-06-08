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
public class SPListTemplate
{
	private string baseTypeField;

	private string descriptionField;

	private string hiddenField;

	private string imageUrlField;

	private string internalNameField;

	private bool isCustomTemplateField;

	private bool isCustomTemplateFieldSpecified;

	private string nameField;

	private string onQuickLaunchField;

	private string schemaXmlField;

	private string typeField;

	private bool uniqueField;

	private bool uniqueFieldSpecified;

	[XmlAttribute]
	public string BaseType
	{
		get
		{
			return baseTypeField;
		}
		set
		{
			baseTypeField = value;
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
	public string InternalName
	{
		get
		{
			return internalNameField;
		}
		set
		{
			internalNameField = value;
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
	public string OnQuickLaunch
	{
		get
		{
			return onQuickLaunchField;
		}
		set
		{
			onQuickLaunchField = value;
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
	public bool Unique
	{
		get
		{
			return uniqueField;
		}
		set
		{
			uniqueField = value;
		}
	}

	[XmlIgnore]
	public bool UniqueSpecified
	{
		get
		{
			return uniqueFieldSpecified;
		}
		set
		{
			uniqueFieldSpecified = value;
		}
	}
}
