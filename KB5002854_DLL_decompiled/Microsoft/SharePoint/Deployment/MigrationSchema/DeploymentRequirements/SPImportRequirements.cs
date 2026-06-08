using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRequirements;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlRoot("Requirements", Namespace = "urn:deployment-requirements-schema", IsNullable = false)]
[XmlType(Namespace = "urn:deployment-requirements-schema")]
public class SPImportRequirements
{
	private SPRequirement[] requirementField;

	[XmlElement("Requirement")]
	public SPRequirement[] Requirement
	{
		get
		{
			return requirementField;
		}
		set
		{
			requirementField = value;
		}
	}
}
