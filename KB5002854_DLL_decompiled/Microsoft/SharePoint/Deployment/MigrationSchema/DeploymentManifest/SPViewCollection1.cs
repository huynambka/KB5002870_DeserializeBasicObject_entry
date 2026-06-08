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
[XmlType(TypeName = "SPViewCollection", Namespace = "urn:deployment-manifest-schema")]
public class SPViewCollection1
{
	private SPView[] viewField;

	[XmlElement("View")]
	public SPView[] View
	{
		get
		{
			return viewField;
		}
		set
		{
			viewField = value;
		}
	}
}
