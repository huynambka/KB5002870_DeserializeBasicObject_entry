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
public class DeploymentSharedWithMember
{
	private int sharedWithPrincipalIdField;

	private string sharedWithEmailAddressField;

	[XmlAttribute]
	public int SharedWithPrincipalId
	{
		get
		{
			return sharedWithPrincipalIdField;
		}
		set
		{
			sharedWithPrincipalIdField = value;
		}
	}

	[XmlAttribute]
	public string SharedWithEmailAddressField
	{
		get
		{
			return sharedWithEmailAddressField;
		}
		set
		{
			sharedWithEmailAddressField = value;
		}
	}
}
