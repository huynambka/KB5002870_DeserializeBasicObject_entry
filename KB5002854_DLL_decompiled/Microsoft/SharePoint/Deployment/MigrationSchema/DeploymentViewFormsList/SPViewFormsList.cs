using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentViewFormsList;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlRoot("ViewFormsList", Namespace = "urn:deployment-viewformlist-schema", IsNullable = false)]
[XmlType(Namespace = "urn:deployment-viewformlist-schema")]
public class SPViewFormsList
{
	private SPViewForm[] viewFormField;

	[XmlElement("ViewForm")]
	public SPViewForm[] ViewForm
	{
		get
		{
			return viewFormField;
		}
		set
		{
			viewFormField = value;
		}
	}
}
