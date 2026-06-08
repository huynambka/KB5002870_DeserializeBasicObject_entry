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
public class SPGenericObject
{
	private object itemField;

	private SPObjectType objectTypeField;

	private bool objectTypeFieldSpecified;

	private string idField;

	private string parentIdField;

	private string nameField;

	private bool isDeletedField;

	private bool isDeletedFieldSpecified;

	private bool isSiteRenameField;

	private bool isSiteRenameFieldSpecified;

	private string parentWebIdField;

	private string parentWebUrlField;

	private string contentTypeIdField;

	private string urlField;

	[XmlElement("Alert", typeof(SPAlert))]
	[XmlElement("ContentType", typeof(SPContentType))]
	[XmlElement("DocumentLibrary", typeof(SPDocumentLibrary))]
	[XmlElement("DocumentTemplate", typeof(SPDocTemplate))]
	[XmlElement("Feature", typeof(SPFeature))]
	[XmlElement("FieldTemplate", typeof(DeploymentFieldTemplate))]
	[XmlElement("File", typeof(SPFile))]
	[XmlElement("Folder", typeof(SPFolder))]
	[XmlElement("GroupX", typeof(DeploymentGroupX))]
	[XmlElement("List", typeof(SPList))]
	[XmlElement("ListItem", typeof(SPListItem))]
	[XmlElement("ListTemplate", typeof(SPListTemplate))]
	[XmlElement("Module", typeof(SPModule))]
	[XmlElement("PictureLibrary", typeof(SPPictureLibrary))]
	[XmlElement("RoleAssignmentX", typeof(DeploymentRoleAssignmentX))]
	[XmlElement("RoleAssignments", typeof(DeploymentRoleAssignments))]
	[XmlElement("RoleX", typeof(DeploymentRoleX))]
	[XmlElement("Roles", typeof(DeploymentRoles))]
	[XmlElement("SharedWithObject", typeof(DeploymentSharedWithObject))]
	[XmlElement("Site", typeof(SPSite))]
	[XmlElement("UserX", typeof(DeploymentUserX))]
	[XmlElement("Web", typeof(SPWeb))]
	[XmlElement("WebStructure", typeof(DeploymentWebStructure))]
	[XmlElement("WebTemplate", typeof(SPWebTemplate))]
	public object Item
	{
		get
		{
			return itemField;
		}
		set
		{
			itemField = value;
		}
	}

	[XmlAttribute]
	public SPObjectType ObjectType
	{
		get
		{
			return objectTypeField;
		}
		set
		{
			objectTypeField = value;
		}
	}

	[XmlIgnore]
	public bool ObjectTypeSpecified
	{
		get
		{
			return objectTypeFieldSpecified;
		}
		set
		{
			objectTypeFieldSpecified = value;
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
	public string ParentId
	{
		get
		{
			return parentIdField;
		}
		set
		{
			parentIdField = value;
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
	public bool IsDeleted
	{
		get
		{
			return isDeletedField;
		}
		set
		{
			isDeletedField = value;
		}
	}

	[XmlIgnore]
	public bool IsDeletedSpecified
	{
		get
		{
			return isDeletedFieldSpecified;
		}
		set
		{
			isDeletedFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool IsSiteRename
	{
		get
		{
			return isSiteRenameField;
		}
		set
		{
			isSiteRenameField = value;
		}
	}

	[XmlIgnore]
	public bool IsSiteRenameSpecified
	{
		get
		{
			return isSiteRenameFieldSpecified;
		}
		set
		{
			isSiteRenameFieldSpecified = value;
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
	public string ContentTypeId
	{
		get
		{
			return contentTypeIdField;
		}
		set
		{
			contentTypeIdField = value;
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
}
