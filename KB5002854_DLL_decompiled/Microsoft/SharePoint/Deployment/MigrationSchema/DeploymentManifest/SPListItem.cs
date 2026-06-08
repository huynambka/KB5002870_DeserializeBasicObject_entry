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
public class SPListItem
{
	private object[] itemsField;

	private string nameField;

	private string dirNameField;

	private string fileUrlField;

	private string versionField;

	private string idField;

	private int intIdField;

	private bool intIdFieldSpecified;

	private string docIdField;

	private string authorField;

	private string modifiedByField;

	private DateTime timeCreatedField;

	private bool timeCreatedFieldSpecified;

	private DateTime timeLastModifiedField;

	private bool timeLastModifiedFieldSpecified;

	private string parentWebIdField;

	private string parentListIdField;

	private string parentFolderIdField;

	private SPModerationStatusType moderationStatusField;

	private bool moderationStatusFieldSpecified;

	private string moderationCommentField;

	private string contentTypeIdField;

	private string progIdField;

	private float orderField;

	private bool orderFieldSpecified;

	private string threadIndexField;

	private bool userSolutionActivatedField;

	private bool userSolutionActivatedFieldSpecified;

	private ListItemDocType docTypeField;

	private string userLoginNameField;

	private string groupNameField;

	private string failureMessageField;

	private XmlAttribute[] anyAttrField;

	[XmlElement("Attachments", typeof(SPAttachmentCollection))]
	[XmlElement("EventReceivers", typeof(SPEventReceiverDefinitionCollection))]
	[XmlElement("Fields", typeof(SPFieldCollection))]
	[XmlElement("Links", typeof(SPLinkCollection))]
	[XmlElement("Versions", typeof(SPListItemVersionCollection))]
	public object[] Items
	{
		get
		{
			return itemsField;
		}
		set
		{
			itemsField = value;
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
	public string FileUrl
	{
		get
		{
			return fileUrlField;
		}
		set
		{
			fileUrlField = value;
		}
	}

	[DefaultValue("1.0")]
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
	public int IntId
	{
		get
		{
			return intIdField;
		}
		set
		{
			intIdField = value;
		}
	}

	[XmlIgnore]
	public bool IntIdSpecified
	{
		get
		{
			return intIdFieldSpecified;
		}
		set
		{
			intIdFieldSpecified = value;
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
	public string ParentListId
	{
		get
		{
			return parentListIdField;
		}
		set
		{
			parentListIdField = value;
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
	public SPModerationStatusType ModerationStatus
	{
		get
		{
			return moderationStatusField;
		}
		set
		{
			moderationStatusField = value;
		}
	}

	[XmlIgnore]
	public bool ModerationStatusSpecified
	{
		get
		{
			return moderationStatusFieldSpecified;
		}
		set
		{
			moderationStatusFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string ModerationComment
	{
		get
		{
			return moderationCommentField;
		}
		set
		{
			moderationCommentField = value;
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
	public float Order
	{
		get
		{
			return orderField;
		}
		set
		{
			orderField = value;
		}
	}

	[XmlIgnore]
	public bool OrderSpecified
	{
		get
		{
			return orderFieldSpecified;
		}
		set
		{
			orderFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string ThreadIndex
	{
		get
		{
			return threadIndexField;
		}
		set
		{
			threadIndexField = value;
		}
	}

	[XmlAttribute]
	public bool UserSolutionActivated
	{
		get
		{
			return userSolutionActivatedField;
		}
		set
		{
			userSolutionActivatedField = value;
		}
	}

	[XmlIgnore]
	public bool UserSolutionActivatedSpecified
	{
		get
		{
			return userSolutionActivatedFieldSpecified;
		}
		set
		{
			userSolutionActivatedFieldSpecified = value;
		}
	}

	[DefaultValue(ListItemDocType.File)]
	[XmlAttribute]
	public ListItemDocType DocType
	{
		get
		{
			return docTypeField;
		}
		set
		{
			docTypeField = value;
		}
	}

	[XmlAttribute]
	public string UserLoginName
	{
		get
		{
			return userLoginNameField;
		}
		set
		{
			userLoginNameField = value;
		}
	}

	[XmlAttribute]
	public string GroupName
	{
		get
		{
			return groupNameField;
		}
		set
		{
			groupNameField = value;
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

	[XmlAnyAttribute]
	public XmlAttribute[] AnyAttr
	{
		get
		{
			return anyAttrField;
		}
		set
		{
			anyAttrField = value;
		}
	}

	public SPListItem()
	{
		versionField = "1.0";
		docTypeField = ListItemDocType.File;
	}
}
