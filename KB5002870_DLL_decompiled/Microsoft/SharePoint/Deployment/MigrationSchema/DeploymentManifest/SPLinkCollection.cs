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
public class SPLinkCollection
{
	private SPLink[] linkField;

	[XmlElement("Link")]
	public SPLink[] Link
	{
		get
		{
			return linkField;
		}
		set
		{
			linkField = value;
		}
	}
}
