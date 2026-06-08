using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp;

[DataContract(Name = "RemoteItemEventProperties", Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SPRemoteItemEventProperties
{
	private Dictionary<string, object> afterPropertiesField;

	private Dictionary<string, object> beforePropertiesField;

	private Guid listIdField;

	private int listItemIdField;

	private string listTitleField;

	private string webUrlField;

	private bool versionlessField;

	private string userDisplayNameField;

	private string userLoginNameField;

	private bool isBackgroundSaveField;

	private int currentUserIdField;

	private string beforeUrlField;

	private string afterUrlField;

	private byte[] externalNotificationMessage;

	[DataMember]
	public Dictionary<string, object> AfterProperties
	{
		get
		{
			return afterPropertiesField;
		}
		internal set
		{
			afterPropertiesField = value;
		}
	}

	[DataMember]
	public Dictionary<string, object> BeforeProperties
	{
		get
		{
			return beforePropertiesField;
		}
		internal set
		{
			beforePropertiesField = value;
		}
	}

	[DataMember]
	public Guid ListId
	{
		get
		{
			return listIdField;
		}
		internal set
		{
			listIdField = value;
		}
	}

	[DataMember]
	public int ListItemId
	{
		get
		{
			return listItemIdField;
		}
		internal set
		{
			listItemIdField = value;
		}
	}

	[DataMember]
	public string ListTitle
	{
		get
		{
			return listTitleField;
		}
		internal set
		{
			listTitleField = value;
		}
	}

	[DataMember]
	public string WebUrl
	{
		get
		{
			return webUrlField;
		}
		internal set
		{
			webUrlField = value;
		}
	}

	[DataMember]
	public bool Versionless
	{
		get
		{
			return versionlessField;
		}
		internal set
		{
			versionlessField = value;
		}
	}

	[DataMember]
	public string UserDisplayName
	{
		get
		{
			return userDisplayNameField;
		}
		internal set
		{
			userDisplayNameField = value;
		}
	}

	[DataMember]
	public string UserLoginName
	{
		get
		{
			return userLoginNameField;
		}
		internal set
		{
			userLoginNameField = value;
		}
	}

	[DataMember]
	public bool IsBackgroundSave
	{
		get
		{
			return isBackgroundSaveField;
		}
		internal set
		{
			isBackgroundSaveField = value;
		}
	}

	[DataMember]
	public int CurrentUserId
	{
		get
		{
			return currentUserIdField;
		}
		internal set
		{
			currentUserIdField = value;
		}
	}

	[DataMember]
	public string BeforeUrl
	{
		get
		{
			return beforeUrlField;
		}
		internal set
		{
			beforeUrlField = value;
		}
	}

	[DataMember]
	public string AfterUrl
	{
		get
		{
			return afterUrlField;
		}
		internal set
		{
			afterUrlField = value;
		}
	}

	[DataMember]
	public byte[] ExternalNotificationMessage
	{
		get
		{
			return externalNotificationMessage;
		}
		internal set
		{
			externalNotificationMessage = value;
		}
	}
}
