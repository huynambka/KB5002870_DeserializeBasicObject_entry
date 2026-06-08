using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentSystemData;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-systemdata-schema")]
public class SPSchemaVersion
{
	private string versionField;

	private string buildField;

	private string databaseVersionField;

	private string siteVersionField;

	private int objectsProcessedField;

	private bool objectsProcessedFieldSpecified;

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
	public string Build
	{
		get
		{
			return buildField;
		}
		set
		{
			buildField = value;
		}
	}

	[XmlAttribute]
	public string DatabaseVersion
	{
		get
		{
			return databaseVersionField;
		}
		set
		{
			databaseVersionField = value;
		}
	}

	[XmlAttribute]
	public string SiteVersion
	{
		get
		{
			return siteVersionField;
		}
		set
		{
			siteVersionField = value;
		}
	}

	[XmlAttribute]
	public int ObjectsProcessed
	{
		get
		{
			return objectsProcessedField;
		}
		set
		{
			objectsProcessedField = value;
		}
	}

	[XmlIgnore]
	public bool ObjectsProcessedSpecified
	{
		get
		{
			return objectsProcessedFieldSpecified;
		}
		set
		{
			objectsProcessedFieldSpecified = value;
		}
	}
}
