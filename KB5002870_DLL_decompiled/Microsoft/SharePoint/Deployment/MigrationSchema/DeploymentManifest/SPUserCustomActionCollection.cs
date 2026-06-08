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
public class SPUserCustomActionCollection
{
	private SPUserCustomActionDefinition[] userCustomActionField;

	[XmlElement("UserCustomAction")]
	public SPUserCustomActionDefinition[] UserCustomAction
	{
		get
		{
			return userCustomActionField;
		}
		set
		{
			userCustomActionField = value;
		}
	}
}
