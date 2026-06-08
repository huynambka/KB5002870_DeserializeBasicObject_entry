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
public class SPLink
{
	private string targetIdField;

	private string targetUrlField;

	private bool isDirtyField;

	private string webPartIdField;

	private int linkNumberField;

	private bool linkNumberFieldSpecified;

	private byte typeField;

	private bool typeFieldSpecified;

	private byte securityField;

	private bool securityFieldSpecified;

	private byte dynamicField;

	private bool dynamicFieldSpecified;

	private bool serverRelField;

	private bool serverRelFieldSpecified;

	private byte levelField;

	private bool levelFieldSpecified;

	private string searchField;

	[XmlAttribute]
	public string TargetId
	{
		get
		{
			return targetIdField;
		}
		set
		{
			targetIdField = value;
		}
	}

	[XmlAttribute]
	public string TargetUrl
	{
		get
		{
			return targetUrlField;
		}
		set
		{
			targetUrlField = value;
		}
	}

	[XmlAttribute]
	public bool IsDirty
	{
		get
		{
			return isDirtyField;
		}
		set
		{
			isDirtyField = value;
		}
	}

	[XmlAttribute]
	public string WebPartId
	{
		get
		{
			return webPartIdField;
		}
		set
		{
			webPartIdField = value;
		}
	}

	[XmlAttribute]
	public int LinkNumber
	{
		get
		{
			return linkNumberField;
		}
		set
		{
			linkNumberField = value;
		}
	}

	[XmlIgnore]
	public bool LinkNumberSpecified
	{
		get
		{
			return linkNumberFieldSpecified;
		}
		set
		{
			linkNumberFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public byte Type
	{
		get
		{
			return typeField;
		}
		set
		{
			typeField = value;
		}
	}

	[XmlIgnore]
	public bool TypeSpecified
	{
		get
		{
			return typeFieldSpecified;
		}
		set
		{
			typeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public byte Security
	{
		get
		{
			return securityField;
		}
		set
		{
			securityField = value;
		}
	}

	[XmlIgnore]
	public bool SecuritySpecified
	{
		get
		{
			return securityFieldSpecified;
		}
		set
		{
			securityFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public byte Dynamic
	{
		get
		{
			return dynamicField;
		}
		set
		{
			dynamicField = value;
		}
	}

	[XmlIgnore]
	public bool DynamicSpecified
	{
		get
		{
			return dynamicFieldSpecified;
		}
		set
		{
			dynamicFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool ServerRel
	{
		get
		{
			return serverRelField;
		}
		set
		{
			serverRelField = value;
		}
	}

	[XmlIgnore]
	public bool ServerRelSpecified
	{
		get
		{
			return serverRelFieldSpecified;
		}
		set
		{
			serverRelFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public byte Level
	{
		get
		{
			return levelField;
		}
		set
		{
			levelField = value;
		}
	}

	[XmlIgnore]
	public bool LevelSpecified
	{
		get
		{
			return levelFieldSpecified;
		}
		set
		{
			levelFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string Search
	{
		get
		{
			return searchField;
		}
		set
		{
			searchField = value;
		}
	}
}
