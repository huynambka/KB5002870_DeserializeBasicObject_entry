using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRootObjectMap;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlRoot("RootObjects", Namespace = "urn:deployment-rootobjectmap-schema", IsNullable = false)]
[XmlType(Namespace = "urn:deployment-rootobjectmap-schema")]
public class SPRootObjects
{
	private SPRootObject[] rootObjectField;

	[XmlElement("RootObject")]
	public SPRootObject[] RootObject
	{
		get
		{
			return rootObjectField;
		}
		set
		{
			rootObjectField = value;
		}
	}
}
