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
public class SPFolder
{
	private DictionaryEntry[] propertiesField;

	private string idField;

	private string nameField;

	private string urlField;

	private string parentFolderIdField;

	private string parentWebIdField;

	private string parentWebUrlField;

	private string containingDocumentLibraryField;

	private string welcomePageUrlField;

	private string welcomePageParametersField;

	private int listItemIntIdField;

	private bool listItemIntIdFieldSpecified;

	private string authorField;

	private string modifiedByField;

	private DateTime timeCreatedField;

	private bool timeCreatedFieldSpecified;

	private DateTime timeLastModifiedField;

	private bool timeLastModifiedFieldSpecified;

	private string progIdField;

	private string sortBehaviorField;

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
	public string ParentWebUrl
	{
		get
		{
			return parentWebUrlField;
		}
		set
		{
			parentWebUrlField = value;
		}
	}

	[XmlAttribute]
	public string ContainingDocumentLibrary
	{
		get
		{
			return containingDocumentLibraryField;
		}
		set
		{
			containingDocumentLibraryField = value;
		}
	}

	[XmlAttribute]
	public string WelcomePageUrl
	{
		get
		{
			return welcomePageUrlField;
		}
		set
		{
			welcomePageUrlField = value;
		}
	}

	[XmlAttribute]
	public string WelcomePageParameters
	{
		get
		{
			return welcomePageParametersField;
		}
		set
		{
			welcomePageParametersField = value;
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

	[XmlIgnore]
	public bool ListItemIntIdSpecified
	{
		get
		{
			return listItemIntIdFieldSpecified;
		}
		set
		{
			listItemIntIdFieldSpecified = value;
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
	public string ProgId
	{
		get
		{
			return progIdField;
		}
		set
		{
			progIdField = value;
		}
	}

	[XmlAttribute]
	public string SortBehavior
	{
		get
		{
			return sortBehaviorField;
		}
		set
		{
			sortBehaviorField = value;
		}
	}
}
