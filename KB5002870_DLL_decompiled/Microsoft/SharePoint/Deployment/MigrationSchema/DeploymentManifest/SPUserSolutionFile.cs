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
public class SPUserSolutionFile
{
	private string contentDataMappingNameField;

	private string solutionFilePathField;

	private string flagsField;

	private string lastModifiedTimeField;

	private string featureIdField;

	[XmlAttribute]
	public string ContentDataMappingName
	{
		get
		{
			return contentDataMappingNameField;
		}
		set
		{
			contentDataMappingNameField = value;
		}
	}

	[XmlAttribute]
	public string SolutionFilePath
	{
		get
		{
			return solutionFilePathField;
		}
		set
		{
			solutionFilePathField = value;
		}
	}

	[XmlAttribute]
	public string Flags
	{
		get
		{
			return flagsField;
		}
		set
		{
			flagsField = value;
		}
	}

	[XmlAttribute]
	public string LastModifiedTime
	{
		get
		{
			return lastModifiedTimeField;
		}
		set
		{
			lastModifiedTimeField = value;
		}
	}

	[XmlAttribute]
	public string FeatureId
	{
		get
		{
			return featureIdField;
		}
		set
		{
			featureIdField = value;
		}
	}
}
