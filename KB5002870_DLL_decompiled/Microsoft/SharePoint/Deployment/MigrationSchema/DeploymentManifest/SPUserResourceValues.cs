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
public class SPUserResourceValues
{
	private int languageField;

	private bool dirtyField;

	private string valueField;

	[XmlAttribute]
	public int Language
	{
		get
		{
			return languageField;
		}
		set
		{
			languageField = value;
		}
	}

	[XmlAttribute]
	public bool Dirty
	{
		get
		{
			return dirtyField;
		}
		set
		{
			dirtyField = value;
		}
	}

	[XmlAttribute]
	public string Value
	{
		get
		{
			return valueField;
		}
		set
		{
			valueField = value;
		}
	}
}
