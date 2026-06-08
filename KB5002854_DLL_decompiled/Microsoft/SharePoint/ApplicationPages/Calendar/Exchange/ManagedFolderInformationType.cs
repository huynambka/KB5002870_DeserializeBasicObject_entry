using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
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

	[XmlElement(Order = 0)]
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

	[XmlElement(Order = 1)]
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

	[XmlElement(Order = 2)]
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

	[XmlElement(Order = 3)]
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

	[XmlElement(Order = 4)]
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

	[XmlElement(Order = 5)]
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

	[XmlElement(Order = 6)]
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

	[XmlElement(Order = 7)]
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

	[XmlElement(Order = 8)]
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

	[XmlElement(Order = 9)]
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
