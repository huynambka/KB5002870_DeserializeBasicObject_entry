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
[XmlInclude(typeof(CalendarPermissionType))]
[XmlInclude(typeof(PermissionType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class BasePermissionType
{
	private UserIdType userIdField;

	private bool canCreateItemsField;

	private bool canCreateItemsFieldSpecified;

	private bool canCreateSubFoldersField;

	private bool canCreateSubFoldersFieldSpecified;

	private bool isFolderOwnerField;

	private bool isFolderOwnerFieldSpecified;

	private bool isFolderVisibleField;

	private bool isFolderVisibleFieldSpecified;

	private bool isFolderContactField;

	private bool isFolderContactFieldSpecified;

	private PermissionActionType editItemsField;

	private bool editItemsFieldSpecified;

	private PermissionActionType deleteItemsField;

	private bool deleteItemsFieldSpecified;

	[XmlElement(Order = 0)]
	public UserIdType UserId
	{
		get
		{
			return userIdField;
		}
		set
		{
			userIdField = value;
		}
	}

	[XmlElement(Order = 1)]
	public bool CanCreateItems
	{
		get
		{
			return canCreateItemsField;
		}
		set
		{
			canCreateItemsField = value;
		}
	}

	[XmlIgnore]
	public bool CanCreateItemsSpecified
	{
		get
		{
			return canCreateItemsFieldSpecified;
		}
		set
		{
			canCreateItemsFieldSpecified = value;
		}
	}

	[XmlElement(Order = 2)]
	public bool CanCreateSubFolders
	{
		get
		{
			return canCreateSubFoldersField;
		}
		set
		{
			canCreateSubFoldersField = value;
		}
	}

	[XmlIgnore]
	public bool CanCreateSubFoldersSpecified
	{
		get
		{
			return canCreateSubFoldersFieldSpecified;
		}
		set
		{
			canCreateSubFoldersFieldSpecified = value;
		}
	}

	[XmlElement(Order = 3)]
	public bool IsFolderOwner
	{
		get
		{
			return isFolderOwnerField;
		}
		set
		{
			isFolderOwnerField = value;
		}
	}

	[XmlIgnore]
	public bool IsFolderOwnerSpecified
	{
		get
		{
			return isFolderOwnerFieldSpecified;
		}
		set
		{
			isFolderOwnerFieldSpecified = value;
		}
	}

	[XmlElement(Order = 4)]
	public bool IsFolderVisible
	{
		get
		{
			return isFolderVisibleField;
		}
		set
		{
			isFolderVisibleField = value;
		}
	}

	[XmlIgnore]
	public bool IsFolderVisibleSpecified
	{
		get
		{
			return isFolderVisibleFieldSpecified;
		}
		set
		{
			isFolderVisibleFieldSpecified = value;
		}
	}

	[XmlElement(Order = 5)]
	public bool IsFolderContact
	{
		get
		{
			return isFolderContactField;
		}
		set
		{
			isFolderContactField = value;
		}
	}

	[XmlIgnore]
	public bool IsFolderContactSpecified
	{
		get
		{
			return isFolderContactFieldSpecified;
		}
		set
		{
			isFolderContactFieldSpecified = value;
		}
	}

	[XmlElement(Order = 6)]
	public PermissionActionType EditItems
	{
		get
		{
			return editItemsField;
		}
		set
		{
			editItemsField = value;
		}
	}

	[XmlIgnore]
	public bool EditItemsSpecified
	{
		get
		{
			return editItemsFieldSpecified;
		}
		set
		{
			editItemsFieldSpecified = value;
		}
	}

	[XmlElement(Order = 7)]
	public PermissionActionType DeleteItems
	{
		get
		{
			return deleteItemsField;
		}
		set
		{
			deleteItemsField = value;
		}
	}

	[XmlIgnore]
	public bool DeleteItemsSpecified
	{
		get
		{
			return deleteItemsFieldSpecified;
		}
		set
		{
			deleteItemsFieldSpecified = value;
		}
	}
}
