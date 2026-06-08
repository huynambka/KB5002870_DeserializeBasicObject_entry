using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[DataContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ConnectionSettingsNotFoundFault
{
	private string message;

	[DataMember]
	public string Message
	{
		get
		{
			return message;
		}
		set
		{
			message = value;
		}
	}

	public ConnectionSettingsNotFoundFault(string message)
	{
		this.message = message;
	}

	internal ConnectionSettingsNotFoundFault(ConnectionSettingsNotFoundException exception)
	{
		ArgumentValidator.Validate(exception, "exception");
		message = ((Exception)(object)exception).Message;
	}

	internal ConnectionSettingsNotFoundException GetConnectionSettingsNotFoundException()
	{
		return new ConnectionSettingsNotFoundException(Message);
	}
}
