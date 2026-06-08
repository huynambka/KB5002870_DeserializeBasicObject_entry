using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp;

[DataContract(Name = "RemoteEntityEventProperties", Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SPRemoteEntityInstanceEventProperties
{
	private string EntityNameField;

	private string EntityNamespaceField;

	private string NotificationContextField;

	private string LobSystemInstanceNameField;

	private byte[] NotificationMessageField;

	[DataMember]
	public string EntityName
	{
		get
		{
			return EntityNameField;
		}
		internal set
		{
			EntityNameField = value;
		}
	}

	[DataMember]
	public string EntityNamespace
	{
		get
		{
			return EntityNamespaceField;
		}
		internal set
		{
			EntityNamespaceField = value;
		}
	}

	[DataMember]
	public string NotificationContext
	{
		get
		{
			return NotificationContextField;
		}
		internal set
		{
			NotificationContextField = value;
		}
	}

	[DataMember]
	public string LobSystemInstanceName
	{
		get
		{
			return LobSystemInstanceNameField;
		}
		internal set
		{
			LobSystemInstanceNameField = value;
		}
	}

	[DataMember]
	public byte[] NotificationMessage
	{
		get
		{
			return NotificationMessageField;
		}
		internal set
		{
			NotificationMessageField = value;
		}
	}
}
