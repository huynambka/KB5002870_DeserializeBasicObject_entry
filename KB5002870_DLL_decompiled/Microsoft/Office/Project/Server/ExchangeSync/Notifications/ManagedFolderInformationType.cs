using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class ManagedFolderInformationType
{
	private bool canDeleteField;

	private bool canDeleteFieldSpecified;

	private bool canRenameOrMoveField;

	private bool canRenameOrMoveFieldSpecified;

	private bool mustDisplayCommentField;

	private bool mustDisplayCommentFieldSpecified;

	private bool hasQuotaField;

	private bool hasQuotaFieldSpecified;

	private bool isManagedFoldersRootField;

	private bool isManagedFoldersRootFieldSpecified;

	private string managedFolderIdField;

	private string commentField;

	private int storageQuotaField;

	private bool storageQuotaFieldSpecified;

	private int folderSizeField;

	private bool folderSizeFieldSpecified;

	private string homePageField;

	public bool CanDelete
	{
		get
		{
			return canDeleteField;
		}
		set
		{
			canDeleteField = value;
		}
	}

	[XmlIgnore]
	public bool CanDeleteSpecified
	{
		get
		{
			return canDeleteFieldSpecified;
		}
		set
		{
			canDeleteFieldSpecified = value;
		}
	}

	public bool CanRenameOrMove
	{
		get
		{
			return canRenameOrMoveField;
		}
		set
		{
			canRenameOrMoveField = value;
		}
	}

	[XmlIgnore]
	public bool CanRenameOrMoveSpecified
	{
		get
		{
			return canRenameOrMoveFieldSpecified;
		}
		set
		{
			canRenameOrMoveFieldSpecified = value;
		}
	}

	public bool MustDisplayComment
	{
		get
		{
			return mustDisplayCommentField;
		}
		set
		{
			mustDisplayCommentField = value;
		}
	}

	[XmlIgnore]
	public bool MustDisplayCommentSpecified
	{
		get
		{
			return mustDisplayCommentFieldSpecified;
		}
		set
		{
			mustDisplayCommentFieldSpecified = value;
		}
	}

	public bool HasQuota
	{
		get
		{
			return hasQuotaField;
		}
		set
		{
			hasQuotaField = value;
		}
	}

	[XmlIgnore]
	public bool HasQuotaSpecified
	{
		get
		{
			return hasQuotaFieldSpecified;
		}
		set
		{
			hasQuotaFieldSpecified = value;
		}
	}

	public bool IsManagedFoldersRoot
	{
		get
		{
			return isManagedFoldersRootField;
		}
		set
		{
			isManagedFoldersRootField = value;
		}
	}

	[XmlIgnore]
	public bool IsManagedFoldersRootSpecified
	{
		get
		{
			return isManagedFoldersRootFieldSpecified;
		}
		set
		{
			isManagedFoldersRootFieldSpecified = value;
		}
	}

	public string ManagedFolderId
	{
		get
		{
			return managedFolderIdField;
		}
		set
		{
			managedFolderIdField = value;
		}
	}

	public string Comment
	{
		get
		{
			return commentField;
		}
		set
		{
			commentField = value;
		}
	}

	public int StorageQuota
	{
		get
		{
			return storageQuotaField;
		}
		set
		{
			storageQuotaField = value;
		}
	}

	[XmlIgnore]
	public bool StorageQuotaSpecified
	{
		get
		{
			return storageQuotaFieldSpecified;
		}
		set
		{
			storageQuotaFieldSpecified = value;
		}
	}

	public int FolderSize
	{
		get
		{
			return folderSizeField;
		}
		set
		{
			folderSizeField = value;
		}
	}

	[XmlIgnore]
	public bool FolderSizeSpecified
	{
		get
		{
			return folderSizeFieldSpecified;
		}
		set
		{
			folderSizeFieldSpecified = value;
		}
	}

	public string HomePage
	{
		get
		{
			return homePageField;
		}
		set
		{
			homePageField = value;
		}
	}
}
