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
public class SPAttachment
{
	private DictionaryEntry[] propertiesField;

	private string nameField;

	private string dirNameField;

	private string urlField;

	private string idField;

	private string parentWebIdField;

	private string fileValueField;

	private string metaInfoField;

	private string authorField;

	private string modifiedByField;

	private DateTime timeCreatedField;

	private bool timeCreatedFieldSpecified;

	private DateTime timeLastModifiedField;

	private bool timeLastModifiedFieldSpecified;

	private string failureMessageField;

	[XmlArrayItem("Property", IsNullable = false)]
	public DictionaryEntry[] Properties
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
	public string Name
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}

	[XmlAttribute]
	public string DirName
	{
		get
		{
			return dirNameField;
		}
		set
		{
			dirNameField = value;
		}
	}

	[XmlAttribute]
	public string Url
	{
		get
		{
			return urlField;
		}
		set
		{
			urlField = value;
		}
	}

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

	[XmlAttribute]
	public string ParentWebId
	{
		get
		{
			return parentWebIdField;
		}
		set
		{
			parentWebIdField = value;
		}
	}

	[XmlAttribute]
	public string FileValue
	{
		get
		{
			return fileValueField;
		}
		set
		{
			fileValueField = value;
		}
	}

	[XmlAttribute]
	public string MetaInfo
	{
		get
		{
			return metaInfoField;
		}
		set
		{
			metaInfoField = value;
		}
	}

	[XmlAttribute]
	public string Author
	{
		get
		{
			return authorField;
		}
		set
		{
			authorField = value;
		}
	}

	[XmlAttribute]
	public string ModifiedBy
	{
		get
		{
			return modifiedByField;
		}
		set
		{
			modifiedByField = value;
		}
	}

	[XmlAttribute]
	public DateTime TimeCreated
	{
		get
		{
			return timeCreatedField;
		}
		set
		{
			timeCreatedField = value;
		}
	}

	[XmlIgnore]
	public bool TimeCreatedSpecified
	{
		get
		{
			return timeCreatedFieldSpecified;
		}
		set
		{
			timeCreatedFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public DateTime TimeLastModified
	{
		get
		{
			return timeLastModifiedField;
		}
		set
		{
			timeLastModifiedField = value;
		}
	}

	[XmlIgnore]
	public bool TimeLastModifiedSpecified
	{
		get
		{
			return timeLastModifiedFieldSpecified;
		}
		set
		{
			timeLastModifiedFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string FailureMessage
	{
		get
		{
			return failureMessageField;
		}
		set
		{
			failureMessageField = value;
		}
	}
}
