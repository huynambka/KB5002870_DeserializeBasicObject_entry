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
public class SPFieldIndex
{
	private SPFieldIndexColumn[] fieldRefField;

	private string idField;

	[XmlElement("FieldRef")]
	public SPFieldIndexColumn[] FieldRef
	{
		get
		{
			return fieldRefField;
		}
		set
		{
			fieldRefField = value;
		}
	}

	[XmlAttribute]
	public string ID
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
