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
public class SPFeature
{
	private string idField;

	private string versionField;

	private string webIdField;

	private string propertiesField;

	private string featureDefinitionNameField;

	private bool isUserSolutionFeatureField;

	private bool isUserSolutionFeatureFieldSpecified;

	private int featureDefinitionScopeField;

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

	[DefaultValue("0.0.0.0")]
	[XmlAttribute]
	public string Version
	{
		get
		{
			return versionField;
		}
		set
		{
			versionField = value;
		}
	}

	[XmlAttribute]
	public string WebId
	{
		get
		{
			return webIdField;
		}
		set
		{
			webIdField = value;
		}
	}

	[XmlAttribute]
	public string Properties
	{
		get
		{
			return propertiesField;
		}
		set
		{
			propertiesField = value;
		}
	}

	[XmlAttribute]
	public string FeatureDefinitionName
	{
		get
		{
			return featureDefinitionNameField;
		}
		set
		{
			featureDefinitionNameField = value;
		}
	}

	[XmlAttribute]
	public bool IsUserSolutionFeature
	{
		get
		{
			return isUserSolutionFeatureField;
		}
		set
		{
			isUserSolutionFeatureField = value;
		}
	}

	[XmlIgnore]
	public bool IsUserSolutionFeatureSpecified
	{
		get
		{
			return isUserSolutionFeatureFieldSpecified;
		}
		set
		{
			isUserSolutionFeatureFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int FeatureDefinitionScope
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

	public SPFeature()
	{
		versionField = "0.0.0.0";
	}
}
