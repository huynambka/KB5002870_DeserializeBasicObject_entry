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
public class SPDocTemplate
{
	private string defaultTemplateField;

	private string descriptionField;

	private string nameField;

	private string schemaXmlField;

	private int typeField;

	private bool typeFieldSpecified;

	[XmlAttribute]
	public string DefaultTemplate
	{
		get
		{
			return defaultTemplateField;
		}
		set
		{
			defaultTemplateField = value;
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
	public int Type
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

	[XmlIgnore]
	public bool TypeSpecified
	{
		get
		{
			return typeFieldSpecified;
		}
		set
		{
			typeFieldSpecified = value;
		}
	}
}
