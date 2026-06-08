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
public class DeploymentSharedWithObject
{
	private DeploymentSharedWithEvents sharedWithDataField;

	private string idField;

	private string webIdField;

	private string listIdField;

	private string parentFolderIdField;

	private int listItemIntIdField;

	private string docIdField;

	private string listUrlField;

	private string objectUrlField;

	[XmlArrayItem("SharedWith", IsNullable = false)]
	internal DeploymentSharedWithEvents SharedWithEvents
	{
		get
		{
			return sharedWithDataField;
		}
		set
		{
			sharedWithDataField = value;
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
	public string ListId
	{
		get
		{
			return listIdField;
		}
		set
		{
			listIdField = value;
		}
	}

	[XmlAttribute]
	public string ParentFolderId
	{
		get
		{
			return parentFolderIdField;
		}
		set
		{
			parentFolderIdField = value;
		}
	}

	[XmlAttribute]
	public int ListItemIntId
	{
		get
		{
			return listItemIntIdField;
		}
		set
		{
			listItemIntIdField = value;
		}
	}

	[XmlAttribute]
	public string DocId
	{
		get
		{
			return docIdField;
		}
		set
		{
			docIdField = value;
		}
	}

	[XmlAttribute]
	public string ListUrl
	{
		get
		{
			return listUrlField;
		}
		set
		{
			listUrlField = value;
		}
	}

	[XmlAttribute]
	public string ObjectUrl
	{
		get
		{
			return objectUrlField;
		}
		set
		{
			objectUrlField = value;
		}
	}
}
