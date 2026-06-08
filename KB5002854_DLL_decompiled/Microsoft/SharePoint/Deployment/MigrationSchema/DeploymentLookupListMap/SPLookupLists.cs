using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentLookupListMap;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlRoot("LookupLists", Namespace = "urn:deployment-lookuplistmap-schema", IsNullable = false)]
[XmlType(Namespace = "urn:deployment-lookuplistmap-schema")]
public class SPLookupLists
{
	private SPLookupList[] lookupListField;

	[XmlElement("LookupList")]
	public SPLookupList[] LookupList
	{
		get
		{
			return lookupListField;
		}
		set
		{
			lookupListField = value;
		}
	}
}
