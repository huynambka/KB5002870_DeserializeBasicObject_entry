using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public class DeploymentWebStructure
{
	private XmlElement[] anyField;

	private string webIdField;

	private string webUrlField;

	private bool useSharedNavigationField;

	private bool useSharedNavigationFieldSpecified;

	[XmlAnyElement]
	public XmlElement[] Any
	{
		get
		{
			return anyField;
		}
		set
		{
			anyField = value;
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
	public string WebUrl
	{
		get
		{
			return webUrlField;
		}
		set
		{
			webUrlField = value;
		}
	}

	[XmlAttribute]
	public bool UseSharedNavigation
	{
		get
		{
			return useSharedNavigationField;
		}
		set
		{
			useSharedNavigationField = value;
		}
	}

	[XmlIgnore]
	public bool UseSharedNavigationSpecified
	{
		get
		{
			return useSharedNavigationFieldSpecified;
		}
		set
		{
			useSharedNavigationFieldSpecified = value;
		}
	}
}
