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
public class SPUserSolution
{
	private SPUserSolutionFile[] solutionFilesField;

	private string solutionNameField;

	private string wSPFileField;

	private string webPartDataFileField;

	private string solutionIdField;

	private string solutionHashField;

	private string solutionLevelField;

	private string featureDefinitionScopeField;

	private bool hasAssembliesField;

	private string flagsField;

	[XmlArrayItem("SolutionFile", IsNullable = false)]
	public SPUserSolutionFile[] SolutionFiles
	{
		get
		{
			return solutionFilesField;
		}
		set
		{
			solutionFilesField = value;
		}
	}

	[XmlAttribute]
	public string SolutionName
	{
		get
		{
			return solutionNameField;
		}
		set
		{
			solutionNameField = value;
		}
	}

	[XmlAttribute]
	public string WSPFile
	{
		get
		{
			return wSPFileField;
		}
		set
		{
			wSPFileField = value;
		}
	}

	[XmlAttribute]
	public string WebPartDataFile
	{
		get
		{
			return webPartDataFileField;
		}
		set
		{
			webPartDataFileField = value;
		}
	}

	[XmlAttribute]
	public string SolutionId
	{
		get
		{
			return solutionIdField;
		}
		set
		{
			solutionIdField = value;
		}
	}

	[XmlAttribute]
	public string SolutionHash
	{
		get
		{
			return solutionHashField;
		}
		set
		{
			solutionHashField = value;
		}
	}

	[XmlAttribute]
	public string SolutionLevel
	{
		get
		{
			return solutionLevelField;
		}
		set
		{
			solutionLevelField = value;
		}
	}

	[XmlAttribute]
	public string FeatureDefinitionScope
	{
		get
		{
			return featureDefinitionScopeField;
		}
		set
		{
			featureDefinitionScopeField = value;
		}
	}

	[XmlAttribute]
	public bool HasAssemblies
	{
		get
		{
			return hasAssembliesField;
		}
		set
		{
			hasAssembliesField = value;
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
}
