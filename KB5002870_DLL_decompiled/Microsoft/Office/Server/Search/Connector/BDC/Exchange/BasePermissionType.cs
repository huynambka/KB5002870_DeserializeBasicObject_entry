using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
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
