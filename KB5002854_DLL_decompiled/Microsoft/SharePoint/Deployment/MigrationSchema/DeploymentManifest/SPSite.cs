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
public class SPSite
{
	private SPUserCustomActionDefinition[] userCustomActionsField;

	private string idField;

	[XmlArrayItem("UserCustomAction", IsNullable = false)]
	public SPUserCustomActionDefinition[] UserCustomActions
	{
		get
		{
			return userCustomActionsField;
		}
		set
		{
			userCustomActionsField = value;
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
}
