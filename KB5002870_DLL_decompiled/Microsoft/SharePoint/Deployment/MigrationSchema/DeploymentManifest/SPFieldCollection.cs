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
public class SPFieldCollection
{
	private SPFieldLink[] fieldRefField;

	private SPField[] fieldField;

	private string[] textField;

	[XmlElement("FieldRef")]
	public SPFieldLink[] FieldRef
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

	[XmlElement("Field")]
	public SPField[] Field
	{
		get
		{
			return fieldField;
		}
		set
		{
			fieldField = value;
		}
	}

	[XmlText]
	public string[] Text
	{
		get
		{
			return textField;
		}
		set
		{
			textField = value;
		}
	}
}
