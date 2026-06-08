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
[XmlRoot("SPObjects", Namespace = "urn:deployment-manifest-schema", IsNullable = false)]
[XmlType(TypeName = "SPGenericObjectCollection", Namespace = "urn:deployment-manifest-schema")]
public class SPGenericObjectCollection1
{
	private SPGenericObject[] sPObjectField;

	[XmlElement("SPObject")]
	public SPGenericObject[] SPObject
	{
		get
		{
			return sPObjectField;
		}
		set
		{
			sPObjectField = value;
		}
	}
}
